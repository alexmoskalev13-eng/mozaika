using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace mozaika
{
    public partial class MaterialsCalculationForm : Form
    {
        private SqlConnection connection;
        private DataTable materialsTable;
        private decimal totalBatchCost = 0;
        private int totalDeficitMaterials = 0;

        public MaterialsCalculationForm()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Настройка внешнего вида формы
            this.BackColor = Color.White;
            this.Padding = new Padding(10);

            // Подключение к базе данных
            ConnectToDatabase();

            // Загрузка материалов
            LoadMaterials();
        }

        private void ConnectToDatabase()
        {
            try
            {
                string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=upraktik;Integrated Security=True";
                connection = new SqlConnection(connectionString);
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMaterials()
        {
            try
            {
                string query = @"SELECT material_id, type, name, stock_quantity, min_quantity, cost, 
                                quantity_per_pack, unit, description 
                                FROM Materials";

                materialsTable = new DataTable();
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.Fill(materialsTable);

                DisplayMaterials();
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayMaterials()
        {
            flowLayoutPanel.Controls.Clear();
            totalBatchCost = 0;
            totalDeficitMaterials = 0;

            var materialsToShow = materialsTable.AsEnumerable();

            // Фильтрация если включен чекбокс
            if (chkShowOnlyDeficit.Checked)
            {
                materialsToShow = materialsToShow.Where(row =>
                    Convert.ToDecimal(row["stock_quantity"]) < Convert.ToDecimal(row["min_quantity"]));
            }

            foreach (DataRow row in materialsToShow)
            {
                Panel materialPanel = CreateMaterialPanel(row);
                flowLayoutPanel.Controls.Add(materialPanel);
            }
        }

        private Panel CreateMaterialPanel(DataRow materialRow)
        {
            Panel panel = new Panel();
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.BackColor = Color.White;
            panel.Size = new Size(580, 150);
            panel.Margin = new Padding(5);
            panel.Padding = new Padding(10);

            // Получаем данные материала
            string type = materialRow["type"].ToString();
            string name = materialRow["name"].ToString();
            decimal stockQuantity = Convert.ToDecimal(materialRow["stock_quantity"]);
            decimal minQuantity = Convert.ToDecimal(materialRow["min_quantity"]);
            decimal cost = Convert.ToDecimal(materialRow["cost"]);
            int quantityPerPack = Convert.ToInt32(materialRow["quantity_per_pack"]);
            string unit = materialRow["unit"].ToString();
            string description = materialRow["description"].ToString();

            // Рассчитываем стоимость партии
            decimal batchCost = CalculateBatchCost(stockQuantity, minQuantity, cost, quantityPerPack);

            // Обновляем общие показатели
            if (batchCost > 0)
            {
                totalBatchCost += batchCost;
                totalDeficitMaterials++;
            }

            // Заголовок - Тип | Наименование материала
            Label headerLabel = new Label();
            headerLabel.Text = $"{type} | {name}";
            headerLabel.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
            headerLabel.Location = new Point(10, 10);
            headerLabel.Size = new Size(550, 20);
            panel.Controls.Add(headerLabel);

            // Минимальное количество
            Label minQuantityLabel = new Label();
            minQuantityLabel.Text = $"Минимальное количество: {minQuantity} {unit}";
            minQuantityLabel.Font = new Font("Comic Sans MS", 9F);
            minQuantityLabel.Location = new Point(10, 35);
            minQuantityLabel.Size = new Size(550, 20);
            panel.Controls.Add(minQuantityLabel);

            // Стоимость партии
            Label batchCostLabel = new Label();
            batchCostLabel.Text = $"Стоимость партии: {batchCost:F2} р";
            batchCostLabel.Font = new Font("Comic Sans MS", 9F);
            batchCostLabel.Location = new Point(10, 55);
            batchCostLabel.Size = new Size(550, 20);

            // Если нужно докупить, выделяем красным
            if (batchCost > 0)
            {
                batchCostLabel.ForeColor = Color.Red;
                batchCostLabel.Font = new Font(batchCostLabel.Font, FontStyle.Bold);
            }

            panel.Controls.Add(batchCostLabel);

            // Количество на складе
            Label stockLabel = new Label();
            stockLabel.Text = $"Количество на складе: {stockQuantity} {unit}";
            stockLabel.Font = new Font("Comic Sans MS", 9F);
            stockLabel.Location = new Point(10, 75);
            stockLabel.Size = new Size(550, 20);

            // Если количество меньше минимального, выделяем красным
            if (stockQuantity < minQuantity)
            {
                stockLabel.ForeColor = Color.Red;
                stockLabel.Font = new Font(stockLabel.Font, FontStyle.Bold);
            }

            panel.Controls.Add(stockLabel);

            // Цена и единица измерения
            Label priceLabel = new Label();
            priceLabel.Text = $"Цена: {cost:F2} р / Единица измерения: {unit}";
            priceLabel.Font = new Font("Comic Sans MS", 9F);
            priceLabel.Location = new Point(10, 95);
            priceLabel.Size = new Size(550, 20);
            panel.Controls.Add(priceLabel);

            // Дополнительная информация о закупке (если нужно)
            if (stockQuantity < minQuantity)
            {
                Label purchaseInfoLabel = new Label();
                decimal deficit = minQuantity - stockQuantity;
                int packsNeeded = (int)Math.Ceiling(deficit / quantityPerPack);
                decimal minPurchaseQuantity = packsNeeded * quantityPerPack;

                purchaseInfoLabel.Text = $"Требуется докупить: {minPurchaseQuantity} {unit} ({packsNeeded} упаковок)";
                purchaseInfoLabel.Font = new Font("Comic Sans MS", 8F, FontStyle.Italic);
                purchaseInfoLabel.ForeColor = Color.DarkBlue;
                purchaseInfoLabel.Location = new Point(10, 115);
                purchaseInfoLabel.Size = new Size(550, 20);
                panel.Controls.Add(purchaseInfoLabel);
            }

            return panel;
        }

        private decimal CalculateBatchCost(decimal stockQuantity, decimal minQuantity, decimal cost, int quantityPerPack)
        {
            if (stockQuantity >= minQuantity)
                return 0;

            // Рассчитываем дефицит
            decimal deficit = minQuantity - stockQuantity;

            // Рассчитываем необходимое количество упаковок (округляем вверх)
            int packsNeeded = (int)Math.Ceiling(deficit / quantityPerPack);

            // Минимальный объем закупки кратный упаковке
            decimal minBatchQuantity = packsNeeded * quantityPerPack;

            // Стоимость минимальной партии
            return minBatchQuantity * cost;
        }

        private void UpdateSummary()
        {
            labelMaterialsCount.Text = $"Материалов в списке: {flowLayoutPanel.Controls.Count}";
            labelTotalCost.Text = $"Общая стоимость закупки: {totalBatchCost:F2} р";

            if (totalDeficitMaterials > 0)
            {
                labelTotalCost.ForeColor = Color.Red;
                labelTotalCost.Font = new Font(labelTotalCost.Font, FontStyle.Bold);
            }
            else
            {
                labelTotalCost.ForeColor = Color.Black;
                labelTotalCost.Font = new Font(labelTotalCost.Font, FontStyle.Regular);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMaterials();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt";
                saveFileDialog.Title = "Экспорт данных о материалах";
                saveFileDialog.FileName = "материалы_отчет.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(saveFileDialog.FileName))
                    {
                        file.WriteLine("Отчет по материалам - Производственная компания 'Мозаика'");
                        file.WriteLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
                        file.WriteLine(new string('=', 60));
                        file.WriteLine();

                        foreach (DataRow row in materialsTable.Rows)
                        {
                            string type = row["type"].ToString();
                            string name = row["name"].ToString();
                            decimal stockQuantity = Convert.ToDecimal(row["stock_quantity"]);
                            decimal minQuantity = Convert.ToDecimal(row["min_quantity"]);
                            decimal cost = Convert.ToDecimal(row["cost"]);
                            int quantityPerPack = Convert.ToInt32(row["quantity_per_pack"]);
                            string unit = row["unit"].ToString();

                            decimal batchCost = CalculateBatchCost(stockQuantity, minQuantity, cost, quantityPerPack);

                            file.WriteLine($"{type} | {name}");
                            file.WriteLine($"Минимальное количество: {minQuantity} {unit}");
                            file.WriteLine($"Стоимость партии: {batchCost:F2} р");
                            file.WriteLine($"Количество на складе: {stockQuantity} {unit}");
                            file.WriteLine($"Цена: {cost:F2} р / Единица измерения: {unit}");

                            if (stockQuantity < minQuantity)
                            {
                                decimal deficit = minQuantity - stockQuantity;
                                int packsNeeded = (int)Math.Ceiling(deficit / quantityPerPack);
                                decimal minPurchaseQuantity = packsNeeded * quantityPerPack;
                                file.WriteLine($"Требуется докупить: {minPurchaseQuantity} {unit} ({packsNeeded} упаковок)");
                            }

                            file.WriteLine(new string('-', 40));
                            file.WriteLine();
                        }

                        file.WriteLine(new string('=', 60));
                        file.WriteLine($"ИТОГО: Общая стоимость закупки: {totalBatchCost:F2} р");
                        file.WriteLine($"Материалов с дефицитом: {totalDeficitMaterials}");
                    }

                    MessageBox.Show("Данные успешно экспортированы!", "Экспорт",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkShowOnlyDeficit_CheckedChanged(object sender, EventArgs e)
        {
            DisplayMaterials();
            UpdateSummary();
        }
    }
}