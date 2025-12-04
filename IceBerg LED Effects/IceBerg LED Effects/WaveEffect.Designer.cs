namespace IceBerg_LED_Effects
{
    partial class WaveEffect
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
            this.label_width = new System.Windows.Forms.Label();
            this.width_textBox = new System.Windows.Forms.TextBox();
            this.label_height = new System.Windows.Forms.Label();
            this.height_textBox = new System.Windows.Forms.TextBox();
            this.label_waveHeight = new System.Windows.Forms.Label();
            this.waveHeight_textBox = new System.Windows.Forms.TextBox();
            this.label_speed = new System.Windows.Forms.Label();
            this.speed_textBox = new System.Windows.Forms.TextBox();
            this.label_direction = new System.Windows.Forms.Label();
            this.direction_comboBox = new System.Windows.Forms.ComboBox();
            this.label_fadeStyle = new System.Windows.Forms.Label();
            this.fadeStyle_comboBox = new System.Windows.Forms.ComboBox();
            this.label_duration = new System.Windows.Forms.Label();
            this.duration_textBox = new System.Windows.Forms.TextBox();
            this.label_waveColor = new System.Windows.Forms.Label();
            this.waveColor_pictureBox = new System.Windows.Forms.PictureBox();
            this.waveColor_colorDialog = new System.Windows.Forms.ColorDialog();
            this.label_backgroundColor = new System.Windows.Forms.Label();
            this.backgroundColor_pictureBox = new System.Windows.Forms.PictureBox();
            this.backgroundColor_colorDialog = new System.Windows.Forms.ColorDialog();
            this.button_generate = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.waveColor_pictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.backgroundColor_pictureBox)).BeginInit();
            this.SuspendLayout();
            //
            // label_width
            //
            this.label_width.AutoSize = true;
            this.label_width.Location = new System.Drawing.Point(20, 20);
            this.label_width.Name = "label_width";
            this.label_width.Size = new System.Drawing.Size(42, 15);
            this.label_width.TabIndex = 0;
            this.label_width.Text = "Width:";
            //
            // width_textBox
            //
            this.width_textBox.Location = new System.Drawing.Point(150, 17);
            this.width_textBox.Name = "width_textBox";
            this.width_textBox.Size = new System.Drawing.Size(150, 23);
            this.width_textBox.TabIndex = 1;
            this.width_textBox.Text = "1920";
            //
            // label_height
            //
            this.label_height.AutoSize = true;
            this.label_height.Location = new System.Drawing.Point(20, 50);
            this.label_height.Name = "label_height";
            this.label_height.Size = new System.Drawing.Size(46, 15);
            this.label_height.TabIndex = 2;
            this.label_height.Text = "Height:";
            //
            // height_textBox
            //
            this.height_textBox.Location = new System.Drawing.Point(150, 47);
            this.height_textBox.Name = "height_textBox";
            this.height_textBox.Size = new System.Drawing.Size(150, 23);
            this.height_textBox.TabIndex = 3;
            this.height_textBox.Text = "1080";
            //
            // label_waveHeight
            //
            this.label_waveHeight.AutoSize = true;
            this.label_waveHeight.Location = new System.Drawing.Point(20, 80);
            this.label_waveHeight.Name = "label_waveHeight";
            this.label_waveHeight.Size = new System.Drawing.Size(78, 15);
            this.label_waveHeight.TabIndex = 4;
            this.label_waveHeight.Text = "Wave Height:";
            //
            // waveHeight_textBox
            //
            this.waveHeight_textBox.Location = new System.Drawing.Point(150, 77);
            this.waveHeight_textBox.Name = "waveHeight_textBox";
            this.waveHeight_textBox.Size = new System.Drawing.Size(150, 23);
            this.waveHeight_textBox.TabIndex = 5;
            this.waveHeight_textBox.Text = "100";
            //
            // label_speed
            //
            this.label_speed.AutoSize = true;
            this.label_speed.Location = new System.Drawing.Point(20, 110);
            this.label_speed.Name = "label_speed";
            this.label_speed.Size = new System.Drawing.Size(42, 15);
            this.label_speed.TabIndex = 6;
            this.label_speed.Text = "Speed:";
            //
            // speed_textBox
            //
            this.speed_textBox.Location = new System.Drawing.Point(150, 107);
            this.speed_textBox.Name = "speed_textBox";
            this.speed_textBox.Size = new System.Drawing.Size(150, 23);
            this.speed_textBox.TabIndex = 7;
            this.speed_textBox.Text = "20";
            //
            // label_direction
            //
            this.label_direction.AutoSize = true;
            this.label_direction.Location = new System.Drawing.Point(20, 140);
            this.label_direction.Name = "label_direction";
            this.label_direction.Size = new System.Drawing.Size(58, 15);
            this.label_direction.TabIndex = 8;
            this.label_direction.Text = "Direction:";
            //
            // direction_comboBox
            //
            this.direction_comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.direction_comboBox.FormattingEnabled = true;
            this.direction_comboBox.Items.AddRange(new object[] {
            "Top",
            "Bottom",
            "Left",
            "Right"});
            this.direction_comboBox.Location = new System.Drawing.Point(150, 137);
            this.direction_comboBox.Name = "direction_comboBox";
            this.direction_comboBox.Size = new System.Drawing.Size(150, 23);
            this.direction_comboBox.TabIndex = 9;
            //
            // label_fadeStyle
            //
            this.label_fadeStyle.AutoSize = true;
            this.label_fadeStyle.Location = new System.Drawing.Point(20, 170);
            this.label_fadeStyle.Name = "label_fadeStyle";
            this.label_fadeStyle.Size = new System.Drawing.Size(63, 15);
            this.label_fadeStyle.TabIndex = 10;
            this.label_fadeStyle.Text = "Fade Style:";
            //
            // fadeStyle_comboBox
            //
            this.fadeStyle_comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.fadeStyle_comboBox.FormattingEnabled = true;
            this.fadeStyle_comboBox.Items.AddRange(new object[] {
            "Smooth",
            "Hard",
            "Glow"});
            this.fadeStyle_comboBox.Location = new System.Drawing.Point(150, 167);
            this.fadeStyle_comboBox.Name = "fadeStyle_comboBox";
            this.fadeStyle_comboBox.Size = new System.Drawing.Size(150, 23);
            this.fadeStyle_comboBox.TabIndex = 11;
            //
            // label_duration
            //
            this.label_duration.AutoSize = true;
            this.label_duration.Location = new System.Drawing.Point(20, 200);
            this.label_duration.Name = "label_duration";
            this.label_duration.Size = new System.Drawing.Size(106, 15);
            this.label_duration.TabIndex = 12;
            this.label_duration.Text = "Duration (seconds):";
            //
            // duration_textBox
            //
            this.duration_textBox.Location = new System.Drawing.Point(150, 197);
            this.duration_textBox.Name = "duration_textBox";
            this.duration_textBox.Size = new System.Drawing.Size(150, 23);
            this.duration_textBox.TabIndex = 13;
            this.duration_textBox.Text = "5";
            //
            // label_waveColor
            //
            this.label_waveColor.AutoSize = true;
            this.label_waveColor.Location = new System.Drawing.Point(20, 240);
            this.label_waveColor.Name = "label_waveColor";
            this.label_waveColor.Size = new System.Drawing.Size(72, 15);
            this.label_waveColor.TabIndex = 14;
            this.label_waveColor.Text = "Wave Color:";
            //
            // waveColor_pictureBox
            //
            this.waveColor_pictureBox.BackColor = System.Drawing.Color.Blue;
            this.waveColor_pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.waveColor_pictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.waveColor_pictureBox.Location = new System.Drawing.Point(150, 230);
            this.waveColor_pictureBox.Name = "waveColor_pictureBox";
            this.waveColor_pictureBox.Size = new System.Drawing.Size(150, 35);
            this.waveColor_pictureBox.TabIndex = 15;
            this.waveColor_pictureBox.TabStop = false;
            this.waveColor_pictureBox.Click += new System.EventHandler(this.waveColor_pictureBox_Click);
            //
            // label_backgroundColor
            //
            this.label_backgroundColor.AutoSize = true;
            this.label_backgroundColor.Location = new System.Drawing.Point(20, 280);
            this.label_backgroundColor.Name = "label_backgroundColor";
            this.label_backgroundColor.Size = new System.Drawing.Size(105, 15);
            this.label_backgroundColor.TabIndex = 16;
            this.label_backgroundColor.Text = "Background Color:";
            //
            // backgroundColor_pictureBox
            //
            this.backgroundColor_pictureBox.BackColor = System.Drawing.Color.Black;
            this.backgroundColor_pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.backgroundColor_pictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.backgroundColor_pictureBox.Location = new System.Drawing.Point(150, 270);
            this.backgroundColor_pictureBox.Name = "backgroundColor_pictureBox";
            this.backgroundColor_pictureBox.Size = new System.Drawing.Size(150, 35);
            this.backgroundColor_pictureBox.TabIndex = 17;
            this.backgroundColor_pictureBox.TabStop = false;
            this.backgroundColor_pictureBox.Click += new System.EventHandler(this.backgroundColor_pictureBox_Click);
            //
            // button_generate
            //
            this.button_generate.Location = new System.Drawing.Point(150, 330);
            this.button_generate.Name = "button_generate";
            this.button_generate.Size = new System.Drawing.Size(150, 35);
            this.button_generate.TabIndex = 18;
            this.button_generate.Text = "Generate";
            this.button_generate.UseVisualStyleBackColor = true;
            this.button_generate.Click += new System.EventHandler(this.button_generate_Click);
            //
            // progressBar1
            //
            this.progressBar1.Location = new System.Drawing.Point(20, 380);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(280, 23);
            this.progressBar1.TabIndex = 19;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 410);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(39, 15);
            this.lblStatus.TabIndex = 20;
            this.lblStatus.Text = "Ready";
            //
            // WaveEffect
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.button_generate);
            this.Controls.Add(this.backgroundColor_pictureBox);
            this.Controls.Add(this.label_backgroundColor);
            this.Controls.Add(this.waveColor_pictureBox);
            this.Controls.Add(this.label_waveColor);
            this.Controls.Add(this.duration_textBox);
            this.Controls.Add(this.label_duration);
            this.Controls.Add(this.fadeStyle_comboBox);
            this.Controls.Add(this.label_fadeStyle);
            this.Controls.Add(this.direction_comboBox);
            this.Controls.Add(this.label_direction);
            this.Controls.Add(this.speed_textBox);
            this.Controls.Add(this.label_speed);
            this.Controls.Add(this.waveHeight_textBox);
            this.Controls.Add(this.label_waveHeight);
            this.Controls.Add(this.height_textBox);
            this.Controls.Add(this.label_height);
            this.Controls.Add(this.width_textBox);
            this.Controls.Add(this.label_width);
            this.Name = "WaveEffect";
            this.Size = new System.Drawing.Size(800, 450);
            ((System.ComponentModel.ISupportInitialize)(this.waveColor_pictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.backgroundColor_pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label_width;
        private System.Windows.Forms.TextBox width_textBox;
        private System.Windows.Forms.Label label_height;
        private System.Windows.Forms.TextBox height_textBox;
        private System.Windows.Forms.Label label_waveHeight;
        private System.Windows.Forms.TextBox waveHeight_textBox;
        private System.Windows.Forms.Label label_speed;
        private System.Windows.Forms.TextBox speed_textBox;
        private System.Windows.Forms.Label label_direction;
        private System.Windows.Forms.ComboBox direction_comboBox;
        private System.Windows.Forms.Label label_fadeStyle;
        private System.Windows.Forms.ComboBox fadeStyle_comboBox;
        private System.Windows.Forms.Label label_duration;
        private System.Windows.Forms.TextBox duration_textBox;
        private System.Windows.Forms.Label label_waveColor;
        private System.Windows.Forms.PictureBox waveColor_pictureBox;
        private System.Windows.Forms.ColorDialog waveColor_colorDialog;
        private System.Windows.Forms.Label label_backgroundColor;
        private System.Windows.Forms.PictureBox backgroundColor_pictureBox;
        private System.Windows.Forms.ColorDialog backgroundColor_colorDialog;
        private System.Windows.Forms.Button button_generate;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblStatus;
    }
}
