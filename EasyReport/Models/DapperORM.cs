using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace EasyReport.Models
{
    public class DapperORM
    {
        private static string connectionString = @"Enter your connection String";
        public static int Execute(string procedure, DynamicParameters param)
        {
            using(SqlConnection sqlcon = new SqlConnection(connectionString))
            {
                sqlcon.Open();
                int result = sqlcon.Execute(procedure, param, commandType: CommandType.StoredProcedure);
                return result;
            }

        }
        public static IEnumerable<T> ReturnList<T>(string procedureName, DynamicParameters param = null)
        {
            using (SqlConnection sqlCon = new SqlConnection(connectionString))
            {
                sqlCon.Open();
                return sqlCon.Query<T>(procedureName, param, commandType: CommandType.StoredProcedure);
            }
        }
        public static T MultipleReturnList<T>(string procedureName, DynamicParameters param , Func<SqlMapper.GridReader, T> map)
        {
            using (SqlConnection sqlCon = new SqlConnection(connectionString))
            {
                sqlCon.Open();
                using (var multi = sqlCon.QueryMultiple(procedureName, param, commandType: CommandType.StoredProcedure))
                {
                    return map(multi);
                }
            }
        }
    }
}