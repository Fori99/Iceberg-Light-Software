namespace IceBerg_LED_Effects
{
    partial class ValentineGradient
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
            groupBox_startColor = new GroupBox();
            startColor_pictureBox = new PictureBox();
            groupBox_endColor = new GroupBox();
            endColor_pictureBox = new PictureBox();
            groupBox_height = new GroupBox();
            height_textBox = new TextBox();
            groupBox_width = new GroupBox();
            width_textBox = new TextBox();
            label1 = new Label();
            startColor_colorDialog = new ColorDialog();
            endColor_colorDialog = new ColorDialog();
            groupBox_frameCount.SuspendLayout();
            groupBox_startColor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)startColor_pictureBox).BeginInit();
            groupBox_endColor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)endColor_pictureBox).BeginInit();
            groupBox_height.SuspendLayout();
            groupBox_width.SuspendLayout();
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
            frameCount_textBox.Text = "210";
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
            // groupBox_startColor
            //
            groupBox_startColor.Controls.Add(startColor_pictureBox);
            groupBox_startColor.Location = new Point(467, 74);
            groupBox_startColor.Name = "groupBox_startColor";
            groupBox_startColor.Size = new Size(137, 59);
            groupBox_startColor.TabIndex = 38;
            groupBox_startColor.TabStop = false;
            groupBox_startColor.Text = "Start Color";
            //
            // startColor_pictureBox
            //
            startColor_pictureBox.BackColor = Color.White;
            startColor_pictureBox.Cursor = Cursors.Hand;
            startColor_pictureBox.Location = new Point(6, 26);
            startColor_pictureBox.Name = "startColor_pictureBox";
            startColor_pictureBox.Size = new Size(125, 27);
            startColor_pictureBox.TabIndex = 3;
            startColor_pictureBox.TabStop = false;
            startColor_pictureBox.Click += startColor_pictureBox_Click;
            //
            // groupBox_endColor
            //
            groupBox_endColor.Controls.Add(endColor_pictureBox);
            groupBox_endColor.Location = new Point(614, 74);
            groupBox_endColor.Name = "groupBox_endColor";
            groupBox_endColor.Size = new Size(137, 59);
            groupBox_endColor.TabIndex = 39;
            groupBox_endColor.TabStop = false;
            groupBox_endColor.Text = "End Color";
            //
            // endColor_pictureBox
            //
            endColor_pictureBox.BackColor = Color.Black;
            endColor_pictureBox.Cursor = Cursors.Hand;
            endColor_pictureBox.Location = new Point(6, 26);
            endColor_pictureBox.Name = "endColor_pictureBox";
            endColor_pictureBox.Size = new Size(125, 27);
            endColor_pictureBox.TabIndex = 4;
            endColor_pictureBox.TabStop = false;
            endColor_pictureBox.Click += endColor_pictureBox_Click;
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
            label1.Location = new Point(235, 22);
            label1.Name = "label1";
            label1.Size = new Size(310, 20);
            label1.TabIndex = 37;
            label1.Text = "St Valentine 2026 - Valentine's Gradient";
            //
            // ValentineGradient
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox_frameCount);
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(button_generate);
            Controls.Add(groupBox_startColor);
            Controls.Add(groupBox_endColor);
            Controls.Add(groupBox_height);
            Controls.Add(groupBox_width);
            Controls.Add(label1);
            Name = "ValentineGradient";
            Size = new Size(776, 407);
            groupBox_frameCount.ResumeLayout(false);
            groupBox_frameCount.PerformLayout();
            groupBox_startColor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)startColor_pictureBox).EndInit();
            groupBox_endColor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)endColor_pictureBox).EndInit();
            groupBox_height.ResumeLayout(false);
            groupBox_height.PerformLayout();
            groupBox_width.ResumeLayout(false);
            groupBox_width.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox_frameCount;
        private TextBox frameCount_textBox;
        private Label lblStatus;
        private ProgressBar progressBar1;
        private Button button_generate;
        private GroupBox groupBox_startColor;
        private PictureBox startColor_pictureBox;
        private GroupBox groupBox_endColor;
        private PictureBox endColor_pictureBox;
        private GroupBox groupBox_height;
        private TextBox height_textBox;
        private GroupBox groupBox_width;
        private TextBox width_textBox;
        private Label label1;
        private ColorDialog startColor_colorDialog;
        private ColorDialog endColor_colorDialog;
    }
}
