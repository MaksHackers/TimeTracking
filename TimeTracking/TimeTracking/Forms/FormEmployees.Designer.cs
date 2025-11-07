namespace TimeTracking.Forms
{
    partial class FormEmployees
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
            panel1 = new Panel();
            buttonUpd = new Button();
            buttonDel = new Button();
            buttonAdd = new Button();
            dataGridViewData = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewData).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonUpd);
            panel1.Controls.Add(buttonDel);
            panel1.Controls.Add(buttonAdd);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(669, 0);
            panel1.Margin = new Padding(2, 2, 2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(177, 605);
            panel1.TabIndex = 0;
            // 
            // buttonUpd
            // 
            buttonUpd.BackgroundImage = Properties.Resources._5895850;
            buttonUpd.BackgroundImageLayout = ImageLayout.Stretch;
            buttonUpd.Location = new Point(26, 284);
            buttonUpd.Margin = new Padding(2, 2, 2, 2);
            buttonUpd.Name = "buttonUpd";
            buttonUpd.Size = new Size(124, 129);
            buttonUpd.TabIndex = 2;
            buttonUpd.UseVisualStyleBackColor = true;
            buttonUpd.Click += buttonUpd_Click;
            // 
            // buttonDel
            // 
            buttonDel.BackgroundImage = Properties.Resources.Empty_Recycle_Bin_Download_PNG_Image;
            buttonDel.BackgroundImageLayout = ImageLayout.Stretch;
            buttonDel.Location = new Point(26, 154);
            buttonDel.Margin = new Padding(2, 2, 2, 2);
            buttonDel.Name = "buttonDel";
            buttonDel.Size = new Size(124, 119);
            buttonDel.TabIndex = 1;
            buttonDel.UseVisualStyleBackColor = true;
            buttonDel.Click += buttonDel_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.BackgroundImage = Properties.Resources.Ic_add_circle_outline_48px_svg;
            buttonAdd.BackgroundImageLayout = ImageLayout.Stretch;
            buttonAdd.Location = new Point(26, 19);
            buttonAdd.Margin = new Padding(2, 2, 2, 2);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(124, 121);
            buttonAdd.TabIndex = 0;
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // dataGridViewData
            // 
            dataGridViewData.AllowUserToAddRows = false;
            dataGridViewData.AllowUserToDeleteRows = false;
            dataGridViewData.AllowUserToResizeColumns = false;
            dataGridViewData.AllowUserToResizeRows = false;
            dataGridViewData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewData.Dock = DockStyle.Fill;
            dataGridViewData.Location = new Point(0, 0);
            dataGridViewData.Margin = new Padding(2, 2, 2, 2);
            dataGridViewData.MultiSelect = false;
            dataGridViewData.Name = "dataGridViewData";
            dataGridViewData.ReadOnly = true;
            dataGridViewData.RowHeadersVisible = false;
            dataGridViewData.RowHeadersWidth = 82;
            dataGridViewData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewData.Size = new Size(669, 605);
            dataGridViewData.TabIndex = 1;
            // 
            // FormEmployees
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(846, 605);
            Controls.Add(dataGridViewData);
            Controls.Add(panel1);
            Margin = new Padding(2, 2, 2, 2);
            Name = "FormEmployees";
            Text = "Сотрудники";
            Load += FormEmployees_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button buttonAdd;
        private Button buttonUpd;
        private Button buttonDel;
        private DataGridView dataGridViewData;
    }
}