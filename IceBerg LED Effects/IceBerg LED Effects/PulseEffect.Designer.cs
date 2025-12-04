namespace IceBerg_LED_Effects
{
    partial class PulseEffect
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
            groupBox6 = new GroupBox();
            frameCount_textBox = new TextBox();
            lblStatus = new Label();
            progressBar1 = new ProgressBar();
            button_generate = new Button();
            groupBox4 = new GroupBox();
            heart_pictureBox = new PictureBox();
            groupBox3 = new GroupBox();
            background_pictureBox = new PictureBox();
            groupBox2 = new GroupBox();
            height_textBox = new TextBox();
            groupBox1 = new GroupBox();
            width_textBox = new TextBox();
            label1 = new Label();
            background_colorDialog = new ColorDialog();
            heart_colorDialog = new ColorDialog();
            groupBox6.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)heart_pictureBox).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)background_pictureBox).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(frameCount_textBox);
            groupBox6.Location = new Point(319, 74);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(137, 59);
            groupBox6.TabIndex = 34;
            groupBox6.TabStop = false;
            groupBox6.Text = "Frame Count";
            // 
            // frameCount_textBox
            // 
            frameCount_textBox.Location = new Point(6, 26);
            frameCount_textBox.Name = "frameCount_textBox";
            frameCount_textBox.Size = new Size(125, 27);
            frameCount_textBox.TabIndex = 3;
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
            // groupBox4
            // 
            groupBox4.Controls.Add(heart_pictureBox);
            groupBox4.Location = new Point(614, 74);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(137, 59);
            groupBox4.TabIndex = 39;
            groupBox4.TabStop = false;
            groupBox4.Text = "Heart";
            // 
            // heart_pictureBox
            // 
            heart_pictureBox.Cursor = Cursors.Hand;
            heart_pictureBox.Location = new Point(6, 26);
            heart_pictureBox.Name = "heart_pictureBox";
            heart_pictureBox.Size = new Size(125, 27);
            heart_pictureBox.TabIndex = 4;
            heart_pictureBox.TabStop = false;
            heart_pictureBox.Click += heart_pictureBox_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(background_pictureBox);
            groupBox3.Location = new Point(467, 74);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(137, 59);
            groupBox3.TabIndex = 38;
            groupBox3.TabStop = false;
            groupBox3.Text = "Background";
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
            // groupBox2
            // 
            groupBox2.Controls.Add(height_textBox);
            groupBox2.Location = new Point(173, 74);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(137, 59);
            groupBox2.TabIndex = 32;
            groupBox2.TabStop = false;
            groupBox2.Text = "Height";
            // 
            // height_textBox
            // 
            height_textBox.Location = new Point(6, 26);
            height_textBox.Name = "height_textBox";
            height_textBox.Size = new Size(125, 27);
            height_textBox.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(width_textBox);
            groupBox1.Location = new Point(26, 74);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(137, 59);
            groupBox1.TabIndex = 31;
            groupBox1.TabStop = false;
            groupBox1.Text = "Width";
            // 
            // width_textBox
            // 
            width_textBox.Location = new Point(6, 26);
            width_textBox.Name = "width_textBox";
            width_textBox.Size = new Size(125, 27);
            width_textBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(328, 22);
            label1.Name = "label1";
            label1.Size = new Size(96, 20);
            label1.TabIndex = 37;
            label1.Text = "Pulse Effect";
            // 
            // PulseEffect
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox6);
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(button_generate);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "PulseEffect";
            Size = new Size(776, 407);
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)heart_pictureBox).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)background_pictureBox).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox6;
        private TextBox frameCount_textBox;
        private Label lblStatus;
        private ProgressBar progressBar1;
        private Button button_generate;
        private GroupBox groupBox4;
        private PictureBox heart_pictureBox;
        private GroupBox groupBox3;
        private PictureBox background_pictureBox;
        private GroupBox groupBox2;
        private TextBox height_textBox;
        private GroupBox groupBox1;
        private TextBox width_textBox;
        private Label label1;
        private ColorDialog background_colorDialog;
        private ColorDialog heart_colorDialog;
    }
}
