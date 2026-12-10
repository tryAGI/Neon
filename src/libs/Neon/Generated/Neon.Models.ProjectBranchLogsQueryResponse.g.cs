
#nullable enable

namespace Neon
{
    /// <summary>
    /// A response contains at most 2,000 records. Each read used to construct<br/>
    /// a page has a 10 MiB encoded-response limit and a 1 MiB aggregate limit<br/>
    /// on serialized original attributes, including records fetched to determine<br/>
    /// the page boundary and cursor.<br/>
    /// Every page request, including a request with `cursor`, starts by reading<br/>
    /// records for that page. If this first read exceeds a budget, the request<br/>
    /// returns HTTP 400 with `response_too_large`. If that read fits but a later<br/>
    /// read to complete its timestamp group exceeds a budget, the request<br/>
    /// returns HTTP 200 with the fitting records, `is_truncated=true`, and no<br/>
    /// `next_cursor`. A group with more than 2,000 records, or one cut short by<br/>
    /// a scan limit, can also produce this terminal truncated response. Without<br/>
    /// a cursor, the same sequence cannot resume the remaining group or later<br/>
    /// records in the requested window.<br/>
    /// A record whose original attributes exceed 1 MiB cannot be returned. Such<br/>
    /// a record is not skipped, and valid attributes are not omitted or trimmed<br/>
    /// to make it fit. Smaller page limits can reduce aggregate overflow, but<br/>
    /// cannot make one oversized record or a whole over-budget timestamp group<br/>
    /// fit. Smaller time windows cannot split identical timestamps. More<br/>
    /// selective filters can help only when records have distinguishing fields.
    /// </summary>
    public sealed partial class ProjectBranchLogsQueryResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Neon.ProjectBranchLogRecord> Logs { get; set; }

        /// <summary>
        /// Pagination cursor to pass as `cursor` on the next request when safe<br/>
        /// continuation is possible. It can be absent even when `is_truncated`<br/>
        /// is true, including when a timestamp group exceeds a read budget.<br/>
        /// Without a cursor, that query cannot resume the remaining group.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// True when more records may remain; a continuation request can be<br/>
        /// empty. This does not guarantee resumability: `next_cursor` can be<br/>
        /// absent when a timestamp group cannot fit within a read budget.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_truncated")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsTruncated { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectBranchLogsQueryResponse" /> class.
        /// </summary>
        /// <param name="logs"></param>
        /// <param name="isTruncated">
        /// True when more records may remain; a continuation request can be<br/>
        /// empty. This does not guarantee resumability: `next_cursor` can be<br/>
        /// absent when a timestamp group cannot fit within a read budget.
        /// </param>
        /// <param name="nextCursor">
        /// Pagination cursor to pass as `cursor` on the next request when safe<br/>
        /// continuation is possible. It can be absent even when `is_truncated`<br/>
        /// is true, including when a timestamp group exceeds a read budget.<br/>
        /// Without a cursor, that query cannot resume the remaining group.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectBranchLogsQueryResponse(
            global::System.Collections.Generic.IList<global::Neon.ProjectBranchLogRecord> logs,
            bool isTruncated,
            string? nextCursor)
        {
            this.Logs = logs ?? throw new global::System.ArgumentNullException(nameof(logs));
            this.NextCursor = nextCursor;
            this.IsTruncated = isTruncated;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectBranchLogsQueryResponse" /> class.
        /// </summary>
        public ProjectBranchLogsQueryResponse()
        {
        }

    }
}