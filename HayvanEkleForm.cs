using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mirmirOtomasyon
{
    public partial class HayvanEkleForm : Form
    {
        public HayvanEkleForm()
        {
            InitializeComponent();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtHayvanAdi.Clear();
            txtTur.Clear();
            txtIrk.Clear();
            txtYas.Clear();
            txtCinsiyet.Clear();
            txtSehir.Clear();
            txtAciklama.Clear();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(Form1.baglantiCumlesi))
            {
                baglanti.Open();

                using (SqlCommand komut = new SqlCommand("sp_Hayvanlar_Ekle", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@EkleyenKullaniciID", 2);
                    komut.Parameters.AddWithValue("@HayvanAdi", txtHayvanAdi.Text);
                    komut.Parameters.AddWithValue("@Tur", txtTur.Text);
                    komut.Parameters.AddWithValue("@Irk", txtIrk.Text);
                    MessageBox.Show("Yaş kutusundaki değer: [" + txtYas.Text + "]");
                    int yas = Convert.ToInt32(txtYas.Text);
                    komut.Parameters.AddWithValue("@Yas", yas);
                   

                    string yasGrubu;

                    if (yas <= 1)
                        yasGrubu = "Yavru";
                    else if (yas <= 7)
                        yasGrubu = "Yetiskin";
                    else
                        yasGrubu = "Yaslı";

                    komut.Parameters.AddWithValue("@YasGrubu", yasGrubu);
                    
                    komut.Parameters.AddWithValue("@AsiDurumu", "Bilinmiyor");
                    komut.Parameters.AddWithValue("@Karakter", "Sakin");
                    komut.Parameters.AddWithValue("@BulunmaDurumu", "Sokakta");
                    komut.Parameters.AddWithValue("@FotografYolu", "");
                    komut.Parameters.AddWithValue("@SahiplendirmeDurumu", "Sahiplendirilebilir");
                    komut.Parameters.AddWithValue("@EklenmeTarihi", DateTime.Now);
                    komut.Parameters.AddWithValue("@HastalikDurumu", "Hayır");
                    komut.Parameters.AddWithValue("@HastalikAciklamasi", "");
                    komut.Parameters.AddWithValue("@KisirMi", "Hayır");
                    komut.Parameters.AddWithValue("@EngelliMi", "Hayır");
                    komut.Parameters.AddWithValue("@EngelAciklamasi", "");
                    komut.Parameters.AddWithValue("@OzelBakimGerekliMi", "Hayır");
                    komut.Parameters.AddWithValue("@KronikHastalikMi", "Hayır");
                    komut.Parameters.AddWithValue("@IlacKullaniyorMu", "Hayır");
                    komut.Parameters.AddWithValue("@AlerjiDurumu", "Yok");
                    komut.Parameters.AddWithValue("@AlerjiAciklamasi", "");
                    komut.Parameters.AddWithValue("@TuvaletEgitimi", "Var");
                    komut.Parameters.AddWithValue("@CocuklarlaAnlasirMi", "Evet");
                    komut.Parameters.AddWithValue("@HayvanlarlaAnlasirMi", "Evet");
                    komut.Parameters.AddWithValue("@EvdeBakilabilirMi", "Evet");
                    
                    komut.Parameters.AddWithValue("@Cinsiyet", txtCinsiyet.Text);
                    komut.Parameters.AddWithValue("@Sehir", txtSehir.Text);
                    komut.Parameters.AddWithValue("@Aciklama", txtAciklama.Text);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Hayvan başarıyla eklendi.");


                }
            }
        }
    }
}
