using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuizApp.Models
{
    public class ExamReportViewModel
    {
        public string Student { get; set; }
        public string Ispit { get; set; }
        public int? Poeni { get; set; }
        public DateTime? Datum { get; set; }

        public int ExamId { get; set; }
    }
}