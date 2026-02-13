namespace IceBerg_LED_Effects
{
    partial class CandyCaneSpin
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
            groupBox_color1 = new GroupBox();
            color1_pictureBox = new PictureBox();
            groupBox_color2 = new GroupBox();
            color2_pictureBox = new PictureBox();
            groupBox_height = new GroupBox();
            height_textBox = new TextBox();
            groupBox_width = new GroupBox();
            width_textBox = new TextBox();
            label1 = new Label();
            groupBox_stripeWidth = new GroupBox();
            stripeWidth_textBox = new TextBox();
            groupBox_rotationSpeed = new GroupBox();
            rotationSpeed_textBox = new TextBox();
            color1_colorDialog = new ColorDialog();
            color2_colorDialog = new ColorDialog();
            groupBox_frameCount.SuspendLayout();
            groupBox_color1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)color1_pictureBox).BeginInit();
            groupBox_color2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)color2_pictureBox).BeginInit();
            groupBox_height.SuspendLayout();
            groupBox_width.SuspendLayout();
            groupBox_stripeWidth.SuspendLayout();
            groupBox_rotationSpeed.SuspendLayout();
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
            // groupBox_color1
            //
            groupBox_color1.Controls.Add(color1_pictureBox);
            groupBox_color1.Location = new Point(467, 74);
            groupBox_color1.Name = "groupBox_color1";
            groupBox_color1.Size = new Size(137, 59);
            groupBox_color1.TabIndex = 38;
            groupBox_color1.TabStop = false;
            groupBox_color1.Text = "Stripe Color 1";
            //
            // color1_pictureBox
            //
            color1_pictureBox.BackColor = Color.FromArgb(255, 0, 0);
            color1_pictureBox.Cursor = Cursors.Hand;
            color1_pictureBox.Location = new Point(6, 26);
            color1_pictureBox.Name = "color1_pictureBox";
            color1_pictureBox.Size = new Size(125, 27);
            color1_pictureBox.TabIndex = 3;
            color1_pictureBox.TabStop = false;
            color1_pictureBox.Click += color1_pictureBox_Click;
            //
            // groupBox_color2
            //
            groupBox_color2.Controls.Add(color2_pictureBox);
            groupBox_color2.Location = new Point(614, 74);
            groupBox_color2.Name = "groupBox_color2";
            groupBox_color2.Size = new Size(137, 59);
            groupBox_color2.TabIndex = 39;
            groupBox_color2.TabStop = false;
            groupBox_color2.Text = "Stripe Color 2";
            //
            // color2_pictureBox
            //
            color2_pictureBox.BackColor = Color.FromArgb(255, 240, 230);
            color2_pictureBox.Cursor = Cursors.Hand;
            color2_pictureBox.Location = new Point(6, 26);
            color2_pictureBox.Name = "color2_pictureBox";
            color2_pictureBox.Size = new Size(125, 27);
            color2_pictureBox.TabIndex = 4;
            color2_pictureBox.TabStop = false;
            color2_pictureBox.Click += color2_pictureBox_Click;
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
            label1.Size = new Size(270, 20);
            label1.TabIndex = 37;
            label1.Text = "St Valentine 2026 - Candy Cane Spin";
            //
            // groupBox_stripeWidth
            //
            groupBox_stripeWidth.Controls.Add(stripeWidth_textBox);
            groupBox_stripeWidth.Location = new Point(26, 145);
            groupBox_stripeWidth.Name = "groupBox_stripeWidth";
            groupBox_stripeWidth.Size = new Size(137, 59);
            groupBox_stripeWidth.TabIndex = 42;
            groupBox_stripeWidth.TabStop = false;
            groupBox_stripeWidth.Text = "Stripe Width";
            //
            // stripeWidth_textBox
            //
            stripeWidth_textBox.Location = new Point(6, 26);
            stripeWidth_textBox.Name = "stripeWidth_textBox";
            stripeWidth_textBox.Size = new Size(125, 27);
            stripeWidth_textBox.TabIndex = 5;
            stripeWidth_textBox.Text = "4";
            //
            // groupBox_rotationSpeed
            //
            groupBox_rotationSpeed.Controls.Add(rotationSpeed_textBox);
            groupBox_rotationSpeed.Location = new Point(173, 145);
            groupBox_rotationSpeed.Name = "groupBox_rotationSpeed";
            groupBox_rotationSpeed.Size = new Size(137, 59);
            groupBox_rotationSpeed.TabIndex = 43;
            groupBox_rotationSpeed.TabStop = false;
            groupBox_rotationSpeed.Text = "Rotation Speed";
            //
            // rotationSpeed_textBox
            //
            rotationSpeed_textBox.Location = new Point(6, 26);
            rotationSpeed_textBox.Name = "rotationSpeed_textBox";
            rotationSpeed_textBox.Size = new Size(125, 27);
            rotationSpeed_textBox.TabIndex = 6;
            rotationSpeed_textBox.Text = "10";
            //
            // CandyCaneSpin
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox_stripeWidth);
            Controls.Add(groupBox_rotationSpeed);
            Controls.Add(groupBox_frameCount);
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(button_generate);
            Controls.Add(groupBox_color1);
            Controls.Add(groupBox_color2);
            Controls.Add(groupBox_height);
            Controls.Add(groupBox_width);
            Controls.Add(label1);
            Name = "CandyCaneSpin";
            Size = new Size(776, 407);
            groupBox_frameCount.ResumeLayout(false);
            groupBox_frameCount.PerformLayout();
            groupBox_color1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)color1_pictureBox).EndInit();
            groupBox_color2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)color2_pictureBox).EndInit();
            groupBox_height.ResumeLayout(false);
            groupBox_height.PerformLayout();
            groupBox_width.ResumeLayout(false);
            groupBox_width.PerformLayout();
            groupBox_stripeWidth.ResumeLayout(false);
            groupBox_stripeWidth.PerformLayout();
            groupBox_rotationSpeed.ResumeLayout(false);
            groupBox_rotationSpeed.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox_frameCount;
        private TextBox frameCount_textBox;
        private Label lblStatus;
        private ProgressBar progressBar1;
        private Button button_generate;
        private GroupBox groupBox_color1;
        private PictureBox color1_pictureBox;
        private GroupBox groupBox_color2;
        private PictureBox color2_pictureBox;
        private GroupBox groupBox_height;
        private TextBox height_textBox;
        private GroupBox groupBox_width;
        private TextBox width_textBox;
        private Label label1;
        private GroupBox groupBox_stripeWidth;
        private TextBox stripeWidth_textBox;
        private GroupBox groupBox_rotationSpeed;
        private TextBox rotationSpeed_textBox;
        private ColorDialog color1_colorDialog;
        private ColorDialog color2_colorDialog;
    }
}
