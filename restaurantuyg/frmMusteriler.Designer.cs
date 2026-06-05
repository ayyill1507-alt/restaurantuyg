namespace restaurantuyg
{
    partial class frmMusteriAra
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMusteriAra));
            label1 = new Label();
            textBox1 = new TextBox();
            txtSoyad = new TextBox();
            label2 = new Label();
            txtTelefon = new TextBox();
            label3 = new Label();
            textBox4 = new TextBox();
            txtAdisyonId = new Label();
            textBox5 = new TextBox();
            txtAdres = new Label();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 69);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 0;
            label1.Text = "Müşteri Adı";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 162);
            textBox1.Location = new Point(12, 108);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 34);
            textBox1.TabIndex = 1;
            // 
            // txtSoyad
            // 
            txtSoyad.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 162);
            txtSoyad.Location = new Point(157, 108);
            txtSoyad.Multiline = true;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(125, 34);
            txtSoyad.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(174, 69);
            label2.Name = "label2";
            label2.Size = new Size(107, 20);
            label2.TabIndex = 2;
            label2.Text = "Müşteri Soyadı";
            // 
            // txtTelefon
            // 
            txtTelefon.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 162);
            txtTelefon.Location = new Point(302, 108);
            txtTelefon.Multiline = true;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(125, 34);
            txtTelefon.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(319, 69);
            label3.Name = "label3";
            label3.Size = new Size(111, 20);
            label3.TabIndex = 4;
            label3.Text = "Müşteri Telefon";
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 162);
            textBox4.Location = new Point(450, 108);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 34);
            textBox4.TabIndex = 7;
            // 
            // txtAdisyonId
            // 
            txtAdisyonId.AutoSize = true;
            txtAdisyonId.Location = new Point(467, 69);
            txtAdisyonId.Name = "txtAdisyonId";
            txtAdisyonId.Size = new Size(79, 20);
            txtAdisyonId.TabIndex = 6;
            txtAdisyonId.Text = "Adisyon Id";
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 162);
            textBox5.Location = new Point(599, 108);
            textBox5.Multiline = true;
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(143, 108);
            textBox5.TabIndex = 9;
            // 
            // txtAdres
            // 
            txtAdres.AutoSize = true;
            txtAdres.Location = new Point(637, 69);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(47, 20);
            txtAdres.TabIndex = 8;
            txtAdres.Text = "Adres";
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(12, 148);
            listView1.Name = "listView1";
            listView1.Size = new Size(563, 218);
            listView1.TabIndex = 10;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "MusterNo";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Müşteri Adı";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "MüşteriSoyadı";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Müşteri Telefon";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Adres";
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "E-Mail";
            // 
            // frmMusteriAra
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1126, 510);
            Controls.Add(listView1);
            Controls.Add(textBox5);
            Controls.Add(txtAdres);
            Controls.Add(textBox4);
            Controls.Add(txtAdisyonId);
            Controls.Add(txtTelefon);
            Controls.Add(label3);
            Controls.Add(txtSoyad);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "frmMusteriAra";
            Text = "Müşteri Ara";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private TextBox txtSoyad;
        private Label label2;
        private TextBox txtTelefon;
        private Label label3;
        private TextBox textBox4;
        private Label txtAdisyonId;
        private TextBox textBox5;
        private Label txtAdres;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
    }
}