### 📚 單字卡學習助手

這是一個基於 C# WinForms 開發的個人化單字學習工具，旨在幫助使用者高效、直覺地記憶單字。除了基礎的單字播放功能外，亦整合了自動輪播、隨機測試與搜尋系統。

#### 核心功能

1. 單字卡輪播：支援自動與手動模式，可設定隱藏中文解釋以進行自主測驗。

2. 多媒體互動：整合 Windows Media Player，即時播放單字發音。

3. 靈活編輯：支援單字資料的新增與修改，並自動存檔於 WordCards.txt。

4. 隨機測試 (Shuffle)：提供「隨機打亂」功能，打破固定順序，提升記憶深度。

5. 即時還原 (Reset)：支援一鍵還原至原始單字排序，確保資料管理的靈活性。

6. 智慧搜尋：支援透過「單字」或「中文解釋」關鍵字即時篩選，快速定位目標單字。

7. 便捷操作：整合快速鍵系統，單手即可完成操作。
   - 快捷鍵說明：

   - 方向鍵：上/左 -> 上一個單字，下/右 -> 下一個單字
   
   - enter：切換到下一個並自動播放發音

   - 空白鍵：重複播放目前單字發音

#### 視窗截圖

- 一開始的畫面，點擊左方的單字後會發音，並顯示出該單字的資訊。

<img width="2013" height="840" alt="image" src="https://github.com/user-attachments/assets/4af6ca88-124a-480b-8324-6a5ff4d0c058" />

- 按下play之後會往下撥放單字並發音，按下stop之後會暫停撥放。

<img width="1997" height="836" alt="image" src="https://github.com/user-attachments/assets/c71c6e12-590a-4ad3-bff6-5cbad5c54449" />

- 勾選隱藏中文解釋後，解釋會隱藏起來，按下空白見或是取消勾選隱藏中文解釋，解釋就會顯示出來。

<img width="1995" height="837" alt="image" src="https://github.com/user-attachments/assets/fc549df1-efd9-4556-960d-91d4f9b225b0" />

- 按下隨機打亂之後，單字順序會隨機重新排順序。

<img width="1995" height="834" alt="image" src="https://github.com/user-attachments/assets/2d5b6784-a58b-4b1b-b74d-0f9ec5e2490f" />

- 按下還原順序之後，單字會按照原本排列的順序呈現。

<img width="1995" height="838" alt="image" src="https://github.com/user-attachments/assets/59ec5532-b9ba-4fac-83c3-f79e1fa54063" />

- 在搜尋單字中打入字母，會在左側顯示對應的單字。

<img width="1988" height="841" alt="image" src="https://github.com/user-attachments/assets/8b016f05-50a4-4c67-ac8a-e784e320a469" />
