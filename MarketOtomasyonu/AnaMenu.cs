using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MarketOtomasyonu
{
    public partial class AnaMenu : Form
    {
        public AnaMenu()
        {
            InitializeComponent();
        }

        private void btn_urunler_Click(object sender, EventArgs e)
        {
            Urunler urunler = new Urunler(); 
            this.Hide();
            urunler.ShowDialog();           
            this.Close();
        }

        private void btn_musteriler_Click(object sender, EventArgs e)
        {
            Musteriler musteriler = new Musteriler();
            this.Hide();
            musteriler.ShowDialog();
            this.Close();
        }

        private void btn_satis_Click(object sender, EventArgs e)
        {
            Personel personel = new Personel();
            this.Hide();
            personel.ShowDialog();
            this.Close();
        }

        private void btn_personel_Click(object sender, EventArgs e)
        {
            Satis satis = new Satis();
            this.Hide();
            satis.ShowDialog();
            this.Close();

        }

        private void btn_tedarikci_Click(object sender, EventArgs e)
        {
            Tedarikci tedarikci = new Tedarikci();
            this.Hide();
            tedarikci.ShowDialog();
            this.Close();
        }

        
    }
}
