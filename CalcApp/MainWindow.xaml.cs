using CalcLib;
using System;
using System.Windows;
using System.Windows.Controls;

namespace CalcApp
{
    public partial class MainWindow : Window
    {
        MathCalc mc = new MathCalc();
        double a = 0;
         double b = 0;
        string op = "";
          bool newNum = true;
         public MainWindow()
        {
             InitializeComponent();
        }
        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
             string s = btn.Content.ToString();

             if (newNum)
            {
                txtResult.Text = s;
                 newNum = false;
            }
            else
            {
                txtResult.Text = txtResult.Text + s;
            }
        }
         private void Op_Click(object sender, RoutedEventArgs e)
        {
             Button btn = (Button)sender;
            if (newNum == false)
            {
                b = Convert.ToDouble(txtResult.Text);

                if (op == "+") a = mc.Sum(a, b);
                if (op == "-") a = mc.Minus(a, b);
                 if (op == "*") a = mc.Umn(a, b);
                  if (op == "/") a = mc.Del(a, b);
                if (op == "^") a = mc.Step(a, b);
                 if (op == "") a = b;
            }
            else
            {
                 a = Convert.ToDouble(txtResult.Text);
            }
            op = btn.Content.ToString();
              txtResult.Text = a.ToString();
            newNum = true;
        }
         private void Eq_Click(object sender, RoutedEventArgs e)
        {
            if (newNum == false && op != "")
            {
                b = Convert.ToDouble(txtResult.Text);
                if (op == "+") a = mc.Sum(a, b);
                if (op == "-") a = mc.Minus(a, b);
                 if (op == "*") a = mc.Umn(a, b);
                if (op == "/") a = mc.Del(a, b);
                  if (op == "^") a = mc.Step(a, b);
                txtResult.Text = a.ToString();
                op = "";
                   newNum = true;
            }
        }
         private void C_Click(object sender, RoutedEventArgs e)
        {
            a = 0;
            b = 0;
            op = "";
            txtResult.Text = "0";
            newNum = true;
        }
         private void Bs_Click(object sender, RoutedEventArgs e)
        {
            if (txtResult.Text.Length > 1)
            {
                txtResult.Text = txtResult.Text.Substring(0, txtResult.Text.Length - 1);
            }
            else
            {
                txtResult.Text = "0";
                newNum = true;
            }
        }
    }
}