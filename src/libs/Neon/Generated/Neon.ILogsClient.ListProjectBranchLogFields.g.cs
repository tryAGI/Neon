#nullable enable

namespace Neon
{
    public partial interface ILogsClient
    {
        /// <summary>
        /// List branch log fields<br/>
        /// Read `fields` to discover names accepted for value lookup, such as<br/>
        /// `service_name` and `entity_type`; it does not list every stored attribute.<br/>
        /// Discover Loki names separately with<br/>
        /// `GET /telemetry/v1/projects/{project_id}/branches/{branch_id}/loki/api/v1/labels`.<br/>
        /// Its sibling `/label/{name}/values` returns `status`/`data`, with optional<br/>
        /// `warnings` when capped; API v2 returns `values`/`is_truncated`. Neither<br/>
        /// paginates. API v2 rejects unadvertised names with `unknown_field`;<br/>
        /// Loki returns empty `data` for unsupported names.<br/>
        /// **Note**: This endpoint is currently in Private Beta.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.ProjectBranchLogFieldsResponse> ListProjectBranchLogFieldsAsync(
            string projectId,
            string branchId,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List branch log fields<br/>
        /// Read `fields` to discover names accepted for value lookup, such as<br/>
        /// `service_name` and `entity_type`; it does not list every stored attribute.<br/>
        /// Discover Loki names separately with<br/>
        /// `GET /telemetry/v1/projects/{project_id}/branches/{branch_id}/loki/api/v1/labels`.<br/>
        /// Its sibling `/label/{name}/values` returns `status`/`data`, with optional<br/>
        /// `warnings` when capped; API v2 returns `values`/`is_truncated`. Neither<br/>
        /// paginates. API v2 rejects unadvertised names with `unknown_field`;<br/>
        /// Loki returns empty `data` for unsupported names.<br/>
        /// **Note**: This endpoint is currently in Private Beta.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.AutoSDKHttpResponse<global::Neon.ProjectBranchLogFieldsResponse>> ListProjectBranchLogFieldsAsResponseAsync(
            string projectId,
            string branchId,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}