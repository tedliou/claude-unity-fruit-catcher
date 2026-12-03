# 專案規則

Unity 7（7000.0.0a23）、Universal 3D 範本的接水果教學範例。

## Git

- main 不直接改。每個修改開一個分支，做完再合回 main。

## 資料夾

新增檔案前先照下表決定放哪裡，不要自己開新的資料夾。

| 資料夾 | 放什麼 |
|---|---|
| `Assets/Scenes` | 場景 |
| `Assets/Scripts` | 所有 C# 腳本，不分子資料夾 |
| `Assets/Prefabs` | Prefab |
| `Assets/Materials` | 材質 |
| `Assets/Audio` | 音效檔（.wav） |
| `Assets/Settings` | 範本自帶的設定，照原樣保留 |

## 命名

- 檔名、資料夾、場景物件名稱都用英文 PascalCase，不用空格。
- 一個 .cs 檔只放一個類別，檔名等於類別名稱。
- Prefab 和它用的材質同名（`Apple.prefab`、`Apple.mat`），靠資料夾區分。

## 程式

- 不要用 static 欄位存分數與生命，放在場景裡的 GameManager 元件上。
- 輸入用 Input System（`UnityEngine.InputSystem`），不要用舊的 `Input` 類別。
