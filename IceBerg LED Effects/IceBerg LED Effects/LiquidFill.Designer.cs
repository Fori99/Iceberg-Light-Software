namespace IceBerg_LED_Effects
{
    partial class LiquidFill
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox_frameCount = new GroupBox();
            frameCount_textBox = new TextBox();
            lblStatus = new Label();
            progressBar1 = new ProgressBar();
            button_generate = new Button();
            groupBox_fillColor = new GroupBox();
            fillColor_pictureBox = new PictureBox();
            groupBox_backgroundColor = new GroupBox();
            background_pictureBox = new PictureBox();
            groupBox_height = new GroupBox();
            height_textBox = new TextBox();
            groupBox_width = new GroupBox();
            width_textBox = new TextBox();
            label1 = new Label();
            background_colorDialog = new ColorDialog();
            fillColor_colorDialog = new ColorDialog();
            groupBox_fillMode = new GroupBox();
            radioButton_flatFill = new RadioButton();
            radioButton_waveFill = new RadioButton();
            groupBox_frameCount.SuspendLayout();
            groupBox_fillColor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)fillColor_pictureBox).BeginInit();
            groupBox_backgroundColor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)background_pictureBox).BeginInit();
            groupBox_height.SuspendLayout();
            groupBox_width.SuspendLayout();
            groupBox_fillMode.SuspendLayout();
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
            // groupBox_fillColor
            //
            groupBox_fillColor.Controls.Add(fillColor_pictureBox);
            groupBox_fillColor.Location = new Point(614, 74);
            groupBox_fillColor.Name = "groupBox_fillColor";
            groupBox_fillColor.Size = new Size(137, 59);
            groupBox_fillColor.TabIndex = 39;
            groupBox_fillColor.TabStop = false;
            groupBox_fillColor.Text = "Fill Color";
            //
            // fillColor_pictureBox
            //
            fillColor_pictureBox.BackColor = Color.Red;
            fillColor_pictureBox.Cursor = Cursors.Hand;
            fillColor_pictureBox.Location = new Point(6, 26);
            fillColor_pictureBox.Name = "fillColor_pictureBox";
            fillColor_pictureBox.Size = new Size(125, 27);
            fillColor_pictureBox.TabIndex = 4;
            fillColor_pictureBox.TabStop = false;
            fillColor_pictureBox.Click += fillColor_pictureBox_Click;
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
            // groupBox_fillMode
            //
            groupBox_fillMode.Controls.Add(radioButton_flatFill);
            groupBox_fillMode.Controls.Add(radioButton_waveFill);
            groupBox_fillMode.Location = new Point(26, 145);
            groupBox_fillMode.Name = "groupBox_fillMode";
            groupBox_fillMode.Size = new Size(280, 45);
            groupBox_fillMode.TabIndex = 42;
            groupBox_fillMode.TabStop = false;
            groupBox_fillMode.Text = "Fill Mode";
            //
            // radioButton_flatFill
            //
            radioButton_flatFill.AutoSize = true;
            radioButton_flatFill.Checked = true;
            radioButton_flatFill.Location = new Point(12, 18);
            radioButton_flatFill.Name = "radioButton_flatFill";
            radioButton_flatFill.Size = new Size(82, 24);
            radioButton_flatFill.TabIndex = 0;
            radioButton_flatFill.TabStop = true;
            radioButton_flatFill.Text = "Dual-Wave";
            radioButton_flatFill.UseVisualStyleBackColor = true;
            //
            // radioButton_waveFill
            //
            radioButton_waveFill.AutoSize = true;
            radioButton_waveFill.Location = new Point(140, 18);
            radioButton_waveFill.Name = "radioButton_waveFill";
            radioButton_waveFill.Size = new Size(125, 24);
            radioButton_waveFill.TabIndex = 1;
            radioButton_waveFill.Text = "Tidal Surge Fill";
            radioButton_waveFill.UseVisualStyleBackColor = true;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(280, 22);
            label1.Name = "label1";
            label1.Size = new Size(210, 20);
            label1.TabIndex = 37;
            label1.Text = "St Valentine 2026 - Liquid Fill";
            //
            // LiquidFill
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox_fillMode);
            Controls.Add(groupBox_frameCount);
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(button_generate);
            Controls.Add(groupBox_fillColor);
            Controls.Add(groupBox_backgroundColor);
            Controls.Add(groupBox_height);
            Controls.Add(groupBox_width);
            Controls.Add(label1);
            Name = "LiquidFill";
            Size = new Size(776, 407);
            groupBox_frameCount.ResumeLayout(false);
            groupBox_frameCount.PerformLayout();
            groupBox_fillColor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)fillColor_pictureBox).EndInit();
            groupBox_backgroundColor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)background_pictureBox).EndInit();
            groupBox_height.ResumeLayout(false);
            groupBox_height.PerformLayout();
            groupBox_width.ResumeLayout(false);
            groupBox_width.PerformLayout();
            groupBox_fillMode.ResumeLayout(false);
            groupBox_fillMode.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox_frameCount;
        private TextBox frameCount_textBox;
        private Label lblStatus;
        private ProgressBar progressBar1;
        private Button button_generate;
        private GroupBox groupBox_fillColor;
        private PictureBox fillColor_pictureBox;
        private GroupBox groupBox_backgroundColor;
        private PictureBox background_pictureBox;
        private GroupBox groupBox_height;
        private TextBox height_textBox;
        private GroupBox groupBox_width;
        private TextBox width_textBox;
        private Label label1;
        private ColorDialog background_colorDialog;
        private ColorDialog fillColor_colorDialog;
        private GroupBox groupBox_fillMode;
        private RadioButton radioButton_flatFill;
        private RadioButton radioButton_waveFill;
    }
}
