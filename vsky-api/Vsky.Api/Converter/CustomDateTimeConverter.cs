using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Vsky.Api.Converter
{
    public class CustomDateTimeConverter : JsonConverter<DateTime>
    {
        private const string InputFormat = "MM/dd/yyyy";
        private const string OutputFormat = "MM/dd/yyyy HH:mm:ss";

        private static readonly string[] ExtraFormats =
        {
            "MM-dd-yyyy",
            "MM-dd-yyyy HH:mm:ss",
            "MM/dd/yyyy HH:mm:ss"
        };

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var dateString = reader.GetString();

            // First try original expected format
            if (DateTime.TryParseExact(
                dateString,
                InputFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
            {
                return date;
            }

            // Try additional new supported formats
            if (DateTime.TryParseExact(
                dateString,
                ExtraFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
            {
                return date;
            }

            // fallback → parse any possible format
            return DateTime.Parse(dateString);
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(OutputFormat));
        }
    }
}
