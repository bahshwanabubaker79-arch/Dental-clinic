using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace عيادة_الاسنان
{
    public partial class Form1 : Form
    {

        private SqlConnection connection;
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=Dental_Clinic;Integrated Security=true;";



        private void LoginForm_Load(object sender, EventArgs e)
        {
            // تعيين النص الترحيبي
          //  lblDateTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // تفعيل مؤقت لتحديث الوقت

        }
        public Form1()
        {
            InitializeComponent();
            // يجب إضافة هذا السطر هنا لتعريف الاتصال
            connection = new SqlConnection(connectionString);
            txtPassword.UseSystemPasswordChar = true;
        }



        private void LoginForm_load(object sender, EventArgs e)
        {



            // guna2PictureBox1.Dock = DockStyle.Fill;
            //guna2PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel2dd_Paint(object sender, PaintEventArgs e)
        {
            // Dock = DockStyle.Fill;
            // BackColor=Color.FromArgb(80,0,0,0);
        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {
        }

        private void rightPanel1_Paint(object sender, PaintEventArgs e)
        {
           // rightPanel1.Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(245, 245, 250);
        }

        private void leftPanel2_Paint(object sender, PaintEventArgs e)
        {
            
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void btnLogin_Click(object sender, EventArgs e)
        {

            
            
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // 1. التحقق من إدخال البيانات
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. تشفير كلمة المرور (استخدام الدالة التي قمنا بتعديلها للصيغة الستة عشرية Hex)
                string hashedPassword = HashPassword(password);

                // 3. فتح الاتصال
                if (connection.State == ConnectionState.Open) connection.Close();
                connection.Open();

                // 4. فحص وجود المستخدم
                string checkUserQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                using (SqlCommand checkCmd = new SqlCommand(checkUserQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    int userExists = (int)checkCmd.ExecuteScalar();

                    if (userExists == 0)
                    {
                        MessageBox.Show($"خطأ: اسم المستخدم ({username}) غير موجود!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // 5. مطابقة الاسم مع الباسورد المشفر (PasswordHash)
                string query = @"
            SELECT u.UserID, u.Username, u.FullName, u.RoleID, u.IsActive, r.RoleName
            FROM Users u
            INNER JOIN Roles r ON u.RoleID = r.RoleID
            WHERE u.Username = @Username AND u.PasswordHash = @Password";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", hashedPassword);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            bool isActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                            if (!isActive)
                            {
                                MessageBox.Show("هذا الحساب معطل.", "حساب معطل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            // حفظ الجلسة
                            Session.CurrentUser = new UserSession
                            {
                                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                                Username = reader.GetString(reader.GetOrdinal("Username")),
                                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                                RoleID = reader.GetInt32(reader.GetOrdinal("RoleID")),
                                RoleName = reader.GetString(reader.GetOrdinal("RoleName"))
                            };

                            reader.Close();
                            connection.Close();

                            // تحديث التاريخ وفتح النموذج الثاني
                            UpdateLastLoginDate(Session.CurrentUser.UserID);
                            MessageBox.Show($"مرحباً {Session.CurrentUser.FullName}", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            this.Hide();
                            Form2 mainPage = new Form2();
                            mainPage.Show();
                        }
                        else
                        {
                            // هنا سيعمل التشفير الآن لأننا حولناه إلى Hex ليطابق القيمة 9D39...
                            MessageBox.Show("كلمة المرور غير صحيحة!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
        }

        // تحديث آخر تاريخ تسجيل دخول
        private void UpdateLastLoginDate(int userId)
        {
            try
            {
                string query = "UPDATE Users SET LastLoginDate = GETDATE() WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@UserID", userId);
                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                // لا نعرض رسالة خطأ هنا لأنها ليست حرجة
                Console.WriteLine("خطأ في تحديث تاريخ الدخول: " + ex.Message);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        // دالة تشفير كلمة المرور (SHA256)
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }




        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel9_Paint(object sender, PaintEventArgs e)
        {

        }


        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged_1(object sender, EventArgs e)
        {
            // إذا تم التأشير على المربع، أظهر الكلمة، وإلا أخفها
            if (chkShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false; // إظهار
                txtPassword.PasswordChar = '\0'; // مسح رمز النجوم
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true; // إخفاء
                txtPassword.PasswordChar = '●'; // وضع رمز النجوم
            }
        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
    }

    // كلاس لحفظ بيانات المستخدم الحالي (Session)
    public class UserSession
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
    }

    public static class Session
    {
        public static UserSession CurrentUser { get; set; }
    }



