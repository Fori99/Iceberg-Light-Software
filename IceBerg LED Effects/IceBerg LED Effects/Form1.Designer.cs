namespace IceBerg_LED_Effects
{
    partial class Form1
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
            menuStrip1 = new MenuStrip();
            snakeEffectToolStripMenuItem = new ToolStripMenuItem();
            rainEffectToolStripMenuItem = new ToolStripMenuItem();
            blitzEffectToolStripMenuItem = new ToolStripMenuItem();
            pulseEffectToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            tetrisFillEffectToolStripMenuItem = new ToolStripMenuItem();
            waveEffectToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { snakeEffectToolStripMenuItem, rainEffectToolStripMenuItem, blitzEffectToolStripMenuItem, pulseEffectToolStripMenuItem, tetrisFillEffectToolStripMenuItem, waveEffectToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // snakeEffectToolStripMenuItem
            // 
            snakeEffectToolStripMenuItem.Name = "snakeEffectToolStripMenuItem";
            snakeEffectToolStripMenuItem.Size = new Size(104, 24);
            snakeEffectToolStripMenuItem.Text = "Snake Effect";
            snakeEffectToolStripMenuItem.Click += snakeEffectToolStripMenuItem_Click;
            // 
            // rainEffectToolStripMenuItem
            // 
            rainEffectToolStripMenuItem.Name = "rainEffectToolStripMenuItem";
            rainEffectToolStripMenuItem.Size = new Size(94, 24);
            rainEffectToolStripMenuItem.Text = "Rain Effect";
            rainEffectToolStripMenuItem.Click += rainEffectToolStripMenuItem_Click;
            // 
            // blitzEffectToolStripMenuItem
            // 
            blitzEffectToolStripMenuItem.Name = "blitzEffectToolStripMenuItem";
            blitzEffectToolStripMenuItem.Size = new Size(94, 24);
            blitzEffectToolStripMenuItem.Text = "Blitz Effect";
            blitzEffectToolStripMenuItem.Click += blitzEffectToolStripMenuItem_Click;
            // 
            // pulseEffectToolStripMenuItem
            // 
            pulseEffectToolStripMenuItem.Name = "pulseEffectToolStripMenuItem";
            pulseEffectToolStripMenuItem.Size = new Size(99, 24);
            pulseEffectToolStripMenuItem.Text = "Pulse Effect";
            pulseEffectToolStripMenuItem.Click += pulseEffectToolStripMenuItem_Click;
            // 
            // panel1
            // 
            panel1.Location = new Point(12, 31);
            panel1.Name = "panel1";
            panel1.Size = new Size(776, 407);
            panel1.TabIndex = 1;
            // 
            // tetrisFillEffectToolStripMenuItem
            //
            tetrisFillEffectToolStripMenuItem.Name = "tetrisFillEffectToolStripMenuItem";
            tetrisFillEffectToolStripMenuItem.Size = new Size(123, 24);
            tetrisFillEffectToolStripMenuItem.Text = "Tetris Fill Effect";
            tetrisFillEffectToolStripMenuItem.Click += tetrisFillEffectToolStripMenuItem_Click;
            //
            // waveEffectToolStripMenuItem
            //
            waveEffectToolStripMenuItem.Name = "waveEffectToolStripMenuItem";
            waveEffectToolStripMenuItem.Size = new Size(99, 24);
            waveEffectToolStripMenuItem.Text = "Wave Effect";
            waveEffectToolStripMenuItem.Click += waveEffectToolStripMenuItem_Click;
            //
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IceBer LED Effects";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem snakeEffectToolStripMenuItem;
        private Panel panel1;
        private ToolStripMenuItem rainEffectToolStripMenuItem;
        private ToolStripMenuItem blitzEffectToolStripMenuItem;
        private ToolStripMenuItem pulseEffectToolStripMenuItem;
        private ToolStripMenuItem tetrisFillEffectToolStripMenuItem;
        private ToolStripMenuItem waveEffectToolStripMenuItem;
    }
}
