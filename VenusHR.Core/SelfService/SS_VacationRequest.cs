using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace VenusHR.Core.SelfService
{
    public class SS_VacationRequest
    {

        public int ID { get; set; }
        public string? Code { get; set; }
        
        public int VacationTypeID { get; set; }
        public string? VacationType { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalBalance { get; set; }
        public int NoOfDays { get; set; }
        public string? ContactNo { get; set; }
        [JsonConverter(typeof(StringOrNumberConverter))]
        public string? AlternativeUser { get; set; }
        public string? Remarks { get; set; }
        public string? RegUser { get; set; }
        public DateTime? RegDate { get; set; }
        public int EmployeeID { get; set; }
        public int? RequestStautsTypeId { get; set; }


    }

    internal sealed class StringOrNumberConverter : JsonConverter<string?>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType switch
            {
                JsonTokenType.String => reader.GetString(),
                JsonTokenType.Number => reader.TryGetInt64(out var value) ? value.ToString() : reader.GetDouble().ToString(System.Globalization.CultureInfo.InvariantCulture),
                JsonTokenType.Null => null,
                _ => throw new JsonException($"Unexpected token {reader.TokenType} when parsing AlternativeUser.")
            };
        }

        public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
        {
            if (value is null)
                writer.WriteNullValue();
            else
                writer.WriteStringValue(value);
        }
    }
}
