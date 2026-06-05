namespace restaurantuyg
{
    partial class frmBill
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBill));
            gbIndirim = new GroupBox();
            chkIndirim = new CheckBox();
            groupBox2 = new GroupBox();
            txtIndirimTutarı = new TextBox();
            groupBox3 = new GroupBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            lblOdenecek = new Label();
            lblToplamTutar = new Label();
            lblKdv = new Label();
            lblIndirim = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox4 = new GroupBox();
            rbTicket = new RadioButton();
            rbKrediKartı = new RadioButton();
            rbNakit = new RadioButton();
            lvUrunler = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            btnCikis = new Button();
            btnGeriDon = new Button();
            btnHesapOzet = new Button();
            button2 = new Button();
            lblAdisyonId = new Label();
            printPreviewDialog1 = new PrintPreviewDialog();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            gbIndirim.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // gbIndirim
            // 
            gbIndirim.BackColor = Color.Transparent;
            gbIndirim.Controls.Add(chkIndirim);
            gbIndirim.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            gbIndirim.ForeColor = Color.FromArgb(140, 25, 20);
            gbIndirim.Location = new Point(538, 24);
            gbIndirim.Name = "gbIndirim";
            gbIndirim.Size = new Size(250, 125);
            gbIndirim.TabIndex = 0;
            gbIndirim.TabStop = false;
            gbIndirim.Text = "Özel İndirim";
            // 
            // chkIndirim
            // 
            chkIndirim.AutoSize = true;
            chkIndirim.Location = new Point(23, 52);
            chkIndirim.Name = "chkIndirim";
            chkIndirim.Size = new Size(171, 29);
            chkIndirim.TabIndex = 0;
            chkIndirim.Text = "İndirim Uygula";
            chkIndirim.UseVisualStyleBackColor = true;
            chkIndirim.CheckedChanged += chkIndirim_CheckedChanged;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(txtIndirimTutarı);
            groupBox2.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox2.ForeColor = Color.FromArgb(140, 25, 20);
            groupBox2.Location = new Point(538, 155);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(250, 125);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Özel Aktivite";
            // 
            // txtIndirimTutarı
            // 
            txtIndirimTutarı.Location = new Point(23, 51);
            txtIndirimTutarı.Name = "txtIndirimTutarı";
            txtIndirimTutarı.Size = new Size(198, 28);
            txtIndirimTutarı.TabIndex = 12;
            txtIndirimTutarı.TextChanged += txtIndirimTutarı_TextChanged;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(lblOdenecek);
            groupBox3.Controls.Add(lblToplamTutar);
            groupBox3.Controls.Add(lblKdv);
            groupBox3.Controls.Add(lblIndirim);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(label1);
            groupBox3.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox3.ForeColor = Color.FromArgb(140, 25, 20);
            groupBox3.Location = new Point(81, 286);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(293, 190);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ödeme Bilgileri";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(194, 131);
            label12.Name = "label12";
            label12.Size = new Size(34, 22);
            label12.TabIndex = 11;
            label12.Text = "TL";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(211, 95);
            label11.Name = "label11";
            label11.Size = new Size(34, 22);
            label11.TabIndex = 10;
            label11.Text = "TL";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(211, 69);
            label10.Name = "label10";
            label10.Size = new Size(34, 22);
            label10.TabIndex = 9;
            label10.Text = "TL";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(205, 40);
            label9.Name = "label9";
            label9.Size = new Size(34, 22);
            label9.TabIndex = 8;
            label9.Text = "TL";
            // 
            // lblOdenecek
            // 
            lblOdenecek.AutoSize = true;
            lblOdenecek.Location = new Point(124, 131);
            lblOdenecek.Name = "lblOdenecek";
            lblOdenecek.Size = new Size(21, 22);
            lblOdenecek.TabIndex = 7;
            lblOdenecek.Text = "0";
            // 
            // lblToplamTutar
            // 
            lblToplamTutar.AutoSize = true;
            lblToplamTutar.Location = new Point(120, 99);
            lblToplamTutar.Name = "lblToplamTutar";
            lblToplamTutar.Size = new Size(21, 22);
            lblToplamTutar.TabIndex = 6;
            lblToplamTutar.Text = "0";
            // 
            // lblKdv
            // 
            lblKdv.AutoSize = true;
            lblKdv.Location = new Point(120, 69);
            lblKdv.Name = "lblKdv";
            lblKdv.Size = new Size(21, 22);
            lblKdv.TabIndex = 5;
            lblKdv.Text = "0";
            // 
            // lblIndirim
            // 
            lblIndirim.AutoSize = true;
            lblIndirim.Location = new Point(120, 47);
            lblIndirim.Name = "lblIndirim";
            lblIndirim.Size = new Size(21, 22);
            lblIndirim.TabIndex = 4;
            lblIndirim.Text = "0";
            lblIndirim.TextChanged += lblIndirim_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 131);
            label4.Name = "label4";
            label4.Size = new Size(113, 22);
            label4.TabIndex = 3;
            label4.Text = "Ara Toplam";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 95);
            label3.Name = "label3";
            label3.Size = new Size(54, 22);
            label3.TabIndex = 2;
            label3.Text = "Fiyat";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 69);
            label2.Name = "label2";
            label2.Size = new Size(50, 22);
            label2.TabIndex = 1;
            label2.Text = "KDV";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 40);
            label1.Name = "label1";
            label1.Size = new Size(69, 22);
            label1.TabIndex = 0;
            label1.Text = "İndirim";
            // 
            // groupBox4
            // 
            groupBox4.BackColor = Color.Transparent;
            groupBox4.Controls.Add(rbTicket);
            groupBox4.Controls.Add(rbKrediKartı);
            groupBox4.Controls.Add(rbNakit);
            groupBox4.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox4.ForeColor = Color.FromArgb(140, 25, 20);
            groupBox4.Location = new Point(431, 286);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(258, 153);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "Ödeme Türü";
            // 
            // rbTicket
            // 
            rbTicket.AutoSize = true;
            rbTicket.Location = new Point(34, 95);
            rbTicket.Name = "rbTicket";
            rbTicket.Size = new Size(86, 26);
            rbTicket.TabIndex = 2;
            rbTicket.TabStop = true;
            rbTicket.Text = "Ticket";
            rbTicket.UseVisualStyleBackColor = true;
            // 
            // rbKrediKartı
            // 
            rbKrediKartı.AutoSize = true;
            rbKrediKartı.Location = new Point(34, 65);
            rbKrediKartı.Name = "rbKrediKartı";
            rbKrediKartı.Size = new Size(126, 26);
            rbKrediKartı.TabIndex = 1;
            rbKrediKartı.TabStop = true;
            rbKrediKartı.Text = "Kredi Kartı";
            rbKrediKartı.UseVisualStyleBackColor = true;
            // 
            // rbNakit
            // 
            rbNakit.AutoSize = true;
            rbNakit.Location = new Point(34, 26);
            rbNakit.Name = "rbNakit";
            rbNakit.Size = new Size(77, 26);
            rbNakit.TabIndex = 0;
            rbNakit.TabStop = true;
            rbNakit.Text = "Nakit";
            rbNakit.UseVisualStyleBackColor = true;
            // 
            // lvUrunler
            // 
            lvUrunler.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            lvUrunler.FullRowSelect = true;
            lvUrunler.GridLines = true;
            lvUrunler.Location = new Point(54, 52);
            lvUrunler.Name = "lvUrunler";
            lvUrunler.Size = new Size(313, 205);
            lvUrunler.TabIndex = 1;
            lvUrunler.UseCompatibleStateImageBehavior = false;
            lvUrunler.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Urun Adı";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Adet";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "UrunId";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Fiyat";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "SatisId";
            // 
            // btnCikis
            // 
            btnCikis.BackgroundImage = (Image)resources.GetObject("btnCikis.BackgroundImage");
            btnCikis.BackgroundImageLayout = ImageLayout.Stretch;
            btnCikis.Location = new Point(12, 467);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(49, 41);
            btnCikis.TabIndex = 13;
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click_1;
            // 
            // btnGeriDon
            // 
            btnGeriDon.BackgroundImage = (Image)resources.GetObject("btnGeriDon.BackgroundImage");
            btnGeriDon.BackgroundImageLayout = ImageLayout.Stretch;
            btnGeriDon.Location = new Point(67, 467);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(49, 41);
            btnGeriDon.TabIndex = 14;
            btnGeriDon.UseVisualStyleBackColor = true;
            btnGeriDon.Click += btnGeriDon_Click_1;
            // 
            // btnHesapOzet
            // 
            btnHesapOzet.ForeColor = Color.FromArgb(140, 25, 20);
            btnHesapOzet.Location = new Point(747, 307);
            btnHesapOzet.Name = "btnHesapOzet";
            btnHesapOzet.Size = new Size(115, 60);
            btnHesapOzet.TabIndex = 0;
            btnHesapOzet.Text = "HESAP ÖZETİ";
            btnHesapOzet.UseVisualStyleBackColor = true;
            btnHesapOzet.Click += btnHesapOzet_Click;
            // 
            // button2
            // 
            button2.ForeColor = Color.FromArgb(140, 25, 20);
            button2.Location = new Point(747, 385);
            button2.Name = "button2";
            button2.Size = new Size(115, 54);
            button2.TabIndex = 1;
            button2.Text = "HESABI KAPAT";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // lblAdisyonId
            // 
            lblAdisyonId.AutoSize = true;
            lblAdisyonId.Location = new Point(243, 9);
            lblAdisyonId.Name = "lblAdisyonId";
            lblAdisyonId.Size = new Size(22, 20);
            lblAdisyonId.TabIndex = 15;
            lblAdisyonId.Text = "Id";
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // frmBill
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(915, 507);
            Controls.Add(lblAdisyonId);
            Controls.Add(btnHesapOzet);
            Controls.Add(button2);
            Controls.Add(btnCikis);
            Controls.Add(btnGeriDon);
            Controls.Add(lvUrunler);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox4);
            Controls.Add(gbIndirim);
            Name = "frmBill";
            Text = "frmBill";
            gbIndirim.ResumeLayout(false);
            gbIndirim.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbIndirim;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private CheckBox chkIndirim;
        private ListView lvUrunler;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private RadioButton rbTicket;
        private RadioButton rbKrediKartı;
        private RadioButton rbNakit;
        private Button btnCikis;
        private Button btnGeriDon;
        private Button btnHesapOzet;
        private Button button2;
        private Label lblAdisyonId;
        private TextBox txtIndirimTutarı;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label lblOdenecek;
        private Label lblToplamTutar;
        private Label lblKdv;
        private Label lblIndirim;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}