namespace restaurantuyg
{
    partial class frmSiparis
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSiparis));
            lblMasaNo = new Label();
            groupBox1 = new GroupBox();
            btnKahvaltı1 = new Button();
            btnIzgara4 = new Button();
            btnCorba2 = new Button();
            btnFastFood5 = new Button();
            btnSalata6 = new Button();
            btnTatlilar7 = new Button();
            btnIcecekler8 = new Button();
            btnAnaYemek3 = new Button();
            groupBox2 = new GroupBox();
            lvMenu = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            lvSiparisler = new ListView();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            columnHeader8 = new ColumnHeader();
            columnHeader9 = new ColumnHeader();
            label1 = new Label();
            txtara = new TextBox();
            sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            btn5 = new Button();
            btn8 = new Button();
            btn6 = new Button();
            btn7 = new Button();
            btn9 = new Button();
            btn4 = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            txtAdet = new TextBox();
            btnTemizle = new Button();
            btn0 = new Button();
            btnCikis = new Button();
            btnGeriDon = new Button();
            btnSiparis = new Button();
            button2 = new Button();
            btnOdeme = new Button();
            groupBox3 = new GroupBox();
            lvYeniEklenenler = new ListView();
            columnHeader10 = new ColumnHeader();
            columnHeader11 = new ColumnHeader();
            columnHeader14 = new ColumnHeader();
            columnHeader15 = new ColumnHeader();
            columnHeader16 = new ColumnHeader();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // lblMasaNo
            // 
            lblMasaNo.AutoSize = true;
            lblMasaNo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblMasaNo.Location = new Point(80, 57);
            lblMasaNo.Name = "lblMasaNo";
            lblMasaNo.Size = new Size(87, 25);
            lblMasaNo.TabIndex = 0;
            lblMasaNo.Text = "MASA1";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(140, 25, 20);
            groupBox1.Controls.Add(btnKahvaltı1);
            groupBox1.Controls.Add(btnIzgara4);
            groupBox1.Controls.Add(btnCorba2);
            groupBox1.Controls.Add(btnFastFood5);
            groupBox1.Controls.Add(btnSalata6);
            groupBox1.Controls.Add(btnTatlilar7);
            groupBox1.Controls.Add(btnIcecekler8);
            groupBox1.Controls.Add(btnAnaYemek3);
            groupBox1.Location = new Point(12, 95);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(248, 343);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "MENÜ";
            // 
            // btnKahvaltı1
            // 
            btnKahvaltı1.BackgroundImage = (Image)resources.GetObject("btnKahvaltı1.BackgroundImage");
            btnKahvaltı1.BackgroundImageLayout = ImageLayout.Stretch;
            btnKahvaltı1.Location = new Point(118, 262);
            btnKahvaltı1.Name = "btnKahvaltı1";
            btnKahvaltı1.Size = new Size(124, 75);
            btnKahvaltı1.TabIndex = 7;
            btnKahvaltı1.UseVisualStyleBackColor = true;
            btnKahvaltı1.Click += btnKahvaltı1_Click;
            // 
            // btnIzgara4
            // 
            btnIzgara4.BackgroundImage = (Image)resources.GetObject("btnIzgara4.BackgroundImage");
            btnIzgara4.BackgroundImageLayout = ImageLayout.Stretch;
            btnIzgara4.Location = new Point(3, 262);
            btnIzgara4.Name = "btnIzgara4";
            btnIzgara4.Size = new Size(109, 75);
            btnIzgara4.TabIndex = 6;
            btnIzgara4.UseVisualStyleBackColor = true;
            btnIzgara4.Click += btnIzgara4_Click;
            // 
            // btnCorba2
            // 
            btnCorba2.BackgroundImage = (Image)resources.GetObject("btnCorba2.BackgroundImage");
            btnCorba2.BackgroundImageLayout = ImageLayout.Stretch;
            btnCorba2.Location = new Point(118, 187);
            btnCorba2.Name = "btnCorba2";
            btnCorba2.Size = new Size(124, 70);
            btnCorba2.TabIndex = 5;
            btnCorba2.UseVisualStyleBackColor = true;
            btnCorba2.Click += btnCorba2_Click;
            // 
            // btnFastFood5
            // 
            btnFastFood5.BackgroundImage = (Image)resources.GetObject("btnFastFood5.BackgroundImage");
            btnFastFood5.BackgroundImageLayout = ImageLayout.Stretch;
            btnFastFood5.Location = new Point(3, 186);
            btnFastFood5.Name = "btnFastFood5";
            btnFastFood5.Size = new Size(109, 71);
            btnFastFood5.TabIndex = 4;
            btnFastFood5.UseVisualStyleBackColor = true;
            btnFastFood5.Click += btnFastFood5_Click;
            // 
            // btnSalata6
            // 
            btnSalata6.BackgroundImage = (Image)resources.GetObject("btnSalata6.BackgroundImage");
            btnSalata6.BackgroundImageLayout = ImageLayout.Stretch;
            btnSalata6.Location = new Point(118, 110);
            btnSalata6.Name = "btnSalata6";
            btnSalata6.Size = new Size(124, 71);
            btnSalata6.TabIndex = 3;
            btnSalata6.UseVisualStyleBackColor = true;
            btnSalata6.Click += btnSalata6_Click;
            // 
            // btnTatlilar7
            // 
            btnTatlilar7.BackgroundImage = (Image)resources.GetObject("btnTatlilar7.BackgroundImage");
            btnTatlilar7.BackgroundImageLayout = ImageLayout.Stretch;
            btnTatlilar7.Location = new Point(3, 110);
            btnTatlilar7.Name = "btnTatlilar7";
            btnTatlilar7.Size = new Size(109, 70);
            btnTatlilar7.TabIndex = 2;
            btnTatlilar7.UseVisualStyleBackColor = true;
            btnTatlilar7.Click += btnTatlilar7_Click;
            // 
            // btnIcecekler8
            // 
            btnIcecekler8.BackgroundImage = (Image)resources.GetObject("btnIcecekler8.BackgroundImage");
            btnIcecekler8.BackgroundImageLayout = ImageLayout.Stretch;
            btnIcecekler8.Location = new Point(118, 26);
            btnIcecekler8.Name = "btnIcecekler8";
            btnIcecekler8.Size = new Size(124, 78);
            btnIcecekler8.TabIndex = 1;
            btnIcecekler8.UseVisualStyleBackColor = true;
            btnIcecekler8.Click += btnIcecekler8_Click;
            // 
            // btnAnaYemek3
            // 
            btnAnaYemek3.BackgroundImage = (Image)resources.GetObject("btnAnaYemek3.BackgroundImage");
            btnAnaYemek3.BackgroundImageLayout = ImageLayout.Stretch;
            btnAnaYemek3.Location = new Point(3, 26);
            btnAnaYemek3.Name = "btnAnaYemek3";
            btnAnaYemek3.Size = new Size(109, 78);
            btnAnaYemek3.TabIndex = 0;
            btnAnaYemek3.UseVisualStyleBackColor = true;
            btnAnaYemek3.Click += btnAnaYemek3_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(140, 25, 20);
            groupBox2.Controls.Add(lvMenu);
            groupBox2.Location = new Point(288, 63);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(452, 298);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Menü";
            // 
            // lvMenu
            // 
            lvMenu.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            lvMenu.FullRowSelect = true;
            lvMenu.Location = new Point(20, 23);
            lvMenu.Name = "lvMenu";
            lvMenu.Size = new Size(426, 266);
            lvMenu.TabIndex = 0;
            lvMenu.UseCompatibleStateImageBehavior = false;
            lvMenu.View = View.Details;
            lvMenu.SelectedIndexChanged += lvMenu_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Ürün Adı";
            columnHeader1.Width = 120;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Ürün Fiyatı";
            columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Urun No";
            // 
            // lvSiparisler
            // 
            lvSiparisler.Columns.AddRange(new ColumnHeader[] { columnHeader4, columnHeader5, columnHeader7, columnHeader6, columnHeader8, columnHeader9 });
            lvSiparisler.FullRowSelect = true;
            lvSiparisler.Location = new Point(20, 14);
            lvSiparisler.Name = "lvSiparisler";
            lvSiparisler.Size = new Size(426, 236);
            lvSiparisler.TabIndex = 9;
            lvSiparisler.UseCompatibleStateImageBehavior = false;
            lvSiparisler.View = View.Details;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Ürün Adı";
            columnHeader4.Width = 120;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Ürün Adet";
            columnHeader5.Width = 100;
            // 
            // columnHeader6
            // 
            columnHeader6.DisplayIndex = 2;
            columnHeader6.Text = "Ürün Fiyat";
            columnHeader6.Width = 100;
            // 
            // columnHeader7
            // 
            columnHeader7.DisplayIndex = 3;
            columnHeader7.Text = "UrunId";
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "SatisId";
            // 
            // columnHeader9
            // 
            columnHeader9.Text = "SilinenId";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(247, 22);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 10;
            label1.Text = "Urun No";
            // 
            // txtara
            // 
            txtara.Location = new Point(359, 23);
            txtara.Name = "txtara";
            txtara.Size = new Size(125, 27);
            txtara.TabIndex = 11;
            // 
            // btn5
            // 
            btn5.Location = new Point(854, 169);
            btn5.Name = "btn5";
            btn5.Size = new Size(82, 68);
            btn5.TabIndex = 12;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            // 
            // btn8
            // 
            btn8.Location = new Point(854, 243);
            btn8.Name = "btn8";
            btn8.Size = new Size(82, 67);
            btn8.TabIndex = 13;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            // 
            // btn6
            // 
            btn6.Location = new Point(942, 169);
            btn6.Name = "btn6";
            btn6.Size = new Size(75, 68);
            btn6.TabIndex = 14;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            // 
            // btn7
            // 
            btn7.Location = new Point(765, 243);
            btn7.Name = "btn7";
            btn7.Size = new Size(83, 67);
            btn7.TabIndex = 15;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            // 
            // btn9
            // 
            btn9.Location = new Point(942, 243);
            btn9.Name = "btn9";
            btn9.Size = new Size(75, 67);
            btn9.TabIndex = 16;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            // 
            // btn4
            // 
            btn4.Location = new Point(765, 169);
            btn4.Name = "btn4";
            btn4.Size = new Size(83, 68);
            btn4.TabIndex = 17;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            // 
            // btn1
            // 
            btn1.Location = new Point(765, 95);
            btn1.Name = "btn1";
            btn1.Size = new Size(83, 68);
            btn1.TabIndex = 18;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            btn2.Location = new Point(854, 95);
            btn2.Name = "btn2";
            btn2.Size = new Size(82, 68);
            btn2.TabIndex = 19;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            // 
            // btn3
            // 
            btn3.Location = new Point(942, 95);
            btn3.Name = "btn3";
            btn3.Size = new Size(75, 68);
            btn3.TabIndex = 20;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            // 
            // txtAdet
            // 
            txtAdet.Location = new Point(765, 42);
            txtAdet.Name = "txtAdet";
            txtAdet.Size = new Size(252, 27);
            txtAdet.TabIndex = 21;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(765, 316);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(171, 64);
            btnTemizle.TabIndex = 22;
            btnTemizle.Text = "C";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btn0
            // 
            btn0.Location = new Point(942, 316);
            btn0.Name = "btn0";
            btn0.Size = new Size(75, 64);
            btn0.TabIndex = 23;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            // 
            // btnCikis
            // 
            btnCikis.BackgroundImage = (Image)resources.GetObject("btnCikis.BackgroundImage");
            btnCikis.BackgroundImageLayout = ImageLayout.Stretch;
            btnCikis.Location = new Point(12, 582);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(53, 41);
            btnCikis.TabIndex = 24;
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click;
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackgroundImage = (Image)resources.GetObject("btnGeriDon.BackgroundImage");
            btnGeriDon.BackgroundImageLayout = ImageLayout.Stretch;
            btnGeriDon.Location = new Point(71, 582);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(53, 41);
            btnGeriDon.TabIndex = 25;
            btnGeriDon.UseVisualStyleBackColor = true;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // btnSiparis
            // 
            btnSiparis.Location = new Point(889, 425);
            btnSiparis.Name = "btnSiparis";
            btnSiparis.Size = new Size(113, 53);
            btnSiparis.TabIndex = 26;
            btnSiparis.Text = "Sipariş Ver";
            btnSiparis.UseVisualStyleBackColor = true;
            btnSiparis.Click += btnSiparis_Click;
            // 
            // button2
            // 
            button2.Location = new Point(824, 498);
            button2.Name = "button2";
            button2.Size = new Size(120, 56);
            button2.TabIndex = 27;
            button2.Text = "İptal";
            button2.UseVisualStyleBackColor = true;
            // 
            // btnOdeme
            // 
            btnOdeme.Location = new Point(765, 425);
            btnOdeme.Name = "btnOdeme";
            btnOdeme.Size = new Size(115, 53);
            btnOdeme.TabIndex = 28;
            btnOdeme.Text = "Ödeme Yap";
            btnOdeme.UseVisualStyleBackColor = true;
            btnOdeme.Click += btnOdeme_Click;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.FromArgb(140, 25, 20);
            groupBox3.Controls.Add(lvSiparisler);
            groupBox3.Location = new Point(288, 367);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(452, 256);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Siparisler";
            // 
            // lvYeniEklenenler
            // 
            lvYeniEklenenler.Columns.AddRange(new ColumnHeader[] { columnHeader10, columnHeader11, columnHeader14, columnHeader15, columnHeader16 });
            lvYeniEklenenler.FullRowSelect = true;
            lvYeniEklenenler.Location = new Point(12, 455);
            lvYeniEklenenler.Name = "lvYeniEklenenler";
            lvYeniEklenenler.Size = new Size(242, 121);
            lvYeniEklenenler.TabIndex = 1;
            lvYeniEklenenler.UseCompatibleStateImageBehavior = false;
            lvYeniEklenenler.View = View.Details;
            // 
            // columnHeader10
            // 
            columnHeader10.Text = "AdisyonId";
            // 
            // columnHeader11
            // 
            columnHeader11.Text = "UrunId";
            // 
            // columnHeader14
            // 
            columnHeader14.Text = "Adet";
            // 
            // columnHeader15
            // 
            columnHeader15.Text = "MasaId";
            // 
            // columnHeader16
            // 
            columnHeader16.Text = "silinenId";
            // 
            // frmSiparis
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1146, 635);
            Controls.Add(lvYeniEklenenler);
            Controls.Add(groupBox3);
            Controls.Add(btnOdeme);
            Controls.Add(button2);
            Controls.Add(btnSiparis);
            Controls.Add(btnCikis);
            Controls.Add(btnGeriDon);
            Controls.Add(btn0);
            Controls.Add(btnTemizle);
            Controls.Add(txtAdet);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btn4);
            Controls.Add(btn9);
            Controls.Add(btn7);
            Controls.Add(btn6);
            Controls.Add(btn8);
            Controls.Add(btn5);
            Controls.Add(txtara);
            Controls.Add(label1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblMasaNo);
            Name = "frmSiparis";
            Text = "frmSiparis";
            Load += frmSiparis_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMasaNo;
        private GroupBox groupBox1;
        private Button btnKahvaltı1;
        private Button btnIzgara4;
        private Button btnCorba2;
        private Button btnFastFood5;
        private Button btnSalata6;
        private Button btnTatlilar7;
        private Button btnIcecekler8;
        private Button btnAnaYemek3;
        private GroupBox groupBox2;
        private ListView lvMenu;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ListView lvSiparisler;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
        private ColumnHeader columnHeader9;
        private Label label1;
        private TextBox txtara;
        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
        private Button btn5;
        private Button btn8;
        private Button btn6;
        private Button btn7;
        private Button btn9;
        private Button btn4;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private TextBox txtAdet;
        private Button btnTemizle;
        private Button btn0;
        private Button btnCikis;
        private Button btnGeriDon;
        private Button btnSiparis;
        private Button button2;
        private Button btnOdeme;
        private GroupBox groupBox3;
        private ListView lvYeniEklenenler;
        private ColumnHeader columnHeader10;
        private ColumnHeader columnHeader11;
        private ColumnHeader columnHeader14;
        private ColumnHeader columnHeader15;
        private ColumnHeader columnHeader16;
    }
}