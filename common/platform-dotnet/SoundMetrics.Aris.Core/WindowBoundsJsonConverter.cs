using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SoundMetrics.Aris.Core;

public sealed class WindowBoundsJsonConverter : JsonConverter<WindowBounds>
{
    public override WindowBounds Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException("Expected StartObject token.");
        }

        Distance windowStart = Distance.Zero, windowEnd = Distance.Zero;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                return new WindowBounds(windowStart, windowEnd);
            }

            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                string? propertyName = reader.GetString();

                reader.Read();

                if (string.Equals(propertyName, nameof(WindowBounds.WindowStart), StringComparison.OrdinalIgnoreCase))
                {
                    windowStart = JsonSerializer.Deserialize<Distance>(ref reader, options);
                }
                else if (string.Equals(propertyName, nameof(WindowBounds.WindowEnd), StringComparison.OrdinalIgnoreCase))
                {
                    windowEnd = JsonSerializer.Deserialize<Distance>(ref reader, options);
                }
                else
                {
                    reader.Skip();
                }
            }
        }

        throw new JsonException("Unexpected end of JSON object.");
    }

    public override void Write(Utf8JsonWriter writer, WindowBounds value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        string windowStartName = options.PropertyNamingPolicy?.ConvertName(nameof(value.WindowStart)) ?? nameof(value.WindowStart);
        string windowEndName = options.PropertyNamingPolicy?.ConvertName(nameof(value.WindowEnd)) ?? nameof(value.WindowEnd);

        writer.WritePropertyName(windowStartName);
        JsonSerializer.Serialize(writer, value.WindowStart, options);

        writer.WritePropertyName(windowEndName);
        JsonSerializer.Serialize(writer, value.WindowEnd, options);

        writer.WriteEndObject();
    }
}
