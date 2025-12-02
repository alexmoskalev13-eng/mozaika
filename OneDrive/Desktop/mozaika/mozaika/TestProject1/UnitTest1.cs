using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Mozaika.Tests
{
    // ===================== МОДЕЛИ =====================
    public class Material
    {
        public string Type { get; set; } = "";
        public string Name { get; set; } = "";
        public string Unit { get; set; } = "";
        public decimal Cost { get; set; }
        public decimal StockQuantity { get; set; }
        public decimal MinQuantity { get; set; }
        public int SupplierId { get; set; }
    }

    public class User
    {
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "";
    }

    // ===================== СЕРВИСЫ =====================
    public class MaterialValidationService
    {
        public (bool isValid, string error) ValidateMaterial(Material material)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(material.Type))
                return (false, "Тип материала обязателен для заполнения");

            if (string.IsNullOrWhiteSpace(material.Name))
                return (false, "Наименование обязательно для заполнения");

            if (string.IsNullOrWhiteSpace(material.Unit))
                return (false, "Единица измерения обязательна для заполнения");

            // Проверка числовых значений
            if (material.Cost < 0)
                return (false, "Стоимость не может быть отрицательной");

            if (material.StockQuantity < 0)
                return (false, "Количество на складе не может быть отрицательным");

            if (material.MinQuantity < 0)
                return (false, "Минимальное количество не может быть отрицательным");

            // Проверка поставщика
            if (material.SupplierId <= 0)
                return (false, "Выберите поставщика");

            return (true, "");
        }
    }

    public class AuthenticationService
    {
        private readonly Dictionary<string, User> _users = new Dictionary<string, User>
        {
            { "admin", new User { Username = "admin", PasswordHash = "admin123", Role = "Администратор" } },
            { "stockkeeper", new User { Username = "stockkeeper", PasswordHash = "stock123", Role = "Кладовщик" } },
            { "manager", new User { Username = "manager", PasswordHash = "manager123", Role = "Менеджер" } }
        };

        public (User? user, string? error) Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return (null, "Введите логин и пароль");

            if (_users.TryGetValue(username, out var user) && user.PasswordHash == password)
                return (user, null);

            return (null, "Неверный логин или пароль");
        }
    }

    public class AuthorizationService
    {
        public bool CanEditMaterial(string role)
        {
            return role == "Администратор" || role == "Менеджер";
        }
    }

    // ===================== ЮНИТ-ТЕСТЫ (8 ТЕСТОВ) =====================
    [TestFixture]
    public class MaterialTests
    {
        private MaterialValidationService _validationService;

        [SetUp]
        public void Setup()
        {
            _validationService = new MaterialValidationService();
        }

        [Test]
        [NUnit.Framework.Description("ТЕСТ №1: Успешное добавление нового материала с корректными данными")]
        public void Test1_AddMaterial_ValidData_Success()
        {
            // Arrange
            var material = new Material
            {
                Type = "сырье",
                Name = "Песок кварцевый",
                Unit = "кг",
                Cost = 1000.00m,
                StockQuantity = 0,
                MinQuantity = 100,
                SupplierId = 1
            };

            // Act
            var (isValid, error) = _validationService.ValidateMaterial(material);

            // Assert
            Assert.That(isValid, Is.True, "Материал должен быть валидным");
            Assert.That(error, Is.Empty, "Не должно быть ошибок");
        }

        [Test]
        [NUnit.Framework.Description("ТЕСТ №2: Успешное редактирование существующего материала")]
        public void Test2_EditMaterial_ValidData_Success()
        {
            // Arrange
            var material = new Material
            {
                Type = "глазурь",
                Name = "Глазурь белая",
                Unit = "кг",
                Cost = 120.00m,
                StockQuantity = 800,
                MinQuantity = 1000,
                SupplierId = 1
            };

            // Act
            var (isValid, error) = _validationService.ValidateMaterial(material);

            // Assert
            Assert.That(isValid, Is.True, "Отредактированный материал должен быть валидным");
            Assert.That(error, Is.Empty, "Не должно быть ошибок при редактировании");
        }

        [Test]
        [NUnit.Framework.Description("ТЕСТ №3: Попытка добавления материала с отрицательной стоимостью")]
        public void Test3_AddMaterial_NegativeCost_Fails()
        {
            // Arrange
            var material = new Material
            {
                Type = "сырье",
                Name = "Невалидный материал",
                Unit = "кг",
                Cost = -1000.00m, // Отрицательная стоимость
                StockQuantity = 0,
                MinQuantity = 100,
                SupplierId = 1
            };

            // Act
            var (isValid, error) = _validationService.ValidateMaterial(material);

            // Assert
            Assert.That(isValid, Is.False, "Материал с отрицательной стоимостью не должен быть валидным");
            Assert.That(error, Does.Contain("Стоимость не может быть отрицательной"));
        }

        [Test]
        [NUnit.Framework.Description("ТЕСТ №4: Попытка добавления материала без поставщика")]
        public void Test4_AddMaterial_NoSupplier_Fails()
        {
            // Arrange
            var material = new Material
            {
                Type = "сырье",
                Name = "Материал без поставщика",
                Unit = "кг",
                Cost = 1000.00m,
                StockQuantity = 0,
                MinQuantity = 100,
                SupplierId = 0 // Нет поставщика
            };

            // Act
            var (isValid, error) = _validationService.ValidateMaterial(material);

            // Assert
            Assert.That(isValid, Is.False, "Материал без поставщика не должен быть валидным");
            Assert.That(error, Does.Contain("Выберите поставщика"));
        }
    }

    [TestFixture]
    public class AuthenticationTests
    {
        private AuthenticationService _authService;

        [SetUp]
        public void Setup()
        {
            _authService = new AuthenticationService();
        }

        [Test]
        [NUnit.Framework.Description("ТЕСТ №5: Успешная авторизация администратора")]
        public void Test5_Login_Admin_Success()
        {
            // Arrange
            string username = "admin";
            string password = "admin123";

            // Act
            var (user, error) = _authService.Authenticate(username, password);

            // Assert
            Assert.That(user, Is.Not.Null, "Пользователь должен быть найден");
            Assert.That(error, Is.Null, "Не должно быть ошибок");
            Assert.That(user!.Username, Is.EqualTo("admin"));
            Assert.That(user!.Role, Is.EqualTo("Администратор"));
        }

        [Test]
        [NUnit.Framework.Description("ТЕСТ №6: Ошибка авторизации при неверном пароле")]
        public void Test6_Login_WrongPassword_Fails()
        {
            // Arrange
            string username = "admin";
            string wrongPassword = "wrongpassword";

            // Act
            var (user, error) = _authService.Authenticate(username, wrongPassword);

            // Assert
            Assert.That(user, Is.Null, "Пользователь не должен быть найден");
            Assert.That(error, Is.Not.Null, "Должна быть ошибка");
            Assert.That(error, Is.EqualTo("Неверный логин или пароль"));
        }

        [Test]
        [NUnit.Framework.Description("ТЕСТ №7: Ошибка авторизации с несуществующим логином")]
        public void Test7_Login_NonExistentUser_Fails()
        {
            // Arrange
            string username = "nonexistentuser";
            string password = "anypassword";

            // Act
            var (user, error) = _authService.Authenticate(username, password);

            // Assert
            Assert.That(user, Is.Null, "Пользователь не должен быть найден");
            Assert.That(error, Is.Not.Null, "Должна быть ошибка");
            Assert.That(error, Is.EqualTo("Неверный логин или пароль"));
        }
    }

    [TestFixture]
    public class AuthorizationTests
    {
        private AuthorizationService _authzService;

        [SetUp]
        public void Setup()
        {
            _authzService = new AuthorizationService();
        }

        [Test]
        [NUnit.Framework.Description("ТЕСТ №8: Проверка прав доступа для роли 'Кладовщик'")]
        public void Test8_Authorization_Stockkeeper_CannotEdit()
        {
            // Arrange
            string stockkeeperRole = "Кладовщик";
            string adminRole = "Администратор";
            string managerRole = "Менеджер";

            // Act
            bool canEditAsStockkeeper = _authzService.CanEditMaterial(stockkeeperRole);
            bool canEditAsAdmin = _authzService.CanEditMaterial(adminRole);
            bool canEditAsManager = _authzService.CanEditMaterial(managerRole);

            // Assert
            Assert.That(canEditAsStockkeeper, Is.False, "Кладовщик не должен иметь права на редактирование");
            Assert.That(canEditAsAdmin, Is.True, "Администратор должен иметь права на редактирование");
            Assert.That(canEditAsManager, Is.True, "Менеджер должен иметь права на редактирование");
        }
    }
}