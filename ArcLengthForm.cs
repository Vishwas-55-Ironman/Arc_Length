using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arc_Length
{
    public partial class ArcLengthForm : Form
    {
        public ArcLengthForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Get Input Values 
                double Diameter = double.Parse(textBoxDiameter.Text);
                double Angle = double.Parse(textBoxAngle.Text);

                // Calculate Arc Length
                double ArcLength = (Angle / 360) * Math.PI * Diameter;

                // Display Result in Decimal
                LableResult.Text = $"Arc Length of {Diameter} Dia with an angle of {Angle} is {ArcLength:F4}";
                LableResult.Visible = true;

                // Display Result in Fraction
                string arcLengthFraction = ToFraction(ArcLength, 1e-6);
                LableResultFraction.Text = $"Arc Length (Fraction): {arcLengthFraction}";
                LableResultFraction.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Enter Valid Numbers.\n" + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            

         
        }
        private string ToFraction(double value, double tolerance)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return value.ToString();

            int sign = Math.Sign(value);
            value = Math.Abs(value);

            // Minimum fractional resolution: 1/16
            const int resolution = 16;

            // Round to nearest 1/16
            long totalUnits = (long)Math.Round(value * resolution);
            long whole = totalUnits / resolution;
            int numerator = (int)(totalUnits % resolution);

            if (numerator == 0)
            {
                return (sign < 0 ? "-" : "") + whole.ToString();
            }

            // Simplify fraction numerator/resolution but keep base resolution of 16 (so smallest step is 1/16)
            int gcd = (int)Gcd(numerator, resolution);
            numerator /= gcd;
            int denominator = resolution / gcd;

            if (whole == 0)
                return $"{(sign < 0 ? "-" : "")}{numerator}/{denominator}";
            else
                return $"{(sign < 0 ? "-" : "")}{whole} {numerator}/{denominator}";
        }

        private static long Gcd(long a, long b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                long t = a % b;
                a = b;
                b = t;
            }
            return a;
        }
    }
}
