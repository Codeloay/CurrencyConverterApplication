using CurrencyConverterApp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverterApplication
{
    public partial class CurrencyConversion : Form
    {
        private readonly RatesRepository _repository = new RatesRepository();
        private readonly string _initialFrom;
        private readonly string _initialTo;
        private Label _lblUnitRate;
        private bool _isBindingCurrencies;

        public CurrencyConversion()
        {
            InitializeComponent();
            MenuHelper.AttachSidebar(this);

            ConfigureResultField();
            EnsureUnitRateLabel();

            Load += CurrencyConversion_Load;
            btnSwap.Click += btnSwap_Click;
            btnConvert.Click += btnConvert_Click;
            btnAddFavorite.Click += btnAddFavorite_Click;
            txtAmount.TextChanged += Inputs_Changed;
            cmbFrom.SelectedIndexChanged += Inputs_Changed;
            cmbTo.SelectedIndexChanged += Inputs_Changed;
        }

        public CurrencyConversion(string initialFrom, string initialTo) : this()
        {
            _initialFrom = initialFrom?.Trim().ToUpperInvariant();
            _initialTo = initialTo?.Trim().ToUpperInvariant();
        }

        private void ConfigureResultField()
        {
            txtResult.ReadOnly = true;
            txtResult.TabStop = false;
            txtResult.BackColor = SystemColors.Control;
        }

        private void EnsureUnitRateLabel()
        {
            if (panel1 == null) return;

            var existing = panel1.Controls.Find("lblUnitRate", false).FirstOrDefault() as Label;
            if (existing != null)
            {
                _lblUnitRate = existing;
                return;
            }

            _lblUnitRate = new Label
            {
                Name = "lblUnitRate",
                AutoSize = true,
                Anchor = AnchorStyles.Top,
                Font = new Font("Tahoma", 10F, FontStyle.Bold),
                ForeColor = Color.Navy,
                Location = new Point(txtResult.Left, txtResult.Bottom + 6),
                Text = string.Empty
            };

            panel1.Controls.Add(_lblUnitRate);
        }

        private void CurrencyConversion_Load(object sender, EventArgs e)
        {
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            Directory.CreateDirectory(dataFolder);

            List<string> errors;
            _repository.LoadFolder(dataFolder, out errors);

            var latestDate = _repository.AvailableDates.FirstOrDefault();
            if (latestDate == default(DateTime))
            {
                lblLatestDate.Text = "احدث تاريخ اسعار : غير متوفر";
                _lblUnitRate.Text = string.Empty;
                return;
            }

            lblLatestDate.Text = $"احدث تاريخ اسعار : {latestDate:dd-MM-yyyy}";

            if (_repository.TryGetByDate(latestDate, out CurrencyRateFile fileData) && fileData?.Rates != null)
            {
                var codes = fileData.Rates.Keys
                    .Select(k => k.Trim().ToUpperInvariant())
                    .Distinct()
                    .OrderBy(k => k)
                    .ToList();

                if (!codes.Contains("USD"))
                    codes.Insert(0, "USD");

                _isBindingCurrencies = true;
                try
                {
                    cmbFrom.DataSource = codes.ToList();
                    cmbTo.DataSource = codes.ToList();
                    ApplyInitialPair(codes);
                }
                finally
                {
                    _isBindingCurrencies = false;
                }
            }

            if (errors != null && errors.Count > 0)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, errors),
                    "تنبيه أثناء قراءة ملفات الأسعار",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            CalculateConversion(showValidationMessages: false);
        }

        private void ApplyInitialPair(List<string> codes)
        {
            if (!string.IsNullOrWhiteSpace(_initialFrom) && codes.Contains(_initialFrom))
                cmbFrom.SelectedItem = _initialFrom;

            if (!string.IsNullOrWhiteSpace(_initialTo) && codes.Contains(_initialTo))
                cmbTo.SelectedItem = _initialTo;
            else if (string.IsNullOrWhiteSpace(_initialFrom) && codes.Count > 1)
                cmbTo.SelectedIndex = 1;
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.Items.Count == 0 || cmbTo.Items.Count == 0)
                return;

            _isBindingCurrencies = true;
            try
            {
                object temp = cmbFrom.SelectedItem;
                cmbFrom.SelectedItem = cmbTo.SelectedItem;
                cmbTo.SelectedItem = temp;
            }
            finally
            {
                _isBindingCurrencies = false;
            }

            CalculateConversion(showValidationMessages: false);
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            string from = cmbFrom.SelectedItem?.ToString();
            string to = cmbTo.SelectedItem?.ToString();

            if (FavoritesStorage.AddFavorite(from, to, out string message))
            {
                MessageBox.Show(message, "المفضلة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Inputs_Changed(object sender, EventArgs e)
        {
            if (_isBindingCurrencies)
                return;

            CalculateConversion(showValidationMessages: false);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            CalculateConversion(showValidationMessages: true);
        }

        private void CalculateConversion(bool showValidationMessages)
        {
            string rawAmount = txtAmount.Text.Trim();
            if (string.IsNullOrEmpty(rawAmount))
            {
                txtResult.Text = string.Empty;
                UpdateUnitRatePreview(showValidationMessages: false);
                if (showValidationMessages)
                    MessageBox.Show("أدخل مبلغاً صحيحاً غير سالب.");
                return;
            }

            if (!decimal.TryParse(rawAmount, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal amount) &&
                !decimal.TryParse(rawAmount, NumberStyles.Any, CultureInfo.InvariantCulture, out amount))
            {
                txtResult.Text = string.Empty;
                if (showValidationMessages)
                    MessageBox.Show("أدخل مبلغاً صحيحاً غير سالب.");
                return;
            }

            if (amount < 0m)
            {
                txtResult.Text = string.Empty;
                if (showValidationMessages)
                    MessageBox.Show("لا يُسمح بإدخال مبلغ سالب.");
                return;
            }

            if (!TryGetLatestRates(out Dictionary<string, decimal> normalizedRates))
            {
                txtResult.Text = string.Empty;
                _lblUnitRate.Text = string.Empty;
                if (showValidationMessages)
                    MessageBox.Show("لا توجد بيانات أسعار متاحة للتحويل.");
                return;
            }

            string from = cmbFrom.SelectedItem?.ToString()?.Trim().ToUpperInvariant();
            string to = cmbTo.SelectedItem?.ToString()?.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
                return;

            if (!TryGetRate(normalizedRates, from, out decimal rateFrom) ||
                !TryGetRate(normalizedRates, to, out decimal rateTo) ||
                rateFrom <= 0m)
            {
                txtResult.Text = string.Empty;
                _lblUnitRate.Text = string.Empty;
                if (showValidationMessages)
                    MessageBox.Show("تعذر العثور على سعر صرف صالح لإحدى العملات المختارة.");
                return;
            }

            decimal unitRate = rateTo / rateFrom;
            decimal result = amount * unitRate;

            txtResult.Text = result.ToString("0.0000", CultureInfo.InvariantCulture);
            _lblUnitRate.Text = $"1 {from} = {unitRate:0.000000} {to}";
        }

        private void UpdateUnitRatePreview(bool showValidationMessages)
        {
            if (!TryGetLatestRates(out Dictionary<string, decimal> normalizedRates))
            {
                _lblUnitRate.Text = string.Empty;
                return;
            }

            string from = cmbFrom.SelectedItem?.ToString()?.Trim().ToUpperInvariant();
            string to = cmbTo.SelectedItem?.ToString()?.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
            {
                _lblUnitRate.Text = string.Empty;
                return;
            }

            if (TryGetRate(normalizedRates, from, out decimal rateFrom) &&
                TryGetRate(normalizedRates, to, out decimal rateTo) &&
                rateFrom > 0m)
            {
                decimal unitRate = rateTo / rateFrom;
                _lblUnitRate.Text = $"1 {from} = {unitRate:0.000000} {to}";
            }
            else
            {
                _lblUnitRate.Text = string.Empty;
                if (showValidationMessages)
                    MessageBox.Show("تعذر العثور على سعر صرف صالح لإحدى العملات المختارة.");
            }
        }

        private bool TryGetLatestRates(out Dictionary<string, decimal> normalizedRates)
        {
            normalizedRates = null;

            var latestDate = _repository.AvailableDates.FirstOrDefault();
            if (latestDate == default(DateTime) ||
                !_repository.TryGetByDate(latestDate, out CurrencyRateFile fileData) ||
                fileData?.Rates == null)
            {
                return false;
            }

            normalizedRates = fileData.Rates.ToDictionary(
                kvp => kvp.Key.Trim().ToUpperInvariant(),
                kvp => kvp.Value);

            return true;
        }

        private static bool TryGetRate(Dictionary<string, decimal> rates, string code, out decimal rate)
        {
            if (code == "USD")
            {
                rate = 1m;
                return true;
            }

            return rates.TryGetValue(code, out rate);
        }
    }
}
//using CurrencyConverterApp;
//using System;
//using System.Collections.Generic;
//using System.Globalization;
//using System.IO;
//using System.Linq;
//using System.Windows.Forms;

//namespace CurrencyConverterApplication
//{
//    public partial class CurrencyConversion : Form
//    {
//        private readonly RatesRepository _repository = new RatesRepository();
//        private readonly string _initialFrom;
//        private readonly string _initialTo;

//        public CurrencyConversion()
//        {
//            InitializeComponent();
//            MenuHelper.AttachSidebar(this);

//            Load += CurrencyConversion_Load;
//            btnSwap.Click += btnSwap_Click;
//            btnConvert.Click += btnConvert_Click;
//            btnAddFavorite.Click += btnAddFavorite_Click;
//        }

//        public CurrencyConversion(string initialFrom, string initialTo) : this()
//        {
//            _initialFrom = initialFrom?.Trim().ToUpperInvariant();
//            _initialTo = initialTo?.Trim().ToUpperInvariant();
//        }

//        private void CurrencyConversion_Load(object sender, EventArgs e)
//        {
//            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
//            Directory.CreateDirectory(dataFolder);

//            List<string> errors;
//            _repository.LoadFolder(dataFolder, out errors);

//            var latestDate = _repository.AvailableDates.FirstOrDefault();
//            if (latestDate == default(DateTime))
//            {
//                lblLatestDate.Text = "احدث تاريخ اسعار : غير متوفر";
//                return;
//            }

//            lblLatestDate.Text = $"احدث تاريخ اسعار : {latestDate:dd-MM-yyyy}";

//            if (_repository.TryGetByDate(latestDate, out CurrencyRateFile fileData) && fileData?.Rates != null)
//            {
//                var codes = fileData.Rates.Keys
//                    .Select(k => k.Trim().ToUpperInvariant())
//                    .Distinct()
//                    .OrderBy(k => k)
//                    .ToList();

//                if (!codes.Contains("USD"))
//                    codes.Insert(0, "USD");

//                cmbFrom.DataSource = codes.ToList();
//                cmbTo.DataSource = codes.ToList();

//                ApplyInitialPair(codes);
//            }

//            if (errors != null && errors.Count > 0)
//            {
//                MessageBox.Show(
//                    string.Join(Environment.NewLine, errors),
//                    "تنبيه أثناء قراءة ملفات الأسعار",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);
//            }
//        }

//        private void ApplyInitialPair(List<string> codes)
//        {
//            if (!string.IsNullOrWhiteSpace(_initialFrom) && codes.Contains(_initialFrom))
//                cmbFrom.SelectedItem = _initialFrom;

//            if (!string.IsNullOrWhiteSpace(_initialTo) && codes.Contains(_initialTo))
//                cmbTo.SelectedItem = _initialTo;
//            else if (string.IsNullOrWhiteSpace(_initialFrom) && codes.Count > 1)
//                cmbTo.SelectedIndex = 1;
//        }

//        private void btnSwap_Click(object sender, EventArgs e)
//        {
//            if (cmbFrom.Items.Count == 0 || cmbTo.Items.Count == 0)
//                return;

//            object temp = cmbFrom.SelectedItem;
//            cmbFrom.SelectedItem = cmbTo.SelectedItem;
//            cmbTo.SelectedItem = temp;
//        }

//        private void btnAddFavorite_Click(object sender, EventArgs e)
//        {
//            string from = cmbFrom.SelectedItem?.ToString();
//            string to = cmbTo.SelectedItem?.ToString();

//            if (FavoritesStorage.AddFavorite(from, to, out string message))
//            {
//                MessageBox.Show(message, "المفضلة", MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//            else
//            {
//                MessageBox.Show(message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//            }
//        }

//        private void btnConvert_Click(object sender, EventArgs e)
//        {
//            if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out decimal amount) &&
//                !decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out amount))
//            {
//                MessageBox.Show("أدخل مبلغاً صحيحاً.");
//                return;
//            }

//            var latestDate = _repository.AvailableDates.FirstOrDefault();
//            if (latestDate == default(DateTime) || !_repository.TryGetByDate(latestDate, out CurrencyRateFile fileData) || fileData?.Rates == null)
//            {
//                MessageBox.Show("لا توجد بيانات أسعار متاحة للتحويل.");
//                return;
//            }

//            string from = cmbFrom.SelectedItem?.ToString()?.Trim().ToUpperInvariant();
//            string to = cmbTo.SelectedItem?.ToString()?.Trim().ToUpperInvariant();
//            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
//                return;

//            var normalizedRates = fileData.Rates.ToDictionary(
//                kvp => kvp.Key.Trim().ToUpperInvariant(),
//                kvp => kvp.Value);

//            if (!TryGetRate(normalizedRates, from, out decimal rateFrom) ||
//                !TryGetRate(normalizedRates, to, out decimal rateTo))
//            {
//                MessageBox.Show("تعذر العثور على سعر صرف لإحدى العملات المختارة.");
//                return;
//            }

//            if (rateFrom <= 0m)
//            {
//                MessageBox.Show("سعر الصرف غير صالح.");
//                return;
//            }

//            // تحويل من عملة -> USD -> إلى عملة
//            decimal inUsd = amount / rateFrom;
//            decimal result = inUsd * rateTo;

//            txtResult.Text = result.ToString("0.0000", CultureInfo.InvariantCulture);
//        }

//        private static bool TryGetRate(Dictionary<string, decimal> rates, string code, out decimal rate)
//        {
//            if (code == "USD")
//            {
//                rate = 1m;
//                return true;
//            }

//            return rates.TryGetValue(code, out rate);
//        }
//    }
//}

//using CurrencyConverterApp;
//using System;
//using System.Collections.Generic;
//using System.Globalization;
//using System.IO;
//using System.Windows.Forms;
//using System.Linq;

//namespace CurrencyConverterApplication
//{
//    public partial class CurrencyConversion : Form
//    {
//        public CurrencyConversion()
//        {
//            InitializeComponent();
//            MenuHelper.AttachSidebar(this);
//        }
//        private readonly RatesRepository _repository = new RatesRepository();

//        private void CurrencyConversion_Load(object sender, EventArgs e)
//        {
//            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
//            Directory.CreateDirectory(dataFolder);

//            List<string> errors;
//            _repository.LoadFolder(dataFolder, out errors);

//            var latestDate = _repository.AvailableDates.FirstOrDefault();
//            if (latestDate == default(DateTime))
//                return;

//            lblLatestDate.Text = $"احدث تاريخ اسعار : {latestDate:dd-MM-yyyy}";

//            if (_repository.TryGetByDate(latestDate, out CurrencyRateFile fileData))
//            {
//                var codes = fileData.Rates.Keys.Select(k => k.Trim().ToUpperInvariant()).Distinct().OrderBy(k => k).ToList();
//                cmbFrom.DataSource = codes.ToList();
//                cmbTo.DataSource = codes.ToList();
//            }
//        }

//        private void btnSwap_Click(object sender, EventArgs e)
//        {
//            var temp = cmbFrom.SelectedItem;
//            cmbFrom.SelectedItem = cmbTo.SelectedItem;
//            cmbTo.SelectedItem = temp;
//        }

//        private void btnConvert_Click(object sender, EventArgs e)
//        {
//            if (!double.TryParse(txtAmount.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double amount) &&
//                !double.TryParse(txtAmount.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out amount))
//            {
//                MessageBox.Show("أدخل مبلغاً صحيحاً.");
//                return;
//            }

//            var latestDate = _repository.AvailableDates.FirstOrDefault();
//            if (!_repository.TryGetByDate(latestDate, out CurrencyRateFile fileData))
//                return;

//            string from = cmbFrom.SelectedItem?.ToString();
//            string to = cmbTo.SelectedItem?.ToString();
//            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
//                return;

//            double rateFrom = from == "USD" ? 1.0 : fileData.Rates[from];
//            double rateTo = to == "USD" ? 1.0 : fileData.Rates[to];

//            // تحويل من عملة -> USD -> إلى عملة
//            double inUsd = amount / rateFrom;
//            double result = inUsd * rateTo;

//            txtResult.Text = result.ToString("0.0000", CultureInfo.InvariantCulture);
//        }
//    }
//}
