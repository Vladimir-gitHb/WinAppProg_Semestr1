using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsCommision1.Data
{
    public class FieldsOfStudy
    {
        [Key]
        public int IdField { get; set; }

        [ForeignKey(nameof(Applicant))]
        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; }

        public string NameOfField { get; set; }

        public string CodeOfField { get; set; }
    }
}
