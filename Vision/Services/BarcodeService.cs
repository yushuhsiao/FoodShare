using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using ZXing.Common;

namespace FoodShare.Services
{
    public class BarcodeService
    {
        private ILogger _logger;

        public BarcodeService(ILogger<BarcodeService> logger)
        {
            _logger = logger;
            Task.Run(Decode);
        }

        private const int BufferSize1 = 65536;
        public string url = "ws/camera";

        private Interlocked<ZXing.Result> barcodeResult = new Interlocked<ZXing.Result>();
        public ZXing.Result BarcodeResult => barcodeResult.Value;
        public SyncList<MemoryStream> frames = new(false);

        private async Task Decode()
        {
        _begin:
            var barcodeReader = new ZXing.SkiaSharp.BarcodeReader()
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
                if (frames.TryGetFirst(out var frame, true))
                {
                    using (frame)
                    using (var image = SKBitmap.Decode(frame))
                    {
                        var result = barcodeReader.DecodeMultiple(image);
                        if (result != null && result.Length > 0)
                        {
                            barcodeResult.Value = result[0];
                        }
                    }
                    while (frames.TryGetFirst(out frame, true))
                        using (frame)
                            continue;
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
            var buffer2 = default(MemoryStream);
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
                            var r = await ws.ReceiveAsync(new ArraySegment<byte>(buffer1), CancellationToken.None);
                            if (r.Count == 0 || r.CloseStatus.HasValue)
                                break;

                            if (buffer2 == null)
                                buffer2 = new MemoryStream();
                            buffer2.Write(buffer1, 0, r.Count);

                            if (r.EndOfMessage)
                            {
                                buffer2.Position = 0;
                                frames.Add(buffer2);
                                buffer2 = null;
                            }
                        }
                    }
                    catch (Exception ex) { _logger.LogError(ex, ex.Message); }
                    finally { buffer2?.Dispose(); }
                    _logger.LogInformation($"Camera connection {ip} closed.");
                }
            }
        });
    }
}
