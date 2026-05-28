// Created by Raymond James Tilstone
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mzansi_Tech_Contractors_Payroll_System
{
    public partial class Form1 : Form
    {
        // Constant declaration and initialization
        private double hourlyRate = 950.00;
        private double UIF = 0.01;
        private double membershipFee = 0.13;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcNetPay_Click(object sender, EventArgs e)
        {
            // Variable declaration and initialization
            string name;
            int hoursWorked;
            int numDependents;
            double grossPay = 0, netPay = 0, uifDeduction = 0, payeDeduction = 0, totalDeductions = 0, membership = 0;

            try
            {
                // Saving the user-input from the text boxes to the variables
                name = txtName.Text;

                // Validate Contractor Name
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Contractor name is required.", "Validation Error");
                    return;
                }

                // Validate Hours Worked
                if (!int.TryParse(txtHours.Text, out hoursWorked) || hoursWorked <= 0)
                {
                    MessageBox.Show("Hours worked must be a positive numeric value.", "Validation Error");
                    return;
                }

                // Validate Dependents
                if (!int.TryParse(txtDependents.Text, out numDependents) || numDependents < 0 || numDependents > 10)
                {
                    MessageBox.Show("Dependents must be a numeric value between 0 and 10.", "Validation Error");
                    return;
                }

                // Calculating the gross pay 
                grossPay = hoursWorked * hourlyRate;

                // Calculating the UIF deduction amount
                uifDeduction = grossPay * UIF;

                // Calculating the PAYE deduction amount 
                payeDeduction = (grossPay - (grossPay * 0.0575 * numDependents)) * 0.25;

                // Calculating the membership fee
                membership = grossPay * membershipFee;

                // Calculating the sum of the deductions
                totalDeductions = uifDeduction + payeDeduction + membership;

                // Calculating the net pay
                netPay = grossPay - uifDeduction - payeDeduction - membership;

                // Displaying all of the results and outputs using the corresponding text boxes
                txtGross.Text = Convert.ToString($"{grossPay:C}");
                txtPaye.Text = Convert.ToString($"{payeDeduction:C}");
                txtUif.Text = Convert.ToString($"{uifDeduction:C}");
                txtMemFee.Text = Convert.ToString($"{membership:C}");
                txtDeductions.Text = Convert.ToString($"{totalDeductions:C}");
                txtNetPay.Text = Convert.ToString($"{netPay:C}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error has occurred" + ex.Message, "Error");
            }
            
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Clearing the text boxes text content
            txtName.Clear();
            txtHours.Clear();
            txtDependents.Clear();
            txtGross.Clear();
            txtPaye.Clear();
            txtUif.Clear();
            txtMemFee.Clear();
            txtDeductions.Clear();
            txtNetPay.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Closing the form
            this.Close();
        }
    }
}
