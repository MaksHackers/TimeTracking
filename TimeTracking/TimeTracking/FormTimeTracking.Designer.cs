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
            рабоToolStripMenuItem = new ToolStripMenuItem();
            должностиToolStripMenuItem = new ToolStripMenuItem();
            проектыToolStripMenuItem = new ToolStripMenuItem();
            операцииToolStripMenuItem = new ToolStripMenuItem();
            контрактыToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();
            договораToolStripMenuItem = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(32, 32);
            menuStrip.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem, операцииToolStripMenuItem, отчетыToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1486, 40);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { рабоToolStripMenuItem, должностиToolStripMenuItem, проектыToolStripMenuItem, договораToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(184, 36);
            справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // рабоToolStripMenuItem
            // 
            рабоToolStripMenuItem.Name = "рабоToolStripMenuItem";
            рабоToolStripMenuItem.Size = new Size(359, 44);
            рабоToolStripMenuItem.Text = "Работники";
            // 
            // должностиToolStripMenuItem
            // 
            должностиToolStripMenuItem.Name = "должностиToolStripMenuItem";
            должностиToolStripMenuItem.Size = new Size(359, 44);
            должностиToolStripMenuItem.Text = "Должности";
            // 
            // проектыToolStripMenuItem
            // 
            проектыToolStripMenuItem.Name = "проектыToolStripMenuItem";
            проектыToolStripMenuItem.Size = new Size(359, 44);
            проектыToolStripMenuItem.Text = "Проекты";
            // 
            // операцииToolStripMenuItem
            // 
            операцииToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { контрактыToolStripMenuItem });
            операцииToolStripMenuItem.Name = "операцииToolStripMenuItem";
            операцииToolStripMenuItem.Size = new Size(147, 36);
            операцииToolStripMenuItem.Text = "Операции";
            // 
            // контрактыToolStripMenuItem
            // 
            контрактыToolStripMenuItem.Name = "контрактыToolStripMenuItem";
            контрактыToolStripMenuItem.Size = new Size(359, 44);
            контрактыToolStripMenuItem.Text = "Списание времени";
            // 
            // отчетыToolStripMenuItem
            // 
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(116, 36);
            отчетыToolStripMenuItem.Text = "Отчеты";
            // 
            // договораToolStripMenuItem
            // 
            договораToolStripMenuItem.Name = "договораToolStripMenuItem";
            договораToolStripMenuItem.Size = new Size(359, 44);
            договораToolStripMenuItem.Text = "Договора";
            // 
            // FormTimeTracking
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ybd2wa4n1ewsbi1dstgb5aa72cw5icg7;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1486, 829);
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
        private ToolStripMenuItem рабоToolStripMenuItem;
        private ToolStripMenuItem операцииToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;
        private ToolStripMenuItem должностиToolStripMenuItem;
        private ToolStripMenuItem проектыToolStripMenuItem;
        private ToolStripMenuItem контрактыToolStripMenuItem;
        private ToolStripMenuItem договораToolStripMenuItem;
    }
}
