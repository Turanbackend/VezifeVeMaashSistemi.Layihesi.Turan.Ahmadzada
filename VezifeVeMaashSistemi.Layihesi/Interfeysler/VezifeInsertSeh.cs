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

namespace VezifeVeMaashSistemi.Layihesi.Interfeysler
{
    public partial class VezifeInsertSeh : Form
    {
        public VezifeInsertSeh()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EsasSehife main = new EsasSehife();
            main.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EsasSehife main = new EsasSehife();
            main.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            VezifeIElaveEt vee = new VezifeIElaveEt();
            string vezifename = vezifead.Text;
            decimal bazasalary;
            if (decimal.TryParse(bazaemekhaqqi.Text, out bazasalary))
            {
                vee.insertVezife(vezifename, bazasalary);
                MessageBox.Show("Uğurla əlavə edildi!");
            }
            else MessageBox.Show("Maaşı düzgün daxil edin!");
        }

        private void vezifead_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void bazaemekhaqqi_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnvezaxtar_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(vezifeid.Text);

            SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS; initial Catalog = vezifemaashsistemilayihe; integrated security = true");
            connection.Open();
            string query = "SELECT * FROM positions WHERE id = @id";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@id", id);


            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                textBox1.Text = reader["position_name"].ToString();
                textBox2.Text = (reader["base_salary"].ToString());
            }
            else
            {
                MessageBox.Show("Məlumat tapılmadı");
            }

            connection.Close();
        }

        private void VezifeInsertSeh_Load(object sender, EventArgs e)
        {
            VezifeGoster vg = new VezifeGoster();
            dataGridView1.DataSource = vg.showVezife();
        }
    }
}
