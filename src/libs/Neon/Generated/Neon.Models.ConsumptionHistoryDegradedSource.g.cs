
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public enum ConsumptionHistoryDegradedSource
    {
        /// <summary>
        ///
        /// </summary>
        AiGateway,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConsumptionHistoryDegradedSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConsumptionHistoryDegradedSource value)
        {
            return value switch
            {
                ConsumptionHistoryDegradedSource.AiGateway => "ai_gateway",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConsumptionHistoryDegradedSource? ToEnum(string value)
        {
            return value switch
            {
                "ai_gateway" => ConsumptionHistoryDegradedSource.AiGateway,
                _ => null,
            };
        }
    }
}