using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace عيادة_الاسنان
{
    public partial class SplashScreen : Form
    {
        public SplashScreen()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // زيادة قيمة شريط التحميل تدريجياً
            guna2ProgressBar1.Value += 2;

            // إذا اكتمل التحميل (وصل لـ 100)
            if (guna2ProgressBar1.Value >= 100)
            {
                timer1.Stop(); // أوقف العداد

                // إظهار واجهة تسجيل الدخول التي صممتها سابقاً
                // بافتراض أن اسمها LoginForm
                Form1 login = new Form1();
                login.Show();

                // إخفاء شاشة الشعار الحالية
                this.Hide();
            }
        }
    

        private void SplashScreen_Load(object sender, EventArgs e)
        {

        }

        private void guna2ProgressBar1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
