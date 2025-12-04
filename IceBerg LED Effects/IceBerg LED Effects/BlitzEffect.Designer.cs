namespace IceBerg_LED_Effects
{
    partial class BlitzEffect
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
            groupBox5 = new GroupBox();
            blitzCount_textBox = new TextBox();
            button_generate = new Button();
            groupBox4 = new GroupBox();
            blitz_pictureBox = new PictureBox();
            groupBox3 = new GroupBox();
            background_pictureBox = new PictureBox();
            groupBox2 = new GroupBox();
            height_textBox = new TextBox();
            groupBox1 = new GroupBox();
            width_textBox = new TextBox();
            label1 = new Label();
            background_colorDialog = new ColorDialog();
            blitz_colorDialog = new ColorDialog();
            groupBox7 = new GroupBox();
            blitzSize_textBox = new TextBox();
            groupBox6.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)blitz_pictureBox).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)background_pictureBox).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox7.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(frameCount_textBox);
            groupBox6.Location = new Point(26, 145);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(137, 59);
            groupBox6.TabIndex = 24;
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
            lblStatus.Location = new Point(57, 240);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 30;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(38, 240);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(713, 29);
            progressBar1.TabIndex = 29;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(blitzCount_textBox);
            groupBox5.Location = new Point(320, 80);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(137, 59);
            groupBox5.TabIndex = 23;
            groupBox5.TabStop = false;
            groupBox5.Text = "Blitz Count";
            // 
            // blitzCount_textBox
            // 
            blitzCount_textBox.Location = new Point(6, 26);
            blitzCount_textBox.Name = "blitzCount_textBox";
            blitzCount_textBox.Size = new Size(125, 27);
            blitzCount_textBox.TabIndex = 2;
            // 
            // button_generate
            // 
            button_generate.Location = new Point(32, 205);
            button_generate.Name = "button_generate";
            button_generate.Size = new Size(725, 29);
            button_generate.TabIndex = 26;
            button_generate.Text = "Generate Frames";
            button_generate.UseVisualStyleBackColor = true;
            button_generate.Click += button_generate_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(blitz_pictureBox);
            groupBox4.Location = new Point(614, 80);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(137, 59);
            groupBox4.TabIndex = 28;
            groupBox4.TabStop = false;
            groupBox4.Text = "Blitz";
            // 
            // blitz_pictureBox
            // 
            blitz_pictureBox.Cursor = Cursors.Hand;
            blitz_pictureBox.Location = new Point(6, 26);
            blitz_pictureBox.Name = "blitz_pictureBox";
            blitz_pictureBox.Size = new Size(125, 27);
            blitz_pictureBox.TabIndex = 4;
            blitz_pictureBox.TabStop = false;
            blitz_pictureBox.Click += blitz_pictureBox_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(background_pictureBox);
            groupBox3.Location = new Point(467, 80);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(137, 59);
            groupBox3.TabIndex = 27;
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
            groupBox2.Location = new Point(173, 80);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(137, 59);
            groupBox2.TabIndex = 22;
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
            groupBox1.Location = new Point(26, 80);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(137, 59);
            groupBox1.TabIndex = 21;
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
            label1.Location = new Point(328, 28);
            label1.Name = "label1";
            label1.Size = new Size(90, 20);
            label1.TabIndex = 26;
            label1.Text = "Blitz Effect";
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(blitzSize_textBox);
            groupBox7.Location = new Point(173, 145);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(137, 59);
            groupBox7.TabIndex = 25;
            groupBox7.TabStop = false;
            groupBox7.Text = "Blitz Size";
            // 
            // blitzSize_textBox
            // 
            blitzSize_textBox.Location = new Point(6, 26);
            blitzSize_textBox.Name = "blitzSize_textBox";
            blitzSize_textBox.Size = new Size(125, 27);
            blitzSize_textBox.TabIndex = 3;
            // 
            // BlitzEffect
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox7);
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
            Name = "BlitzEffect";
            Size = new Size(776, 407);
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)blitz_pictureBox).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)background_pictureBox).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox6;
        private TextBox frameCount_textBox;
        private Label lblStatus;
        private ProgressBar progressBar1;
        private GroupBox groupBox5;
        private TextBox blitzCount_textBox;
        private Button button_generate;
        private GroupBox groupBox4;
        private PictureBox blitz_pictureBox;
        private GroupBox groupBox3;
        private PictureBox background_pictureBox;
        private GroupBox groupBox2;
        private TextBox height_textBox;
        private GroupBox groupBox1;
        private TextBox width_textBox;
        private Label label1;
        private ColorDialog background_colorDialog;
        private ColorDialog blitz_colorDialog;
        private GroupBox groupBox7;
        private TextBox blitzSize_textBox;
    }
}
