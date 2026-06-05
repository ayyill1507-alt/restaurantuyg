namespace restaurantuyg
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            panel3 = new Panel();
            button1 = new Button();
            btnGiris = new Button();
            linkLabel1 = new LinkLabel();
            checkBox1 = new CheckBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            txtSifre = new TextBox();
            cbKullanici = new ComboBox();
            label3 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            label1 = new Label();
            panel4 = new Panel();
            label4 = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(245, 242, 235);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(232, 95);
            panel1.Name = "panel1";
            panel1.Size = new Size(650, 400);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(245, 242, 235);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(btnGiris);
            panel3.Controls.Add(linkLabel1);
            panel3.Controls.Add(checkBox1);
            panel3.Controls.Add(pictureBox2);
            panel3.Controls.Add(pictureBox1);
            panel3.Controls.Add(txtSifre);
            panel3.Controls.Add(cbKullanici);
            panel3.Controls.Add(label3);
            panel3.Dock = DockStyle.Fill;
            panel3.ForeColor = Color.White;
            panel3.Location = new Point(280, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(370, 400);
            panel3.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(32, 330);
            button1.Name = "button1";
            button1.Size = new Size(99, 45);
            button1.TabIndex = 3;
            button1.Text = "ÇIKIŞ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.FromArgb(140, 25, 20);
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Font = new Font("Segoe UI", 12F);
            btnGiris.Location = new Point(159, 330);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(176, 45);
            btnGiris.TabIndex = 7;
            btnGiris.Text = "Sisteme Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.LinkColor = Color.FromArgb(64, 64, 64);
            linkLabel1.Location = new Point(202, 255);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(117, 20);
            linkLabel1.TabIndex = 6;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Şifremi Unuttum";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(32, 254);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(109, 24);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "Beni Hatırla";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(32, 206);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(31, 27);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(32, 143);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(31, 28);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // txtSifre
            // 
            txtSifre.ForeColor = SystemColors.GrayText;
            txtSifre.Location = new Point(69, 206);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(250, 27);
            txtSifre.TabIndex = 2;
            txtSifre.Text = "Şifre";
            txtSifre.Enter += textBox1_Enter;
            // 
            // cbKullanici
            // 
            cbKullanici.ForeColor = SystemColors.GrayText;
            cbKullanici.FormattingEnabled = true;
            cbKullanici.Location = new Point(69, 143);
            cbKullanici.Name = "cbKullanici";
            cbKullanici.Size = new Size(250, 28);
            cbKullanici.TabIndex = 1;
            cbKullanici.Text = "Kullanıcı Adı";
            cbKullanici.Enter += comboBox1_Enter;
            cbKullanici.Leave += comboBox1_Leave;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16F);
            label3.ForeColor = Color.FromArgb(60, 60, 60);
            label3.Location = new Point(69, 41);
            label3.Name = "label3";
            label3.Size = new Size(220, 37);
            label3.TabIndex = 0;
            label3.Text = "PERSONEL GİRİŞİ";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(140, 25, 20);
            panel2.BackgroundImageLayout = ImageLayout.Zoom;
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(280, 400);
            panel2.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(43, 196);
            label2.Name = "label2";
            label2.Size = new Size(208, 20);
            label2.TabIndex = 1;
            label2.Text = "\"Mantı ve Lezzetin Merkezine\"";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(32, 125);
            label1.Name = "label1";
            label1.Size = new Size(230, 46);
            label1.TabIndex = 0;
            label1.Text = "HOŞGELDİNİZ";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(140, 25, 20);
            panel4.Controls.Add(label4);
            panel4.Location = new Point(232, 12);
            panel4.Name = "panel4";
            panel4.Size = new Size(650, 91);
            panel4.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Edwardian Script ITC", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(199, 39);
            label4.Name = "label4";
            label4.Size = new Size(291, 52);
            label4.TabIndex = 3;
            label4.Text = "Kayseri Yemekleri";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1046, 653);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kayseri Yemekleri Otomasyonu";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Panel panel3;
        private Label label3;
        private TextBox txtSifre;
        private ComboBox cbKullanici;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button btnGiris;
        private LinkLabel linkLabel1;
        private CheckBox checkBox1;
        private Panel panel4;
        private Button button1;
        private Label label4;
    }
}
