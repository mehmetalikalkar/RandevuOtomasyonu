using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HastaneOtomosyanu
{
    internal class SqlBaglantisi
    {
        public System.Data.SqlClient.SqlConnection baglanti()
        {
            System.Data.SqlClient.SqlConnection baglan = new System.Data.SqlClient.SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HastaneOtomosyonu;Integrated Security=True");
            baglan.Open();
            return baglan;
        }
    }
}
