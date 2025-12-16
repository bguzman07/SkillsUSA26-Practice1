using Microsoft.VisualBasic;

namespace SkillsUSAPractice_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Validates the data entered by the user
            if (ValidateData())
            {
                // Given fields by user
                string firstName = tbFirstName.Text;
                string lastName = tbLastName.Text;
                string ssn = tbSSN.Text;
                int rateCode = Convert.ToInt32(nudHourlyRateCode.Value);
                int hoursWorked = Convert.ToInt32(tbHoursWorked.Text);


                // Calculated fields
                decimal payRate = 0;
                decimal grossPay = 0;
                decimal insurance = 0;
                decimal taxes = 0;
                decimal netPay = 0;
                int overtimeHours = 0;

                // Sets pay rate according to rateCode
                if (rateCode == 1) { payRate = 10.00M; }
                if (rateCode == 2) { payRate = 12.50M; }
                if (rateCode == 3) { payRate = 15.00M; }
                if (rateCode == 4) { payRate = 17.50M; }
                if (rateCode == 5) { payRate = 20.00M; }

                // Checks for overtime and calculates gross pay
                if (hoursWorked > 40)
                {
                    overtimeHours = hoursWorked - 40; hoursWorked = 40;
                }
                grossPay = hoursWorked * payRate + overtimeHours * (payRate * 1.5m);

                // Calculates rest of values
                insurance = grossPay * .05m;
                taxes = grossPay * .1m;
                netPay = grossPay - taxes - insurance;

                // Sets text boxes to the calculated values
                tbGrossPay.Text = grossPay.ToString("C");
                tbInsurance.Text = insurance.ToString("C");
                tbTaxes.Text = taxes.ToString("C");
                tbNetPay.Text = netPay.ToString("C");
            }
        }

        private bool ValidateData()
        {
            Validation validation = new Validation();
            string msg = "";

            msg += validation.isValid(tbFirstName.Text, "First name");
            msg += validation.isValid(tbLastName.Text, "Last name");
            msg += validation.isValid(tbSSN.Text, "Social Security Number");
            msg += validation.isValid(tbHoursWorked.Text, "Hours Worked");

            if (msg == "")
            {
                return true;
            }
            else
            {
                MessageBox.Show(msg, "Entry Error");
                return false;
            }
        }

        private void btnExplainCodes_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Each number represents each of the\r\nfollowing pay amounts:\r\n" +
                "   1 = $10.00\r\n" +
                "   2 = $12.50\r\n" +
                "   3 = $15.00\r\n" +
                "   4 = $17.50\r\n" +
                "   5 = $20.00", 
                "Pay Rate Codes");
        }
    }
}
