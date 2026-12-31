using CurrencyConverterApp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverterApplication
{
    public partial class His_Anal : Form
    {
        private readonly RatesRepository _repository = new RatesRepository();
        private bool _isLoading;

        public His_Anal()
        {
            InitializeComponent();
            MenuHelper.AttachSidebar(this);

            ConfigureControls();
            ConfigureChartStyle();

            Load += His_Anal_Load;
            btnShowChart.Click += BtnShowChart_Click;
            cmbCurrency.SelectedIndexChanged += CmbCurrency_SelectedIndexChanged;
        }

        private void ConfigureControls()
        {
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.CustomFormat = "dd-MM-yyyy";

            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.CustomFormat = "dd-MM-yyyy";

            lblSummary.Text = "عدد الأيام: 0  |  أدنى: -  |  أعلى: -  |  المتوسط: -";
        }

        private void ConfigureChartStyle()
        {
            Color navy = Color.FromArgb(12, 20, 120);
            Color gridTint = Color.FromArgb(228, 233, 240);
            Color axisColor = Color.FromArgb(180, 188, 198);
            Color labelColor = Color.FromArgb(70, 80, 95);

            chartHistory.BackColor = Color.White;
            chartHistory.ChartAreas.Clear();
            chartHistory.Series.Clear();
            chartHistory.Legends.Clear();

            var area = new ChartArea("MainArea")
            {
                BackColor = Color.White
            };

            area.AxisX.MajorGrid.LineColor = gridTint;
            area.AxisY.MajorGrid.LineColor = gridTint;
            area.AxisX.LineColor = axisColor;
            area.AxisY.LineColor = axisColor;
            area.AxisX.LabelStyle.ForeColor = labelColor;
            area.AxisY.LabelStyle.ForeColor = labelColor;
            area.AxisY.LabelStyle.Format = "0.0000";
            area.AxisX.Interval = 1;

            chartHistory.ChartAreas.Add(area);

            var series = new Series("Rate")
            {
                ChartArea = "MainArea",
                ChartType = SeriesChartType.Line,
                Color = navy,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 7,
                MarkerColor = navy,
                MarkerBorderColor = Color.White,
                MarkerBorderWidth = 1,
                IsValueShownAsLabel = false
            };

            chartHistory.Series.Add(series);
        }

        private void His_Anal_Load(object sender, EventArgs e)
        {
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            Directory.CreateDirectory(dataFolder);

            List<string> errors;
            _repository.LoadFolder(dataFolder, out errors);

            var dates = _repository.AvailableDates
                .OrderBy(d => d.Date)
                .ToList();

            if (dates.Count == 0)
            {
                lblSummary.Text = "لا توجد ملفات أسعار في مجلد data.";
                return;
            }

            var currencies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var date in dates)
            {
                if (_repository.TryGetByDate(date, out CurrencyRateFile fileData) && fileData?.Rates != null)
                {
                    foreach (var code in fileData.Rates.Keys)
                    {
                        if (string.IsNullOrWhiteSpace(code))
                            continue;

                        string normalized = code.Trim().ToUpperInvariant();
                        if (normalized != "USD")
                            currencies.Add(normalized);
                    }
                }
            }

            var sortedCurrencies = currencies.OrderBy(c => c).ToList();

            DateTime minDate = dates.First().Date;
            DateTime maxDate = dates.Last().Date;

            _isLoading = true;
            try
            {
                cmbCurrency.DataSource = sortedCurrencies;

                dtpFrom.MinDate = minDate;
                dtpFrom.MaxDate = maxDate;
                dtpTo.MinDate = minDate;
                dtpTo.MaxDate = maxDate;

                dtpFrom.Value = dates.Count > 5 ? dates[dates.Count - 5].Date : minDate;
                dtpTo.Value = maxDate;

                if (sortedCurrencies.Contains("ILS"))
                    cmbCurrency.SelectedItem = "ILS";
            }
            finally
            {
                _isLoading = false;
            }

            if (errors != null && errors.Count > 0)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, errors),
                    "تنبيه أثناء قراءة ملفات الأسعار",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            if (sortedCurrencies.Count == 0)
            {
                lblSummary.Text = "لا توجد عملات متاحة للتحليل باستثناء USD.";
                return;
            }

            PlotHistory();
        }

        private void CmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cmbCurrency.SelectedItem == null)
                return;

            PlotHistory();
        }

        private void BtnShowChart_Click(object sender, EventArgs e)
        {
            PlotHistory();
        }

        private void PlotHistory()
        {
            string currency = cmbCurrency.SelectedItem?.ToString()?.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(currency) || currency == "USD")
                return;

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show(
                    "تاريخ البداية يجب أن يكون أقدم من أو مساوياً لتاريخ النهاية.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var points = new List<(DateTime Date, decimal Rate)>();

            foreach (var date in _repository.AvailableDates.OrderBy(d => d.Date))
            {
                DateTime day = date.Date;
                if (day < fromDate || day > toDate)
                    continue;

                if (_repository.TryGetByDate(date, out CurrencyRateFile fileData) && fileData?.Rates != null)
                {
                    var normalized = fileData.Rates.ToDictionary(
                        k => k.Key.Trim().ToUpperInvariant(),
                        v => v.Value);

                    if (normalized.TryGetValue(currency, out decimal rate) && rate > 0m)
                    {
                        points.Add((day, rate));
                    }
                }
            }

            var series = chartHistory.Series.FirstOrDefault();
            var area = chartHistory.ChartAreas.FirstOrDefault();
            if (series == null || area == null)
                return;

            series.Points.Clear();

            if (points.Count == 0)
            {
                lblSummary.Text = "عدد الأيام: 0  |  أدنى: -  |  أعلى: -  |  المتوسط: -";
                chartHistory.Invalidate();
                chartHistory.Update();
                return;
            }

            foreach (var item in points)
            {
                series.Points.AddXY(item.Date.ToString("dd-MM", CultureInfo.InvariantCulture), (double)item.Rate);
            }

            decimal minRate = points.Min(p => p.Rate);
            decimal maxRate = points.Max(p => p.Rate);
            decimal avgRate = points.Average(p => p.Rate);

            double minDouble = (double)minRate;
            double maxDouble = (double)maxRate;
            double padding = Math.Max((maxDouble - minDouble) * 0.15, 0.005);

            area.AxisY.Minimum = Math.Max(0, minDouble - padding);
            area.AxisY.Maximum = maxDouble + padding;
            area.RecalculateAxesScale();

            lblSummary.Text =
                $"عدد الأيام: {points.Count}  |  أدنى: {minRate:0.0000}  |  أعلى: {maxRate:0.0000}  |  المتوسط: {avgRate:0.0000}";

            chartHistory.Invalidate();
            chartHistory.Update();
        }
    }
}

//using CurrencyConverterApp;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Globalization;
//using System.IO;
//using System.Linq;
//using System.Windows.Forms;
//using System.Windows.Forms.DataVisualization.Charting;

//namespace CurrencyConverterApplication
//{
//    public partial class His_Anal : Form
//    {
//        private readonly RatesRepository _repository = new RatesRepository();
//        private bool _isLoading;

//        public His_Anal()
//        {
//            InitializeComponent();
//            MenuHelper.AttachSidebar(this);

//            ConfigureControls();
//            ConfigureChartStyle();

//            Load += His_Anal_Load;
//            btnShowChart.Click += BtnShowChart_Click;
//            cmbCurrency.SelectedIndexChanged += CmbCurrency_SelectedIndexChanged;
//        }

//        private void ConfigureControls()
//        {
//            dtpFrom.Format = DateTimePickerFormat.Custom;
//            dtpFrom.CustomFormat = "dd-MM-yyyy";

//            dtpTo.Format = DateTimePickerFormat.Custom;
//            dtpTo.CustomFormat = "dd-MM-yyyy";

//            lblSummary.Text = "عدد الأيام: 0  |  أدنى: -  |  أعلى: -";
//        }

//        private void ConfigureChartStyle()
//        {
//            Color navy = Color.FromArgb(12, 20, 120);
//            Color gridTint = Color.FromArgb(228, 233, 240);
//            Color axisColor = Color.FromArgb(180, 188, 198);
//            Color labelColor = Color.FromArgb(70, 80, 95);

//            chartHistory.BackColor = Color.White;
//            chartHistory.ChartAreas.Clear();
//            chartHistory.Series.Clear();
//            chartHistory.Legends.Clear();

//            var area = new ChartArea("MainArea")
//            {
//                BackColor = Color.White
//            };

//            area.AxisX.MajorGrid.LineColor = gridTint;
//            area.AxisY.MajorGrid.LineColor = gridTint;
//            area.AxisX.LineColor = axisColor;
//            area.AxisY.LineColor = axisColor;
//            area.AxisX.LabelStyle.ForeColor = labelColor;
//            area.AxisY.LabelStyle.ForeColor = labelColor;
//            area.AxisY.LabelStyle.Format = "0.0000";
//            area.AxisX.Interval = 1;

//            chartHistory.ChartAreas.Add(area);

//            var series = new Series("Rate")
//            {
//                ChartArea = "MainArea",
//                ChartType = SeriesChartType.Line,
//                Color = navy,
//                BorderWidth = 3,
//                MarkerStyle = MarkerStyle.Circle,
//                MarkerSize = 7,
//                MarkerColor = navy,
//                MarkerBorderColor = Color.White,
//                MarkerBorderWidth = 1,
//                IsValueShownAsLabel = false
//            };

//            chartHistory.Series.Add(series);
//        }

//        private void His_Anal_Load(object sender, EventArgs e)
//        {
//            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
//            Directory.CreateDirectory(dataFolder);

//            List<string> errors;
//            _repository.LoadFolder(dataFolder, out errors);

//            var dates = _repository.AvailableDates
//                .OrderBy(d => d.Date)
//                .ToList();

//            if (dates.Count == 0)
//            {
//                lblSummary.Text = "لا توجد ملفات أسعار في مجلد data.";
//                return;
//            }

//            var currencies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
//            foreach (var date in dates)
//            {
//                if (_repository.TryGetByDate(date, out CurrencyRateFile fileData) && fileData?.Rates != null)
//                {
//                    foreach (var code in fileData.Rates.Keys)
//                    {
//                        if (!string.IsNullOrWhiteSpace(code))
//                            currencies.Add(code.Trim().ToUpperInvariant());
//                    }
//                }
//            }

//            var sortedCurrencies = currencies.OrderBy(c => c).ToList();

//            DateTime minDate = dates.First().Date;
//            DateTime maxDate = dates.Last().Date;

//            _isLoading = true;
//            try
//            {
//                cmbCurrency.DataSource = sortedCurrencies;

//                dtpFrom.MinDate = minDate;
//                dtpFrom.MaxDate = maxDate;
//                dtpTo.MinDate = minDate;
//                dtpTo.MaxDate = maxDate;

//                dtpFrom.Value = dates.Count > 5 ? dates[dates.Count - 5].Date : minDate;
//                dtpTo.Value = maxDate;

//                if (sortedCurrencies.Contains("ILS"))
//                    cmbCurrency.SelectedItem = "ILS";
//            }
//            finally
//            {
//                _isLoading = false;
//            }

//            if (errors != null && errors.Count > 0)
//            {
//                MessageBox.Show(
//                    string.Join(Environment.NewLine, errors),
//                    "تنبيه أثناء قراءة ملفات الأسعار",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);
//            }

//            PlotHistory();
//        }

//        private void CmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            if (_isLoading || cmbCurrency.SelectedItem == null)
//                return;

//            PlotHistory();
//        }

//        private void BtnShowChart_Click(object sender, EventArgs e)
//        {
//            PlotHistory();
//        }

//        private void PlotHistory()
//        {
//            string currency = cmbCurrency.SelectedItem?.ToString()?.Trim().ToUpperInvariant();
//            if (string.IsNullOrWhiteSpace(currency))
//                return;

//            DateTime fromDate = dtpFrom.Value.Date;
//            DateTime toDate = dtpTo.Value.Date;

//            if (fromDate > toDate)
//            {
//                MessageBox.Show(
//                    "تاريخ البداية يجب أن يكون أقدم من أو مساوياً لتاريخ النهاية.",
//                    "تنبيه",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);
//                return;
//            }

//            var points = new List<(DateTime Date, decimal Rate)>();

//            foreach (var date in _repository.AvailableDates.OrderBy(d => d.Date))
//            {
//                DateTime day = date.Date;
//                if (day < fromDate || day > toDate)
//                    continue;

//                if (_repository.TryGetByDate(date, out CurrencyRateFile fileData) && fileData?.Rates != null)
//                {
//                    var normalized = fileData.Rates.ToDictionary(
//                        k => k.Key.Trim().ToUpperInvariant(),
//                        v => v.Value);

//                    if (currency == "USD")
//                    {
//                        points.Add((day, 1m));
//                    }
//                    else if (normalized.TryGetValue(currency, out decimal rate) && rate > 0m)
//                    {
//                        points.Add((day, rate));
//                    }
//                }
//            }

//            var series = chartHistory.Series.FirstOrDefault();
//            var area = chartHistory.ChartAreas.FirstOrDefault();
//            if (series == null || area == null)
//                return;

//            series.Points.Clear();

//            if (points.Count == 0)
//            {
//                lblSummary.Text = "عدد الأيام: 0  |  أدنى: -  |  أعلى: -";
//                chartHistory.Invalidate();
//                chartHistory.Update();
//                return;
//            }

//            foreach (var item in points)
//            {
//                series.Points.AddXY(item.Date.ToString("dd-MM", CultureInfo.InvariantCulture), (double)item.Rate);
//            }

//            decimal minRate = points.Min(p => p.Rate);
//            decimal maxRate = points.Max(p => p.Rate);

//            double minDouble = (double)minRate;
//            double maxDouble = (double)maxRate;
//            double padding = Math.Max((maxDouble - minDouble) * 0.15, 0.005);

//            area.AxisY.Minimum = Math.Max(0, minDouble - padding);
//            area.AxisY.Maximum = maxDouble + padding;
//            area.RecalculateAxesScale();

//            lblSummary.Text =
//                $"عدد الأيام: {points.Count}  |  أدنى: {minRate:0.0000}  |  أعلى: {maxRate:0.0000}";

//            chartHistory.Invalidate();
//            chartHistory.Update();
//        }
//    }
//}