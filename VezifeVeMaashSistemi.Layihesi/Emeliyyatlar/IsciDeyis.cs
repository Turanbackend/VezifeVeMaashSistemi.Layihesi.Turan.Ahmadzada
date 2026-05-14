using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VezifeVeMaashSistemi.Layihesi.Emeliyyatlar
{
    public class IsciDeyis
    {
        public void updateIsci(string firstname, string lastname, int position_id, int id )
        { 
            SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS;initial Catalog = vezifemaashsistemilayihe; integrated security = true");
            connection.Open();
            SqlCommand command = new SqlCommand("Update employees Set firstname = @firstname, lastname=@lastname, position_id=@position_id where id=@id", connection);
            command.Parameters.AddWithValue("firstname", firstname);
            command.Parameters.AddWithValue("lastname", lastname);
            command.Parameters.AddWithValue("position_id", position_id);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
            connection.Close();

        }
    }
}
