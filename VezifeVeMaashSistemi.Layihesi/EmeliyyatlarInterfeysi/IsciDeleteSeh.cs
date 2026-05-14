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
    public partial class IsciDeleteSeh : Form
    {
        public IsciDeleteSeh()
        {
            InitializeComponent();
        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            IsciSil iss = new IsciSil();
            int idd;
            if (int.TryParse(txtid.Text, out idd))
            {
                iss.deleteIsci(idd);
                MessageBox.Show("Uğurla silindi!");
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

        private void IsciDeleteSeh_Load(object sender, EventArgs e)
        {
            IsciGoster ig = new IsciGoster();
            dataGridView1.DataSource = ig.showIsci();
        }
    }
}
