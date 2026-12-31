using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverterApp;

namespace CurrencyConverterApplication
{
    public static class MenuHelper
    {
        private const int CollapsedSidebarWidth = 56;
        private static int _expandedSidebarWidth = 220;
        private static bool _isSidebarCollapsed = false;

        public static void AttachSidebar(Form currentForm, int contentMargin = 16)
        {
            if (currentForm == null) return;

            var existingSidebar = currentForm.Controls.OfType<SidebarMenuControl>().FirstOrDefault();
            if (existingSidebar != null)
            {
                ApplyCollapseState(currentForm, existingSidebar);
                FitContentToSidebar(currentForm, contentMargin);
                return;
            }

            var sidebar = new SidebarMenuControl
            {
                Dock = DockStyle.Right
            };

            sidebar.NavigateRequested += target =>
            {
                Form nextForm = CreateTargetForm(target);
                if (nextForm == null || nextForm.GetType() == currentForm.GetType())
                {
                    nextForm?.Dispose();
                    return;
                }

                NavigateToForm(currentForm, nextForm);
            };

            sidebar.LogoutRequested += () =>
            {
                LogoutToLogin(currentForm);
            };

            currentForm.SuspendLayout();
            currentForm.Controls.Add(sidebar);
            sidebar.BringToFront();

            if (sidebar.Width > CollapsedSidebarWidth)
                _expandedSidebarWidth = sidebar.Width;

            AttachCollapseButton(currentForm, sidebar, contentMargin);
            ApplyCollapseState(currentForm, sidebar);
            currentForm.ResumeLayout(true);

            FitContentToSidebar(currentForm, contentMargin);

            currentForm.Resize -= OnFormResize;
            currentForm.Resize += OnFormResize;
        }

        private static void LogoutToLogin(Form currentForm)
        {
            FavoritesStorage.Clear();

            var loginForm = new form_login
            {
                StartPosition = FormStartPosition.CenterScreen
            };

            bool isLoggingOut = true;
            loginForm.FormClosed += (s, args) =>
            {
                if (isLoggingOut)
                    Application.Exit();
            };

            loginForm.Show();

            var openForms = Application.OpenForms.Cast<Form>()
                .Where(f => f != loginForm && !f.IsDisposed)
                .ToList();

            foreach (var form in openForms)
            {
                if (form == currentForm)
                {
                    form.Hide();
                    form.Close();
                }
                else
                {
                    form.Close();
                }
            }

            isLoggingOut = false;
        }

        private static void AttachCollapseButton(Form form, SidebarMenuControl sidebar, int contentMargin)
        {
            var existingBtn = form.Controls.Find("btnToggleSidebar", true).FirstOrDefault() as Button;
            if (existingBtn != null) return;

            var btnToggle = new Button
            {
                Name = "btnToggleSidebar",
                Text = "☰",
                Width = 40,
                Height = 34,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(24, 36, 145),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnToggle.FlatAppearance.BorderSize = 0;

            void PositionButton()
            {
                if (form.IsDisposed || sidebar.IsDisposed || btnToggle.IsDisposed) return;
                btnToggle.Location = new Point(
                    Math.Max(8, form.ClientSize.Width - sidebar.Width - btnToggle.Width - 10),
                    10);
            }

            btnToggle.Click += (s, e) =>
            {
                if (!_isSidebarCollapsed && sidebar.Width > CollapsedSidebarWidth)
                    _expandedSidebarWidth = sidebar.Width;

                _isSidebarCollapsed = !_isSidebarCollapsed;
                ApplyCollapseState(form, sidebar);
                PositionButton();
                FitContentToSidebar(form, contentMargin);
                form.PerformLayout();
            };

            form.Controls.Add(btnToggle);
            btnToggle.BringToFront();
            PositionButton();

            form.Resize += (s, e) => PositionButton();
        }

        private static void ApplyCollapseState(Form form, SidebarMenuControl sidebar)
        {
            if (form == null || sidebar == null || sidebar.IsDisposed) return;

            sidebar.SuspendLayout();
            sidebar.Width = _isSidebarCollapsed ? CollapsedSidebarWidth : _expandedSidebarWidth;

            foreach (Control child in sidebar.Controls)
            {
                if (child.Name == "btnToggleSidebar") continue;
                child.Visible = !_isSidebarCollapsed;
            }

            sidebar.ResumeLayout(true);

            var toggleBtn = form.Controls.Find("btnToggleSidebar", true).FirstOrDefault() as Button;
            if (toggleBtn != null)
            {
                toggleBtn.Text = _isSidebarCollapsed ? "»" : "☰";
                toggleBtn.Location = new Point(
                    Math.Max(8, form.ClientSize.Width - sidebar.Width - toggleBtn.Width - 10),
                    10);
                toggleBtn.BringToFront();
            }
        }

        public static void NavigateToForm(Form currentForm, Form nextForm)
        {
            if (currentForm == null || nextForm == null || currentForm.IsDisposed)
                return;

            // الحفاظ على الحجم والموضع لتفادي قفزات التخطيط، مع حد أدنى آمن لـ CurrencyConversion
            nextForm.StartPosition = FormStartPosition.Manual;
            int minW = nextForm is CurrencyConversion ? 960 : 0;
            int minH = nextForm is CurrencyConversion ? 540 : 0;

            nextForm.Size = new Size(
                Math.Max(currentForm.Width, minW),
                Math.Max(currentForm.Height, minH));
            nextForm.Location = currentForm.Location;

            bool isNavigatingForward = false;

            nextForm.Shown += (s, e) =>
            {
                var sidebar = nextForm.Controls.OfType<SidebarMenuControl>().FirstOrDefault();
                if (sidebar != null)
                    ApplyCollapseState(nextForm, sidebar);

                FitContentToSidebar(nextForm);
                nextForm.PerformLayout();
            };

            nextForm.FormClosed += (s, e) =>
            {
                if (isNavigatingForward || currentForm.IsDisposed)
                    return;

                if (currentForm is MainForm)
                {
                    currentForm.Show();
                    currentForm.BringToFront();
                }
                else if (!currentForm.Visible)
                {
                    currentForm.Close();
                }
            };

            isNavigatingForward = true;
            nextForm.Show();
            currentForm.Hide();
            isNavigatingForward = false;
        }

        private static Form CreateTargetForm(string target)
        {
            switch (target)
            {
                case "الرئيسية":
                    return new MainForm();
                case "اسعار العملات":
                    return new DailyPrice();
                case "تحويل العملات":
                    return new CurrencyConversion();
                case "المفضلة":
                    return new Favorites();
                case "التحليل التاريخي":
                    return new His_Anal();
                default:
                    return null;
            }
        }

        private static void OnFormResize(object sender, EventArgs e)
        {
            if (sender is Form form && !form.IsDisposed)
                FitContentToSidebar(form);
        }

        public static void FitContentToSidebar(Form form, int margin = 16)
        {
            if (form == null || form.IsDisposed) return;

            var sidebar = form.Controls.OfType<SidebarMenuControl>().FirstOrDefault();
            int actualSidebarWidth = (sidebar != null && sidebar.Visible) ? sidebar.Width : 0;

            // المساحة الفعلية المتاحة بعد أن يحجز DockStyle.Right عرض الشريط الجانبي
            int usableWidth = Math.Max(280, form.ClientSize.Width - actualSidebarWidth - (margin * 2));

            foreach (Control ctrl in form.Controls)
            {
                if (ctrl is SidebarMenuControl || ctrl.Name == "btnToggleSidebar") continue;

                if (ctrl is Panel pnl)
                {
                    if (pnl.Dock == DockStyle.Fill)
                    {
                        // هامش متساوٍ فقط؛ لا نضيف actualSidebarWidth لتفادي الضغط المزدوج
                        pnl.Padding = new Padding(margin, pnl.Padding.Top, margin, pnl.Padding.Bottom);
                    }
                    else if (pnl.Dock == DockStyle.None)
                    {
                        pnl.Width = Math.Min(pnl.Width, usableWidth);
                        if (pnl.Right > form.ClientSize.Width - actualSidebarWidth - margin)
                            pnl.Left = Math.Max(margin, form.ClientSize.Width - actualSidebarWidth - margin - pnl.Width);
                    }
                }
                else if (ctrl is DataGridView dgv && ctrl.Dock == DockStyle.None)
                {
                    dgv.Width = Math.Min(dgv.Width, usableWidth);
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
        }
    }
}

//using System;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;
//using CurrencyConverterApp;

//namespace CurrencyConverterApplication
//{
//    public static class MenuHelper
//    {
//        private const int CollapsedSidebarWidth = 56;
//        private static int _expandedSidebarWidth = 220;
//        private static bool _isSidebarCollapsed = false;

//        public static void AttachSidebar(Form currentForm, int contentMargin = 16)
//        {
//            if (currentForm == null) return;

//            var existingSidebar = currentForm.Controls.OfType<SidebarMenuControl>().FirstOrDefault();
//            if (existingSidebar != null)
//            {
//                ApplyCollapseState(currentForm, existingSidebar);
//                FitContentToSidebar(currentForm, contentMargin);
//                return;
//            }

//            var sidebar = new SidebarMenuControl
//            {
//                Dock = DockStyle.Right
//            };

//            sidebar.NavigateRequested += target =>
//            {
//                Form nextForm = CreateTargetForm(target);
//                if (nextForm == null || nextForm.GetType() == currentForm.GetType())
//                {
//                    nextForm?.Dispose();
//                    return;
//                }

//                NavigateToForm(currentForm, nextForm);
//            };

//            sidebar.LogoutRequested += () =>
//            {
//                Application.Exit();
//            };

//            currentForm.SuspendLayout();
//            currentForm.Controls.Add(sidebar);
//            sidebar.BringToFront();

//            if (sidebar.Width > CollapsedSidebarWidth)
//                _expandedSidebarWidth = sidebar.Width;

//            AttachCollapseButton(currentForm, sidebar, contentMargin);
//            ApplyCollapseState(currentForm, sidebar);
//            currentForm.ResumeLayout(true);

//            FitContentToSidebar(currentForm, contentMargin);

//            currentForm.Resize -= OnFormResize;
//            currentForm.Resize += OnFormResize;
//        }

//        private static void AttachCollapseButton(Form form, SidebarMenuControl sidebar, int contentMargin)
//        {
//            var existingBtn = form.Controls.Find("btnToggleSidebar", true).FirstOrDefault() as Button;
//            if (existingBtn != null) return;

//            var btnToggle = new Button
//            {
//                Name = "btnToggleSidebar",
//                Text = "☰",
//                Width = 40,
//                Height = 34,
//                FlatStyle = FlatStyle.Flat,
//                BackColor = Color.FromArgb(24, 36, 145),
//                ForeColor = Color.White,
//                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
//                Cursor = Cursors.Hand,
//                Anchor = AnchorStyles.Top | AnchorStyles.Right
//            };
//            btnToggle.FlatAppearance.BorderSize = 0;

//            void PositionButton()
//            {
//                if (form.IsDisposed || sidebar.IsDisposed || btnToggle.IsDisposed) return;
//                btnToggle.Location = new Point(
//                    Math.Max(8, form.ClientSize.Width - sidebar.Width - btnToggle.Width - 10),
//                    10);
//            }

//            btnToggle.Click += (s, e) =>
//            {
//                if (!_isSidebarCollapsed && sidebar.Width > CollapsedSidebarWidth)
//                    _expandedSidebarWidth = sidebar.Width;

//                _isSidebarCollapsed = !_isSidebarCollapsed;
//                ApplyCollapseState(form, sidebar);
//                PositionButton();
//                FitContentToSidebar(form, contentMargin);
//                form.PerformLayout();
//            };

//            form.Controls.Add(btnToggle);
//            btnToggle.BringToFront();
//            PositionButton();

//            form.Resize += (s, e) => PositionButton();
//        }

//        private static void ApplyCollapseState(Form form, SidebarMenuControl sidebar)
//        {
//            if (form == null || sidebar == null || sidebar.IsDisposed) return;

//            sidebar.SuspendLayout();
//            sidebar.Width = _isSidebarCollapsed ? CollapsedSidebarWidth : _expandedSidebarWidth;

//            foreach (Control child in sidebar.Controls)
//            {
//                if (child.Name == "btnToggleSidebar") continue;
//                child.Visible = !_isSidebarCollapsed;
//            }

//            sidebar.ResumeLayout(true);

//            var toggleBtn = form.Controls.Find("btnToggleSidebar", true).FirstOrDefault() as Button;
//            if (toggleBtn != null)
//            {
//                toggleBtn.Text = _isSidebarCollapsed ? "»" : "☰";
//                toggleBtn.Location = new Point(
//                    Math.Max(8, form.ClientSize.Width - sidebar.Width - toggleBtn.Width - 10),
//                    10);
//                toggleBtn.BringToFront();
//            }
//        }

//        public static void NavigateToForm(Form currentForm, Form nextForm)
//        {
//            if (currentForm == null || nextForm == null || currentForm.IsDisposed)
//                return;

//            // الحفاظ على الحجم والموضع لتفادي قفزات التخطيط، مع حد أدنى آمن لـ CurrencyConversion
//            nextForm.StartPosition = FormStartPosition.Manual;
//            int minW = nextForm is CurrencyConversion ? 960 : 0;
//            int minH = nextForm is CurrencyConversion ? 540 : 0;

//            nextForm.Size = new Size(
//                Math.Max(currentForm.Width, minW),
//                Math.Max(currentForm.Height, minH));
//            nextForm.Location = currentForm.Location;

//            bool isNavigatingForward = false;

//            nextForm.Shown += (s, e) =>
//            {
//                var sidebar = nextForm.Controls.OfType<SidebarMenuControl>().FirstOrDefault();
//                if (sidebar != null)
//                    ApplyCollapseState(nextForm, sidebar);

//                FitContentToSidebar(nextForm);
//                nextForm.PerformLayout();
//            };

//            nextForm.FormClosed += (s, e) =>
//            {
//                if (isNavigatingForward || currentForm.IsDisposed)
//                    return;

//                if (currentForm is MainForm)
//                {
//                    currentForm.Show();
//                    currentForm.BringToFront();
//                }
//                else if (!currentForm.Visible)
//                {
//                    currentForm.Close();
//                }
//            };

//            isNavigatingForward = true;
//            nextForm.Show();
//            currentForm.Hide();
//            isNavigatingForward = false;
//        }

//        private static Form CreateTargetForm(string target)
//        {
//            switch (target)
//            {
//                case "الرئيسية":
//                    return new MainForm();
//                case "اسعار العملات":
//                    return new DailyPrice();
//                case "تحويل العملات":
//                    return new CurrencyConversion();
//                case "المفضلة":
//                    return new Favorites();
//                case "التحليل التاريخي":
//                    return new His_Anal();
//                default:
//                    return null;
//            }
//        }

//        private static void OnFormResize(object sender, EventArgs e)
//        {
//            if (sender is Form form && !form.IsDisposed)
//                FitContentToSidebar(form);
//        }

//        public static void FitContentToSidebar(Form form, int margin = 16)
//        {
//            if (form == null || form.IsDisposed) return;

//            var sidebar = form.Controls.OfType<SidebarMenuControl>().FirstOrDefault();
//            int actualSidebarWidth = (sidebar != null && sidebar.Visible) ? sidebar.Width : 0;

//            // المساحة الفعلية المتاحة بعد أن يحجز DockStyle.Right عرض الشريط الجانبي
//            int usableWidth = Math.Max(280, form.ClientSize.Width - actualSidebarWidth - (margin * 2));

//            foreach (Control ctrl in form.Controls)
//            {
//                if (ctrl is SidebarMenuControl || ctrl.Name == "btnToggleSidebar") continue;

//                if (ctrl is Panel pnl)
//                {
//                    if (pnl.Dock == DockStyle.Fill)
//                    {
//                        // هامش متساوٍ فقط؛ لا نضيف actualSidebarWidth لتفادي الضغط المزدوج
//                        pnl.Padding = new Padding(margin, pnl.Padding.Top, margin, pnl.Padding.Bottom);
//                    }
//                    else if (pnl.Dock == DockStyle.None)
//                    {
//                        pnl.Width = Math.Min(pnl.Width, usableWidth);
//                        if (pnl.Right > form.ClientSize.Width - actualSidebarWidth - margin)
//                            pnl.Left = Math.Max(margin, form.ClientSize.Width - actualSidebarWidth - margin - pnl.Width);
//                    }
//                }
//                else if (ctrl is DataGridView dgv && ctrl.Dock == DockStyle.None)
//                {
//                    dgv.Width = Math.Min(dgv.Width, usableWidth);
//                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//                }
//            }
//        }
//    }
//}

//using System;
//using System.Linq;
//using System.Windows.Forms;
//using CurrencyConverterApp;

//namespace CurrencyConverterApplication
//{
//    public static class MenuHelper
//    {
//        public static void AttachSidebar(Form currentForm, int contentMargin = 16)
//        {
//            if (currentForm == null) return;

//            // منع إضافة الشريط أو ربط الأحداث أكثر من مرة على نفس الفورم
//            if (currentForm.Controls.OfType<SidebarMenuControl>().Any())
//            {
//                FitContentToSidebar(currentForm, contentMargin);
//                return;
//            }

//            var sidebar = new SidebarMenuControl
//            {
//                Dock = DockStyle.Right
//            };

//            sidebar.NavigateRequested += target =>
//            {
//                Form nextForm = CreateTargetForm(target);
//                if (nextForm == null || nextForm.GetType() == currentForm.GetType())
//                {
//                    nextForm?.Dispose();
//                    return;
//                }

//                NavigateToForm(currentForm, nextForm);
//            };

//            sidebar.LogoutRequested += () =>
//            {
//                Application.Exit();
//            };

//            currentForm.SuspendLayout();
//            currentForm.Controls.Add(sidebar);
//            sidebar.BringToFront();
//            currentForm.ResumeLayout(true);

//            FitContentToSidebar(currentForm, contentMargin);

//            currentForm.Resize -= OnFormResize;
//            currentForm.Resize += OnFormResize;
//        }

//        public static void NavigateToForm(Form currentForm, Form nextForm)
//        {
//            if (currentForm == null || nextForm == null || currentForm.IsDisposed)
//                return;

//            // الحفاظ على الحجم والموضع لتفادي قفزات التخطيط، مع حد أدنى آمن لـ CurrencyConversion
//            nextForm.StartPosition = FormStartPosition.Manual;
//            int minW = nextForm is CurrencyConversion ? 960 : 0;
//            int minH = nextForm is CurrencyConversion ? 540 : 0;

//            nextForm.Size = new System.Drawing.Size(
//                Math.Max(currentForm.Width, minW),
//                Math.Max(currentForm.Height, minH));
//            nextForm.Location = currentForm.Location;

//            bool isNavigatingForward = false;

//            nextForm.Shown += (s, e) =>
//            {
//                FitContentToSidebar(nextForm);
//                nextForm.PerformLayout();
//            };

//            nextForm.FormClosed += (s, e) =>
//            {
//                if (isNavigatingForward || currentForm.IsDisposed)
//                    return;

//                if (currentForm is MainForm)
//                {
//                    currentForm.Show();
//                    currentForm.BringToFront();
//                }
//                else if (!currentForm.Visible)
//                {
//                    currentForm.Close();
//                }
//            };

//            isNavigatingForward = true;
//            nextForm.Show();
//            currentForm.Hide();
//            isNavigatingForward = false;
//        }

//        private static Form CreateTargetForm(string target)
//        {
//            switch (target)
//            {
//                case "الرئيسية":
//                    return new MainForm();
//                case "اسعار العملات":
//                    return new DailyPrice();
//                case "تحويل العملات":
//                    return new CurrencyConversion();
//                case "المفضلة":
//                    return new Favorites();
//                case "التحليل التاريخي":
//                    return new His_Anal();
//                default:
//                    return null;
//            }
//        }

//        private static void OnFormResize(object sender, EventArgs e)
//        {
//            if (sender is Form form && !form.IsDisposed)
//                FitContentToSidebar(form);
//        }

//        public static void FitContentToSidebar(Form form, int margin = 16)
//        {
//            if (form == null || form.IsDisposed) return;

//            var sidebar = form.Controls.OfType<SidebarMenuControl>().FirstOrDefault();
//            int actualSidebarWidth = (sidebar != null && sidebar.Visible) ? sidebar.Width : 0;

//            // المساحة الفعلية المتاحة بعد أن يحجز DockStyle.Right عرض الشريط الجانبي
//            int usableWidth = Math.Max(280, form.ClientSize.Width - actualSidebarWidth - (margin * 2));

//            foreach (Control ctrl in form.Controls)
//            {
//                if (ctrl is SidebarMenuControl) continue;

//                if (ctrl is Panel pnl)
//                {
//                    if (pnl.Dock == DockStyle.Fill)
//                    {
//                        // هامش متساوٍ فقط؛ لا نضيف actualSidebarWidth لتفادي الضغط المزدوج
//                        pnl.Padding = new Padding(margin, pnl.Padding.Top, margin, pnl.Padding.Bottom);
//                    }
//                    else if (pnl.Dock == DockStyle.None)
//                    {
//                        pnl.Width = Math.Min(pnl.Width, usableWidth);
//                        if (pnl.Right > form.ClientSize.Width - actualSidebarWidth - margin)
//                            pnl.Left = Math.Max(margin, form.ClientSize.Width - actualSidebarWidth - margin - pnl.Width);
//                    }
//                }
//                else if (ctrl is DataGridView dgv && ctrl.Dock == DockStyle.None)
//                {
//                    dgv.Width = Math.Min(dgv.Width, usableWidth);
//                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//                }
//            }
//        }
//    }
//}