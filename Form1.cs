using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaDesktopApp
{
    public partial class Form1 : Form
    {

        
        private void calcTotalPrice()
        {
            double sum = 0;

            // Use Convert.ToDouble() for a safer conversion
            sum += Convert.ToDouble(gbSize.Tag);
            sum += Convert.ToDouble(gbToppings.Tag);
            sum += Convert.ToDouble(gbWhereToEat.Tag);
            sum += Convert.ToDouble(gbCrustType.Tag);

            lbSum.Text = sum.ToString("C"); // Format as currency

            List<string> toppings = new List<string>();

            if (chkExtraCheese.Checked)
                toppings.Add(chkExtraCheese.Text);

            if (chkTomatoes.Checked)
                toppings.Add(chkTomatoes.Text);

            if (chkOlives.Checked)
                toppings.Add(chkOlives.Text);

            if (chkOnion.Checked)
                toppings.Add(chkOnion.Text);

            if (chkMushrooms.Checked)
                toppings.Add(chkMushrooms.Text);

            if (chkGreenPeppers.Checked)
                toppings.Add(chkGreenPeppers.Text);

            string t = string.Join(", ", toppings);
            lbToopingsValue.Text = t;





        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lbSizeValue.Text = null;
            lbToopingsValue.Text = null;
            lbCrustValue.Text = null;
            lbWhereToEatValue.Text = null;
            calcTotalPrice();
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            lbSizeValue.Text = rbSmall.Text;
            gbSize.Tag= rbSmall.Tag;
            calcTotalPrice();
        }


        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            lbSizeValue.Text = rbMedium.Text;
            gbSize.Tag = rbMedium.Tag;
            calcTotalPrice();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            lbSizeValue.Text = rbLarge.Text;
            gbSize.Tag = rbLarge.Tag;
            calcTotalPrice();

        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            lbCrustValue.Text = rbThinCrust.Text;
            gbCrustType.Tag=rbThinCrust.Tag;
            calcTotalPrice();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            lbCrustValue.Text=rbThickCrust.Text;
            gbCrustType.Tag= rbThickCrust.Tag;
            calcTotalPrice();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            lbWhereToEatValue.Text = rbEatIn.Text;
            gbWhereToEat.Tag = rbEatIn.Tag;
            calcTotalPrice();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            lbWhereToEatValue.Text = rbTakeOut.Text;
            gbWhereToEat.Tag = rbTakeOut.Tag;
            calcTotalPrice();

        }

        private void chkExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            double currentTotal = Convert.ToDouble(gbToppings.Tag);

            
            if (chkExtraCheese.Checked)  
                currentTotal += Convert.ToDouble(chkExtraCheese.Tag);
            else
                currentTotal -= Convert.ToDouble(chkExtraCheese.Tag);
                  
            gbToppings.Tag = currentTotal;
            calcTotalPrice();

        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            double currentTotal = Convert.ToDouble(gbToppings.Tag);


            if (chkMushrooms.Checked)
                currentTotal += Convert.ToDouble(chkMushrooms.Tag);
            else
                currentTotal -= Convert.ToDouble(chkMushrooms.Tag);

            gbToppings.Tag = currentTotal;
            calcTotalPrice();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            double currentTotal = Convert.ToDouble(gbToppings.Tag);


            if (chkTomatoes.Checked)
                currentTotal += Convert.ToDouble(chkTomatoes.Tag);
            else
                currentTotal -= Convert.ToDouble(chkTomatoes.Tag);

            gbToppings.Tag = currentTotal;
            calcTotalPrice();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            double currentTotal = Convert.ToDouble(gbToppings.Tag);


            if (chkOnion.Checked)
                currentTotal += Convert.ToDouble(chkOnion.Tag);
            else
                currentTotal -= Convert.ToDouble(chkOnion.Tag);

            gbToppings.Tag = currentTotal;
            calcTotalPrice();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            double currentTotal = Convert.ToDouble(gbToppings.Tag);


            if (chkOlives.Checked)
                currentTotal += Convert.ToDouble(chkOlives.Tag);
            else
                currentTotal -= Convert.ToDouble(chkOlives.Tag);

            gbToppings.Tag = currentTotal;
            calcTotalPrice();
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            double currentTotal = Convert.ToDouble(gbToppings.Tag);

            if (chkGreenPeppers.Checked)
                currentTotal += Convert.ToDouble(chkGreenPeppers.Tag);
            else
                currentTotal -= Convert.ToDouble(chkGreenPeppers.Tag);

            gbToppings.Tag = currentTotal;
            calcTotalPrice();

        }

        private void lbToopingsValue_Click(object sender, EventArgs e)
        {

        }

        private void gbOrderSummary_Enter(object sender, EventArgs e)
        {

        }

        private void lbSum_Click(object sender, EventArgs e)
        {

        }

        private void lbSizeValue_Click(object sender, EventArgs e)
        {

        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Your pizza order was submitted!", "Order Complete");

        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            // 1. Uncheck all checkboxes
            chkExtraCheese.Checked = false;
            chkTomatoes.Checked = false;
            chkOlives.Checked = false;
            chkOnion.Checked = false;
            chkMushrooms.Checked = false;
            chkGreenPeppers.Checked = false;

            // 2. Uncheck all radio buttons
            rbSmall.Checked = false;
            rbMedium.Checked = false;
            rbLarge.Checked = false;

            rbThinCrust.Checked = false;
            rbThickCrust.Checked = false;

            rbEatIn.Checked = false;
            rbTakeOut.Checked = false;

            // 3. Clear labels
            lbSizeValue.Text = "";
            lbToopingsValue.Text = "";
            lbCrustValue.Text = "";
            lbWhereToEatValue.Text = "";
            lbSum.Text = "$0.00";

            // 4. Reset groupbox Tag values to 0
            gbSize.Tag = 0;
            gbToppings.Tag = 0;
            gbCrustType.Tag = 0;
            gbWhereToEat.Tag = 0;

            // 5. Recalculate
            calcTotalPrice();
        }

    }
}
