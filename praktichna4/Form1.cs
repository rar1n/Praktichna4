namespace praktichna4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private bool PTriangle(double a, double b, double c)
        {
            return a + b > c && a + c > b && b + c > a;
        }
        private bool STriangle(TextBox tbA, TextBox tbB, TextBox tbC, out TTriangle<double> triangle)
        {
            triangle = null;
            if (!double.TryParse(tbA.Text, out double a))
            {
                MessageBox.Show("Некоректне значення для сторони A");
                return false;
            }
            if (!double.TryParse(tbB.Text, out double b))
            {
                MessageBox.Show("Некоректне значення для сторони B");
                return false;
            }
            if (!double.TryParse(tbC.Text, out double c))
            {
                MessageBox.Show("Некоректне значення для сторони C");
                return false;
            }
            if (!PTriangle(a, b, c))
            {
                MessageBox.Show("Трикутник з такими сторонами не існує");
                return false;
            }
            triangle = new TTriangle<double>(a, b, c);
            return true;
        }

        private void btnP1_Click(object sender, EventArgs e)
        {
            if (STriangle(tb1A, tb1B, tb1C, out TTriangle<double> t1))
            {
                rslt.Text = $"Периметр трикутника №1: {t1.Perimeter():F2}";
            }
        }

        private void btnS1_Click(object sender, EventArgs e)
        {
            if (STriangle(tb1A, tb1B, tb1C, out TTriangle<double> t1))
            {
                rslt.Text = $"Площа трикутника №1: {t1.Plosha():F2}";
            }
        }

        private void btnP2_Click(object sender, EventArgs e)
        {
            if (STriangle(tb2A, tb2B, tb2C, out TTriangle<double> t2))
            {
                rslt.Text = $"Периметр трикутника №2: {t2.Perimeter():F2}";
            }
        }

        private void btnS2_Click(object sender, EventArgs e)
        {
            if (STriangle(tb2A, tb2B, tb2C, out TTriangle<double> t2))
            {
                rslt.Text = $"Площа трикутника №2: {t2.Plosha():F2}";
            }
        }

        private void btnS_Click(object sender, EventArgs e)
        {
            if (STriangle(tb1A, tb1B, tb1C, out TTriangle<double> t1) && STriangle(tb2A, tb2B, tb2C, out TTriangle<double> t2))
            {
                rslt.Text = t1.IsEqualPlosha(t2) ? "Площі трикутників рівні" : "Площі трикутників не рівні";
            }
        }

        private void btnP_Click(object sender, EventArgs e)
        {
            if (STriangle(tb1A, tb1B, tb1C, out TTriangle<double> t1) && STriangle(tb2A, tb2B, tb2C, out TTriangle<double> t2))
            {
                rslt.Text = t1.IsEqualPerimeter(t2) ? "Периметри трикутників рівні" : "Периметри трикутників не рівні";
            }
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            if (STriangle(tb1A, tb1B, tb1C, out TTriangle<double> t1) && STriangle(tb2A, tb2B, tb2C, out TTriangle<double> t2))
            {
                var D = t1 + t2;
                rslt.Text = $"Сума трикутників: \n{D}";
            }
        }

        private void btnVidn_Click(object sender, EventArgs e)
        {
            if (STriangle(tb1A, tb1B, tb1C, out TTriangle<double> t1) && STriangle(tb2A, tb2B, tb2C, out TTriangle<double> t2))
            {
                var Vidn = t1 - t2;
                rslt.Text = $"Різниця трикутників: \n{Vidn}";
            }
        }

        private void btnMno1_Click(object sender, EventArgs e)
        {
            if (STriangle(tb1A, tb1B, tb1C, out TTriangle<double> t1))
            {
                if (double.TryParse(tbChislo.Text, out double k))
                {
                    var Mno1 = t1 * k;
                    rslt.Text = $"Трикутник №1 помножений на {k}: \n{Mno1}";
                }
                else
                {
                    MessageBox.Show("Некоректне число для множення");
                }
            }
        }

        private void btnMno2_Click(object sender, EventArgs e)
        {
            if (STriangle(tb2A, tb2B, tb2C, out TTriangle<double> t2))
            {
                if (double.TryParse(tbChislo.Text, out double k))
                {
                    var Mno2 = t2 * k;
                    rslt.Text = $"Трикутник №2 помножений на {k}: \n{Mno2}";
                }
                else
                {
                    MessageBox.Show("Некоректне число для множення");
                }
            }
        }
    }
}
