using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsCommision1.Data
{
    public class ApplicantsResult
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Applicant))]
        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; }

        [ForeignKey(nameof(ExamsSubjects))]
        public int SubjectId { get; set; }
        public ExamsSubjects Subject {  get; set; }

        public int score { get; set; }
    }
}
