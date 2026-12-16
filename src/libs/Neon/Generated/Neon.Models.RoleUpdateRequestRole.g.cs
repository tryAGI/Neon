
#nullable enable

namespace Neon
{
    /// <summary>
    /// Properties of the role to update. Omitted attributes and membership_roles<br/>
    /// remain unchanged. Attributes can only be set without neon_superuser membership;<br/>
    /// send membership_roles: [] to remove that membership in the same request.
    /// </summary>
    public sealed partial class RoleUpdateRequestRole
    {
        /// <summary>
        /// Use oidc for token authentication or password for a new password.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Neon.JsonConverters.RoleUpdateRequestRoleTypeJsonConverter))]
        public global::Neon.RoleUpdateRequestRoleType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleUpdateRequestRole" /> class.
        /// </summary>
        /// <param name="type">
        /// Use oidc for token authentication or password for a new password.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RoleUpdateRequestRole(
            global::Neon.RoleUpdateRequestRoleType? type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleUpdateRequestRole" /> class.
        /// </summary>
        public RoleUpdateRequestRole()
        {
        }

    }
}