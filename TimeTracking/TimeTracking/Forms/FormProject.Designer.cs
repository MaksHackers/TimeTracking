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
            comboBoxPosition = new ComboBox();
            label4 = new Label();
            buttonCancel = new Button();
            buttonSave = new Button();
            textBoxContractId = new TextBox();
            dateTimePickerStartDate = new DateTimePicker();
            textBoxName = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // comboBoxPosition
            // 
            comboBoxPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPosition.FormattingEnabled = true;
            comboBoxPosition.Location = new Point(205, 221);
            comboBoxPosition.Margin = new Padding(5);
            comboBoxPosition.Name = "comboBoxPosition";
            comboBoxPosition.Size = new Size(270, 40);
            comboBoxPosition.TabIndex = 19;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 224);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(151, 32);
            label4.TabIndex = 18;
            label4.Text = "Тип проекта";
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(205, 314);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(150, 46);
            buttonCancel.TabIndex = 17;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(27, 314);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(150, 46);
            buttonSave.TabIndex = 16;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            // 
            // textBoxContractId
            // 
            textBoxContractId.Location = new Point(205, 152);
            textBoxContractId.Name = "textBoxContractId";
            textBoxContractId.Size = new Size(270, 39);
            textBoxContractId.TabIndex = 15;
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
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 157);
            label3.Name = "label3";
            label3.Size = new Size(114, 32);
            label3.TabIndex = 12;
            label3.Text = "Контракт";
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
            ClientSize = new Size(811, 387);
            Controls.Add(comboBoxPosition);
            Controls.Add(label4);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(textBoxContractId);
            Controls.Add(dateTimePickerStartDate);
            Controls.Add(textBoxName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormProject";
            Text = "Проект";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxPosition;
        private Label label4;
        private Button buttonCancel;
        private Button buttonSave;
        private TextBox textBoxContractId;
        private DateTimePicker dateTimePickerStartDate;
        private TextBox textBoxName;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}