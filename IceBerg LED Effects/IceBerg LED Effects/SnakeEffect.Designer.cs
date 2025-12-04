namespace IceBerg_LED_Effects
{
    partial class SnakeEffect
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            textBox_width = new TextBox();
            groupBox2 = new GroupBox();
            textBox_height = new TextBox();
            pictureBox_background = new PictureBox();
            pictureBox_snake = new PictureBox();
            colorDialog_background = new ColorDialog();
            colorDialog_snake = new ColorDialog();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            button_generate = new Button();
            groupBox5 = new GroupBox();
            textBox_snake_size = new TextBox();
            progressBar1 = new ProgressBar();
            lblStatus = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_background).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox_snake).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(327, 36);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 0;
            label1.Text = "Snake Effect";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox_width);
            groupBox1.Location = new Point(25, 88);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(137, 59);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Width";
            // 
            // textBox_width
            // 
            textBox_width.Location = new Point(6, 26);
            textBox_width.Name = "textBox_width";
            textBox_width.Size = new Size(125, 27);
            textBox_width.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBox_height);
            groupBox2.Location = new Point(172, 88);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(137, 59);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Height";
            // 
            // textBox_height
            // 
            textBox_height.Location = new Point(6, 26);
            textBox_height.Name = "textBox_height";
            textBox_height.Size = new Size(125, 27);
            textBox_height.TabIndex = 1;
            // 
            // pictureBox_background
            // 
            pictureBox_background.Cursor = Cursors.Hand;
            pictureBox_background.Location = new Point(6, 26);
            pictureBox_background.Name = "pictureBox_background";
            pictureBox_background.Size = new Size(125, 27);
            pictureBox_background.TabIndex = 3;
            pictureBox_background.TabStop = false;
            pictureBox_background.Click += pictureBox_background_Click;
            // 
            // pictureBox_snake
            // 
            pictureBox_snake.Cursor = Cursors.Hand;
            pictureBox_snake.Location = new Point(6, 26);
            pictureBox_snake.Name = "pictureBox_snake";
            pictureBox_snake.Size = new Size(125, 27);
            pictureBox_snake.TabIndex = 4;
            pictureBox_snake.TabStop = false;
            pictureBox_snake.Click += pictureBox_snake_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(pictureBox_background);
            groupBox3.Location = new Point(466, 88);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(137, 59);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Background";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(pictureBox_snake);
            groupBox4.Location = new Point(613, 88);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(137, 59);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            groupBox4.Text = "Snake";
            // 
            // button_generate
            // 
            button_generate.Location = new Point(25, 153);
            button_generate.Name = "button_generate";
            button_generate.Size = new Size(725, 29);
            button_generate.TabIndex = 5;
            button_generate.Text = "Generate Frames";
            button_generate.UseVisualStyleBackColor = true;
            button_generate.Click += button_generate_Click;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(textBox_snake_size);
            groupBox5.Location = new Point(319, 88);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(137, 59);
            groupBox5.TabIndex = 3;
            groupBox5.TabStop = false;
            groupBox5.Text = "Snake Size";
            // 
            // textBox_snake_size
            // 
            textBox_snake_size.Location = new Point(6, 26);
            textBox_snake_size.Name = "textBox_snake_size";
            textBox_snake_size.Size = new Size(125, 27);
            textBox_snake_size.TabIndex = 2;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(31, 188);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(713, 29);
            progressBar1.TabIndex = 10;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(50, 188);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 11;
            // 
            // SnakeEffect
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(groupBox5);
            Controls.Add(button_generate);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "SnakeEffect";
            Size = new Size(776, 407);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_background).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox_snake).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private TextBox textBox_width;
        private GroupBox groupBox2;
        private TextBox textBox_height;
        private PictureBox pictureBox_background;
        private PictureBox pictureBox_snake;
        private ColorDialog colorDialog_background;
        private ColorDialog colorDialog_snake;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Button button_generate;
        private GroupBox groupBox5;
        private TextBox textBox_snake_size;
        private ProgressBar progressBar1;
        private Label lblStatus;
    }
}
