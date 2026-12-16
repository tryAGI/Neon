#nullable enable

namespace Neon
{
    public partial interface ILogsClient
    {
        /// <summary>
        /// List branch log fields<br/>
        /// The `fields` array currently contains `service_name`, `severity_text`,<br/>
        /// `scope_name`, and `entity_type`, matching the names returned by the<br/>
        /// Console telemetry Loki route<br/>
        /// `GET /telemetry/v1/projects/{project_id}/branches/{branch_id}/loki/api/v1/labels`.<br/>
        /// Read `fields` in this response to discover names available for value<br/>
        /// lookup; it does not list every stored log attribute.<br/>
        /// For Loki's `status`/`data` response shape, use the telemetry route<br/>
        /// `GET /telemetry/v1/projects/{project_id}/branches/{branch_id}/loki/api/v1/label/{name}/values`.<br/>
        /// The API v2 field-values route returns `values` and `is_truncated`; Loki<br/>
        /// returns `data` and may include `warnings` when results are capped. Neither<br/>
        /// route has cursor pagination. API v2 returns `unknown_field` for an<br/>
        /// unadvertised name; Loki returns an empty `data` list for an unsupported<br/>
        /// label name.<br/>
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
        /// The `fields` array currently contains `service_name`, `severity_text`,<br/>
        /// `scope_name`, and `entity_type`, matching the names returned by the<br/>
        /// Console telemetry Loki route<br/>
        /// `GET /telemetry/v1/projects/{project_id}/branches/{branch_id}/loki/api/v1/labels`.<br/>
        /// Read `fields` in this response to discover names available for value<br/>
        /// lookup; it does not list every stored log attribute.<br/>
        /// For Loki's `status`/`data` response shape, use the telemetry route<br/>
        /// `GET /telemetry/v1/projects/{project_id}/branches/{branch_id}/loki/api/v1/label/{name}/values`.<br/>
        /// The API v2 field-values route returns `values` and `is_truncated`; Loki<br/>
        /// returns `data` and may include `warnings` when results are capped. Neither<br/>
        /// route has cursor pagination. API v2 returns `unknown_field` for an<br/>
        /// unadvertised name; Loki returns an empty `data` list for an unsupported<br/>
        /// label name.<br/>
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