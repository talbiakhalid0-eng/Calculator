using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator_App
{
	public partial class Form1 : Form
	{
		private decimal _firstNumber = 0m;
		private string _operator = null;
		private bool _isNewEntry = true;
		public Form1()
		{
			InitializeComponent();
		}
		private void EnterDigit(string digit)
		{
			if (_isNewEntry || txtDisplay.Text == "0")
			{
				txtDisplay.Text = digit;
				_isNewEntry = false;
			}
			else
			{
				txtDisplay.Text += digit;
			}
		}

        private void btnZero_Click(object sender, EventArgs e)
        {
			EnterDigit("0");
        }

        private void btnOne_Click(object sender, EventArgs e)
        {
			EnterDigit("1");
		}

        private void btnTwo_Click(object sender, EventArgs e)
        {
			EnterDigit("2");
		}

        private void btnThree_Click(object sender, EventArgs e)
        {
			EnterDigit("3");
		}

        private void btnFour_Click(object sender, EventArgs e)
        {
			EnterDigit("4");
		}

        private void btnFive_Click(object sender, EventArgs e)
        {
			EnterDigit("5");
		}

        private void btnSix_Click(object sender, EventArgs e)
        {
			EnterDigit("6");
		}

        private void btnSeven_Click(object sender, EventArgs e)
        {
			EnterDigit("7");
		}

        private void btnEight_Click(object sender, EventArgs e)
        {
			EnterDigit("8");
		}

        private void btnNine_Click(object sender, EventArgs e)
        {
			EnterDigit("9");
		}

        private void btnDot_Click(object sender, EventArgs e)
        {
			if (_isNewEntry)
			{
				txtDisplay.Text = "0.";
				_isNewEntry = false;
				return;
			}
			if (!txtDisplay.Text.Contains("."))
			{
				txtDisplay.Text += ".";
			}

		}
		private void SetOperator(string op)
		{
			_firstNumber = decimal.Parse(txtDisplay.Text);
			_operator = op;
			txtDisplay.Text += " " + op + " ";
			_isNewEntry = true;
		}

        private void btnAdd_Click(object sender, EventArgs e)
        {
			SetOperator("+");
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
			SetOperator("-");
		}

        private void btnMultiply_Click(object sender, EventArgs e)
        {
			SetOperator("*");
		}

        private void btnDivide_Click(object sender, EventArgs e)
        {
			SetOperator("/");
		}

        private void btnMod_Click(object sender, EventArgs e)
        {
			SetOperator("%");
		}

        private void btnClear_Click(object sender, EventArgs e)
        {
			txtDisplay.Text = "0";
			_firstNumber = 0m;
			_operator = null;
			_isNewEntry = true;
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
			txtDisplay.Text = "0";
			_isNewEntry = true;

        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
			if (string.IsNullOrEmpty(_operator))
				return;

			decimal secondNumber = decimal.Parse(txtDisplay.Text);
			decimal result;

			switch (_operator)
			{
				case "+":
					result = _firstNumber + secondNumber;
					break;

				case "-":
					result = _firstNumber - secondNumber;
					break;

				case "*":
					result = _firstNumber * secondNumber;
					break;

				case "/":
					if (secondNumber == 0m)
					{
						txtDisplay.Text = "infinity";
						_isNewEntry = true;
						_operator = null;
						return;
					}
					result = _firstNumber / secondNumber;
					break;

				case "%":
					result = _firstNumber % secondNumber;
					break;

				default:
					return;
			}

			txtDisplay.Text = result.ToString();

			// after showing result
			_firstNumber = result;
			_operator = null;
			_isNewEntry = true;
		}
    }
}
