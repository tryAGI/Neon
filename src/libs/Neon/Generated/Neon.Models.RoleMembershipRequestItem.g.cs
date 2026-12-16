
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public enum RoleMembershipRequestItem
    {
        /// <summary>
        ///
        /// </summary>
        NeonSuperuser,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RoleMembershipRequestItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RoleMembershipRequestItem value)
        {
            return value switch
            {
                RoleMembershipRequestItem.NeonSuperuser => "neon_superuser",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RoleMembershipRequestItem? ToEnum(string value)
        {
            return value switch
            {
                "neon_superuser" => RoleMembershipRequestItem.NeonSuperuser,
                _ => null,
            };
        }
    }
}