# Claude & Unity 入門：接水果（教學範例）

用 Unity 7（7000.0.0a23）與 Universal 3D 範本，請 Claude Code 一步一步做出「接水果」小遊戲的教學範例。每個步驟是一個 git tag，可以切到任何一步看當時的專案。

```
stage-0（範本）→ stage-1-basket → stage-2-fruit → stage-3-catch → stage-4-score → stage-5-polish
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

## stage-4-score：分數、生命與重新開始

tag：`stage-4-score`

提示原文：

> 最後把它變成完整的遊戲。請做一個 GameManager 管分數和生命：接到蘋果加 10 分、香蕉加 15 分，一開始有 3 條命，漏接水果或接到炸彈都扣 1 條，命用完就顯示 Game Over，按 R 用 SceneManager.LoadScene 重新開始。分數和生命不要用 static 存。
>
> 畫面上的文字用選單「GameObject > UI (Canvas) > Text - TextMeshPro」建立，再寫一支 ScoreUI 顯示分數、生命和 Game Over，遊戲裡的文字用英文。另外每過 15 秒讓水果掉得更頻繁一點，Game Over 之後就不要再生成。

新增或修改的檔案：

| 檔案 | 內容 |
|---|---|
| `Assets/Scripts/GameManager.cs` | 分數、生命、Game Over，Game Over 後按 R 重新載入場景 |
| `Assets/Scripts/ScoreUI.cs` | 把分數、生命與 Game Over 文字寫到三個 TextMeshPro 物件 |
| `Assets/Scripts/BasketController.cs` | 接到水果加分、接到炸彈扣命，改成呼叫 GameManager |
| `Assets/Scripts/FallingItem.cs` | 加上 Points 欄位；水果掉到地板以下算漏接 |
| `Assets/Scripts/FruitSpawner.cs` | 每 15 秒把間隔乘上 0.8（最短 0.4 秒），Game Over 後停止生成 |
| `Assets/Prefabs/Apple.prefab`、`Banana.prefab`、`Bomb.prefab` | Points 設為 10、15、0 |
| `Assets/Scenes/FruitCatcher.unity` | 新增 UI（Canvas、EventSystem）與 GameManager，接上各欄位的參照 |

分數和生命放在 GameManager 的一般欄位，不用 static，所以 `SceneManager.LoadScene` 重新載入場景時會一起歸零。生成出來的水果不在場景裡，沒辦法在 Inspector 拖參照，所以由 FruitSpawner 在生成時呼叫 `FallingItem.Setup` 把 GameManager 交給它。

Unity 7 的 TextMeshPro 已經包在 `com.unity.ugui` 套件裡，預設字型 `DefaultFont` 與 TMP Settings 都在套件內。第一次建立 TextMeshPro 文字時不會跳出「TMP Importer」視窗，`Assets` 底下也不會多出 `TextMesh Pro` 資料夾。

在編輯器確認：

- Hierarchy：根層多了 UI（Canvas、EventSystem）與 GameManager。Canvas 底下有 ScoreText、LivesText、GameOverText，GameOverText 預設是關閉的。
- 選 GameManager，Inspector 有 Start Lives 與 Score UI 欄位；選 Canvas，Score UI 的三個欄位都有接上。
- 選 Apple Prefab，Falling Item 的 Points 是 10；Banana 是 15。
- 按 Play，左上角是 `Score`，右上角是 `Lives`。漏接水果或接到炸彈各扣 1 條命，3 條命用完出現 `GAME OVER`，按 R 重新開始。

## stage-5-polish：燈光、後製、粒子與音效

tag：`stage-5-polish`

這一步分四次下提示，每次做完都進 Play Mode 確認 Console 沒有紅字。

提示原文（燈光與霧）：

> 請把 Directional Light 改成暖色並開啟柔和陰影，讓掉落的水果在地上有影子。再加一盞較弱的冷色補光，並開啟淡淡的霧，讓遠處的背景有遠近感。調整完截一張 Game 視窗的圖給我看。

提示原文（後製）：

> 請在 Global Volume 加上 Bloom、Tonemapping、Color Adjustments 和 Vignette，讓畫面顏色鮮豔一點，太陽和閃光有光暈。數值先用保守的設定，截圖給我看後再調整。

提示原文（粒子）：

> 請做一個果汁噴濺的粒子效果存成 Prefab，接到水果時在籃子的位置播放一次，顏色跟水果的顏色相同。接到炸彈時改播放火花和煙的粒子，並讓鏡頭輕微震動。

提示原文（音效）：

> 請幫接水果加上音效：接到水果、接到炸彈、Game Over 各一種。音效檔放在 Assets/Audio，用 Audio Source 播放，音量要能在 Inspector 調整。

新增或修改的檔案：

| 檔案 | 內容 |
|---|---|
| `Assets/Scenes/FruitCatcher.unity` | Directional Light 改暖色；新增 Fill Light（冷色補光）與 SoundEffects；開啟霧；Global Volume 改用新的 Volume Profile；Main Camera 加 CameraShake；Basket 與 GameManager 接上特效與音效的參照 |
| `Assets/Settings/FruitCatcherVolumeProfile.asset` | 由範本的 `SampleSceneProfile` 複製，加上 Color Adjustments，調整 Bloom 與 Vignette |
| `Assets/Prefabs/JuiceSplash.prefab` | 果汁噴濺的 Particle System，顏色在播放時設成水果的顏色 |
| `Assets/Prefabs/BombBlast.prefab` | 煙（根物件）加火花（子物件 Sparks）兩個 Particle System |
| `Assets/Scripts/CameraShake.cs` | 掛在 Main Camera，呼叫 `Shake` 讓鏡頭短暫晃動 |
| `Assets/Scripts/SoundEffects.cs` | 用同一個 Audio Source 播放三種音效，各有音量欄位 |
| `Assets/Scripts/BasketController.cs` | 接到水果播果汁與音效，接到炸彈播爆炸、震動鏡頭與音效 |
| `Assets/Scripts/GameManager.cs` | Game Over 時播放音效 |
| `Assets/Audio/Catch.wav`、`Bomb.wav`、`GameOver.wav` | 三個音效檔 |
| `CLAUDE.md` | 資料夾表加上 `Assets/Audio` |

範本原本的 `SampleSceneProfile.asset` 沒有改動。CLAUDE.md 規定 `Assets/Settings` 照原樣保留，所以複製一份 `FruitCatcherVolumeProfile.asset` 再修改，讓 Global Volume 改用它。範本的 Directional Light 本來就開著柔和陰影（Soft Shadows），水果也本來就有影子，這一步只改了顏色與強度。

粒子用 URP 套件內建的 `ParticlesUnlit` 材質，所以沒有新增 .mat 檔。兩個粒子 Prefab 播完會自己刪除（Stop Action 設為 Destroy），不會在 Hierarchy 裡累積。

三個音效檔是用程式合成的 16 位元單聲道 44.1 kHz WAV：接到水果是兩個上升的短音，炸彈是低頻的「咚」加上雜訊，Game Over 是三個下降的音。沒有使用任何外部素材，授權跟這個專案一樣是 MIT。

在編輯器確認：

- Hierarchy：根層 Directional Light 後面多了 Fill Light，GameManager 後面多了 SoundEffects。
- 選 Directional Light，Light 的顏色是淡橘色，Shadow Type 是 Soft Shadows。
- 選單 Window > Rendering > Lighting，Environment 分頁的 Fog 有勾選。
- 選 Global Volume，Profile 是 FruitCatcherVolumeProfile，裡面有 Tonemapping、Bloom、Vignette、Color Adjustments。
- Project 視窗：`Assets/Prefabs` 多了 JuiceSplash 與 BombBlast，`Assets/Audio` 有三個 .wav。
- 選 SoundEffects，Audio Source 的 Volume 與 Sound Effects 的三個音量欄位都可以調。
- 按 Play：接到水果時籃子上方噴出同色的果汁並有音效；接到炸彈時出現火花和煙、鏡頭晃一下；Game Over 時播放下降的音效。

提示可以怎麼改：照原文做時，下面幾處需要 Claude 自己判斷，或要多補一句才不會誤會。

- 燈光與霧：範本的 Directional Light 本來就開著柔和陰影，「並開啟柔和陰影」改成「確認柔和陰影有開」比較準確。
- 後製：場景的背景是一面平板，看不到太陽，可以拿掉「太陽和」，或改成「亮的地方有一點光暈」。「截圖給我看後再調整」會讓 Claude 停下來等你回覆，想一次做完就說明先用保守值往下做。
- 後製：Global Volume 的 Profile 放在 `Assets/Settings`，和 CLAUDE.md 的「照原樣保留」衝突。這次是複製一份再改；也可以在 CLAUDE.md 寫明 Volume Profile 要複製後再改。
- 粒子：原文只要求果汁存成 Prefab，可以補一句「火花和煙也存成 Prefab，放在 Assets/Prefabs」。
- 音效：原文沒說音效從哪裡來，可以補一句「音效檔用程式合成 .wav，不要下載外部素材」，避免用到授權不明的素材。「音量要能在 Inspector 調整」沒說是整體還是各自調，這次兩種都做了。
