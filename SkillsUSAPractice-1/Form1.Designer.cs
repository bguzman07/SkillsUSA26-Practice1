namespace SkillsUSAPractice_1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            btnCalculate = new Button();
            btnExit = new Button();
            tbFirstName = new TextBox();
            tbLastName = new TextBox();
            tbSSN = new TextBox();
            nudHourlyRateCode = new NumericUpDown();
            tbHoursWorked = new TextBox();
            tbGrossPay = new TextBox();
            tbInsurance = new TextBox();
            tbTaxes = new TextBox();
            tbNetPay = new TextBox();
            btnExplainCodes = new Button();
            ((System.ComponentModel.ISupportInitialize)nudHourlyRateCode).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 26);
            label1.Name = "label1";
            label1.Size = new Size(83, 20);
            label1.TabIndex = 0;
            label1.Text = "First Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 62);
            label2.Name = "label2";
            label2.Size = new Size(82, 20);
            label2.TabIndex = 1;
            label2.Text = "Last Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 100);
            label3.Name = "label3";
            label3.Size = new Size(166, 20);
            label3.TabIndex = 2;
            label3.Text = "Social Security Number:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 172);
            label4.Name = "label4";
            label4.Size = new Size(129, 20);
            label4.TabIndex = 3;
            label4.Text = "Hourly Rate Code:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 211);
            label5.Name = "label5";
            label5.Size = new Size(106, 20);
            label5.TabIndex = 4;
            label5.Text = "Hours Worked:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(369, 26);
            label6.Name = "label6";
            label6.Size = new Size(74, 20);
            label6.TabIndex = 5;
            label6.Text = "Gross Pay:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(369, 66);
            label7.Name = "label7";
            label7.Size = new Size(74, 20);
            label7.TabIndex = 6;
            label7.Text = "Insurance:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(396, 109);
            label8.Name = "label8";
            label8.Size = new Size(47, 20);
            label8.TabIndex = 7;
            label8.Text = "Taxes:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(381, 172);
            label9.Name = "label9";
            label9.Size = new Size(62, 20);
            label9.TabIndex = 8;
            label9.Text = "Net Pay:";
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(381, 239);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(94, 29);
            btnCalculate.TabIndex = 9;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(501, 239);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 29);
            btnExit.TabIndex = 10;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // tbFirstName
            // 
            tbFirstName.Location = new Point(109, 23);
            tbFirstName.Name = "tbFirstName";
            tbFirstName.Size = new Size(156, 27);
            tbFirstName.TabIndex = 11;
            // 
            // tbLastName
            // 
            tbLastName.Location = new Point(109, 59);
            tbLastName.Name = "tbLastName";
            tbLastName.Size = new Size(156, 27);
            tbLastName.TabIndex = 12;
            // 
            // tbSSN
            // 
            tbSSN.Location = new Point(25, 123);
            tbSSN.Name = "tbSSN";
            tbSSN.Size = new Size(240, 27);
            tbSSN.TabIndex = 13;
            // 
            // nudHourlyRateCode
            // 
            nudHourlyRateCode.Location = new Point(156, 170);
            nudHourlyRateCode.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            nudHourlyRateCode.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudHourlyRateCode.Name = "nudHourlyRateCode";
            nudHourlyRateCode.Size = new Size(72, 27);
            nudHourlyRateCode.TabIndex = 14;
            nudHourlyRateCode.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // tbHoursWorked
            // 
            tbHoursWorked.Location = new Point(156, 208);
            tbHoursWorked.Name = "tbHoursWorked";
            tbHoursWorked.Size = new Size(109, 27);
            tbHoursWorked.TabIndex = 15;
            // 
            // tbGrossPay
            // 
            tbGrossPay.Location = new Point(449, 23);
            tbGrossPay.Name = "tbGrossPay";
            tbGrossPay.ReadOnly = true;
            tbGrossPay.Size = new Size(146, 27);
            tbGrossPay.TabIndex = 16;
            // 
            // tbInsurance
            // 
            tbInsurance.Location = new Point(449, 63);
            tbInsurance.Name = "tbInsurance";
            tbInsurance.ReadOnly = true;
            tbInsurance.Size = new Size(146, 27);
            tbInsurance.TabIndex = 17;
            // 
            // tbTaxes
            // 
            tbTaxes.Location = new Point(449, 106);
            tbTaxes.Name = "tbTaxes";
            tbTaxes.ReadOnly = true;
            tbTaxes.Size = new Size(146, 27);
            tbTaxes.TabIndex = 18;
            // 
            // tbNetPay
            // 
            tbNetPay.Location = new Point(449, 169);
            tbNetPay.Name = "tbNetPay";
            tbNetPay.ReadOnly = true;
            tbNetPay.Size = new Size(146, 27);
            tbNetPay.TabIndex = 19;
            // 
            // btnExplainCodes
            // 
            btnExplainCodes.Location = new Point(234, 170);
            btnExplainCodes.Name = "btnExplainCodes";
            btnExplainCodes.Size = new Size(31, 27);
            btnExplainCodes.TabIndex = 20;
            btnExplainCodes.Text = "?";
            btnExplainCodes.UseVisualStyleBackColor = true;
            btnExplainCodes.Click += btnExplainCodes_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(631, 289);
            Controls.Add(btnExplainCodes);
            Controls.Add(tbNetPay);
            Controls.Add(tbTaxes);
            Controls.Add(tbInsurance);
            Controls.Add(tbGrossPay);
            Controls.Add(tbHoursWorked);
            Controls.Add(nudHourlyRateCode);
            Controls.Add(tbSSN);
            Controls.Add(tbLastName);
            Controls.Add(tbFirstName);
            Controls.Add(btnExit);
            Controls.Add(btnCalculate);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Employee Weekly Pay Calculator";
            ((System.ComponentModel.ISupportInitialize)nudHourlyRateCode).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Button btnCalculate;
        private Button btnExit;
        private TextBox tbFirstName;
        private TextBox tbLastName;
        private TextBox tbSSN;
        private NumericUpDown nudHourlyRateCode;
        private TextBox tbHoursWorked;
        private TextBox tbGrossPay;
        private TextBox tbInsurance;
        private TextBox tbTaxes;
        private TextBox tbNetPay;
        private Button btnExplainCodes;
    }
}
