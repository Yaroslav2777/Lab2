using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tabFood_Click(object sender, EventArgs e)
        {

        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            try
            {
                decimal total = 0;

                total += CalculateRow(numHam, txtPriceHam);
                total += CalculateRow(numCheese, txtPriceCheese);
                total += CalculateRow(numBigMac, txtPriceBigMac);
                total += CalculateRow(numTea, txtPriceTea);
                total += CalculateRow(numCoffee, txtPriceCoffee);
                total += CalculateRow(numCola, txtPriceCola);

                MessageBox.Show($"Загальна вартість вашого замовлення: {total:F2} грн",
                                "Чек", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні числові значення ціни.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private decimal CalculateRow(NumericUpDown num, TextBox txt)
        {
            if (num.Value == 0) return 0;
            decimal price = decimal.Parse(txt.Text);
            return (decimal)num.Value * price;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            numHam.Value = numCheese.Value = numBigMac.Value = 0;
            numTea.Value = numCoffee.Value = numCola.Value = 0;

            MessageBox.Show("Замовлення скасовано, кількість скинута до нуля.", "Інфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

}
