using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace mozaika
{
    public partial class LoginForm : Form
    {
        private SqlConnection connection;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            ConnectToDatabase();
        }

        private void ConnectToDatabase()
        {
            try
            {
                string connectionString = @"Data Source = (localdb)\MSSQLLocalDB; Initial Catalog = upraktik; Integrated Security = True";
                connection = new SqlConnection(connectionString);
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Исправленный запрос - убрана JOIN с Roles и добавлена проверка роли напрямую
                string query = @"
                    SELECT user_id, username, role, employee_id 
                    FROM Users 
                    WHERE username = @username AND password_hash = @password";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = reader.GetInt32(0);
                            string userRole = reader.GetString(2);

                            // Обновляем время последнего входа
                            reader.Close();
                            UpdateLastLogin(userId);

                            // Открываем главную форму
                            Form1 mainForm = new Form1(userId, userRole);
                            mainForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateLastLogin(int userId)
        {
            try
            {
                string query = "UPDATE Users SET last_login = GETDATE() WHERE user_id = @userId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Логируем ошибку, но не прерываем вход
                Console.WriteLine($"Ошибка обновления времени входа: {ex.Message}");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (connection != null && connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
            base.OnFormClosing(e);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}