using Microsoft.EntityFrameworkCore;
using WinFormsCommision1.Data;
using Application = System.Windows.Forms.Application;

namespace WinFormsCommision1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            var applicants = new List<Applicant>()
            {
                new Applicant
                {
                    LastName = "Иванов",
                    FirstName = "Иван",
                    MiddleName = "Иванович",
                    DateOfBirth = "21.05.2003",
                    PhoneNumber = "1234567890",
                    Email = "example@mail.com"
                },
                new Applicant
                {
                    LastName = "Петров",
                    FirstName = "Петр",
                    MiddleName = "Петрович",
                    DateOfBirth = "21.04.2004",
                    PhoneNumber = "2345678901",
                    Email = "example1@mail.com"
                }
            };
            dataGridViewCommision.DataSource = applicants;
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

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Найти_Click(object sender, EventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var form = new FormApplicantAdd();
            form.Show();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
