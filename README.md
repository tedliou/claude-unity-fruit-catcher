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
