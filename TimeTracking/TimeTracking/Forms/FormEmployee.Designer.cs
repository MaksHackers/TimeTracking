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
            label4 = new Label();
            comboBoxPosition = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 32);
            label1.Name = "label1";
            label1.Size = new Size(67, 32);
            label1.TabIndex = 0;
            label1.Text = "ФИО";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 99);
            label2.Name = "label2";
            label2.Size = new Size(141, 32);
            label2.TabIndex = 1;
            label2.Text = "Дата найма";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 163);
            label3.Name = "label3";
            label3.Size = new Size(81, 32);
            label3.TabIndex = 2;
            label3.Text = "Почта";
            // 
            // textBoxFullName
            // 
            textBoxFullName.Location = new Point(206, 27);
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(270, 39);
            textBoxFullName.TabIndex = 3;
            // 
            // dateTimePickerHireDate
            // 
            dateTimePickerHireDate.Location = new Point(206, 94);
            dateTimePickerHireDate.Name = "dateTimePickerHireDate";
            dateTimePickerHireDate.Size = new Size(270, 39);
            dateTimePickerHireDate.TabIndex = 4;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(206, 158);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(270, 39);
            textBoxEmail.TabIndex = 5;
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonSave.Location = new Point(28, 309);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(150, 46);
            buttonSave.TabIndex = 6;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCancel.Location = new Point(206, 309);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(150, 46);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 230);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(137, 32);
            label4.TabIndex = 8;
            label4.Text = "Должность";
            // 
            // comboBoxPosition
            // 
            comboBoxPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPosition.FormattingEnabled = true;
            comboBoxPosition.Location = new Point(206, 227);
            comboBoxPosition.Margin = new Padding(5, 5, 5, 5);
            comboBoxPosition.Name = "comboBoxPosition";
            comboBoxPosition.Size = new Size(270, 40);
            comboBoxPosition.TabIndex = 9;
            // 
            // FormEmployee
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(738, 380);
            Controls.Add(comboBoxPosition);
            Controls.Add(label4);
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
        private Label label4;
        private ComboBox comboBoxPosition;
    }
}