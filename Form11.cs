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
    public partial class Form11 : Form

    {
        bool isCollapsed = false; // هل الجدول مخفي حالياً؟
        int originalWidth = 0;    // سنخزن العرض الأصلي هنا
        public Form11()
        {
            InitializeComponent();
            
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2TileButton3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button9_Click(object sender, EventArgs e)
        {
            // 1. نقوم بإنشاء نسخة (Instance) من اليوزر كنترول
            UserControl4 uc = new UserControl4();

            // 2. نجعل اليوزر كنترول يملأ مساحة البانل بالكامل
            uc.Dock = DockStyle.Fill;

            // 3. تنظيف البانل p5 من أي محتوى سابق (اختياري حسب رغبتك)
            p5.Controls.Clear();

            // 4. إضافة اليوزر كنترول إلى مجموعة عناصر البانل
            p5.Controls.Add(uc);

            // 5. إحضار الكنترول للمقدمة لضمان ظهوره
            uc.BringToFront();
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            // 1. نقوم بإنشاء نسخة (Instance) من اليوزر كنترول
            UserControl3 uc = new UserControl3();

            // 2. نجعل اليوزر كنترول يملأ مساحة البانل بالكامل
            uc.Dock = DockStyle.Fill;

            // 3. تنظيف البانل p5 من أي محتوى سابق (اختياري حسب رغبتك)
            p5.Controls.Clear();

            // 4. إضافة اليوزر كنترول إلى مجموعة عناصر البانل
            p5.Controls.Add(uc);

            // 5. إحضار الكنترول للمقدمة لضمان ظهوره
            uc.BringToFront();
        }

        private void guna2Panel14_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            // حفظ العرض الذي صممته في البداية
            originalWidth = tableLayoutPanel4.Width;

            // ضبط مؤقت الحركة
            animationTimer.Interval = 10;

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button13_Click(object sender, EventArgs e)
        {
            // 1. نقوم بإنشاء نسخة (Instance) من اليوزر كنترول
            UserControl11 uc = new UserControl11();

            // 2. نجعل اليوزر كنترول يملأ مساحة البانل بالكامل
            uc.Dock = DockStyle.Fill;

            // 3. تنظيف البانل p5 من أي محتوى سابق (اختياري حسب رغبتك)
            p5.Controls.Clear();

            // 4. إضافة اليوزر كنترول إلى مجموعة عناصر البانل
            p5.Controls.Add(uc);

            // 5. إحضار الكنترول للمقدمة لضمان ظهوره
            uc.BringToFront();
        }
            

        private void guna2Button11_Click(object sender, EventArgs e)
        {
            // 1. نقوم بإنشاء نسخة (Instance) من اليوزر كنترول
            UserControl9 uc = new UserControl9();

            // 2. نجعل اليوزر كنترول يملأ مساحة البانل بالكامل
            uc.Dock = DockStyle.Fill;

            // 3. تنظيف البانل p5 من أي محتوى سابق (اختياري حسب رغبتك)
            p5.Controls.Clear();

            // 4. إضافة اليوزر كنترول إلى مجموعة عناصر البانل
            p5.Controls.Add(uc);

            // 5. إحضار الكنترول للمقدمة لضمان ظهوره
            uc.BringToFront();
        }

        private void guna2Button8_Click(object sender, EventArgs e)
        {
            // 1. نقوم بإنشاء نسخة (Instance) من اليوزر كنترول
            UserControl3 uc = new UserControl3();

            // 2. نجعل اليوزر كنترول يملأ مساحة البانل بالكامل
            uc.Dock = DockStyle.Fill;

            // 3. تنظيف البانل p5 من أي محتوى سابق (اختياري حسب رغبتك)
            p5.Controls.Clear();

            // 4. إضافة اليوزر كنترول إلى مجموعة عناصر البانل
            p5.Controls.Add(uc);

            // 5. إحضار الكنترول للمقدمة لضمان ظهوره
            uc.BringToFront();
        }

        private void guna2Button14_Click(object sender, EventArgs e)
        {
            // 1. نقوم بإنشاء نسخة (Instance) من اليوزر كنترول
            UserControl7 uc = new UserControl7();

            // 2. نجعل اليوزر كنترول يملأ مساحة البانل بالكامل
            uc.Dock = DockStyle.Fill;

            // 3. تنظيف البانل p5 من أي محتوى سابق (اختياري حسب رغبتك)
            p5.Controls.Clear();

            // 4. إضافة اليوزر كنترول إلى مجموعة عناصر البانل
            p5.Controls.Add(uc);

            // 5. إحضار الكنترول للمقدمة لضمان ظهوره
            uc.BringToFront();
        }

        private void guna2Button10_Click(object sender, EventArgs e)
        {
            // 1. نقوم بإنشاء نسخة (Instance) من اليوزر كنترول
            UserControl1 uc = new UserControl1();

            // 2. نجعل اليوزر كنترول يملأ مساحة البانل بالكامل
            uc.Dock = DockStyle.Fill;

            // 3. تنظيف البانل p5 من أي محتوى سابق (اختياري حسب رغبتك)
            p5.Controls.Clear();

            // 4. إضافة اليوزر كنترول إلى مجموعة عناصر البانل
            p5.Controls.Add(uc);

            // 5. إحضار الكنترول للمقدمة لضمان ظهوره
            uc.BringToFront();
        }

       

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            animationTimer.Start();
        }

        private void animationTimer_Tick(object sender, EventArgs e)
        {
            int speed = 25; // يمكنك زيادة هذا الرقم لزيادة السرعة

            if (!isCollapsed) // حالة الإغلاق (من اليمين لليسار)
            {
                if (tableLayoutPanel4.Width > speed)
                {
                    tableLayoutPanel4.Width -= speed;
                }
                else
                {
                    tableLayoutPanel4.Width = 0;
                    tableLayoutPanel4.Visible = false;
                    isCollapsed = true;
                    animationTimer.Stop();
                }
            }
            else // حالة الإظهار (التمدد لليسار)
            {
                tableLayoutPanel4.Visible = true;
                if (tableLayoutPanel4.Width < originalWidth - speed)
                {
                    tableLayoutPanel4.Width += speed;
                }
                else
                {
                    tableLayoutPanel4.Width = originalWidth;
                    isCollapsed = false;
                    animationTimer.Stop();
                }
            }
        }

        private void guna2Button12_Click(object sender, EventArgs e)
        {
            // 1. إنشاء نسخة (Object) من الفورم الثانية
            Form2 frm = new Form2();

            // 2. إظهار الفورم الثانية
            frm.Show();

            // 3. (اختياري) إخفاء الفورم الحالية إذا كنت لا تريد بقاء الشاشتين معاً
            // this.Hide();
        }
    }
    }










