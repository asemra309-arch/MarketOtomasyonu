using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading;

namespace MarketOtomasyonu
{
    public partial class Baglan : Form
    {
        private string connectionString;
        public Baglan()
        {
            InitializeComponent();

            connectionString = ConfigurationManager.ConnectionStrings["MarketConnString"].ConnectionString;
        }

        private void btn_connection_Click(object sender, EventArgs e)
        {
            try
            {
                
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    if (connection.State == ConnectionState.Open)
                    {
                        MessageBox.Show("Bağlantı Başarılı! 1 saniye sonra Ana Menüye yönlendirileceksiniz.",
                                        "Sistem Mesajı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
               
                Thread.Sleep(1000);
                
                AnaMenu menu = new AnaMenu(); 
                this.Hide(); 
                menu.ShowDialog(); 
                this.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı Hatası: " + ex.Message);
            }
        }
    }
}
