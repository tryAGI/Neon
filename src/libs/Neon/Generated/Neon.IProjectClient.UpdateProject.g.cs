#nullable enable

namespace Neon
{
    public partial interface IProjectClient
    {
        /// <summary>
        /// Update project<br/>
        /// Updates the specified project.<br/>
        /// Configurable properties include the project name, default compute settings, history retention period, and IP allowlist.<br/>
        /// For an organization-owned project, you need admin access to the organization, not just the project,<br/>
        /// to include `allowed_ips`, `block_public_connections`, or `block_vpc_connections` in `project.settings`.<br/>
        /// Use an organization-wide API key, an organization admin's personal API key, or an OAuth token<br/>
        /// with project write access on behalf of an organization admin.<br/>
        /// With a project-scoped API key, including any of these fields causes the entire request to fail<br/>
        /// with `404 Not Found`, even if the values are unchanged. Omit these fields when updating other settings.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.AllOf<global::Neon.ProjectResponse, global::Neon.OperationsResponse, global::Neon.UpdateProjectResponse2>> UpdateProjectAsync(
            string projectId,

            global::Neon.ProjectUpdateRequest request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update project<br/>
        /// Updates the specified project.<br/>
        /// Configurable properties include the project name, default compute settings, history retention period, and IP allowlist.<br/>
        /// For an organization-owned project, you need admin access to the organization, not just the project,<br/>
        /// to include `allowed_ips`, `block_public_connections`, or `block_vpc_connections` in `project.settings`.<br/>
        /// Use an organization-wide API key, an organization admin's personal API key, or an OAuth token<br/>
        /// with project write access on behalf of an organization admin.<br/>
        /// With a project-scoped API key, including any of these fields causes the entire request to fail<br/>
        /// with `404 Not Found`, even if the values are unchanged. Omit these fields when updating other settings.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.AutoSDKHttpResponse<global::Neon.AllOf<global::Neon.ProjectResponse, global::Neon.OperationsResponse, global::Neon.UpdateProjectResponse2>>> UpdateProjectAsResponseAsync(
            string projectId,

            global::Neon.ProjectUpdateRequest request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update project<br/>
        /// Updates the specified project.<br/>
        /// Configurable properties include the project name, default compute settings, history retention period, and IP allowlist.<br/>
        /// For an organization-owned project, you need admin access to the organization, not just the project,<br/>
        /// to include `allowed_ips`, `block_public_connections`, or `block_vpc_connections` in `project.settings`.<br/>
        /// Use an organization-wide API key, an organization admin's personal API key, or an OAuth token<br/>
        /// with project write access on behalf of an organization admin.<br/>
        /// With a project-scoped API key, including any of these fields causes the entire request to fail<br/>
        /// with `404 Not Found`, even if the values are unchanged. Omit these fields when updating other settings.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="project"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.AllOf<global::Neon.ProjectResponse, global::Neon.OperationsResponse, global::Neon.UpdateProjectResponse2>> UpdateProjectAsync(
            string projectId,
            global::Neon.ProjectUpdateRequestProject project,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}