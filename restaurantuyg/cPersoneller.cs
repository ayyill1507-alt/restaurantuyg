using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
namespace restaurantuyg
{
    class cPersoneller
    {
        cGenel gnl = new cGenel();
        #region Fields
        private int _PersonelId;
        private int _PersonelGorevId;
        private string _PersonelAd = "";
        private string _PersonelSoyad = "";
        private string _PersonelParola;
        private string _PersonelKullaniciAdi = "";
        private bool PersonelDurum;
        #endregion
        #region Properties
        public int PersonelId
        {
            get { return _PersonelId; }
            set { _PersonelId = value; }
        }

        public int PersonelGorevId
        {
            get { return _PersonelGorevId; }
            set { _PersonelGorevId = value; }
        }
        public string PersonelAd
        {
            get { return _PersonelAd; }
            set { _PersonelAd = value; }
        }
        public string PersonelSoyad
        {
            get { return _PersonelSoyad; }
            set { _PersonelSoyad = value; }
        }
        public string PersonelParola
        {
            get { return _PersonelParola; }
            set { _PersonelParola = value; }
        }
        public string PersonelKullaniciAdi
        {
            get { return _PersonelKullaniciAdi; }
            set { _PersonelKullaniciAdi = value; }
        }
        public bool PersonelDurum1
        {
            get { return PersonelDurum; }
            set { PersonelDurum = value; }
        }
        #endregion

        public bool personelEntryControl(string password, int UserId) 
        {
            bool result = false;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Select*from Personeller where ID=@Id and PAROLA=@password", con);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = UserId;
            cmd.Parameters.Add("@password", SqlDbType.VarChar).Value = password;

            try 
            {
                if (con.State == ConnectionState.Closed) 
                { 
                    con.Open();
                }
               result=Convert.ToBoolean(cmd.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                string hata=ex.Message;
               
            }
            return result;
        }
        public void personelGetbyInformation(ComboBox cb)
        { 
            cb.Items.Clear();
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Select*from Personeller", con);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            { 
                cPersoneller p=new cPersoneller();
                p.PersonelId = Convert.ToInt32(dr["ID"]);
                p.PersonelGorevId = Convert.ToInt32(dr["GOREVID"]);
                p.PersonelAd = Convert.ToString(dr["AD"]);
                p.PersonelSoyad = Convert.ToString(dr["SOYAD"]);
               
                p.PersonelDurum = dr["Durum"] != DBNull.Value ? Convert.ToBoolean(dr["DURUM"]) : false;
                cb.Items.Add(p);


            }
            dr.Close();
            con.Close();


        }
        public override string ToString()
        {
            return PersonelAd+" "+ PersonelSoyad;
        }
       
    }
}
