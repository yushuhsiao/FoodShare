using Avalonia;
using Avalonia.WebView.Desktop;
using FoodShare.Components;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace FoodShare
{
    public class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            try
            {
                WebApplicationInit.OSX_Path();

                var builder = WebApplicationInit.Init(args);
                builder.Services
                    .AddCookieAuth<Services.MemoryTicketStore>()
                    .AddSingleton<MainWindow>()
                ;

                var app = builder.Init();
                //app.UseHttpsRedirection();
                app.UseRequestError();
                app.UseAntiforgery();
                app.UseAuth();
                app.MapControllers();
                //app.MapRazorPages();
                app.MapStaticAssets();
                app.MapRazorComponents<App>()
                    .AddInteractiveServerRenderMode();
                app.RunAsync();
                BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
            }
            catch (Exception ex) { WebApplicationInit.WebApp.Logger.LogError(ex); }
        }

        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<AvaloniaApp>()
                .UsePlatformDetect()
                .With(new X11PlatformOptions
                {
                    EnableMultiTouch = true,
                    UseDBusMenu = true,
                    EnableIme = true
                })
                .LogToTrace()
                .UseDesktopWebView();

        //try
        //{
        //    var session = new AVCaptureSession();
        //    var device = AVCaptureDevice.DefaultDeviceWithMediaType(AVMediaType.Video);
        //    var input = AVCaptureDeviceInput.FromDevice(device, out var error);
        //    session.AddInput(input);

        //    var output = new AVCapturePhotoOutput();
        //    session.AddOutput(output);
        //    session.StartRunning();

        //    var settings = AVCapturePhotoSettings.Create();
        //    output.CapturePhoto(settings, new MyPhotoDelegate());
        //    using var capture = new VideoCapture(0);
        //    if (!capture.IsOpened)
        //    {
        //        Console.WriteLine("無法開啟相機");
        //    }
        //    else
        //    {
        //        using var frame = new Emgu.CV.Mat();
        //        capture.Read(frame);
        //        if (frame.IsEmpty)
        //        {
        //            Console.WriteLine("讀取影像失敗");
        //        }
        //        else
        //        {
        //            Emgu.CV.CvInvoke.Imshow("pic", frame);
        //        }
        //    }
        //    using (var capture = VideoCapture.FromCamera(0, VideoCaptureAPIs.FFMPEG)) // �}�ҹw�]��v��
        //    {
        //        using var frame = new Mat();
        //        capture.Read(frame); // Ū���@�V
        //        ;
        //        if (!frame.Empty())
        //        {
        //            string filePath = "photo.jpg";
        //            Cv2.ImShow("AAA", frame);
        //            //Cv2.ImWrite(filePath, frame); // �x�s�Ϥ�
        //            Console.WriteLine($"�w�x�s�Ϥ��G{filePath}");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Ū���v������");
        //        }
        //    }
        //}
        //catch(Exception ex) { ex.LogError(); }
    }
}
