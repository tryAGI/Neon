
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OrgApiKeyCreateRequestVariant2
    {
        /// <summary>
        /// If set, the API key can access only this project. A project-scoped key doesn't inherit<br/>
        /// its creator's organization admin permissions. It can't change the project's IP allowlist<br/>
        /// or control access over the public internet or a VPC.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public string? ProjectId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrgApiKeyCreateRequestVariant2" /> class.
        /// </summary>
        /// <param name="projectId">
        /// If set, the API key can access only this project. A project-scoped key doesn't inherit<br/>
        /// its creator's organization admin permissions. It can't change the project's IP allowlist<br/>
        /// or control access over the public internet or a VPC.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrgApiKeyCreateRequestVariant2(
            string? projectId)
        {
            this.ProjectId = projectId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrgApiKeyCreateRequestVariant2" /> class.
        /// </summary>
        public OrgApiKeyCreateRequestVariant2()
        {
        }

    }
}