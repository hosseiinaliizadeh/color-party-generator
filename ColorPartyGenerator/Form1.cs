using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CollWithRandom
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int colorsCounter = 0;

        private void Form1_Load(object sender, EventArgs e)
        {
            lblPartyyyyy.Visible = false;

            // تنظیم حالت OwnerDraw برای کنترل رنگ
            lstboxColors.DrawMode = DrawMode.OwnerDrawFixed;

            // اتصال رویداد رسم
            lstboxColors.DrawItem += lstboxColors_DrawItem;
        }

        // لیست برای نگهداری رنگ‌ها
        List<Color> itemColors = new List<Color>();


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtColor.Text)) return;
            colorsCounter++;

            // اصلاح حروف اول رنگ
            char firstChar = char.ToUpper(txtColor.Text[0]);
            string restLower = txtColor.Text.Substring(1).ToLower();
            string firstUpperWord = firstChar + restLower;

            // سعی کن رنگ رو از نامش بسازی
            Color c = Color.FromName(firstUpperWord);
            bool known = c.IsKnownColor;
            if (!known)
                c = Color.Black;

            // ذخیره رنگ برای این آیتم
            itemColors.Add(c);

            // Show the actual color name and its numeric codes in the existing list.
            lstboxColors.Items.Add(colorsCounter + ") " +
                (known ? c.Name : firstUpperWord + " (fallback: Black)") + " | " + ColorCodes(c));
            lstboxColors.HorizontalScrollbar = true;
            lstboxColors.HorizontalExtent = Math.Max(lstboxColors.HorizontalExtent,
                TextRenderer.MeasureText(lstboxColors.Items[lstboxColors.Items.Count - 1].ToString(), lstboxColors.Font).Width + 30);

            txtColor.Clear();
            txtColor.Focus();
        }

        // رویداد رسم آیتم‌ها
        private void lstboxColors_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= itemColors.Count) return;

            e.DrawBackground();

            // رنگ مخصوص هر آیتم
            Color c = itemColors[e.Index];
            string text = lstboxColors.Items[e.Index].ToString();

            // Keep the color visible as a swatch, while the name and codes remain readable.
            Rectangle swatch = new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 2, 14, Math.Max(1, e.Bounds.Height - 4));
            using (SolidBrush brush = new SolidBrush(c))
                e.Graphics.FillRectangle(brush, swatch);
            e.Graphics.DrawRectangle(SystemPens.ControlDark, swatch);
            Rectangle textBounds = new Rectangle(e.Bounds.X + 21, e.Bounds.Y, Math.Max(1, e.Bounds.Width - 21), e.Bounds.Height);
            using (SolidBrush brush = new SolidBrush(e.ForeColor))
                e.Graphics.DrawString(text, e.Font, brush, textBounds);

            e.DrawFocusRectangle();
        }

        private void checkbtnRandom_CheckedChanged(object sender, EventArgs e)
        {
            // فعال یا غیرفعال کردن کنترل‌ها بر اساس وضعیت چک‌باکس
            if (checkbtnRandom.Checked)
            {
                txtColor.Enabled = false;
                txtColor.Clear();
                btnAddColor.Enabled = false;
                lstboxColors.Enabled = false;
                lstboxColors.Items.Clear();
                itemColors.Clear();
                btnEdit.Enabled = false;
                btnRemove.Enabled = false;
            }
            else
            {
                txtColor.Enabled = true;
                btnAddColor.Enabled = true;
                lstboxColors.Enabled = true;
                btnEdit.Enabled = true;
                btnRemove.Enabled = true;
            }
        }

        private void btnStartPartyyyyy_Click(object sender, EventArgs e)
        {
            lblPartyyyyy.Visible = true;
            lblAddColor.Text = "";

            ///////////////// Screen Size After Start /////////////////
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;
            this.Location = new Point(0, 0);
            this.Size = new Size(screenWidth, screenHeight);

            ///////////////// Hide Elements After Start /////////////////
            lblAddColor.Visible = false;
            txtColor.Visible = false;
            btnAddColor.Visible = false;
            lstboxColors.Visible = false;
            checkbtnRandom.Visible = false;
            btnEdit.Visible = false;
            btnRemove.Visible = false;
            btnStartPartyyyyy.Visible = false;

            timer.Start();
        }

        private void timer_Tick(object sender, EventArgs e)
        {

            ///////////////// Start Partyyyyy (; /////////////////
            if (checkbtnRandom.Checked)
            {
                Random rndRGB = new Random();
                //Random rndG = new Random();
                //Random rndB = new Random();
                int r = rndRGB.Next(256);
                int g = rndRGB.Next(256);
                int b = rndRGB.Next(256);

                this.BackColor = Color.FromArgb(r, g, b);

                //////////////////////

                int screenWidth = Screen.PrimaryScreen.Bounds.Width;
                int screenHeight = Screen.PrimaryScreen.Bounds.Height;
                //Random rndLblPositionW = new Random();
                //Random rndLblPositionH = new Random();
                Random rndLblPositionHandW = new Random();
                int rndLblPosW = rndLblPositionHandW.Next(0, screenWidth);
                int rndLblPosH = rndLblPositionHandW.Next(0, screenHeight);

                lblPartyyyyy.Location = new Point(rndLblPosW, rndLblPosH);

                //////////////////////

                Font LargeFont = new Font("Arial", 25, FontStyle.Bold);

                lblPartyyyyy.Font = LargeFont;
                lblPartyyyyy.Text = ColorCodes(this.BackColor) + " | " + NamedColor(this.BackColor);
                KeepColorLabelVisible();
            }
            else
            {
                Random rndColorIndx = new Random();
                int rndClrIndx = rndColorIndx.Next(itemColors.Count);

                int screenWidth = Screen.PrimaryScreen.Bounds.Width;
                int screenHeight = Screen.PrimaryScreen.Bounds.Height;
                //Random rndLblPositionW = new Random();
                //Random rndLblPositionH = new Random();
                Random rndLblPositionHandW = new Random();
                int rndLblPosW = rndLblPositionHandW.Next(0, screenWidth);
                int rndLblPosH = rndLblPositionHandW.Next(0, screenHeight);

                lblPartyyyyy.Location = new Point(rndLblPosW, rndLblPosH);

                this.BackColor = itemColors[rndClrIndx];

                Font LargeFont = new Font("Arial", 25, FontStyle.Bold);

                lblPartyyyyy.Font = LargeFont;
                lblPartyyyyy.Text = itemColors[rndClrIndx].Name + " | " + ColorCodes(itemColors[rndClrIndx]);
                KeepColorLabelVisible();
            }
        }
        // A random RGB color need not have an exact .NET name. Report the nearest
        // opaque, non-system KnownColor, using squared RGB distance.
        private static string ColorCodes(Color color)
        {
            return string.Format("RGB({0}, {1}, {2}) | #{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B);
        }

        private static string NamedColor(Color color)
        {
            Color best = Color.Black;
            int bestDistance = int.MaxValue;
            foreach (KnownColor known in Enum.GetValues(typeof(KnownColor)))
            {
                Color candidate = Color.FromKnownColor(known);
                if (candidate.IsSystemColor || candidate.A != 255) continue;
                int dr = candidate.R - color.R, dg = candidate.G - color.G, db = candidate.B - color.B;
                int distance = dr * dr + dg * dg + db * db;
                if (distance < bestDistance)
                {
                    best = candidate;
                    bestDistance = distance;
                }
            }
            return bestDistance == 0 ? best.Name : "Nearest: " + best.Name;
        }

        private void KeepColorLabelVisible()
        {
            lblPartyyyyy.ForeColor = (0.299 * BackColor.R + 0.587 * BackColor.G + 0.114 * BackColor.B) >= 128 ? Color.Black : Color.White;
            int width = Math.Max(0, ClientSize.Width - lblPartyyyyy.Width);
            int height = Math.Max(0, ClientSize.Height - lblPartyyyyy.Height);
            lblPartyyyyy.Location = new Point(Math.Min(lblPartyyyyy.Left, width), Math.Min(lblPartyyyyy.Top, height));
        }
    }
}