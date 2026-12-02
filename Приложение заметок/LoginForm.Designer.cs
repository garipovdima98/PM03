namespace ПриложениеЗаметок2
{
    partial class LoginForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.полеЛогин = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.полеПароль = new System.Windows.Forms.TextBox();
            this.кнопкаВход = new System.Windows.Forms.Button();
            this.кнопкаРегистрация = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(88, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Логин:";
            // 
            // полеЛогин
            // 
            this.полеЛогин.Location = new System.Drawing.Point(164, 64);
            this.полеЛогин.Name = "полеЛогин";
            this.полеЛогин.Size = new System.Drawing.Size(209, 22);
            this.полеЛогин.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(74, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Пароль:";
            // 
            // полеПароль
            // 
            this.полеПароль.Location = new System.Drawing.Point(164, 109);
            this.полеПароль.Name = "полеПароль";
            this.полеПароль.PasswordChar = '*';
            this.полеПароль.Size = new System.Drawing.Size(209, 22);
            this.полеПароль.TabIndex = 3;
            // 
            // кнопкаВход
            // 
            this.кнопкаВход.Location = new System.Drawing.Point(164, 160);
            this.кнопкаВход.Name = "кнопкаВход";
            this.кнопкаВход.Size = new System.Drawing.Size(75, 30);
            this.кнопкаВход.TabIndex = 4;
            this.кнопкаВход.Text = "Войти";
            this.кнопкаВход.UseVisualStyleBackColor = true;
            this.кнопкаВход.Click += new System.EventHandler(this.кнопкаВход_Click);
            // 
            // кнопкаРегистрация
            // 
            this.кнопкаРегистрация.Location = new System.Drawing.Point(258, 160);
            this.кнопкаРегистрация.Name = "кнопкаРегистрация";
            this.кнопкаРегистрация.Size = new System.Drawing.Size(115, 30);
            this.кнопкаРегистрация.TabIndex = 5;
            this.кнопкаРегистрация.Text = "Регистрация";
            this.кнопкаРегистрация.UseVisualStyleBackColor = true;
            this.кнопкаРегистрация.Click += new System.EventHandler(this.кнопкаРегистрация_Click);
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(498, 244);
            this.Controls.Add(this.кнопкаРегистрация);
            this.Controls.Add(this.кнопкаВход);
            this.Controls.Add(this.полеПароль);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.полеЛогин);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Авторизация";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox полеЛогин;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox полеПароль;
        private System.Windows.Forms.Button кнопкаВход;
        private System.Windows.Forms.Button кнопкаРегистрация;
    }
}

