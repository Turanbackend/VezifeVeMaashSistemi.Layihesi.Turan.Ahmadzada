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
    public partial class MaashlarSehifesi : Form
    {
        public MaashlarSehifesi()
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

        private void btngoster_Click(object sender, EventArgs e)
        {
            // void IsciGetir(int id)
            int id;
            int posidd = 0;
            if (int.TryParse(txtid.Text, out id))
            {
                SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS;initial Catalog = vezifemaashsistemilayihe; integrated security = true");
                connection.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM employees WHERE id=@id", connection);

                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtAd.Text = reader["firstname"].ToString();
                    txtSoyad.Text = reader["lastname"].ToString();
                    posidd = Convert.ToInt32(reader["position_id"]);
                    // txtMaas.Text = reader["base_salary"].ToString();
                }
                else
                {
                    MessageBox.Show("Məlumat tapılmadı");
                }

                connection.Close();
                SqlConnection connection2 = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS;initial Catalog = vezifemaashsistemilayihe; integrated security = true");
                connection2.Open();

                SqlCommand cmd2 = new SqlCommand(
                    "SELECT * FROM positions WHERE id=@id", connection2);

                cmd2.Parameters.AddWithValue("@id", posidd);

                SqlDataReader reader2 = cmd2.ExecuteReader();

                if (reader2.Read())
                {
                    //  txtAd.Text = reader2["firstname"].ToString();
                    txtvezife.Text = reader2["position_name"].ToString();
                    txtMaas.Text = reader2["base_salary"].ToString();
                }
                else
                {
                    MessageBox.Show("Məlumat tapılmadı");
                }

                connection2.Close();


            }
            else
            {
                MessageBox.Show("Düzgün ID daxil edin");
            }



        }

        private void btnmaashhesabla_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txthid.Text);
            //  decimal bazasalary = Convert.ToDecimal(txtbazasalary.Text);
            int employee_id = Convert.ToInt32(txtposid.Text);
            decimal gunluk = Convert.ToDecimal(txtgunluk.Text);
            int isgunu = Convert.ToInt32(txtisgunu.Text);
            decimal bonus = Convert.ToDecimal(txtbonus.Text);
            decimal cerime = Convert.ToDecimal(txtcerime.Text);
            DateTime pay_date = dtppaydate.Value;
            Maashheabi mh = new Maashheabi();
            SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS; initial Catalog = vezifemaashsistemilayihe; integrated security = true");
            connection.Open();

            // ID-yə görə base_salary götürülür
            SqlCommand cmd = new SqlCommand(
                "SELECT base_salary FROM positions WHERE id=@id",
                connection);
            cmd.Parameters.AddWithValue("@id", id);

            object result = cmd.ExecuteScalar();
            if (result != null)
            {
                decimal basesalary = Convert.ToDecimal(result);
                decimal netice = mh.MaasHesabla(basesalary, gunluk, isgunu, bonus, cerime);
                SqlCommand command = new SqlCommand("insert into salaries (employee_id, bonus, deduction, total_salary, pay_date) values (@employee_id, @bonus, @deduction, @total_salary, @pay_date)", connection);
                command.Parameters.AddWithValue("employee_id", employee_id);
                command.Parameters.AddWithValue("bonus", bonus);
                command.Parameters.AddWithValue("deduction", cerime);
                command.Parameters.AddWithValue("total_salary", netice);
                command.Parameters.AddWithValue("pay_date", pay_date);
                command.ExecuteNonQuery();
                MessageBox.Show("Maaş əlavə edildi!");
            }
            else
            {
                MessageBox.Show("İşçi tapılmadı");
            }

            connection.Close();

        }

        private void cmbVezife_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void MaashlarSehifesi_Load(object sender, EventArgs e)
        {
            IsciGoster ig = new IsciGoster();
            dataGridView1.DataSource = ig.showIsci();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            MaashSil ms = new MaashSil();
            int idd;
            if (int.TryParse(textBox1.Text, out idd))
            {
                ms.deleteMaash(idd);
                MessageBox.Show("Uğurla silindi!");
            }
            else MessageBox.Show("ID-ni düzgün daxil edin!");
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            int employee_id = int.Parse(textBox2.Text);
            SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS;initial Catalog = vezifemaashsistemilayihe; integrated security = true");
            connection.Open();
            string query = "SELECT * FROM salaries WHERE employee_id= @employee_id";

            SqlDataAdapter da = new SqlDataAdapter(query, connection);
            da.SelectCommand.Parameters.AddWithValue("@employee_id", employee_id);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView2.DataSource = dt;
            connection.Close();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS;initial Catalog = vezifemaashsistemilayihe; integrated security = true");
            connection.Open();
            string query = "SELECT * FROM salaries";

            SqlDataAdapter da = new SqlDataAdapter(query, connection);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView3.DataSource = dt;
            connection.Close();
        }
    }
}
