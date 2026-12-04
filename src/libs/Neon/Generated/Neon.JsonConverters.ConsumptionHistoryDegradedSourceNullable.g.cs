#nullable enable

namespace Neon.JsonConverters
{
    /// <inheritdoc />
    public sealed class ConsumptionHistoryDegradedSourceNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Neon.ConsumptionHistoryDegradedSource?>
    {
        /// <inheritdoc />
        public override global::Neon.ConsumptionHistoryDegradedSource? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Neon.ConsumptionHistoryDegradedSourceExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Neon.ConsumptionHistoryDegradedSource)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Neon.ConsumptionHistoryDegradedSource?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Neon.ConsumptionHistoryDegradedSource? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Neon.ConsumptionHistoryDegradedSourceExtensions.ToValueString(value.Value));
            }
        }
    }
}
