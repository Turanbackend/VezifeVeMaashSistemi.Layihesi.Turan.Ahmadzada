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
    public partial class VezifeDeleteSeh : Form
    {
        public VezifeDeleteSeh()
        {
            InitializeComponent();
        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            VezifeSil vs = new VezifeSil();
            int vezifeidd;
            if (int.TryParse(vezifeid.Text, out vezifeidd))
            {
                vs.deleteVezife(vezifeidd);
                MessageBox.Show("Uğurla silindi!");
            }
            else MessageBox.Show("ID-ni düzgün daxil edin!");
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

        private void btnvezaxtar_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textBox1.Text);

            SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS; initial Catalog = vezifemaashsistemilayihe; integrated security = true");
            connection.Open();
            string query = "SELECT * FROM positions WHERE id = @id";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@id", id);


            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                textBox2.Text = reader["position_name"].ToString();
                textBox3.Text = (reader["base_salary"].ToString());
            }
            else
            {
                MessageBox.Show("Məlumat tapılmadı");
            }

            connection.Close();
        }

        private void VezifeDeleteSeh_Load(object sender, EventArgs e)
        {
            VezifeGoster vg = new VezifeGoster();
            dataGridView1.DataSource = vg.showVezife();
        }
    }
}
