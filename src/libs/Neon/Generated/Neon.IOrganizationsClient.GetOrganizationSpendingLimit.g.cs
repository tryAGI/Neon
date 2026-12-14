#nullable enable

namespace Neon
{
    public partial interface IOrganizationsClient
    {
        /// <summary>
        /// Retrieve organization spending notification threshold<br/>
        /// Returns the organization's monthly spending notification threshold, in cents, and spending limit status.<br/>
        /// Neon emails organization admins when monthly charges reach 80% and 100% of the threshold.<br/>
        /// Service suspension follows the saved `spending_limit_enabled` setting.<br/>
        /// `spending_limit_cents: null` indicates that no limit is currently set.<br/>
        /// Available to organization members with read access on Launch V3 and Scale V3.<br/>
        /// Other paid plans require the organization spending-limit rollout. Free plans and<br/>
        /// paid plans outside their required rollout return `422`.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.SpendingLimitResponse> GetOrganizationSpendingLimitAsync(
            string orgId,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve organization spending notification threshold<br/>
        /// Returns the organization's monthly spending notification threshold, in cents, and spending limit status.<br/>
        /// Neon emails organization admins when monthly charges reach 80% and 100% of the threshold.<br/>
        /// Service suspension follows the saved `spending_limit_enabled` setting.<br/>
        /// `spending_limit_cents: null` indicates that no limit is currently set.<br/>
        /// Available to organization members with read access on Launch V3 and Scale V3.<br/>
        /// Other paid plans require the organization spending-limit rollout. Free plans and<br/>
        /// paid plans outside their required rollout return `422`.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.AutoSDKHttpResponse<global::Neon.SpendingLimitResponse>> GetOrganizationSpendingLimitAsResponseAsync(
            string orgId,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}