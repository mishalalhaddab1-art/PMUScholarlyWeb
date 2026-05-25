using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace PMUScholarlyWeb.Controllers
{
    // This tells ASP.NET that this is a data-only API, not a web page
    [ApiController]
    [Route("api/scholars")]
    public class ScholarsApiController : ControllerBase
    {
        private readonly string _connectionString;

        public ScholarsApiController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        // GET: api/coba/journals-with-count
        [HttpGet("/api/coba/journals-with-count")]
        public IActionResult GetJournalsWithCount()
        {
            var list = new List<object>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 20 Journal_Title, Total_Publications FROM vw_COBA_JournalListWithCount ORDER BY Total_Publications DESC", conn))
                using (SqlDataReader rdr = cmd.ExecuteReader())
                    while (rdr.Read()) list.Add(new { title = rdr["Journal_Title"].ToString(), count = Convert.ToInt32(rdr["Total_Publications"]) });
            }
            return Ok(list);
        }

        // GET: api/scholars/metrics
        [HttpGet("metrics")]
        public IActionResult GetScholarMetrics()
        {
            var scholarsList = new List<object>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // SQL Query to pull faculty metrics and their department names
                    string query = @"
                        SELECT 
                            S.Scholar_ID, 
                            S.FirstName, 
                            S.LastName, 
                            S.Email, 
                            P.Program_Name, 
                            S.H_Index, 
                            S.Citations 
                        FROM Scholars S
                        LEFT JOIN Programs P ON S.Program_ID = P.Program_ID
                        ORDER BY S.Citations DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Map the SQL row to an anonymous C# object (which auto-converts to JSON)
                            scholarsList.Add(new
                            {
                                id = reader["Scholar_ID"],
                                fullName = $"{reader["FirstName"]} {reader["LastName"]}",
                                email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString(),
                                department = reader["Program_Name"] == DBNull.Value ? "Unknown" : reader["Program_Name"].ToString(),
                                hIndex = reader["H_Index"] == DBNull.Value ? 0 : Convert.ToInt32(reader["H_Index"]),
                                citations = reader["Citations"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Citations"])
                            });
                        }
                    }
                }

                // Return HTTP 200 OK with the JSON array
                return Ok(scholarsList);
            }
            catch (Exception ex)
            {
                // Return HTTP 500 if the database drops
                return StatusCode(500, new { error = "Internal server error connecting to PMU_ScholarlyDB", message = ex.Message });
            }
        }
    }
}