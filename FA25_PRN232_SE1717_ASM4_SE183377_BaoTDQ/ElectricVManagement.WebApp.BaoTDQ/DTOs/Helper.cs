using System.Text.Json;
using System.Text.Json.Serialization;

namespace ElectricVManagement.WebApp.BaoTDQ.DTOs
{
    public class Helper
    {
        public class DateOnlyJsonConverter : JsonConverter<DateOnly>
        {
            private const string DateFormat = "yyyy-MM-dd";

            public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                var value = reader.GetString();
                return DateOnly.ParseExact(value!, DateFormat);
            }

            public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
            {
                writer.WriteStringValue(value.ToString(DateFormat));
            }
        }

        public class NullableDateOnlyJsonConverter : JsonConverter<DateOnly?>
        {
            private const string DateFormat = "yyyy-MM-dd";

            public override DateOnly? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                var value = reader.GetString();
                if (string.IsNullOrEmpty(value))
                    return null;

                return DateOnly.ParseExact(value, DateFormat);
            }

            public override void Write(Utf8JsonWriter writer, DateOnly? value, JsonSerializerOptions options)
            {
                if (value.HasValue)
                    writer.WriteStringValue(value.Value.ToString(DateFormat));
                else
                    writer.WriteNullValue();
            }
        }
    }
}
