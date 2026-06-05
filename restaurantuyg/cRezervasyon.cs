using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace restaurantuyg
{
    internal class cRezervasyon
    {
        #region Fields
        private int _ID;
        private int _TableId;
        private int _ClientId;
        private DateTime _Date;
        private int _CleintCount; // Görseldeki yazım şekli korunmuştur
        private string _Description;
        private int _AdditionId;
        #endregion

        #region Properties
        public int ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        public int TableId
        {
            get { return _TableId; }
            set { _TableId = value; }
        }

        public int ClientId
        {
            get { return _ClientId; }
            set { _ClientId = value; }
        }

        public DateTime Date
        {
            get { return _Date; }
            set { _Date = value; }
        }

        public int CleintCount
        {
            get { return _CleintCount; }
            set { _CleintCount = value; }
        }

        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }
        public int AdditionId
        {
            get { return _AdditionId; }
            set { _AdditionId = value; }
        }
        #endregion
        cGenel gnl = new cGenel();
        public int getByClientIdFromRezervasyon(int tableId)
        {
            int clientId = 0;

            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Select top 1 MUSTERIID from Rezervasyonlar where MASAID=@masaid order by MUSTERIID Desc", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("@masaid", SqlDbType.Int).Value = tableId;

                // HATA DÜZELTMESİ: ExecuteNonQuery yerine ExecuteScalar kullanıyoruz.
                // ExecuteScalar, sorgunun döndürdüğü ilk satırın ilk sütununu (yani MUSTERIID'yi) getirir.
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    clientId = Convert.ToInt32(result);
                }
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
                // Hatanın ne olduğunu debug ederken görebilmeniz için buraya bir breakpoint koyabilirsiniz.
                throw;
            }
            finally
            {
                // Bağlantı açık kaldıysa güvenli bir şekilde kapatıyoruz
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                // Bellek temizliği
                cmd.Dispose();
                con.Dispose();
            }

            return clientId;
        }
        public bool rezervationclose(int adisyonID)
        {
            bool result = false;

            SqlConnection con = new SqlConnection(gnl.conString);

            SqlCommand cmd = new SqlCommand("Update Rezervasyonlar set durum = 0 where ADISYONID=@adisyonId", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("adisyonId", SqlDbType.Int).Value = adisyonID;
                result = Convert.ToBoolean(cmd.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
                throw;
            }
            finally
            {
                con.Dispose();
                con.Close();
            }

            return result;
        }
    }
}


