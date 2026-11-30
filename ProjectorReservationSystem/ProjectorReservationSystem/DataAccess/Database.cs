using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace ProjectorReservationSystem.DataAccess
{
    public class Database
    {

        private const string ConnectionString =
            @"Data Source=WANDONLYCID\SQLEXPRESS;Initial Catalog=APPDEV;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
