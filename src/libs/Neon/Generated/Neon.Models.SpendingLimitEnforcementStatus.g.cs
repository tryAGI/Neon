
#nullable enable

namespace Neon
{
    /// <summary>
    /// off means suspension is disabled and no recovery acknowledgement is pending; pending means evaluation or target acknowledgement is outstanding, including recovery; applied means every known target acknowledged the current enabled decision. It does not confirm that every workload finished stopping.
    /// </summary>
    public enum SpendingLimitEnforcementStatus
    {
        /// <summary>
        ///
        /// </summary>
        Applied,
        /// <summary>
        ///
        /// </summary>
        Off,
        /// <summary>
        ///
        /// </summary>
        Pending,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SpendingLimitEnforcementStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpendingLimitEnforcementStatus value)
        {
            return value switch
            {
                SpendingLimitEnforcementStatus.Applied => "applied",
                SpendingLimitEnforcementStatus.Off => "off",
                SpendingLimitEnforcementStatus.Pending => "pending",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpendingLimitEnforcementStatus? ToEnum(string value)
        {
            return value switch
            {
                "applied" => SpendingLimitEnforcementStatus.Applied,
                "off" => SpendingLimitEnforcementStatus.Off,
                "pending" => SpendingLimitEnforcementStatus.Pending,
                _ => null,
            };
        }
    }
}