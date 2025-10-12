# FoodShare

一個基於 .NET 的跨平台食物分享應用程式，包含管理端、會員端和櫃檯端。

## 📋 專案概述

FoodShare 是一個食物分享解決方案，採用現代化的 .NET 技術堆疊，支援 Windows、macOS 平台。專案包含多個子應用程式和豐富的工具庫，提供從資料庫到前端 UI 的完整開發框架。

## 🏗️ 專案架構

### 主要應用程式

**多商家 SaaS 架構**

#### Manager（管理端）
- **技術**：Blazor Server
- **部署**：單一網站（Docker 容器）+ 一台 Funnel 節點電腦
- **數量**：1 個
- **網路架構**：
  - 後端不對外，透過 Tailscale 內網連線
  - 一台電腦作為 Tailscale Funnel 節點對外公開 HTTPS
  - 網址：`https://manager.tailxxxxx.ts.net`
- **登入權限**：UserId=1（Super User）和 ParentId=1（店家、平台員工）
- **功能**：
  - 管理所有店鋪、會員、系統設定
  - 提供 Vision 的 WebSocket endpoint（`wss://manager.tailxxxxx.ts.net/vision/ws`）
- **特色**：
  - 免購買 SSL 憑證（Tailscale Funnel 提供）

#### Member（會員端）
- **技術**：Blazor Server
- **部署**：單一網站（Docker 容器）+ 一台 Funnel 節點電腦
- **數量**：1 個
- **網路架構**：
  - 後端不對外，透過 Tailscale 內網連線
  - 一台電腦作為 Tailscale Funnel 節點對外公開 HTTPS
  - 網址：`https://member.tailxxxxx.ts.net`
- **登入權限**：會員帳號（ParentId=商家ID 或 會員ID）
- **功能**：
  - 瀏覽店家介紹
  - 會員註冊
  - 查看累積點數
  - 生成個人 QRCode
- **特色**：
  - 免購買 SSL 憑證（Tailscale Funnel 提供）
  - 無交易行為，純資訊展示
  - 行為單純，負載低

#### Vision（櫃檯端）- 彈性部署架構

**設計哲學**：
- **Web-based 優先**：所有介面都是 Razor 頁面
- **有瀏覽器就能用**：不限制硬體選擇
- **店家自由選擇**：無法預測店家喜好，提供最大彈性
- **模組化設計**：功能獨立不依賴，可自由選用組合
- **低耦合架構**：各頁面透過 Service 層協調，互不耦合，可獨立運作

**核心**：Vision（Blazor Server）

- 提供所有 Razor 頁面（`/display`, `/camera`, `/backend`, `/ads`）
- 本地 HTTPS server（自簽憑證）
- WebSocket 連線到 Manager
- 可選：控制 Webcam

**介面設計**：
- Vision 是 Blazor Server，所有頁面都由 Vision 提供
- **所有介面都是 Razor 頁面**（觸控友善、響應式）
- 可用任何有瀏覽器的設備存取
- Avalonia 只是顯示容器選項之一（提供更好的整合）

**顯示設備**：任意組合

1. **Avalonia WebView**（桌機程式）
   - 整合度高、可全螢幕、控制雙螢幕
   
2. **本機瀏覽器**（桌機）
   - 不需要 Avalonia、部署簡單
   
3. **平板**（iPad、Android 等）
   - 無線、彈性、觸控友善
   - **適合嫌雙螢幕線路繁雜的店家**

**掃描設備**：任選其一

1. **USB Webcam**：
   - .NET 控制 Webcam，透過 WebSocket 傳送影像
   - 前端 Razor 頁面用 Canvas 顯示
   
2. **平板內建攝影機**：
   - Razor 頁面使用 `getUserMedia` API
   - 透過 WebSocket 傳送掃描結果

**常見組合範例**：

| 方案 | 硬體 | 顯示 | 掃描 | 適合對象 |
|------|------|------|------|---------|
| 經濟型 | Mac mini + Webcam + 雙螢幕 | Avalonia | Webcam | 預算有限 |
| 簡化型 | Mac mini + Webcam + 雙螢幕 | 瀏覽器 | Webcam | 簡單部署 |
| 無線型 | Mac mini + 平板 1-2 台 | 平板 | 平板 | 嫌線路繁雜 |
| 混合型 | Mac mini + Webcam + 平板 | 混合 | Webcam | 彈性擴充 |

**Razor 頁面**（模組化設計）：

各頁面獨立運作，互不依賴，店家可自由選用組合：

- `/display` - 主螢幕（顧客看，交易資訊、掃描結果）
- `/camera` - 攝影機頁面（掃描 QRCode）
- `/backend` - 後台頁面（內嵌 Manager，店員操作）
- `/ads` - 廣告/活動頁面（選用，可放店內或店門口當數位看板）

**選用範例**：
- **小店基本配置**：
  - `/display`（顧客螢幕，整合掃描結果顯示）
  - `/backend`（店員螢幕，不給顧客看）
  - Webcam 掃描
- **中店標準配置**：
  - `/display`（顧客螢幕）
  - `/camera`（平板掃描）
  - `/backend`（店員螢幕或平板）
- **大店豪華配置**：
  - `/display`（櫃檯顧客螢幕）
  - `/camera`（平板掃描）
  - `/backend`（店員平板）
  - 多個 `/ads`（店內、店門口數位看板）
  - 多個平板連 Order 點餐系統（顧客自助點餐）

**共通說明**：
- **數量**：N 個（每店家至少一個）
- **認證機制**：設備 Token + 店員登入驗證
- **資料存取**：所有資訊都從 Manager 取得（不直接連接資料庫）
- **設計限制**：Vision 不能發展成點餐系統（避免顧客接入店內設備）

#### Order（點餐系統）- 未來規劃
- **技術**：Blazor Server（待規劃）
- **部署**：單一網站（Docker 容器）+ 一台 Funnel 節點電腦
- **數量**：1 個
- **網路**：對外公開，使用 Tailscale Funnel 提供 HTTPS
- **網址**：`https://order.tailxxxxx.ts.net`
- **用途**：顧客點餐、查看菜單、送出訂單
- **特色**：
  - 顧客用自己的手機操作，不接入店家設備
  - 訂單完成後傳送到 Vision 顯示或列印
  - 未來可發展成完整線上點餐系統

**會員 QRCode 設計**：
- QRCode 內容為加密 Token
- Token 包含：店家識別碼 + 會員識別碼（加密處理）
- 使用流程：
  1. 會員在 Member 網站生成 QRCode
  2. 到店消費時出示 QRCode
  3. Vision 掃描後透過 WebSocket 傳送到 Manager
  4. Manager 解密驗證，回傳會員資訊
  5. 店員輸入金額
  6. Manager 處理交易，累積點數到會員及介紹人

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
│   └── Entity/           # 資料實體類別 (含 Accounts.md 帳號系統規劃)
├── Common.Razor/         # 共用 Razor 組件庫
├── SQL/                  # 資料庫專案
│   ├── FoodShare_Core/
│   ├── FoodShare_Log/
│   └── FoodShare_User/
├── _Funnel/              # Tailscale Funnel 說明文件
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
- 遵循 KISS 原則 (Keep It Simple, Stupid) - 保持簡單，避免過度設計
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
- 預計改用 CefGlue 進行瀏覽器嵌入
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
