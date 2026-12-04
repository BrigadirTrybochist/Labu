using Lab06_2;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab06_2
{
    public partial class fMain : Form
    {
        private readonly List<Town> _towns = new List<Town>();

        public fMain()
        {
            InitializeComponent();
        }

        private void btnAddTown_Click(object sender, EventArgs e)
        {
            Town town = new Town();
            using fTown ft = new fTown(town);
            if (ft.ShowDialog() == DialogResult.OK)
            {
                _towns.Add(town);
                RefreshTownsView();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_towns.Count == 0)
            {
                MessageBox.Show("Список міст порожній — нічого зберігати.", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV файл (*.csv)|*.csv|Текстовий файл (*.txt)|*.txt",
                FileName = "towns.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var lines = new List<string>();
                foreach (var t in _towns)
                {
                    lines.Add(t.ToFileLine());
                }

                File.WriteAllLines(sfd.FileName, lines, Encoding.UTF8);
                MessageBox.Show("Дані про міста збережено у файл.", "Збереження",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                try
                {
                    string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                    _towns.Clear();

                    foreach (string line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        _towns.Add(Town.FromFileLine(line));
                    }

                    RefreshTownsView();
                    MessageBox.Show($"Завантажено міст: {_towns.Count}.", "Завантаження",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка читання файлу:\n{ex.Message}", "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Припинити роботу застосунку?", "Припинити роботу",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void RefreshTownsView()
        {
            var sb = new StringBuilder();
            foreach (var town in _towns)
            {
                sb.AppendLine(town.ToDisplayString());
            }
            tbTownsInfo.Text = sb.ToString();
        }
    }
}