using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsCommision1.Data
{
    public class CommisionContext : DbContext
    {
        public DbSet<Applicant> Applicants { get; set; }
        public DbSet<ApplicantsResult> ApplicantsResults { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<ExamsSubjects> ExamsSubjectss { get; set; }
        public DbSet<FieldsOfStudy> FieldsOfStudys { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=commision.db"); 
    }
}
