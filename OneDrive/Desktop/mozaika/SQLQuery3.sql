

---- Таблица Suppliers (Поставщики)
--CREATE TABLE Suppliers (
--    supplier_id INT IDENTITY(1,1) PRIMARY KEY,
--    type NVARCHAR(50),
--    name NVARCHAR(255) NOT NULL,
--    inn NVARCHAR(12) NOT NULL UNIQUE
--);
--GO

---- Таблица Partners (Партнеры)
--CREATE TABLE Partners (
--    partner_id INT IDENTITY(1,1) PRIMARY KEY,
--    type NVARCHAR(50) NOT NULL,
--    name NVARCHAR(255) NOT NULL,
--    legal_address NVARCHAR(500) NOT NULL,
--    inn NVARCHAR(12) NOT NULL UNIQUE,
--    director_fio NVARCHAR(100) NOT NULL,
--    phone NVARCHAR(20) NOT NULL,
--    email NVARCHAR(100) NOT NULL,
--    rating DECIMAL(3,1),
--    sales_places NVARCHAR(500)
--);
--GO

---- Таблица Employees (Сотрудники)
--CREATE TABLE Employees (
--    employee_id INT IDENTITY(1,1) PRIMARY KEY,
--    fio NVARCHAR(100) NOT NULL,
--    birth_date DATE NOT NULL,
--    passport NVARCHAR(20) NOT NULL UNIQUE,
--    bank_details NVARCHAR(50) NOT NULL,
--    family_status NVARCHAR(20),
--    health_status NVARCHAR(50)
--);
--GO

---- Таблица Materials (Материалы)
--CREATE TABLE Materials (
--    material_id INT IDENTITY(1,1) PRIMARY KEY,
--    type NVARCHAR(50) NOT NULL,
--    name NVARCHAR(100) NOT NULL UNIQUE,
--    quantity_per_pack INT NOT NULL,
--    unit NVARCHAR(10) NOT NULL,
--    description NVARCHAR(500),
--    cost DECIMAL(10,2) NOT NULL,
--    stock_quantity DECIMAL(10,2) NOT NULL,
--    min_quantity DECIMAL(10,2) NOT NULL,
--    supplier_id INT NOT NULL,
--    FOREIGN KEY (supplier_id) REFERENCES Suppliers(supplier_id)
--);
--GO

---- Таблица Discounts (Скидки)
--CREATE TABLE Discounts (
--    discount_id INT IDENTITY(1,1) PRIMARY KEY,
--    partner_id INT NOT NULL,
--    min_sales_amount DECIMAL(12,2) NOT NULL,
--    discount_percent DECIMAL(5,2) NOT NULL,
--    start_date DATE NOT NULL,
--    end_date DATE NOT NULL,
--    FOREIGN KEY (partner_id) REFERENCES Partners(partner_id)
--);
--GO

---- Таблица Users (Пользователи)
--CREATE TABLE Users (
--    user_id INT IDENTITY(1,1) PRIMARY KEY,
--    employee_id INT NOT NULL UNIQUE,
--    username NVARCHAR(50) NOT NULL UNIQUE,
--    password_hash NVARCHAR(255) NOT NULL,
--    role NVARCHAR(50) NOT NULL,
--    FOREIGN KEY (employee_id) REFERENCES Employees(employee_id)
--);
--GO

---- Таблица MaterialDeliveries (Поставки материалов)
--CREATE TABLE MaterialDeliveries (
--    delivery_id INT IDENTITY(1,1) PRIMARY KEY,
--    partner_id INT NOT NULL,
--    material_id INT NOT NULL,
--    delivery_date DATE NOT NULL,
--    quantity DECIMAL(10,2) NOT NULL,
--    unit_price DECIMAL(10,2) NOT NULL,
--    delivery_status NVARCHAR(20) NOT NULL,
--    created_date DATE NOT NULL,
--    created_by INT NOT NULL,
--    FOREIGN KEY (partner_id) REFERENCES Partners(partner_id),
--    FOREIGN KEY (material_id) REFERENCES Materials(material_id),
--    FOREIGN KEY (created_by) REFERENCES Employees(employee_id)
--);
---- Таблица Products (Продукция)
--CREATE TABLE Products (
--    product_id INT IDENTITY(1,1) PRIMARY KEY,
--    name NVARCHAR(255) NOT NULL,
--    type NVARCHAR(50) NOT NULL,
--    size NVARCHAR(20) NOT NULL,
--    color NVARCHAR(30) NOT NULL,
--    description NVARCHAR(500),
--    cost_price DECIMAL(10,2) NOT NULL,
--    selling_price DECIMAL(10,2) NOT NULL,
--    material_id INT NOT NULL,
--    quantity_in_stock INT NOT NULL,
--    min_stock INT NOT NULL,
--    FOREIGN KEY (material_id) REFERENCES Materials(material_id)
--);
--GO

---- Таблица Orders (Заявки)
--CREATE TABLE Orders (
--    order_id INT IDENTITY(1,1) PRIMARY KEY,
--    partner_id INT NOT NULL,
--    employee_id INT NOT NULL,
--    order_date DATE NOT NULL,
--    delivery_date DATE NOT NULL,
--    total_amount DECIMAL(12,2) NOT NULL,
--    status NVARCHAR(20) NOT NULL,
--    created_date DATE NOT NULL,
--    FOREIGN KEY (partner_id) REFERENCES Partners(partner_id),
--    FOREIGN KEY (employee_id) REFERENCES Employees(employee_id)
--);
--GO

---- Таблица OrderItems (Позиции заказа)
--CREATE TABLE OrderItems (
--    order_item_id INT IDENTITY(1,1) PRIMARY KEY,
--    order_id INT NOT NULL,
--    product_id INT NOT NULL,
--    quantity INT NOT NULL,
--    unit_price DECIMAL(10,2) NOT NULL,
--    total_price DECIMAL(10,2) NOT NULL,
--    FOREIGN KEY (order_id) REFERENCES Orders(order_id),
--    FOREIGN KEY (product_id) REFERENCES Products(product_id)
--);
--GO

-- Заполнение Products
INSERT INTO Products (name, type, size, color, description, cost_price, selling_price, material_id, quantity_in_stock, min_stock) VALUES
(N'Плитка керамическая белая 30x30', N'напольная', N'30x30', N'белый', N'Плитка для пола, глянцевая', 450.00, 750.00, 2, 1500, 500),
(N'Плитка керамическая красная 25x25', N'напольная', N'25x25', N'красный', N'Плитка для пола, матовая', 380.00, 650.00, 1, 2000, 600),
(N'Плитка декоративная синяя 20x20', N'декоративная', N'20x20', N'синий', N'Декоративная вставка', 520.00, 890.00, 3, 800, 200),
(N'Плитка для ванной зеленая 15x15', N'стеновая', N'15x15', N'зеленый', N'Влагостойкая для ванн', 480.00, 820.00, 4, 1200, 300),
(N'Плитка с глазурью 40x40', N'напольная', N'40x40', N'бежевый', N'С прозрачной глазурью', 680.00, 1150.00, 5, 900, 400);
GO

-- Заполнение Orders
INSERT INTO Orders (partner_id, employee_id, order_date, delivery_date, total_amount, status, created_date) VALUES
(1, 2, '2024-01-10', '2024-01-25', 350000.00, N'выполнен', '2024-01-10'),
(2, 2, '2024-01-15', '2024-02-05', 280000.00, N'в производстве', '2024-01-15'),
(3, 2, '2024-01-20', '2024-02-10', 150000.00, N'в производстве', '2024-01-20'),
(4, 2, '2024-02-01', '2024-02-20', 420000.00, N'новый', '2024-02-01'),
(1, 2, '2024-02-05', '2024-02-25', 380000.00, N'новый', '2024-02-05');
GO

-- Заполнение OrderItems
INSERT INTO OrderItems (order_id, product_id, quantity, unit_price, total_price) VALUES
(1, 1, 200, 750.00, 150000.00),
(1, 2, 150, 650.00, 97500.00),
(1, 5, 100, 1150.00, 115000.00),
(2, 3, 120, 890.00, 106800.00),
(2, 4, 100, 820.00, 82000.00),
(2, 5, 80, 1150.00, 92000.00),
(3, 2, 230, 650.00, 149500.00),
(4, 1, 300, 750.00, 225000.00),
(4, 3, 150, 890.00, 133500.00),
(4, 4, 75, 820.00, 61500.00),
(5, 1, 250, 750.00, 187500.00),
(5, 5, 150, 1150.00, 172500.00);
GO
GO

-- Заполнение Suppliers
INSERT INTO Suppliers (type, name, inn) VALUES
(N'сырье', N'ООО ГлинаПро', N'7701234567'),
(N'химия', N'АО ХимПигменты', N'7801987654'),
(N'сырье', N'ИП КварцСнаб', N'6605554433'),
(N'упаковка', N'ООО УпаковкаСервис', N'7709876543');
GO

-- Заполнение Partners
INSERT INTO Partners (type, name, legal_address, inn, director_fio, phone, email, rating, sales_places) VALUES
(N'розничная сеть', N'ООО СтройМир', N'г. Москва, ул. Строителей, 15', N'7701123456', N'Иванов Петр Сергеевич', N'+7-495-123-45-67', N'info@stroymir.ru', 5.0, N'10 магазинов в Москве'),
(N'оптовый поставщик', N'АО КерамикаПлюс', N'г. Санкт-Петербург, Невский пр-т, 100', N'7801987654', N'Сидорова Мария Ивановна', N'+7-812-987-65-43', N'order@ceramicplus.ru', 4.5, N'Интернет-магазин, 3 склада'),
(N'розничный магазин', N'ИП Отделочные материалы', N'г. Екатеринбург, ул. Мамина-Сибиряка, 25', N'6605123456', N'Петров Алексей Владимирович', N'+7-343-456-78-90', N'ip-om@mail.ru', 4.0, N'1 магазин в ТЦ Мега'),
(N'строительная компания', N'ООО ДомКерамики', N'г. Новосибирск, ул. Ленина, 89', N'5405765432', N'Козлова Анна Дмитриевна', N'+7-383-234-56-78', N'domceramic@yandex.ru', 4.8, N'2 магазина, сайт');
GO

-- Заполнение Employees
INSERT INTO Employees (fio, birth_date, passport, bank_details, family_status, health_status) VALUES
(N'Иванов Петр Сергеевич', '1980-05-15', N'4510 123456', N'р/с 40817810099910004312', N'женат', N'здоров'),
(N'Сидорова Мария Ивановна', '1975-08-22', N'4511 654321', N'р/с 40817810088820005423', N'замужем', N'здоров'),
(N'Петров Алексей Владимирович', '1985-12-10', N'4512 789012', N'р/с 40817810077730006534', N'холост', N'здоров'),
(N'Козлова Анна Дмитриевна', '1990-03-30', N'4513 345678', N'р/с 40817810066640007645', N'замужем', N'здоров'),
(N'Смирнов Дмитрий Олегович', '1978-07-18', N'4514 901234', N'р/с 40817810055550008756', N'женат', N'хронический бронхит');
GO

-- Заполнение Materials
INSERT INTO Materials (type, name, quantity_per_pack, unit, description, cost, stock_quantity, min_quantity, supplier_id) VALUES
(N'глина', N'Глина красная', 50, N'кг', N'Основная глина для производства', 150.00, 800, 1000, 1),
(N'глина', N'Глина белая', 25, N'кг', N'Глина для светлых сортов плитки', 280.00, 400, 500, 1),
(N'пигмент', N'Пигмент синий', 10, N'кг', N'Синий краситель для плитки', 1200.00, 40, 50, 2),
(N'пигмент', N'Пигмент зеленый', 10, N'кг', N'Зеленый краситель', 1100.00, 45, 60, 2),
(N'глазурь', N'Глазурь прозрачная', 20, N'кг', N'Прозрачное покрытие', 850.00, 250, 300, 2),
(N'наполнитель', N'Песок кварцевый', 40, N'кг', N'Кварцевый песок фракции 0.1-0.3 мм', 80.00, 1200, 1500, 3);
GO

-- Заполнение Discounts
INSERT INTO Discounts (partner_id, min_sales_amount, discount_percent, start_date, end_date) VALUES
(1, 100000, 5.0, '2024-01-01', '2024-12-31'),
(1, 500000, 10.0, '2024-01-01', '2024-12-31'),
(1, 1000000, 15.0, '2024-01-01', '2024-12-31'),
(2, 50000, 3.0, '2024-01-01', '2024-12-31'),
(2, 200000, 7.0, '2024-01-01', '2024-12-31'),
(3, 100000, 5.0, '2024-01-01', '2024-12-31'),
(4, 300000, 8.0, '2024-01-01', '2024-12-31');
GO

-- Заполнение Users
INSERT INTO Users (employee_id, username, password_hash, role) VALUES
(1, N'admin', N'$2a$10$admin123', N'Администратор'),
(2, N'manager', N'$2a$10$manager456', N'Менеджер'),
(3, N'analyst', N'$2a$10$analyst789', N'Аналитик'),
(4, N'master', N'$2a$10$master012', N'Мастер'),
(5, N'storekeeper', N'$2a$10$store345', N'Кладовщик');
GO

-- Заполнение MaterialDeliveries
INSERT INTO MaterialDeliveries (partner_id, material_id, delivery_date, quantity, unit_price, delivery_status, created_date, created_by) VALUES
(1, 1, '2024-01-15', 500, 145.00, N'доставлено', '2024-01-10', 2),
(1, 2, '2024-01-20', 200, 270.00, N'доставлено', '2024-01-15', 2),
(2, 3, '2024-02-01', 30, 1180.00, N'в пути', '2024-01-25', 2),
(2, 4, '2024-02-01', 25, 1080.00, N'в пути', '2024-01-25', 2),
(3, 5, '2024-02-05', 100, 830.00, N'обработка', '2024-01-28', 2),
(4, 6, '2024-02-10', 800, 75.00, N'обработка', '2024-02-01', 2),
(1, 1, '2024-02-15', 400, 148.00, N'запланировано', '2024-02-05', 2),
(2, 2, '2024-02-20', 150, 275.00, N'запланировано', '2024-02-10', 2);
GO

-- Заполнение Products (дополнительные записи)
INSERT INTO Products (name, type, size, color, description, cost_price, selling_price, material_id, quantity_in_stock, min_stock) VALUES
(N'Плитка мозаичная золотая 10x10', N'декоративная', N'10x10', N'золотой', N'Мозаичная плитка для декора', 750.00, 1250.00, 5, 600, 200),
(N'Плитка для кухни серая 20x20', N'стеновая', N'20x20', N'серый', N'Влагостойкая для кухни', 420.00, 720.00, 4, 1800, 400),
(N'Плитка терракотовая 30x30', N'напольная', N'30x30', N'терракотовый', N'Натуральный терракотовый цвет', 520.00, 880.00, 1, 1100, 300),
(N'Плитка под мрамор 40x40', N'напольная', N'40x40', N'белый', N'Имитация мрамора', 890.00, 1500.00, 2, 700, 200),
(N'Плитка для бассейна 15x15', N'специальная', N'15x15', N'голубой', N'Плитка для бассейнов', 680.00, 1150.00, 3, 900, 250);
GO

-- Заполнение Orders (дополнительные записи)
INSERT INTO Orders (partner_id, employee_id, order_date, delivery_date, total_amount, status, created_date) VALUES
(2, 3, '2024-02-10', '2024-02-28', 185000.00, N'новый', '2024-02-10'),
(3, 4, '2024-02-12', '2024-03-05', 220000.00, N'обработка', '2024-02-12'),
(4, 1, '2024-02-15', '2024-03-10', 310000.00, N'обработка', '2024-02-15'),
(1, 2, '2024-02-18', '2024-03-12', 275000.00, N'новый', '2024-02-18'),
(2, 3, '2024-02-20', '2024-03-15', 195000.00, N'обработка', '2024-02-20');
GO
IF NOT EXISTS (SELECT 1 FROM Products WHERE name = N'Плитка мозаичная золотая 10x10')
INSERT INTO Products (name, type, size, color, description, cost_price, selling_price, material_id, quantity_in_stock, min_stock) VALUES
(N'Плитка мозаичная золотая 10x10', N'декоративная', N'10x10', N'золотой', N'Мозаичная плитка для декора', 750.00, 1250.00, 5, 600, 200);

IF NOT EXISTS (SELECT 1 FROM Products WHERE name = N'Плитка для кухни серая 20x20')
INSERT INTO Products (name, type, size, color, description, cost_price, selling_price, material_id, quantity_in_stock, min_stock) VALUES
(N'Плитка для кухни серая 20x20', N'стеновая', N'20x20', N'серый', N'Влагостойкая для кухни', 420.00, 720.00, 4, 1800, 400);

IF NOT EXISTS (SELECT 1 FROM Products WHERE name = N'Плитка терракотовая 30x30')
INSERT INTO Products (name, type, size, color, description, cost_price, selling_price, material_id, quantity_in_stock, min_stock) VALUES
(N'Плитка терракотовая 30x30', N'напольная', N'30x30', N'терракотовый', N'Натуральный терракотовый цвет', 520.00, 880.00, 1, 1100, 300);

IF NOT EXISTS (SELECT 1 FROM Products WHERE name = N'Плитка под мрамор 40x40')
INSERT INTO Products (name, type, size, color, description, cost_price, selling_price, material_id, quantity_in_stock, min_stock) VALUES
(N'Плитка под мрамор 40x40', N'напольная', N'40x40', N'белый', N'Имитация мрамора', 890.00, 1500.00, 2, 700, 200);

IF NOT EXISTS (SELECT 1 FROM Products WHERE name = N'Плитка для бассейна 15x15')
INSERT INTO Products (name, type, size, color, description, cost_price, selling_price, material_id, quantity_in_stock, min_stock) VALUES
(N'Плитка для бассейна 15x15', N'специальная', N'15x15', N'голубой', N'Плитка для бассейнов', 680.00, 1150.00, 3, 900, 250);
GO

-- Заполнение Orders
INSERT INTO Orders (partner_id, employee_id, order_date, delivery_date, total_amount, status, created_date) VALUES
(1, 2, '2024-01-10', '2024-01-25', 350000.00, N'выполнен', '2024-01-10'),
(2, 2, '2024-01-15', '2024-02-05', 280000.00, N'в производстве', '2024-01-15'),
(3, 2, '2024-01-20', '2024-02-10', 150000.00, N'в производстве', '2024-01-20'),
(4, 2, '2024-02-01', '2024-02-20', 420000.00, N'новый', '2024-02-01'),
(1, 2, '2024-02-05', '2024-02-25', 380000.00, N'новый', '2024-02-05'),
(2, 3, '2024-02-10', '2024-02-28', 185000.00, N'новый', '2024-02-10'),
(3, 4, '2024-02-12', '2024-03-05', 220000.00, N'обработка', '2024-02-12'),
(4, 1, '2024-02-15', '2024-03-10', 310000.00, N'обработка', '2024-02-15'),
(1, 2, '2024-02-18', '2024-03-12', 275000.00, N'новый', '2024-02-18'),
(2, 3, '2024-02-20', '2024-03-15', 195000.00, N'обработка', '2024-02-20');
GO

-- Заполнение OrderItems
INSERT INTO OrderItems (order_id, product_id, quantity, unit_price, total_price) VALUES
(1, 1, 200, 750.00, 150000.00),
(1, 2, 150, 650.00, 97500.00),
(1, 5, 100, 1150.00, 115000.00),
(2, 3, 120, 890.00, 106800.00),
(2, 4, 100, 820.00, 82000.00),
(2, 5, 80, 1150.00, 92000.00),
(3, 2, 230, 650.00, 149500.00),
(4, 1, 300, 750.00, 225000.00),
(4, 3, 150, 890.00, 133500.00),
(4, 4, 75, 820.00, 61500.00),
(5, 1, 250, 750.00, 187500.00),
(5, 5, 150, 1150.00, 172500.00),
(6, 6, 80, 1250.00, 100000.00),
(6, 7, 120, 720.00, 86400.00),
(7, 8, 150, 880.00, 132000.00),
(7, 9, 50, 1500.00, 75000.00),
(8, 10, 200, 1150.00, 230000.00),
(8, 6, 70, 1250.00, 87500.00),
(9, 7, 180, 720.00, 129600.00),
(9, 8, 100, 880.00, 88000.00),
(10, 9, 60, 1500.00, 90000.00),
(10, 10, 90, 1150.00, 103500.00);
GO

-- Заполнение OrderItems (дополнительные записи)
INSERT INTO OrderItems (order_id, product_id, quantity, unit_price, total_price) VALUES
(6, 6, 80, 1250.00, 100000.00),
(6, 7, 120, 720.00, 86400.00),
(7, 8, 150, 880.00, 132000.00),
(7, 9, 50, 1500.00, 75000.00),
(8, 10, 200, 1150.00, 230000.00),
(8, 6, 70, 1250.00, 87500.00),
(9, 7, 180, 720.00, 129600.00),
(9, 8, 100, 880.00, 88000.00),
(10, 9, 60, 1500.00, 90000.00),
(10, 10, 90, 1150.00, 103500.00);
GO

-- Проверка количества записей в каждой таблице
SELECT 
    'Suppliers' as table_name, COUNT(*) as record_count FROM Suppliers
UNION ALL SELECT 'Partners', COUNT(*) FROM Partners
UNION ALL SELECT 'Employees', COUNT(*) FROM Employees
UNION ALL SELECT 'Materials', COUNT(*) FROM Materials
UNION ALL SELECT 'Discounts', COUNT(*) FROM Discounts
UNION ALL SELECT 'Users', COUNT(*) FROM Users
UNION ALL SELECT 'MaterialDeliveries', COUNT(*) FROM MaterialDeliveries
UNION ALL SELECT 'Products', COUNT(*) FROM Products
UNION ALL SELECT 'Orders', COUNT(*) FROM Orders
UNION ALL SELECT 'OrderItems', COUNT(*) FROM OrderItems;
GO

-- Проверка создания всех таблиц
SELECT name FROM sys.tables WHERE type = 'U' ORDER BY name;
GO

-- Проверка количества записей в каждой таблице
SELECT 
    'Suppliers' as table_name, COUNT(*) as record_count FROM Suppliers
UNION ALL SELECT 'Partners', COUNT(*) FROM Partners
UNION ALL SELECT 'Employees', COUNT(*) FROM Employees
UNION ALL SELECT 'Materials', COUNT(*) FROM Materials
UNION ALL SELECT 'Discounts', COUNT(*) FROM Discounts
UNION ALL SELECT 'Users', COUNT(*) FROM Users
UNION ALL SELECT 'MaterialDeliveries', COUNT(*) FROM MaterialDeliveries;
GO