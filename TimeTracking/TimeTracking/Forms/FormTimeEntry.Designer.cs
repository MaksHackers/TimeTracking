namespace TimeTracking.Forms
{
    partial class FormTimeEntry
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
            textBoxHours = new TextBox();
            label2 = new Label();
            label1 = new Label();
            buttonCancel = new Button();
            buttonSave = new Button();
            label3 = new Label();
            label4 = new Label();
            comboBoxEmployee = new ComboBox();
            comboBoxContract = new ComboBox();
            checkedListBoxActivity = new CheckedListBox();
            SuspendLayout();
            // 
            // textBoxHours
            // 
            textBoxHours.Location = new Point(223, 152);
            textBoxHours.Margin = new Padding(5);
            textBoxHours.Name = "textBoxHours";
            textBoxHours.Size = new Size(342, 39);
            textBoxHours.TabIndex = 23;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 90);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(109, 32);
            label2.TabIndex = 19;
            label2.Text = "Договор";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 30);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(132, 32);
            label1.TabIndex = 18;
            label1.Text = "Сотрудник";
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCancel.Location = new Point(208, 407);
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
            buttonSave.Location = new Point(29, 407);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(150, 46);
            buttonSave.TabIndex = 16;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 152);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(158, 32);
            label3.TabIndex = 20;
            label3.Text = "Часы работы";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 220);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(165, 32);
            label4.TabIndex = 24;
            label4.Text = "Деятельность";
            // 
            // comboBoxEmployee
            // 
            comboBoxEmployee.FormattingEnabled = true;
            comboBoxEmployee.Location = new Point(223, 30);
            comboBoxEmployee.Name = "comboBoxEmployee";
            comboBoxEmployee.Size = new Size(342, 40);
            comboBoxEmployee.TabIndex = 25;
            // 
            // comboBoxContract
            // 
            comboBoxContract.FormattingEnabled = true;
            comboBoxContract.Location = new Point(223, 90);
            comboBoxContract.Name = "comboBoxContract";
            comboBoxContract.Size = new Size(342, 40);
            comboBoxContract.TabIndex = 26;
            // 
            // checkedListBoxActivity
            // 
            checkedListBoxActivity.FormattingEnabled = true;
            checkedListBoxActivity.Location = new Point(223, 220);
            checkedListBoxActivity.Name = "checkedListBoxActivity";
            checkedListBoxActivity.Size = new Size(342, 148);
            checkedListBoxActivity.TabIndex = 27;
            // 
            // FormTimeEntry
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(652, 481);
            Controls.Add(checkedListBoxActivity);
            Controls.Add(comboBoxContract);
            Controls.Add(comboBoxEmployee);
            Controls.Add(label4);
            Controls.Add(textBoxHours);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Name = "FormTimeEntry";
            Text = "Списание времени";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxHours;
        private Label label2;
        private Label label1;
        private Button buttonCancel;
        private Button buttonSave;
        private Label label3;
        private Label label4;
        private ComboBox comboBoxEmployee;
        private ComboBox comboBoxContract;
        private CheckedListBox checkedListBoxActivity;
    }
}