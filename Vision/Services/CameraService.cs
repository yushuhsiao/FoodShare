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
            Task.Run(Decode);
        }

        private const int BufferSize1 = 65536;
        private const int BufferSize2 = 65536;
        public string url = "ws/camera";

        private Interlocked<ZXing.Result> barcodeResult = new Interlocked<ZXing.Result>();
        public ZXing.Result BarcodeResult => barcodeResult.Value;
        public SyncList<SixLabors.ImageSharp.Image<Rgba32>> images = new(false);

        private async Task Decode()
        {
        _begin:
            var barcodeReader = new ZXing.ImageSharp.BarcodeReader<Rgba32>()
            {
                Options = new DecodingOptions
                {
                    TryHarder = true,
                    PossibleFormats = null // 嘗試所有格式
                }
            };
        _decode:
            try
            {
                if (images.TryGetFirst(out var image, true))
                {
                    using (image)
                    {
                        var result = barcodeReader.DecodeMultiple(image);
                        if (result != null)
                        {
                            barcodeResult.Value = result[0];
                        }
                    }
                    images.Clear();
                }
                else
                    await Task.Delay(10);
                goto _decode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                goto _begin;
            }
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
                                try { images.Add(SixLabors.ImageSharp.Image.Load<Rgba32>(new ReadOnlySpan<byte>(buffer1, 0, offset))); }
                                catch (Exception ex) { _logger.LogError(ex, ex.Message); }
                                offset = 0;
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
