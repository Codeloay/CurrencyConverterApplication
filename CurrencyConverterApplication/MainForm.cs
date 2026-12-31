using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApplication
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            MenuHelper.AttachSidebar(this);
            this.Shown += (s, e) => FixLabelsClip();
        }

        private void FixLabelsClip()
        {
            if (panel1 == null) return;

            int sidebarWidth = 250;
            int padding = 16;
            int usableWidth = Math.Max(200, this.ClientSize.Width - sidebarWidth - (padding * 2));

            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.AutoSize = false;
                    lbl.Left = padding;
                    lbl.Width = usableWidth;
                    lbl.Height = Math.Max(lbl.Height, 48);
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                }
            }
        }
    }
}