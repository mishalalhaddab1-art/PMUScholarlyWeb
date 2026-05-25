using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PMUScholarlyWeb.Models;
using System;

namespace PMUScholarlyWeb.Controllers
{
    public class ReportsController : Controller
    {
        private readonly string _connectionString;
        public ReportsController(IConfiguration configuration) { _connectionString = configuration.GetConnectionString("DefaultConnection"); }

        public IActionResult Index()
        {
            var data = new ReportDashboardViewModel();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_Dean_DepartmentComparison ORDER BY Total_Publications DESC", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) data.DepartmentComparisons.Add(new DepartmentComparison { Department = reader["Department"].ToString(), TotalFaculty = Convert.ToInt32(reader["Total_Faculty"]), TotalCitations = Convert.ToInt32(reader["Total_Citations"]), TotalPublications = Convert.ToInt32(reader["Total_Publications"]), AvgImpactFactor = Convert.ToDouble(reader["Avg_ImpactFactor"]) });

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_Dean_DepartmentProductivity ORDER BY Publish_Year DESC", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) data.DepartmentProductivities.Add(new DepartmentProductivity { Department = reader["Department"].ToString(), PublishYear = reader["Publish_Year"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Publish_Year"]), Publications = reader["Publications"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Publications"]) });

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_Dean_SjrReport ORDER BY SJR DESC", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) data.SjrReports.Add(new SjrReport { Department = reader["Department"].ToString(), Title = reader["Title"].ToString(), PublishYear = reader["Publish_Year"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Publish_Year"]), JournalTitle = reader["Journal_Title"].ToString(), SjrScore = Convert.ToDouble(reader["SJR"]) });

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_Dean_IsiRankReport", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) data.IsiRankReports.Add(new IsiRankReport { Department = reader["Department"].ToString(), Title = reader["Title"].ToString(), PublishYear = reader["Publish_Year"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Publish_Year"]), JournalTitle = reader["Journal_Title"].ToString(), IsiRank = reader["Journal_ISI_Rank"].ToString() });

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_Dean_DepartmentFinance", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) data.DepartmentFinances.Add(new DepartmentFinance { Department = reader["Department"].ToString(), FinancedByUni = Convert.ToInt32(reader["Financed_By_Uni"]), FinancedByAuthor = Convert.ToInt32(reader["Financed_By_Author"]), FinancedByOther = Convert.ToInt32(reader["Financed_By_Other"]) });

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_Dean_AacsbTracker", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) data.AacsbTrackers.Add(new AacsbTracker { Department = reader["Department"] == DBNull.Value ? "Unknown" : reader["Department"].ToString(), RankName = reader["Rank_Name"].ToString(), TotalPublications = reader["Total_Publications"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Total_Publications"]), ActiveFaculty = reader["Active_Faculty"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Active_Faculty"]) });

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_Dean_IsiHighImpact ORDER BY ImpactFactor DESC", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) data.IsiHighImpacts.Add(new IsiHighImpact { Department = reader["Department"].ToString(), Title = reader["Title"].ToString(), PublishYear = reader["Publish_Year"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Publish_Year"]), JournalTitle = reader["Journal_Title"].ToString(), ImpactFactor = reader["ImpactFactor"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["ImpactFactor"]) });

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_Dean_PredatoryRiskAlerts", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) data.PredatoryRisks.Add(new PredatoryRisk { Department = reader["Department"].ToString(), Title = reader["Title"].ToString(), JournalTitle = reader["Journal_Title"].ToString(), FacultyName = reader["Faculty_Name"].ToString() });

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_Dean_FacultyPromotionWatchlist", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) data.FacultyPromotions.Add(new FacultyPromotion { Department = reader["Department"].ToString(), FacultyName = reader["Faculty_Name"].ToString(), Email = reader["Email"].ToString(), HIndex = reader["H_Index"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["H_Index"]), Citations = reader["Citations"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Citations"]), TotalPapers = reader["Total_Papers"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Total_Papers"]) });

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_Dean_DataQualityAudit", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) data.DataQualityAudits.Add(new DataQualityAudit { Department = reader["Department"].ToString(), Title = reader["Title"].ToString(), QualityIssue = reader["Quality_Issue"].ToString() });
                }
                ViewBag.DbError = null;
            }
            catch (Exception ex) { ViewBag.DbError = ex.Message; }
            return View(data);
        }
    }
}