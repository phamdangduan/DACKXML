using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BaiTapCuoiKiXml.Helpers
{
    public class DatabaseHelper
    {
        private static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["CarRentalDB"]?.ConnectionString 
                ?? throw new Exception("Connection string not found in App.config");
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (SqlException sqlEx)
            {
                errorMessage = GetSqlErrorMessage(sqlEx);
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Lỗi kết nối: {ex.Message}";
                return false;
            }
        }

        public static bool TestConnection()
        {
            string errorMessage;
            return TestConnection(out errorMessage);
        }

        private static string GetSqlErrorMessage(SqlException ex)
        {
            switch (ex.Number)
            {
                case 2:
                    return $"Không thể kết nối đến SQL Server.\nKiểm tra:\n- SQL Server đã được khởi động chưa?\n- Tên server/instance có đúng không?\n- Firewall có chặn kết nối không?\n\nChi tiết: {ex.Message}";
                case 53:
                    return $"Không tìm thấy SQL Server.\nKiểm tra:\n- Server name: {GetServerName()}\n- SQL Server Browser service đã chạy chưa?\n\nChi tiết: {ex.Message}";
                case 18456:
                    return $"Lỗi đăng nhập SQL Server.\nChi tiết: {ex.Message}";
                case -1:
                    return $"Không thể kết nối đến server.\nKiểm tra:\n- SQL Server đã được cài đặt và chạy chưa?\n- Instance name có đúng không?\n\nChi tiết: {ex.Message}";
                default:
                    return $"Lỗi SQL Server (Mã: {ex.Number}):\n{ex.Message}";
            }
        }

        private static string GetServerName()
        {
            try
            {
                var connectionString = GetConnectionString();
                var builder = new SqlConnectionStringBuilder(connectionString);
                return builder.DataSource;
            }
            catch
            {
                return "Unknown";
            }
        }

        public static DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    return command.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    return command.ExecuteScalar();
                }
            }
        }
    }
}

