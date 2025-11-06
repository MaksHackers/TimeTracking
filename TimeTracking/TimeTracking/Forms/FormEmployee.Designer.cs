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
            buttonSave = new Button();
            buttonCancel = new Button();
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
            // buttonSave
            // 
            buttonSave.Location = new Point(27, 249);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(150, 46);
            buttonSave.TabIndex = 6;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(216, 249);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(150, 46);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormEmployee
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(738, 322);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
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
        private Button buttonSave;
        private Button buttonCancel;
    }
}