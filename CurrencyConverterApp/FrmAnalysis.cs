using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverterApp
{
    public partial class FrmAnalysis : Form
    {
        private Label lblStats;

        public FrmAnalysis()
        {
            InitializeComponent();
            this.Load += FrmAnalysis_Load;
            btnShow.Click += btnShow_Click;
        }

        private void FrmAnalysis_Load(object sender, EventArgs e)
        {
            if (FrmMain.Service.Archive.Count == 0) return;

            DateTime first = FrmMain.Service.Archive.Keys.Min();
            DateTime latest = FrmMain.Service.Archive.Keys.Max();

            dtpFrom.Value = first;
            dtpTo.Value = latest;

            var data = FrmMain.Service.Archive[latest];
            cmbCurrency.Items.Clear();
            foreach (var code in data.Rates.Keys)
            {
                if (code != "USD")
                    cmbCurrency.Items.Add(code);
            }
            cmbCurrency.SelectedItem = "ILS";

            lblStats = new Label();
            lblStats.Font = new Font("Tahoma", 11);
            lblStats.ForeColor = Color.FromArgb(44, 62, 80);
            lblStats.AutoSize = true;
            lblStats.Location = new Point(40, 430);
            this.Controls.Add(lblStats);

            DrawChart();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            DrawChart();
        }

        private void DrawChart()
        {
            if (cmbCurrency.SelectedItem == null) return;
            if (FrmMain.Service.Archive.Count == 0) return;

            string code = cmbCurrency.SelectedItem.ToString();
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            var dates = FrmMain.Service.Archive.Keys
                .Where(d => d.Date >= from && d.Date <= to)
                .OrderBy(d => d)
                .ToList();

            chartAnalysis.Series.Clear();
            chartAnalysis.Legends.Clear();
            chartAnalysis.BackColor = Color.White;
            chartAnalysis.BorderlineColor = Color.LightGray;
            chartAnalysis.BorderlineWidth = 1;

            var area = chartAnalysis.ChartAreas[0];
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = true;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisX.LineColor = Color.LightGray;
            area.AxisY.LineColor = Color.LightGray;
            area.AxisX.LabelStyle.Font = new Font("Tahoma", 9);
            area.AxisY.LabelStyle.Font = new Font("Tahoma", 9);
            area.AxisY.LabelStyle.Format = "0.00";
            area.AxisX.Interval = 1;

            var series = new Series();
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 2;
            series.Color = Color.FromArgb(44, 62, 80);
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 7;
            series.MarkerColor = Color.FromArgb(44, 62, 80);

            decimal min = decimal.MaxValue;
            decimal max = decimal.MinValue;
            decimal sum = 0;
            int count = 0;

            foreach (var date in dates)
            {
                var data = FrmMain.Service.Archive[date];
                if (!data.Rates.ContainsKey(code)) continue;

                decimal rate = FrmMain.Service.Convert(1, "USD", code, data);
                series.Points.AddXY(date.ToString("dd-MM"), (double)rate);

                if (rate < min) min = rate;
                if (rate > max) max = rate;
                sum += rate;
                count++;
            }

            chartAnalysis.Series.Add(series);

            if (dates.Count > 0 && min != decimal.MaxValue)
            {
                double minAxis = Math.Floor(((double)min - 0.005) / 0.02) * 0.02;
                double maxAxis = Math.Ceiling(((double)max + 0.005) / 0.02) * 0.02;
                area.AxisY.Minimum = minAxis;
                area.AxisY.Maximum = maxAxis;
                area.AxisY.Interval = 0.02;

                lblStats.Text = "عدد الأيام: " + dates.Count +
                 "   |   أدنى: " + min.ToString("N4") +
                 "   |   أعلى: " + max.ToString("N4") +
                 "   |   المعدل: " + (sum / count).ToString("N4");
            }
        }
    }
}