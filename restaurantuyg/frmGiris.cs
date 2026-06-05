namespace restaurantuyg
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cPersoneller p = new cPersoneller();
            p.personelGetbyInformation(cbKullanici);
        }

        private void comboBox1_Enter(object sender, EventArgs e)
        {
            if (cbKullanici.Text == "Kullanýcý Adý")
            {
                cbKullanici.Text = ""; // Yazýyý temizle
                cbKullanici.ForeColor = Color.Black; // Yazý rengini siyah yap
            }

        }

        private void comboBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbKullanici.Text))
            {
                cbKullanici.Text = "Kullanýcý Adý"; // Varsayýlan yazýyý geri getir
                cbKullanici.ForeColor = Color.Gray; // Rengi tekrar gri yap
            }

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (txtSifre.Text == "Þifre")
            {
                txtSifre.Text = "";
                txtSifre.ForeColor = Color.Black;
                txtSifre.UseSystemPasswordChar = true; // Kullanýcý yazmaya baþladýðýnda gizle
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            cGenel gnl = new cGenel();
            cPersoneller p = new cPersoneller();
            if (cbKullanici.SelectedItem != null) 
            { 
                cPersoneller secilenPersonel=(cPersoneller)cbKullanici.SelectedItem;
                cGenel._personelId = secilenPersonel.PersonelId;
            }
           
            bool result = p.personelEntryControl(txtSifre.Text, cGenel._personelId);
            if (result)
            {
                cPersonelHareketleri ch=new cPersonelHareketleri();
                ch.PersonelId = cGenel._personelId;
                ch.Islem = "Giriþ Yaptý";
                ch.Tarih = DateTime.Now;
                ch.PersonelActionSave(ch);
                this.Hide();
                frmMenu menu = new frmMenu();
                menu.Show();
            }
            else 
            {
                MessageBox.Show("Þifreniz Yanlýþ?", "Uyarý!!", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

        }

        private void cbKullanici_SelectedIndexChanged(object sender, EventArgs e)
        {
            cPersoneller p = (cPersoneller)cbKullanici.SelectedItem;
            cGenel._personelId = p.PersonelId;
            cGenel._gorevId = p.PersonelGorevId;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Çýkmak Ýstediðinize Emin Misiniz?","Uyarý!!!",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
