namespace ПриложениеЗаметок2
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.таблицаЗаметок = new System.Windows.Forms.DataGridView();
            this.iDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.titleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bodyDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.createdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tagDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.notesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.notesDataSet = new ПриложениеЗаметок2.notesDataSet();
            this.полеЗаголовок = new System.Windows.Forms.TextBox();
            this.полеТекст = new System.Windows.Forms.TextBox();
            this.полеТег = new System.Windows.Forms.TextBox();
            this.полеПоиск = new System.Windows.Forms.TextBox();
            this.кнопкаДобавить = new System.Windows.Forms.Button();
            this.кнопкаУдалить = new System.Windows.Forms.Button();
            this.кнопкаНайти = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.кнопкаЭкспорт = new System.Windows.Forms.Button();
            this.кнопкаОбновить = new System.Windows.Forms.Button();
            this.notesTableAdapter = new ПриложениеЗаметок2.notesDataSetTableAdapters.NotesTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.таблицаЗаметок)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.notesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.notesDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // таблицаЗаметок
            // 
            this.таблицаЗаметок.AutoGenerateColumns = false;
            this.таблицаЗаметок.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.таблицаЗаметок.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iDDataGridViewTextBoxColumn,
            this.userIDDataGridViewTextBoxColumn,
            this.titleDataGridViewTextBoxColumn,
            this.bodyDataGridViewTextBoxColumn,
            this.createdDataGridViewTextBoxColumn,
            this.tagDataGridViewTextBoxColumn});
            this.таблицаЗаметок.DataSource = this.notesBindingSource;
            this.таблицаЗаметок.Location = new System.Drawing.Point(407, 12);
            this.таблицаЗаметок.Name = "таблицаЗаметок";
            this.таблицаЗаметок.RowHeadersWidth = 51;
            this.таблицаЗаметок.RowTemplate.Height = 24;
            this.таблицаЗаметок.Size = new System.Drawing.Size(776, 373);
            this.таблицаЗаметок.TabIndex = 0;
            // 
            // iDDataGridViewTextBoxColumn
            // 
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.Visible = false;
            this.iDDataGridViewTextBoxColumn.Width = 125;
            // 
            // userIDDataGridViewTextBoxColumn
            // 
            this.userIDDataGridViewTextBoxColumn.DataPropertyName = "UserID";
            this.userIDDataGridViewTextBoxColumn.HeaderText = "UserID";
            this.userIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.userIDDataGridViewTextBoxColumn.Name = "userIDDataGridViewTextBoxColumn";
            this.userIDDataGridViewTextBoxColumn.Visible = false;
            this.userIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // titleDataGridViewTextBoxColumn
            // 
            this.titleDataGridViewTextBoxColumn.DataPropertyName = "Title";
            this.titleDataGridViewTextBoxColumn.HeaderText = "Заголовок";
            this.titleDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.titleDataGridViewTextBoxColumn.Name = "titleDataGridViewTextBoxColumn";
            this.titleDataGridViewTextBoxColumn.Width = 125;
            // 
            // bodyDataGridViewTextBoxColumn
            // 
            this.bodyDataGridViewTextBoxColumn.DataPropertyName = "Body";
            this.bodyDataGridViewTextBoxColumn.HeaderText = "Текст";
            this.bodyDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.bodyDataGridViewTextBoxColumn.Name = "bodyDataGridViewTextBoxColumn";
            this.bodyDataGridViewTextBoxColumn.Width = 125;
            // 
            // createdDataGridViewTextBoxColumn
            // 
            this.createdDataGridViewTextBoxColumn.DataPropertyName = "Created";
            this.createdDataGridViewTextBoxColumn.HeaderText = "Дата создания";
            this.createdDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.createdDataGridViewTextBoxColumn.Name = "createdDataGridViewTextBoxColumn";
            this.createdDataGridViewTextBoxColumn.Width = 125;
            // 
            // tagDataGridViewTextBoxColumn
            // 
            this.tagDataGridViewTextBoxColumn.DataPropertyName = "Tag";
            this.tagDataGridViewTextBoxColumn.HeaderText = "Тег";
            this.tagDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.tagDataGridViewTextBoxColumn.Name = "tagDataGridViewTextBoxColumn";
            this.tagDataGridViewTextBoxColumn.Width = 125;
            // 
            // notesBindingSource
            // 
            this.notesBindingSource.DataMember = "Notes";
            this.notesBindingSource.DataSource = this.notesDataSet;
            // 
            // notesDataSet
            // 
            this.notesDataSet.DataSetName = "notesDataSet";
            this.notesDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // полеЗаголовок
            // 
            this.полеЗаголовок.Location = new System.Drawing.Point(161, 12);
            this.полеЗаголовок.Name = "полеЗаголовок";
            this.полеЗаголовок.Size = new System.Drawing.Size(233, 22);
            this.полеЗаголовок.TabIndex = 1;
            // 
            // полеТекст
            // 
            this.полеТекст.Location = new System.Drawing.Point(161, 73);
            this.полеТекст.Multiline = true;
            this.полеТекст.Name = "полеТекст";
            this.полеТекст.Size = new System.Drawing.Size(233, 84);
            this.полеТекст.TabIndex = 2;
            // 
            // полеТег
            // 
            this.полеТег.Location = new System.Drawing.Point(161, 186);
            this.полеТег.Name = "полеТег";
            this.полеТег.Size = new System.Drawing.Size(233, 22);
            this.полеТег.TabIndex = 3;
            // 
            // полеПоиск
            // 
            this.полеПоиск.Location = new System.Drawing.Point(161, 322);
            this.полеПоиск.Name = "полеПоиск";
            this.полеПоиск.Size = new System.Drawing.Size(233, 22);
            this.полеПоиск.TabIndex = 4;
            // 
            // кнопкаДобавить
            // 
            this.кнопкаДобавить.Location = new System.Drawing.Point(176, 214);
            this.кнопкаДобавить.Name = "кнопкаДобавить";
            this.кнопкаДобавить.Size = new System.Drawing.Size(88, 32);
            this.кнопкаДобавить.TabIndex = 5;
            this.кнопкаДобавить.Text = "Добавить";
            this.кнопкаДобавить.UseVisualStyleBackColor = true;
            this.кнопкаДобавить.Click += new System.EventHandler(this.кнопкаДобавить_Click);
            // 
            // кнопкаУдалить
            // 
            this.кнопкаУдалить.Location = new System.Drawing.Point(294, 214);
            this.кнопкаУдалить.Name = "кнопкаУдалить";
            this.кнопкаУдалить.Size = new System.Drawing.Size(79, 32);
            this.кнопкаУдалить.TabIndex = 6;
            this.кнопкаУдалить.Text = "Удалить";
            this.кнопкаУдалить.UseVisualStyleBackColor = true;
            this.кнопкаУдалить.Click += new System.EventHandler(this.кнопкаУдалить_Click);
            // 
            // кнопкаНайти
            // 
            this.кнопкаНайти.Location = new System.Drawing.Point(238, 350);
            this.кнопкаНайти.Name = "кнопкаНайти";
            this.кнопкаНайти.Size = new System.Drawing.Size(75, 35);
            this.кнопкаНайти.TabIndex = 7;
            this.кнопкаНайти.Text = "Найти";
            this.кнопкаНайти.UseVisualStyleBackColor = true;
            this.кнопкаНайти.Click += new System.EventHandler(this.кнопкаНайти_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(42, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Заголовок:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(87, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Текст:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(109, 186);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "Тег:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(242, 294);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 20);
            this.label4.TabIndex = 11;
            this.label4.Text = "Поиск";
            // 
            // кнопкаЭкспорт
            // 
            this.кнопкаЭкспорт.Location = new System.Drawing.Point(12, 352);
            this.кнопкаЭкспорт.Name = "кнопкаЭкспорт";
            this.кнопкаЭкспорт.Size = new System.Drawing.Size(127, 33);
            this.кнопкаЭкспорт.TabIndex = 13;
            this.кнопкаЭкспорт.Text = "Экспорт в TXT";
            this.кнопкаЭкспорт.UseVisualStyleBackColor = true;
            this.кнопкаЭкспорт.Click += new System.EventHandler(this.кнопкаЭкспорт_Click);
            // 
            // кнопкаОбновить
            // 
            this.кнопкаОбновить.Location = new System.Drawing.Point(211, 252);
            this.кнопкаОбновить.Name = "кнопкаОбновить";
            this.кнопкаОбновить.Size = new System.Drawing.Size(127, 29);
            this.кнопкаОбновить.TabIndex = 14;
            this.кнопкаОбновить.Text = "Обновить";
            this.кнопкаОбновить.UseVisualStyleBackColor = true;
            this.кнопкаОбновить.Click += new System.EventHandler(this.кнопкаОбновить_Click);
            // 
            // notesTableAdapter
            // 
            this.notesTableAdapter.ClearBeforeFill = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1195, 399);
            this.Controls.Add(this.кнопкаОбновить);
            this.Controls.Add(this.кнопкаЭкспорт);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.кнопкаНайти);
            this.Controls.Add(this.кнопкаУдалить);
            this.Controls.Add(this.кнопкаДобавить);
            this.Controls.Add(this.полеПоиск);
            this.Controls.Add(this.полеТег);
            this.Controls.Add(this.полеТекст);
            this.Controls.Add(this.полеЗаголовок);
            this.Controls.Add(this.таблицаЗаметок);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Мои заметки";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.таблицаЗаметок)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.notesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.notesDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView таблицаЗаметок;
        private System.Windows.Forms.TextBox полеЗаголовок;
        private System.Windows.Forms.TextBox полеТекст;
        private System.Windows.Forms.TextBox полеТег;
        private System.Windows.Forms.TextBox полеПоиск;
        private System.Windows.Forms.Button кнопкаДобавить;
        private System.Windows.Forms.Button кнопкаУдалить;
        private System.Windows.Forms.Button кнопкаНайти;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button кнопкаЭкспорт;
        private System.Windows.Forms.Button кнопкаОбновить;
        private notesDataSet notesDataSet;
        private System.Windows.Forms.BindingSource notesBindingSource;
        private notesDataSetTableAdapters.NotesTableAdapter notesTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn userIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn titleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bodyDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn createdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tagDataGridViewTextBoxColumn;
    }
}