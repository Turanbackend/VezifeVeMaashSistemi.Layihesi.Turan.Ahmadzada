using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VezifeVeMaashSistemi.Layihesi.Emeliyyatlar
{
    public class VezifeIElaveEt
    {
        public void insertVezife(string VezifeAd, decimal basesalary)
        {
            SqlConnection connection = new SqlConnection("Data Source =  DESKTOP-M7SEBP4\\SQLEXPRESS; initial Catalog = vezifemaashsistemilayihe; integrated security = true");
            connection.Open();
            SqlCommand command = new SqlCommand("insert into positions (position_name, base_salary) values (@VezifeAd, @basesalary)", connection);
            command.Parameters.AddWithValue("@VezifeAd", VezifeAd);
            command.Parameters.AddWithValue("@basesalary", basesalary);
            command.ExecuteNonQuery();
            connection.Close();
        }
    }
}
