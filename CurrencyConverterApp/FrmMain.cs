using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class FrmMain : Form
    {
        public static CurrencyService Service = new CurrencyService();

        public FrmMain()
        {
            InitializeComponent();
        }

        private bool menuOpen = true;

        private void btnToggle_Click(object sender, EventArgs e)
        {
            Button[] buttons = { btnHome, btnRates, btnConvert, btnFavorites, btnAnalysis, btnLogout };
            foreach (Button b in buttons)
            {
                b.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            }
            btnToggle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);

            if (menuOpen)
            {
                pnlMenu.Width = 60;
                btnToggle.Width = 60;
                btnHome.Width = 60;
                btnRates.Width = 60;
                btnConvert.Width = 60;
                btnFavorites.Width = 60;
                btnAnalysis.Width = 60;
                btnLogout.Width = 60;

                btnToggle.Text = "≡";
                btnToggle.Font = new System.Drawing.Font("Segoe UI Symbol", 16, System.Drawing.FontStyle.Bold);
                btnToggle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

                foreach (Button b in buttons)
                {
                    b.Font = new System.Drawing.Font("Segoe UI Emoji", 14);
                    b.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                    b.Padding = new System.Windows.Forms.Padding(0);
                }
                btnHome.Text = "🏠";
                btnRates.Text = "📈";
                btnConvert.Text = "🔄";
                btnFavorites.Text = "⭐";
                btnAnalysis.Text = "📊";
                btnLogout.Text = "🚪";
                menuOpen = false;
            }
            else
            {
                pnlMenu.Width = 220;
                btnToggle.Width = 220;
                btnHome.Width = 220;
                btnRates.Width = 220;
                btnConvert.Width = 220;
                btnFavorites.Width = 220;
                btnAnalysis.Width = 220;
                btnLogout.Width = 220;

                btnToggle.Text = "القائمة";
                btnToggle.Font = new System.Drawing.Font("Tahoma", 12, System.Drawing.FontStyle.Bold);
                btnToggle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

                foreach (Button b in buttons)
                {
                    b.Font = new System.Drawing.Font("Tahoma", 11);
                    b.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
                    b.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);
                }
                btnHome.Text = "الرئيسية";
                btnRates.Text = "أسعار العملات";
                btnConvert.Text = "تحويل العملات";
                btnFavorites.Text = "المفضلة";
                btnAnalysis.Text = "التحليل التاريخي";
                btnLogout.Text = "تسجيل الخروج";
                menuOpen = true;
            }
        }
        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            string dataFolder = System.IO.Path.Combine(Application.StartupPath, "Data");
            if (System.IO.Directory.Exists(dataFolder))
            {
                foreach (string f in System.IO.Directory.GetFiles(dataFolder, "*.json"))
                {
                    string err;
                    Service.LoadFile(f, out err);
                }
            }
            btnHome_Click(null, null);
        }

        private void OpenForm(Form f)
        {
            pnlContent.Controls.Clear();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(f);
            f.Show();
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            SetSelected(btnRates);
            OpenForm(new FrmRates());
        }

        private void SetSelected(Button selected)
        {
            Button[] buttons = { btnToggle, btnHome, btnRates, btnConvert, btnFavorites, btnAnalysis, btnLogout };
            foreach (Button b in buttons)
            {
                b.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            }
            selected.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            SetSelected(btnHome);
            pnlContent.Controls.Clear();

            Panel p = new Panel();
            p.Dock = DockStyle.Fill;
            p.BackColor = System.Drawing.Color.White;
            p.RightToLeft = System.Windows.Forms.RightToLeft.No;
            pnlContent.Controls.Add(p);

            int w = pnlContent.Width - 40;

            Label lbl1 = new Label();
            lbl1.Text = "نظام تحويل العملات";
            lbl1.Font = new System.Drawing.Font("Tahoma", 18, System.Drawing.FontStyle.Bold);
            lbl1.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            lbl1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            lbl1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            lbl1.Location = new System.Drawing.Point(20, 50);
            lbl1.Size = new System.Drawing.Size(w, 50);
            p.Controls.Add(lbl1);

            Label lbl2 = new Label();
            lbl2.Text = "مرحباً بك في نظام تحويل العملات";
            lbl2.Font = new System.Drawing.Font("Tahoma", 12);
            lbl2.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            lbl2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            lbl2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            lbl2.Location = new System.Drawing.Point(20, 110);
            lbl2.Size = new System.Drawing.Size(w, 35);
            p.Controls.Add(lbl2);

            Label lbl3 = new Label();
            lbl3.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            lbl3.Font = new System.Drawing.Font("Tahoma", 11);
            lbl3.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            lbl3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            lbl3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            lbl3.Location = new System.Drawing.Point(20, 155);
            lbl3.Size = new System.Drawing.Size(w, 30);
            p.Controls.Add(lbl3);

            Label lbl4 = new Label();
            lbl4.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            lbl4.Font = new System.Drawing.Font("Tahoma", 11);
            lbl4.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            lbl4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            lbl4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            lbl4.Location = new System.Drawing.Point(20, 190);
            lbl4.Size = new System.Drawing.Size(w, 30);
            p.Controls.Add(lbl4);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            SetSelected(btnConvert);
            OpenForm(new FrmConvert());
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            SetSelected(btnFavorites);
            OpenForm(new FrmFavorites());
        }

        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            SetSelected(btnAnalysis);
            OpenForm(new FrmAnalysis());
        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}