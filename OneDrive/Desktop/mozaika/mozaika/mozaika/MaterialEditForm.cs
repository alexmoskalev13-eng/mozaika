using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Xml.Linq;
using System.Collections.Generic;
using System.ComponentModel;

namespace mozaika
{
    public partial class MaterialEditForm : Form
    {
        private SqlConnection connection;
        private int materialId;
        private bool isEditMode;
        private DataTable suppliersTable;
        private Dictionary<Control, string> errorMessages = new Dictionary<Control, string>();
        private List<Control> invalidControls = new List<Control>();

        public MaterialEditForm()
        {
            InitializeComponent();
            isEditMode = false;
            InitializeForm();
        }

        public MaterialEditForm(int materialId) : this()
        {
            this.materialId = materialId;
            isEditMode = true;
            LoadMaterialData();
        }

        private void InitializeForm()
        {
            // Настройка внешнего вида формы
            this.BackColor = Color.White;
            this.Padding = new Padding(10);

            // Подключение к базе данных
            ConnectToDatabase();

            // Загрузка данных поставщиков
            LoadSuppliers();

            // Установка значений по умолчанию
            SetDefaultValues();

            // Настройка заголовка
            UpdateFormTitle();

            // Настройка валидации
            SetupValidation();
        }

        private void SetupValidation()
        {
            // Подписываемся на события валидации
            txtType.Validating += ValidateRequiredField;
            txtName.Validating += ValidateRequiredField;
            txtUnit.Validating += ValidateRequiredField;
            numQuantityPerPack.Validating += ValidateQuantityPerPack;
            numCost.Validating += ValidateCost;
            numStockQuantity.Validating += ValidateStockQuantity;
            numMinQuantity.Validating += ValidateMinQuantity;
            cmbSupplier.Validating += ValidateSupplier;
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

        private void LoadSuppliers()
        {
            try
            {
                string query = @"SELECT supplier_id, name FROM Suppliers ORDER BY name";

                suppliersTable = new DataTable();
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.Fill(suppliersTable);

                // Заполняем комбобокс поставщиков
                cmbSupplier.DataSource = suppliersTable;
                cmbSupplier.DisplayMember = "name";
                cmbSupplier.ValueMember = "supplier_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetDefaultValues()
        {
            // Установка значений по умолчанию для нового материала
            if (!isEditMode)
            {
                txtType.Text = "сырье";
                txtUnit.Text = "кг";
                numQuantityPerPack.Value = 1;
                numCost.Value = 0;
                numStockQuantity.Value = 0;
                numMinQuantity.Value = 0;

                if (cmbSupplier.Items.Count > 0)
                    cmbSupplier.SelectedIndex = 0;
            }
        }

        private void UpdateFormTitle()
        {
            if (isEditMode)
            {
                this.Text = "Редактирование материала";
                lblTitle.Text = "РЕДАКТИРОВАНИЕ МАТЕРИАЛА";
            }
            else
            {
                this.Text = "Добавление нового материала";
                lblTitle.Text = "ДОБАВЛЕНИЕ НОВОГО МАТЕРИАЛА";
            }
        }

        private void LoadMaterialData()
        {
            try
            {
                string query = @"SELECT * FROM Materials WHERE material_id = @materialId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@materialId", materialId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Заполняем поля данными
                            txtType.Text = reader["type"].ToString();
                            txtName.Text = reader["name"].ToString();
                            txtDescription.Text = reader["description"].ToString();
                            numQuantityPerPack.Value = Convert.ToDecimal(reader["quantity_per_pack"]);
                            txtUnit.Text = reader["unit"].ToString();
                            numCost.Value = Convert.ToDecimal(reader["cost"]);
                            numStockQuantity.Value = Convert.ToDecimal(reader["stock_quantity"]);
                            numMinQuantity.Value = Convert.ToDecimal(reader["min_quantity"]);

                            // Устанавливаем поставщика
                            int supplierId = Convert.ToInt32(reader["supplier_id"]);
                            cmbSupplier.SelectedValue = supplierId;
                        }
                        else
                        {
                            MessageBox.Show("Материал не найден!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных материала: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Методы валидации
        private void ValidateRequiredField(object sender, CancelEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox == null) return;

            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                SetError(textBox, "Это поле обязательно для заполнения!");
                e.Cancel = true;
            }
            else
            {
                ClearError(textBox);
            }
        }

        private void ValidateQuantityPerPack(object sender, CancelEventArgs e)
        {
            if (numQuantityPerPack.Value <= 0)
            {
                SetError(numQuantityPerPack, "Количество в упаковке должно быть больше 0!");
                e.Cancel = true;
            }
            else
            {
                ClearError(numQuantityPerPack);
            }
        }

        private void ValidateCost(object sender, CancelEventArgs e)
        {
            if (numCost.Value < 0)
            {
                SetError(numCost, "Стоимость не может быть отрицательной!");
                e.Cancel = true;
            }
            else
            {
                ClearError(numCost);
            }
        }

        private void ValidateStockQuantity(object sender, CancelEventArgs e)
        {
            if (numStockQuantity.Value < 0)
            {
                SetError(numStockQuantity, "Количество на складе не может быть отрицательным!");
                e.Cancel = true;
            }
            else
            {
                ClearError(numStockQuantity);
            }
        }

        private void ValidateMinQuantity(object sender, CancelEventArgs e)
        {
            if (numMinQuantity.Value < 0)
            {
                SetError(numMinQuantity, "Минимальное количество не может быть отрицательным!");
                e.Cancel = true;
            }
            else
            {
                ClearError(numMinQuantity);
            }
        }

        private void ValidateSupplier(object sender, CancelEventArgs e)
        {
            if (cmbSupplier.SelectedValue == null || cmbSupplier.SelectedIndex == -1)
            {
                SetError(cmbSupplier, "Выберите поставщика!");
                e.Cancel = true;
            }
            else
            {
                ClearError(cmbSupplier);
            }
        }

        private bool ValidateAllFields()
        {
            bool isValid = true;
            invalidControls.Clear();
            errorMessages.Clear();

            // Проверяем все поля последовательно
            CancelEventArgs e = new CancelEventArgs();

            // Проверка обязательных текстовых полей
            ValidateRequiredField(txtType, e);
            if (e.Cancel)
            {
                isValid = false;
                errorMessages[txtType] = "Это поле обязательно для заполнения!";
                invalidControls.Add(txtType);
            }

            e = new CancelEventArgs();
            ValidateRequiredField(txtName, e);
            if (e.Cancel)
            {
                isValid = false;
                errorMessages[txtName] = "Это поле обязательно для заполнения!";
                invalidControls.Add(txtName);
            }

            e = new CancelEventArgs();
            ValidateRequiredField(txtUnit, e);
            if (e.Cancel)
            {
                isValid = false;
                errorMessages[txtUnit] = "Это поле обязательно для заполнения!";
                invalidControls.Add(txtUnit);
            }

            // Проверка числовых полей
            e = new CancelEventArgs();
            ValidateQuantityPerPack(numQuantityPerPack, e);
            if (e.Cancel)
            {
                isValid = false;
                errorMessages[numQuantityPerPack] = "Количество в упаковке должно быть больше 0!";
                invalidControls.Add(numQuantityPerPack);
            }

            e = new CancelEventArgs();
            ValidateCost(numCost, e);
            if (e.Cancel)
            {
                isValid = false;
                errorMessages[numCost] = "Стоимость не может быть отрицательной!";
                invalidControls.Add(numCost);
            }

            e = new CancelEventArgs();
            ValidateStockQuantity(numStockQuantity, e);
            if (e.Cancel)
            {
                isValid = false;
                errorMessages[numStockQuantity] = "Количество на складе не может быть отрицательным!";
                invalidControls.Add(numStockQuantity);
            }

            e = new CancelEventArgs();
            ValidateMinQuantity(numMinQuantity, e);
            if (e.Cancel)
            {
                isValid = false;
                errorMessages[numMinQuantity] = "Минимальное количество не может быть отрицательным!";
                invalidControls.Add(numMinQuantity);
            }

            // Проверка поставщика
            e = new CancelEventArgs();
            ValidateSupplier(cmbSupplier, e);
            if (e.Cancel)
            {
                isValid = false;
                errorMessages[cmbSupplier] = "Выберите поставщика!";
                invalidControls.Add(cmbSupplier);
            }

            return isValid;
        }

        private void SetError(Control control, string message)
        {
            // Изменяем цвет фона для выделения ошибки
            control.BackColor = Color.LightPink;

            // Добавляем ToolTip для отображения сообщения об ошибке
            ToolTip toolTip = new ToolTip();
            toolTip.ToolTipIcon = ToolTipIcon.Error;
            toolTip.Show(message, control, 0, control.Height, 5000);

            // Добавляем в словарь ошибок
            errorMessages[control] = message;

            // Добавляем в список невалидных контролов
            if (!invalidControls.Contains(control))
                invalidControls.Add(control);
        }

        private void ClearError(Control control)
        {
            // Восстанавливаем стандартный цвет фона
            control.BackColor = SystemColors.Window;

            // Удаляем из словаря ошибок
            if (errorMessages.ContainsKey(control))
                errorMessages.Remove(control);

            // Удаляем из списка невалидных контролов
            if (invalidControls.Contains(control))
                invalidControls.Remove(control);
        }

        private void ShowValidationErrors()
        {
            if (errorMessages.Count > 0)
            {
                string errorList = "Обнаружены следующие ошибки:\n\n";

                foreach (var error in errorMessages)
                {
                    string fieldName = GetFieldName(error.Key);
                    errorList += $"• {fieldName}: {error.Value}\n";
                }

                errorList += "\nПожалуйста, исправьте ошибки и попробуйте снова.";

                MessageBox.Show(errorList, "Ошибки валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetFieldName(Control control)
        {
            if (control == txtType) return "Тип материала";
            if (control == txtName) return "Наименование";
            if (control == txtUnit) return "Единица измерения";
            if (control == numQuantityPerPack) return "Количество в упаковке";
            if (control == numCost) return "Стоимость";
            if (control == numStockQuantity) return "Количество на складе";
            if (control == numMinQuantity) return "Минимальное количество";
            if (control == cmbSupplier) return "Поставщик";
            return control.Name;
        }

        private void SaveMaterial()
        {
            // Сбрасываем подсветку ошибок
            ResetErrorHighlights();

            // Проверяем все поля
            if (!ValidateAllFields())
            {
                ShowValidationErrors();
                return;
            }

            try
            {
                string query;
                SqlCommand command;

                if (isEditMode)
                {
                    // Редактирование существующего материала
                    query = @"UPDATE Materials SET 
                             type = @type, 
                             name = @name, 
                             description = @description,
                             quantity_per_pack = @quantity_per_pack,
                             unit = @unit,
                             cost = @cost,
                             stock_quantity = @stock_quantity,
                             min_quantity = @min_quantity,
                             supplier_id = @supplier_id
                             WHERE material_id = @material_id";
                }
                else
                {
                    // Добавление нового материала
                    query = @"INSERT INTO Materials 
                             (type, name, description, quantity_per_pack, unit, cost, stock_quantity, min_quantity, supplier_id)
                             VALUES 
                             (@type, @name, @description, @quantity_per_pack, @unit, @cost, @stock_quantity, @min_quantity, @supplier_id)";
                }

                command = new SqlCommand(query, connection);

                // Добавляем параметры
                command.Parameters.AddWithValue("@type", txtType.Text.Trim());
                command.Parameters.AddWithValue("@name", txtName.Text.Trim());
                command.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                command.Parameters.AddWithValue("@quantity_per_pack", numQuantityPerPack.Value);
                command.Parameters.AddWithValue("@unit", txtUnit.Text.Trim());
                command.Parameters.AddWithValue("@cost", numCost.Value);
                command.Parameters.AddWithValue("@stock_quantity", numStockQuantity.Value);
                command.Parameters.AddWithValue("@min_quantity", numMinQuantity.Value);
                command.Parameters.AddWithValue("@supplier_id", cmbSupplier.SelectedValue);

                if (isEditMode)
                {
                    command.Parameters.AddWithValue("@material_id", materialId);
                }

                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    string message = isEditMode ?
                        "Данные материала успешно обновлены!" :
                        "Новый материал успешно добавлен!";

                    MessageBox.Show(message, "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Не удалось сохранить данные!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetErrorHighlights()
        {
            // Восстанавливаем стандартный цвет фона для всех контролов
            txtType.BackColor = SystemColors.Window;
            txtName.BackColor = SystemColors.Window;
            txtUnit.BackColor = SystemColors.Window;
            numQuantityPerPack.BackColor = SystemColors.Window;
            numCost.BackColor = SystemColors.Window;
            numStockQuantity.BackColor = SystemColors.Window;
            numMinQuantity.BackColor = SystemColors.Window;
            cmbSupplier.BackColor = SystemColors.Window;
        }

        private void CalculateBatchInfo()
        {
            if (!ValidateAllFields())
                return;

            decimal stockQuantity = numStockQuantity.Value;
            decimal minQuantity = numMinQuantity.Value;
            decimal cost = numCost.Value;
            int quantityPerPack = (int)numQuantityPerPack.Value;

            if (stockQuantity < minQuantity)
            {
                decimal deficit = minQuantity - stockQuantity;
                int packsNeeded = (int)Math.Ceiling(deficit / quantityPerPack);
                decimal minPurchaseQuantity = packsNeeded * quantityPerPack;
                decimal batchCost = minPurchaseQuantity * cost;

                lblBatchInfo.Text = $"Требуется докупить: {minPurchaseQuantity} {txtUnit.Text} " +
                                   $"({packsNeeded} упаковок) на сумму {batchCost:F2} р";
                lblBatchInfo.Visible = true;
                lblBatchInfo.ForeColor = Color.Red;
            }
            else
            {
                lblBatchInfo.Text = "Запасов достаточно, докупка не требуется";
                lblBatchInfo.Visible = true;
                lblBatchInfo.ForeColor = Color.Green;
            }
        }

        // Обработчики событий
        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveMaterial();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void numValues_ValueChanged(object sender, EventArgs e)
        {
            CalculateBatchInfo();
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            // Здесь можно реализовать вызов формы добавления поставщика
            MessageBox.Show("Функция добавления поставщика в разработке", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtFields_TextChanged(object sender, EventArgs e)
        {
            // Обновляем расчет при изменении единицы измерения
            if (sender == txtUnit)
            {
                CalculateBatchInfo();
            }

            // Сбрасываем ошибку при вводе
            ClearError(sender as Control);
        }

        private void MaterialEditForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnCancel_Click(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                btnSave_Click(sender, e);
                e.Handled = true;
            }
        }

        private void numFields_ValueChanged(object sender, EventArgs e)
        {
            // Сбрасываем ошибку при изменении значения
            NumericUpDown numeric = sender as NumericUpDown;
            if (numeric != null)
            {
                ClearError(numeric);
            }
        }

        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Сбрасываем ошибку при выборе поставщика
            ClearError(cmbSupplier);
        }
    }
}