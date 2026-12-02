using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ПриложениеЗаметок2 
{
    public partial class MainForm : Form
    {
        string строкаПодключения;
        int идТекущегоПользователя; 
        int идВыбраннойЗаметки = 0;
      
        public MainForm(int идПользователя)
        {
            InitializeComponent();
            идТекущегоПользователя = идПользователя;

            // Ищем базу данных в главной папке проекта (на 2 уровня выше bin\Debug)
            string путьКБазе = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\notes.accdb");
            строкаПодключения = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={путьКБазе};";

            this.Load += new EventHandler(MainForm_Load);
            this.таблицаЗаметок.CellClick += new DataGridViewCellEventHandler(таблицаЗаметок_CellClick);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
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

                ОчиститьПоля();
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
                MessageBox.Show("Выберите хотя бы одну заметку для удаления.");
                return;
            }

            int количествоВыделенных = таблицаЗаметок.SelectedRows.Count;
            string текстПодтверждения = количествоВыделенных == 1
                ? "Удалить выбранную заметку?"
                : $"Удалить {количествоВыделенных} выбранных заметок?";

            if (MessageBox.Show(текстПодтверждения, "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (OleDbConnection соединение = new OleDbConnection(строкаПодключения))
                    {
                        соединение.Open();

                        foreach (DataGridViewRow строка in таблицаЗаметок.SelectedRows)
                        {
                            int идЗаметки = Convert.ToInt32(строка.Cells["ID"].Value);

                            string запрос = "DELETE FROM Notes WHERE ID = ?";
                            using (OleDbCommand команда = new OleDbCommand(запрос, соединение))
                            {
                                команда.Parameters.Add("?", OleDbType.Integer).Value = идЗаметки;
                                команда.ExecuteNonQuery();
                            }
                        }
                    }

                    ЗагрузитьЗаметки();
                    ОчиститьПоля();
                    MessageBox.Show("Выбранные заметки удалены!");
                }
                catch (Exception ошибка)
                {
                    MessageBox.Show("Ошибка удаления: " + ошибка.Message);
                }
            }
        }

        private void таблицаЗаметок_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow строка = таблицаЗаметок.Rows[e.RowIndex];
                идВыбраннойЗаметки = Convert.ToInt32(строка.Cells["ID"].Value);
                полеЗаголовок.Text = строка.Cells["Title"].Value.ToString();
                полеТекст.Text = строка.Cells["Body"].Value.ToString();
                полеТег.Text = строка.Cells["Tag"].Value.ToString();
            }
        }

        private void кнопкаОбновить_Click(object sender, EventArgs e)
        {
            if (идВыбраннойЗаметки == 0)
            {
                MessageBox.Show("Сначала выберите заметку в таблице (кликните по строке).");
                return;
            }

            try
            {
                using (OleDbConnection соединение = new OleDbConnection(строкаПодключения))
                {
                    соединение.Open();
                    string запрос = "UPDATE Notes SET Title = ?, Body = ?, Tag = ? WHERE ID = ?";
                    using (OleDbCommand команда = new OleDbCommand(запрос, соединение))
                    {
                        команда.Parameters.Add("?", OleDbType.VarWChar).Value = полеЗаголовок.Text;
                        команда.Parameters.Add("?", OleDbType.VarWChar).Value = полеТекст.Text;
                        команда.Parameters.Add("?", OleDbType.VarWChar).Value = полеТег.Text;
                        команда.Parameters.Add("?", OleDbType.Integer).Value = идВыбраннойЗаметки;

                        команда.ExecuteNonQuery();
                    }
                }
                ЗагрузитьЗаметки();
                ОчиститьПоля();
                MessageBox.Show("Заметка обновлена!");
            }
            catch (Exception ошибка)
            {
                MessageBox.Show("Ошибка обновления: " + ошибка.Message);
            }
        }

        private void кнопкаЭкспорт_Click(object sender, EventArgs e)
        {
            if (таблицаЗаметок.Rows.Count == 0)
            {
                MessageBox.Show("Нет заметок для экспорта.");
                return;
            }

            SaveFileDialog диалог = new SaveFileDialog();
            диалог.Filter = "Текстовый файл (*.txt)|*.txt";
            диалог.FileName = "Мои заметки.txt";

            if (диалог.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter писатель = new StreamWriter(диалог.FileName, false, Encoding.UTF8))
                    {
                        foreach (DataGridViewRow строка in таблицаЗаметок.Rows)
                        {
                            if (строка.Cells["Title"].Value != null)
                            {
                                писатель.WriteLine("Заголовок: " + строка.Cells["Title"].Value.ToString());
                                писатель.WriteLine("Дата: " + строка.Cells["Created"].Value.ToString());
                                писатель.WriteLine("Тег: " + строка.Cells["Tag"].Value.ToString());
                                писатель.WriteLine("Текст: " + строка.Cells["Body"].Value.ToString());
                                писатель.WriteLine(new string('-', 40));
                            }
                        }
                    }
                    MessageBox.Show("Экспорт завершен успешно!");
                }
                catch (Exception ошибка)
                {
                    MessageBox.Show("Ошибка экспорта: " + ошибка.Message);
                }
            }
        }


        private void ОчиститьПоля()
        {
            полеЗаголовок.Clear();
            полеТекст.Clear();
            полеТег.Clear();
            идВыбраннойЗаметки = 0;
        }
    }
}