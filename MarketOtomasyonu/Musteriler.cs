using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace MarketOtomasyonu
{
    public partial class Musteriler : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["MarketConnString"].ConnectionString;
        public Musteriler()
        {
            InitializeComponent();
        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    
                    using (SqlCommand cmd = new SqlCommand("sp_Musteri_Listele", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);

                        connection.Open();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                        dataGridView1.Columns[0].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Musteri_Ekle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        
                        cmd.Parameters.AddWithValue("@Ad", txt_ad.Text);
                        cmd.Parameters.AddWithValue("@Soyad", txt_soyad.Text);
                        cmd.Parameters.AddWithValue("@Telefon", masked_tel.Text);
                        
                        decimal bakiye = string.IsNullOrEmpty(txt_bakiye.Text) ? 0 : decimal.Parse(txt_bakiye.Text);
                        cmd.Parameters.AddWithValue("@Bakiye", bakiye);

                        

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Kayıt başarıyla eklendi!");

                        btn_listele_Click(sender, e);

                        txt_ad.Clear();
                        txt_bakiye.Clear();
                        txt_soyad.Clear();
                        masked_tel.Clear();
                        

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_Musteri_Guncelle", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            
                            int selected_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

                            cmd.Parameters.AddWithValue("@MusteriID", selected_ID);
                            cmd.Parameters.AddWithValue("@Ad", txt_ad.Text);
                            cmd.Parameters.AddWithValue("@Soyad", txt_soyad.Text);
                            cmd.Parameters.AddWithValue("@Telefon", masked_tel.Text);
                            decimal bakiye = string.IsNullOrEmpty(txt_bakiye.Text) ? 0 : decimal.Parse(txt_bakiye.Text);
                            cmd.Parameters.AddWithValue("@Bakiye", bakiye);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Kayıt başarıyla güncellendi.");
                            


                            txt_ad.Clear();
                            txt_soyad.Clear();
                            masked_tel.Clear();
                            txt_bakiye.Clear();
                            
                            btn_listele_Click(sender, e);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Önce listeden güncellenecek kişiyi seçin.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme işlemi esnasında hata oluştu: " + ex.Message);
            }
        }

        private void btn_guncellebaslat_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
          
                txt_ad.Text = selectedRow.Cells[1].Value.ToString();
                txt_soyad.Text = selectedRow.Cells[2].Value.ToString();
                masked_tel.Text = selectedRow.Cells[3].Value.ToString();
                txt_bakiye.Text = selectedRow.Cells[4].Value.ToString();

                MessageBox.Show("Bilgiler çekildi. Düzenleyip GÜNCELLE butonuna basın.");
            }
            else
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz");
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bu müşteriyi silmek istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_Musteri_Sil", connection))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;

                                
                                int selectedRowID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                                cmd.Parameters.AddWithValue("@MusteriID", selectedRowID);

                                connection.Open();
                                cmd.ExecuteNonQuery();

                                MessageBox.Show("Müşteri başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                       
                                btn_listele_Click(sender, e);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                     
                        if (ex.Message.Contains("REFERENCE constraint"))
                        {
                            MessageBox.Show("BU MÜŞTERİ SİLİNEMEZ!\n\nSebebi: Bu müşteriye daha önce satış yapılmış.\nSatış geçmişini bozmamak için sistem silmeye izin vermiyor.\n\nİlla silmek istiyorsanız, önce Satışlar sayfasından bu müşteriye ait kayıtları silmelisiniz.", "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            
                            MessageBox.Show("Silme işlemi esnasında bir sorun oluştu: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek satırı seçin.");
            }
        }

        private void btn_geri_Click(object sender, EventArgs e)
        {
            AnaMenu anamenu = new AnaMenu();
            this.Hide();
            anamenu.ShowDialog();
            this.Close();
        }

        private void txt_bakiye_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != ','))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf(',') > -1))
            {
                e.Handled = true;
            }
        }

        private void Musteriler_Load(object sender, EventArgs e)
        {

        }
    }
}
