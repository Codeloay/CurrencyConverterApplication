using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApplication
{
    public partial class SidebarMenuControl : UserControl
    {
        private readonly Panel _headerPanel;
        private readonly Panel _itemsPanel;
        private readonly Button _toggleButton;
        private readonly Label _titleLabel;
        private bool _isExpanded = true;

        private const int ExpandedWidth = 220;
        private const int CollapsedWidth = 54;

        public event Action<string> NavigateRequested;
        public event Action LogoutRequested;

        public SidebarMenuControl()
        {
            RightToLeft = RightToLeft.Yes;
            Dock = DockStyle.Right;
            Width = ExpandedWidth;
            BackColor = Color.FromArgb(12, 12, 120);

            _headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(12, 12, 120)
            };

            _toggleButton = new Button
            {
                Text = "☰",
                Size = new Size(40, 32),
                Location = new Point(8, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                BackColor = Color.White,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            _toggleButton.FlatAppearance.BorderSize = 0;
            _toggleButton.Click += (s, e) => ToggleMenu();

            _titleLabel = new Label
            {
                Text = "القائمة",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 12, 0)
            };

            _headerPanel.Controls.Add(_titleLabel);
            _headerPanel.Controls.Add(_toggleButton);

            _itemsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(12, 12, 120)
            };

            Controls.Add(_itemsPanel);
            Controls.Add(_headerPanel);

            BuildMenuItems();
        }

        private void BuildMenuItems()
        {
            var logoutBtn = new Button
            {
                Text = "تسجيل الخروج",
                Dock = DockStyle.Bottom,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(25, 25, 140),
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 14, 0),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
            logoutBtn.FlatAppearance.BorderSize = 0;
            logoutBtn.Click += (s, e) =>
            {
                if (LogoutRequested != null) LogoutRequested();
            };
            _itemsPanel.Controls.Add(logoutBtn);

            string[] items =
            {
                "التحليل التاريخي",
                "المفضلة",
                "تحويل العملات",
                "اسعار العملات",
                "الرئيسية"
            };

            foreach (var item in items)
            {
                var btn = new Button
                {
                    Text = item,
                    Tag = item,
                    Dock = DockStyle.Top,
                    Height = 44,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleRight,
                    Padding = new Padding(0, 0, 14, 0),
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold)
                };
                btn.FlatAppearance.BorderSize = 0;
                string target = item;
                btn.Click += (s, e) =>
                {
                    if (NavigateRequested != null) NavigateRequested(target);
                };
                _itemsPanel.Controls.Add(btn);
            }
        }

        public void ToggleMenu()
        {
            _isExpanded = !_isExpanded;
            Width = _isExpanded ? ExpandedWidth : CollapsedWidth;

            _titleLabel.Visible = _isExpanded;
            foreach (Control c in _itemsPanel.Controls)
            {
                if (c != _toggleButton)
                    c.Visible = _isExpanded;
            }
        }
    }
}
