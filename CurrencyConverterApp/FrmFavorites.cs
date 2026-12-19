using System;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class FrmFavorites : Form
    {
        public FrmFavorites()
        {
            InitializeComponent();
        }

        private void FrmFavorites_Load(object sender, EventArgs e)
        {
            dgvFavorites.BackgroundColor = System.Drawing.Color.White;
            dgvFavorites.BorderStyle = BorderStyle.FixedSingle;
            dgvFavorites.GridColor = System.Drawing.Color.FromArgb(220, 220, 220);
            dgvFavorites.RowHeadersVisible = false;
            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.ReadOnly = true;
            dgvFavorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFavorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFavorites.MultiSelect = false;
            dgvFavorites.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            dgvFavorites.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvFavorites.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 11, System.Drawing.FontStyle.Bold);
            dgvFavorites.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvFavorites.EnableHeadersVisualStyles = false;
            dgvFavorites.ColumnHeadersHeight = 32;
            dgvFavorites.DefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 11);
            dgvFavorites.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            dgvFavorites.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            dgvFavorites.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvFavorites.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            dgvFavorites.RowTemplate.Height = 28;
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            dgvFavorites.Columns.Clear();
            dgvFavorites.Columns.Add("From", "من عملة");
            dgvFavorites.Columns.Add("To", "إلى عملة");
            dgvFavorites.Rows.Clear();
            foreach (var fav in FrmMain.Service.Favorites)
            {
                dgvFavorites.Rows.Add(fav.Item1, fav.Item2);
            }
        }

        private void UseSelected()
        {
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("اختاري زوج من الجدول أولاً");
                return;
            }
            string from = dgvFavorites.CurrentRow.Cells[0].Value.ToString();
            string to = dgvFavorites.CurrentRow.Cells[1].Value.ToString();
            Control parent = this.Parent;
            if (parent == null) return;
            FrmConvert frm = new FrmConvert();
            frm.Tag = from + "," + to;
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            parent.Controls.Clear();
            parent.Controls.Add(frm);
            frm.Show();
        }

        private void btnUse_Click(object sender, EventArgs e)
        {
            UseSelected();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("اختاري زوج من الجدول أولاً");
                return;
            }
            int index = dgvFavorites.CurrentRow.Index;
            if (index < 0 || index >= FrmMain.Service.Favorites.Count) return;
            FrmMain.Service.Favorites.RemoveAt(index);
            LoadFavorites();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lstFavorites_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void dgvFavorites_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            UseSelected();
        }
    }
}