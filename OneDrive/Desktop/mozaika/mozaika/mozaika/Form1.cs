using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace mozaika
{
    public partial class Form1 : Form
    {
        private SqlConnection connection;
        private string currentTable = "";
        private DataTable dataTable;
        private SqlDataAdapter dataAdapter;
        private SqlCommandBuilder commandBuilder;
        private int currentUserId;
        private string currentUserRole;
        private bool hasUnsavedChanges = false;
        private DataGridViewRow currentEditingRow;
        private Dictionary<string, string> currentTableDisplayNames;

        public Form1()
        {
            InitializeComponent();
            dataGridView1.ReadOnly = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;
            InitializeDisplayNames();
        }

        public Form1(int userId, string userRole) : this()
        {
            currentUserId = userId;
            currentUserRole = userRole;
            SetupAccessByRole();
        }

        private void InitializeDisplayNames()
        {
            currentTableDisplayNames = new Dictionary<string, string>();

            // Определяем русские названия для всех столбцов всех таблиц
            // Сотрудники
            currentTableDisplayNames.Add("Employees_fio", "ФИО");
            currentTableDisplayNames.Add("Employees_birth_date", "Дата рождения");
            currentTableDisplayNames.Add("Employees_passport", "Паспорт");
            currentTableDisplayNames.Add("Employees_bank_details", "Банковские реквизиты");
            currentTableDisplayNames.Add("Employees_family_status", "Семейное положение");
            currentTableDisplayNames.Add("Employees_health_status", "Состояние здоровья");

            // Партнеры
            currentTableDisplayNames.Add("Partners_type", "Тип партнера");
            currentTableDisplayNames.Add("Partners_name", "Название компании");
            currentTableDisplayNames.Add("Partners_legal_address", "Юридический адрес");
            currentTableDisplayNames.Add("Partners_inn", "ИНН");
            currentTableDisplayNames.Add("Partners_director_fio", "Директор");
            currentTableDisplayNames.Add("Partners_phone", "Телефон");
            currentTableDisplayNames.Add("Partners_email", "Email");
            currentTableDisplayNames.Add("Partners_rating", "Рейтинг");
            currentTableDisplayNames.Add("Partners_sales_places", "Торговые точки");

            // Продукция
            currentTableDisplayNames.Add("Products_name", "Название");
            currentTableDisplayNames.Add("Products_type", "Тип");
            currentTableDisplayNames.Add("Products_size", "Размер");
            currentTableDisplayNames.Add("Products_color", "Цвет");
            currentTableDisplayNames.Add("Products_description", "Описание");
            currentTableDisplayNames.Add("Products_cost_price", "Себестоимость");
            currentTableDisplayNames.Add("Products_selling_price", "Цена продажи");
            currentTableDisplayNames.Add("Products_quantity_in_stock", "Количество на складе");
            currentTableDisplayNames.Add("Products_min_stock", "Минимальный запас");

            // Материалы
            currentTableDisplayNames.Add("Materials_type", "Тип");
            currentTableDisplayNames.Add("Materials_name", "Название");
            currentTableDisplayNames.Add("Materials_quantity_per_pack", "Количество в упаковке");
            currentTableDisplayNames.Add("Materials_unit", "Единица измерения");
            currentTableDisplayNames.Add("Materials_description", "Описание");
            currentTableDisplayNames.Add("Materials_cost", "Стоимость");
            currentTableDisplayNames.Add("Materials_stock_quantity", "Количество на складе");
            currentTableDisplayNames.Add("Materials_min_quantity", "Минимальное количество");

            // Заявки
            currentTableDisplayNames.Add("Orders_order_date", "Дата заявки");
            currentTableDisplayNames.Add("Orders_product_id", "ID продукции");
            currentTableDisplayNames.Add("Orders_quantity", "Количество");
            currentTableDisplayNames.Add("Orders_delivery_date", "Дата доставки");
            currentTableDisplayNames.Add("Orders_status", "Статус");
            currentTableDisplayNames.Add("Orders_total_cost", "Общая стоимость");
            currentTableDisplayNames.Add("Orders_payment_status", "Статус оплаты");

            // Поставщики
            currentTableDisplayNames.Add("Suppliers_name", "Название");
            currentTableDisplayNames.Add("Suppliers_type", "Тип");
            currentTableDisplayNames.Add("Suppliers_inn", "ИНН");
            currentTableDisplayNames.Add("Suppliers_legal_address", "Юридический адрес");
            currentTableDisplayNames.Add("Suppliers_phone", "Телефон");
            currentTableDisplayNames.Add("Suppliers_email", "Email");
            currentTableDisplayNames.Add("Suppliers_rating", "Рейтинг");

            // Скидки
            currentTableDisplayNames.Add("Discounts_discount_percentage", "Процент скидки");
            currentTableDisplayNames.Add("Discounts_start_date", "Дата начала");
            currentTableDisplayNames.Add("Discounts_end_date", "Дата окончания");
            currentTableDisplayNames.Add("Discounts_min_order_amount", "Минимальная сумма заказа");
            currentTableDisplayNames.Add("Discounts_description", "Описание");

            // Пользователи
            currentTableDisplayNames.Add("Users_username", "Логин");
            currentTableDisplayNames.Add("Users_role", "Роль");
            currentTableDisplayNames.Add("Users_created_at", "Дата создания");
        }

        private string GetColumnDisplayName(string tableName, string columnName)
        {
            string key = $"{tableName}_{columnName}";
            return currentTableDisplayNames.ContainsKey(key) ? currentTableDisplayNames[key] : columnName;
        }

        private void SetupAccessByRole()
        {
            switch (currentUserRole)
            {
                case "Кладовщик":
                    партнерыToolStripMenuItem.Enabled = false;
                    заявкиToolStripMenuItem.Enabled = false;
                    аналитикаToolStripMenuItem.Enabled = false;
                    сотрудникиToolStripMenuItem.Enabled = false;
                    поставщикиToolStripMenuItem.Enabled = false;
                    пользователиToolStripMenuItem.Enabled = false;
                    break;
                case "Мастер":
                    партнерыToolStripMenuItem.Enabled = false;
                    аналитикаToolStripMenuItem.Enabled = false;
                    сотрудникиToolStripMenuItem.Enabled = false;
                    поставщикиToolStripMenuItem.Enabled = false;
                    пользователиToolStripMenuItem.Enabled = false;
                    break;
                case "Менеджер":
                    сотрудникиToolStripMenuItem.Enabled = false;
                    поставщикиToolStripMenuItem.Enabled = false;
                    пользователиToolStripMenuItem.Enabled = false;
                    break;
                case "Аналитик":
                    сотрудникиToolStripMenuItem.Enabled = false;
                    партнерыToolStripMenuItem.Enabled = false;
                    продукцияToolStripMenuItem.Enabled = false;
                    материалыToolStripMenuItem.Enabled = false;
                    заявкиToolStripMenuItem.Enabled = false;
                    поставщикиToolStripMenuItem.Enabled = false;
                    пользователиToolStripMenuItem.Enabled = false;
                    break;
            }

            this.Text = $"Производственная компания 'Мозаика' - {currentUserRole}";
            statusLabel.Text = $"Вход выполнен: {currentUserRole}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConnectToDatabase();
        }

        private void ConnectToDatabase()
        {
            try
            {
                string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=upraktik;Integrated Security=True";
                connection = new SqlConnection(connectionString);
                connection.Open();
                statusLabel.Text += " | Подключено к базе данных";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTable(string tableName, string displayName)
        {
            try
            {
                if (hasUnsavedChanges && dataTable != null && dataTable.GetChanges() != null)
                {
                    DialogResult result = MessageBox.Show("Сохранить изменения перед загрузкой новой таблицы?", "Сохранение изменений",
                        MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        SaveChanges();
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        return;
                    }
                }

                currentTable = tableName;
                HideEditPanel();

                string query = $"SELECT * FROM {tableName}";
                dataAdapter = new SqlDataAdapter(query, connection);
                commandBuilder = new SqlCommandBuilder(dataAdapter);

                dataAdapter.UpdateCommand = commandBuilder.GetUpdateCommand();
                dataAdapter.InsertCommand = commandBuilder.GetInsertCommand();
                dataAdapter.DeleteCommand = commandBuilder.GetDeleteCommand();

                dataTable = new DataTable();
                dataAdapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable;
                statusLabel.Text = $"{displayName} | Загружено записей: {dataTable.Rows.Count}";
                hasUnsavedChanges = false;

                ConfigureDataGridViewColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridViewColumns()
        {
            if (dataGridView1.Columns.Count == 0) return;

            // Устанавливаем русские названия для заголовков столбцов
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                string displayName = GetColumnDisplayName(currentTable, column.Name);
                column.HeaderText = displayName;
            }

            switch (currentTable)
            {
                case "Employees":
                    dataGridView1.Columns["employee_id"].Visible = false;
                    break;
                case "Partners":
                    dataGridView1.Columns["partner_id"].Visible = false;
                    break;
                case "Suppliers":
                    dataGridView1.Columns["supplier_id"].Visible = false;
                    break;
                case "Materials":
                    dataGridView1.Columns["material_id"].Visible = false;
                    dataGridView1.Columns["supplier_id"].Visible = false;
                    break;
                case "Products":
                    dataGridView1.Columns["product_id"].Visible = false;
                    dataGridView1.Columns["material_id"].Visible = false;
                    break;
                case "Orders":
                    dataGridView1.Columns["order_id"].Visible = false;
                    dataGridView1.Columns["partner_id"].Visible = false;
                    dataGridView1.Columns["employee_id"].Visible = false;
                    break;
                case "Discounts":
                    dataGridView1.Columns["discount_id"].Visible = false;
                    dataGridView1.Columns["partner_id"].Visible = false;
                    break;
                case "Users":
                    dataGridView1.Columns["user_id"].Visible = false;
                    dataGridView1.Columns["employee_id"].Visible = false;
                    dataGridView1.Columns["password_hash"].Visible = false;
                    break;
            }

            dataGridView1.ReadOnly = !CheckEditPermission();
        }

        // Обработчики меню
        private void сотрудникиToolStripMenuItem_Click(object sender, EventArgs e) => LoadTable("Employees", "Сотрудники");
        private void партнерыToolStripMenuItem_Click(object sender, EventArgs e) => LoadTable("Partners", "Партнеры");
        private void продукцияToolStripMenuItem_Click(object sender, EventArgs e) => LoadTable("Products", "Продукция");
        private void материалыToolStripMenuItem_Click(object sender, EventArgs e) => LoadTable("Materials", "Материалы");
        private void заявкиToolStripMenuItem_Click(object sender, EventArgs e) => LoadTable("Orders", "Заявки");
        private void поставщикиToolStripMenuItem_Click(object sender, EventArgs e) => LoadTable("Suppliers", "Поставщики");
        private void аналитикаToolStripMenuItem_Click(object sender, EventArgs e) => LoadTable("Discounts", "Скидки и аналитика");
        private void пользователиToolStripMenuItem_Click(object sender, EventArgs e) => LoadTable("Users", "Пользователи");

        // НОВЫЙ МЕТОД: Показать панель редактирования
        private void ShowEditPanel(DataGridViewRow row)
        {
            currentEditingRow = row;
            flowLayoutEditFields.Controls.Clear();

            string tableDisplayName = GetTableDisplayName(currentTable);
            lblEditTitle.Text = $"Редактирование {tableDisplayName} ";

            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.Visible && dataGridView1.Columns[cell.ColumnIndex].Visible)
                {
                    string columnName = dataGridView1.Columns[cell.ColumnIndex].Name;
                    string displayName = GetColumnDisplayName(currentTable, columnName);
                    object cellValue = cell.Value ?? "";

                    // Создаем панель для поля
                    Panel fieldPanel = new Panel();
                    fieldPanel.Size = new Size(300, 60);
                    fieldPanel.Margin = new Padding(5);

                    // Метка с названием поля
                    Label label = new Label();
                    label.Text = displayName + ":";
                    label.Location = new Point(5, 5);
                    label.Size = new Size(290, 20);
                    label.Font = new Font("Comic Sans MS", 8F, FontStyle.Bold);
                    fieldPanel.Controls.Add(label);

                    // Текстовое поле для значения
                    TextBox textBox = new TextBox();
                    textBox.Text = cellValue.ToString();
                    textBox.Location = new Point(5, 30);
                    textBox.Size = new Size(290, 25);
                    textBox.Font = new Font("Comic Sans MS", 8F);
                    textBox.Tag = cell.ColumnIndex; // Сохраняем индекс колонки
                    textBox.TextChanged += EditField_TextChanged;
                    fieldPanel.Controls.Add(textBox);

                    flowLayoutEditFields.Controls.Add(fieldPanel);
                }
            }

            panelEdit.Visible = true;
        }

        // НОВЫЙ МЕТОД: Скрыть панель редактирования
        private void HideEditPanel()
        {
            panelEdit.Visible = false;
            flowLayoutEditFields.Controls.Clear();
            currentEditingRow = null;
        }

        // НОВЫЙ МЕТОД: Обработчик изменения текста в полях редактирования
        private void EditField_TextChanged(object sender, EventArgs e)
        {
            if (currentEditingRow != null && sender is TextBox textBox)
            {
                int columnIndex = (int)textBox.Tag;
                if (columnIndex >= 0 && columnIndex < currentEditingRow.Cells.Count)
                {
                    currentEditingRow.Cells[columnIndex].Value = textBox.Text;
                    hasUnsavedChanges = true;
                    statusLabel.Text = "Данные изменены. Не забудьте сохранить изменения!";
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentTable))
            {
                if (hasUnsavedChanges)
                {
                    DialogResult result = MessageBox.Show("Есть несохраненные изменения. Обновить данные и потерять изменения?", "Несохраненные изменения",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                    {
                        return;
                    }
                }

                HideEditPanel();
                LoadTable(currentTable, GetTableDisplayName(currentTable));
            }
        }

        private string GetTableDisplayName(string tableName)
        {
            switch (tableName)
            {
                case "Employees": return "сотрудника";
                case "Partners": return "партнера";
                case "Products": return "продукции";
                case "Materials": return "материала";
                case "Orders": return "заявки";
                case "Suppliers": return "поставщика";
                case "Discounts": return "скидки";
                case "Users": return "пользователя";
                default: return "записи";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentTable))
            {
                MessageBox.Show("Выберите таблицу для добавления записи", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!CheckAddPermission())
            {
                MessageBox.Show("Недостаточно прав для добавления записей", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataRow newRow = dataTable.NewRow();

                switch (currentTable)
                {
                    case "Employees":
                        newRow["fio"] = "Новый сотрудник";
                        newRow["birth_date"] = DateTime.Today;
                        newRow["passport"] = "0000 000000";
                        newRow["bank_details"] = "р/с 00000000000000000000";
                        newRow["family_status"] = "не указано";
                        newRow["health_status"] = "здоров";
                        break;
                    case "Partners":
                        newRow["type"] = "розничная сеть";
                        newRow["name"] = "Новый партнер";
                        newRow["legal_address"] = "Адрес не указан";
                        newRow["inn"] = "0000000000";
                        newRow["director_fio"] = "ФИО не указано";
                        newRow["phone"] = "+7-000-000-00-00";
                        newRow["email"] = "email@example.com";
                        newRow["rating"] = 0.0;
                        newRow["sales_places"] = "Не указано";
                        break;
                    case "Materials":
                        newRow["type"] = "сырье";
                        newRow["name"] = "Новый материал";
                        newRow["quantity_per_pack"] = 1;
                        newRow["unit"] = "шт";
                        newRow["description"] = "Описание материала";
                        newRow["cost"] = 0.0;
                        newRow["stock_quantity"] = 0.0;
                        newRow["min_quantity"] = 0.0;
                        newRow["supplier_id"] = 1;
                        break;
                    case "Products":
                        newRow["name"] = "Новый продукт";
                        newRow["type"] = "напольная";
                        newRow["size"] = "30x30";
                        newRow["color"] = "белый";
                        newRow["description"] = "Описание продукта";
                        newRow["cost_price"] = 0.0;
                        newRow["selling_price"] = 0.0;
                        newRow["material_id"] = 1;
                        newRow["quantity_in_stock"] = 0;
                        newRow["min_stock"] = 0;
                        break;
                }

                dataTable.Rows.Add(newRow);
                hasUnsavedChanges = true;
                statusLabel.Text = "Добавлена новая запись. Не забудьте сохранить изменения!";

                // Показываем панель редактирования для новой записи
                if (dataGridView1.Rows.Count > 0)
                {
                    dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[1];
                    ShowEditPanel(dataGridView1.Rows[dataGridView1.Rows.Count - 1]);
                }

                MessageBox.Show("Новая запись добавлена. Заполните данные и сохраните изменения!", "Добавление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении записи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool CheckAddPermission()
        {
            return currentUserRole == "Администратор" || currentUserRole == "Менеджер" || currentUserRole == "Мастер";
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!CheckEditPermission())
            {
                MessageBox.Show("Недостаточно прав для редактирования записей", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ShowEditPanel(dataGridView1.CurrentRow);
        }

        private bool CheckEditPermission()
        {
            return currentUserRole == "Администратор" || currentUserRole == "Менеджер";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!CheckDeletePermission())
            {
                MessageBox.Show("Недостаточно прав для удаления записей", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить выбранную запись?", "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Получаем ID материала перед удалением
                    DataRowView rowView = (DataRowView)dataGridView1.CurrentRow.DataBoundItem;

                    if (currentTable == "Materials")
                    {
                        int materialId = Convert.ToInt32(rowView["material_id"]);
                        string materialName = rowView["name"].ToString();

                        // Проверяем, есть ли связанные записи
                        DialogResult cascadeResult = MessageBox.Show(
                            $"Материал '{materialName}' связан с другими записями (поставки).\n" +
                            "Удалить все связанные поставки? (Да)\n" +
                            "Или отменить удаление? (Нет)",
                            "Найдены связанные записи",
                            MessageBoxButtons.YesNoCancel,
                            MessageBoxIcon.Warning);

                        if (cascadeResult == DialogResult.Yes)
                        {
                            // Удаляем связанные записи сначала
                            DeleteRelatedMaterialDeliveries(materialId);

                            // Затем удаляем сам материал
                            rowView.Row.Delete();
                        }
                        else if (cascadeResult == DialogResult.No)
                        {
                            return; // Отмена удаления
                        }
                    }
                    else
                    {
                        rowView.Row.Delete();
                    }

                    hasUnsavedChanges = true;
                    HideEditPanel();
                    statusLabel.Text = "Запись удалена. Не забудьте сохранить изменения!";

                    MessageBox.Show("Запись удалена. Не забудьте сохранить изменения!", "Удаление",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex) when (ex.Number == 547) // Ошибка ссылочной целостности
                {
                    MessageBox.Show(
                        "Невозможно удалить запись, так как на нее есть ссылки в других таблицах.\n" +
                        "Сначала удалите связанные записи в таблице 'Поставки материалов'.",
                        "Ошибка удаления",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteRelatedMaterialDeliveries(int materialId)
        {
            try
            {
                string deleteQuery = "DELETE FROM MaterialDeliveries WHERE material_id = @materialId";

                using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@materialId", materialId);
                    int rowsDeleted = command.ExecuteNonQuery();

                    MessageBox.Show($"Удалено связанных поставок: {rowsDeleted}", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления связанных записей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw; // Пробрасываем исключение дальше
            }
        }

        private bool CheckDeletePermission()
        {
            return currentUserRole == "Администратор";
        }

        private void SaveChanges()
        {
            try
            {
                if (dataAdapter != null && dataTable != null && dataTable.GetChanges() != null)
                {
                    // Обработка специальных случаев для таблицы Materials
                    if (currentTable == "Materials")
                    {
                        DataTable changes = dataTable.GetChanges();

                        // Проверяем уникальность названий для новых материалов
                        foreach (DataRow row in changes.Rows)
                        {
                            if (row.RowState == DataRowState.Added)
                            {
                                string materialName = row["name"].ToString();
                                if (!IsMaterialNameUnique(materialName))
                                {
                                    MessageBox.Show($"Материал '{materialName}' уже существует! Изменение не сохранено.",
                                        "Ошибка уникальности", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }
                        }
                    }

                    int rowsAffected = dataAdapter.Update(dataTable);
                    dataTable.AcceptChanges();

                    hasUnsavedChanges = false;
                    statusLabel.Text = $"Изменения сохранены в базе данных. Затронуто строк: {rowsAffected}";

                    MessageBox.Show($"Изменения успешно сохранены в базу данных!\nЗатронуто строк: {rowsAffected}", "Сохранение",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Нет изменений для сохранения", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SqlException ex) when (ex.Number == 547) // Ошибка ссылочной целостности
            {
                MessageBox.Show($"Ошибка ссылочной целостности: {ex.Message}\n" +
                               "Невозможно удалить/изменить запись, так как на нее есть ссылки в других таблицах.",
                               "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SqlException ex) when (ex.Number == 2627) // Ошибка уникальности
            {
                MessageBox.Show($"Ошибка уникальности: {ex.Message}\n" +
                               "Запись с такими данными уже существует.",
                               "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка базы данных при сохранении: {ex.Message}\nПроверьте корректность введенных данных.", "Ошибка базы данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения изменений: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsMaterialNameUnique(string materialName)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Materials WHERE name = @name";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", materialName);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count == 0;
                }
            }
            catch (Exception)
            {
                return true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveChanges();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentTable) || dataTable == null)
            {
                MessageBox.Show("Сначала выберите таблицу", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string searchText = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                dataTable.DefaultView.RowFilter = "";
                statusLabel.Text = $"Загружено записей: {dataTable.Rows.Count}";
                return;
            }

            try
            {
                DataView dataView = dataTable.DefaultView;
                string filter = "";

                foreach (DataColumn column in dataTable.Columns)
                {
                    if (column.DataType == typeof(string) && column.ColumnName != "password_hash")
                    {
                        if (!string.IsNullOrEmpty(filter))
                            filter += " OR ";
                        filter += $"{column.ColumnName} LIKE '%{searchText}%'";
                    }
                    else if (column.DataType == typeof(int) || column.DataType == typeof(decimal) || column.DataType == typeof(double))
                    {
                        if (!string.IsNullOrEmpty(filter))
                            filter += " OR ";
                        filter += $"{column.ColumnName} LIKE '%{searchText}%'";
                    }
                }

                dataView.RowFilter = filter;
                statusLabel.Text = $"Найдено записей: {dataView.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (CheckEditPermission())
                {
                    ShowEditPanel(dataGridView1.Rows[e.RowIndex]);
                }
                else
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    string recordInfo = "";

                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Visible && cell.Value != null)
                        {
                            string columnName = dataGridView1.Columns[cell.ColumnIndex].Name;
                            string displayName = GetColumnDisplayName(currentTable, columnName);
                            recordInfo += $"{displayName}: {cell.Value}\n";
                        }
                    }

                    MessageBox.Show(recordInfo, "Просмотр записи",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                statusLabel.Text = $"Выбрана запись {dataGridView1.CurrentRow.Index + 1} из {dataGridView1.Rows.Count}";

                // Автоматически показываем панель редактирования при выборе строки
                if (CheckEditPermission() && dataGridView1.Focused)
                {
                    ShowEditPanel(dataGridView1.CurrentRow);
                }
            }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            hasUnsavedChanges = true;
            statusLabel.Text = "Данные изменены. Не забудьте сохранить изменения!";
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                hasUnsavedChanges = true;
                statusLabel.Text = "Данные изменены. Не забудьте сохранить изменения!";
            }
        }

        private void btnCalculateMinBatch_Click(object sender, EventArgs e)
        {
            if (currentTable == "Materials" && dataGridView1.CurrentRow != null)
            {
                try
                {
                    ProductionCalculatorForm productionCalculatorForm = new ProductionCalculatorForm();
                    productionCalculatorForm.ShowDialog();
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка расчета: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите материал для расчета", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private decimal CalculateMinBatchCost(decimal stockQuantity, decimal minQuantity, decimal cost, int quantityPerPack)
        {
            if (stockQuantity >= minQuantity)
                return 0;

            decimal deficit = minQuantity - stockQuantity;
            int packsNeeded = (int)Math.Ceiling(deficit / quantityPerPack);
            decimal minBatchQuantity = packsNeeded * quantityPerPack;

            return minBatchQuantity * cost;
        }

        private void btnMaterialSuppliers_Click(object sender, EventArgs e)
        {
            if (currentTable == "Materials" && dataGridView1.CurrentRow != null)
            {
                try
                {
                    DataRowView row = (DataRowView)dataGridView1.CurrentRow.DataBoundItem;
                    int materialId = Convert.ToInt32(row["material_id"]);
                    string materialName = row["name"].ToString();

                    ShowMaterialSuppliers(materialId, materialName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите материал для просмотра поставщиков", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ShowMaterialSuppliers(int materialId, string materialName)
        {
            try
            {
                string query = @"
                    SELECT s.name AS Поставщик, 
                           s.type AS Тип,
                           s.inn AS ИНН,
                           (SELECT COUNT(*) FROM Materials m WHERE m.supplier_id = s.supplier_id) AS КоличествоМатериалов
                    FROM Suppliers s
                    INNER JOIN Materials m ON s.supplier_id = m.supplier_id
                    WHERE m.material_id = @materialId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@materialId", materialId);

                    DataTable suppliersTable = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(suppliersTable);
                    }

                    string suppliersInfo = $"Поставщики материала: {materialName}\n\n";
                    foreach (DataRow supplierRow in suppliersTable.Rows)
                    {
                        suppliersInfo += $"Поставщик: {supplierRow["Поставщик"]}\n";
                        suppliersInfo += $"Тип: {supplierRow["Тип"]}\n";
                        suppliersInfo += $"ИНН: {supplierRow["ИНН"]}\n";
                        suppliersInfo += $"Материалов у поставщика: {supplierRow["КоличествоМатериалов"]}\n";
                        suppliersInfo += "------------------------\n";
                    }

                    MessageBox.Show(suppliersInfo, "Поставщики материала",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти из системы?", "Выход",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SaveChanges();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Hide();
            }
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Производственная компания 'Мозаика'\n\nВерсия 1.0\nСистема управления производством керамической плитки",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void сменитьПользователяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите сменить пользователя?", "Смена пользователя",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SaveChanges();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Hide();
            }
        }

        private void данныеОСистемеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string systemInfo = $"База данных: {connection.Database}\n" +
                                   $"Сервер: {connection.DataSource}\n" +
                                   $"Версия сервера: {connection.ServerVersion}\n" +
                                   $"Состояние: {connection.State}\n" +
                                   $"Текущий пользователь: {currentUserRole}";

                MessageBox.Show(systemInfo, "Данные о системе", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения информации о системе: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.Handled = true;
            }
        }
        private void btnShowMaterialsCalculation_Click(object sender, EventArgs e)
        {
            MaterialsCalculationForm materialsForm = new MaterialsCalculationForm();
            materialsForm.ShowDialog();
        }

        private void отчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Раздел отчетов в разработке", "Отчеты",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        // Для добавления нового материала
        private void btnAddMaterial_Click(object sender, EventArgs e)
        {
            MaterialEditForm materialForm = new MaterialEditForm();
            if (materialForm.ShowDialog() == DialogResult.OK)
            {
                // Обновить таблицу материалов после добавления
                LoadTable("Materials", "Материалы");
            }
        }

        // Для редактирования выбранного материала
        private void btnEditMaterial_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите материал для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DataRowView row = (DataRowView)dataGridView1.CurrentRow.DataBoundItem;
                int materialId = Convert.ToInt32(row["material_id"]);

                MaterialEditForm materialForm = new MaterialEditForm(materialId);
                if (materialForm.ShowDialog() == DialogResult.OK)
                {
                    // Обновить таблицу материалов после редактирования
                    LoadTable("Materials", "Материалы");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                SaveChanges();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (hasUnsavedChanges && dataTable != null && dataTable.GetChanges() != null)
            {
                DialogResult result = MessageBox.Show("Сохранить изменения перед выходом?", "Сохранение изменений",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    SaveChanges();
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
            }

            if (connection != null && connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
            base.OnFormClosing(e);
        }
    }
}