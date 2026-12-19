using System;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class FrmConvert : Form
    {
        public FrmConvert()
        {
            InitializeComponent();
        }

        private void FrmConvert_Load(object sender, EventArgs e)
        {
            if (FrmMain.Service.Archive.Count == 0) return;

            DateTime latest = FrmMain.Service.Archive.Keys.Max();
            lblDate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            lblDate.Text = "أحدث تاريخ للأسعار: " + "\u202A" + latest.ToString("yyyy-MM-dd") + "\u202C";
            var data = FrmMain.Service.Archive[latest];

            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();
            foreach (var code in data.Rates.Keys)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            cmbFrom.SelectedItem = "USD";
            cmbTo.SelectedItem = "ILS";
            txtAmount.Text = "100";

            
            DoConvert();
        }

        private void DoConvert()
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            if (FrmMain.Service.Archive.Count == 0) return;

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount)) return;

            DateTime latest = FrmMain.Service.Archive.Keys.Max();
            var data = FrmMain.Service.Archive[latest];

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            decimal result = FrmMain.Service.Convert(amount, from, to, data);
            decimal rate = FrmMain.Service.Convert(1, from, to, data);

            textBox1.Text = result.ToString("N4") + " " + to;

            label6.RightToLeft = RightToLeft.No;
            label6.Text = "1 " + from + " = " + rate.ToString("N6") + " " + to;
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                MessageBox.Show("اختاري العملتين أولاً");
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("اكتبي مبلغ صحيح");
                return;
            }

            DoConvert();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;

            DoConvert();
        }

        private void btnAddFav_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            bool exists = FrmMain.Service.Favorites.Any(f => f.Item1 == from && f.Item2 == to);
            if (exists)
            {
                MessageBox.Show("هذا الزوج موجود في المفضلة من قبل");
                return;
            }

            FrmMain.Service.AddFavorite(from, to);
            MessageBox.Show("تمت الإضافة للمفضلة ⭐");
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}