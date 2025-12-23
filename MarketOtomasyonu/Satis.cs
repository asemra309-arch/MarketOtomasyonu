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
    public partial class Satis : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["MarketConnString"].ConnectionString;
        public Satis()
        {
            InitializeComponent();
        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                   
                    using (SqlCommand cmd = new SqlCommand("sp_Satis_Listele", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);

                        connection.Open();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                        dataGridView1.Columns[0].Visible = false;

                        if (dataGridView1.Columns["UrunAd"] != null)
                            dataGridView1.Columns["UrunAd"].HeaderText = "Ürün Adı";

                        if (dataGridView1.Columns["MusteriAdSoyad"] != null)
                            dataGridView1.Columns["MusteriAdSoyad"].HeaderText = "Müşteri";

                        if (dataGridView1.Columns["PersonelAdSoyad"] != null)
                            dataGridView1.Columns["PersonelAdSoyad"].HeaderText = "Personel";

                        if (dataGridView1.Columns["ToplamTutar"] != null)
                            dataGridView1.Columns["ToplamTutar"].HeaderText = "Toplam Tutar";

                        if (dataGridView1.Columns["OdemeTuru"] != null)
                            dataGridView1.Columns["OdemeTuru"].HeaderText = "Ödeme Türü";

                        if (dataGridView1.Columns["SatisTarih"] != null)
                            dataGridView1.Columns["SatisTarih"].HeaderText = "Tarih";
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
                    using (SqlCommand cmd = new SqlCommand("sp_Satis_Ekle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@UrunID", combo_urun.SelectedValue);
                        cmd.Parameters.AddWithValue("@MusteriID", combo_musteri.SelectedValue);
                        cmd.Parameters.AddWithValue("@PersonelID", combo_personel.SelectedValue);
                        cmd.Parameters.AddWithValue("@Adet", int.Parse(txt_adet.Text));
                        cmd.Parameters.AddWithValue("@ToplamTutar", decimal.Parse(txt_toplam.Text));
                        cmd.Parameters.AddWithValue("@OdemeTuru", combo_odeme.Text);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Satış işlemi başarılı!");

                        
                        combo_urun.SelectedIndex = -1;
                        combo_musteri.SelectedIndex = -1;
                        combo_personel.SelectedIndex = -1;
                        combo_odeme.SelectedIndex = -1;
                        txt_adet.Clear();
                        txt_toplam.Clear();
                        
                        btn_listele_Click(sender, e);
                    }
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
                DataGridViewRow satir = dataGridView1.SelectedRows[0];

                combo_urun.Text = satir.Cells[1].Value.ToString();
                combo_musteri.Text = satir.Cells[2].Value.ToString();
                combo_personel.Text = satir.Cells[3].Value.ToString();
                txt_adet.Text = satir.Cells[4].Value.ToString();
                txt_toplam.Text = satir.Cells[5].Value.ToString();
                combo_odeme.Text = satir.Cells[6].Value.ToString();

                MessageBox.Show("Bilgiler çekildi. Düzenleyip GÜNCELLE butonuna basın.");
            }
            else
            {
                MessageBox.Show("Lütfen listeden bir satış seçin.");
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
                        using (SqlCommand cmd = new SqlCommand("sp_Satis_Guncelle", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                         
                            int selected_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

                            cmd.Parameters.AddWithValue("@SatisID", selected_ID);
                            cmd.Parameters.AddWithValue("@UrunID", combo_urun.SelectedValue);
                            cmd.Parameters.AddWithValue("@MusteriID", combo_musteri.SelectedValue);
                            cmd.Parameters.AddWithValue("@PersonelID", combo_personel.SelectedValue);
                            cmd.Parameters.AddWithValue("@Adet", int.Parse(txt_adet.Text));
                            cmd.Parameters.AddWithValue("@ToplamTutar", decimal.Parse(txt_toplam.Text));
                            cmd.Parameters.AddWithValue("@OdemeTuru", combo_odeme.Text);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Satış kaydı güncellendi.");

                            

                            combo_urun.SelectedIndex = -1;
                            combo_musteri.SelectedIndex = -1;
                            combo_personel.SelectedIndex = -1;
                            combo_odeme.SelectedIndex = -1;
                            txt_adet.Clear();
                            txt_toplam.Clear();

                            btn_listele_Click(sender, e);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Önce listeden seçim yapın.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bu satışı silmek istiyor musunuz?", "Uyarı", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_Satis_Sil", connection))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;

                                int selectedRowID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                                cmd.Parameters.AddWithValue("@SatisID", selectedRowID);

                                connection.Open();
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Satış kaydı silindi!");

                                btn_listele_Click(sender, e);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata = " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek satırı seçin.");
            }
        }

        private void Satis_Load(object sender, EventArgs e)
        {
            txt_toplam.ReadOnly = true;
            txt_toplam.Text = "0";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    
                    string queryUrun = "SELECT * FROM Tablo_Urunler";
                    SqlDataAdapter da1 = new SqlDataAdapter(queryUrun, connection);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);

                    combo_urun.DisplayMember = "UrunAd";
                    combo_urun.ValueMember = "UrunID";
                    combo_urun.DataSource = dt1;
                    combo_urun.SelectedIndex = -1;

                    
                    string queryMusteri = "SELECT MusteriID, Ad + ' ' + Soyad AS AdSoyad FROM Tablo_Musteriler";
                    SqlDataAdapter da2 = new SqlDataAdapter(queryMusteri, connection);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);

                    combo_musteri.DisplayMember = "AdSoyad";
                    combo_musteri.ValueMember = "MusteriID";
                    combo_musteri.DataSource = dt2;
                    combo_musteri.SelectedIndex = -1;

                  
                    string queryPersonel = "SELECT PersonelID, Ad + ' ' + Soyad AS AdSoyad FROM Tablo_Personeller WHERE Yetki = 'Kasiyer'";
                    SqlDataAdapter da3 = new SqlDataAdapter(queryPersonel, connection);
                    DataTable dt3 = new DataTable();
                    da3.Fill(dt3);

                    combo_personel.DisplayMember = "AdSoyad";
                    combo_personel.ValueMember = "PersonelID";
                    combo_personel.DataSource = dt3;
                    combo_personel.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yükleme Hatası: " + ex.Message);
            }
        }

        private void txt_adet_TextChanged(object sender, EventArgs e)
        {
            try
            {
                
                if (combo_urun.SelectedIndex != -1 && txt_adet.Text != "")
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        SqlCommand cmd = new SqlCommand("SELECT SatisFiyat FROM Tablo_Urunler WHERE UrunID = @p1", connection);
                        cmd.Parameters.AddWithValue("@p1", combo_urun.SelectedValue);

                        decimal fiyat = Convert.ToDecimal(cmd.ExecuteScalar());
              
                        int adet = int.Parse(txt_adet.Text);
                        decimal toplam = adet * fiyat;

                        
                        txt_toplam.Text = toplam.ToString();
                    }
                }
                else
                {
                    txt_toplam.Text = "0"; 
                }
            }
            catch (Exception)
            {
                
                txt_toplam.Text = "0";
            }
        }

        private void combo_urun_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (combo_urun.SelectedIndex != -1 && txt_adet.Text != "")
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        SqlCommand cmd = new SqlCommand("SELECT SatisFiyat FROM Tablo_Urunler WHERE UrunID = @p1", connection);
                        cmd.Parameters.AddWithValue("@p1", combo_urun.SelectedValue);

                        
                        object sonuc = cmd.ExecuteScalar();
                        if (sonuc != null)
                        {
                            decimal fiyat = Convert.ToDecimal(sonuc);
                            int adet = int.Parse(txt_adet.Text);
                            txt_toplam.Text = (adet * fiyat).ToString();
                        }
                    }
                }
                else
                {
                    txt_toplam.Text = "0";
                }
            }
            catch
            {
                txt_toplam.Text = "0";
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
