namespace IceBerg_LED_Effects
{
    partial class HeartSparks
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
            groupBox_heartColor = new GroupBox();
            heartColor_pictureBox = new PictureBox();
            groupBox_backgroundColor = new GroupBox();
            background_pictureBox = new PictureBox();
            groupBox_height = new GroupBox();
            height_textBox = new TextBox();
            groupBox_width = new GroupBox();
            width_textBox = new TextBox();
            label1 = new Label();
            groupBox_heartCount = new GroupBox();
            heartCount_textBox = new TextBox();
            groupBox_decayRate = new GroupBox();
            decayRate_textBox = new TextBox();
            background_colorDialog = new ColorDialog();
            heartColor_colorDialog = new ColorDialog();
            groupBox_frameCount.SuspendLayout();
            groupBox_heartColor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)heartColor_pictureBox).BeginInit();
            groupBox_backgroundColor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)background_pictureBox).BeginInit();
            groupBox_height.SuspendLayout();
            groupBox_width.SuspendLayout();
            groupBox_heartCount.SuspendLayout();
            groupBox_decayRate.SuspendLayout();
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
            frameCount_textBox.Text = "300";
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
            // groupBox_heartColor
            //
            groupBox_heartColor.Controls.Add(heartColor_pictureBox);
            groupBox_heartColor.Location = new Point(614, 74);
            groupBox_heartColor.Name = "groupBox_heartColor";
            groupBox_heartColor.Size = new Size(137, 59);
            groupBox_heartColor.TabIndex = 39;
            groupBox_heartColor.TabStop = false;
            groupBox_heartColor.Text = "Heart Color";
            //
            // heartColor_pictureBox
            //
            heartColor_pictureBox.BackColor = Color.FromArgb(255, 50, 80);
            heartColor_pictureBox.Cursor = Cursors.Hand;
            heartColor_pictureBox.Location = new Point(6, 26);
            heartColor_pictureBox.Name = "heartColor_pictureBox";
            heartColor_pictureBox.Size = new Size(125, 27);
            heartColor_pictureBox.TabIndex = 4;
            heartColor_pictureBox.TabStop = false;
            heartColor_pictureBox.Click += heartColor_pictureBox_Click;
            //
            // groupBox_backgroundColor
            //
            groupBox_backgroundColor.Controls.Add(background_pictureBox);
            groupBox_backgroundColor.Location = new Point(467, 74);
            groupBox_backgroundColor.Name = "groupBox_backgroundColor";
            groupBox_backgroundColor.Size = new Size(137, 59);
            groupBox_backgroundColor.TabIndex = 38;
            groupBox_backgroundColor.TabStop = false;
            groupBox_backgroundColor.Text = "Background";
            //
            // background_pictureBox
            //
            background_pictureBox.BackColor = Color.FromArgb(40, 0, 0);
            background_pictureBox.Cursor = Cursors.Hand;
            background_pictureBox.Location = new Point(6, 26);
            background_pictureBox.Name = "background_pictureBox";
            background_pictureBox.Size = new Size(125, 27);
            background_pictureBox.TabIndex = 3;
            background_pictureBox.TabStop = false;
            background_pictureBox.Click += background_pictureBox_Click;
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
            label1.Location = new Point(265, 22);
            label1.Name = "label1";
            label1.Size = new Size(250, 20);
            label1.TabIndex = 37;
            label1.Text = "St Valentine 2026 - Heart Sparks";
            //
            // groupBox_heartCount
            //
            groupBox_heartCount.Controls.Add(heartCount_textBox);
            groupBox_heartCount.Location = new Point(26, 145);
            groupBox_heartCount.Name = "groupBox_heartCount";
            groupBox_heartCount.Size = new Size(137, 59);
            groupBox_heartCount.TabIndex = 42;
            groupBox_heartCount.TabStop = false;
            groupBox_heartCount.Text = "Hearts / Frame";
            //
            // heartCount_textBox
            //
            heartCount_textBox.Location = new Point(6, 26);
            heartCount_textBox.Name = "heartCount_textBox";
            heartCount_textBox.Size = new Size(125, 27);
            heartCount_textBox.TabIndex = 5;
            heartCount_textBox.Text = "3";
            //
            // groupBox_decayRate
            //
            groupBox_decayRate.Controls.Add(decayRate_textBox);
            groupBox_decayRate.Location = new Point(173, 145);
            groupBox_decayRate.Name = "groupBox_decayRate";
            groupBox_decayRate.Size = new Size(137, 59);
            groupBox_decayRate.TabIndex = 43;
            groupBox_decayRate.TabStop = false;
            groupBox_decayRate.Text = "Decay Rate";
            //
            // decayRate_textBox
            //
            decayRate_textBox.Location = new Point(6, 26);
            decayRate_textBox.Name = "decayRate_textBox";
            decayRate_textBox.Size = new Size(125, 27);
            decayRate_textBox.TabIndex = 6;
            decayRate_textBox.Text = "0.05";
            //
            // HeartSparks
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox_heartCount);
            Controls.Add(groupBox_decayRate);
            Controls.Add(groupBox_frameCount);
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(button_generate);
            Controls.Add(groupBox_heartColor);
            Controls.Add(groupBox_backgroundColor);
            Controls.Add(groupBox_height);
            Controls.Add(groupBox_width);
            Controls.Add(label1);
            Name = "HeartSparks";
            Size = new Size(776, 407);
            groupBox_frameCount.ResumeLayout(false);
            groupBox_frameCount.PerformLayout();
            groupBox_heartColor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)heartColor_pictureBox).EndInit();
            groupBox_backgroundColor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)background_pictureBox).EndInit();
            groupBox_height.ResumeLayout(false);
            groupBox_height.PerformLayout();
            groupBox_width.ResumeLayout(false);
            groupBox_width.PerformLayout();
            groupBox_heartCount.ResumeLayout(false);
            groupBox_heartCount.PerformLayout();
            groupBox_decayRate.ResumeLayout(false);
            groupBox_decayRate.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox_frameCount;
        private TextBox frameCount_textBox;
        private Label lblStatus;
        private ProgressBar progressBar1;
        private Button button_generate;
        private GroupBox groupBox_heartColor;
        private PictureBox heartColor_pictureBox;
        private GroupBox groupBox_backgroundColor;
        private PictureBox background_pictureBox;
        private GroupBox groupBox_height;
        private TextBox height_textBox;
        private GroupBox groupBox_width;
        private TextBox width_textBox;
        private Label label1;
        private GroupBox groupBox_heartCount;
        private TextBox heartCount_textBox;
        private GroupBox groupBox_decayRate;
        private TextBox decayRate_textBox;
        private ColorDialog background_colorDialog;
        private ColorDialog heartColor_colorDialog;
    }
}
