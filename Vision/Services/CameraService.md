# 圖像處理技術選型評估

> 最後更新：2025-10-12  
> 專案：FoodShare Vision (QRCode 掃描器)

---

## 🎯 核心問題與解決方案

### 當前狀況
專案目前使用 **ImageSharp** 透過 `ZXing.Net.Bindings.ImageSharp.V2` 進行 QRCode 掃描。

### ⚠️ 問題：ImageSharp 授權風險

**Six Labors Split License**：
- **原始碼形式**：Apache 2.0（免費）
- **二進位形式（NuGet 套件）**：
  - 年收入 < $1M USD：免費
  - 年收入 ≥ $1M USD：需購買商業授權

**風險評估**：
- 🟡 雖然目前是私人開發專案，但存在未來商業化的授權不確定性
- 🟡 需要追蹤公司營收狀況以判斷是否需要付費
- 🟡 授權條款可能隨版本更新而變更

### ✅ 解決方案：OpenCV + ZXing.Net

**推薦配置**：
```
OpenCvSharp4 (已在專案中) + ZXing.Net (核心庫)
```

**優點**：
1. ✅ **授權安全**：Apache 2.0，完全免費無限制
2. ✅ **已有基礎**：專案已使用 OpenCV 處理攝影機
3. ✅ **Self-Contained**：支援完整的獨立部署
4. ✅ **效能優異**：~20ms/frame，適合即時處理
5. ✅ **跨平台**：Windows、macOS、Linux 完整支援

---

## 📝 實作計劃

### 方案 A：OpenCV + ZXing.Net 核心庫（推薦）

**套件修改**：
```xml
<!-- 移除 -->
<PackageReference Include="ZXing.Net.Bindings.ImageSharp.V2" Version="0.16.17" />

<!-- 加入 -->
<PackageReference Include="ZXing.Net" Version="0.16.10" />
```

**程式碼修改**：
1. 實作 `RGBLuminanceSource` 類別（處理原始 byte[] 數據）
2. 修改 `CameraService.cs` 的解碼邏輯
3. 直接使用 byte[] 而非 ImageSharp Image 物件

**優點**：
- 完全免費
- 效能最佳
- 完全掌控

---

### 方案 B：SkiaSharp + ZXing.Net.Bindings.SkiaSharp（備選）

**套件修改**：
```xml
<!-- 移除 -->
<PackageReference Include="ZXing.Net.Bindings.ImageSharp.V2" Version="0.16.17" />

<!-- 加入 -->
<PackageReference Include="SkiaSharp" Version="2.88.9" />
<PackageReference Include="ZXing.Net.Bindings.SkiaSharp" Version="0.16.17" />
```

**程式碼修改**：
1. 改用 `SKBitmap` 替代 `Image<Rgba32>`
2. 改用 `ZXing.SkiaSharp.BarcodeReader`
3. 最小化程式碼改動

**優點**：
- 程式碼修改最少
- MIT 授權（完全免費）
- 檔案較小 (+14 MB vs +50 MB)

---

## 📦 Self-Contained 部署驗證

### 測試結果（2025-10-12）

**測試環境**：
- 平台：macOS (Intel Core i9-9880H)
- 架構：x86_64
- SDK：.NET 9.0.304
- 命令：`dotnet publish -c Release --self-contained true -r osx-x64`

**OpenCvSharp4 測試**：
```
✅ 發佈成功
- 發佈目錄大小：281 MB (包含 .NET Runtime + Avalonia + OpenCV)
- OpenCV Runtime：
  • OpenCvSharp.dll (932 KB)
  • libOpenCvSharpExtern.dylib (25 MB)
  
結論：Native library 自動包含，無需額外配置，可直接複製執行
```

**跨平台部署指令**：
```bash
# Windows x64
dotnet publish -c Release --self-contained true -r win-x64

# macOS Intel
dotnet publish -c Release --self-contained true -r osx-x64

# macOS Apple Silicon
dotnet publish -c Release --self-contained true -r osx-arm64

# Linux x64
dotnet publish -c Release --self-contained true -r linux-x64
```

---

## 📚 附錄：其他圖像處理庫參考

以下是其他常見圖像處理庫的資訊，供未來其他專案參考。

### 候選方案比較

| 方案 | 授權 | Self-Contained | 攝影機 | 文字渲染 | 格式支援 | 增加大小 | 適用場景 |
|------|------|----------------|--------|---------|---------|---------|---------|
| **OpenCvSharp4** | Apache 2.0 | ✅ 已測試 | ✅ 原生 | ⚠️ 弱 | ~20 種 | +50 MB | 攝影機/CV |
| **SkiaSharp** | MIT | ✅ | ❌ | ✅ 優秀 | ~20 種 | +14 MB | UI/繪圖 |
| **Magick.NET** | Apache 2.0 | ✅ | ❌ | ✅ 良好 | **100+** | +80 MB | 格式轉換 |
| **ImageSharp** | Split License | ✅ | ❌ | ✅ 良好 | ~20 種| +5 MB | ⚠️ 有限制 |

---

### 1. OpenCvSharp4

**授權**：Apache 2.0（完全免費）

**核心特點**：
- ✅ 原生攝影機存取（專案已使用）
- ✅ 完整的計算機視覺功能
- ✅ 跨平台支援優異
- ✅ 效能優異 (~20ms/frame)
- ⚠️ 中文字型渲染較弱

**適用場景**：
- QRCode 掃描器
- 攝影機即時處理
- 影像識別、物件偵測
- 電腦視覺應用

**Runtime 詳情**：
```
Windows: OpenCvSharp4.runtime.win (~50 MB)
macOS:   OpenCvSharp4.runtime.osx.10.15-universal (~25 MB)
Linux:   OpenCvSharp4.runtime.ubuntu (~50 MB)
```

---

### 2. SkiaSharp

**授權**：MIT（完全免費）

**核心特點**：
- ✅ 文字渲染優秀（中文完美支援）
- ✅ GPU 硬體加速
- ✅ 檔案小 (+14 MB)
- ✅ API 友善，接近 GDI+
- ❌ 無攝影機存取
- ❌ 無影像識別功能

**適用場景**：
- UI 繪圖、報表生成
- 圖表繪製、資料視覺化
- 需要漂亮文字渲染的應用
- 跨平台繪圖應用

**效能**：~20ms/frame

---

### 3. Magick.NET

**授權**：Apache 2.0（完全免費）

**核心特點**：
- ✅ 支援 100+ 種格式（PDF、RAW、HEIC、SVG、DNG 等）
- ✅ 100+ 濾鏡特效
- ✅ 專業級影像處理
- ⚠️ 檔案較大 (~80 MB)
- ⚠️ 效能相對較慢 (~56ms/frame)
- ⚠️ PDF 功能需額外安裝 Ghostscript

**適用場景**：
- 格式轉換工具
- 需處理特殊格式（PDF、RAW、HEIC、DNG）
- 圖像編輯器
- 批次影像處理工具

---

### 4. ImageSharp（不推薦）

**授權**：Six Labors Split License（有限制）

**限制說明**：
- 原始碼形式：Apache 2.0（免費）
- 二進位形式（NuGet）：年收入 ≥ $1M USD 需付費

**核心特點**：
- ✅ 檔案最小 (+5 MB)
- ✅ 純 .NET 實作
- ✅ API 設計優良
- ⚠️ **商業授權風險**

**結論**：不建議用於可能商業化的專案

---

## 🔍 授權安全性比較

| 方案 | 授權類型 | 商業使用 | 營收限制 | 風險等級 |
|------|---------|---------|---------|---------|
| **OpenCV** | Apache 2.0 | ✅ 無限制 | ❌ 無 | 🟢 無風險 |
| **SkiaSharp** | MIT | ✅ 無限制 | ❌ 無 | 🟢 無風險 |
| **Magick.NET** | Apache 2.0 | ✅ 無限制 | ❌ 無 | 🟢 無風險 |
| **ImageSharp** | Split License | ⚠️ 條件式 | ⚠️ $1M | 🟡 有風險 |

### Apache 2.0 授權重點
- ✅ 可用於商業專案
- ✅ 可修改原始碼
- ✅ 可分發軟體
- ✅ 提供專利授權
- 📋 需保留授權聲明和版權聲明

### MIT 授權重點
- ✅ 最寬鬆的開源授權
- ✅ 可用於商業專案
- ✅ 可修改和分發
- 📋 僅需保留版權聲明

---

## 📈 效能比較

| 方案 | 處理速度 | 記憶體 | GPU 加速 |
|------|---------|--------|---------|
| **OpenCV** | ~20 ms/張 | 中等 | ✅ 支援 |
| **SkiaSharp** | ~20 ms/張 | 低 | ✅ 支援 |
| **Magick.NET** | ~56 ms/張 | 高 | ❌ 不支援 |
| **ImageSharp** | ~30 ms/張 | 中 | ❌ 不支援 |

---

## 📚 快速查詢表

**我需要...**
- 🎥 攝影機存取 → **OpenCV**
- 🎨 漂亮的文字/UI → **SkiaSharp**
- 📄 處理 100+ 格式 → **Magick.NET**
- 🔍 QRCode 掃描 → **OpenCV + ZXing**
- 💰 完全免費 → **OpenCV / SkiaSharp / Magick.NET**
- 📦 最小檔案 → **SkiaSharp** (14 MB)
- ⚡ 最佳效能 → **OpenCV** 或 **SkiaSharp**
- 🔒 無授權風險 → **OpenCV / SkiaSharp / Magick.NET**

---

## 🔗 參考資源

### OpenCV
- 官網：https://opencv.org/
- OpenCvSharp：https://github.com/shimat/opencvsharp
- NuGet：https://www.nuget.org/packages/OpenCvSharp4/
- 授權：Apache 2.0

### SkiaSharp
- 官網：https://github.com/mono/SkiaSharp
- 文件：https://docs.microsoft.com/en-us/xamarin/xamarin-forms/user-interface/graphics/skiasharp/
- NuGet：https://www.nuget.org/packages/SkiaSharp/
- 授權：MIT

### Magick.NET
- 官網：https://github.com/dlemstra/Magick.NET
- 文件：https://github.com/dlemstra/Magick.NET/tree/main/docs
- NuGet：https://www.nuget.org/packages/Magick.NET-Q16-AnyCPU/
- 授權：Apache 2.0

### ZXing.Net
- 官網：https://github.com/micjahn/ZXing.Net
- NuGet：https://www.nuget.org/packages/ZXing.Net/
- 授權：Apache 2.0

---

## 📅 變更歷史

- **2025-10-12**：初始版本，完成技術選型評估

---

**結論**：OpenCvSharp4 + ZXing.Net 是當前專案的最佳選擇，建議移除 ImageSharp 以避免潛在授權風險。
