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
    public partial class MainForm : Form
    {
        // إعدادات الاتصال بقاعدة البيانات
        private SqlConnection connection;
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=Dental_Clinic;Integrated Security=true;";
        private int selectedUserId = -1;

        public MainForm()
        {
            InitializeComponent();
            connection = new SqlConnection(connectionString);

            // حل مشكلة "لخبطة الجدول" بمنع التكرار التلقائي للأعمدة
            dgvUsers.AutoGenerateColumns = false;
        }

        // --- نظام التشفير SHA256 لضمان أمان البيانات ---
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

        // --- أحداث تحميل الواجهة ---
       

        private void LoadRolesCombo()
        {
            try
            {
                string query = "SELECT RoleID, RoleName FROM Roles ORDER BY RoleID";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable roles = new DataTable();
                adapter.Fill(roles);

                comboBoxUsers.DataSource = roles;
                comboBoxUsers.DisplayMember = "RoleName";
                comboBoxUsers.ValueMember = "RoleID";
                comboBoxUsers.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("خطأ في جلب الصلاحيات: " + ex.Message); }
        }

        private void LoadUsers()
        {
            try
            {
                string query = @"SELECT u.UserID, u.Username, u.FullName, r.RoleName, 
                                 CASE WHEN u.IsActive = 1 THEN N'نشط' ELSE N'معطل' END AS Status,
                                 u.LastLoginDate, u.CreatedDate FROM Users u 
                                 INNER JOIN Roles r ON u.RoleID = r.RoleID ORDER BY u.UserID DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable users = new DataTable();
                adapter.Fill(users);
                dgvUsers.DataSource = users;

                // ربط الأعمدة يدوياً لضمان عدم ظهور بيانات عشوائية في الجدول
                if (dgvUsers.Columns.Count >= 5)
                {
                    dgvUsers.Columns[0].DataPropertyName = "UserID";
                    dgvUsers.Columns[1].DataPropertyName = "Username";
                    dgvUsers.Columns[2].DataPropertyName = "FullName";
                    dgvUsers.Columns[3].DataPropertyName = "RoleName";
                    dgvUsers.Columns[4].DataPropertyName = "Status";
                }
            }
            catch (Exception ex) { MessageBox.Show("خطأ في تحديث الجدول: " + ex.Message); }
        }

        // --- وظائف الأزرار الأساسية ---

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            EnableInputFields(true);
            txtUsername.Focus();
            lblTitle.Text = "إضافة مستخدم جديد";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || (selectedUserId == -1 && string.IsNullOrWhiteSpace(txtPassword.Text)))
            {
                MessageBox.Show("يرجى إكمال البيانات المطلوبة");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("تأكيد كلمة المرور غير متطابق");
                return;
            }

            try
            {
                connection.Open();
                string query = selectedUserId == -1
                    ? "INSERT INTO Users (Username, PasswordHash, FullName, RoleID, IsActive, CreatedDate) VALUES (@U, @P, @F, @R, @A, GETDATE())"
                    : "UPDATE Users SET Username=@U, FullName=@F, RoleID=@R, IsActive=@A WHERE UserID=@ID";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@U", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@F", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@R", comboBoxUsers.SelectedValue ?? 1);
                cmd.Parameters.AddWithValue("@A", chkIsActive.Checked ? 1 : 0);

                if (selectedUserId == -1)
                    cmd.Parameters.AddWithValue("@P", HashPassword(txtPassword.Text));
                else
                    cmd.Parameters.AddWithValue("@ID", selectedUserId);

                cmd.ExecuteNonQuery();
                MessageBox.Show("تم الحفظ بنجاح.");
                LoadUsers();
                ClearFields();
                EnableInputFields(false);
            }
            catch (Exception ex) { MessageBox.Show("خطأ في الحفظ: " + ex.Message); }
            finally { connection.Close(); }
        }

        

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserId == -1) return;
            if (MessageBox.Show("حذف المستخدم نهائياً؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    connection.Open();
                    new SqlCommand($"DELETE FROM Users WHERE UserID={selectedUserId}", connection).ExecuteNonQuery();
                    connection.Close();
                    LoadUsers();
                    ClearFields();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
                finally { connection.Close(); }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
            EnableInputFields(false);
            lblTitle.Text = "إدارة المستخدمين";
        }

        // --- أحداث إضافية وتفاعلية ---

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                selectedUserId = Convert.ToInt32(row.Cells[0].Value);
                txtUsername.Text = row.Cells[1].Value.ToString();
                txtPassword.Text = row.Cells[2].Value.ToString();

                lblTitle.Text = "تم الاختيار: " + txtUsername.Text;
            }

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // --- الدوال الفاضية المطلوبة لإصلاح أخطاء التصميم (مهمة جداً) ---

        private void label2_Click(object sender, EventArgs e) { } 
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void guna2Panel2_Paint(object sender, PaintEventArgs e) { }
        private void panelBottom_Paint(object sender, PaintEventArgs e) { }
        private void comboBoxUsers_SelectedIndexChanged(object sender, EventArgs e) { }
        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e) { }
        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e) { }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        // --- دوال مساعدة ---
        private void ClearFields()
        {
            txtUsername.Clear(); txtFullName.Clear(); txtPassword.Clear(); txtConfirmPassword.Clear();
            comboBoxUsers.SelectedIndex = -1; selectedUserId = -1; chkIsActive.Checked = true;
        }

        private void EnableInputFields(bool enable)
        {
            txtUsername.Enabled = txtFullName.Enabled = txtPassword.Enabled =
            txtConfirmPassword.Enabled = comboBoxUsers.Enabled = btnSave.Enabled = chkIsActive.Enabled = enable;
        }

        private void btntadel_Click_1(object sender, EventArgs e)
        {
            // --- زر التعديل ---        {
            if (selectedUserId != -1)
            {
                EnableInputFields(true); // تفعيل التكست بوكس للكتابة
                txtUsername.Focus();
                lblTitle.Text = "تعديل بيانات: " + txtUsername.Text;
                btnSave.Enabled = true; // التأكد من تفعيل زر الحفظ
            }
            else
            {
                MessageBox.Show("يرجى تحديد مستخدم من الجدول أولاً بتحديده بالماوس", "تنبيه");
            }
        }

        // --- زر الحذف ---
       
        // --- زر الإلغاء ---
        
        

        private void btnDelete_Click_1(object sender, EventArgs e)
        
        {
            // 1. التحقق من اختيار مستخدم
            if (selectedUserId == -1)
            {
                MessageBox.Show("يرجى تحديد المستخدم المراد حذفه من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. رسالة تأكيد قبل الحذف (لحماية البيانات)
            DialogResult result = MessageBox.Show("هل أنت متأكد من حذف هذا المستخدم نهائياً؟ لا يمكن التراجع عن هذه الخطوة.",
                                                 "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // تأكد هنا من استخدام الاسم الذي عرفته فوق (سواء كان conn أو connection)
                    if (connection.State == ConnectionState.Closed) connection.Open();

                    string query = "DELETE FROM Users WHERE UserID = @id";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@id", selectedUserId);

                    int check = cmd.ExecuteNonQuery();

                    if (check > 0)
                    {
                        MessageBox.Show("تم حذف المستخدم بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsers();  // تحديث الجدول فوراً
                        ClearFields(); // مسح البيانات من التكست بوكس
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء عملية الحذف: " + ex.Message, "خطأ برمي");
                }
                finally
                {
                    connection.Close(); // إغلاق الاتصال دائماً لضمان أداء النظام
                }
            }
        
        }




        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            ClearFields(); // مسح كل التكست بوكس
            EnableInputFields(false); // إغلاق التكست بوكس (قراءة فقط)
            selectedUserId = -1;
            lblTitle.Text = "إدارة المستخدمين";
        }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void comboBoxUsers_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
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
            // إذا تم التأشير على المربع، أظهر الكلمة، وإلا أخفها
            if (chkShowPassword.Checked)
            {
                txtConfirmPassword.UseSystemPasswordChar = false; // إظهار
                txtConfirmPassword.PasswordChar = '\0'; // مسح رمز النجوم
            }
            else
            {
                txtConfirmPassword.UseSystemPasswordChar = true; // إخفاء
                txtConfirmPassword.PasswordChar = '●'; // وضع رمز النجوم
            }

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadRolesCombo();
            LoadUsers();
            EnableInputFields(false);

            txtPassword.UseSystemPasswordChar=true;
            txtConfirmPassword.UseSystemPasswordChar = true;
        }
    } // نهاية الكلاس
} // نهاية النيم-سبيس