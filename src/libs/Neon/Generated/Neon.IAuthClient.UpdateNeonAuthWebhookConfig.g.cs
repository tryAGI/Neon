#nullable enable

namespace Neon
{
    public partial interface IAuthClient
    {
        /// <summary>
        /// Update Neon Auth webhook configuration<br/>
        /// Updates the webhook configuration for the specified branch's Neon Auth integration.<br/>
        /// Webhooks notify an external endpoint when auth events occur, such as user creation or sign-in.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.NeonAuthWebhookConfig> UpdateNeonAuthWebhookConfigAsync(
            string projectId,
            string branchId,

            global::Neon.NeonAuthWebhookConfig request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Neon Auth webhook configuration<br/>
        /// Updates the webhook configuration for the specified branch's Neon Auth integration.<br/>
        /// Webhooks notify an external endpoint when auth events occur, such as user creation or sign-in.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Neon.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.AutoSDKHttpResponse<global::Neon.NeonAuthWebhookConfig>> UpdateNeonAuthWebhookConfigAsResponseAsync(
            string projectId,
            string branchId,

            global::Neon.NeonAuthWebhookConfig request,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Neon Auth webhook configuration<br/>
        /// Updates the webhook configuration for the specified branch's Neon Auth integration.<br/>
        /// Webhooks notify an external endpoint when auth events occur, such as user creation or sign-in.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="branchId"></param>
        /// <param name="enabled">
        /// Whether the webhook is active.
        /// </param>
        /// <param name="webhookUrl">
        /// Destination URL that receives webhook event payloads. Must use `https://` and a public hostname:<br/>
        /// `localhost`, IP-address literals, hostnames that resolve to private or link-local addresses,<br/>
        /// URLs with embedded credentials, and Neon-hosted domains are rejected.<br/>
        /// The one exception under the Neon domains is a Neon Functions invocation URL<br/>
        /// (`https://br-&lt;branch_id&gt;-&lt;slug&gt;.compute.c-&lt;N&gt;.&lt;region&gt;.aws.neon.tech/...`), which is accepted.
        /// </param>
        /// <param name="enabledEvents">
        /// Event types that trigger this webhook. Covers user lifecycle, email/OTP delivery, organization invitations, and phone verification events; see the enum for exact values.<br/>
        /// `send.otp` fires whenever an email OTP is sent and, when the phone number plugin is enabled, whenever a phone OTP is sent (`delivery_preference: "sms"`).<br/>
        /// It also fires for a first-time email OTP sign-in where no user exists yet: the payload's `user` then contains only `email` (lowercased)<br/>
        /// and `event_data.user_exists` is `false`. For an existing user, `user` carries the full user object and `user_exists` is `true`.<br/>
        /// A failed `send.otp` delivery for an email OTP is logged and the sign-in request still returns 200, so the response does not reveal whether an account exists.
        /// </param>
        /// <param name="timeoutSeconds">
        /// Maximum time, in seconds, to wait for a response from the webhook endpoint.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Neon.NeonAuthWebhookConfig> UpdateNeonAuthWebhookConfigAsync(
            string projectId,
            string branchId,
            bool enabled,
            string? webhookUrl = default,
            global::System.Collections.Generic.IList<global::Neon.NeonAuthWebhookConfigEnabledEvent>? enabledEvents = default,
            int? timeoutSeconds = default,
            global::Neon.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}