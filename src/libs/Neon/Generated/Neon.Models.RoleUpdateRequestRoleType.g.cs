
#nullable enable

namespace Neon
{
    /// <summary>
    /// Use oidc for token authentication or password for a new password.
    /// </summary>
    public enum RoleUpdateRequestRoleType
    {
        /// <summary>
        ///
        /// </summary>
        Oidc,
        /// <summary>
        ///
        /// </summary>
        Password,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RoleUpdateRequestRoleTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RoleUpdateRequestRoleType value)
        {
            return value switch
            {
                RoleUpdateRequestRoleType.Oidc => "oidc",
                RoleUpdateRequestRoleType.Password => "password",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RoleUpdateRequestRoleType? ToEnum(string value)
        {
            return value switch
            {
                "oidc" => RoleUpdateRequestRoleType.Oidc,
                "password" => RoleUpdateRequestRoleType.Password,
                _ => null,
            };
        }
    }
}