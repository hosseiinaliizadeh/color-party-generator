using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CollWithRandom
{
    public partial class Form2 : Form
    {
        Array colors;

        public Form2()
        {
            InitializeComponent();
        }

        public Array clr { get; set; }
        
        private void Form2_Load(object sender, EventArgs e)
        {
            colors = clr;

            //..
        }
    }
}




/////////////////////////////////
///


//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace CollWithRandom
//{
//    public partial class Form1 : Form
//    {
//        string nowColor;
//        int colorsCounter = 0;
//        List<string> colorsList = new List<string>();

//        public Form1()
//        {
//            InitializeComponent();
//        }

//        private void btnAddColor_Click(object sender, EventArgs e)
//        {
//            //colorsCounter++;

//            //char firstChar = char.ToUpper(txtColor.Text[0]);
//            //string restLower = txtColor.Text.Substring(1).ToLower();
//            //string firstUpperWord = firstChar + restLower;
//            ////nowColor = firstUpperWord;

//            //lstboxColors.Items.Add(colorsCounter + ") " + firstUpperWord);

//            //int indx = lstboxColors.Items.Count - 1;
//            //lstboxColors.Items.IndexOf(indx);



//            //lstboxColors.ForeColor = Color.FromName(firstUpperWord);

//            //colorsList.Add(txtColor.Text);

//            //txtColor.Clear();
//            //txtColor.Focus();

//            //lstboxColors.ForeColor = lstboxColors.Items.Count - 1;
//            //lstboxColors.Items.Add(txtColor.Text.Trim());

//            //if (!string.IsNullOrWhiteSpace(txtColor.Text))
//            //{
//            //    lstboxColors.Items.Add(txtColor.Text.Trim());
//            //    txtColor.Clear();
//            //}


//            //////////////////////////
//            ///

//            colorsCounter++;

//            // اصلاح حروف اول رنگ
//            char firstChar = char.ToUpper(txtColor.Text[0]);
//            string restLower = txtColor.Text.Substring(1).ToLower();
//            string firstUpperWord = firstChar + restLower;

//            // اضافه کردن به ListBox
//            lstboxColors.Items.Add(colorsCounter + ") " + firstUpperWord);

//            // سعی کن رنگ رو از نامش بسازی
//            Color c = Color.FromName(firstUpperWord);
//            if (!c.IsKnownColor)
//                c = Color.Black;

//            // ذخیره رنگ برای این آیتم
//            colorsList.Add(c);

//            txtColor.Clear();
//            txtColor.Focus();
//        }

//        private void txtColor_KeyDown(object sender, KeyEventArgs e)
//        {
//            if (e.KeyValue == 39 || e.KeyValue == 40)
//            {
//                btnAddColor.Focus();
//            }
//        }

//        private void btnAddColor_KeyDown(object sender, KeyEventArgs e)
//        {
//            if (e.KeyValue == 39 || e.KeyValue == 40)
//            {
//                txtColor.Focus();
//            }
//        }

//        private void Form1_Load(object sender, EventArgs e)
//        {
//            // تنظیم حالت OwnerDraw برای کنترل رنگ
//            lstboxColors.DrawMode = DrawMode.OwnerDrawFixed;

//            // اتصال رویداد رسم
//            lstboxColors.DrawItem += lstboxColors_DrawItem;
//        }

//        private void lstboxColors_DrawItem(object sender, DrawItemEventArgs e)
//        {
//            //if (e.Index < 0) return;

//            //string colorName = lstboxColors.Items[e.Index].ToString();
//            //Color color;

//            //// تلاش برای تبدیل متن به رنگ
//            //try
//            //{
//            //    color = Color.FromName(colorName);
//            //    if (!color.IsKnownColor) // اگر اسم اشتباه بود، سیاه نشون بده
//            //        color = Color.Black;
//            //}
//            //catch
//            //{
//            //    color = Color.Black;
//            //}

//            //// رسم پس‌زمینه آیتم (برای انتخاب‌شده‌ها)
//            //e.DrawBackground();

//            //// رسم متن با رنگ مربوطه
//            //using (SolidBrush brush = new SolidBrush(color))
//            //{
//            //    e.Graphics.DrawString(colorName, e.Font, brush, e.Bounds);
//            //}

//            //e.DrawFocusRectangle();


//            if (e.Index < 0) return;

//            e.DrawBackground();

//            // رنگ مخصوص هر آیتم
//            Color c = colorsList[e.Index];
//            string text = lstboxColors.Items[e.Index].ToString();

//            using (SolidBrush brush = new SolidBrush(c))
//            {
//                e.Graphics.DrawString(text, e.Font, brush, e.Bounds);
//            }

//            e.DrawFocusRectangle();
//        }
//    }
//}



////////////////////
///