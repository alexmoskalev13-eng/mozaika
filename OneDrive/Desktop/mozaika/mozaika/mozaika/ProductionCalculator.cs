using System;

namespace mozaika
{
    public static class ProductionCalculator
    {
        /// <summary>
        /// Расчет количества продукции, получаемой при использовании указанного количества сырья
        /// Модуль 4: Метод для интеграции
        /// </summary>
        /// <param name="productTypeId">Идентификатор типа продукции</param>
        /// <param name="materialTypeId">Идентификатор типа материала</param>
        /// <param name="rawMaterialAmount">Количество используемого сырья</param>
        /// <param name="productParam1">Параметр продукции 1 (вещественное, положительное)</param>
        /// <param name="productParam2">Параметр продукции 2 (вещественное, положительное)</param>
        /// <param name="productTypeCoefficient">Коэффициент типа продукции</param>
        /// <param name="materialLossPercent">Процент потери сырья</param>
        /// <returns>Количество получаемой продукции или -1 при ошибке</returns>
        public static int CalculateProductQuantity(
            int productTypeId,
            int materialTypeId,
            int rawMaterialAmount,
            double productParam1,
            double productParam2,
            double productTypeCoefficient,
            double materialLossPercent)
        {
            // Проверка входных параметров
            if (productTypeId <= 0 || materialTypeId <= 0 || rawMaterialAmount <= 0)
                return -1;

            if (productParam1 <= 0 || productParam2 <= 0 || productTypeCoefficient <= 0 || materialLossPercent < 0)
                return -1;

            if (materialLossPercent >= 100)
                return -1;

            try
            {
                // Расчет необходимого количества сырья на одну единицу продукции
                double materialPerUnit = productParam1 * productParam2 * productTypeCoefficient;

                if (materialPerUnit <= 0)
                    return -1;

                // Учет потерь сырья
                double lossFactor = 1.0 + (materialLossPercent / 100.0);
                double effectiveMaterialPerUnit = materialPerUnit * lossFactor;

                // Расчет количества продукции
                double productQuantity = rawMaterialAmount / effectiveMaterialPerUnit;

                // Округление до целого числа в меньшую сторону (нельзя произвести дробную продукцию)
                return (int)Math.Floor(productQuantity);
            }
            catch (Exception)
            {
                return -1;
            }
        }

        /// <summary>
        /// Пример использования метода для тестирования
        /// </summary>
        public static void TestCalculation()
        {
            // Тестовые данные
            int productTypeId = 1;
            int materialTypeId = 1;
            int rawMaterialAmount = 1000;
            double param1 = 2.5;
            double param2 = 1.8;
            double productCoefficient = 0.8;
            double lossPercent = 5.0;

            int result = CalculateProductQuantity(
                productTypeId, materialTypeId, rawMaterialAmount,
                param1, param2, productCoefficient, lossPercent);

            if (result == -1)
            {
                Console.WriteLine("Ошибка расчета");
            }
            else
            {
                Console.WriteLine($"Количество продукции: {result} единиц");
            }
        }
    }
}