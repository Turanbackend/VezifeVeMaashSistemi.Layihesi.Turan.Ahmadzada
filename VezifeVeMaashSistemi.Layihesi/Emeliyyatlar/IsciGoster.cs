using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VezifeVeMaashSistemi.Layihesi.Emeliyyatlar
{
    public class IsciGoster
    {
        public DataTable showIsci()
        {
            SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS; initial Catalog = vezifemaashsistemilayihe; integrated security = true");
            connection.Open();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM employees", connection);
            DataTable table = new DataTable();
            adapter.Fill(table);
            connection.Close();
            return table;
        }
    }
}
