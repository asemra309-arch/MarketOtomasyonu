using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MarketOtomasyonu
{
    public partial class Tedarikci : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["MarketConnString"].ConnectionString;
        public Tedarikci()
        {
            InitializeComponent();
        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Tedarikci_Listele", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);

                        connection.Open();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                        dataGridView1.Columns[0].Visible = false;

                        if (dataGridView1.Columns["FirmaAd"] != null)
                            dataGridView1.Columns["FirmaAd"].HeaderText = "Firma Adı";

                        if (dataGridView1.Columns["YetkiliAd"] != null)
                            dataGridView1.Columns["YetkiliAd"].HeaderText = "Yetkili Kişi";

                        if (dataGridView1.Columns["Telefon"] != null)
                            dataGridView1.Columns["Telefon"].HeaderText = "Telefon";

                        if (dataGridView1.Columns["Adres"] != null)
                            dataGridView1.Columns["Adres"].HeaderText = "Adres";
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
                    using (SqlCommand cmd = new SqlCommand("sp_Tedarikci_Ekle", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@FirmaAd", txt_firma.Text);
                        cmd.Parameters.AddWithValue("@YetkiliAd", txt_yetkili.Text);
                        cmd.Parameters.AddWithValue("@Telefon", msk_tel.Text);
                        cmd.Parameters.AddWithValue("@Adres", txt_adres.Text);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Tedarikçi eklendi!");

                        
                        txt_firma.Clear();
                        txt_yetkili.Clear();
                        msk_tel.Clear();
                        txt_adres.Clear();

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
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                
                txt_firma.Text = selectedRow.Cells[1].Value.ToString();
                txt_yetkili.Text = selectedRow.Cells[2].Value.ToString();
                msk_tel.Text = selectedRow.Cells[3].Value.ToString();
                txt_adres.Text = selectedRow.Cells[4].Value.ToString();

                MessageBox.Show("Bilgiler çekildi. Düzenleyip GÜNCELLE butonuna basın.");
            }
            else
            {
                MessageBox.Show("Lütfen bir kayıt seçiniz.");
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
                        using (SqlCommand cmd = new SqlCommand("sp_Tedarikci_Guncelle", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            int selected_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

                            cmd.Parameters.AddWithValue("@TedarikciID", selected_ID);
                            cmd.Parameters.AddWithValue("@FirmaAd", txt_firma.Text);
                            cmd.Parameters.AddWithValue("@YetkiliAd", txt_yetkili.Text);
                            cmd.Parameters.AddWithValue("@Telefon", msk_tel.Text);
                            cmd.Parameters.AddWithValue("@Adres", txt_adres.Text);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Tedarikçi güncellendi.");


                            txt_firma.Clear();
                            txt_yetkili.Clear();
                            msk_tel.Clear();
                            txt_adres.Clear();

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
                if (MessageBox.Show("Bu tedarikçiyi silmek istiyor musunuz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                           
                            using (SqlCommand cmd = new SqlCommand("sp_Tedarikci_Sil", connection))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;

                                int selectedRowID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                                cmd.Parameters.AddWithValue("@TedarikciID", selectedRowID);

                                connection.Open();
                                cmd.ExecuteNonQuery();

                                MessageBox.Show("Tedarikçi başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            using (SqlCommand cmdListele = new SqlCommand("sp_Tedarikci_Listele", connection))
                            {
                                cmdListele.CommandType = CommandType.StoredProcedure;

                                DataTable dt = new DataTable();
                                SqlDataAdapter da = new SqlDataAdapter(cmdListele);

                                
                                da.Fill(dt);
                                dataGridView1.DataSource = dt;
                                btn_listele_Click(sender, e);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        
                        if (ex.Message.Contains("REFERENCE constraint"))
                        {
                            MessageBox.Show("BU TEDARİKÇİ SİLİNEMEZ!\n\nSebebi: Bu tedarikçiye ait ürünler sistemde kayıtlıdır.\nVeri bütünlüğünü bozmamak için sistem silmeye izin vermiyor.\n\nİlla silmek istiyorsanız, önce Ürünler sayfasından bu firmaya ait ürünleri silmelisiniz.", "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

