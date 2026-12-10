
#nullable enable

namespace Neon
{
    /// <summary>
    /// Original OpenTelemetry log and resource attributes when available<br/>
    /// from the backend, preserving their keys and JSON types. Empty when<br/>
    /// no attributes are available.
    /// </summary>
    public sealed partial class ProjectBranchLogRecordAttributes
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}