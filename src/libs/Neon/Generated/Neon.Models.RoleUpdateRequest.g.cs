
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RoleUpdateRequest
    {
        /// <summary>
        /// Properties of the role to update. Omitted attributes and membership_roles<br/>
        /// remain unchanged. Attributes can only be set without neon_superuser membership;<br/>
        /// send membership_roles: [] to remove that membership in the same request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Neon.RoleUpdateRequestRole Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleUpdateRequest" /> class.
        /// </summary>
        /// <param name="role">
        /// Properties of the role to update. Omitted attributes and membership_roles<br/>
        /// remain unchanged. Attributes can only be set without neon_superuser membership;<br/>
        /// send membership_roles: [] to remove that membership in the same request.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RoleUpdateRequest(
            global::Neon.RoleUpdateRequestRole role)
        {
            this.Role = role ?? throw new global::System.ArgumentNullException(nameof(role));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleUpdateRequest" /> class.
        /// </summary>
        public RoleUpdateRequest()
        {
        }

    }
}