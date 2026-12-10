#nullable enable

namespace Neon
{
    public partial interface IProjectClient
    {
        /// <summary>
        /// Update project<br/>
        /// Updates the specified project.<br/>
        /// Configurable properties include the project name, default compute settings, history retention period, and IP allowlist.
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
        /// Configurable properties include the project name, default compute settings, history retention period, and IP allowlist.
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
        /// Configurable properties include the project name, default compute settings, history retention period, and IP allowlist.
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