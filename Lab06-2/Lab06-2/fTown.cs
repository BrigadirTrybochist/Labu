using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Lab06_2
{
    public partial class fTown : Form
    {
        public Town TheTown;

        public fTown(Town t)
        {
            TheTown = t;
            InitializeComponent();
        }

        private void fTown_Load(object sender, EventArgs e)
        {
            if (TheTown != null)
            {
                tbName.Text = TheTown.Name;
                tbCountry.Text = TheTown.Country;
                tbRegion.Text = TheTown.Region;
                tbPopulation.Text = TheTown.Population > 0 ? TheTown.Population.ToString() : "";
                tbYearIncome.Text = TheTown.YearIncome > 0 ? TheTown.YearIncome.ToString("0.00") : "";
                tbSquare.Text = TheTown.Square > 0 ? TheTown.Square.ToString("0.000") : "";
                chbHasPort.Checked = TheTown.HasPort;
                chbHasAirport.Checked = TheTown.HasAirport;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbName.Text) ||
                    string.IsNullOrWhiteSpace(tbCountry.Text) ||
                    string.IsNullOrWhiteSpace(tbRegion.Text))
                {
                    MessageBox.Show("Заповніть назву міста, країну та регіон.", "Увага",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int population = int.Parse(tbPopulation.Text.Trim());
                if (population <= 0)
                    throw new FormatException("Кількість мешканців має бути більшою за 0.");

                double yearIncome = double.Parse(tbYearIncome.Text.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
                double square = double.Parse(tbSquare.Text.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);

                TheTown.Name = tbName.Text.Trim();
                TheTown.Country = tbCountry.Text.Trim();
                TheTown.Region = tbRegion.Text.Trim();
                TheTown.Population = population;
                TheTown.YearIncome = yearIncome;
                TheTown.Square = square;
                TheTown.HasPort = chbHasPort.Checked;
                TheTown.HasAirport = chbHasAirport.Checked;

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Перевірте правильність числових полів:\n{ex.Message}",
                    "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}