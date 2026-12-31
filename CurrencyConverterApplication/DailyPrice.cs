using CurrencyConverterApplication;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class DailyPrice : Form
    {
        private readonly RatesRepository _repository = new RatesRepository();
        private bool _isUpdatingDates;

        public DailyPrice()
        {
            InitializeComponent();
            MenuHelper.AttachSidebar(this);

            DGV_CoinTable.AutoGenerateColumns = false;
            DGV_CoinTable.ReadOnly = true;
            DGV_CoinTable.AllowUserToAddRows = false;
            DGV_CoinTable.AllowUserToDeleteRows = false;

            StyleImportButton();
            StyleCoinTable();

            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            btnImport.Click += BtnImport_Click;
        }

        private void StyleImportButton()
        {
            btnImport.Text = "استيراد";
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.BackColor = Color.FromArgb(32, 96, 150);
            btnImport.ForeColor = Color.White;
            btnImport.Cursor = Cursors.Hand;
        }

        private void DailyPrice_Load(object sender, EventArgs e)
        {
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            Directory.CreateDirectory(dataFolder);

            List<string> errors;
            _repository.LoadFolder(dataFolder, out errors);

            RefreshDatesComboBox(null);
            StyleCoinTable();

            if (errors != null && errors.Count > 0)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, errors),
                    "تنبيه أثناء قراءة ملفات الأسعار",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void RefreshDatesComboBox(DateTime? preferredDate)
        {
            var dates = _repository.AvailableDates.ToList();
            if (dates.Count == 0)
            {
                comboBox1.DataSource = null;
                DGV_CoinTable.Rows.Clear();
                UpdateCountLabel();
                StyleCoinTable();
                return;
            }

            var displayItems = dates
                .Select(d => new DateItem
                {
                    Date = d,
                    Label = d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)
                })
                .ToList();

            _isUpdatingDates = true;
            comboBox1.DisplayMember = "Label";
            comboBox1.ValueMember = "Date";
            comboBox1.DataSource = displayItems;
            _isUpdatingDates = false;

            CurrencyRateFile preferredFile;
            DateTime target = preferredDate.HasValue && _repository.TryGetByDate(preferredDate.Value, out preferredFile)
                ? preferredDate.Value
                : dates.First();

            for (int i = 0; i < displayItems.Count; i++)
            {
                if (displayItems[i].Date.Date == target.Date)
                {
                    comboBox1.SelectedIndex = i;
                    break;
                }
            }

            LoadDateIntoGrid(target);
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDates)
                return;

            DateItem selected = comboBox1.SelectedItem as DateItem;
            if (selected != null)
            {
                LoadDateIntoGrid(selected.Date);
            }
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            ImportRatesFiles();
        }

        private void Label3_Click(object sender, EventArgs e)
        {
            ImportRatesFiles();
        }

        private void ImportRatesFiles()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "استيراد ملف أسعار JSON";
                dialog.Filter = "JSON Files (*.json)|*.json";
                dialog.Multiselect = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
                Directory.CreateDirectory(dataFolder);

                var errors = new List<string>();
                var copiedPaths = new List<string>();

                foreach (string filePath in dialog.FileNames)
                {
                    string destPath = Path.Combine(dataFolder, Path.GetFileName(filePath));
                    File.Copy(filePath, destPath, true);
                    copiedPaths.Add(destPath);
                }

                _repository.LoadFiles(copiedPaths, errors);

                DateTime? newestImported = _repository.AvailableDates.FirstOrDefault();
                RefreshDatesComboBox(newestImported == default(DateTime) ? (DateTime?)null : newestImported);
                StyleCoinTable();

                if (errors.Count > 0)
                {
                    MessageBox.Show(
                        string.Join(Environment.NewLine, errors),
                        "أخطاء في بعض الملفات المستوردة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("تم استيراد الملفات وتحديث الجدول بنجاح.");
                }
            }
        }

        private void LoadDateIntoGrid(DateTime date)
        {
            CurrencyRateFile fileData;
            if (!_repository.TryGetByDate(date, out fileData))
            {
                DGV_CoinTable.Rows.Clear();
                UpdateCountLabel();
                StyleCoinTable();
                return;
            }

            DGV_CoinTable.SuspendLayout();
            try
            {
                DGV_CoinTable.Rows.Clear();

                foreach (var item in fileData.Rates)
                {
                    string code = item.Key.Trim().ToUpperInvariant();
                    string name = RatesRepository.GetArabicName(code);
                    string rate = item.Value.ToString("0.0000", CultureInfo.InvariantCulture);

                    int rowIndex = DGV_CoinTable.Rows.Add();
                    var row = DGV_CoinTable.Rows[rowIndex];
                    row.Cells["colCode"].Value = code;
                    row.Cells["colName"].Value = name;
                    row.Cells["colPerDollar"].Value = rate;
                }

                UpdateCountLabel();
                StyleCoinTable();
            }
            finally
            {
                DGV_CoinTable.ResumeLayout();
            }
        }

        private void UpdateCountLabel()
        {
            nu_coin.Text = $"عدد العملات : {DGV_CoinTable.Rows.Count}";
        }
        //private void UpdateCountLabel()
        //{
        //    if (lblCount != null)
        //    {
        //        lblCount.Text = $"عدد العملات : {DGV_CoinTable.Rows.Count}";
        //    }
        //}

        private void StyleCoinTable()
        {
            Color headerNavy = Color.FromArgb(12, 20, 120);
            Color altRowTint = Color.FromArgb(240, 244, 248);
            Color gridBorder = Color.FromArgb(215, 220, 226);

            DGV_CoinTable.RowHeadersVisible = false;
            DGV_CoinTable.BackgroundColor = Color.White;
            DGV_CoinTable.GridColor = gridBorder;
            DGV_CoinTable.DefaultCellStyle.BackColor = Color.White;
            DGV_CoinTable.AlternatingRowsDefaultCellStyle.BackColor = altRowTint;

            DGV_CoinTable.EnableHeadersVisualStyles = false;
            DGV_CoinTable.ColumnHeadersDefaultCellStyle.BackColor = headerNavy;
            DGV_CoinTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGV_CoinTable.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerNavy;
            DGV_CoinTable.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            foreach (DataGridViewColumn col in DGV_CoinTable.Columns)
            {
                col.HeaderCell.Style.BackColor = headerNavy;
                col.HeaderCell.Style.ForeColor = Color.White;
                col.HeaderCell.Style.SelectionBackColor = headerNavy;
                col.HeaderCell.Style.SelectionForeColor = Color.White;
            }
        }

        private sealed class DateItem
        {
            public DateTime Date { get; set; }
            public string Label { get; set; }
        }
    }
}

//using CurrencyConverterApplication;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Globalization;
//using System.IO;
//using System.Linq;
//using System.Windows.Forms;

//namespace CurrencyConverterApp
//{
//    public partial class DailyPrice : Form
//    {
//        private readonly RatesRepository _repository = new RatesRepository();
//        private bool _isUpdatingDates;

//        public DailyPrice()
//        {
//            InitializeComponent();
//            MenuHelper.AttachSidebar(this);

//            DGV_CoinTable.AutoGenerateColumns = false;
//            DGV_CoinTable.ReadOnly = true;
//            DGV_CoinTable.AllowUserToAddRows = false;
//            DGV_CoinTable.AllowUserToDeleteRows = false;

//            StyleCoinTable();

//            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
//            label3.Click += Label3_Click;
//        }

//        private void DailyPrice_Load(object sender, EventArgs e)
//        {
//            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
//            List<string> errors;
//            _repository.LoadFolder(dataFolder, out errors);

//            RefreshDatesComboBox(null);
//            StyleCoinTable();

//            if (errors != null && errors.Count > 0)
//            {
//                MessageBox.Show(
//                    string.Join(Environment.NewLine, errors),
//                    "تنبيه أثناء قراءة ملفات الأسعار",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);
//            }
//        }

//        private void RefreshDatesComboBox(DateTime? preferredDate)
//        {
//            var dates = _repository.AvailableDates.ToList();
//            if (dates.Count == 0)
//            {
//                comboBox1.DataSource = null;
//                DGV_CoinTable.Rows.Clear();
//                StyleCoinTable();
//                return;
//            }

//            var displayItems = dates
//                .Select(d => new DateItem
//                {
//                    Date = d,
//                    Label = d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)
//                })
//                .ToList();

//            _isUpdatingDates = true;
//            comboBox1.DisplayMember = "Label";
//            comboBox1.ValueMember = "Date";
//            comboBox1.DataSource = displayItems;
//            _isUpdatingDates = false;

//            CurrencyRateFile preferredFile;
//            DateTime target = preferredDate.HasValue && _repository.TryGetByDate(preferredDate.Value, out preferredFile)
//                ? preferredDate.Value
//                : dates.First();

//            for (int i = 0; i < displayItems.Count; i++)
//            {
//                if (displayItems[i].Date.Date == target.Date)
//                {
//                    comboBox1.SelectedIndex = i;
//                    break;
//                }
//            }

//            LoadDateIntoGrid(target);
//        }

//        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            if (_isUpdatingDates)
//                return;

//            DateItem selected = comboBox1.SelectedItem as DateItem;
//            if (selected != null)
//            {
//                LoadDateIntoGrid(selected.Date);
//            }
//        }

//        private void Label3_Click(object sender, EventArgs e)
//        {
//            using (var dialog = new OpenFileDialog())
//            {
//                dialog.Title = "استيراد ملف أسعار JSON";
//                dialog.Filter = "JSON Files (*.json)|*.json";
//                dialog.Multiselect = true;

//                if (dialog.ShowDialog() != DialogResult.OK)
//                    return;

//                string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
//                Directory.CreateDirectory(dataFolder);

//                var errors = new List<string>();
//                var copiedPaths = new List<string>();

//                foreach (string filePath in dialog.FileNames)
//                {
//                    string destPath = Path.Combine(dataFolder, Path.GetFileName(filePath));
//                    File.Copy(filePath, destPath, true);
//                    copiedPaths.Add(destPath);
//                }

//                _repository.LoadFiles(copiedPaths, errors);

//                DateTime? newestImported = _repository.AvailableDates.FirstOrDefault();
//                RefreshDatesComboBox(newestImported == default(DateTime) ? (DateTime?)null : newestImported);
//                StyleCoinTable();

//                if (errors.Count > 0)
//                {
//                    MessageBox.Show(
//                        string.Join(Environment.NewLine, errors),
//                        "أخطاء في بعض الملفات المستوردة",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                }
//                else
//                {
//                    MessageBox.Show("تم استيراد الملفات وتحديث الجدول بنجاح.");
//                }
//            }
//        }

//        private void LoadDateIntoGrid(DateTime date)
//        {
//            CurrencyRateFile fileData;
//            if (!_repository.TryGetByDate(date, out fileData))
//            {
//                DGV_CoinTable.Rows.Clear();
//                StyleCoinTable();
//                return;
//            }

//            DGV_CoinTable.SuspendLayout();
//            try
//            {
//                DGV_CoinTable.Rows.Clear();

//                foreach (var item in fileData.Rates)
//                {
//                    string code = item.Key.Trim().ToUpperInvariant();
//                    string name = RatesRepository.GetArabicName(code);
//                    string rate = item.Value.ToString("0.0000", CultureInfo.InvariantCulture);

//                    int rowIndex = DGV_CoinTable.Rows.Add();
//                    var row = DGV_CoinTable.Rows[rowIndex];
//                    row.Cells["colCode"].Value = code;
//                    row.Cells["colName"].Value = name;
//                    row.Cells["colPerDollar"].Value = rate;
//                }

//                StyleCoinTable();
//            }
//            finally
//            {
//                DGV_CoinTable.ResumeLayout();
//            }
//        }

//        private void StyleCoinTable()
//        {
//            Color headerNavy = Color.FromArgb(12, 20, 120);
//            Color altRowTint = Color.FromArgb(240, 244, 248);
//            Color gridBorder = Color.FromArgb(215, 220, 226);

//            DGV_CoinTable.RowHeadersVisible = false;
//            DGV_CoinTable.BackgroundColor = Color.White;
//            DGV_CoinTable.GridColor = gridBorder;
//            DGV_CoinTable.DefaultCellStyle.BackColor = Color.White;
//            DGV_CoinTable.AlternatingRowsDefaultCellStyle.BackColor = altRowTint;

//            DGV_CoinTable.EnableHeadersVisualStyles = false;
//            DGV_CoinTable.ColumnHeadersDefaultCellStyle.BackColor = headerNavy;
//            DGV_CoinTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
//            DGV_CoinTable.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerNavy;
//            DGV_CoinTable.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

//            foreach (DataGridViewColumn col in DGV_CoinTable.Columns)
//            {
//                col.HeaderCell.Style.BackColor = headerNavy;
//                col.HeaderCell.Style.ForeColor = Color.White;
//                col.HeaderCell.Style.SelectionBackColor = headerNavy;
//                col.HeaderCell.Style.SelectionForeColor = Color.White;
//            }
//        }

//        private sealed class DateItem
//        {
//            public DateTime Date { get; set; }
//            public string Label { get; set; }
//        }
//    }
//}