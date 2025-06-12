using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace TicariOtomasyon
{
    class sqlbaglantisi
    {
        public SqlConnection baglantı()
        {
            SqlConnection baglan = new SqlConnection(@"Data Source=.;Initial Catalog=dbticariotomasyon;Integrated Security=True");
            baglan.Open();
            return baglan;
        }
    }
}
