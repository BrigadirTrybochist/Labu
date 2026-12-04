using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace lab06_1
{
    public partial class fMain : Form
    {
        public fMain()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                double x1min = ParseDouble(tbx1min.Text, "X1min");
                double x1max = ParseDouble(tbx1max.Text, "X1max");
                double dx1 = ParseDouble(tbdx1.Text, "dX1");

                double x2min = ParseDouble(tbx2min.Text, "X2min");
                double x2max = ParseDouble(tbx2max.Text, "X2max");
                double dx2 = ParseDouble(tbdx2.Text, "dX2");

                if (dx1 <= 0 || dx2 <= 0)
                {
                    MessageBox.Show("Кроки dX1 та dX2 мають бути більшими за нуль.", "Помилка вводу",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (x1min > x1max || x2min > x2max)
                {
                    MessageBox.Show("Мінімальне значення не може перевищувати максимальне.", "Помилка діапазону",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int dataCols = (int)Math.Truncate((x2max - x2min) / dx2) + 1;
                int dataRows = (int)Math.Truncate((x1max - x1min) / dx1) + 1;

                // Додатковий стовпець і рядок для підсумків (сума / середнє)
                gv.ColumnCount = dataCols + 1;
                gv.RowCount = dataRows + 1;

                for (int c = 0; c < dataCols; c++)
                {
                    double x2Val = x2min + c * dx2;
                    gv.Columns[c].HeaderText = $"x2={x2Val:0.000}";
                    gv.Columns[c].HeaderCell.Value = x2Val.ToString("0.000");
                }
                gv.Columns[dataCols].HeaderText = "Сума / Сер.";

                for (int r = 0; r < dataRows; r++)
                {
                    double x1Val = x1min + r * dx1;
                    gv.Rows[r].HeaderCell.Value = x1Val.ToString("0.000");
                }
                gv.Rows[dataRows].HeaderCell.Value = "Підсумок";

                double totalAllValues = 0;
                int totalCount = 0;

                // Заповнення основних клітинок та підрахунки по рядках
                for (int r = 0; r < dataRows; r++)
                {
                    double x1 = x1min + r * dx1;
                    double rowSum = 0;

                    for (int c = 0; c < dataCols; c++)
                    {
                        double x2 = x2min + c * dx2;
                        double y = x1 + x2;

                        gv.Rows[r].Cells[c].Value = y.ToString("0.000");
                        rowSum += y;
                        totalAllValues += y;
                        totalCount++;
                    }

                    double rowAvg = dataCols > 0 ? rowSum / dataCols : 0;
                    gv.Rows[r].Cells[dataCols].Value = $"Σ={rowSum:0.00} | ср={rowAvg:0.00}";
                }

                // Підсумковий рядок по стовпцях
                for (int c = 0; c < dataCols; c++)
                {
                    double colSum = 0;
                    for (int r = 0; r < dataRows; r++)
                    {
                        if (double.TryParse(gv.Rows[r].Cells[c].Value?.ToString(),
                            NumberStyles.Any, CultureInfo.CurrentCulture, out double val))
                        {
                            colSum += val;
                        }
                    }

                    double colAvg = dataRows > 0 ? colSum / dataRows : 0;
                    gv.Rows[dataRows].Cells[c].Value = $"Σ={colSum:0.00} / {colAvg:0.00}";
                }

                double grandAvg = totalCount > 0 ? totalAllValues / totalCount : 0;
                gv.Rows[dataRows].Cells[dataCols].Value = $"Σ={totalAllValues:0.00} | ср={grandAvg:0.00}";
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Помилка формату", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbx1min.Text = string.Empty;
            tbx1max.Text = string.Empty;
            tbdx1.Text = string.Empty;
            tbx2min.Text = string.Empty;
            tbx2max.Text = string.Empty;
            tbdx2.Text = string.Empty;

            gv.Rows.Clear();
            gv.Columns.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (gv.RowCount == 0 || gv.ColumnCount == 0)
            {
                MessageBox.Show("Немає даних для збереження.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV файл (*.csv)|*.csv|Текстовий файл (*.txt)|*.txt",
                FileName = "function_results.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var sb = new StringBuilder();

                // Заголовки стовпців
                sb.Append("X1\\X2");
                for (int c = 0; c < gv.ColumnCount; c++)
                {
                    sb.Append(';').Append(gv.Columns[c].HeaderText);
                }
                sb.AppendLine();

                // Рядки таблиці
                for (int r = 0; r < gv.RowCount; r++)
                {
                    sb.Append(gv.Rows[r].HeaderCell.Value ?? "");
                    for (int c = 0; c < gv.ColumnCount; c++)
                    {
                        sb.Append(';').Append(gv.Rows[r].Cells[c].Value ?? "");
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Дані успішно збережено у файл.", "Збереження", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "CSV файл (*.csv)|*.csv|Текстовий файл (*.txt)|*.txt|Усі файли (*.*)|*.*"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                if (lines.Length < 2)
                {
                    MessageBox.Show("Файл порожній або має невірний формат.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string[] headers = lines[0].Split(';');
                gv.Rows.Clear();
                gv.Columns.Clear();
                gv.ColumnCount = Math.Max(0, headers.Length - 1);

                for (int c = 1; c < headers.Length; c++)
                {
                    gv.Columns[c - 1].HeaderText = headers[c];
                }

                for (int r = 1; r < lines.Length; r++)
                {
                    if (string.IsNullOrWhiteSpace(lines[r])) continue;
                    string[] parts = lines[r].Split(';');
                    int rowIndex = gv.Rows.Add();
                    gv.Rows[rowIndex].HeaderCell.Value = parts[0];

                    for (int c = 1; c < parts.Length && (c - 1) < gv.ColumnCount; c++)
                    {
                        gv.Rows[rowIndex].Cells[c - 1].Value = parts[c];
                    }
                }

                MessageBox.Show("Дані успішно завантажено з файлу.", "Завантаження", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Закрити програму?", "Вихід з програми",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private static double ParseDouble(string text, string fieldName)
        {
            string normalized = text.Trim().Replace(',', '.');
            if (!double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
            {
                throw new FormatException($"Некоректне число у полі '{fieldName}'.");
            }
            return value;
        }
    }
}