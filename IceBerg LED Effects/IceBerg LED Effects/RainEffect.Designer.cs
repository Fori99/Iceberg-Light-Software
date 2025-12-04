namespace IceBerg_LED_Effects
{
    partial class RainEffect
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
            lblStatus = new Label();
            progressBar1 = new ProgressBar();
            groupBox5 = new GroupBox();
            rainCount_textBox = new TextBox();
            button_generate = new Button();
            groupBox4 = new GroupBox();
            rain_pictureBox = new PictureBox();
            groupBox3 = new GroupBox();
            background_pictureBox = new PictureBox();
            groupBox2 = new GroupBox();
            height_textBox = new TextBox();
            groupBox1 = new GroupBox();
            width_textBox = new TextBox();
            label1 = new Label();
            background_colorDialog = new ColorDialog();
            rain_colorDialog = new ColorDialog();
            groupBox6 = new GroupBox();
            frameCount_textBox = new TextBox();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)rain_pictureBox).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)background_pictureBox).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox6.SuspendLayout();
            SuspendLayout();
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(55, 235);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 20;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(36, 235);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(713, 29);
            progressBar1.TabIndex = 19;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(rainCount_textBox);
            groupBox5.Location = new Point(318, 75);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(137, 59);
            groupBox5.TabIndex = 2;
            groupBox5.TabStop = false;
            groupBox5.Text = "Rain Count";
            // 
            // rainCount_textBox
            // 
            rainCount_textBox.Location = new Point(6, 26);
            rainCount_textBox.Name = "rainCount_textBox";
            rainCount_textBox.Size = new Size(125, 27);
            rainCount_textBox.TabIndex = 2;
            // 
            // button_generate
            // 
            button_generate.Location = new Point(30, 200);
            button_generate.Name = "button_generate";
            button_generate.Size = new Size(725, 29);
            button_generate.TabIndex = 4;
            button_generate.Text = "Generate Frames";
            button_generate.UseVisualStyleBackColor = true;
            button_generate.Click += button_generate_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(rain_pictureBox);
            groupBox4.Location = new Point(612, 75);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(137, 59);
            groupBox4.TabIndex = 17;
            groupBox4.TabStop = false;
            groupBox4.Text = "Rain";
            // 
            // rain_pictureBox
            // 
            rain_pictureBox.Cursor = Cursors.Hand;
            rain_pictureBox.Location = new Point(6, 26);
            rain_pictureBox.Name = "rain_pictureBox";
            rain_pictureBox.Size = new Size(125, 27);
            rain_pictureBox.TabIndex = 4;
            rain_pictureBox.TabStop = false;
            rain_pictureBox.Click += rain_pictureBox_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(background_pictureBox);
            groupBox3.Location = new Point(465, 75);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(137, 59);
            groupBox3.TabIndex = 16;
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
            groupBox2.Location = new Point(171, 75);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(137, 59);
            groupBox2.TabIndex = 1;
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
            groupBox1.Location = new Point(24, 75);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(137, 59);
            groupBox1.TabIndex = 0;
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
            label1.Location = new Point(326, 23);
            label1.Name = "label1";
            label1.Size = new Size(91, 20);
            label1.TabIndex = 13;
            label1.Text = "Rain Effect";
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(frameCount_textBox);
            groupBox6.Location = new Point(24, 140);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(137, 59);
            groupBox6.TabIndex = 3;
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
            // RainEffect
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox6);
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(groupBox5);
            Controls.Add(button_generate);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "RainEffect";
            Size = new Size(776, 407);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)rain_pictureBox).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)background_pictureBox).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStatus;
        private ProgressBar progressBar1;
        private GroupBox groupBox5;
        private TextBox rainCount_textBox;
        private Button button_generate;
        private GroupBox groupBox4;
        private PictureBox rain_pictureBox;
        private GroupBox groupBox3;
        private PictureBox background_pictureBox;
        private GroupBox groupBox2;
        private TextBox height_textBox;
        private GroupBox groupBox1;
        private TextBox width_textBox;
        private Label label1;
        private ColorDialog background_colorDialog;
        private ColorDialog rain_colorDialog;
        private GroupBox groupBox6;
        private TextBox frameCount_textBox;
    }
}
