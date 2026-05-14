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
using VezifeVeMaashSistemi.Layihesi.EmeliyyatlarInterfeysi;

namespace VezifeVeMaashSistemi.Layihesi.Interfeysler
{
    public partial class EsasSehife : Form
    {
        public EsasSehife()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MaashlarSehifesi main = new MaashlarSehifesi();
            main.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void EsasSehife_Load(object sender, EventArgs e)
        {
            VezifeGoster vg = new VezifeGoster();
            dataGridView1.DataSource = vg.showVezife();
            IsciGoster ig = new IsciGoster();
            dataGridView2.DataSource = ig.showIsci();
        }

        private void btnvezelaveet_Click(object sender, EventArgs e)
        {
            VezifeInsertSeh main = new VezifeInsertSeh();
            main.Show();
            this.Hide();
        }

        private void btnvezsil_Click(object sender, EventArgs e)
        {
            VezifeDeleteSeh main = new VezifeDeleteSeh();
            main.Show();
            this.Hide();
        }

        private void btnvezifedeyis_Click(object sender, EventArgs e)
        {
            VezifeUpdateSeh main = new VezifeUpdateSeh();
            main.Show();
            this.Hide();
        }

        private void btniscielaveet_Click(object sender, EventArgs e)
        {
            IsciInsertSeh main = new IsciInsertSeh();
            main.Show();
            this.Hide();
        }

        private void btniscisil_Click(object sender, EventArgs e)
        {
            IsciDeleteSeh main = new IsciDeleteSeh();
            main.Show();
            this.Hide();
        }

        private void btniscideyis_Click(object sender, EventArgs e)
        {
            IsciUpdateSeh main = new IsciUpdateSeh();
            main.Show();
            this.Hide();
        }
    }
}
