using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VezifeVeMaashSistemi.Layihesi.Emeliyyatlar
{
    public class VezifeDeyisdir
    {
        public void updateVezife(string position_name, decimal base_salary, int id)
        {

            SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS;initial Catalog = vezifemaashsistemilayihe; integrated security = true");
            connection.Open();
            SqlCommand command = new SqlCommand("Update positions Set position_name=@position_name, base_salary=@base_salary where id=@id", connection);
            command.Parameters.AddWithValue("position_name", position_name);
            command.Parameters.AddWithValue("base_salary",base_salary);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
            connection.Close();

        }
    }
}
