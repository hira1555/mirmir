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
    public partial class HayvanGuncelle : Form
    {
        public HayvanGuncelle()
        {
            InitializeComponent();
        }

        
        
            private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void btnGetir_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(Form1.baglantiCumlesi))
            {
                baglanti.Open();

                using (SqlCommand komut = new SqlCommand("sp_Hayvanlar_Listele", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    da.Fill(tablo);

                    dgvHayvanlar.DataSource = tablo;
                }
            }
        }

        
            private void btnGuncelle_Click(object sender, EventArgs e)
        {
        }

        private void dgvHayvanlar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void HayvanGuncelleForm_Load(object sender, EventArgs e)
        
        {
            using (SqlConnection baglanti = new SqlConnection(Form1.baglantiCumlesi))
            {
                SqlDataAdapter da = new SqlDataAdapter("sp_Hayvanlar_Listele", baglanti);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvHayvanlar.DataSource = dt;
            }
        }

    }
        }
            

            
        
    
    
    
    

