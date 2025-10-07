using Microsoft.Extensions.Logging;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace FoodShare.Services
{
    /// <summary>
    /// 攝影機資訊
    /// </summary>
    public class CameraInfo
    {
        public int Index { get; set; }
        public string Name { get; set; }
        public bool IsAvailable { get; set; }
    }

    /// <summary>
    /// 攝影機捕獲的影像數據
    /// </summary>
    public class CameraFrame
    {
        public byte[] Data { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    /// <summary>
    /// 攝影機捕獲（支援 Windows 和 macOS）
    /// </summary>
    public class CameraCapture : IDisposable
    {
        private readonly ILogger _logger;
        private readonly Interlocked<VideoCapture> _capture = new();
        private readonly Interlocked<CancellationTokenSource> _cts = new();
        private readonly Interlocked<Task> _captureTask = new();
        public bool IsRunning => _captureTask.IsNotNull;

        public CameraCapture(ILogger logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 取得可用的攝影機清單
        /// </summary>
        public static List<CameraInfo> GetAvailableCameras()
        {
            var cameras = new List<CameraInfo>();
            var api = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                ? VideoCaptureAPIs.MSMF
                : VideoCaptureAPIs.AVFOUNDATION;

            // 嘗試打開攝影機 0-9
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    using var capture = VideoCapture.FromCamera(i, api);
                    var isAvailable = capture.IsOpened();
                    
                    cameras.Add(new CameraInfo
                    {
                        Index = i,
                        Name = $"Camera {i}",
                        IsAvailable = isAvailable
                    });

                    if (isAvailable)
                        capture.Release();
                    else
                        break; // 沒有更多攝影機了
                }
                catch
                {
                    break;
                }
            }

            return cameras;
        }

        /// <summary>
        /// 啟動攝影機
        /// </summary>
        public async Task<bool> StartAsync(Action<CameraFrame> frameHandler, int cameraIndex = 0, int width = 640, int height = 480, int fps = 30)
        {
            // 避免重複啟動
            if (_captureTask.TrySet(Task.CompletedTask) == false) return false;

            try
            {
                // 根據平台選擇 API
                var api = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) 
                    ? VideoCaptureAPIs.MSMF 
                    : VideoCaptureAPIs.AVFOUNDATION;

                _logger.LogInformation($"Opening camera {cameraIndex}...");
                _capture.Value = VideoCapture.FromCamera(cameraIndex, api);

                if (!_capture.Value.IsOpened())
                {
                    // Windows fallback to DirectShow
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        _capture.Value?.Dispose();
                        _capture.Value = VideoCapture.FromCamera(cameraIndex, VideoCaptureAPIs.DSHOW);
                    }

                    if (_capture == null || !_capture.Value.IsOpened())
                    {
                        _logger.LogError("Failed to open camera");
                        return false;
                    }
                }

                // 設置參數
                _capture.Value.Set(VideoCaptureProperties.FrameWidth, width);
                _capture.Value.Set(VideoCaptureProperties.FrameHeight, height);
                _capture.Value.Set(VideoCaptureProperties.Fps, fps);

                _logger.LogInformation($"Camera opened: {width}x{height} @ {fps}fps");

                // 儲存 handler 並啟動捕獲
                _cts.Value = new CancellationTokenSource();
                _captureTask.Value = Task.Run(() => CaptureLoop(_cts.Value.Token, frameHandler));

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to start camera");
                await StopAsync();
                return false;
            }
        }

        /// <summary>
        /// 停止攝影機
        /// </summary>
        public async Task StopAsync()
        {
            if (_captureTask.IsNull) return;

            _logger.LogInformation("Stopping camera...");
            _cts.Value?.Cancel();

            await (_captureTask.Value ?? Task.CompletedTask);

            using (_capture.Value)
            {
                _capture.Value?.Release();
                _capture.Value = null;
            }

            using (_cts.Value)
                _cts.Value = null;
            _captureTask.Value = null;

            _logger.LogInformation("Camera stopped");
        }

        private void CaptureLoop(CancellationToken token, Action<CameraFrame> frameHandler)
        {
            var mat = new Mat();

            try
            {
                while (!token.IsCancellationRequested && _capture != null)
                {
                    if (!_capture.Value.Read(mat) || mat.Empty())
                    {
                        Thread.Sleep(100);
                        continue;
                    }

                    var frame = MatToFrame(mat);
                    if (frame != null && frameHandler != null)
                        frameHandler(frame);

                    Thread.Sleep(33); // ~30 fps
                }
            }
            finally
            {
                mat?.Dispose();
            }
        }

        private CameraFrame MatToFrame(Mat mat)
        {
            try
            {
                if (mat.Empty()) return null;

                // 轉換 BGR -> RGB
                using (var rgbMat = new Mat())
                {
                    Cv2.CvtColor(mat, rgbMat, ColorConversionCodes.BGR2RGB);
                    
                    // 複製原始像素數據
                    var length = (int)(rgbMat.Total() * rgbMat.ElemSize());
                    var bytes = new byte[length];
                    Marshal.Copy(rgbMat.Data, bytes, 0, length);

                    return new CameraFrame
                    {
                        Data = bytes,
                        Width = rgbMat.Width,
                        Height = rgbMat.Height
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error converting Mat to frame");
                return null;
            }
        }

        public void Dispose()
        {
            StopAsync().Wait();
        }
    }
}

