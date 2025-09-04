using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using ZXing.Common;

namespace FoodShare.Services
{
    public class CameraService
    {
        private ILogger _logger;

        public CameraService(ILogger<CameraService> logger)
        {
            _logger = logger;
        }

        private const int BufferSize1 = 65536;
        private const int BufferSize2 = 65536;
        public string url = "ws/camera";

        private ZXing.ImageSharp.BarcodeReader<Rgba32> barcodeReader;
        private Interlocked<ZXing.Result> barcodeResult = new Interlocked<ZXing.Result>();
        public ZXing.Result BarcodeResult => barcodeResult.Value;
        private SyncList<SixLabors.ImageSharp.Image<Rgba32>> img_tmp = new(false);

        private Task Decode(SixLabors.ImageSharp.Image<Rgba32> image)
        {
            try
            {
                if (barcodeReader == null)
                {
                    barcodeReader = new ZXing.ImageSharp.BarcodeReader<Rgba32>()
                    {
                        Options = new DecodingOptions
                        {
                            TryHarder = true,
                            PossibleFormats = null // 嘗試所有格式
                        }
                    };
                }
                using (image)
                {
                    var result = barcodeReader.Decode(image);
                    if (result != null)
                    {
                        barcodeResult.Value = result;
                        //var json = JsonConvert.SerializeObject(result);
                        //Console.WriteLine(json);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                barcodeReader = null;
            }
            return Task.CompletedTask;
        }

        public Task MapGet(HttpContext httpContext) => Task.Run(async () =>
        {
            //var auth = httpContext.Request.Headers.Authorization;
            var buffer1 = new byte[BufferSize1];
            var offset = 0;
            if (httpContext.WebSockets.IsWebSocketRequest)
            {
                using (var ws = await httpContext.WebSockets.AcceptWebSocketAsync())
                {
                    var ip = httpContext.Connection.RemoteIpAddress;
                    _logger.LogInformation($"Accept camera connection from {ip}.");
                    try
                    {
                        while (ws.State == WebSocketState.Open)
                        {
                            var buffer2 = new ArraySegment<byte>(buffer1, offset, buffer1.Length - offset);
                            var r = await ws.ReceiveAsync(buffer2, CancellationToken.None);
                            if (r.Count == 0 || r.CloseStatus.HasValue)
                                break;

                            offset += r.Count;
                            if (r.EndOfMessage)
                            {
                                try
                                {
                                    var image = SixLabors.ImageSharp.Image.Load<Rgba32>(buffer1);
                                    img_tmp.Add(image, Decode);
                                }
                                catch (Exception ex) { _logger.LogError(ex, ex.Message); }
                                offset = 0;
                                Array.Clear(buffer1);
                            }
                            else if (buffer1.Length <= offset)
                            {
                                Array.Resize(ref buffer1, buffer1.Length + BufferSize2);
                            }
                        }
                    }
                    catch (Exception ex) { _logger.LogError(ex, ex.Message); }
                    _logger.LogInformation($"Camera connection {ip} closed.");
                }
            }
        });
    }
}
