using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PMUScholarlyWeb.Models;
using System;
using System.Collections.Generic;

namespace PMUScholarlyWeb.Controllers
{
    public class COBAReportsController : Controller
    {
        private readonly string _connectionString;

        public COBAReportsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // 1. THE SWITCHBOARD MENU
        public IActionResult Index()
        {
            return View();
        }

        // 2. FACULTY SELECTION (For Dr. Bassem style report)
        public IActionResult ChooseFaculty()
        {
            var facultyList = new List<PMUFacultyDto>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_COBA_PMUFaculty ORDER BY LastName", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        facultyList.Add(new PMUFacultyDto
                        {
                            Scholar_ID = Convert.ToInt32(reader["Scholar_ID"]),
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Department = reader["Department"] == DBNull.Value ? "" : reader["Department"].ToString()
                        });
                    }
                }
            }
            return View(facultyList);
        }

        // 3. PUBLICATIONS BY SPECIFIC FACULTY (Stored Procedure)
        public IActionResult PublicationsForFaculty(int id)
        {
            var publications = new List<FacultyPublicationDto>();
            string facultyName = "Unknown Scholar";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_COBA_PublicationsForFaculty", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Scholar_ID", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            facultyName = reader["FacultyName"].ToString(); // Capture name for header
                            publications.Add(new FacultyPublicationDto
                            {
                                Department = reader["Department"] == DBNull.Value ? "" : reader["Department"].ToString(),
                                FacultyName = facultyName,
                                PublishYear = reader["Publish_Year"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Publish_Year"]),
                                APACitation = reader["APA_Citation"] == DBNull.Value ? "Citation Missing" : reader["APA_Citation"].ToString(),
                                DOI = reader["DOI"] == DBNull.Value ? "" : reader["DOI"].ToString(),
                                IsJournal = Convert.ToBoolean(reader["Is_Journal"]),
                                IsConference = Convert.ToBoolean(reader["Is_Conference"]),
                                IsBook = Convert.ToBoolean(reader["Is_Book"]),
                                JournalTitle = reader["Journal_Title"] == DBNull.Value ? "" : reader["Journal_Title"].ToString(),
                                ISIRank = reader["Journal_ISI_Rank"] == DBNull.Value ? "" : reader["Journal_ISI_Rank"].ToString(),
                                ScopusRank = reader["Journal_Scopus_Rank"] == DBNull.Value ? "" : reader["Journal_Scopus_Rank"].ToString(),
                                ABDCRank = reader["Journal_ABDC_Rank"] == DBNull.Value ? "" : reader["Journal_ABDC_Rank"].ToString(),
                                ImpactFactor = reader["ImpactFactor"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["ImpactFactor"])
                            });
                        }
                    }
                }
            }
            ViewBag.FacultyName = facultyName;
            return View(publications);
        }

        // 4. BOOKS ONLY REPORT (View)
        public IActionResult BooksOnly()
        {
            var books = new List<BookCitationDto>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_COBA_BooksOnly ORDER BY Publish_Year DESC", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(new BookCitationDto
                        {
                            IC_ID = Convert.ToInt32(reader["IC_ID"]),
                            Title = reader["Title"].ToString(),
                            Publish_Year = reader["Publish_Year"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Publish_Year"]),
                            APA_Citation = reader["APA_Citation"] == DBNull.Value ? "" : reader["APA_Citation"].ToString()
                        });
                    }
                }
            }
            return View(books);
        }
        // 5. MASTER JOURNAL LIST
        public IActionResult JournalList()
        {
            var journals = new List<JournalListItemDto>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_COBA_JournalListWithCount ORDER BY Total_Publications DESC", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        journals.Add(new JournalListItemDto
                        {
                            Journal_ID = Convert.ToInt32(reader["Journal_ID"]),
                            Journal_Title = reader["Journal_Title"].ToString(),
                            Publisher = reader["Publisher"] == DBNull.Value ? "" : reader["Publisher"].ToString(),
                            Journal_ABDC_Rank = reader["Journal_ABDC_Rank"] == DBNull.Value ? "" : reader["Journal_ABDC_Rank"].ToString(),
                            Journal_ISI_Rank = reader["Journal_ISI_Rank"] == DBNull.Value ? "" : reader["Journal_ISI_Rank"].ToString(),
                            ImpactFactor = reader["ImpactFactor"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["ImpactFactor"])
                        });
                    }
                }
            }
            return View(journals);
        }

        // 6. STRATEGIC & SUSTAINABILITY ICs
        public IActionResult StrategicICs()
        {
            var pubs = new List<StrategicICDto>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_COBA_StrategicSustainabilityICs ORDER BY Publish_Year DESC", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        pubs.Add(new StrategicICDto
                        {
                            IC_ID = Convert.ToInt32(reader["IC_ID"]),
                            Title = reader["Title"].ToString(),
                            Publish_Year = reader["Publish_Year"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Publish_Year"]),
                            APA_Citation = reader["APA_Citation"] == DBNull.Value ? "" : reader["APA_Citation"].ToString()
                        });
                    }
                }
            }
            return View(pubs);
        }

        // 7. PUBLICATIONS WITH STUDENTS
        public IActionResult StudentPubs()
        {
            var pubs = new List<StudentCoAuthoredDto>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_COBA_PublicationsWithStudents ORDER BY Publish_Year DESC", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        pubs.Add(new StudentCoAuthoredDto
                        {
                            IC_ID = Convert.ToInt32(reader["IC_ID"]),
                            Title = reader["Title"].ToString(),
                            Publish_Year = reader["Publish_Year"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Publish_Year"]),
                            APA_Citation = reader["APA_Citation"] == DBNull.Value ? "" : reader["APA_Citation"].ToString()
                        });
                    }
                }
            }
            return View(pubs);
        }

        // 8. DATA ENTRY PLACEHOLDER (Prevents crashes)
        public IActionResult DataEntry()
        {
            return Content("Data Entry forms are scheduled for the next deployment phase. Please return to the Switchboard.");
        }
    }
}