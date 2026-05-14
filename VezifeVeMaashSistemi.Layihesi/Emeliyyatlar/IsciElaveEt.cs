using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VezifeVeMaashSistemi.Layihesi.Emeliyyatlar
{
    public class IsciElaveEt
    {
        public void insertIsci(string firstname, string lastname, int position_id, DateTime hire_date)
        {
            SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS; initial Catalog = vezifemaashsistemilayihe; integrated security = true");
            connection.Open();
            SqlCommand command = new SqlCommand("insert into employees (firstname, lastname, position_id, hire_date) values (@firstname, @lastname, @position_id, @hire_date)", connection);
            command.Parameters.AddWithValue("@firstname", firstname);
            command.Parameters.AddWithValue("@lastname", lastname);
            command.Parameters.AddWithValue("@position_id", position_id);
            command.Parameters.AddWithValue("@hire_date", hire_date);
            command.ExecuteNonQuery();
            connection.Close();
        }
    }
}
