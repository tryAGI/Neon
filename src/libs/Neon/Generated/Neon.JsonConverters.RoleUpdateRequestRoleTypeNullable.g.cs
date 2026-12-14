#nullable enable

namespace Neon.JsonConverters
{
    /// <inheritdoc />
    public sealed class RoleUpdateRequestRoleTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Neon.RoleUpdateRequestRoleType?>
    {
        /// <inheritdoc />
        public override global::Neon.RoleUpdateRequestRoleType? Read(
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
                        return global::Neon.RoleUpdateRequestRoleTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Neon.RoleUpdateRequestRoleType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Neon.RoleUpdateRequestRoleType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Neon.RoleUpdateRequestRoleType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Neon.RoleUpdateRequestRoleTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
