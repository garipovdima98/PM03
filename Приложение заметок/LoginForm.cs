using System;
using System.Data.OleDb;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace ПриложениеЗаметок
{
    public partial class LoginForm : Form 
    {
        string строкаПодключения;

        public LoginForm()
        {
            InitializeComponent();

            // Ищем базу данных в главной папке проекта (на 2 уровня выше bin\Debug)
            string путьКБазе = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\notes.accdb");
            строкаПодключения = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={путьКБазе};";
        }

        private string ЗашифроватьПароль(string пароль)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] байты = sha.ComputeHash(Encoding.UTF8.GetBytes(пароль));

                StringBuilder строкаХеша = new StringBuilder();
                foreach (byte b in байты)
                {
                    строкаХеша.Append(b.ToString("x2"));
                }
                return строкаХеша.ToString();
            }
        }

        private void кнопкаВход_Click(object sender, EventArgs e)
        {
            string логин = полеЛогин.Text.Trim();
            string хешПароля = ЗашифроватьПароль(полеПароль.Text);

            if (string.IsNullOrEmpty(логин) || string.IsNullOrEmpty(полеПароль.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection соединение = new OleDbConnection(строкаПодключения))
                {
                    соединение.Open();
                    string запрос = "SELECT ID FROM Users WHERE Login = ? AND PwdHash = ?";
                    using (OleDbCommand команда = new OleDbCommand(запрос, соединение))
                    {
                        команда.Parameters.Add("?", OleDbType.VarWChar).Value = логин;
                        команда.Parameters.Add("?", OleDbType.VarWChar).Value = хешПароля;

                        object результат = команда.ExecuteScalar();
                        if (результат != null)
                        {
                            int идПользователя = Convert.ToInt32(результат);
                            MessageBox.Show("Успешный вход!");

                            MainForm главнаяФорма = new MainForm(идПользователя);
                            this.Hide();
                            главнаяФорма.ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ошибка)
            {
                MessageBox.Show("Ошибка базы данных: " + ошибка.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void кнопкаРегистрация_Click(object sender, EventArgs e)
        {
            string логин = полеЛогин.Text.Trim();
            string хешПароля = ЗашифроватьПароль(полеПароль.Text);

            if (string.IsNullOrEmpty(логин) || string.IsNullOrEmpty(полеПароль.Text))
            {
                MessageBox.Show("Введите логин и пароль для регистрации.");
                return;
            }

            try
            {
                using (OleDbConnection соединение = new OleDbConnection(строкаПодключения))
                {
                    соединение.Open();

                    // Проверка на существование логина
                    string запросПроверки = "SELECT COUNT(*) FROM Users WHERE Login = ?";
                    using (OleDbCommand командаПроверки = new OleDbCommand(запросПроверки, соединение))
                    {
                        командаПроверки.Parameters.Add("?", OleDbType.VarWChar).Value = логин;
                        int количествоСовпадений = Convert.ToInt32(командаПроверки.ExecuteScalar());

                        if (количествоСовпадений > 0)
                        {
                            MessageBox.Show("Пользователь с таким логином уже существует! Придумайте другой.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Регистрация 
                    string запрос = "INSERT INTO Users (Login, PwdHash) VALUES (?, ?)";
                    using (OleDbCommand команда = new OleDbCommand(запрос, соединение))
                    {
                        команда.Parameters.Add("?", OleDbType.VarWChar).Value = логин;
                        команда.Parameters.Add("?", OleDbType.VarWChar).Value = хешПароля;
                        команда.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Пользователь зарегистрирован! Теперь войдите.");
            }
            catch (Exception ошибка)
            {
                MessageBox.Show("Ошибка регистрации: " + ошибка.Message);
            }
        }
    }
}