namespace Lab_11_Imagy_gallery
{
    partial class Form1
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.backBTN = new System.Windows.Forms.Button();
            this.nextBTN = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // backBTN
            // 
            this.backBTN.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.backBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.backBTN.ForeColor = System.Drawing.SystemColors.Control;
            this.backBTN.Location = new System.Drawing.Point(147, 361);
            this.backBTN.Name = "backBTN";
            this.backBTN.Size = new System.Drawing.Size(123, 45);
            this.backBTN.TabIndex = 0;
            this.backBTN.Text = "Back";
            this.backBTN.UseVisualStyleBackColor = false;
            this.backBTN.Click += new System.EventHandler(this.buttonBack);
            // 
            // nextBTN
            // 
            this.nextBTN.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.nextBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.nextBTN.ForeColor = System.Drawing.SystemColors.Control;
            this.nextBTN.Location = new System.Drawing.Point(515, 361);
            this.nextBTN.Name = "nextBTN";
            this.nextBTN.Size = new System.Drawing.Size(123, 45);
            this.nextBTN.TabIndex = 1;
            this.nextBTN.Text = "Next";
            this.nextBTN.UseVisualStyleBackColor = false;
            this.nextBTN.Click += new System.EventHandler(this.buttonNext);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Lab_11_Imagy_gallery.Properties.Resources.Снимок_экрана__1_;
            this.pictureBox1.Location = new System.Drawing.Point(60, 31);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(678, 302);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.nextBTN);
            this.Controls.Add(this.backBTN);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button backBTN;
        private System.Windows.Forms.Button nextBTN;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

