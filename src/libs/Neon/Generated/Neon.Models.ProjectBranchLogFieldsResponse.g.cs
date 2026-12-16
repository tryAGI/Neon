
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProjectBranchLogFieldsResponse
    {
        /// <summary>
        /// The low-cardinality stream-label names currently returned for value<br/>
        /// discovery include `service_name`, `severity_text`, `scope_name`, and<br/>
        /// `entity_type`. Read this array to discover names available for value<br/>
        /// lookup; it does not enumerate every stored log attribute.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Fields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectBranchLogFieldsResponse" /> class.
        /// </summary>
        /// <param name="fields">
        /// The low-cardinality stream-label names currently returned for value<br/>
        /// discovery include `service_name`, `severity_text`, `scope_name`, and<br/>
        /// `entity_type`. Read this array to discover names available for value<br/>
        /// lookup; it does not enumerate every stored log attribute.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectBranchLogFieldsResponse(
            global::System.Collections.Generic.IList<string> fields)
        {
            this.Fields = fields ?? throw new global::System.ArgumentNullException(nameof(fields));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectBranchLogFieldsResponse" /> class.
        /// </summary>
        public ProjectBranchLogFieldsResponse()
        {
        }

    }
}