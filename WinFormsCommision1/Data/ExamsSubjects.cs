using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsCommision1.Data
{
    public class ExamsSubjects
    {
        [Key]
        public int IdSubject { get; set; }

        public string SubjectName { get; set; }
    }
}
