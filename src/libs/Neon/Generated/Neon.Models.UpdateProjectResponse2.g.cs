
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateProjectResponse2
    {
        /// <summary>
        /// IDs of compute endpoints whose restarts could not be scheduled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed_restart_endpoint_ids")]
        public global::System.Collections.Generic.IList<string>? FailedRestartEndpointIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectResponse2" /> class.
        /// </summary>
        /// <param name="failedRestartEndpointIds">
        /// IDs of compute endpoints whose restarts could not be scheduled.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProjectResponse2(
            global::System.Collections.Generic.IList<string>? failedRestartEndpointIds)
        {
            this.FailedRestartEndpointIds = failedRestartEndpointIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectResponse2" /> class.
        /// </summary>
        public UpdateProjectResponse2()
        {
        }

    }
}