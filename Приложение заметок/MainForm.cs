using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace ПриложениеЗаметок
{
    public partial class MainForm : Form
    {
        string строкаПодключения;
        int идТекущегоПользователя;

        public MainForm(int идПользователя)
        {
            InitializeComponent();
            идТекущегоПользователя = идПользователя;

            // Ищем базу данных в главной папке проекта
            string путьКБазе = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\notes.accdb");
            строкаПодключения = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={путьКБазе};";

            this.Load += new EventHandler(MainForm_Load);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "notesDataSet.Notes". При необходимости она может быть перемещена или удалена.
            this.notesTableAdapter.Fill(this.notesDataSet.Notes);
            ЗагрузитьЗаметки();
        }

        private void ЗагрузитьЗаметки(string поисковыйЗапрос = "")
        {
            try
            {
                using (OleDbConnection соединение = new OleDbConnection(строкаПодключения))
                {
                    соединение.Open();
                    string запрос = "SELECT ID, Title, Body, Created, Tag FROM Notes WHERE UserID = ?";

                    if (!string.IsNullOrEmpty(поисковыйЗапрос))
                    {
                        запрос += " AND (Title LIKE ? OR Body LIKE ? OR Tag LIKE ?)";
                    }
                    запрос += " ORDER BY Created DESC";

                    using (OleDbCommand команда = new OleDbCommand(запрос, соединение))
                    {
                        команда.Parameters.Add("?", OleDbType.Integer).Value = идТекущегоПользователя;

                        if (!string.IsNullOrEmpty(поисковыйЗапрос))
                        {
                            string шаблон = "%" + поисковыйЗапрос + "%";
                            команда.Parameters.Add("?", OleDbType.VarWChar).Value = шаблон;
                            команда.Parameters.Add("?", OleDbType.VarWChar).Value = шаблон;
                            команда.Parameters.Add("?", OleDbType.VarWChar).Value = шаблон;
                        }

                        OleDbDataAdapter адаптер = new OleDbDataAdapter(команда);
                        DataTable таблица = new DataTable();
                        адаптер.Fill(таблица);
                        таблицаЗаметок.DataSource = таблица;

                        if (таблицаЗаметок.Columns["ID"] != null) таблицаЗаметок.Columns["ID"].Visible = false;
                        if (таблицаЗаметок.Columns["Title"] != null) таблицаЗаметок.Columns["Title"].HeaderText = "Заголовок";
                        if (таблицаЗаметок.Columns["Body"] != null) таблицаЗаметок.Columns["Body"].HeaderText = "Текст";
                        if (таблицаЗаметок.Columns["Created"] != null) таблицаЗаметок.Columns["Created"].HeaderText = "Дата";
                        if (таблицаЗаметок.Columns["Tag"] != null) таблицаЗаметок.Columns["Tag"].HeaderText = "Тег";
                    }
                }
            }
            catch (Exception ошибка)
            {
                MessageBox.Show("Ошибка загрузки: " + ошибка.Message);
            }
        }

        private void кнопкаДобавить_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(полеЗаголовок.Text))
            {
                MessageBox.Show("Введите заголовок заметки!");
                return;
            }

            try
            {
                using (OleDbConnection соединение = new OleDbConnection(строкаПодключения))
                {
                    соединение.Open();
                    string запрос = "INSERT INTO Notes (UserID, Title, Body, Created, Tag) VALUES (?, ?, ?, ?, ?)";
                    using (OleDbCommand команда = new OleDbCommand(запрос, соединение))
                    {
                        команда.Parameters.Add("?", OleDbType.Integer).Value = идТекущегоПользователя;
                        команда.Parameters.Add("?", OleDbType.VarWChar).Value = полеЗаголовок.Text;
                        команда.Parameters.Add("?", OleDbType.VarWChar).Value = полеТекст.Text;
                        команда.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;
                        команда.Parameters.Add("?", OleDbType.VarWChar).Value = полеТег.Text;

                        команда.ExecuteNonQuery();
                    }
                }

                полеЗаголовок.Clear();
                полеТекст.Clear();
                полеТег.Clear();
                ЗагрузитьЗаметки();
                MessageBox.Show("Заметка добавлена!");
            }
            catch (Exception ошибка)
            {
                MessageBox.Show("Ошибка добавления: " + ошибка.Message);
            }
        }

        private void кнопкаНайти_Click(object sender, EventArgs e)
        {
            ЗагрузитьЗаметки(полеПоиск.Text.Trim());
        }

        private void кнопкаУдалить_Click(object sender, EventArgs e)
        {
            if (таблицаЗаметок.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заметку для удаления.");
                return;
            }

            int идЗаметки = Convert.ToInt32(таблицаЗаметок.SelectedRows[0].Cells["ID"].Value);

            if (MessageBox.Show("Удалить выбранную заметку?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (OleDbConnection соединение = new OleDbConnection(строкаПодключения))
                    {
                        соединение.Open();
                        string запрос = "DELETE FROM Notes WHERE ID = ?";
                        using (OleDbCommand команда = new OleDbCommand(запрос, соединение))
                        {
                            команда.Parameters.Add("?", OleDbType.Integer).Value = идЗаметки;
                            команда.ExecuteNonQuery();
                        }
                    }
                    ЗагрузитьЗаметки();
                    полеЗаголовок.Clear();
                    полеТекст.Clear();
                    полеТег.Clear();
                }
                catch (Exception ошибка)
                {
                    MessageBox.Show("Ошибка удаления: " + ошибка.Message);
                }
            }
        } 
    }
}