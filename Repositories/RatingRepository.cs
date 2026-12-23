using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace Repositories
{
    public class RatingRepository:IRatingRepository
    {
        StoreDBContext _context;
        IConfiguration _configuration;
        public RatingRepository(StoreDBContext context, IConfiguration configuration)
        {
             _context = context;
            _configuration = configuration;
        }
        //The assignment asks all functions to use async/await: return Task<int>, mark the method async, and use OpenAsync and await ExecuteNonQueryAsync() instead of the blocking calls
        public int AddRating(Rating rating)
        {
            string query = "INSERT INTO RATING(HOST, METHOD, PATH, REFERER, USER_AGENT, Record_Date) " +
            "VALUES (@HOST, @METHOD, @PATH, @REFERER, @USER_AGENT, @Record_Date) ";

            using (SqlConnection cn = new SqlConnection(_configuration.GetConnectionString("Home")))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.Add("@HOST", SqlDbType.NVarChar, 50).Value = rating.Host;
                cmd.Parameters.Add("@METHOD", SqlDbType.NChar, 10).Value = rating.Method;
                cmd.Parameters.Add("@PATH", SqlDbType.NVarChar, 50).Value = rating.Path;
                cmd.Parameters.Add("@REFERER", SqlDbType.NVarChar, 100).Value = rating.Referer;
                cmd.Parameters.Add("@USER_AGENT", SqlDbType.NVarChar).Value = rating.UserAgent;
                cmd.Parameters.Add("@Record_Date", SqlDbType.DateTime).Value = rating.RecordDate;

                cn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                cn.Close();
                return rowsAffected;
            }
        }

    }
}
