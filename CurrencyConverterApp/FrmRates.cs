using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class FrmRates : Form
    {
        private Dictionary<string, string> names = new Dictionary<string, string>()
        {
            {"USD","دولار أمريكي"}, {"ILS","شيكل إسرائيلي"}, {"JOD","دينار أردني"},
            {"EGP","جنيه مصري"}, {"SAR","ريال سعودي"}, {"AED","درهم إماراتي"},
            {"KWD","دينار كويتي"}, {"QAR","ريال قطري"}, {"BHD","دينار بحريني"},
            {"OMR","ريال عماني"}, {"TRY","ليرة تركية"}
        };

        private class RateRow
        {
            public string Code { get; set; }
            public string Name { get; set; }
            public decimal Rate { get; set; }
        }

        private List<RateRow> currentList = new List<RateRow>();
        private string currentDate = "";

        public FrmRates()
        {
            InitializeComponent();
            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        private void FrmRates_Load(object sender, EventArgs e)
        {
            dgvRates.BackgroundColor = System.Drawing.Color.White;
            dgvRates.BorderStyle = BorderStyle.FixedSingle;
            dgvRates.GridColor = System.Drawing.Color.FromArgb(220, 220, 220);
            dgvRates.RowHeadersVisible = false;
            dgvRates.AllowUserToAddRows = false;
            dgvRates.ReadOnly = true;
            dgvRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvRates.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            dgvRates.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvRates.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 11, System.Drawing.FontStyle.Bold);
            dgvRates.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvRates.EnableHeadersVisualStyles = false;
            dgvRates.ColumnHeadersHeight = 32;

            dgvRates.DefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 11);
            dgvRates.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            dgvRates.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            dgvRates.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvRates.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            dgvRates.RowTemplate.Height = 28;
            dgvRates.AutoGenerateColumns = false;
            dgvRates.Columns["colCode"].DataPropertyName = "Code";
            dgvRates.Columns["colName"].DataPropertyName = "Name";
            dgvRates.Columns["colRate"].DataPropertyName = "Rate";
            dgvRates.Columns["colRate"].DefaultCellStyle.Format = "N4";

            cmbDates.Items.Clear();
            foreach (var d in FrmMain.Service.Archive.Keys)
                cmbDates.Items.Add(d.ToString("dd-MM-yyyy"));

            if (cmbDates.Items.Count > 0)
                cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
            else
                lblInfo.Text = "لا توجد أسعار متاحة";
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem == null) return;
            DateTime date = DateTime.ParseExact(cmbDates.SelectedItem.ToString(), "dd-MM-yyyy", null);
            var data = FrmMain.Service.Archive[date];
            currentDate = data.Date;

            currentList = data.Rates.Select(r => new RateRow
            {
                Code = r.Key,
                Name = names.ContainsKey(r.Key) ? names[r.Key] : r.Key,
                Rate = r.Value
            }).ToList();

            ShowRates();
        }

        // البحث الفوري في الجدول
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ShowRates();
        }

        private void ShowRates()
        {
            string search = txtSearch.Text.Trim();

            var list = currentList.Where(r =>
                search == "" ||
                r.Code.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                r.Name.Contains(search)).ToList();

            dgvRates.DataSource = null;
            dgvRates.DataSource = list;
            lblInfo.Text = "عدد العملات: " + list.Count + " | تاريخ البيانات: " + currentDate;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "JSON Files|*.json";
            dlg.Multiselect = true;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                foreach (string f in dlg.FileNames)
                {
                    string err;
                    if (!FrmMain.Service.LoadFile(f, out err))
                        MessageBox.Show(err + "\n" + f);
                }
                FrmRates_Load(null, null);
                MessageBox.Show("تم استيراد الملفات بنجاح");
            }
        }

        private void lblInfo_Click(object sender, EventArgs e)
        {

        }
    }
}