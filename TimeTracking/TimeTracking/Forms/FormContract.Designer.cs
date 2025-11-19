namespace TimeTracking.Forms
{
    partial class FormContract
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
            comboBoxProject = new ComboBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            dataGridViewEmployees = new DataGridView();
            buttonSave = new Button();
            buttonCancel = new Button();
            label2 = new Label();
            label3 = new Label();
            textBoxClient = new TextBox();
            textBoxBudget = new TextBox();
            ColumnEmployee = new DataGridViewComboBoxColumn();
            ColumnProjectPosition = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).BeginInit();
            SuspendLayout();
            // 
            // comboBoxProject
            // 
            comboBoxProject.FormattingEnabled = true;
            comboBoxProject.Location = new Point(157, 33);
            comboBoxProject.Name = "comboBoxProject";
            comboBoxProject.Size = new Size(342, 40);
            comboBoxProject.TabIndex = 27;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 36);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(94, 32);
            label1.TabIndex = 26;
            label1.Text = "Проект";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(dataGridViewEmployees);
            groupBox1.Location = new Point(32, 246);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(658, 842);
            groupBox1.TabIndex = 28;
            groupBox1.TabStop = false;
            groupBox1.Text = "Сотрудники";
            // 
            // dataGridViewEmployees
            // 
            dataGridViewEmployees.AllowUserToResizeColumns = false;
            dataGridViewEmployees.AllowUserToResizeRows = false;
            dataGridViewEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmployees.Columns.AddRange(new DataGridViewColumn[] { ColumnEmployee, ColumnProjectPosition });
            dataGridViewEmployees.Dock = DockStyle.Fill;
            dataGridViewEmployees.Location = new Point(3, 35);
            dataGridViewEmployees.MultiSelect = false;
            dataGridViewEmployees.Name = "dataGridViewEmployees";
            dataGridViewEmployees.RowHeadersVisible = false;
            dataGridViewEmployees.RowHeadersWidth = 82;
            dataGridViewEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmployees.Size = new Size(652, 804);
            dataGridViewEmployees.TabIndex = 0;
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonSave.Location = new Point(77, 1112);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(150, 46);
            buttonSave.TabIndex = 29;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Location = new Point(492, 1112);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(150, 46);
            buttonCancel.TabIndex = 30;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 102);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(92, 32);
            label2.TabIndex = 31;
            label2.Text = "Клиент";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 171);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(102, 32);
            label3.TabIndex = 32;
            label3.Text = "Бюджет";
            // 
            // textBoxClient
            // 
            textBoxClient.Location = new Point(157, 99);
            textBoxClient.Name = "textBoxClient";
            textBoxClient.Size = new Size(342, 39);
            textBoxClient.TabIndex = 33;
            // 
            // textBoxBudget
            // 
            textBoxBudget.Location = new Point(157, 168);
            textBoxBudget.Name = "textBoxBudget";
            textBoxBudget.Size = new Size(342, 39);
            textBoxBudget.TabIndex = 34;
            // 
            // ColumnEmployee
            // 
            ColumnEmployee.HeaderText = "Сотрудник";
            ColumnEmployee.MinimumWidth = 10;
            ColumnEmployee.Name = "ColumnEmployee";
            // 
            // ColumnProjectPosition
            // 
            ColumnProjectPosition.HeaderText = "Позиция";
            ColumnProjectPosition.MinimumWidth = 10;
            ColumnProjectPosition.Name = "ColumnProjectPosition";
            ColumnProjectPosition.Resizable = DataGridViewTriState.True;
            // 
            // FormContract
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(729, 1188);
            Controls.Add(textBoxBudget);
            Controls.Add(textBoxClient);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(groupBox1);
            Controls.Add(comboBoxProject);
            Controls.Add(label1);
            Name = "FormContract";
            Text = "Создание договора";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxProject;
        private Label label1;
        private GroupBox groupBox1;
        private DataGridView dataGridViewEmployees;
        private Button buttonSave;
        private Button buttonCancel;
        private Label label2;
        private Label label3;
        private TextBox textBoxClient;
        private TextBox textBoxBudget;
        private DataGridViewComboBoxColumn ColumnEmployee;
        private DataGridViewTextBoxColumn ColumnProjectPosition;
    }
}