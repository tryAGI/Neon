
#nullable enable

namespace Neon
{
    /// <summary>
    /// off means suspension is disabled; pending awaits usable current-invoice usage. active means usage is below 80% of the limit, or a previous block can safely be released without fresh usage. approaching means usage is at least 80% and below the limit. reached means the observed limit was reached or an unexpired block is retained. Unavailable is a UI condition for failed or incomplete status reads, not a wire value. See the spending-limit runbook for recovery and state transitions.
    /// </summary>
    public enum SpendingLimitStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Approaching,
        /// <summary>
        ///
        /// </summary>
        Off,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Reached,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SpendingLimitStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpendingLimitStatus value)
        {
            return value switch
            {
                SpendingLimitStatus.Active => "active",
                SpendingLimitStatus.Approaching => "approaching",
                SpendingLimitStatus.Off => "off",
                SpendingLimitStatus.Pending => "pending",
                SpendingLimitStatus.Reached => "reached",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpendingLimitStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => SpendingLimitStatus.Active,
                "approaching" => SpendingLimitStatus.Approaching,
                "off" => SpendingLimitStatus.Off,
                "pending" => SpendingLimitStatus.Pending,
                "reached" => SpendingLimitStatus.Reached,
                _ => null,
            };
        }
    }
}