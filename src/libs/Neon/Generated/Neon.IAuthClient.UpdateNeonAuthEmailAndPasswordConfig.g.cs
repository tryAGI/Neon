#nullable enable

namespace Neon
{
    public partial interface IAuthClient
    {
        /// <summary>
        /// Update email and password configuration<br/>
        /// Updates the email and password authentication configuration for the specified branch's Neon Auth integration.<br/>
        /// Only the fields provided in the request body are updated.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.NeonAuthEmailAndPasswordConfig> UpdateNeonAuthEmailAndPasswordConfigAsync(
            string projectId,
            string branchId,

            global::Neon.NeonAuthEmailAndPasswordConfigUpdate request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update email and password configuration<br/>
        /// Updates the email and password authentication configuration for the specified branch's Neon Auth integration.<br/>
        /// Only the fields provided in the request body are updated.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.AutoSDKHttpResponse<global::Neon.NeonAuthEmailAndPasswordConfig>> UpdateNeonAuthEmailAndPasswordConfigAsResponseAsync(
            string projectId,
            string branchId,

            global::Neon.NeonAuthEmailAndPasswordConfigUpdate request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update email and password configuration<br/>
        /// Updates the email and password authentication configuration for the specified branch's Neon Auth integration.<br/>
        /// Only the fields provided in the request body are updated.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="enabled">
        /// Controls whether email and password authentication is enabled for this project. When omitted from an update request, the current value is unchanged.
        /// </param>
        /// <param name="emailVerificationMethod">
        /// The email verification method to use.<br/>
        /// - `link`: Sends a verification link via email<br/>
        /// - `otp`: Sends a one-time password (OTP) via email
        /// </param>
        /// <param name="requireEmailVerification">
        /// When true, users must verify their email address before they can sign in. Omitting this field from an update request leaves the current value unchanged.
        /// </param>
        /// <param name="autoSignInAfterVerification">
        /// Whether users are automatically signed in after verifying their email
        /// </param>
        /// <param name="sendVerificationEmailOnSignUp">
        /// Whether to send a verification email when users sign up.
        /// </param>
        /// <param name="sendVerificationEmailOnSignIn">
        /// Whether to send a verification email when a user with an unverified email signs in.
        /// </param>
        /// <param name="disableSignUp">
        /// Whether to disable new user sign ups. When true, email and password sign-up is rejected, and an email OTP sign-in<br/>
        /// for an email with no account returns the same response as for a known account but sends no OTP, so the<br/>
        /// subsequent verification fails with `INVALID_OTP`. Existing users are unaffected. When omitted, the current setting is not changed.
        /// </param>
        /// <param name="revokeSessionsOnPasswordReset">
        /// Whether all of a user's sessions are revoked when their password is reset. When omitted, the current setting is not changed.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.NeonAuthEmailAndPasswordConfig> UpdateNeonAuthEmailAndPasswordConfigAsync(
            string projectId,
            string branchId,
            bool? enabled = default,
            global::Neon.NeonAuthEmailVerificationMethod? emailVerificationMethod = default,
            bool? requireEmailVerification = default,
            bool? autoSignInAfterVerification = default,
            bool? sendVerificationEmailOnSignUp = default,
            bool? sendVerificationEmailOnSignIn = default,
            bool? disableSignUp = default,
            bool? revokeSessionsOnPasswordReset = default,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}