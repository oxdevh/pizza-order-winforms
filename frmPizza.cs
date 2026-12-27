using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project
{
    public partial class frmPizza : Form
    {
        public frmPizza()
        {
            InitializeComponent();
        }
        private string GetToppingsText()
        {
            string sToppings = "";
            if (chkExtraChees.Checked)
            {
                sToppings += "Extra Cheese, ";
            }

            if (chkOnion.Checked)
            {
                sToppings += "Onion, ";
            }

            if (chkMushrooms.Checked)
            {
                sToppings += "Mushrooms, ";
            }

            if (chkOlives.Checked)
            {
                sToppings += "Olives, ";
            }

            if (chkTomatoes.Checked)
            {
                sToppings += "Tomatoes, ";
            }

            if (chkGreenPeppers.Checked)
            {
                sToppings += "Green Peppers, ";
            }

            if (sToppings.EndsWith(", "))
            {
                sToppings = sToppings.Substring(0, sToppings.Length - 2).Trim();
            }

            return sToppings == "" ? "No Toppings" : sToppings;
        }

        private int GetTotalPrice()
        {
            int TotalPrice = 0;
            if (rbSmall.Checked)
            {
                TotalPrice = TotalPrice + 10;
            } 

            if (rbMeduim.Checked)
            {
                TotalPrice = TotalPrice + 20;
            }

            if (rbLarge.Checked)
            {
                TotalPrice = TotalPrice + 30;
            }

            if (rbThinCrust.Checked)
            {
                TotalPrice = TotalPrice + 10;
            }
            if (rbThickCrust.Checked)
            {
                TotalPrice = TotalPrice + 20;
            }

            if (chkExtraChees.Checked)
            {
                TotalPrice = TotalPrice + 5;
            }

            if (chkOnion.Checked)
            {
                TotalPrice = TotalPrice + 5;
            }

            if (chkMushrooms.Checked)
            {
                TotalPrice = TotalPrice + 5;
            }

            if (chkOlives.Checked)
            {
                TotalPrice = TotalPrice + 5;
            }

            if (chkTomatoes.Checked)
            {
                TotalPrice = TotalPrice + 5;
            }

            if (chkGreenPeppers.Checked)
            {
                TotalPrice = TotalPrice + 5;
            }
            /**/

            return TotalPrice;
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();

        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                gbSize.Enabled = false;
                gbToppings.Enabled = false;
                gbCrustType.Enabled = false;
                gbWhereToEat.Enabled = false;
                btnOrderPizza.Enabled = false;
            }

        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            gbSize.Enabled = true;
            gbToppings.Enabled = true;
            gbCrustType.Enabled = true;
            gbWhereToEat.Enabled = true;

            btnOrderPizza.Enabled = true;

            rbMeduim.Checked = true;
            rbThinCrust.Checked = true;
            rbEatIn.Checked = true;

            chkExtraChees.Checked = false;
            chkOnion.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkTomatoes.Checked = false;
            chkGreenPeppers.Checked = false;
        }

        private void frmPizza_Load(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        private void UpdateOrderSummary()
        {
            if (rbLarge.Checked)
                labSize.Text = "Size: Large";
            else if (rbMeduim.Checked)
                labSize.Text = "Size: Medium";
            else
                labSize.Text = "Size: Small";

            labCrustType.Text = rbThickCrust.Checked
                ? "Crust Type: Thick Crust"
                : "Crust Type: Thin Crust";

            labWhereToEat.Text = rbTakeOut.Checked
                ? "Where To Eat: Take Out"
                : "Where To Eat: Eat In";

            labToppingsChose.Text = GetToppingsText();
            labTotalPrice.Text = "$" + GetTotalPrice();
        }
    }
}
