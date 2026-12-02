
#nullable enable

namespace Neon
{
    /// <summary>
    /// Webhook configuration for Neon Auth. Each delivery is an HTTPS POST carrying the headers<br/>
    /// `Neon-Better-Auth-Signature`, `Neon-Better-Auth-Signature-Kid`, `Neon-Better-Auth-Timestamp`,<br/>
    /// `Neon-Better-Auth-Event-Type`, `Neon-Better-Auth-Event-Id` and `Neon-Better-Auth-Delivery-Attempt`.<br/>
    /// The `X-Neon-*` headers (`X-Neon-Signature`, `X-Neon-Signature-Kid`, and so on) carry identical values and are deprecated.<br/>
    /// The signature is an Ed25519 (`EdDSA`) detached JWS (`&lt;header&gt;..&lt;signature&gt;`) over `&lt;timestamp&gt;.&lt;base64url(body)&gt;`,<br/>
    /// where `&lt;timestamp&gt;` is the `Neon-Better-Auth-Timestamp` value (Unix milliseconds) and `body` is the raw request body.<br/>
    /// Verify it with the key whose `kid` matches `Neon-Better-Auth-Signature-Kid` from `&lt;auth base URL&gt;/.well-known/jwks.json`.
    /// </summary>
    public sealed partial class NeonAuthWebhookConfig
    {
        /// <summary>
        /// Whether the webhook is active.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// Destination URL that receives webhook event payloads. Must use `https://` and a public hostname:<br/>
        /// `localhost`, IP-address literals, hostnames that resolve to private or link-local addresses,<br/>
        /// URLs with embedded credentials, and Neon-hosted domains are rejected.<br/>
        /// The one exception under the Neon domains is a Neon Functions invocation URL<br/>
        /// (`https://br-&lt;branch_id&gt;-&lt;slug&gt;.compute.c-&lt;N&gt;.&lt;region&gt;.aws.neon.tech/...`), which is accepted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_url")]
        public string? WebhookUrl { get; set; }

        /// <summary>
        /// Event types that trigger this webhook. Covers user lifecycle, email/OTP delivery, organization invitations, and phone verification events; see the enum for exact values.<br/>
        /// `send.otp` fires whenever an email OTP is sent and, when the phone number plugin is enabled, whenever a phone OTP is sent (`delivery_preference: "sms"`).<br/>
        /// It also fires for a first-time email OTP sign-in where no user exists yet: the payload's `user` then contains only `email` (lowercased)<br/>
        /// and `event_data.user_exists` is `false`. For an existing user, `user` carries the full user object and `user_exists` is `true`.<br/>
        /// A failed `send.otp` delivery for an email OTP is logged and the sign-in request still returns 200, so the response does not reveal whether an account exists.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled_events")]
        public global::System.Collections.Generic.IList<global::Neon.NeonAuthWebhookConfigEnabledEvent>? EnabledEvents { get; set; }

        /// <summary>
        /// Maximum time, in seconds, to wait for a response from the webhook endpoint.<br/>
        /// Default Value: 5
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout_seconds")]
        public int? TimeoutSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="NeonAuthWebhookConfig" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public NeonAuthWebhookConfig(
            bool enabled,
            string? webhookUrl,
            global::System.Collections.Generic.IList<global::Neon.NeonAuthWebhookConfigEnabledEvent>? enabledEvents,
            int? timeoutSeconds)
        {
            this.Enabled = enabled;
            this.WebhookUrl = webhookUrl;
            this.EnabledEvents = enabledEvents;
            this.TimeoutSeconds = timeoutSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NeonAuthWebhookConfig" /> class.
        /// </summary>
        public NeonAuthWebhookConfig()
        {
        }

    }
}