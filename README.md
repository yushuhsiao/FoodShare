# FoodShare

一個基於 .NET 的跨平台食物分享應用程式，包含管理端、會員端和櫃檯端。

## 📋 專案概述

FoodShare 是一個食物分享解決方案，採用現代化的 .NET 技術棧，支援 Windows、macOS 平台。專案包含多個子應用程式和豐富的工具庫，提供從資料庫到前端 UI 的完整開發框架。

## 🏗️ 專案架構

### 主要應用程式
- **Manager** - 管理端應用程式 (Blazor Server), 部署在 Docker 容器
- **Member** - 會員端應用程式 (Blazor Server) , 部署在 Docker 容器
    * 將會公開到外網，需要購買 domain name 和 ssl
- **Vision** - 櫃檯端應用程式 (Avalonia + Blazor 混合架構), 部署在店家櫃檯
    * 需要考慮 Windows 和 macOS 相容性，不考慮 Linux
    * 視覺辨識 QRCode，需要攝影機
    * 結帳前店員輸入金額，掃描會員 QRCode 識別身份，將會累積點數到會員及介紹人
    * 採用混合架構：主應用使用 Avalonia + Blazor Server，攝影機功能使用 Blazor WASM

### 核心庫
- **Tools** - 工具庫專案，提供豐富的延伸方法和實用工具
- **Common** - 共用功能庫
- **Common.Razor** - 共用 Razor 組件庫

### 資料庫專案
- **FoodShare_Core** - 核心資料庫
- **FoodShare_Log** - 日誌資料庫
- **FoodShare_User** - 用戶資料庫

### 第三方組件
- **Avalonia** - 跨平台 UI 框架
  - 支援 Windows、macOS、Linux
  - 支援 x64 和 ARM64 架構

## 🚀 快速開始

### 環境要求
- .NET 9.0 或更高版本
- Visual Studio 2022 或 VS Code
- SQL Server Express 2022 (用於資料庫專案，已經預先建立)
- Redis (已經預先建立)
- Git
- 伺服器和櫃檯端的網路連線採用 ZeroTier, 可以考慮改用 Tailscale

### 安裝與運行
```bash
# 克隆專案
git clone [專案地址]
cd FoodShare

# 還原套件
dotnet restore

# 建置專案
dotnet build

# 啟動應用程式
dotnet run --project Manager    # 管理端
dotnet run --project Member     # 會員端
dotnet run --project Vision     # 視覺端
```

## 🔧 核心功能

### Tools 庫特色
- **AppSettingBinder** - 簡化的 appsettings.json 讀取
- **字串轉型延伸工具** - `"123".ToInt32()`, `"value".Enum<MyEnum>()` 等
- **資料庫工具** - DbConnectionPooling、IDataReader 延伸、Dapper 延伸
- **加密/解密** - 封裝各種加密演算法 (AES、RSA、MD5 等)
- **Redis 支援** - 連線池和簡易操作方法
- **其他工具** - 字串格式化、計時器、亂數產生器等

### 資料庫操作範例
```csharp
// 使用 Dapper 延伸工具
using (var conn = DbConnectionPooling.GetConnection())
{
    var result = conn.Query<MyModel>("SELECT * FROM MyTable");
}

// 使用 IDataReader 延伸工具
using (var reader = command.ExecuteReader())
{
    var id = reader.GetInt32("id");
    var name = reader.GetString("name");
}
```

## 📁 專案結構

```
FoodShare/
├── Manager/              # 管理端應用 (Blazor Server)
├── Member/               # 會員端應用 (Blazor Server)
├── Vision/               # 櫃檯端應用 (Avalonia + Blazor)
├── Tools/                # 工具庫專案
├── Common/               # 共用功能庫
├── Common.Razor/         # 共用 Razor 組件庫
├── SQL/                  # 資料庫專案
│   ├── FoodShare_Core/
│   ├── FoodShare_Log/
│   └── FoodShare_User/
├── .cursorrules          # Cursor 編輯器規則
├── .cursorignore         # Cursor 忽略文件
└── README.md
```

## ⚙️ 配置說明

### 資料庫連線
各專案的 `appsettings.json` 包含資料庫連線字串，開發環境使用 `appsettings.Development.json`。

### 發布設定
```bash
# 發布所有專案
./publish_all

# 個別發布
dotnet publish -c Release -o publish/Manager Manager
dotnet publish -c Release -o publish/Member Member
dotnet publish -c Release -o publish/Vision Vision
```

## 🎯 開發規範

### 代碼風格
- 使用 C# 命名慣例
- 善用 Tools 庫的延伸方法
- 遵循 .NET 最佳實踐
- 偏好使用 async/await 模式
- 重視代碼可讀性和維護性

### 常用模式
- 使用 Tools 庫的 `"string".ToInt32()` 等延伸方法
- 使用 `DbConnectionPooling` 進行資料庫操作
- 使用 Redis 進行快取
- 使用 Avalonia 進行跨平台 UI 開發

### 代碼品質
- 使用有意義的變數名稱
- 適當的註解和文檔
- 遵循 SOLID 原則
- 重視錯誤處理和日誌記錄

## 🌐 平台支援

| 平台 | x64 | ARM64 | 狀態 |
|------|-----|-------|------|
| Windows | ✅ | ✅ | 完全支援 |
| macOS | ✅ | ✅ | 完全支援 |

## 🐛 常見問題

### 建置失敗
1. 檢查 .NET 版本 (需要 6.0+)
2. 執行 `dotnet restore`
3. 檢查 NuGet.config

### 資料庫連線問題
1. 確認 SQL Server 服務運行
2. 檢查連線字串
3. 確認資料庫存在

### Vision 應用問題
1. 檢查攝影機權限
2. 確認 QRCode 掃描功能
3. 檢查網路連線 (ZeroTier/Tailscale)

## 📝 待解決問題

- Vision 專案使用 WebView.Avalonia 套件，在 macOS 上無法正常運行
- 考慮採用混合架構：主應用保持 Avalonia + Blazor Server，攝影機功能使用 Blazor WASM
- Vision 專案需要優化 QRCode 掃描性能
- 考慮從 ZeroTier 改用 Tailscale 進行網路連線
- 需要完善 Windows 和 macOS 的相容性測試

## 🔄 版本控制

### 重要文件
- `.cursorrules` - Cursor 編輯器專案規則
- `.cursorignore` - Cursor 忽略文件清單
- `appsettings.json` - 各專案配置
- `NuGet.config` - NuGet 套件配置

### 忽略文件
專案已配置適當的 `.cursorignore`，忽略建置輸出、日誌、臨時文件等，提高 Cursor 分析性能。

## 📚 相關文檔

- [Tools 庫文檔](Tools/README.md)
- [Avalonia 官方文檔](https://docs.avaloniaui.net/)
- [Blazor Server 文檔](https://docs.microsoft.com/aspnet/core/blazor/hosting-models)

## 🤝 貢獻指南

1. Fork 專案
2. 創建功能分支
3. 提交變更
4. 推送到分支
5. 創建 Pull Request

## 📄 授權

[請填入授權信息]

---

*最後更新: 2025年9月*
