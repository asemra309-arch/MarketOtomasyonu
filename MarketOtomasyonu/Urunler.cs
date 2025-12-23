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

namespace MarketOtomasyonu
{
    public partial class Urunler : Form
    {
        
        string connectionString = ConfigurationManager.ConnectionStrings["MarketConnString"].ConnectionString;

        
        int secilenUrunID = 0;

        public Urunler()
        {
            InitializeComponent();
        }

        
        private void Urunler_Load(object sender, EventArgs e)
        {
            

            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    
                    SqlDataAdapter daKategori = new SqlDataAdapter("SELECT * FROM Tablo_Kategoriler", baglanti);
                    DataTable dtKategori = new DataTable();
                    daKategori.Fill(dtKategori);

                    combo_kategori.DisplayMember = "KategoriAd";
                    combo_kategori.ValueMember = "KategoriID";
                    combo_kategori.DataSource = dtKategori;
                    combo_kategori.SelectedIndex = -1; 

                    
                    SqlDataAdapter daTedarikci = new SqlDataAdapter("SELECT * FROM Tablo_Tedarikciler", baglanti);
                    DataTable dtTedarikci = new DataTable();
                    daTedarikci.Fill(dtTedarikci);

                    combo_tedarikci.DisplayMember = "FirmaAd";
                    combo_tedarikci.ValueMember = "TedarikciID";
                    combo_tedarikci.DataSource = dtTedarikci;
                    combo_tedarikci.SelectedIndex = -1; 
                }

                
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yükleme Hatası: " + ex.Message);
            }
        }

        

        private void btn_listele_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    
                    using (SqlCommand cmd = new SqlCommand("sp_Urun_Listele", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);

                        connection.Open();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                        
                        if (dataGridView1.Columns.Count > 0)
                        {
                            dataGridView1.Columns[0].Visible = false;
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
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand("sp_Urun_Ekle", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@BarkodNo", txt_barkod.Text);
                    komut.Parameters.AddWithValue("@UrunAd", txt_ad.Text);
                    komut.Parameters.AddWithValue("@KategoriID", combo_kategori.SelectedValue);
                    komut.Parameters.AddWithValue("@TedarikciID", combo_tedarikci.SelectedValue);
                    komut.Parameters.AddWithValue("@AlisFiyat", decimal.Parse(txt_alis.Text));
                    komut.Parameters.AddWithValue("@SatisFiyat", decimal.Parse(txt_satis.Text));
                    komut.Parameters.AddWithValue("@StokAdet", int.Parse(txt_stok.Text));

                    komut.ExecuteNonQuery();
                    MessageBox.Show("Ürün başarıyla eklendi!");
                    btn_listele_Click(sender, e);

                    txt_ad.Clear();
                    txt_alis.Clear();
                    txt_satis.Clear();
                    txt_barkod.Clear();
                    txt_stok.Clear();
                    combo_kategori.SelectedIndex = -1;
                    combo_tedarikci.SelectedIndex = -1;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme Hatası: " + ex.Message);
            }
        }

        private void btn_guncellebaslat_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow satir = dataGridView1.SelectedRows[0];

                secilenUrunID = int.Parse(satir.Cells[0].Value.ToString());

                txt_barkod.Text = satir.Cells[1].Value.ToString();
                txt_ad.Text = satir.Cells[2].Value.ToString();

                
                combo_kategori.Text = satir.Cells[3].Value.ToString();
                combo_tedarikci.Text = satir.Cells[4].Value.ToString();

                txt_alis.Text = satir.Cells[5].Value.ToString();
                txt_satis.Text = satir.Cells[6].Value.ToString();
                txt_stok.Text = satir.Cells[7].Value.ToString();

                MessageBox.Show("Bilgiler kutucuklara çekildi. Değişiklik yapıp 'GÜNCELLE' butonuna basın.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Lütfen listeden bir ürün seçin!");
            }
        }

        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            if (secilenUrunID == 0)
            {
                MessageBox.Show("Lütfen önce 'GÜNCELLEME BAŞLAT' butonuna basın!");
                return;
            }

            try
            {
                
                if (combo_kategori.SelectedValue == null || combo_tedarikci.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen Kategori ve Tedarikçi kutularını tekrar seçiniz.");
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("sp_Urun_Guncelle", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UrunID", secilenUrunID);
                    cmd.Parameters.AddWithValue("@BarkodNo", txt_barkod.Text);
                    cmd.Parameters.AddWithValue("@UrunAd", txt_ad.Text);

                    
                    cmd.Parameters.AddWithValue("@KategoriID", combo_kategori.SelectedValue);
                    cmd.Parameters.AddWithValue("@TedarikciID", combo_tedarikci.SelectedValue);

                    cmd.Parameters.AddWithValue("@AlisFiyat", decimal.Parse(txt_alis.Text));
                    cmd.Parameters.AddWithValue("@SatisFiyat", decimal.Parse(txt_satis.Text));
                    cmd.Parameters.AddWithValue("@StokAdet", int.Parse(txt_stok.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Ürün başarıyla güncellendi!");

                    
                    secilenUrunID = 0;
                    btn_listele_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme Hatası: " + ex.Message);
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bu ürünü silmek istiyor musunuz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        int silinecekID = int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());

                        using (SqlConnection baglanti = new SqlConnection(connectionString))
                        {
                            baglanti.Open();
                            SqlCommand komut = new SqlCommand("sp_Urun_Sil", baglanti);
                            komut.CommandType = CommandType.StoredProcedure;
                            komut.Parameters.AddWithValue("@UrunID", silinecekID);
                            komut.ExecuteNonQuery();
                        }

                        
                        MessageBox.Show("Kayıt Silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btn_listele_Click(sender, e);
                    }
                    catch (Exception ex)
                    {
                       
                        if (ex.Message.Contains("REFERENCE constraint"))
                        {
                            MessageBox.Show("BU ÜRÜN SİLİNEMEZ!\n\nSebebi: Bu ürün ile daha önce satış yapılmış.\nSatış geçmişini bozmamak için sistem silmeye izin vermiyor.\n\nİlla silmek istiyorsanız, önce Satışlar sayfasından bu ürüne ait kayıtları silmelisiniz.", "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            
                            MessageBox.Show("Silme Hatası: " + ex.Message);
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txt_barkod_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txt_alis_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txt_stok_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
            }
        }

        private void txt_satis_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}