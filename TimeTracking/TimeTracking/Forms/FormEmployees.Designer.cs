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
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonUpd);
            panel1.Controls.Add(buttonDel);
            panel1.Controls.Add(buttonAdd);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(1087, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(288, 968);
            panel1.TabIndex = 0;
            // 
            // buttonUpd
            // 
            buttonUpd.BackgroundImage = Properties.Resources._5895850;
            buttonUpd.BackgroundImageLayout = ImageLayout.Stretch;
            buttonUpd.Location = new Point(42, 455);
            buttonUpd.Name = "buttonUpd";
            buttonUpd.Size = new Size(201, 206);
            buttonUpd.TabIndex = 2;
            buttonUpd.UseVisualStyleBackColor = true;
            buttonUpd.Click += buttonUpd_Click;
            // 
            // buttonDel
            // 
            buttonDel.BackgroundImage = Properties.Resources.Empty_Recycle_Bin_Download_PNG_Image;
            buttonDel.BackgroundImageLayout = ImageLayout.Stretch;
            buttonDel.Location = new Point(42, 247);
            buttonDel.Name = "buttonDel";
            buttonDel.Size = new Size(201, 191);
            buttonDel.TabIndex = 1;
            buttonDel.UseVisualStyleBackColor = true;
            buttonDel.Click += buttonDel_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.BackgroundImage = Properties.Resources.Ic_add_circle_outline_48px_svg;
            buttonAdd.BackgroundImageLayout = ImageLayout.Stretch;
            buttonAdd.Location = new Point(42, 31);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(201, 194);
            buttonAdd.TabIndex = 0;
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1087, 968);
            dataGridView1.TabIndex = 1;
            // 
            // FormEmployees
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1375, 968);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Name = "FormEmployees";
            Text = "Сотрудники";
            Load += FormEmployees_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button buttonAdd;
        private Button buttonUpd;
        private Button buttonDel;
        private DataGridView dataGridView1;
    }
}