using System.Collections.Generic;

namespace PMUScholarlyWeb.Models
{
    public class ReportDashboardViewModel
    {
        // --- 1. EXISTING EXECUTIVE DASHBOARD DATA ---
        public List<DepartmentComparison> DepartmentComparisons { get; set; } = new List<DepartmentComparison>();
        public List<DepartmentProductivity> DepartmentProductivities { get; set; } = new List<DepartmentProductivity>();
        public List<SjrReport> SjrReports { get; set; } = new List<SjrReport>();
        public List<IsiRankReport> IsiRankReports { get; set; } = new List<IsiRankReport>();
        public List<DepartmentFinance> DepartmentFinances { get; set; } = new List<DepartmentFinance>();
        public List<AacsbTracker> AacsbTrackers { get; set; } = new List<AacsbTracker>();
        public List<IsiHighImpact> IsiHighImpacts { get; set; } = new List<IsiHighImpact>();
        public List<PredatoryRisk> PredatoryRisks { get; set; } = new List<PredatoryRisk>();
        public List<FacultyPromotion> FacultyPromotions { get; set; } = new List<FacultyPromotion>();
        public List<DataQualityAudit> DataQualityAudits { get; set; } = new List<DataQualityAudit>();

        // --- 2. NEW: LEGACY COBA REPORTS CONTAINER ---
        // This exactly matches the class we just created in CobaModels.cs!
        public CobaReportsContainer COBAReports { get; set; } = new CobaReportsContainer();
    }

    // --- SUPPORTING DASHBOARD CLASSES ---
    public class DepartmentComparison { public string Department { get; set; } public int TotalFaculty { get; set; } public int TotalCitations { get; set; } public int TotalPublications { get; set; } public double AvgImpactFactor { get; set; } }
    public class DepartmentProductivity { public string Department { get; set; } public int? PublishYear { get; set; } public int Publications { get; set; } }
    public class SjrReport { public string Department { get; set; } public string Title { get; set; } public int? PublishYear { get; set; } public string JournalTitle { get; set; } public double SjrScore { get; set; } }
    public class IsiRankReport { public string Department { get; set; } public string Title { get; set; } public int? PublishYear { get; set; } public string JournalTitle { get; set; } public string IsiRank { get; set; } }
    public class DepartmentFinance { public string Department { get; set; } public int FinancedByUni { get; set; } public int FinancedByAuthor { get; set; } public int FinancedByOther { get; set; } }
    public class AacsbTracker { public string Department { get; set; } public string RankName { get; set; } public int TotalPublications { get; set; } public int ActiveFaculty { get; set; } }
    public class IsiHighImpact { public string Department { get; set; } public string Title { get; set; } public int? PublishYear { get; set; } public string JournalTitle { get; set; } public double? ImpactFactor { get; set; } }
    public class PredatoryRisk { public string Department { get; set; } public string Title { get; set; } public string JournalTitle { get; set; } public string FacultyName { get; set; } }
    public class FacultyPromotion { public string Department { get; set; } public string FacultyName { get; set; } public string Email { get; set; } public int? HIndex { get; set; } public int? Citations { get; set; } public int TotalPapers { get; set; } }
    public class DataQualityAudit { public string Department { get; set; } public string Title { get; set; } public string QualityIssue { get; set; } }

    // --- SCHOLAR PROFILE CLASSES ---
    public class ScholarProfileViewModel
    {
        public int ScholarId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
        public int HIndex { get; set; }
        public int Citations { get; set; }
        public List<PublicationModel> Publications { get; set; } = new List<PublicationModel>();
    }
    public class PublicationModel { public string Title { get; set; } public int? Year { get; set; } public string JournalName { get; set; } public string DOI { get; set; } }
}