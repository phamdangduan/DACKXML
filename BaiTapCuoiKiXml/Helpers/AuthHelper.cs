using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using BaiTapCuoiKiXml.Models;

namespace BaiTapCuoiKiXml.Helpers
{
    public static class AuthHelper
    {
        private static Admin _currentUser;
        public static Admin CurrentUser => _currentUser;

        public static bool IsLoggedIn => _currentUser != null;

        public static void SetCurrentUser(Admin admin)
        {
            _currentUser = admin;
        }

        public static void Logout()
        {
            _currentUser = null;
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    builder.Append(hash[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static bool VerifyPassword(string password, string hash)
        {
            string hashOfInput = HashPassword(password);
            return hashOfInput.Equals(hash, StringComparison.OrdinalIgnoreCase);
        }

        public static Admin Authenticate(string username, string password)
        {
            try
            {
                string query = @"
                    SELECT AdminID, Username, PasswordHash, FullName, Email, Role, CreatedAt, UpdatedAt 
                    FROM Admins 
                    WHERE Username = @Username";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Username", username)
                };

                var dataTable = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dataTable.Rows.Count == 0)
                {
                    return null;
                }

                var row = dataTable.Rows[0];
                string storedPassword = row["PasswordHash"]?.ToString()?.Trim() ?? string.Empty;
                string inputPassword = password?.Trim() ?? string.Empty;

                // Debug: Hiển thị thông tin để kiểm tra (chỉ trong debug mode)
                #if DEBUG
                System.Diagnostics.Debug.WriteLine($"Username: '{username}'");
                System.Diagnostics.Debug.WriteLine($"Input Password: '{inputPassword}' (Length: {inputPassword.Length})");
                System.Diagnostics.Debug.WriteLine($"Stored Password: '{storedPassword}' (Length: {storedPassword.Length})");
                System.Diagnostics.Debug.WriteLine($"Passwords Match (direct): {storedPassword.Equals(inputPassword, StringComparison.OrdinalIgnoreCase)}");
                #endif

                // Kiểm tra mật khẩu (so sánh trực tiếp vì trong SQL đang lưu plain text)
                // So sánh case-insensitive và trim để tránh lỗi do khoảng trắng
                bool passwordMatch = storedPassword.Equals(inputPassword, StringComparison.OrdinalIgnoreCase) 
                                   || VerifyPassword(inputPassword, storedPassword);

                if (passwordMatch)
                {
                    return new Admin
                    {
                        AdminID = Convert.ToInt32(row["AdminID"]),
                        Username = row["Username"].ToString(),
                        PasswordHash = row["PasswordHash"].ToString(),
                        FullName = row["FullName"].ToString(),
                        Email = row["Email"].ToString(),
                        Role = row["Role"].ToString(),
                        CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                        UpdatedAt = row["UpdatedAt"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["UpdatedAt"]) : null
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng nhập: {ex.Message}\n\nChi tiết: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}

