# CameraCapture - 攝影機捕獲

支援 Windows 和 macOS 的本地攝影機訪問。

## 安裝

### Windows / macOS
```bash
dotnet restore
dotnet build
```

無需額外安裝，OpenCV runtime 已包含在 NuGet 套件中。

## 使用

### 列出可用攝影機

```csharp
// 取得可用的攝影機清單
var cameras = CameraCapture.GetAvailableCameras();

foreach (var cam in cameras)
{
    if (cam.IsAvailable)
    {
        Console.WriteLine($"攝影機 {cam.Index}: {cam.Name}");
    }
}
```

### 啟動攝影機

```csharp
var camera = new CameraCapture(logger);

// 啟動攝影機並傳入處理函式
await camera.StartAsync(
    frameHandler: (frame) => 
    {
        // 處理影像
        // frame.Data: byte[] RGB 原始像素數據
        // frame.Width: int
        // frame.Height: int
    },
    cameraIndex: 0,      // 使用第一個攝影機
    width: 640,
    height: 480,
    fps: 30
);

// 停止
await camera.StopAsync();
```

## 平台支援

| 平台 | API | Runtime 套件 |
|------|-----|-------------|
| **Windows** | MSMF / DirectShow | OpenCvSharp4.runtime.win |
| **macOS** | AVFoundation | OpenCvSharp4.runtime.osx.10.15-universal |

兩個平台都透過 NuGet 自動引入，無需額外安裝。

## API 說明

### GetAvailableCameras()
靜態方法，返回可用的攝影機清單。

**返回：** `List<CameraInfo>`
- `Index`: 攝影機索引
- `Name`: 攝影機名稱  
- `IsAvailable`: 是否可用

### StartAsync()
啟動攝影機捕獲。

**參數：**
- `frameHandler`: 處理影像的回呼函式 `Action<CameraFrame>`
- `cameraIndex`: 攝影機索引（預設 0）
- `width`: 影像寬度（預設 640）
- `height`: 影像高度（預設 480）
- `fps`: 幀率（預設 30）

**返回：** `Task<bool>` - 成功返回 true

### StopAsync()
停止攝影機捕獲。

**返回：** `Task`

### IsRunning
屬性，檢查攝影機是否正在運行。

**類型：** `bool`
