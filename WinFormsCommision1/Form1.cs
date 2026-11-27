using Microsoft.EntityFrameworkCore;
using WinFormsCommision1.Data;

namespace WinFormsCommision1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


        }
        public void ApplicantCreate()
        {
            // Create
            using (var context = new CommisionContext())
            {
                var applicant = new Applicant
                {
                    LastName = "Иванов",
                    FirstName = "Иван",
                    MiddleName = "Иванович",
                    DateOfBirth = "23.04.2005",
                    PhoneNumber = "+78964364",
                    Email = "example@mail.com"
                };
                context.Applicants.Add(applicant);
                context.SaveChanges();
            }
        }
        public void ApplicantUpdate()
        {
            // Update
            using (var context = new CommisionContext())
            {
                var applicant = context.Applicants.FirstOrDefault();
                if (applicant != null)
                {
                    applicant.PhoneNumber = "9999999999999999";
                    context.SaveChanges();
                }
            }
        }
        public void ApplicantRead()
        {
            // Read
            using (var context = new CommisionContext())
            {
                var applicant = context.Applicants.ToList();
                foreach (var s in applicant)
                {
                    Console.WriteLine(s.LastName);
                }
            }
        }
        public void ApplicantDelete()
        {
            // Delete
            using (var context = new CommisionContext())
            {
                var applicant = context.Applicants.FirstOrDefault();
                if (applicant != null)
                {
                    context.Applicants.Remove(applicant);
                    context.SaveChanges();
                }
            }
        }
    }
}
