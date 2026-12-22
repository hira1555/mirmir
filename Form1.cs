using System;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace mirmirOtomasyon
{
    public partial class Form1 : Form
    {
        public static string baglantiCumlesi = @"Server=(localdb)\MSSQLLocalDB;Database=mırmır;Integrated Security=True;";
        public Form1()
        {
            InitializeComponent();
            YuvarlakButon(btnHayvanlar, 25);
            YuvarlakButon(btnKullanicilar, 25);
            YuvarlakButon(btnSahiplendirme, 25);
            YuvarlakButon(btnMesajlar, 25);
            YuvarlakButon(btnBagislar, 25);
            YuvarlakButon(btnPetTaksi, 25);
            YuvarlakButon(btnSaglikDurumu, 25);
            YuvarlakButon(btnKullaniciAdresleri, 25);
            YuvarlakButon(btnHayvanFotograflari, 25);
            YuvarlakButon(btnKampanyalar, 25);
            YuvarlakButon(btnCikis, 25);
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    MessageBox.Show("Mırmır veritabanına bağlantı başarılı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            } }
           
            private void YuvarlakButon(Button btn, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();
            btn.Region = new Region(path);
            
        }
        

        private void Form1_Load(object sender, EventArgs e)
        {
            YuvarlakButon(btnHayvanGuncellemeleri, 25);
            YuvarlakButon(btnVeteriner, 25);

        }

        private void btnHayvanlar_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("sp_Hayvanlar_Listele", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnVeteriner_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("sp_VeterinerKayitlari_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("dbo.sp_Kullanicilar_Listele", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnSahiplendirme_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("dbo.sp_SahiplenmeTalepleri_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnMesajlar_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("dbo.sp_Mesajlar_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnBagislar_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("dbo.sp_Bagislar_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnKampanyalar_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("dbo.sp_YardimKampanyalari_Listele", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnHayvanFotograflari_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("dbo.sp_HayvanFotograflari_Listele", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnHayvanGuncellemeleri_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("dbo.sp_HayvanGuncellemeleri_Listele", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnKullaniciAdresleri_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("dbo.sp_KullaniciAdresleri_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnPetTaksi_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("dbo.sp_PetTaksi_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnSaglikDurumu_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("dbo.sp_SaglikDurumu_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);
                    dgvListe.DataSource = tablo;
                }
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblAciklama_Click(object sender, EventArgs e)
        {

        }

        private void btnHayvanEkle_Click(object sender, EventArgs e)
        {
            HayvanEkleForm form = new HayvanEkleForm();
            form.ShowDialog();
        }

        
        
           
            private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("ID giriniz.");
                return;
            }

            MessageBox.Show("Girilen ID: " + txtID.Text);
        }

        
            private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Lütfen ID giriniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBilgi.Text))
            {
                MessageBox.Show("Lütfen yeni bilgiyi giriniz.");
                return;
            }

            MessageBox.Show("Bilgiler alındı.");
        }

        
            private void btnEkle_Click(object sender, EventArgs e)
        {
            HayvanEkleForm form = new HayvanEkleForm();
            form.ShowDialog();
        }
    }
    }
    
    
    

