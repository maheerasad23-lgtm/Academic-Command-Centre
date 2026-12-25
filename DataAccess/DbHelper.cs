using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademicCommandCenter.DataAccess
{
    internal class DbHelper
    {
        private string conn = @"Server=.\SQLEXPRESS;Database=WellnessHub;Trusted_Connection=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(conn);
        }
    }
}
