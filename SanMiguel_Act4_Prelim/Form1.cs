using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SanMiguel_Act4_Prelim
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void bprateperhourtxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double ratePerHour = double.Parse(bprateperhourtxt.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid Input: Rate / Hour for Basic Pay must be a number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                bprateperhourtxt.Focus();
                bprateperhourtxt.Clear();
            }
        }

        private void orateperhourtxt_TextChanged(object sender, EventArgs e)
        {
            double otherRate;
            if (!double.TryParse(orateperhourtxt.Text, out otherRate))
            {
                MessageBox.Show("Invalid input: Rate / Hour for Other Income must be a number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                orateperhourtxt.SelectAll();
                orateperhourtxt.Focus();
            }
        }

        private void calculatebtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(employeenumbertxt.Text) ||
                string.IsNullOrWhiteSpace(firstnametxt.Text) ||
                 string.IsNullOrWhiteSpace(middlenametxt.Text) ||
                  string.IsNullOrWhiteSpace(surnametxt.Text) ||
                   string.IsNullOrWhiteSpace(civilstatustxt.Text) ||
                    string.IsNullOrWhiteSpace(designationtxt.Text))
 
            {
                MessageBox.Show("Please fill in all required fields before calculating.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            { 
                try
                {
                }
                catch (Exception ee)
                {
                    MessageBox.Show("An error has occurred during calculation: " + ee.Message);
                }
            }
        }
    }
}
