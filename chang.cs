using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace عيادة_الاسنان
{
    public partial class chang : Form
    {
        // الاتصال بقاعدة البيانات
        SqlConnection conn = new SqlConnection( @"Server=(localdb)\MSSQLLocalDB;Database=Dental_Clinic;Integrated Security=true;");


        public chang()
        {
            InitializeComponent();
        }

        // دالة التشفير SHA256
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // جرب استخدام Unicode بدلاً من UTF8 
                // لأن القيمة الموجودة في القاعدة قد تكون مشفرة بهذا النوع
                byte[] bytes = sha256.ComputeHash(Encoding.Unicode.GetBytes(password));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("X2"));
                }
                return builder.ToString();
            }
        }

        // --- حدث زر التحديث (حفظ كلمة المرور الجديدة) ---
        private void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            // 1. التحقق من ملء الحقول
            if (string.IsNullOrWhiteSpace(txtOldPassword.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("يرجى ملء كافة الحقول","تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. التحقق من تطابق كلمة المرور الجديدة مع التأكيد
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("كلمة المرور الجديدة غير متطابقة مع حقل التأكيد", "خطأ",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string oldHash = HashPassword(txtOldPassword.Text);
                string newHash = HashPassword(txtNewPassword.Text);

                conn.Open();

                // 3. التأكد من صحة كلمة المرور القديمة في قاعدة البيانات
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE PasswordHash = @oldP";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@oldP", oldHash);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    // 4. تنفيذ التحديث لكلمة المرور الجديدة
                    string updateQuery = "UPDATE Users SET PasswordHash = @newP WHERE PasswordHash = @oldP";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                    updateCmd.Parameters.AddWithValue("@newP", newHash);
                    updateCmd.Parameters.AddWithValue("@oldP", oldHash);

                    updateCmd.ExecuteNonQuery();

                    // --- الجزء الذي سألت عنه: إغلاق وإعادة تشغيل النظام ---
                    MessageBox.Show("تم تغيير كلمة المرور بنجاح، يرجى تسجيل الدخول مجدداً بالبيانات الجديدة.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // إعادة تشغيل البرنامج بالكامل ليعود لصفحة تسجيل الدخول (Form1)
                    Application.Restart();
                }
                else
                {
                    MessageBox.Show("كلمة المرور القديمة التي أدخلتها غير صحيحة!", "خطأ",MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الاتصال: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        // --- حدث زر الإلغاء ---
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // إغلاق هذه الواجهة والعودة للواجهة الرئيسية (main)
            this.Close();
        }

        // ملاحظة: يمكنك إضافة حدث Load إذا أردت تهيئة أي شيء عند فتح الواجهة
        private void chang_Load(object sender, EventArgs e)
        {
            // تأكد أن الحقول تخفي كلمة المرور عند الكتابة
            txtOldPassword.UseSystemPasswordChar = true;
            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
        }
    




        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
