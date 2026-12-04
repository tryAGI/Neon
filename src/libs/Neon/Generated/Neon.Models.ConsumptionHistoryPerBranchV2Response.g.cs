
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConsumptionHistoryPerBranchV2Response
    {
        /// <summary>
        /// Per-branch consumption history records returned for the requested time range.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("branches")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryPerBranchV2> Branches { get; set; }

        /// <summary>
        /// Sources whose data is missing from this response because their read failed or their<br/>
        /// feature flag could not be evaluated. Only `ai_gateway` is reported today; failures of<br/>
        /// other sources are not listed here. When a source is listed, the absence of its metrics<br/>
        /// means the read failed, not that there was no usage, so retry the request before treating<br/>
        /// the usage as zero.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("degraded_sources")]
        public global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryDegradedSource>? DegradedSources { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConsumptionHistoryPerBranchV2Response" /> class.
        /// </summary>
        /// <param name="branches">
        /// Per-branch consumption history records returned for the requested time range.
        /// </param>
        /// <param name="degradedSources">
        /// Sources whose data is missing from this response because their read failed or their<br/>
        /// feature flag could not be evaluated. Only `ai_gateway` is reported today; failures of<br/>
        /// other sources are not listed here. When a source is listed, the absence of its metrics<br/>
        /// means the read failed, not that there was no usage, so retry the request before treating<br/>
        /// the usage as zero.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConsumptionHistoryPerBranchV2Response(
            global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryPerBranchV2> branches,
            global::System.Collections.Generic.IList<global::Neon.ConsumptionHistoryDegradedSource>? degradedSources)
        {
            this.Branches = branches ?? throw new global::System.ArgumentNullException(nameof(branches));
            this.DegradedSources = degradedSources;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConsumptionHistoryPerBranchV2Response" /> class.
        /// </summary>
        public ConsumptionHistoryPerBranchV2Response()
        {
        }

    }
}