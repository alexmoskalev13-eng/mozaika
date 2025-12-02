using System;
using System.Drawing;
using System.Windows.Forms;

namespace mozaika
{
    public partial class ProductionCalculatorForm : Form
    {
        public ProductionCalculatorForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void ProductionCalculatorForm_Load(object sender, EventArgs e)
        {
            // Установка значений по умолчанию
            cmbMaterialType.SelectedIndex = 0;
            cmbProductType.SelectedIndex = 0;
            UpdateResult(0);
            UpdateLossDisplay();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CalculateAndShowResult(false);
        }

        private void btnVisualize_Click(object sender, EventArgs e)
        {
            CalculateAndShowResult(true);
        }

        private void CalculateAndShowResult(bool showVisualization)
        {
            try
            {
                // Получение данных из формы
                int productTypeId = cmbProductType.SelectedIndex + 1;
                int materialTypeId = cmbMaterialType.SelectedIndex + 1;
                int rawMaterialAmount = int.Parse(txtRawMaterial.Text);
                double productParam1 = double.Parse(txtParam1.Text);
                double productParam2 = double.Parse(txtParam2.Text);
                double productTypeCoefficient = double.Parse(txtProductCoefficient.Text);
                double materialLossPercent = double.Parse(txtLossPercent.Text);

                // Валидация данных
                if (rawMaterialAmount <= 0)
                {
                    MessageBox.Show("Количество сырья должно быть положительным числом", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (productParam1 <= 0 || productParam2 <= 0)
                {
                    MessageBox.Show("Параметры продукции должны быть положительными числами", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (productTypeCoefficient <= 0)
                {
                    MessageBox.Show("Коэффициент продукции должен быть положительным числом", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (materialLossPercent < 0 || materialLossPercent >= 100)
                {
                    MessageBox.Show("Процент потерь должен быть в диапазоне от 0 до 99", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Вызов метода расчета
                int result = ProductionCalculator.CalculateProductQuantity(
                    productTypeId, materialTypeId, rawMaterialAmount,
                    productParam1, productParam2, productTypeCoefficient, materialLossPercent);

                if (result == -1)
                {
                    MessageBox.Show("Ошибка расчета. Проверьте введенные данные.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdateResult(-1);
                    return;
                }

                if (showVisualization)
                {
                    // Показываем модальное окно с визуализацией
                    ShowVisualizationForm(productTypeId, materialTypeId, rawMaterialAmount,
                        productParam1, productParam2, productTypeCoefficient, materialLossPercent, result);
                }
                else
                {
                    // Просто обновляем результат
                    UpdateResult(result);

                    // Визуальная обратная связь
                    btnCalculate.BackColor = Color.LimeGreen;
                    Timer timer = new Timer();
                    timer.Interval = 500;
                    timer.Tick += (s, args) =>
                    {
                        btnCalculate.BackColor = Color.SteelBlue;
                        timer.Stop();
                        timer.Dispose();
                    };
                    timer.Start();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowVisualizationForm(int productTypeId, int materialTypeId, int rawMaterialAmount,
            double productParam1, double productParam2, double productTypeCoefficient,
            double materialLossPercent, int result)
        {
            try
            {
                var calculationData = new CalculationData
                {
                    ProductTypeId = productTypeId,
                    MaterialTypeId = materialTypeId,
                    RawMaterialAmount = rawMaterialAmount,
                    ProductParam1 = productParam1,
                    ProductParam2 = productParam2,
                    ProductTypeCoefficient = productTypeCoefficient,
                    MaterialLossPercent = materialLossPercent
                };

                // Создаем и показываем модальное окно
                CalculationVisualizationForm visualizationForm = new CalculationVisualizationForm(calculationData);

                // Устанавливаем позицию окна по центру родительского
                visualizationForm.StartPosition = FormStartPosition.CenterParent;

                // Показываем как модальное окно
                DialogResult dialogResult = visualizationForm.ShowDialog(this);

                if (dialogResult == DialogResult.OK)
                {
                    // Обновляем результат после закрытия окна визуализации
                    UpdateResult(result);
                }

                // Освобождаем ресурсы
                visualizationForm.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна визуализации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateResult(int quantity)
        {
            if (quantity == -1)
            {
                lblResultValue.Text = "Ошибка";
                lblResultValue.ForeColor = Color.Red;
            }
            else
            {
                lblResultValue.Text = $"{quantity} единиц";
                lblResultValue.ForeColor = quantity > 0 ? Color.DarkGreen : Color.DarkBlue;

                // Анимация изменения результата
                lblResultValue.Font = new Font(lblResultValue.Font.FontFamily, 16, FontStyle.Bold);
                Timer timer = new Timer();
                timer.Interval = 200;
                timer.Tick += (s, args) =>
                {
                    lblResultValue.Font = new Font(lblResultValue.Font.FontFamily, 16, FontStyle.Regular);
                    timer.Stop();
                    timer.Dispose();
                };
                timer.Start();
            }
        }

        private void trackBarLoss_Scroll(object sender, EventArgs e)
        {
            txtLossPercent.Text = trackBarLoss.Value.ToString();
            UpdateLossDisplay();
        }

        private void txtLossPercent_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtLossPercent.Text, out int value))
            {
                if (value >= trackBarLoss.Minimum && value <= trackBarLoss.Maximum)
                {
                    trackBarLoss.Value = value;
                }
                UpdateLossDisplay();
            }
        }

        private void UpdateLossDisplay()
        {
            if (int.TryParse(txtLossPercent.Text, out int value))
            {
                lblLossPercent.Text = $"{value}%";

                // Изменение цвета в зависимости от процента потерь
                if (value <= 5)
                {
                    lblLossPercent.ForeColor = Color.DarkGreen;
                    txtLossPercent.BackColor = Color.LightGreen;
                }
                else if (value <= 15)
                {
                    lblLossPercent.ForeColor = Color.Orange;
                    txtLossPercent.BackColor = Color.LightYellow;
                }
                else
                {
                    lblLossPercent.ForeColor = Color.Red;
                    txtLossPercent.BackColor = Color.LightCoral;
                }
            }
        }

        // Перетаскивание формы
        private bool dragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;

        private void panelHeader_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void panelHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void panelHeader_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }

        // Валидация ввода
        private void ValidateNumberInput(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            // Разрешаем только одну десятичную точку
            if ((e.KeyChar == '.' || e.KeyChar == ',') && ((TextBox)sender).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtRawMaterial_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Обработчики для текстовых полей
        private void txtParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidateNumberInput(sender, e);
        }

        private void txtParam2_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidateNumberInput(sender, e);
        }

        private void txtProductCoefficient_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidateNumberInput(sender, e);
        }

        private void txtLossPercent_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}