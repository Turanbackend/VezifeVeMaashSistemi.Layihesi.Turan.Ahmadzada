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
using VezifeVeMaashSistemi.Layihesi.Emeliyyatlar;
using VezifeVeMaashSistemi.Layihesi.Interfeysler;

namespace VezifeVeMaashSistemi.Layihesi.EmeliyyatlarInterfeysi
{
    public partial class IsciUpdateSeh : Form
    {
        public IsciUpdateSeh()
        {
            InitializeComponent();
        }

        private void btndeyis_Click(object sender, EventArgs e)
        {
            IsciDeyis isd = new IsciDeyis();
            string ad = txtad.Text;
            string soyad = txtsoyad.Text;
            int posid = Convert.ToInt32(textBox4.Text);
            int idd;
            if (int.TryParse(txtid.Text, out idd))
            {
                isd.updateIsci(ad, soyad, posid, idd);
                MessageBox.Show("Uğurla deyisdirildi!");
            }
            else MessageBox.Show("ID-ni düzgün daxil edin!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EsasSehife main = new EsasSehife();
            main.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EsasSehife main = new EsasSehife();
            main.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id;

            if (int.TryParse(textBox1.Text, out id))
            {
                SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS;initial Catalog = vezifemaashsistemilayihe; integrated security = true");
                connection.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM employees WHERE id=@id", connection);

                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    textBox2.Text = reader["firstname"].ToString();
                    textBox3.Text = reader["lastname"].ToString();
                    //  txtMaas.Text = reader["base_salary"].ToString();
                }
                else
                {
                    MessageBox.Show("Məlumat tapılmadı");
                }

                connection.Close();
            }
        }

        private void IsciUpdateSeh_Load(object sender, EventArgs e)
        {
            IsciGoster ig = new IsciGoster();
            dataGridView1.DataSource = ig.showIsci();
        }
    }
}
