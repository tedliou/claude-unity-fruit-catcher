# Claude & Unity 入門：接水果（教學範例）

用 Unity 7（7000.0.0a23）與 Universal 3D 範本，請 Claude Code 一步一步做出「接水果」小遊戲的教學範例。每個步驟是一個 git tag，可以切到任何一步看當時的專案。

```
stage-0（範本）→ stage-1-basket → stage-2-fruit → stage-3-catch → stage-4-score
```

## 怎麼開

1. 用 Unity Hub 或 Unity CLI 以 7000.0.0a23 開啟這個資料夾。第一次開會重新產生 `Library/` 與 `*.gen.csproj` 等檔案，需要幾分鐘。
2. 開啟 `Assets/Scenes/FruitCatcher.unity`，按 Play。
3. 方向鍵或 A／D 左右移動籃子。

切到某一步：

```powershell
git checkout stage-2-fruit
```

## 專案規則

寫在 [CLAUDE.md](CLAUDE.md)：分支規則、資料夾、命名與程式規則。Claude Code 每次開工都會讀它。

## stage-1-basket：場景與會動的籃子

tag：`stage-1-basket`

提示原文：

> 幫我開始做接水果遊戲的第一步。先把範本附的 TutorialInfo 資料夾、Readme 和 SampleScene 刪掉，主場景改叫 Assets/Scenes/FruitCatcher.unity，範本原本的攝影機、燈光和 Global Volume 留著。
>
> 場景裡放一塊綠色地板、一面天空藍的背景，再用圓柱和球做兩棵樹，最後放一個木頭色的籃子。物件請照 CLAUDE.md 的規則分組和命名，直接存在場景裡，不要寫一鍵產生場景的腳本。然後寫一支 BasketController，用 Input System 讀方向鍵和 A／D 讓籃子左右移動，不能跑出畫面，速度要能在 Inspector 調。

新增或修改的檔案：

| 檔案 | 內容 |
|---|---|
| `Assets/Scenes/FruitCatcher.unity` | 由 SampleScene 改名，加上 Environment 與 Gameplay 兩組物件 |
| `Assets/Scripts/BasketController.cs` | 讀鍵盤、左右移動、限制在畫面內 |
| `Assets/Materials/Basket.mat`、`Ground.mat`、`Background.mat` | URP Lit 材質 |
| 刪除 `Assets/TutorialInfo/`、`Assets/Readme.asset`、`Assets/Scenes/SampleScene.unity` | 範本附的說明 |

在編輯器確認：

- Hierarchy：Main Camera、Directional Light、Global Volume、Environment（Ground、Background、TreeLeft、TreeRight）、Gameplay（Basket）。
- 選 Basket，Inspector 裡 Basket Controller 有 Speed 欄位。
- 按 Play，方向鍵或 A／D 移動籃子，籃子停在畫面左右邊緣。

## stage-2-fruit：會掉下來的水果與炸彈

tag：`stage-2-fruit`

提示原文：

> 接下來讓東西從天上掉下來。請做蘋果、香蕉、炸彈三個 Prefab，用基本形狀加材質就好，蘋果紅色、香蕉黃色、炸彈黑色，都要有 Rigidbody 讓它受重力掉落，也要有 Collider。
>
> 再做一個 FruitSpawner 放在 Gameplay 底下，每隔一段時間在畫面上方隨機的 X 位置生成其中一個，間隔時間要能在 Inspector 調。東西掉到地板以下就刪掉，不要一直累積。

新增或修改的檔案：

| 檔案 | 內容 |
|---|---|
| `Assets/Scripts/FallingItem.cs` | 掛在每個掉落物上，掉到地板以下就刪除自己 |
| `Assets/Scripts/FruitSpawner.cs` | 依間隔時間在隨機 X 生成 Prefab |
| `Assets/Prefabs/Apple.prefab`、`Banana.prefab`、`Bomb.prefab` | 基本形狀、材質、Rigidbody、Collider、FallingItem |
| `Assets/Materials/Apple.mat`、`Banana.mat`、`Bomb.mat` | 與 Prefab 同名的材質 |
| `Assets/Scenes/FruitCatcher.unity` | Gameplay 底下新增 FruitSpawner |

地板（Ground）沒有 Collider，所以東西會穿過地板往下掉，低於 Fall Limit 就被刪除。這一步的籃子還是實心的 Box Collider，掉到籃子上的東西會停在上面，stage-3 把它改成 Trigger 後才會「接住」。

在編輯器確認：

- Project 視窗：`Assets/Prefabs` 有三個 Prefab，`Assets/Materials` 有六個材質。
- 選 Apple Prefab，Inspector 有 Sphere Collider 與 Rigidbody。
- 選 FruitSpawner，Inspector 有 Prefabs 清單、Spawn Interval、Spawn Height、Spawn Range X。
- 按 Play，水果和炸彈會一個個掉下來，掉出畫面後從 Hierarchy 消失。

## stage-3-catch：用籃子接住

tag：`stage-3-catch`

提示原文：

> 現在要讓籃子可以接東西。請把籃子的 Box Collider 改成 Is Trigger，再加一個 Is Kinematic 的 Rigidbody，用 OnTriggerEnter 判斷有沒有接到。
>
> 蘋果和香蕉的 Tag 設成 Fruit，炸彈設成 Bomb。接到的東西要消失，先用 Debug.Log 在 Console 印出接到了什麼就好，分數之後再做。

新增或修改的檔案：

| 檔案 | 內容 |
|---|---|
| `Assets/Scripts/BasketController.cs` | 加上 `OnTriggerEnter`，依 Tag 印出 log 並刪除接到的物件 |
| `Assets/Prefabs/Apple.prefab`、`Banana.prefab` | Tag 設為 Fruit |
| `Assets/Prefabs/Bomb.prefab` | Tag 設為 Bomb |
| `Assets/Scenes/FruitCatcher.unity` | Basket 的 Box Collider 勾 Is Trigger，加 Rigidbody（Is Kinematic） |
| `ProjectSettings/TagManager.asset` | 新增 Fruit、Bomb 兩個 Tag |

為什麼籃子要加 Rigidbody：兩個 Collider 之間要觸發 `OnTriggerEnter`，至少一方要有 Rigidbody。水果本身有 Rigidbody，所以這裡其實不加也會觸發；加上 Is Kinematic 的 Rigidbody 是讓移動中的 Trigger 由物理系統正確追蹤，而且不會被重力拉下去。

在編輯器確認：

- 選 Basket，Inspector 的 Box Collider 勾著 Is Trigger，下面多了 Rigidbody，Is Kinematic 勾起。
- 選 Apple Prefab，Inspector 上方 Tag 是 Fruit。
- 按 Play 接水果，Console 出現 `Caught Apple(Clone)` 之類的訊息。
