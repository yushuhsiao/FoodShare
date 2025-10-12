帳號系統規劃

## 樹狀結構

```mermaid
graph TD
    Root["UserId=1, ParentId=0<br/>Super User - 開發者"]
    
    Root --> MerchantA["店家A<br/>ParentId=1"]
    Root --> MerchantB["店家B<br/>ParentId=1"]
    Root --> MerchantC["店家C<br/>ParentId=1"]
    Root --> Staff["平台員工<br/>ParentId=1<br/>客服或管理人員"]
    
    MerchantA --> MemberA1["會員A1<br/>ParentId=店家A<br/>直接註冊"]
    MerchantA --> MemberA2["會員A2<br/>ParentId=店家A<br/>直接註冊"]
    MerchantA --> ClerkA["店員甲<br/>ParentId=店家A<br/>委派帳號"]
    
    MemberA1 --> MemberA1_1["會員A1-1<br/>ParentId=會員A1<br/>被A1推薦"]
    MemberA1 --> MemberA1_2["會員A1-2<br/>ParentId=會員A1<br/>被A1推薦"]
    
    MemberA1_1 --> MemberA1_1_1["會員A1-1-1<br/>ParentId=會員A1-1<br/>被A1-1推薦"]
    
    MerchantB --> MemberB1["會員B1<br/>ParentId=店家B<br/>直接註冊"]
    MerchantB --> ClerkB["店員乙<br/>ParentId=店家B<br/>委派帳號"]
    
    MemberB1 --> MemberB1_1["會員B1-1<br/>ParentId=會員B1<br/>被B1推薦"]
    
    style Root fill:#ff6b6b,stroke:#c92a2a,stroke-width:3px,color:#fff
    style MerchantA fill:#4dabf7,stroke:#1971c2,stroke-width:2px,color:#fff
    style MerchantB fill:#4dabf7,stroke:#1971c2,stroke-width:2px,color:#fff
    style MerchantC fill:#4dabf7,stroke:#1971c2,stroke-width:2px,color:#fff
    style Staff fill:#9775fa,stroke:#5f3dc4,stroke-width:2px,color:#fff
    style MemberA1 fill:#51cf66,stroke:#2f9e44,stroke-width:2px
    style MemberA2 fill:#51cf66,stroke:#2f9e44,stroke-width:2px
    style MemberB1 fill:#51cf66,stroke:#2f9e44,stroke-width:2px
    style MemberA1_1 fill:#51cf66,stroke:#2f9e44,stroke-width:2px
    style MemberA1_2 fill:#51cf66,stroke:#2f9e44,stroke-width:2px
    style MemberB1_1 fill:#51cf66,stroke:#2f9e44,stroke-width:2px
    style MemberA1_1_1 fill:#51cf66,stroke:#2f9e44,stroke-width:2px
    style ClerkA fill:#ffd43b,stroke:#fab005,stroke-width:2px
    style ClerkB fill:#ffd43b,stroke:#fab005,stroke-width:2px
```

## 層級說明

- **第0層**: UserId=1 (ParentId=0) - 唯一的根節點
- **第1層**: ParentId=1 - 店家或平台員工
- **第2層**: ParentId=店家ID - 會員或店員
- **第3層+**: ParentId=會員ID - 被推薦的會員（可無限延伸）

## 特性

### 樹狀結構的雙重用途

**1. 會員推薦關係**
- 會員可以推薦其他會員
- 會員只能在所屬店家內推薦
- 推薦關係用於計算獎勵分潤

**2. 組織管理階層**
- 員工之間有上下層管理關係
- 店家組織：店家 → 店長 → 店員
- 平台組織：Super User → 客服主管 → 小組長 → 客服
- 管理階層用於權限委派和管理範圍

## 資料庫實體對應

### 資料庫分層設計

**FoodShare_User 資料庫**：
- [`Users`](Users.cs) - 帳號主表（減少異動頻率）
- [`UserDetail`](UserDetail.cs) - 使用者詳細資料（允許頻繁異動）
- [`UserHierarchy`](UserHierarchy.cs) - 階層關係（可重建）
- [`UserRole`](UserRole.cs) - 權限角色
- [`UserPassword`](UserPassword.cs) - 當前密碼
- [`UserPasswordHistory`](UserPasswordHistory.cs) - 密碼歷史

**FoodShare_Log 資料庫**：
- [`LoginHistory`](LoginHistory.cs) - 登入歷史記錄
- 只允許 INSERT，不可修改或刪除

---

### [Users](Users.cs) 表（主要帳號資料）

**說明**：
- 帳號主表，減少異動頻率
- `ParentId` 記錄直接父節點，實現樹狀結構
- UserId=1 的 ParentId = 0（唯一特例）
- `IsAdmin = true` → 商家實體帳號（不可登入，擁有帳務資料）
- `IsAdmin = false` → 可登入的操作帳號（店長、員工、會員、平台員工）
- `Status` 控制帳號是否可用 (Created/Active/Disabled/Delete)
- `UserName` 唯一性由程式判定（非資料庫約束）
- `CreatedBy` / `ModifiedBy` 記錄建立和修改者，用於稽核追蹤

### [UserHierarchy](UserHierarchy.cs) 表（Closure Table - 祖先關係表）

**設計模式**：Closure Table（類似 Materialized Path，但全部展開）

**說明**：
- 記錄每個節點到所有祖先的關係，方便快速查詢
- 一個 UserId 會有多筆記錄，分別指向不同層級的祖先
- `Depth` 表示與祖先的距離 (1=父, 2=祖父, 3=曾祖父...)

**範例**：UserId=1000 路徑為 `1 → 2 → 10 → 100 → 1000`
- Id=1000, ParentId=100, Depth=1 (直接父節點)
- Id=1000, ParentId=10, Depth=2 (祖父)
- Id=1000, ParentId=2, Depth=3 (曾祖父-店家A)
- Id=1000, ParentId=1, Depth=4 (根節點)

**優點**：
- ✅ 快速查詢某店家下的所有會員（不需遞迴）
- ✅ 方便計算推薦獎勵分潤（JOIN 即可取得所有受益人）

**維護策略**：
- **衍生資料，可重建**（來源是 [`Users`](Users.cs)`.ParentId`）
- 新增/修改會員時需要同步更新
- 如果資料不一致，可以刪除後重建

### [UserRole](UserRole.cs) 表（權限/功能定義）

**重要觀念**：
- Role 用來定義可操作的項目/功能/權限
- 身份透過樹狀結構位置判斷（ParentId + IsAdmin）
- 一個帳號可以有多個 Role

**Role 範例**（功能導向）：
- `ManageStore`, `OperateCounter`, `ViewReports`, `ManageMembers`, `ManageStaff`, `ViewAllStores`

### [UserPassword](UserPassword.cs) 表（當前密碼）

**設計說明**：
- 每個使用者只有一筆記錄（當前有效密碼）
- `Encrypt` 欄位記錄使用的加密演算法編號（亂數決定）
- 即使相同密碼，不同使用者會產生不同的 CipherText
- `ExpireTime` 可用於強制定期更換密碼

### [UserPasswordHistory](UserPasswordHistory.cs) 表（密碼歷史記錄）

**設計說明**：
- 與 [`UserPassword`](UserPassword.cs) 相同結構
- 主鍵為 `(UserId, CreateTime)` 組合
- 使用者更改密碼時，舊密碼移至此表
- 用於防止重複使用近期密碼、稽核變更歷史

### [UserDetail](UserDetail.cs) 表（使用者詳細資料）

**設計說明**：
- 儲存可頻繁異動的額外資訊
- 與 [`Users`](Users.cs) 主表分離，避免主表頻繁更新
- 聯絡資訊（Email, Phone）、備註等可變動資料都放這裡
- **1:0 關係**：不強制要求，可以沒有額外資訊

### [LoginHistory](LoginHistory.cs) 表（登入歷史記錄）

**設計說明**：
- **只允許 INSERT**，不可修改或刪除
- 記錄所有登入行為（成功和失敗）
- 記錄登入時間、IP、來源（Manager/Member/Vision）、失敗原因等
- 用於安全性稽核、異常偵測、追蹤暴力破解攻擊

## 登入安全機制（Redis）

### LastLoginTime（最後登入時間）

**儲存位置**：Redis

**設計說明**：
- 登入成功時更新至 Redis
- 避免頻繁查詢 LoginHistory 表造成 logdb 負擔
- 快取策略，不需要永久保存

### LoginFailCount（登入失敗次數）

**儲存位置**：Redis（帶過期時間）

**防護機制**：
- 登入失敗時，遞增失敗次數
- 登入成功時，清除失敗次數
- 失敗次數超過閾值（例如：5次），暫時無法登入
- 自動解鎖：等待 Redis key 過期（例如：15分鐘後）

**優點**：
- ✅ 高效能：Redis 處理高頻讀寫
- ✅ 自動解鎖：利用 Redis TTL 機制
- ✅ 降低資料庫負擔：不需要在資料庫表中維護這些臨時資料
- ✅ 分散式友善：多個伺服器共用 Redis，狀態一致

**Redis Key 範例**：
- `user:lastlogin:{userId}` - 最後登入時間
- `user:loginfail:{userId}` - 登入失敗次數（TTL: 15分鐘）

## 系統特性說明

### 密碼找回機制

**Admin 帳號**：
- 不提供找回機制
- 由具有權限的人員處理

**會員帳號**：
- 沒有額外資訊（UserDetail）時，無找回密碼機制
- 有 Email/Phone 時，可透過驗證碼找回

### Session 管理

**多端登入**：
- 允許重複登入
- 同一帳號可在多個裝置同時登入
- 使用現有的 `RedisTicketStore` 管理 Session

### 各系統登入權限

> 詳細的系統架構和部署說明請參考 [README.md](../../../README.md)

**登入判斷邏輯**：
- **Manager**：`UserId = 1` 或 `ParentId = 1`
- **Member**：`ParentId != 0 && ParentId != 1`（非根節點、非第一層）
- **Vision**：有 `OperateCounter` 等相關 Role 的帳號

### 跨商家會員識別

**設計概念**：
- 同一客人可以到不同店家消費
- 只要客人願意，系統可以識別為同一個人
- 用途：商店聯合舉辦優惠時可以使用

**實作方式**：（待規劃）
- 可能透過 Email/Phone 識別
- 或是提供跨商家綁定機制

## 待規劃項目

### 商家資料管理

**問題**：
- `IsAdmin=true` 的商家帳號不能登入
- 商家資料（名稱、Logo、營業資訊、系統設定等）需要管理

**可能解決方案**：
- 建立獨立的 `Merchants` 表
- 或是擴充 `UserDetail` 處理商家專用資料
- 由店長帳號管理商家資料

### 會員 QRCode

**QRCode 內容**：
- Funnel 網址 + 加密 Token
- 例如：`https://foodshare.tailxxxxx.ts.net/checkin?token=xxx`
- Token 包含：店家識別碼 + 會員識別碼（加密處理）

**優點**：
- ✅ Vision 掃描後可直接識別會員和所屬商家
- ✅ 加密保護資料安全
- ✅ 可加入時效性驗證（防止 QRCode 被盜用）
- ✅ 不需要額外的 QRCode 管理表（動態生成即可）

### 會員推薦機制

**需要規劃**：
- 推薦碼如何生成和儲存
- 新會員註冊時如何指定介紹人
- 推薦獎勵計算和發放

