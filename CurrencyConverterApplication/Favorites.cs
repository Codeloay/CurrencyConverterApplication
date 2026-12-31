using CurrencyConverterApp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverterApplication
{
    public partial class Favorites : Form
    {
        private static readonly Font HeaderFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        private static readonly Font CellFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);

        private List<FavoritePair> _favorites = new List<FavoritePair>();
        private bool _isNavigating;

        public Favorites()
        {
            InitializeComponent();
            MenuHelper.AttachSidebar(this);

            ConfigureGrid();
            StyleFavoritesTable();

            Load += Favorites_Load;
            Resize += Favorites_Resize;
            btnUsePair.Click += BtnUsePair_Click;
            btnDeleteSelected.Click += BtnDeleteSelected_Click;
            DGV_Favorites.CellDoubleClick += DGV_Favorites_CellDoubleClick;
        }

        private void ConfigureGrid()
        {
            DGV_Favorites.AutoGenerateColumns = false;
            DGV_Favorites.ReadOnly = true;
            DGV_Favorites.AllowUserToAddRows = false;
            DGV_Favorites.AllowUserToDeleteRows = false;
            DGV_Favorites.MultiSelect = false;
            DGV_Favorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // الاعتماد على Anchor أو Dock المضبوط في Favorites.Designer.cs
            DGV_Favorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_Favorites.ScrollBars = ScrollBars.Vertical;
            DGV_Favorites.BorderStyle = BorderStyle.None;
            DGV_Favorites.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            DGV_Favorites.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            DGV_Favorites.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            DGV_Favorites.ColumnHeadersHeight = 40;
            DGV_Favorites.RowTemplate.Height = 36;

            ApplyColumnSizing();
        }

        private void Favorites_Resize(object sender, EventArgs e)
        {
            ApplyColumnSizing();
        }

        private void ApplyColumnSizing()
        {
            if (DGV_Favorites.Columns.Contains("colFrom"))
                DGV_Favorites.Columns["colFrom"].FillWeight = 50;

            if (DGV_Favorites.Columns.Contains("colTo"))
                DGV_Favorites.Columns["colTo"].FillWeight = 50;
        }

        private void Favorites_Load(object sender, EventArgs e)
        {
            ApplyColumnSizing();
            LoadAndBindFavorites();
        }

        private void LoadAndBindFavorites()
        {
            _favorites = FavoritesStorage.LoadAll();

            DGV_Favorites.SuspendLayout();
            try
            {
                DGV_Favorites.Rows.Clear();

                foreach (var pair in _favorites)
                {
                    int rowIndex = DGV_Favorites.Rows.Add();
                    var row = DGV_Favorites.Rows[rowIndex];
                    row.Cells["colFrom"].Value = pair.From;
                    row.Cells["colTo"].Value = pair.To;
                }

                ApplyColumnSizing();
                StyleFavoritesTable();
            }
            finally
            {
                DGV_Favorites.ResumeLayout();
            }

            bool hasRows = DGV_Favorites.Rows.Count > 0;
            btnUsePair.Enabled = hasRows;
            btnDeleteSelected.Enabled = hasRows;
        }

        private void BtnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void DGV_Favorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                UseSelectedPair();
            }
        }

        private void UseSelectedPair()
        {
            if (_isNavigating)
                return;

            if (DGV_Favorites.CurrentRow == null)
            {
                MessageBox.Show("اختر زوج عملات أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string from = DGV_Favorites.CurrentRow.Cells["colFrom"].Value?.ToString();
            string to = DGV_Favorites.CurrentRow.Cells["colTo"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
                return;

            _isNavigating = true;
            btnUsePair.Enabled = false;

            try
            {
                var conversionForm = new CurrencyConversion(from, to);
                MenuHelper.NavigateToForm(this, conversionForm);
            }
            catch
            {
                _isNavigating = false;
                btnUsePair.Enabled = DGV_Favorites.Rows.Count > 0;
                throw;
            }
        }

        private void BtnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (DGV_Favorites.CurrentRow == null)
            {
                MessageBox.Show("اختر صفاً لحذفه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int index = DGV_Favorites.CurrentRow.Index;
            if (index < 0 || index >= _favorites.Count)
                return;

            _favorites.RemoveAt(index);
            FavoritesStorage.SaveAll(_favorites);
            LoadAndBindFavorites();
        }

        private void StyleFavoritesTable()
        {
            Color headerNavy = Color.FromArgb(12, 20, 120);
            Color altRowTint = Color.FromArgb(240, 244, 248);
            Color gridBorder = Color.FromArgb(215, 220, 226);
            Color selectionTint = Color.FromArgb(218, 228, 245);

            DGV_Favorites.RowHeadersVisible = false;
            DGV_Favorites.BackgroundColor = Color.White;
            DGV_Favorites.GridColor = gridBorder;

            DGV_Favorites.DefaultCellStyle.BackColor = Color.White;
            DGV_Favorites.DefaultCellStyle.ForeColor = Color.FromArgb(30, 35, 45);
            DGV_Favorites.DefaultCellStyle.SelectionBackColor = selectionTint;
            DGV_Favorites.DefaultCellStyle.SelectionForeColor = headerNavy;
            DGV_Favorites.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DGV_Favorites.DefaultCellStyle.Font = CellFont;

            DGV_Favorites.AlternatingRowsDefaultCellStyle.BackColor = altRowTint;

            DGV_Favorites.EnableHeadersVisualStyles = false;
            DGV_Favorites.ColumnHeadersDefaultCellStyle.BackColor = headerNavy;
            DGV_Favorites.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGV_Favorites.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerNavy;
            DGV_Favorites.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            DGV_Favorites.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DGV_Favorites.ColumnHeadersDefaultCellStyle.Font = HeaderFont;

            foreach (DataGridViewColumn col in DGV_Favorites.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                col.HeaderCell.Style.BackColor = headerNavy;
                col.HeaderCell.Style.ForeColor = Color.White;
                col.HeaderCell.Style.SelectionBackColor = headerNavy;
                col.HeaderCell.Style.SelectionForeColor = Color.White;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
    }

    public sealed class FavoritePair
    {
        public string From { get; set; }
        public string To { get; set; }
    }

    public static class FavoritesStorage
    {
        private static readonly List<FavoritePair> _items = new List<FavoritePair>();

        public static List<FavoritePair> LoadAll()
        {
            return _items
                .Select(p => new FavoritePair { From = p.From, To = p.To })
                .ToList();
        }

        public static void SaveAll(List<FavoritePair> pairs)
        {
            _items.Clear();
            if (pairs == null) return;

            foreach (var p in pairs)
            {
                if (!string.IsNullOrWhiteSpace(p.From) && !string.IsNullOrWhiteSpace(p.To))
                {
                    _items.Add(new FavoritePair
                    {
                        From = p.From.Trim().ToUpperInvariant(),
                        To = p.To.Trim().ToUpperInvariant()
                    });
                }
            }
        }

        public static bool AddFavorite(string from, string to, out string message)
        {
            from = (from ?? string.Empty).Trim().ToUpperInvariant();
            to = (to ?? string.Empty).Trim().ToUpperInvariant();

            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
            {
                message = "اختر العملتين أولاً.";
                return false;
            }

            if (from == to)
            {
                message = "لا يمكن إضافة زوج بنفس العملة.";
                return false;
            }

            bool exists = _items.Any(p => p.From == from && p.To == to);
            if (exists)
            {
                message = "هذا الزوج موجود بالفعل في المفضلة.";
                return false;
            }

            _items.Add(new FavoritePair { From = from, To = to });
            message = "تمت الإضافة إلى المفضلة.";
            return true;
        }

        public static void Clear()
        {
            _items.Clear();
        }
    }
}

//using CurrencyConverterApp;
//using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Windows.Forms;

//namespace CurrencyConverterApplication
//{
//    public partial class Favorites : Form
//    {
//        private static readonly Font HeaderFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
//        private static readonly Font CellFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);

//        private List<FavoritePair> _favorites = new List<FavoritePair>();
//        private bool _isNavigating;

//        public Favorites()
//        {
//            InitializeComponent();
//            MenuHelper.AttachSidebar(this);

//            ConfigureGrid();
//            StyleFavoritesTable();

//            Load += Favorites_Load;
//            Resize += Favorites_Resize;
//            btnUsePair.Click += BtnUsePair_Click;
//            btnDeleteSelected.Click += BtnDeleteSelected_Click;
//            DGV_Favorites.CellDoubleClick += DGV_Favorites_CellDoubleClick;
//        }

//        private void ConfigureGrid()
//        {
//            DGV_Favorites.AutoGenerateColumns = false;
//            DGV_Favorites.ReadOnly = true;
//            DGV_Favorites.AllowUserToAddRows = false;
//            DGV_Favorites.AllowUserToDeleteRows = false;
//            DGV_Favorites.MultiSelect = false;
//            DGV_Favorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

//            // الاعتماد على Anchor أو Dock المضبوط في Favorites.Designer.cs
//            DGV_Favorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            DGV_Favorites.ScrollBars = ScrollBars.Vertical;
//            DGV_Favorites.BorderStyle = BorderStyle.None;
//            DGV_Favorites.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
//            DGV_Favorites.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
//            DGV_Favorites.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
//            DGV_Favorites.ColumnHeadersHeight = 40;
//            DGV_Favorites.RowTemplate.Height = 36;

//            ApplyColumnSizing();
//        }

//        private void Favorites_Resize(object sender, EventArgs e)
//        {
//            ApplyColumnSizing();
//        }

//        private void ApplyColumnSizing()
//        {
//            if (DGV_Favorites.Columns.Contains("colFrom"))
//                DGV_Favorites.Columns["colFrom"].FillWeight = 50;

//            if (DGV_Favorites.Columns.Contains("colTo"))
//                DGV_Favorites.Columns["colTo"].FillWeight = 50;
//        }

//        private void Favorites_Load(object sender, EventArgs e)
//        {
//            ApplyColumnSizing();
//            LoadAndBindFavorites();
//        }

//        private void LoadAndBindFavorites()
//        {
//            _favorites = FavoritesStorage.LoadAll();

//            DGV_Favorites.SuspendLayout();
//            try
//            {
//                DGV_Favorites.Rows.Clear();

//                foreach (var pair in _favorites)
//                {
//                    int rowIndex = DGV_Favorites.Rows.Add();
//                    var row = DGV_Favorites.Rows[rowIndex];
//                    row.Cells["colFrom"].Value = pair.From;
//                    row.Cells["colTo"].Value = pair.To;
//                }

//                ApplyColumnSizing();
//                StyleFavoritesTable();
//            }
//            finally
//            {
//                DGV_Favorites.ResumeLayout();
//            }

//            bool hasRows = DGV_Favorites.Rows.Count > 0;
//            btnUsePair.Enabled = hasRows;
//            btnDeleteSelected.Enabled = hasRows;
//        }

//        private void BtnUsePair_Click(object sender, EventArgs e)
//        {
//            UseSelectedPair();
//        }

//        private void DGV_Favorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex >= 0)
//            {
//                UseSelectedPair();
//            }
//        }

//        private void UseSelectedPair()
//        {
//            if (_isNavigating)
//                return;

//            if (DGV_Favorites.CurrentRow == null)
//            {
//                MessageBox.Show("اختر زوج عملات أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            string from = DGV_Favorites.CurrentRow.Cells["colFrom"].Value?.ToString();
//            string to = DGV_Favorites.CurrentRow.Cells["colTo"].Value?.ToString();

//            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
//                return;

//            _isNavigating = true;
//            btnUsePair.Enabled = false;

//            try
//            {
//                var conversionForm = new CurrencyConversion(from, to);
//                MenuHelper.NavigateToForm(this, conversionForm);
//            }
//            catch
//            {
//                _isNavigating = false;
//                btnUsePair.Enabled = DGV_Favorites.Rows.Count > 0;
//                throw;
//            }
//        }

//        private void BtnDeleteSelected_Click(object sender, EventArgs e)
//        {
//            if (DGV_Favorites.CurrentRow == null)
//            {
//                MessageBox.Show("اختر صفاً لحذفه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            int index = DGV_Favorites.CurrentRow.Index;
//            if (index < 0 || index >= _favorites.Count)
//                return;

//            _favorites.RemoveAt(index);
//            FavoritesStorage.SaveAll(_favorites);
//            LoadAndBindFavorites();
//        }

//        private void StyleFavoritesTable()
//        {
//            Color headerNavy = Color.FromArgb(12, 20, 120);
//            Color altRowTint = Color.FromArgb(240, 244, 248);
//            Color gridBorder = Color.FromArgb(215, 220, 226);
//            Color selectionTint = Color.FromArgb(218, 228, 245);

//            DGV_Favorites.RowHeadersVisible = false;
//            DGV_Favorites.BackgroundColor = Color.White;
//            DGV_Favorites.GridColor = gridBorder;

//            DGV_Favorites.DefaultCellStyle.BackColor = Color.White;
//            DGV_Favorites.DefaultCellStyle.ForeColor = Color.FromArgb(30, 35, 45);
//            DGV_Favorites.DefaultCellStyle.SelectionBackColor = selectionTint;
//            DGV_Favorites.DefaultCellStyle.SelectionForeColor = headerNavy;
//            DGV_Favorites.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
//            DGV_Favorites.DefaultCellStyle.Font = CellFont;

//            DGV_Favorites.AlternatingRowsDefaultCellStyle.BackColor = altRowTint;

//            DGV_Favorites.EnableHeadersVisualStyles = false;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.BackColor = headerNavy;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerNavy;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.Font = HeaderFont;

//            foreach (DataGridViewColumn col in DGV_Favorites.Columns)
//            {
//                col.SortMode = DataGridViewColumnSortMode.NotSortable;
//                col.HeaderCell.Style.BackColor = headerNavy;
//                col.HeaderCell.Style.ForeColor = Color.White;
//                col.HeaderCell.Style.SelectionBackColor = headerNavy;
//                col.HeaderCell.Style.SelectionForeColor = Color.White;
//                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
//            }
//        }
//    }

//    public sealed class FavoritePair
//    {
//        public string From { get; set; }
//        public string To { get; set; }
//    }

//    public static class FavoritesStorage
//    {
//        private static string FilePath =>
//            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "favorites.json");

//        public static List<FavoritePair> LoadAll()
//        {
//            try
//            {
//                if (!File.Exists(FilePath))
//                    return new List<FavoritePair>();

//                string json = File.ReadAllText(FilePath);
//                var items = JsonConvert.DeserializeObject<List<FavoritePair>>(json);
//                return items?
//                    .Where(p => !string.IsNullOrWhiteSpace(p.From) && !string.IsNullOrWhiteSpace(p.To))
//                    .Select(p => new FavoritePair
//                    {
//                        From = p.From.Trim().ToUpperInvariant(),
//                        To = p.To.Trim().ToUpperInvariant()
//                    })
//                    .ToList() ?? new List<FavoritePair>();
//            }
//            catch
//            {
//                return new List<FavoritePair>();
//            }
//        }

//        public static void SaveAll(List<FavoritePair> pairs)
//        {
//            string folder = Path.GetDirectoryName(FilePath);
//            if (!string.IsNullOrEmpty(folder))
//                Directory.CreateDirectory(folder);

//            string json = JsonConvert.SerializeObject(pairs, Formatting.Indented);
//            File.WriteAllText(FilePath, json);
//        }

//        public static bool AddFavorite(string from, string to, out string message)
//        {
//            from = (from ?? string.Empty).Trim().ToUpperInvariant();
//            to = (to ?? string.Empty).Trim().ToUpperInvariant();

//            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
//            {
//                message = "اختر العملتين أولاً.";
//                return false;
//            }

//            if (from == to)
//            {
//                message = "لا يمكن إضافة زوج بنفس العملة.";
//                return false;
//            }

//            var list = LoadAll();
//            bool exists = list.Any(p => p.From == from && p.To == to);
//            if (exists)
//            {
//                message = "هذا الزوج موجود بالفعل في المفضلة.";
//                return false;
//            }

//            list.Add(new FavoritePair { From = from, To = to });
//            SaveAll(list);
//            message = "تمت الإضافة إلى المفضلة.";
//            return true;
//        }
//    }
//}

//using CurrencyConverterApp;
//using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Windows.Forms;

//namespace CurrencyConverterApplication
//{
//    public partial class Favorites : Form
//    {
//        private static readonly Font HeaderFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
//        private static readonly Font CellFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);

//        private List<FavoritePair> _favorites = new List<FavoritePair>();
//        private bool _isNavigating;

//        public Favorites()
//        {
//            InitializeComponent();
//            MenuHelper.AttachSidebar(this);

//            ConfigureGrid();
//            StyleFavoritesTable();

//            Load += Favorites_Load;
//            Resize += Favorites_Resize;
//            btnUsePair.Click += BtnUsePair_Click;
//            btnDeleteSelected.Click += BtnDeleteSelected_Click;
//            DGV_Favorites.CellDoubleClick += DGV_Favorites_CellDoubleClick;
//        }

//        private void ConfigureGrid()
//        {
//            DGV_Favorites.AutoGenerateColumns = false;
//            DGV_Favorites.ReadOnly = true;
//            DGV_Favorites.AllowUserToAddRows = false;
//            DGV_Favorites.AllowUserToDeleteRows = false;
//            DGV_Favorites.MultiSelect = false;
//            DGV_Favorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

//            // الاعتماد على Anchor أو Dock المضبوط في Favorites.Designer.cs
//            DGV_Favorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            DGV_Favorites.ScrollBars = ScrollBars.Vertical;
//            DGV_Favorites.BorderStyle = BorderStyle.None;
//            DGV_Favorites.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
//            DGV_Favorites.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
//            DGV_Favorites.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
//            DGV_Favorites.ColumnHeadersHeight = 40;
//            DGV_Favorites.RowTemplate.Height = 36;

//            ApplyColumnSizing();
//        }

//        private void Favorites_Resize(object sender, EventArgs e)
//        {
//            ApplyColumnSizing();
//        }

//        private void ApplyColumnSizing()
//        {
//            if (DGV_Favorites.Columns.Contains("colFrom"))
//                DGV_Favorites.Columns["colFrom"].FillWeight = 50;

//            if (DGV_Favorites.Columns.Contains("colTo"))
//                DGV_Favorites.Columns["colTo"].FillWeight = 50;
//        }

//        private void Favorites_Load(object sender, EventArgs e)
//        {
//            ApplyColumnSizing();
//            LoadAndBindFavorites();
//        }

//        private void LoadAndBindFavorites()
//        {
//            _favorites = FavoritesStorage.LoadAll();

//            DGV_Favorites.SuspendLayout();
//            try
//            {
//                DGV_Favorites.Rows.Clear();

//                foreach (var pair in _favorites)
//                {
//                    int rowIndex = DGV_Favorites.Rows.Add();
//                    var row = DGV_Favorites.Rows[rowIndex];
//                    row.Cells["colFrom"].Value = pair.From;
//                    row.Cells["colTo"].Value = pair.To;
//                }

//                ApplyColumnSizing();
//                StyleFavoritesTable();
//            }
//            finally
//            {
//                DGV_Favorites.ResumeLayout();
//            }

//            bool hasRows = DGV_Favorites.Rows.Count > 0;
//            btnUsePair.Enabled = hasRows;
//            btnDeleteSelected.Enabled = hasRows;
//        }

//        private void BtnUsePair_Click(object sender, EventArgs e)
//        {
//            UseSelectedPair();
//        }

//        private void DGV_Favorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex >= 0)
//            {
//                UseSelectedPair();
//            }
//        }

//        private void UseSelectedPair()
//        {
//            if (_isNavigating)
//                return;

//            if (DGV_Favorites.CurrentRow == null)
//            {
//                MessageBox.Show("اختر زوج عملات أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            string from = DGV_Favorites.CurrentRow.Cells["colFrom"].Value?.ToString();
//            string to = DGV_Favorites.CurrentRow.Cells["colTo"].Value?.ToString();

//            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
//                return;

//            _isNavigating = true;
//            btnUsePair.Enabled = false;

//            try
//            {
//                var conversionForm = new CurrencyConversion(from, to);
//                conversionForm.StartPosition = FormStartPosition.CenterScreen;
//                conversionForm.FormClosed += (s, args) =>
//                {
//                    if (!IsDisposed)
//                        Close();
//                };

//                conversionForm.Show();
//                Hide();
//            }
//            catch
//            {
//                _isNavigating = false;
//                btnUsePair.Enabled = DGV_Favorites.Rows.Count > 0;
//                throw;
//            }
//        }

//        private void BtnDeleteSelected_Click(object sender, EventArgs e)
//        {
//            if (DGV_Favorites.CurrentRow == null)
//            {
//                MessageBox.Show("اختر صفاً لحذفه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                return;
//            }

//            int index = DGV_Favorites.CurrentRow.Index;
//            if (index < 0 || index >= _favorites.Count)
//                return;

//            _favorites.RemoveAt(index);
//            FavoritesStorage.SaveAll(_favorites);
//            LoadAndBindFavorites();
//        }

//        private void StyleFavoritesTable()
//        {
//            Color headerNavy = Color.FromArgb(12, 20, 120);
//            Color altRowTint = Color.FromArgb(240, 244, 248);
//            Color gridBorder = Color.FromArgb(215, 220, 226);
//            Color selectionTint = Color.FromArgb(218, 228, 245);

//            DGV_Favorites.RowHeadersVisible = false;
//            DGV_Favorites.BackgroundColor = Color.White;
//            DGV_Favorites.GridColor = gridBorder;

//            DGV_Favorites.DefaultCellStyle.BackColor = Color.White;
//            DGV_Favorites.DefaultCellStyle.ForeColor = Color.FromArgb(30, 35, 45);
//            DGV_Favorites.DefaultCellStyle.SelectionBackColor = selectionTint;
//            DGV_Favorites.DefaultCellStyle.SelectionForeColor = headerNavy;
//            DGV_Favorites.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
//            DGV_Favorites.DefaultCellStyle.Font = CellFont;

//            DGV_Favorites.AlternatingRowsDefaultCellStyle.BackColor = altRowTint;

//            DGV_Favorites.EnableHeadersVisualStyles = false;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.BackColor = headerNavy;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerNavy;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
//            DGV_Favorites.ColumnHeadersDefaultCellStyle.Font = HeaderFont;

//            foreach (DataGridViewColumn col in DGV_Favorites.Columns)
//            {
//                col.SortMode = DataGridViewColumnSortMode.NotSortable;
//                col.HeaderCell.Style.BackColor = headerNavy;
//                col.HeaderCell.Style.ForeColor = Color.White;
//                col.HeaderCell.Style.SelectionBackColor = headerNavy;
//                col.HeaderCell.Style.SelectionForeColor = Color.White;
//                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
//            }
//        }
//    }

//    public sealed class FavoritePair
//    {
//        public string From { get; set; }
//        public string To { get; set; }
//    }

//    public static class FavoritesStorage
//    {
//        private static string FilePath =>
//            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "favorites.json");

//        public static List<FavoritePair> LoadAll()
//        {
//            try
//            {
//                if (!File.Exists(FilePath))
//                    return new List<FavoritePair>();

//                string json = File.ReadAllText(FilePath);
//                var items = JsonConvert.DeserializeObject<List<FavoritePair>>(json);
//                return items?
//                    .Where(p => !string.IsNullOrWhiteSpace(p.From) && !string.IsNullOrWhiteSpace(p.To))
//                    .Select(p => new FavoritePair
//                    {
//                        From = p.From.Trim().ToUpperInvariant(),
//                        To = p.To.Trim().ToUpperInvariant()
//                    })
//                    .ToList() ?? new List<FavoritePair>();
//            }
//            catch
//            {
//                return new List<FavoritePair>();
//            }
//        }

//        public static void SaveAll(List<FavoritePair> pairs)
//        {
//            string folder = Path.GetDirectoryName(FilePath);
//            if (!string.IsNullOrEmpty(folder))
//                Directory.CreateDirectory(folder);

//            string json = JsonConvert.SerializeObject(pairs, Formatting.Indented);
//            File.WriteAllText(FilePath, json);
//        }

//        public static bool AddFavorite(string from, string to, out string message)
//        {
//            from = (from ?? string.Empty).Trim().ToUpperInvariant();
//            to = (to ?? string.Empty).Trim().ToUpperInvariant();

//            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
//            {
//                message = "اختر العملتين أولاً.";
//                return false;
//            }

//            if (from == to)
//            {
//                message = "لا يمكن إضافة زوج بنفس العملة.";
//                return false;
//            }

//            var list = LoadAll();
//            bool exists = list.Any(p => p.From == from && p.To == to);
//            if (exists)
//            {
//                message = "هذا الزوج موجود بالفعل في المفضلة.";
//                return false;
//            }

//            list.Add(new FavoritePair { From = from, To = to });
//            SaveAll(list);
//            message = "تمت الإضافة إلى المفضلة.";
//            return true;
//        }
//    }
//}