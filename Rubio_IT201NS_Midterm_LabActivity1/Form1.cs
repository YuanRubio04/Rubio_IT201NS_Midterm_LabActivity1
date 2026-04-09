using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rubio_IT201NS_Midterm_LabActivity1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)

        {
            double basicRate = Convert.ToDouble(textBox3.Text);
            double basicHours = Convert.ToDouble(textBox4.Text);
            double basicIncome = basicRate * basicHours;
            textBox5.Text = basicIncome.ToString();

            double honRate = Convert.ToDouble(textBox6.Text);
            double honHours = Convert.ToDouble(textBox7.Text);
            double honIncome = honRate * honHours;
            textBox8.Text = honIncome.ToString();

            double otherRate = Convert.ToDouble(textBox9.Text);
            double otherHours = Convert.ToDouble(textBox10.Text);
            double otherIncome = otherRate * otherHours;
            textBox11.Text = otherIncome.ToString();

            double grossIncome = basicIncome + honIncome + otherIncome;
            textBox12.Text = grossIncome.ToString();

            double sss = string.IsNullOrEmpty(textBox22.Text) ? 0 : Convert.ToDouble(textBox22.Text);
            double philHealth = string.IsNullOrEmpty(textBox23.Text) ? 0 : Convert.ToDouble(textBox23.Text);
            textBox24.Text = "200.00";
            double incomeTax = string.IsNullOrEmpty(textBox25.Text) ? 0 : Convert.ToDouble(textBox25.Text);
        }




        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            textBox13.Clear();
            textBox14.Clear();
            textBox15.Clear();
            textBox16.Clear();
            textBox17.Clear();
            textBox18.Clear();
            textBox19.Clear();
            textBox20.Clear();
            textBox21.Clear();
            textBox22.Clear();
            textBox23.Clear();
            textBox24.Clear();
            textBox25.Clear();
            textBox26.Clear();
            textBox27.Clear();
            textBox28.Clear();
            textBox29.Clear();
            textBox30.Clear();
            textBox31.Clear();
            textBox32.Clear();
        }

        private void textBox32_TextChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox22_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox25_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {


            double regDeductions = Convert.ToDouble(textBox22.Text) +
                Convert.ToDouble(textBox23.Text) +
                Convert.ToDouble(textBox24.Text) +
                Convert.ToDouble(textBox25.Text);

            double sssLoan = string.IsNullOrEmpty(textBox26.Text) ? 0 : Convert.ToDouble(textBox26.Text);
            double pagibigLoan = string.IsNullOrEmpty(textBox27.Text) ? 0 : Convert.ToDouble(textBox27.Text);
            double facultySavings = string.IsNullOrEmpty(textBox28.Text) ? 0 : Convert.ToDouble(textBox28.Text);
            double facultyLoan = string.IsNullOrEmpty(textBox29.Text) ? 0 : Convert.ToDouble(textBox29.Text);
            double salaryLoan = string.IsNullOrEmpty(textBox30.Text) ? 0 : Convert.ToDouble(textBox30.Text);
            double otherLoans = string.IsNullOrEmpty(textBox31.Text) ? 0 : Convert.ToDouble(textBox31.Text);

            double otherDeductionsTotal = sssLoan + pagibigLoan + facultySavings + facultyLoan + salaryLoan + otherLoans;

            double totalDeductions = regDeductions + otherDeductionsTotal;
            textBox32.Text = totalDeductions.ToString();

            double gross = Convert.ToDouble(textBox12.Text);
            double netIncome = gross - totalDeductions;
            textBox13.Text = netIncome.ToString();

        }

        private void textBox26_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox31_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)

        {
         
            string summary = $"--- PAYSLIP REPORT ---\n" +
                             $"Company : Lyceum of the Philippines University Cavite\n" +
                             $"Employee Code : {textBox1.Text}\n" +
                             $"Employee: {textBox14.Text} {textBox15.Text} {textBox16.Text}\n" +
                             $"Department : {textBox2.Text}\n" +
                             $"Cut Off : {textBox19.Text}\n" +
                             $"Pay Period : {textBox19.Text}\n" +
                             $"Basic Pay : {textBox5.Text}\n" +
                             $"Honorarium : {textBox8.Text}\n" +
                             $"Overtime : {textBox11.Text}\n" +
                            
                             $"Gross Income: {textBox12.Text}\n" +
                             $"Total Deductions: {textBox32.Text}\n" +
                             $"Net Pay: {textBox13.Text}\n" +

                             $"----------------------";

            MessageBox.Show(summary, "PAYSLIP REPORT");
        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox19_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
