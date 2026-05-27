using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WordCards
{
    public partial class frmEditWord : Form
    {
        public WordItem Word { get; set; } = null;
        public frmEditWord(WordItem word)
        {
            InitializeComponent();

            this.Word = word;
            txtWord.Text = word.Word;
            txtPhonogram.Text = word.Phonogram;
            txtSoundPath.Text = word.SoundPath;
            txtExplain.Text = word.Explain;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 防呆機制：單字不能為空
            if (string.IsNullOrWhiteSpace(txtWord.Text))
            {
                MessageBox.Show("英文單字欄位不可為空白！", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None; // 阻止視窗關閉
                return;
            }

            // 儲存單字
            Word.Word = txtWord.Text.Trim();
            Word.Phonogram = txtPhonogram.Text.Trim();
            Word.SoundPath = txtSoundPath.Text.Trim();
            Word.Explain = txtExplain.Text;

            this.DialogResult = DialogResult.Yes; // 確保回傳 Yes 讓主畫面更新
        }
    }
}
