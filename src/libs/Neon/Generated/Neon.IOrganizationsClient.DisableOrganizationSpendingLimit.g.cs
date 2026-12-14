#nullable enable

namespace Neon
{
    public partial interface IOrganizationsClient
    {
        /// <summary>
        /// Disable organization spending limit enforcement<br/>
        /// Disables service suspension without changing the spending notification threshold or emails.<br/>
        /// This operation takes no request body and changes only `spending_limit_enabled` to false.<br/>
        /// It preserves concurrent changes to the amount and does not recreate an unset or deleted limit.<br/>
        /// Idempotent: disabling an already-disabled or unset limit succeeds.<br/>
        /// No current-invoice observation is required, and recovery remains available when the<br/>
        /// organization's enforcement feature is disabled. Spending notifications must be available.<br/>
        /// A successful response acknowledges the configuration update; service recovery is asynchronous.<br/>
        /// Available to organization admins on non-free plans. Other plans return `422`.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.SpendingLimitResponse> DisableOrganizationSpendingLimitAsync(
            string orgId,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Disable organization spending limit enforcement<br/>
        /// Disables service suspension without changing the spending notification threshold or emails.<br/>
        /// This operation takes no request body and changes only `spending_limit_enabled` to false.<br/>
        /// It preserves concurrent changes to the amount and does not recreate an unset or deleted limit.<br/>
        /// Idempotent: disabling an already-disabled or unset limit succeeds.<br/>
        /// No current-invoice observation is required, and recovery remains available when the<br/>
        /// organization's enforcement feature is disabled. Spending notifications must be available.<br/>
        /// A successful response acknowledges the configuration update; service recovery is asynchronous.<br/>
        /// Available to organization admins on non-free plans. Other plans return `422`.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.AutoSDKHttpResponse<global::Neon.SpendingLimitResponse>> DisableOrganizationSpendingLimitAsResponseAsync(
            string orgId,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}