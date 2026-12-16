#nullable enable

namespace Neon
{
    public partial interface IBranchClient
    {
        /// <summary>
        /// Switch role authentication<br/>
        /// Switches an existing role between password and OIDC authentication without<br/>
        /// changing its ownership or grants. Requires project write access.<br/>
        /// Authentication switching must be enabled for the owning organization and<br/>
        /// project cell; otherwise, this endpoint returns 404.<br/>
        /// Switching to OIDC removes the password. Switching to password returns a new<br/>
        /// password, not the old one. Wait for the returned operations to complete before reconnecting.<br/>
        /// Only password-to-OIDC and OIDC-to-password transitions are supported; same-mode<br/>
        /// requests, OAuth/no-login roles, and updates to existing OIDC configuration are rejected.<br/>
        /// OIDC is available only for projects linked to an active Vercel Marketplace<br/>
        /// installation. Console derives the issuer, signing-key endpoint, and audience;<br/>
        /// callers cannot supply OIDC trust configuration.<br/>
        /// Switching to an issuer already used by another OIDC role on the branch with<br/>
        /// a different provider or audience is also rejected.<br/>
        /// Vercel environment variables are not updated automatically. When switching<br/>
        /// back to password authentication, securely store the new password and update<br/>
        /// your application's credentials before reconnecting.
        /// </summary>
        /// <param name="xNeonIdempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="roleName"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.RoleOperations> UpdateProjectBranchRoleAsync(
            string projectId,
            string branchId,
            string roleName,

            global::Neon.RoleUpdateRequest request,
            string? xNeonIdempotencyKey = default,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Switch role authentication<br/>
        /// Switches an existing role between password and OIDC authentication without<br/>
        /// changing its ownership or grants. Requires project write access.<br/>
        /// Authentication switching must be enabled for the owning organization and<br/>
        /// project cell; otherwise, this endpoint returns 404.<br/>
        /// Switching to OIDC removes the password. Switching to password returns a new<br/>
        /// password, not the old one. Wait for the returned operations to complete before reconnecting.<br/>
        /// Only password-to-OIDC and OIDC-to-password transitions are supported; same-mode<br/>
        /// requests, OAuth/no-login roles, and updates to existing OIDC configuration are rejected.<br/>
        /// OIDC is available only for projects linked to an active Vercel Marketplace<br/>
        /// installation. Console derives the issuer, signing-key endpoint, and audience;<br/>
        /// callers cannot supply OIDC trust configuration.<br/>
        /// Switching to an issuer already used by another OIDC role on the branch with<br/>
        /// a different provider or audience is also rejected.<br/>
        /// Vercel environment variables are not updated automatically. When switching<br/>
        /// back to password authentication, securely store the new password and update<br/>
        /// your application's credentials before reconnecting.
        /// </summary>
        /// <param name="xNeonIdempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="roleName"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.AutoSDKHttpResponse<global::Neon.RoleOperations>> UpdateProjectBranchRoleAsResponseAsync(
            string projectId,
            string branchId,
            string roleName,

            global::Neon.RoleUpdateRequest request,
            string? xNeonIdempotencyKey = default,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Switch role authentication<br/>
        /// Switches an existing role between password and OIDC authentication without<br/>
        /// changing its ownership or grants. Requires project write access.<br/>
        /// Authentication switching must be enabled for the owning organization and<br/>
        /// project cell; otherwise, this endpoint returns 404.<br/>
        /// Switching to OIDC removes the password. Switching to password returns a new<br/>
        /// password, not the old one. Wait for the returned operations to complete before reconnecting.<br/>
        /// Only password-to-OIDC and OIDC-to-password transitions are supported; same-mode<br/>
        /// requests, OAuth/no-login roles, and updates to existing OIDC configuration are rejected.<br/>
        /// OIDC is available only for projects linked to an active Vercel Marketplace<br/>
        /// installation. Console derives the issuer, signing-key endpoint, and audience;<br/>
        /// callers cannot supply OIDC trust configuration.<br/>
        /// Switching to an issuer already used by another OIDC role on the branch with<br/>
        /// a different provider or audience is also rejected.<br/>
        /// Vercel environment variables are not updated automatically. When switching<br/>
        /// back to password authentication, securely store the new password and update<br/>
        /// your application's credentials before reconnecting.
        /// </summary>
        /// <param name="xNeonIdempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="roleName"></param>
        /// <param name="role">
        /// Properties of the role to update. Omitted attributes and membership_roles<br/>
        /// remain unchanged. Attributes can only be set without neon_superuser membership;<br/>
        /// send membership_roles: [] to remove that membership in the same request.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.RoleOperations> UpdateProjectBranchRoleAsync(
            string projectId,
            string branchId,
            string roleName,
            global::Neon.RoleUpdateRequestRole role,
            string? xNeonIdempotencyKey = default,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}