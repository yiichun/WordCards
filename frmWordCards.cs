using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace WordCards
{
    public partial class frmWordCards : Form
    {
        ///<summary>
        ///單字清單
        ///</summary>
        WordCollection _WordList = new WordCollection();
        ///<summary>
        ///Windows Media Player 播放器
        ///</summary>
        WindowsMediaPlayer wmp = new WindowsMediaPlayer();
        string strWordFile = "WordCards.txt"; // 單字檔名
        ///<summary>
        ///是否自動播放
        ///</summary>
        bool isPlay = false;

        public frmWordCards()
        {
            InitializeComponent();
        }

        ///<summary>
        ///顯示單字
        ///</summary>
        ///<param name="word">單字物件</param>
        private void ShowWord(WordItem word)
        {
            txtWord.Text = word.Word;
            txtPhonogram.Text = word.Phonogram;

            // 判斷是否勾選隱藏
            if (chkHideExplain.Checked)
            {
                txtExplain.Text = "【已隱藏中文，請按Space或點選此處顯示答案】";
            }
            else
            {
                txtExplain.Text = word.Explain;
            }
        }

        ///<summary>
        ///將單字加入到播放清單
        ///</summary>
        private void UpdateWordList()
        {
            lstWordList.BeginUpdate(); // 開始更新
            lstWordList.Items.Clear();
            foreach (WordItem item in this._WordList)
            {
                lstWordList.Items.Add(item);
            }
            lstWordList.EndUpdate(); // 結束更新
        }

        ///<summary>
        ///播放單字音檔
        ///</summary>
        ///<param name="word">單字物件</param>
        private void PlayWord(WordItem word)
        {
            // 判斷音效檔是否存在
            if (File.Exists(word.SoundPath))
            {
                // 播放單字音檔
                wmp.URL = word.SoundPath;
                wmp.settings.autoStart = false;
                wmp.settings.mute = false;
                wmp.controls.play();
            }
            else
                tsslMessage.Text = $"找無 {word.SoundPath} 音效檔";
        }

        private void frmWordCards_Load(object sender, EventArgs e)
        {
            string[] lines;
            // 若單字檔存在
            if (File.Exists(strWordFile))
            {
                lines = File.ReadAllLines(strWordFile, Encoding.UTF8);
            }
            else
            {
                MessageBox.Show($"找不到單字檔\n{strWordFile}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            // 載入單字檔
            this._WordList.LoadFromStringArray(lines);
            if (this._WordList.Count > 0)
            {
                // 更新單字清單
                UpdateWordList();
                // 預設選取第一個項目
                lstWordList.SelectedIndex = 0;
                // 顯示第一個單字
                this.ShowWord(_WordList[0]);
                tsslMessage.Text = $"單字數量：{_WordList.Count}";
            }
        }

        ///<summary>
        ///播放目前選取的單字
        ///</summary>
        private void PlaySelectedWord()
        {
            // 判斷目前選的項目是否為空
            if (lstWordList.SelectedItem != null)
            {
                // 取得目前選取的單字索引
                int idx = lstWordList.SelectedIndex;
                // 顯示單字
                ShowWord(_WordList[idx]);
                // 播放單字的發音
                PlayWord(_WordList[idx]);
            }
        }

        /// <summary>
        /// 【重要修正】當清單索引改變時（不論滑鼠點或鍵盤按），即時更新單字顯示與發音
        /// </summary>
        private void lstWordList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstWordList.SelectedItem != null)
            {
                if (lstWordList.SelectedItem.ToString().Length != 0)
                {
                    // 顯示目前單字（不自動發音，避免鍵盤連續移動時聲音卡死。如需移動就發音，可改為 PlaySelectedWord();）
                    ShowWord(_WordList[lstWordList.SelectedIndex]);
                }
            }
        }

        private void lstWordList_Click(object sender, EventArgs e)
        {
            // 判斷是否自動播放
            if (isPlay == true)
                btnAutoPlay.PerformClick(); // 點擊自動播放按鈕

            // 點擊時強制播放聲音
            if (lstWordList.SelectedItem != null && lstWordList.SelectedItem.ToString().Length != 0)
            {
                PlaySelectedWord();
            }
        }

        ///<summary>
        ///將單字清單的選項移到下一個
        ///</summary>
        private void NextWordList()
        {
            lstWordList.Focus();
            if (lstWordList.SelectedIndex + 1 >= lstWordList.Items.Count)
                lstWordList.SelectedIndex = 0;
            else
                lstWordList.SelectedIndex++;

            int lstRows = lstWordList.Height / lstWordList.GetItemHeight(0);
            if (lstWordList.SelectedIndex >= lstRows / 2)
                lstWordList.TopIndex = lstWordList.SelectedIndex - lstRows / 2;
        }

        private void timPlayer_Tick(object sender, EventArgs e)
        {
            NextWordList();
            PlaySelectedWord();
        }

        private void btnAutoPlay_Click(object sender, EventArgs e)
        {
            lstWordList.Focus();
            if (isPlay == false)
            {
                btnAutoPlay.Text = "Stop";
                isPlay = true;
                PlaySelectedWord();
                timPlayer.Start();
            }
            else
            {
                btnAutoPlay.Text = "Play";
                isPlay = false;
                timPlayer.Stop();
            }
        }

        private void frmWordCards_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (isPlay == true)
                return;
            switch (e.KeyChar)
            {
                case (char)Keys.Return:
                    NextWordList();
                    PlaySelectedWord();
                    e.Handled = true;
                    break;
                case (char)Keys.Space:
                    if (lstWordList.SelectedIndex >= 0)
                    {
                        PlaySelectedWord();
                    }
                    e.Handled = true;
                    break;
            }
        }

        private void lstWordList_DoubleClick(object sender, EventArgs e)
        {
            if (lstWordList.SelectedIndex < 0) return;

            lstWordList.Focus();
            int idx = lstWordList.SelectedIndex;
            frmEditWord edit = new frmEditWord(_WordList[idx]);
            DialogResult result = edit.ShowDialog(this);
            if (result == DialogResult.Yes)
            {
                PlaySelectedWord();
                _WordList.SaveToFile(strWordFile);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (lstWordList.Items.Count == 0) return base.ProcessCmdKey(ref msg, keyData);

            int currentIndex = lstWordList.SelectedIndex;

            switch (keyData)
            {
                case Keys.Left:
                case Keys.Up:
                    if (currentIndex > 0)
                    {
                        lstWordList.SelectedIndex = currentIndex - 1;
                    }
                    return true;

                case Keys.Right:
                case Keys.Down:
                    if (currentIndex < lstWordList.Items.Count - 1)
                    {
                        lstWordList.SelectedIndex = currentIndex + 1;
                    }
                    return true;

                case Keys.E:
                    if (currentIndex >= 0)
                    {
                        lstWordList_DoubleClick(this, EventArgs.Empty);
                    }
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void chkHideExplain_CheckedChanged(object sender, EventArgs e)
        {
            if (lstWordList.SelectedIndex >= 0)
            {
                ShowWord(_WordList[lstWordList.SelectedIndex]);
            }
        }

        private void txtExplain_Click(object sender, EventArgs e)
        {
            if (lstWordList.SelectedIndex >= 0 && chkHideExplain.Checked)
            {
                txtExplain.Text = _WordList[lstWordList.SelectedIndex].Explain;
            }
        }

        private void btnShuffle_Click(object sender, EventArgs e)
        {
            if (_WordList.Count <= 1) return;

            // 使用原有的 _WordList 內容進行 Fisher-Yates 隨機打亂演算法
            Random rand = new Random();
            int n = _WordList.Count;
            while (n > 1)
            {
                n--;
                int k = rand.Next(n + 1);
                // 交換資料
                WordItem value = _WordList[k];
                _WordList[k] = _WordList[n];
                _WordList[n] = value;
            }

            // 重新載入到 ListBox
            UpdateWordList();
            // 預設選回第一個
            lstWordList.SelectedIndex = 0;
            ShowWord(_WordList[0]);

            tsslMessage.Text = $"單字順序已成功打亂！";
        }

        private void btnResetOrder_Click(object sender, EventArgs e)
        {
            // 防呆：如果檔案突然被刪除
            if (!File.Exists(strWordFile))
            {
                MessageBox.Show("找不到單字原始檔案，無法還原！", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 直接重新讀取檔案中的原始順序
            string[] lines = File.ReadAllLines(strWordFile, Encoding.UTF8);
            this._WordList.LoadFromStringArray(lines);

            // 重新更新到介面
            UpdateWordList();

            // 預設選回第一個
            if (lstWordList.Items.Count > 0)
            {
                lstWordList.SelectedIndex = 0;
                ShowWord(_WordList[0]);
            }

            tsslMessage.Text = $"單字已成功還原為原始順序！";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            lstWordList.BeginUpdate();
            lstWordList.Items.Clear();

            foreach (WordItem item in this._WordList)
            {
                // 只要單字或中文解釋包含關鍵字就顯示出來
                if (string.IsNullOrEmpty(keyword) ||
                    item.Word.ToLower().Contains(keyword) ||
                    item.Explain.ToLower().Contains(keyword))
                {
                    lstWordList.Items.Add(item);
                }
            }
            lstWordList.EndUpdate();

            // 搜尋完自動選取篩選後的第一個項目
            if (lstWordList.Items.Count > 0)
            {
                lstWordList.SelectedIndex = 0;
            }
            else
            {
                txtWord.Text = "";
                txtPhonogram.Text = "";
                txtExplain.Text = "找不到符合的單字";
            }
        }
    }
}