namespace TimeTracking.Forms
{
    partial class FormProject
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
            comboBoxProjectType = new ComboBox();
            label4 = new Label();
            buttonCancel = new Button();
            buttonSave = new Button();
            dateTimePickerStartDate = new DateTimePicker();
            textBoxName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // comboBoxProjectType
            // 
            comboBoxProjectType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProjectType.FormattingEnabled = true;
            comboBoxProjectType.Location = new Point(205, 160);
            comboBoxProjectType.Margin = new Padding(5);
            comboBoxProjectType.Name = "comboBoxProjectType";
            comboBoxProjectType.Size = new Size(270, 40);
            comboBoxProjectType.TabIndex = 19;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 163);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(151, 32);
            label4.TabIndex = 18;
            label4.Text = "Тип проекта";
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCancel.Location = new Point(205, 265);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(150, 46);
            buttonCancel.TabIndex = 17;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonSave.Location = new Point(27, 265);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(150, 46);
            buttonSave.TabIndex = 16;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // dateTimePickerStartDate
            // 
            dateTimePickerStartDate.Location = new Point(205, 86);
            dateTimePickerStartDate.Name = "dateTimePickerStartDate";
            dateTimePickerStartDate.Size = new Size(270, 39);
            dateTimePickerStartDate.TabIndex = 14;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(205, 21);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(270, 39);
            textBoxName.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 93);
            label2.Name = "label2";
            label2.Size = new Size(149, 32);
            label2.TabIndex = 11;
            label2.Text = "Дата начала";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 26);
            label1.Name = "label1";
            label1.Size = new Size(120, 32);
            label1.TabIndex = 10;
            label1.Text = "Название";
            // 
            // FormProject
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(810, 333);
            Controls.Add(comboBoxProjectType);
            Controls.Add(label4);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(dateTimePickerStartDate);
            Controls.Add(textBoxName);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormProject";
            Text = "Проект";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxProjectType;
        private Label label4;
        private Button buttonCancel;
        private Button buttonSave;
        private DateTimePicker dateTimePickerStartDate;
        private TextBox textBoxName;
        private Label label2;
        private Label label1;
    }
}