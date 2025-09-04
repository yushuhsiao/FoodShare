using HarfBuzzSharp;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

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
        private const int BufferSize2 = 1024;
        public const string url = "/ws/camera";

        public Task AcceptAsync(HttpContext httpContext) => Task.Run(async () =>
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
                                offset = 0;
                            }
                            else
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
