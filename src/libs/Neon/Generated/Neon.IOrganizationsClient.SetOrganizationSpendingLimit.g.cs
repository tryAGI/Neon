#nullable enable

namespace Neon
{
    public partial interface IOrganizationsClient
    {
        /// <summary>
        /// Set organization spending notification threshold<br/>
        /// Sets the monthly spending limit for the specified organization.<br/>
        /// To remove a previously configured limit, send a DELETE request to this endpoint.<br/>
        /// When a limit is configured, email notifications are sent at 80% and 100% of the limit.<br/>
        /// New limits default to suspension when service suspension is available for the organization.<br/>
        /// Set `spending_limit_enabled` to false to create a notification-only limit.<br/>
        /// When `spending_limit_enabled` is true, reaching the observed current-invoice limit suspends eligible services.<br/>
        /// Amount-only updates to existing limits preserve the current enforcement setting.<br/>
        /// Configuration is saved even before current-invoice usage is available. An enabled limit<br/>
        /// awaiting evaluation returns null usage and observation time, with status and enforcement_status<br/>
        /// pending. An existing unexpired restriction continues to report reached until a valid decision<br/>
        /// clears it or it expires; increases and disables can recover without a fresh observation.<br/>
        /// Available to organization admins on Launch V3 and Scale V3. Other paid plans require<br/>
        /// the organization spending-limit rollout. Free plans and paid plans outside their<br/>
        /// required rollout return `422`.<br/>
        /// See [Spending notifications](https://neon.com/docs/introduction/spending-notifications).
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.SpendingLimitResponse> SetOrganizationSpendingLimitAsync(
            string orgId,

            global::Neon.SpendingLimitUpdateRequest request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set organization spending notification threshold<br/>
        /// Sets the monthly spending limit for the specified organization.<br/>
        /// To remove a previously configured limit, send a DELETE request to this endpoint.<br/>
        /// When a limit is configured, email notifications are sent at 80% and 100% of the limit.<br/>
        /// New limits default to suspension when service suspension is available for the organization.<br/>
        /// Set `spending_limit_enabled` to false to create a notification-only limit.<br/>
        /// When `spending_limit_enabled` is true, reaching the observed current-invoice limit suspends eligible services.<br/>
        /// Amount-only updates to existing limits preserve the current enforcement setting.<br/>
        /// Configuration is saved even before current-invoice usage is available. An enabled limit<br/>
        /// awaiting evaluation returns null usage and observation time, with status and enforcement_status<br/>
        /// pending. An existing unexpired restriction continues to report reached until a valid decision<br/>
        /// clears it or it expires; increases and disables can recover without a fresh observation.<br/>
        /// Available to organization admins on Launch V3 and Scale V3. Other paid plans require<br/>
        /// the organization spending-limit rollout. Free plans and paid plans outside their<br/>
        /// required rollout return `422`.<br/>
        /// See [Spending notifications](https://neon.com/docs/introduction/spending-notifications).
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.AutoSDKHttpResponse<global::Neon.SpendingLimitResponse>> SetOrganizationSpendingLimitAsResponseAsync(
            string orgId,

            global::Neon.SpendingLimitUpdateRequest request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set organization spending notification threshold<br/>
        /// Sets the monthly spending limit for the specified organization.<br/>
        /// To remove a previously configured limit, send a DELETE request to this endpoint.<br/>
        /// When a limit is configured, email notifications are sent at 80% and 100% of the limit.<br/>
        /// New limits default to suspension when service suspension is available for the organization.<br/>
        /// Set `spending_limit_enabled` to false to create a notification-only limit.<br/>
        /// When `spending_limit_enabled` is true, reaching the observed current-invoice limit suspends eligible services.<br/>
        /// Amount-only updates to existing limits preserve the current enforcement setting.<br/>
        /// Configuration is saved even before current-invoice usage is available. An enabled limit<br/>
        /// awaiting evaluation returns null usage and observation time, with status and enforcement_status<br/>
        /// pending. An existing unexpired restriction continues to report reached until a valid decision<br/>
        /// clears it or it expires; increases and disables can recover without a fresh observation.<br/>
        /// Available to organization admins on Launch V3 and Scale V3. Other paid plans require<br/>
        /// the organization spending-limit rollout. Free plans and paid plans outside their<br/>
        /// required rollout return `422`.<br/>
        /// See [Spending notifications](https://neon.com/docs/introduction/spending-notifications).
        /// </summary>
        /// <param name="orgId"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.SpendingLimitResponse> SetOrganizationSpendingLimitAsync(
            string orgId,
            long spendingLimitCents,
            bool? spendingLimitEnabled = default,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}