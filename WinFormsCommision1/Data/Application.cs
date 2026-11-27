using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsCommision1.Data
{
    public class Application
    {
        [Key]
        public int IdApplication { get; set; }

        [ForeignKey(nameof(Applicant))]
        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; }

        public string status { get; set; }

        public string submitionDate { get; set; }


    }
}
