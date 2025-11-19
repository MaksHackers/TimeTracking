namespace TimeTracking
{
    partial class FormTimeTracking
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            EmployeesToolStripMenuItem = new ToolStripMenuItem();
            PositionsToolStripMenuItem = new ToolStripMenuItem();
            ProjectsToolStripMenuItem = new ToolStripMenuItem();
            операцииToolStripMenuItem = new ToolStripMenuItem();
            TimeEntriesToolStripMenuItem = new ToolStripMenuItem();
            ContractsToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(32, 32);
            menuStrip.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem, операцииToolStripMenuItem, отчетыToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1485, 42);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { EmployeesToolStripMenuItem, PositionsToolStripMenuItem, ProjectsToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(184, 38);
            справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // EmployeesToolStripMenuItem
            // 
            EmployeesToolStripMenuItem.Name = "EmployeesToolStripMenuItem";
            EmployeesToolStripMenuItem.Size = new Size(272, 44);
            EmployeesToolStripMenuItem.Text = "Работники";
            EmployeesToolStripMenuItem.Click += EmployeesToolStripMenuItem_Click;
            // 
            // PositionsToolStripMenuItem
            // 
            PositionsToolStripMenuItem.Name = "PositionsToolStripMenuItem";
            PositionsToolStripMenuItem.Size = new Size(272, 44);
            PositionsToolStripMenuItem.Text = "Должности";
            PositionsToolStripMenuItem.Click += PositionsToolStripMenuItem_Click;
            // 
            // ProjectsToolStripMenuItem
            // 
            ProjectsToolStripMenuItem.Name = "ProjectsToolStripMenuItem";
            ProjectsToolStripMenuItem.Size = new Size(272, 44);
            ProjectsToolStripMenuItem.Text = "Проекты";
            ProjectsToolStripMenuItem.Click += ProjectsToolStripMenuItem_Click;
            // 
            // операцииToolStripMenuItem
            // 
            операцииToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { TimeEntriesToolStripMenuItem, ContractsToolStripMenuItem });
            операцииToolStripMenuItem.Name = "операцииToolStripMenuItem";
            операцииToolStripMenuItem.Size = new Size(147, 38);
            операцииToolStripMenuItem.Text = "Операции";
            // 
            // TimeEntriesToolStripMenuItem
            // 
            TimeEntriesToolStripMenuItem.Name = "TimeEntriesToolStripMenuItem";
            TimeEntriesToolStripMenuItem.Size = new Size(363, 44);
            TimeEntriesToolStripMenuItem.Text = "Списание времени";
            TimeEntriesToolStripMenuItem.Click += TimeEntriesToolStripMenuItem_Click;
            // 
            // ContractsToolStripMenuItem
            // 
            ContractsToolStripMenuItem.Name = "ContractsToolStripMenuItem";
            ContractsToolStripMenuItem.Size = new Size(363, 44);
            ContractsToolStripMenuItem.Text = "Создание договора";
            ContractsToolStripMenuItem.Click += ContractsToolStripMenuItem_Click;
            // 
            // отчетыToolStripMenuItem
            // 
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(116, 38);
            отчетыToolStripMenuItem.Text = "Отчеты";
            // 
            // FormTimeTracking
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ybd2wa4n1ewsbi1dstgb5aa72cw5icg7;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1485, 829);
            Controls.Add(menuStrip);
            DoubleBuffered = true;
            MainMenuStrip = menuStrip;
            Name = "FormTimeTracking";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Учет времени";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem EmployeesToolStripMenuItem;
        private ToolStripMenuItem операцииToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;
        private ToolStripMenuItem PositionsToolStripMenuItem;
        private ToolStripMenuItem ProjectsToolStripMenuItem;
        private ToolStripMenuItem TimeEntriesToolStripMenuItem;
        private ToolStripMenuItem ContractsToolStripMenuItem;
    }
}
