
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SpendingLimitUpdateRequest
    {
        /// <summary>
        /// Monthly spending limit in cents. Must be positive. To remove a<br/>
        /// previously configured limit, send a DELETE request to the<br/>
        /// spending_limit endpoint — `0` and `null` are rejected here.<br/>
        /// Notifications fire at 80% and 100%. New limits default to suspension<br/>
        /// when service suspension is available for the organization. Amount-only<br/>
        /// updates to existing limits preserve the current enforcement setting.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spending_limit_cents")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long SpendingLimitCents { get; set; }

        /// <summary>
        /// Suspend eligible services when observed current-invoice usage reaches<br/>
        /// this amount. Omission defaults to true for new limits when service suspension<br/>
        /// is available, and preserves the saved setting for existing limits.<br/>
        /// False disables suspension while retaining spending notifications.<br/>
        /// Monitoring can lag usage by 1-2 hours and storage charges continue.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spending_limit_enabled")]
        public bool? SpendingLimitEnabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpendingLimitUpdateRequest" /> class.
        /// </summary>
        /// <param name="spendingLimitCents">
        /// Monthly spending limit in cents. Must be positive. To remove a<br/>
        /// previously configured limit, send a DELETE request to the<br/>
        /// spending_limit endpoint — `0` and `null` are rejected here.<br/>
        /// Notifications fire at 80% and 100%. New limits default to suspension<br/>
        /// when service suspension is available for the organization. Amount-only<br/>
        /// updates to existing limits preserve the current enforcement setting.
        /// </param>
        /// <param name="spendingLimitEnabled">
        /// Suspend eligible services when observed current-invoice usage reaches<br/>
        /// this amount. Omission defaults to true for new limits when service suspension<br/>
        /// is available, and preserves the saved setting for existing limits.<br/>
        /// False disables suspension while retaining spending notifications.<br/>
        /// Monitoring can lag usage by 1-2 hours and storage charges continue.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpendingLimitUpdateRequest(
            long spendingLimitCents,
            bool? spendingLimitEnabled)
        {
            this.SpendingLimitCents = spendingLimitCents;
            this.SpendingLimitEnabled = spendingLimitEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpendingLimitUpdateRequest" /> class.
        /// </summary>
        public SpendingLimitUpdateRequest()
        {
        }

    }
}