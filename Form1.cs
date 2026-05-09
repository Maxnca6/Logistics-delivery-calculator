using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logistics_delivery_calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public enum CargoType
        {
            Standard,
            Fragile,
            Food,
            Perishable
        }

        public class Cargo
        {
            public double Weight { get; set; }
            public double Volume { get; set; }
            public CargoType Type { get; set; }
            public double Value { get; set; } //для страхування 
        }

        public static class DeliveryCalculator
        {
            public static DeliveryResult Calculate(string from, string to, Cargo cargo, string transport,
                bool express, bool insurance, bool customs)
            {
                double distance = DistanceService.GetDistance(from, to);

                double chargeableWeight = Math.Max(cargo.Weight, cargo.Volume * 200);

                double rate = GetBaseRate(transport);

                double basePrice = distance * rate * chargeableWeight;

                double cargoCoeff = GetCargoCoefficient(cargo.Type);

                double price = basePrice * cargoCoeff;

                
                if (express)
                    price *= 1.2;

                if (insurance)
                    price += cargo.Value * 0.01;

                if (customs)
                    price += price * 0.05;

                string time = TimeService.Calculate(distance, transport, express, customs);

                return new DeliveryResult
                {
                    Distance = distance,
                    Price = price,
                    Time = time
                };
            }

            private static double GetBaseRate(string transport)
            {
                switch (transport)
                {
                    case "Авто": return 0.02;
                    case "Авіа": return 0.10;
                    case "Морський": return 0.015;
                    case "Залізниця": return 0.025;
                    default: return 0.02;
                }
            }

            private static double GetCargoCoefficient(CargoType type)
            {
                switch (type)
                {
                    case CargoType.Fragile: return 1.1;
                    case CargoType.Food: return 1.05;
                    case CargoType.Perishable: return 1.15;
                    default: return 1.0;
                }
            }
        }

        public class DeliveryResult
        {
            public double Distance { get; set; }
            public double Price { get; set; }
            public string Time { get; set; }
        }
        public static class DistanceService
        {
            public static double GetDistance(string from, string to)
            {
                if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
                    throw new ArgumentException("Поля 'Звідки' і 'Куди' повинні бути заповнені.");

                const string path = "distances.txt";
                if (!File.Exists(path))
                    throw new FileNotFoundException("Файл з відстанями не знайдено: " + path, path);

                string lookupKey = from.Trim() + "-" + to.Trim();

                foreach (var rawLine in File.ReadAllLines(path))
                {
                    if (string.IsNullOrWhiteSpace(rawLine))
                        continue;

                    var line = rawLine.Trim();
                    var parts = line.Split(';');
                    if (parts.Length < 3)
                        continue; // пропускаємо некоректні рядки

                    string f = parts[0].Trim();
                    string t = parts[1].Trim();
                    int value;
                    if (!int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                        continue; 

                    if (string.Equals(lookupKey, f + "-" + t, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(lookupKey, t + "-" + f, StringComparison.OrdinalIgnoreCase))
                    {
                        return value;
                    }
                }

                throw new Exception($"Немає даних про відстань між '{from}' та '{to}'.");
            }
        }

        public static class TimeService
        {
            public static string Calculate(double distance, string transport, bool express, bool customs)
            {
                double speed = GetSpeed(transport);

                double hoursTotal = distance / speed;

                // додаткові витрати часу
                hoursTotal += 3; // завантаження/розвантаження

                if (customs)
                    hoursTotal += 24;

                if (express)
                    hoursTotal *= 0.75;

                int hours = (int)hoursTotal;
                int minutes = (int)((hoursTotal - hours) * 60);

                return $"{hours} год {minutes:D2} хв";
            }

            private static double GetSpeed(string transport)
            {
                switch (transport)
                {
                    case "Авто": return 70;
                    case "Авіа": return 800;
                    case "Морський": return 30;
                    case "Залізниця": return 60;
                    default: return 70;
                }
            }
        }

        private void clear_button_Click(object sender, EventArgs e)
        {

            From_ComboBox.Text = "";
            To_ComboBox.Text = "";
            type_ComboBox.Text = "";
            transport_ComboBox.Text = "";

            weight_TextBox.Clear();
            value_TextBox.Clear();
            volume_TextBox.Clear();

            dataGridView1.Rows.Clear();

            exspres_CheckBox.Checked = false;
            insurance_CheckBox.Checked = false;
            Customs_clearance_CheckBox.Checked = false;

            dataGridView1.Rows.Clear();

            suma_label.Text = "0.00 грн";
            time_label.Text = "0 год 00 хв";

        }

        private void calculate_Button_Click(object sender, EventArgs e)
        {
            try
            {
                double weight;
                double volume;
                double value;

                if (!double.TryParse(weight_TextBox.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out weight) || weight < 0)
                {
                    MessageBox.Show("Введіть коректну вагу (позитивне число).");
                    return;
                }

                if (string.IsNullOrWhiteSpace(volume_TextBox.Text))
                    volume = 0;
                else if (!double.TryParse(volume_TextBox.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out volume) || volume < 0)
                {
                    MessageBox.Show("Введіть коректний об'єм (позитивне число або залиште порожнім).");
                    return;
                }

                if (string.IsNullOrWhiteSpace(value_TextBox.Text))
                    value = 0;
                else if (!double.TryParse(value_TextBox.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out value) || value < 0)
                {
                    MessageBox.Show("Введіть коректну страховку (позитивне число або залиште порожнім).");
                    return;
                }

                if (type_ComboBox.SelectedIndex < 0)
                {
                    MessageBox.Show("Оберіть тип вантажу.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(transport_ComboBox.Text))
                {
                    MessageBox.Show("Оберіть вид транспорту.");
                    return;
                }

                var cargo = new Cargo
                {
                    Weight = weight,
                    Volume = volume,
                    Value = value,
                    Type = (CargoType)type_ComboBox.SelectedIndex
                };

                var result = DeliveryCalculator.Calculate(
                    From_ComboBox.Text,
                    To_ComboBox.Text,
                    cargo,
                    transport_ComboBox.Text,
                    exspres_CheckBox.Checked,
                    insurance_CheckBox.Checked,
                    Customs_clearance_CheckBox.Checked
                );

                suma_label.Text = result.Price.ToString("0.00") + " грн";
                time_label.Text = result.Time;

                // заполнить таблицу с детализацией
                PopulateResultGrid(result, cargo, transport_ComboBox.Text, exspres_CheckBox.Checked, insurance_CheckBox.Checked, Customs_clearance_CheckBox.Checked);
            }
            catch (FileNotFoundException fnf)
            {
                MessageBox.Show("Не знайдено файл відстаней: " + fnf.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SetupResultGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;

            dataGridView1.Columns.Add("Parameter", "Параметр");
            dataGridView1.Columns.Add("Value", "Значення");
        }

        private void PopulateResultGrid(DeliveryResult result, Cargo cargo, string transport, bool express, bool insurance, bool customs)
        {
           
            SetupResultGrid();
            dataGridView1.Rows.Clear();

            double distance = result.Distance;

            double rate;
            switch (transport)
            {
                case "Авто": rate = 0.02; break;
                case "Авіа": rate = 0.10; break;
                case "Морський": rate = 0.015; break;
                case "Залізниця": rate = 0.025; break;
                default: rate = 0.02; break;
            }

            double chargeableWeight = Math.Max(cargo.Weight, cargo.Volume * 200);

            double basePrice = distance * rate * chargeableWeight;

            double cargoCoeff;
            switch (cargo.Type)
            {
                case CargoType.Fragile: cargoCoeff = 1.1; break;
                case CargoType.Food: cargoCoeff = 1.05; break;
                case CargoType.Perishable: cargoCoeff = 1.15; break;
                default: cargoCoeff = 1.0; break;
            }

            double interim = basePrice * cargoCoeff;

            double insuranceAmount = insurance ? cargo.Value * 0.01 : 0.0;
            double customsAmount = customs ? interim * 0.05 : 0.0;
            double total = interim + insuranceAmount + customsAmount;

            var culture = CultureInfo.CurrentCulture;

            dataGridView1.Rows.Add("Відстань", $"{distance:0} км");
            dataGridView1.Rows.Add("Фактична вага", $"{cargo.Weight.ToString("N0", culture)} кг");
            dataGridView1.Rows.Add("Розрахункова вага", $"{chargeableWeight.ToString("N0", culture)} кг");
            dataGridView1.Rows.Add($"Тариф за км ({transport})", $"{rate.ToString("F3", culture)} грн/км/кг");
            dataGridView1.Rows.Add("Базова ціна", $"{basePrice.ToString("N2", culture)} грн");
            dataGridView1.Rows.Add($"Коефіцієнт за тип вантажу ({cargo.Type})", $"{cargoCoeff.ToString("F2", culture)}");
            dataGridView1.Rows.Add("Проміжна сума", $"{interim.ToString("N2", culture)} грн");
            dataGridView1.Rows.Add($"Страхування ({(insurance ? (1.0).ToString("P2", culture) : "0%")})", $"{insuranceAmount.ToString("N2", culture)} грн");
            dataGridView1.Rows.Add($"Митне оформлення ({(customs ? (5.0).ToString("F0", culture) : "0")}%)", $"{customsAmount.ToString("N2", culture)} грн");
            dataGridView1.Rows.Add("Загальна вартість", $"{total.ToString("N2", culture)} грн");
        }
    }
}

        
