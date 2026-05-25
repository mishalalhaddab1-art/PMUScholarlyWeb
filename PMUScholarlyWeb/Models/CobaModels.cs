using System;
using System.Collections.Generic;

namespace PMUScholarlyWeb.Models
{
    // Master Container for the COBA Reports Module
    public class CobaReportsContainer
    {
        public List<BookCitationDto> BooksOnly { get; set; } = new List<BookCitationDto>();
        public List<JournalListItemDto> Journals { get; set; } = new List<JournalListItemDto>();
        public List<CitationDto> AllCitations { get; set; } = new List<CitationDto>();
        public List<PMUFacultyDto> PMUFaculty { get; set; } = new List<PMUFacultyDto>();
        public List<StrategicICDto> StrategicICs { get; set; } = new List<StrategicICDto>();
        public List<StudentCoAuthoredDto> StudentPubs { get; set; } = new List<StudentCoAuthoredDto>();
    }

    public class BookCitationDto
    {
        public int IC_ID { get; set; }
        public string Title { get; set; }
        public int? Publish_Year { get; set; }
        public string APA_Citation { get; set; }
    }

    public class JournalListItemDto
    {
        public int Journal_ID { get; set; }
        public string Journal_Title { get; set; }
        public string Publisher { get; set; }
        public string ISSN { get; set; }
        public string eISSN { get; set; }
        public double? ImpactFactor { get; set; }
        public string Journal_ISI { get; set; }
        public string Journal_ISI_Rank { get; set; }
        public string Journal_ABDC_Rank { get; set; }
    }

    public class CitationDto
    {
        public int IC_ID { get; set; }
        public string Title { get; set; }
        public int? Publish_Year { get; set; }
        public string APA_Citation { get; set; }
        public string DOI { get; set; }
        public bool Is_Journal { get; set; }
        public bool Is_Conference { get; set; }
        public bool Is_Book { get; set; }
    }

    public class PMUFacultyDto
    {
        public int Scholar_ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
    }

    public class StrategicICDto { public int IC_ID { get; set; } public string Title { get; set; } public int? Publish_Year { get; set; } public string APA_Citation { get; set; } }
    public class StudentCoAuthoredDto { public int IC_ID { get; set; } public string Title { get; set; } public int? Publish_Year { get; set; } public string APA_Citation { get; set; } }

    // DTO for the Complex Stored Procedures (Dr. Bassem Report)
    public class FacultyPublicationDto
    {
        public string Department { get; set; }
        public string FacultyName { get; set; }
        public int? PublishYear { get; set; }
        public string APACitation { get; set; }
        public string DOI { get; set; }
        public bool IsJournal { get; set; }
        public bool IsConference { get; set; }
        public bool IsBook { get; set; }
        public string JournalTitle { get; set; }
        public string ISIRank { get; set; }
        public string ScopusRank { get; set; }
        public string ABDCRank { get; set; }
        public double? ImpactFactor { get; set; }
    }
}