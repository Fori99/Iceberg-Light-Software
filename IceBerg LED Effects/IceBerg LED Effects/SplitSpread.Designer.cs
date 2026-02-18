namespace IceBerg_LED_Effects
{
    partial class SplitSpread
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            groupBox_frameCount = new GroupBox();
            frameCount_textBox = new TextBox();
            lblStatus = new Label();
            progressBar1 = new ProgressBar();
            button_generate = new Button();
            groupBox_effectColor = new GroupBox();
            effectColor_pictureBox = new PictureBox();
            groupBox_backgroundColor = new GroupBox();
            backgroundColor_pictureBox = new PictureBox();
            groupBox_height = new GroupBox();
            height_textBox = new TextBox();
            groupBox_width = new GroupBox();
            width_textBox = new TextBox();
            label1 = new Label();
            groupBox_stripHeight = new GroupBox();
            stripHeight_textBox = new TextBox();
            groupBox_speed = new GroupBox();
            speed_textBox = new TextBox();
            groupBox_pause = new GroupBox();
            pause_textBox = new TextBox();
            effectColor_colorDialog = new ColorDialog();
            backgroundColor_colorDialog = new ColorDialog();
            groupBox_frameCount.SuspendLayout();
            groupBox_effectColor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)effectColor_pictureBox).BeginInit();
            groupBox_backgroundColor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)backgroundColor_pictureBox).BeginInit();
            groupBox_height.SuspendLayout();
            groupBox_width.SuspendLayout();
            groupBox_stripHeight.SuspendLayout();
            groupBox_speed.SuspendLayout();
            groupBox_pause.SuspendLayout();
            SuspendLayout();
            //
            // groupBox_frameCount
            //
            groupBox_frameCount.Controls.Add(frameCount_textBox);
            groupBox_frameCount.Location = new Point(319, 74);
            groupBox_frameCount.Name = "groupBox_frameCount";
            groupBox_frameCount.Size = new Size(137, 59);
            groupBox_frameCount.TabIndex = 34;
            groupBox_frameCount.TabStop = false;
            groupBox_frameCount.Text = "Frame Count";
            //
            // frameCount_textBox
            //
            frameCount_textBox.Location = new Point(6, 26);
            frameCount_textBox.Name = "frameCount_textBox";
            frameCount_textBox.Size = new Size(125, 27);
            frameCount_textBox.TabIndex = 3;
            frameCount_textBox.Text = "60";
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(57, 234);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 41;
            //
            // progressBar1
            //
            progressBar1.Location = new Point(38, 234);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(713, 29);
            progressBar1.TabIndex = 40;
            //
            // button_generate
            //
            button_generate.Location = new Point(32, 199);
            button_generate.Name = "button_generate";
            button_generate.Size = new Size(725, 29);
            button_generate.TabIndex = 36;
            button_generate.Text = "Generate Frames";
            button_generate.UseVisualStyleBackColor = true;
            button_generate.Click += button_generate_Click;
            //
            // groupBox_effectColor
            //
            groupBox_effectColor.Controls.Add(effectColor_pictureBox);
            groupBox_effectColor.Location = new Point(467, 74);
            groupBox_effectColor.Name = "groupBox_effectColor";
            groupBox_effectColor.Size = new Size(137, 59);
            groupBox_effectColor.TabIndex = 38;
            groupBox_effectColor.TabStop = false;
            groupBox_effectColor.Text = "Effect Color";
            //
            // effectColor_pictureBox
            //
            effectColor_pictureBox.BackColor = Color.FromArgb(255, 0, 100);
            effectColor_pictureBox.Cursor = Cursors.Hand;
            effectColor_pictureBox.Location = new Point(6, 26);
            effectColor_pictureBox.Name = "effectColor_pictureBox";
            effectColor_pictureBox.Size = new Size(125, 27);
            effectColor_pictureBox.TabIndex = 3;
            effectColor_pictureBox.TabStop = false;
            effectColor_pictureBox.Click += effectColor_pictureBox_Click;
            //
            // groupBox_backgroundColor
            //
            groupBox_backgroundColor.Controls.Add(backgroundColor_pictureBox);
            groupBox_backgroundColor.Location = new Point(614, 74);
            groupBox_backgroundColor.Name = "groupBox_backgroundColor";
            groupBox_backgroundColor.Size = new Size(137, 59);
            groupBox_backgroundColor.TabIndex = 39;
            groupBox_backgroundColor.TabStop = false;
            groupBox_backgroundColor.Text = "Background Color";
            //
            // backgroundColor_pictureBox
            //
            backgroundColor_pictureBox.BackColor = Color.Black;
            backgroundColor_pictureBox.Cursor = Cursors.Hand;
            backgroundColor_pictureBox.Location = new Point(6, 26);
            backgroundColor_pictureBox.Name = "backgroundColor_pictureBox";
            backgroundColor_pictureBox.Size = new Size(125, 27);
            backgroundColor_pictureBox.TabIndex = 4;
            backgroundColor_pictureBox.TabStop = false;
            backgroundColor_pictureBox.Click += backgroundColor_pictureBox_Click;
            //
            // groupBox_height
            //
            groupBox_height.Controls.Add(height_textBox);
            groupBox_height.Location = new Point(173, 74);
            groupBox_height.Name = "groupBox_height";
            groupBox_height.Size = new Size(137, 59);
            groupBox_height.TabIndex = 32;
            groupBox_height.TabStop = false;
            groupBox_height.Text = "Height (LEDs/String)";
            //
            // height_textBox
            //
            height_textBox.Location = new Point(6, 26);
            height_textBox.Name = "height_textBox";
            height_textBox.Size = new Size(125, 27);
            height_textBox.TabIndex = 1;
            height_textBox.Text = "60";
            //
            // groupBox_width
            //
            groupBox_width.Controls.Add(width_textBox);
            groupBox_width.Location = new Point(26, 74);
            groupBox_width.Name = "groupBox_width";
            groupBox_width.Size = new Size(137, 59);
            groupBox_width.TabIndex = 31;
            groupBox_width.TabStop = false;
            groupBox_width.Text = "Width (Strings)";
            //
            // width_textBox
            //
            width_textBox.Location = new Point(6, 26);
            width_textBox.Name = "width_textBox";
            width_textBox.Size = new Size(125, 27);
            width_textBox.TabIndex = 0;
            width_textBox.Text = "20";
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(255, 22);
            label1.Name = "label1";
            label1.Size = new Size(268, 20);
            label1.TabIndex = 37;
            label1.Text = "St Valentine 2026 - Split Spread";
            //
            // groupBox_stripHeight
            //
            groupBox_stripHeight.Controls.Add(stripHeight_textBox);
            groupBox_stripHeight.Location = new Point(26, 145);
            groupBox_stripHeight.Name = "groupBox_stripHeight";
            groupBox_stripHeight.Size = new Size(137, 59);
            groupBox_stripHeight.TabIndex = 42;
            groupBox_stripHeight.TabStop = false;
            groupBox_stripHeight.Text = "Strip Height (LEDs)";
            //
            // stripHeight_textBox
            //
            stripHeight_textBox.Location = new Point(6, 26);
            stripHeight_textBox.Name = "stripHeight_textBox";
            stripHeight_textBox.Size = new Size(125, 27);
            stripHeight_textBox.TabIndex = 5;
            stripHeight_textBox.Text = "3";
            //
            // groupBox_speed
            //
            groupBox_speed.Controls.Add(speed_textBox);
            groupBox_speed.Location = new Point(173, 145);
            groupBox_speed.Name = "groupBox_speed";
            groupBox_speed.Size = new Size(137, 59);
            groupBox_speed.TabIndex = 43;
            groupBox_speed.TabStop = false;
            groupBox_speed.Text = "Speed (rows/frame)";
            //
            // speed_textBox
            //
            speed_textBox.Location = new Point(6, 26);
            speed_textBox.Name = "speed_textBox";
            speed_textBox.Size = new Size(125, 27);
            speed_textBox.TabIndex = 6;
            speed_textBox.Text = "1";
            //
            // groupBox_pause
            //
            groupBox_pause.Controls.Add(pause_textBox);
            groupBox_pause.Location = new Point(319, 145);
            groupBox_pause.Name = "groupBox_pause";
            groupBox_pause.Size = new Size(137, 59);
            groupBox_pause.TabIndex = 44;
            groupBox_pause.TabStop = false;
            groupBox_pause.Text = "Pause (frames)";
            //
            // pause_textBox
            //
            pause_textBox.Location = new Point(6, 26);
            pause_textBox.Name = "pause_textBox";
            pause_textBox.Size = new Size(125, 27);
            pause_textBox.TabIndex = 7;
            pause_textBox.Text = "15";
            //
            // SplitSpread
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox_stripHeight);
            Controls.Add(groupBox_speed);
            Controls.Add(groupBox_pause);
            Controls.Add(groupBox_frameCount);
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(button_generate);
            Controls.Add(groupBox_effectColor);
            Controls.Add(groupBox_backgroundColor);
            Controls.Add(groupBox_height);
            Controls.Add(groupBox_width);
            Controls.Add(label1);
            Name = "SplitSpread";
            Size = new Size(776, 407);
            groupBox_frameCount.ResumeLayout(false);
            groupBox_frameCount.PerformLayout();
            groupBox_effectColor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)effectColor_pictureBox).EndInit();
            groupBox_backgroundColor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)backgroundColor_pictureBox).EndInit();
            groupBox_height.ResumeLayout(false);
            groupBox_height.PerformLayout();
            groupBox_width.ResumeLayout(false);
            groupBox_width.PerformLayout();
            groupBox_stripHeight.ResumeLayout(false);
            groupBox_stripHeight.PerformLayout();
            groupBox_speed.ResumeLayout(false);
            groupBox_speed.PerformLayout();
            groupBox_pause.ResumeLayout(false);
            groupBox_pause.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox_frameCount;
        private TextBox frameCount_textBox;
        private Label lblStatus;
        private ProgressBar progressBar1;
        private Button button_generate;
        private GroupBox groupBox_effectColor;
        private PictureBox effectColor_pictureBox;
        private GroupBox groupBox_backgroundColor;
        private PictureBox backgroundColor_pictureBox;
        private GroupBox groupBox_height;
        private TextBox height_textBox;
        private GroupBox groupBox_width;
        private TextBox width_textBox;
        private Label label1;
        private GroupBox groupBox_stripHeight;
        private TextBox stripHeight_textBox;
        private GroupBox groupBox_speed;
        private TextBox speed_textBox;
        private GroupBox groupBox_pause;
        private TextBox pause_textBox;
        private ColorDialog effectColor_colorDialog;
        private ColorDialog backgroundColor_colorDialog;
    }
}
