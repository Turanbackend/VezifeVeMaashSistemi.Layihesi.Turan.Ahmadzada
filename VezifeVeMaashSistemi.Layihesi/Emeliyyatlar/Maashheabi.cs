using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VezifeVeMaashSistemi.Layihesi.Emeliyyatlar
{
    public class Maashheabi
    {
        public decimal MaasHesabla(decimal bazaemekhaqqi, decimal gunlukMaas, int isGunu, decimal bonus, decimal kesinti)
        {
            decimal yekunMaas;

            yekunMaas = bazaemekhaqqi - (gunlukMaas * isGunu) + bonus - kesinti;

            return yekunMaas;
        }
    }
}
