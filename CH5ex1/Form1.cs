using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CH5ex1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bCALCULATE_Click(object sender, EventArgs e)
        {
            //string Name;
            //double programing, database, networking;


            //Name=txtstudentname.Text.Trim();

            //if(Name == "")
            //{
            //    MessageBox.Show("soo gali magacaga");
            //    return;
            //}





            /// creating variables
            string studentname;
            double programming, database, networking;
            //reading names
            studentname = txtstudentname.Text.Trim();
            if (studentname == "")
            {

                MessageBox.Show("magacaga soo gali");
                return;
            }

            if (!char.IsUpper(studentname[0]) ||
                    !studentname.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("magaca waa inuu ka bilowdaa capital letter io xarfo bas inlasoo gliyo");
                return;
            }

            try
            {
                programming = double.Parse(txtprogramingmark.Text);
                database = double.Parse(txtdatabasemark.Text);
                networking = double.Parse(txtnetworkmark.Text);
                //checking validation marks
                if (!validateMarks(programming, database, networking))
                {
                    MessageBox.Show("please ha udhaxeeyo 0-100");
                    return;
                }
                double sums = sum(programming, database, networking);
                ltotal.Text = sums.ToString();
                //double averages=average(programming,database,networking);
                double avg = averagess(sums);
                lavege.Text = avg.ToString("F2");
                //calculate grade
                string grade = grades(avg);
                lgrad.Text = grade;
                string status = resultStatus(avg);
                lresultS.Text = status;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("marks waxa loo ogolyhy double oo kaliya");

            }
        }
        //creating methods
        //Validation method= checking (marks >0<100)
        public bool validateMarks(double p, double d, double n)
        {
            //making decicion
            if (p < 0 || p > 100 && d < 0 || d > 100 && n < 0 || n > 100)
            {
                return false;
            }
            return true;
        }

        public double sum(double p, double d, double n)
        {
            //Create local variable to store sum
            double sum = p + d + n;
            return sum;
        }
        //Createfunction to calculate average
        //public double average(double p, double d, double n) { 
        //    double total= p + d + n;
        //    double average = total/3;
        //    return average;
        //}
        public double averagess(double total)
        {

            double average = total / 3.0;
            return average;
        }
        //calculate the grade
        public string grades(double grades)
        {
            if (grades >= 90)
            {
                return "A";
            }
            else if (grades >= 50)
            {
                return "Pass";
            }
            else
                return "Fail";

        }
        public string resultStatus(double avg)
        {
            if (avg >= 50)
                return "Pass";
            else
                return "Fail";
        }
    }

}
        
