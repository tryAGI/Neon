
#nullable enable

namespace Neon
{
    /// <summary>
    /// Machine-readable reason shared by the query and field-values endpoints.<br/>
    /// `invalid_cursor`, `invalid_logql`, `conflicting_filters`, and<br/>
    /// `response_too_large` apply only to the query endpoint.<br/>
    /// - `time_range_too_large`: the requested window spans more than seven days.<br/>
    /// - `invalid_time_range`: `end_time` is not after `start_time`.<br/>
    /// - `conflicting_time_range`: both `since` and `start_time` were supplied.<br/>
    /// - `invalid_cursor`: the supplied `cursor` is malformed, expired, or was issued for a<br/>
    ///   different query.<br/>
    /// - `unknown_field`: the requested `field_name` is not one of the fields the log fields<br/>
    ///   endpoint reports for this branch.<br/>
    /// - `invalid_logql`: the effective log query is malformed, uses an unsupported<br/>
    ///   construct, or exceeds 16,384 bytes after structured filters are compiled,<br/>
    ///   values are quoted, and source exclusions are applied. The size limit applies<br/>
    ///   to both raw `logql` and structured requests, including `body_contains`.<br/>
    /// - `conflicting_filters`: `logql` was supplied alongside one or more structured<br/>
    ///   filters. Use one or the other.<br/>
    /// - `response_too_large`: the first read used to construct the requested page<br/>
    ///   exceeds a read budget. This applies to every page request, including a<br/>
    ///   request with `cursor`. See the query response limits below.
    /// </summary>
    public enum ProjectBranchLogsInvalidQueryReason
    {
        /// <summary>
        /// `logql` was supplied alongside one or more structured
        /// </summary>
        ConflictingFilters,
        /// <summary>
        /// both `since` and `start_time` were supplied.
        /// </summary>
        ConflictingTimeRange,
        /// <summary>
        /// the supplied `cursor` is malformed, expired, or was issued for a
        /// </summary>
        InvalidCursor,
        /// <summary>
        /// the effective log query is malformed, uses an unsupported
        /// </summary>
        InvalidLogql,
        /// <summary>
        /// `end_time` is not after `start_time`.
        /// </summary>
        InvalidTimeRange,
        /// <summary>
        /// the first read used to construct the requested page
        /// </summary>
        ResponseTooLarge,
        /// <summary>
        /// the requested window spans more than seven days.
        /// </summary>
        TimeRangeTooLarge,
        /// <summary>
        /// the requested `field_name` is not one of the fields the log fields
        /// </summary>
        UnknownField,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectBranchLogsInvalidQueryReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectBranchLogsInvalidQueryReason value)
        {
            return value switch
            {
                ProjectBranchLogsInvalidQueryReason.ConflictingFilters => "conflicting_filters",
                ProjectBranchLogsInvalidQueryReason.ConflictingTimeRange => "conflicting_time_range",
                ProjectBranchLogsInvalidQueryReason.InvalidCursor => "invalid_cursor",
                ProjectBranchLogsInvalidQueryReason.InvalidLogql => "invalid_logql",
                ProjectBranchLogsInvalidQueryReason.InvalidTimeRange => "invalid_time_range",
                ProjectBranchLogsInvalidQueryReason.ResponseTooLarge => "response_too_large",
                ProjectBranchLogsInvalidQueryReason.TimeRangeTooLarge => "time_range_too_large",
                ProjectBranchLogsInvalidQueryReason.UnknownField => "unknown_field",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectBranchLogsInvalidQueryReason? ToEnum(string value)
        {
            return value switch
            {
                "conflicting_filters" => ProjectBranchLogsInvalidQueryReason.ConflictingFilters,
                "conflicting_time_range" => ProjectBranchLogsInvalidQueryReason.ConflictingTimeRange,
                "invalid_cursor" => ProjectBranchLogsInvalidQueryReason.InvalidCursor,
                "invalid_logql" => ProjectBranchLogsInvalidQueryReason.InvalidLogql,
                "invalid_time_range" => ProjectBranchLogsInvalidQueryReason.InvalidTimeRange,
                "response_too_large" => ProjectBranchLogsInvalidQueryReason.ResponseTooLarge,
                "time_range_too_large" => ProjectBranchLogsInvalidQueryReason.TimeRangeTooLarge,
                "unknown_field" => ProjectBranchLogsInvalidQueryReason.UnknownField,
                _ => null,
            };
        }
    }
}