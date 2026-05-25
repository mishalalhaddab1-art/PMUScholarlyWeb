using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;

namespace PMUScholarlyWeb.Controllers
{
    public class COBADataEntryController : Controller
    {
        private readonly string _connectionString;

        public COBADataEntryController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // --- 1. NEW SCHOLAR ---
        [HttpGet] public IActionResult NewScholar() => View();

        [HttpPost]
        public IActionResult NewScholar(string firstName, string lastName, string email, string department, string rank)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    // Auto-increment the ID based on existing records
                    string sql = @"
                        DECLARE @NewID INT = (SELECT ISNULL(MAX(Scholar_ID), 0) + 1 FROM Scholars);
                        DECLARE @ProgID INT = (SELECT TOP 1 Program_ID FROM Programs WHERE Program_Name = @Dept);
                        INSERT INTO Scholars (Scholar_ID, FirstName, LastName, Email, Program_ID, Rank, University_Faculty, No_Faculty_Type) 
                        VALUES (@NewID, @First, @Last, @Email, @ProgID, @Rank, 1, 'Faculty')";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@First", firstName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Last", lastName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", email ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Dept", department ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Rank", rank ?? (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                TempData["Success"] = "Scholar successfully added to the database.";
            }
            catch (Exception ex) { TempData["Error"] = "Error: " + ex.Message; }
            return View();
        }

        // --- 2. NEW JOURNAL ---
        [HttpGet] public IActionResult NewJournal() => View();

        [HttpPost]
        public IActionResult NewJournal(string title, string publisher, string issn, string abdc, string isi, double? impactFactor)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"
                        DECLARE @NewID INT = (SELECT ISNULL(MAX(Journal_ID), 0) + 1 FROM Journals);
                        INSERT INTO Journals (Journal_ID, Journal_Title, Publisher, ISSN, Journal_ABDC_Rank, Journal_ISI_Rank, ImpactFactor) 
                        VALUES (@NewID, @Title, @Pub, @ISSN, @ABDC, @ISI, @IF)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Title", title ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Pub", publisher ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@ISSN", issn ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@ABDC", abdc ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@ISI", isi ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@IF", impactFactor ?? (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                TempData["Success"] = "Journal successfully added.";
            }
            catch (Exception ex) { TempData["Error"] = "Error: " + ex.Message; }
            return View();
        }

        // --- 3. NEW PUBLICATION (Dynamic for IC, Grant, Award, Editorial) ---
        [HttpGet]
        public IActionResult NewPublication(string type = "Standard")
        {
            ViewBag.Type = type;
            return View();
        }

        [HttpPost]
        public IActionResult NewPublication(string type, string title, int year, string category, string doi, string citation)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"
                        DECLARE @NewID INT = (SELECT ISNULL(MAX(IC_ID), 0) + 1 FROM Publications);
                        INSERT INTO Publications (IC_ID, Title, Publish_Year, Category, DOI, APA_Citation, Validated) 
                        VALUES (@NewID, @Title, @Year, @Cat, @DOI, @Cite, 1)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Title", title ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Year", year);
                        cmd.Parameters.AddWithValue("@Cat", category ?? type); // Fallback to URL type
                        cmd.Parameters.AddWithValue("@DOI", doi ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Cite", citation ?? (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                TempData["Success"] = $"{type} Publication successfully added.";
            }
            catch (Exception ex) { TempData["Error"] = "Error: " + ex.Message; }
            ViewBag.Type = type;
            return View();
        }

        // --- 4. LINK SCHOLAR TO PUBLICATION ---
        [HttpGet] public IActionResult LinkScholar() => View();

        [HttpPost]
        public IActionResult LinkScholar(int scholarId, int icId, int sequence)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Scholar_Publications (Scholar_ID, IC_ID, Author_Sequence) VALUES (@SID, @IC, @Seq)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@SID", scholarId);
                        cmd.Parameters.AddWithValue("@IC", icId);
                        cmd.Parameters.AddWithValue("@Seq", sequence);
                        cmd.ExecuteNonQuery();
                    }
                }
                TempData["Success"] = "Scholar successfully linked to Publication.";
            }
            catch (Exception ex) { TempData["Error"] = "Error: Could not link. Verify IDs exist. " + ex.Message; }
            return View();
        }
    }
}