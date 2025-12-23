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
    public partial class Personel : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["MarketConnString"].ConnectionString;
        public Personel()
        {
            InitializeComponent();
        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Personel_Listele", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);

                        connection.Open();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                        dataGridView1.Columns[0].Visible = false;

                        if (dataGridView1.Columns["KullaniciAdi"] != null)
                        {
                            dataGridView1.Columns["KullaniciAdi"].HeaderText = "Kullanıcı Adı";
                        }

                        
                        if (dataGridView1.Columns["Sifre"] != null)
                        {
                            dataGridView1.Columns["Sifre"].HeaderText = "Şifre";
                        }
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
                    using (SqlCommand cmd = new SqlCommand("sp_Personel_Ekle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Ad", txt_ad.Text);
                        cmd.Parameters.AddWithValue("@Soyad", txt_soyad.Text);
                        cmd.Parameters.AddWithValue("@KullaniciAdi", txt_kullanici.Text);
                        cmd.Parameters.AddWithValue("@Sifre", txt_sifre.Text);
                        cmd.Parameters.AddWithValue("@Yetki", combo_yetki.Text);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Personel başarıyla eklendi!");


                        txt_ad.Clear();
                        txt_soyad.Clear();
                        txt_kullanici.Clear();
                        txt_sifre.Clear();
                        combo_yetki.SelectedIndex = -1;

                        btn_listele_Click(sender, e);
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
                        using (SqlCommand cmd = new SqlCommand("sp_Personel_Guncelle", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                           
                            int selected_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

                            cmd.Parameters.AddWithValue("@PersonelID", selected_ID);
                            cmd.Parameters.AddWithValue("@Ad", txt_ad.Text);
                            cmd.Parameters.AddWithValue("@Soyad", txt_soyad.Text);
                            cmd.Parameters.AddWithValue("@KullaniciAdi", txt_kullanici.Text);
                            cmd.Parameters.AddWithValue("@Sifre", txt_sifre.Text);
                            cmd.Parameters.AddWithValue("@Yetki", combo_yetki.Text);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Personel güncellendi.");

                            txt_ad.Clear();
                            txt_soyad.Clear();
                            txt_kullanici.Clear();
                            txt_sifre.Clear();
                            combo_yetki.SelectedIndex = -1;

                            btn_listele_Click(sender, e);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Önce listeden güncellenecek personeli seçin.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_guncellebaslat_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

               
                txt_ad.Text = selectedRow.Cells[1].Value.ToString();
                txt_soyad.Text = selectedRow.Cells[2].Value.ToString();
                txt_kullanici.Text = selectedRow.Cells[3].Value.ToString();
                txt_sifre.Text = selectedRow.Cells[4].Value.ToString();
                combo_yetki.Text = selectedRow.Cells[5].Value.ToString();

                MessageBox.Show("Bilgiler çekildi. Düzenleyip GÜNCELLE butonuna basın.");
            }
            else
            {
                MessageBox.Show("Lütfen bir personel seçiniz.");
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bu personeli silmek istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_Personel_Sil", connection))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;

                                int selectedRowID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                                cmd.Parameters.AddWithValue("@PersonelID", selectedRowID);

                                connection.Open();
                                cmd.ExecuteNonQuery();

                                
                                MessageBox.Show("Personel başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                
                                btn_listele_Click(sender, e);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    
                        if (ex.Message.Contains("REFERENCE constraint"))
                        {
                            MessageBox.Show("BU PERSONEL SİLİNEMEZ!\n\nSebebi: Bu personel daha önce satış işlemi yapmıştır.\nSatış geçmişini bozmamak için sistem silmeye izin vermiyor.\n\nİlla silmek istiyorsanız, önce Satışlar sayfasından bu personele ait kayıtları silmelisiniz.", "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {

                            MessageBox.Show("Hata = " + ex.Message);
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
    }
}
