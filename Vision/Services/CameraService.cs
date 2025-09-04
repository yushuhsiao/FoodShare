using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace FoodShare.Services
{
    public class CameraService
    {
        private ILogger _logger;
        private ZXing.ImageSharp.BarcodeReader<Rgba32> barcodeReader;

        public CameraService(ILogger<CameraService> logger)
        {
            _logger = logger;
            barcodeReader = new ZXing.ImageSharp.BarcodeReader<Rgba32>();
        }

        private const int BufferSize1 = 65536;
        private const int BufferSize2 = 65536;
        public string url = "ws/camera";

        private Interlocked<ZXing.Result> barcodeResult = new Interlocked<ZXing.Result>();
        public ZXing.Result BarcodeResult => barcodeResult.Value;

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
                                    using (var image = SixLabors.ImageSharp.Image.Load<Rgba32>(buffer1))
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
