using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using BaiTapCuoiKiXml.Helpers;

namespace BaiTapCuoiKiXml.Forms
{
    public partial class LoginForm : Form
    {
        public bool IsAuthenticated { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                panelUsername.BackColor = Color.FromArgb(254, 226, 226);
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                panelPassword.BackColor = Color.FromArgb(254, 226, 226);
                return;
            }

            // Reset background color
            panelUsername.BackColor = Color.FromArgb(248, 250, 252);
            panelPassword.BackColor = Color.FromArgb(248, 250, 252);

            // Kiểm tra kết nối database
            string errorMessage;
            if (!DatabaseHelper.TestConnection(out errorMessage))
            {
                MessageBox.Show($"Không thể kết nối đến cơ sở dữ liệu!\n\n{errorMessage}\n\n" +
                    "Vui lòng kiểm tra lại:\n" +
                    "1. SQL Server đã được khởi động\n" +
                    "2. Connection string trong App.config\n" +
                    "3. Database 'baicuoiki' đã được tạo",
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Thực hiện đăng nhập
            btnLogin.Enabled = false;
            btnLogin.Text = "⏳ Đang đăng nhập...";
            btnLogin.BackColor = Color.FromArgb(100, 116, 139);

            var admin = AuthHelper.Authenticate(username, password);

            btnLogin.Enabled = true;
            btnLogin.Text = "🔓 Đăng nhập";
            btnLogin.BackColor = Color.FromArgb(59, 130, 246);

            if (admin != null)
            {
                AuthHelper.SetCurrentUser(admin);
                IsAuthenticated = true;

                // Hiển thị thông báo thành công
                MessageBox.Show($"Đăng nhập thành công!\n\nChào mừng {admin.FullName}!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                // Kiểm tra xem có tìm thấy user không
                string checkUserQuery = "SELECT COUNT(*) FROM Admins WHERE Username = @Username";
                var checkParams = new SqlParameter[]
                {
                    new SqlParameter("@Username", username)
                };

                var userExists = DatabaseHelper.ExecuteScalar(checkUserQuery, checkParams);
                bool userFound = userExists != null && Convert.ToInt32(userExists) > 0;

                if (!userFound)
                {
                    MessageBox.Show($"❌ Không tìm thấy tài khoản!\n\n" +
                        $"Tên đăng nhập: '{username}'\n\n" +
                        "Vui lòng kiểm tra lại tên đăng nhập!",
                        "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    panelUsername.BackColor = Color.FromArgb(254, 226, 226);
                }
                else
                {
                    MessageBox.Show($"❌ Mật khẩu không đúng!\n\n" +
                        $"Tên đăng nhập: {username}\n\n" +
                        "Vui lòng kiểm tra lại mật khẩu.",
                        "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    panelPassword.BackColor = Color.FromArgb(254, 226, 226);
                }

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                // Hiển thị mật khẩu
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '\0';
                chkShowPassword.Text = "👁 Ẩn mật khẩu";
            }
            else
            {
                // Ẩn mật khẩu
                txtPassword.UseSystemPasswordChar = true;
                txtPassword.PasswordChar = '●';
                chkShowPassword.Text = "👁 Hiển thị mật khẩu";
            }
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Ngăn tiếng beep
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Ngăn tiếng beep
                btnLogin_Click(sender, e);
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            panelUsername.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            panelPassword.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblFooter_Click(object sender, EventArgs e)
        {

        }
    }
}