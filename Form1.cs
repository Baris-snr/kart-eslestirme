using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Eş_Kart_Bulmaca
{
    public partial class Form1 : Form
    {
        List<string> semboller = new List<string>()
        {
            "🍎","🍎","🍇","🍇",
            "🍉","🍉","🍒","🍒",
            "🥦","🥦","🍄‍","🍄‍",
            "🥕","🥕","🌶️","🌶️",
        };
        Button ilkSecilen = null;
        Button ikinciSecilen = null;
        int sure = 0;
        bool tiklamaEngelli = false;
        Timer eslesmeKontrolZamani = new Timer();
        public Form1()
        {
            InitializeComponent();
            sembolleriKaristir();
            butonlaraSembolAta();
            eslesmeKontrolZamani.Interval = 750;
            eslesmeKontrolZamani.Tick += eslesmeKontrolZamani_Tick;
            sureSayaci.Interval = 1000;
            sureSayaci.Tick += sureSayaci_Tick;
            sureSayaci.Start();
            
        }

        private void sembolleriKaristir()
        {
            Random rnd = new Random();
            semboller = semboller.OrderBy(x => rnd.Next()).ToList();
        }
        private void butonlaraSembolAta()
        {
            int i = 0;

            foreach (Control kontrol in tableLayoutPanel1.Controls)
            {
                if (kontrol is Button)
                {
                    Button btn = (Button)kontrol;
                    btn.Font = new Font(FontFamily.GenericSansSerif, 24, FontStyle.Bold);
                    btn.Text = "?";
                    btn.Tag = semboller[i];
                    btn.Click += KartTiklandi;
                    i++;
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void KartTiklandi(object sender, EventArgs e)
        {
            if (tiklamaEngelli)
            {
               
                return;
            }

            Button tiklanan = sender as Button;

            if (tiklanan == null || tiklanan.Text != "?")
            {
                return;
            }

            tiklanan.Text = tiklanan.Tag.ToString();

            if (ilkSecilen == null)
            {
                ilkSecilen = tiklanan;
            }
            else
            {
                ikinciSecilen = tiklanan;
                tiklamaEngelli = true;
                eslesmeKontrolZamani.Start();
            }
        }

        private void eslesmeKontrolZamani_Tick(object sender, EventArgs e)
        {
            eslesmeKontrolZamani.Stop();
            if (ilkSecilen.Tag.ToString()==ikinciSecilen.Tag.ToString())
            {
                ilkSecilen.Enabled = false;
                ikinciSecilen.Enabled = false;
            }
            else
            {
                ilkSecilen.Text = "?";
                ikinciSecilen.Text = "?";
            }
            ilkSecilen = null;
            ikinciSecilen = null;

            oyunBitirmeKontrolu();
            tiklamaEngelli = false;
        }
        private void oyunBitirmeKontrolu()
        {
            foreach(Control kontrol in tableLayoutPanel1.Controls)
            {
              if(kontrol is Button && kontrol.Enabled)
                {
                    return;
                }
            }
            MessageBox.Show("Tebrikler bütün eşleşmeleri doğru yaptınız");
            sureSayaci.Stop();
            btnSkoruKaydet.Enabled = true;
            MessageBox.Show("Tebrikler! Skorunu kaydetmeniz için tıklayın");
        }

        private void sureSayaci_Tick(object sender, EventArgs e)
        {
            sure++;
            lblSure.Text = "Süre= " + sure + " sn";
        }

        private void btnSkoruKaydet_Click(object sender, EventArgs e)
        {
            string skor=sure + "sn -  "+DateTime.Now.ToShortTimeString();
            lstSkorlar.Items.Add(skor); 
        }

        private void btnYenidenBaslat_Click(object sender, EventArgs e)
        {
            sure = 0;
            lblSure.Text = "Süre = 0 sn";
            sureSayaci.Start();

            ilkSecilen = null;
            ikinciSecilen = null;

            sembolleriKaristir();

            int i = 0;
            foreach(Control kontrol in tableLayoutPanel1.Controls)
            {
                if(kontrol is Button btn)
                {
                    btn.Enabled = true;
                    btn.Text = "?";
                    btn.Tag = semboller[i];
                    i++;
                }
            }
        }

        private void btnOyunuKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblSure_Click(object sender, EventArgs e)
        {

        }
    }
}

    

