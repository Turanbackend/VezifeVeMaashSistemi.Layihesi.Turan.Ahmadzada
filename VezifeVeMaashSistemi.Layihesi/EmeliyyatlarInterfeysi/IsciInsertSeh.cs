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
    public partial class IsciInsertSeh : Form
    {
        public IsciInsertSeh()
        {
            InitializeComponent();
        }

        private void btnelaveet_Click(object sender, EventArgs e)
        {
            IsciElaveEt iee = new IsciElaveEt();
            string ad = txtname.Text;
            string soyad = txtsurname.Text;
            int pos_id = Convert.ToInt32(txtposid.Text);
            DateTime tarix = dtphiredate.Value;
            
            iee.insertIsci(ad, soyad, pos_id, tarix);
            MessageBox.Show("Uğurla əlavə edildi!");
          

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

        private void IsciInsertSeh_Load(object sender, EventArgs e)
        {
            VezifeGoster vg = new VezifeGoster();
            dataGridView1.DataSource = vg.showVezife();
        }
    }
}
