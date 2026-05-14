using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VezifeVeMaashSistemi.Layihesi.Emeliyyatlar
{
    public class VezifeSil
    {
        public void deleteVezife(int VezifId)
        {
            SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS; initial Catalog = vezifemaashsistemilayihe; integrated security = true");
            connection.Open();
            SqlCommand command = new SqlCommand("Delete From positions where id=@VezifeId", connection);
            command.Parameters.AddWithValue("@VezifeId", VezifId);
            command.ExecuteNonQuery();
            connection.Close();
        }
    }
}
