using System.Text;
using System.Text.Json;

namespace CsvReflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int iterations = 100_000;
            var tester = new PerformanceTester(iterations);
            var testObj = F.Get();
            var options = new JsonSerializerOptions 
            { 
                IncludeFields = true
            };

            Console.WriteLine($"Запуск тестов. Итераций: {iterations}\n");
            Console.WriteLine($".NET: {Environment.Version}");
            Console.WriteLine($"OS:   {Environment.OSVersion}\n");

            string myCsvResult = "";
            long mySerializationTime = tester.MeasureTime(() =>
            {
                myCsvResult = CsvSerializer.Serialize(testObj);
            });

            long myDeserializationTime = tester.MeasureTime(() =>
            {
                var obj = CsvSerializer.Deserialize<F>(myCsvResult);
            });

            Console.WriteLine("Мой рефлекшен [CsvSerializer]");
            Console.WriteLine($"Результат строки: {myCsvResult}");
            Console.WriteLine($"Время: {mySerializationTime} мс");

            double consolePrintTime = tester.MeasureSingleRun(() =>
            {
                Console.WriteLine(myCsvResult);
            });
            Console.WriteLine($"Время на вывод текста в консоль (1 раз): {consolePrintTime} мс\n");

            string jsonResult = "";
            long jsonSerializationTime = tester.MeasureTime(() =>
            {
                jsonResult = JsonSerializer.Serialize(testObj, options);
            });

            long jsonDeserializationTime = tester.MeasureTime(() =>
            {
                var obj = JsonSerializer.Deserialize<F>(jsonResult, options);
            });

            Console.WriteLine("Стандартный механизм [System.Text.Json]");
            Console.WriteLine($"Результат строки: {jsonResult}");
            Console.WriteLine($"Время: {jsonSerializationTime} мс\n");

            PrintFinalResult(iterations, mySerializationTime, myDeserializationTime, jsonSerializationTime, jsonDeserializationTime);
        }

        static void PrintFinalResult(
            int iteration,
            long mySerialization,
            long myDeserialization,
            long stdSerialization,
            long stdDeserialization)
        {
            Console.WriteLine("---------------------------\n");
            var sb = new StringBuilder();
            sb.AppendLine("Сериализуемый класс: class F { int i1, i2, i3, i4, i5;}");
            sb.AppendLine("код сериализации-десериализации: реализован через Reflection и StringBuilder");
            sb.AppendLine($"количество замеров: {iteration} итерациий");
            sb.AppendLine(" мой рефлекшн:");
            sb.AppendLine($"Время на сериализацию = {mySerialization} мс");
            sb.AppendLine($"Время на десериализацию = {myDeserialization} мс");
            sb.AppendLine(" стандартный механизм (System.Text.Json):");
            sb.AppendLine($"Время на сериализацию = {stdSerialization} мс");
            sb.AppendLine($"Время на десериализацию = {stdDeserialization} мс");

            Console.WriteLine(sb.ToString());
        }
    }
}
