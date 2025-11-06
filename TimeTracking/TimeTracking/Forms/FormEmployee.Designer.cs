namespace TimeTracking.Forms
{
    partial class FormEmployee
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBoxFullName = new TextBox();
            dateTimePickerHireDate = new DateTimePicker();
            textBoxEmail = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 32);
            label1.Name = "label1";
            label1.Size = new Size(67, 32);
            label1.TabIndex = 0;
            label1.Text = "ФИО";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 99);
            label2.Name = "label2";
            label2.Size = new Size(141, 32);
            label2.TabIndex = 1;
            label2.Text = "Дата найма";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 164);
            label3.Name = "label3";
            label3.Size = new Size(81, 32);
            label3.TabIndex = 2;
            label3.Text = "Почта";
            // 
            // textBoxFullName
            // 
            textBoxFullName.Location = new Point(174, 25);
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(271, 39);
            textBoxFullName.TabIndex = 3;
            // 
            // dateTimePickerHireDate
            // 
            dateTimePickerHireDate.Location = new Point(174, 92);
            dateTimePickerHireDate.Name = "dateTimePickerHireDate";
            dateTimePickerHireDate.Size = new Size(271, 39);
            dateTimePickerHireDate.TabIndex = 4;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(174, 157);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(271, 39);
            textBoxEmail.TabIndex = 5;
            // 
            // button1
            // 
            button1.Location = new Point(27, 249);
            button1.Name = "button1";
            button1.Size = new Size(150, 46);
            button1.TabIndex = 6;
            button1.Text = "Сохранить";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(216, 249);
            button2.Name = "button2";
            button2.Size = new Size(150, 46);
            button2.TabIndex = 7;
            button2.Text = "Отмена";
            button2.UseVisualStyleBackColor = true;
            // 
            // FormEmployee
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(738, 322);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBoxEmail);
            Controls.Add(dateTimePickerHireDate);
            Controls.Add(textBoxFullName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormEmployee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сотрудник";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBoxFullName;
        private DateTimePicker dateTimePickerHireDate;
        private TextBox textBoxEmail;
        private Button button1;
        private Button button2;
    }
}