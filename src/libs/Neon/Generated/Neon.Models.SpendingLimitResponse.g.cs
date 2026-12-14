
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SpendingLimitResponse
    {
        /// <summary>
        /// Monthly spending notification threshold in cents. `null` indicates<br/>
        /// that no threshold is currently configured.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spending_limit_cents")]
        public long? SpendingLimitCents { get; set; }

        /// <summary>
        /// Whether service suspension is enabled for the organization's spending limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spending_limit_enabled")]
        public bool? SpendingLimitEnabled { get; set; }

        /// <summary>
        /// Latest observed cost of the current open invoice; null when unavailable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_usage_cents")]
        public long? CurrentUsageCents { get; set; }

        /// <summary>
        /// When the current invoice cost was last successfully observed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage_observed_at")]
        public global::System.DateTime? UsageObservedAt { get; set; }

        /// <summary>
        /// The current invoice's consumption-period identifier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invoice_period_id")]
        public string? InvoicePeriodId { get; set; }

        /// <summary>
        /// off means suspension is disabled; pending awaits usable current-invoice usage. active means usage is below 80% of the limit, or a previous block can safely be released without fresh usage. approaching means usage is at least 80% and below the limit. reached means the observed limit was reached or an unexpired block is retained. Unavailable is a UI condition for failed or incomplete status reads, not a wire value. See the spending-limit runbook for recovery and state transitions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Neon.JsonConverters.SpendingLimitStatusJsonConverter))]
        public global::Neon.SpendingLimitStatus? Status { get; set; }

        /// <summary>
        /// off means suspension is disabled and no recovery acknowledgement is pending; pending means evaluation or target acknowledgement is outstanding, including recovery; applied means every known target acknowledged the current enabled decision. It does not confirm that every workload finished stopping.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforcement_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Neon.JsonConverters.SpendingLimitEnforcementStatusJsonConverter))]
        public global::Neon.SpendingLimitEnforcementStatus? EnforcementStatus { get; set; }

        /// <summary>
        /// Next UTC calendar-month boundary, when Console evaluates and explicitly clears or replaces the restriction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("period_ends_at")]
        public global::System.DateTime? PeriodEndsAt { get; set; }

        /// <summary>
        /// Expected usage detection delay, currently 1-2 hours.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monitoring_delay")]
        public string? MonitoringDelay { get; set; }

        /// <summary>
        /// Explains when observed usage already reaches the proposed enforced limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warning")]
        public string? Warning { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpendingLimitResponse" /> class.
        /// </summary>
        /// <param name="spendingLimitCents">
        /// Monthly spending notification threshold in cents. `null` indicates<br/>
        /// that no threshold is currently configured.
        /// </param>
        /// <param name="spendingLimitEnabled">
        /// Whether service suspension is enabled for the organization's spending limit.
        /// </param>
        /// <param name="currentUsageCents">
        /// Latest observed cost of the current open invoice; null when unavailable.
        /// </param>
        /// <param name="usageObservedAt">
        /// When the current invoice cost was last successfully observed.
        /// </param>
        /// <param name="invoicePeriodId">
        /// The current invoice's consumption-period identifier.
        /// </param>
        /// <param name="status">
        /// off means suspension is disabled; pending awaits usable current-invoice usage. active means usage is below 80% of the limit, or a previous block can safely be released without fresh usage. approaching means usage is at least 80% and below the limit. reached means the observed limit was reached or an unexpired block is retained. Unavailable is a UI condition for failed or incomplete status reads, not a wire value. See the spending-limit runbook for recovery and state transitions.
        /// </param>
        /// <param name="enforcementStatus">
        /// off means suspension is disabled and no recovery acknowledgement is pending; pending means evaluation or target acknowledgement is outstanding, including recovery; applied means every known target acknowledged the current enabled decision. It does not confirm that every workload finished stopping.
        /// </param>
        /// <param name="periodEndsAt">
        /// Next UTC calendar-month boundary, when Console evaluates and explicitly clears or replaces the restriction.
        /// </param>
        /// <param name="monitoringDelay">
        /// Expected usage detection delay, currently 1-2 hours.
        /// </param>
        /// <param name="warning">
        /// Explains when observed usage already reaches the proposed enforced limit.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpendingLimitResponse(
            long? spendingLimitCents,
            bool? spendingLimitEnabled,
            long? currentUsageCents,
            global::System.DateTime? usageObservedAt,
            string? invoicePeriodId,
            global::Neon.SpendingLimitStatus? status,
            global::Neon.SpendingLimitEnforcementStatus? enforcementStatus,
            global::System.DateTime? periodEndsAt,
            string? monitoringDelay,
            string? warning)
        {
            this.SpendingLimitCents = spendingLimitCents;
            this.SpendingLimitEnabled = spendingLimitEnabled;
            this.CurrentUsageCents = currentUsageCents;
            this.UsageObservedAt = usageObservedAt;
            this.InvoicePeriodId = invoicePeriodId;
            this.Status = status;
            this.EnforcementStatus = enforcementStatus;
            this.PeriodEndsAt = periodEndsAt;
            this.MonitoringDelay = monitoringDelay;
            this.Warning = warning;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpendingLimitResponse" /> class.
        /// </summary>
        public SpendingLimitResponse()
        {
        }

    }
}