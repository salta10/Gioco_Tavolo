namespace Gioco_Tavolo
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btn_avanti1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btn_indietro1 = new System.Windows.Forms.Button();
            this.btn_avanti2 = new System.Windows.Forms.Button();
            this.btn_indieto2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_avanti1
            // 
            this.btn_avanti1.Location = new System.Drawing.Point(160, 150);
            this.btn_avanti1.Name = "btn_avanti1";
            this.btn_avanti1.Size = new System.Drawing.Size(15, 23);
            this.btn_avanti1.TabIndex = 0;
            this.btn_avanti1.Text = ">";
            this.btn_avanti1.UseVisualStyleBackColor = true;
            this.btn_avanti1.Click += new System.EventHandler(this.btn_avanti_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Gioco_Tavolo.Properties.Resources.Gemini_Generated_Image_4983f04cb0a60c68;
            this.pictureBox1.Location = new System.Drawing.Point(-2, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(804, 451);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AllowDrop = true;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 155);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Player1:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(516, 265);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(363, 217);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "label3";
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "img1.PNG");
            this.imageList1.Images.SetKeyName(1, "img2.PNG");
            this.imageList1.Images.SetKeyName(2, "img3.PNG");
            this.imageList1.Images.SetKeyName(3, "img4.PNG");
            this.imageList1.Images.SetKeyName(4, "img5.PNG");
            this.imageList1.Images.SetKeyName(5, "img6.PNG");
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Location = new System.Drawing.Point(93, 139);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(61, 50);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.Location = new System.Drawing.Point(93, 195);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(61, 50);
            this.pictureBox3.TabIndex = 7;
            this.pictureBox3.TabStop = false;
            // 
            // btn_indietro1
            // 
            this.btn_indietro1.Location = new System.Drawing.Point(72, 150);
            this.btn_indietro1.Name = "btn_indietro1";
            this.btn_indietro1.Size = new System.Drawing.Size(15, 23);
            this.btn_indietro1.TabIndex = 8;
            this.btn_indietro1.Text = "<";
            this.btn_indietro1.UseVisualStyleBackColor = true;
            this.btn_indietro1.Click += new System.EventHandler(this.btn_indietro_Click);
            // 
            // btn_avanti2
            // 
            this.btn_avanti2.Location = new System.Drawing.Point(160, 207);
            this.btn_avanti2.Name = "btn_avanti2";
            this.btn_avanti2.Size = new System.Drawing.Size(15, 23);
            this.btn_avanti2.TabIndex = 9;
            this.btn_avanti2.Text = ">";
            this.btn_avanti2.UseVisualStyleBackColor = true;
            this.btn_avanti2.Click += new System.EventHandler(this.btn_avanti2_Click);
            // 
            // btn_indieto2
            // 
            this.btn_indieto2.Location = new System.Drawing.Point(72, 207);
            this.btn_indieto2.Name = "btn_indieto2";
            this.btn_indieto2.Size = new System.Drawing.Size(15, 23);
            this.btn_indieto2.TabIndex = 10;
            this.btn_indieto2.Text = "<";
            this.btn_indieto2.UseVisualStyleBackColor = true;
            this.btn_indieto2.Click += new System.EventHandler(this.btn_indieto2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(212, 32);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 11;
            this.button3.Text = "button3";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(319, 61);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(79, 25);
            this.button4.TabIndex = 12;
            this.button4.Text = "button4";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btn_indieto2);
            this.Controls.Add(this.btn_avanti2);
            this.Controls.Add(this.btn_indietro1);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_avanti1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_avanti1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Button btn_indietro1;
        private System.Windows.Forms.Button btn_avanti2;
        private System.Windows.Forms.Button btn_indieto2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
    }
}

