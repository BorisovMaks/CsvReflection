using System.Reflection;
using System.Text;

namespace CsvReflection
{
    /// <summary>
    /// Кастомный сериализатор
    /// </summary>
    public class CsvSerializer
    {
        private const char Delimeter = ',';

        public static string Serialize<T>(T obj)
        {
            if (obj == null)
            {
                return string.Empty;
            }

            var type = typeof(T);            
            var sb = new StringBuilder();
            var flags = BindingFlags.Public | BindingFlags.Instance;

            var fields = type.GetFields(flags);
            foreach ( var field in fields )
            {
                sb.Append(field.GetValue(obj));
                sb.Append(Delimeter);
            }

            var properties = type.GetProperties(flags);
            foreach (var property in properties)
            {
                sb.Append(property.GetValue(obj));
                sb.Append(Delimeter);
            }

            if (sb.Length > 0)
            {
                sb.Length--;
            }

            return sb.ToString();
        }

        public static T Deserialize<T>(string csv) where T : new()
        {
            var obj = new T();
            var type = typeof(T);
            var values = csv.Split(Delimeter);
            int index = 0;
            var flags = BindingFlags.Public | BindingFlags.Instance;

            var fields = type.GetFields(flags);
            foreach ( var field in fields )
            {
                if (index <  values.Length)
                {
                    var convertedValue = Convert.ChangeType(values[index], field.FieldType);
                    field.SetValue(obj, convertedValue);
                    index++;
                }
            }

            var properties = type.GetProperties(flags);
            foreach (var property in properties)
            {
                if (index < values.Length && property.CanWrite)
                {
                    var convertedValue = Convert.ChangeType(values[index], property.PropertyType);
                    property.SetValue(obj, convertedValue);
                    index++;
                }
            }

            return obj;
        }
    }
}
