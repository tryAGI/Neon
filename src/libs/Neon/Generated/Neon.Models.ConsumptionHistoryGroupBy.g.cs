
#nullable enable

namespace Neon
{
    /// <summary>
    /// Dimension to split AI Gateway metrics by. `model` returns one value per model.<br/>
    /// Only available to organizations that have it enabled.
    /// </summary>
    public enum ConsumptionHistoryGroupBy
    {
        /// <summary>
        ///
        /// </summary>
        Model,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConsumptionHistoryGroupByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConsumptionHistoryGroupBy value)
        {
            return value switch
            {
                ConsumptionHistoryGroupBy.Model => "model",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConsumptionHistoryGroupBy? ToEnum(string value)
        {
            return value switch
            {
                "model" => ConsumptionHistoryGroupBy.Model,
                _ => null,
            };
        }
    }
}