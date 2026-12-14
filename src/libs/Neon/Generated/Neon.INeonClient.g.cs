
#nullable enable

namespace Neon
{
    /// <summary>
    /// The Neon API is the management API for Neon. Use it to provision, configure, and manage resources such as projects, branches, databases, roles, functions, and object storage.<br/>
    /// See the [Neon API reference](https://neon.com/docs/reference/api) for details, and [Manage API keys](https://neon.com/docs/manage/api-keys/) to create and use API keys.<br/>
    /// If no httpClient is provided, a new one will be created.<br/>
    /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
    /// </summary>
    public partial interface INeonClient : global::System.IDisposable
    {
        /// <summary>
        /// The HttpClient instance.
        /// </summary>
        public global::System.Net.Http.HttpClient HttpClient { get; }

        /// <summary>
        /// The base URL for the API.
        /// </summary>
        public System.Uri? BaseUri { get; }

        /// <summary>
        /// The authorizations to use for the requests.
        /// </summary>
        public global::System.Collections.Generic.List<global::Neon.EndPointAuthorization> Authorizations { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the response content should be read as a string.
        /// True by default in debug builds, false otherwise.
        /// When false, successful responses are deserialized directly from the response stream for better performance.
        /// Error responses are always read as strings regardless of this setting,
        /// ensuring <see cref="ApiException.ResponseBody"/> is populated.
        /// </summary>
        public bool ReadResponseAsString { get; set; }
        /// <summary>
        /// Client-wide request defaults such as headers, query parameters, retries, and timeout.
        /// </summary>
        public global::Neon.AutoSDKClientOptions Options { get; }

        /// <summary>
        /// Creates idempotency keys for generated idempotent requests when the caller does not provide one.
        /// </summary>
        public global::System.Func<string> CreateIdempotencyKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        global::System.Text.Json.Serialization.JsonSerializerContext JsonSerializerContext { get; set; }


        /// <summary>
        /// These methods allow you to inspect the AI Gateway endpoint for your Neon branches.
        /// </summary>
        public AiGatewayClient AiGateway { get; }

        /// <summary>
        /// These methods allow you to create and manage API keys for your Neon account. For related information, see [Manage API keys](https://neon.com/docs/manage/api-keys).
        /// </summary>
        public ApiKeyClient ApiKey { get; }

        /// <summary>
        /// These methods allow you to create and manage Neon Auth projects.
        /// </summary>
        public AuthClient Auth { get; }

        /// <summary>
        /// These methods allow you to create and manage Neon Auth projects. Deprecated. See routes with the `Auth` tag instead.
        /// </summary>
        public AuthLegacyClient AuthLegacy { get; }

        /// <summary>
        /// These methods allow you to create and manage branches in your Neon project. For related information, see [Manage branches](https://neon.com/docs/manage/branches).
        /// </summary>
        public BranchClient Branch { get; }

        /// <summary>
        /// These methods allow you to create and manage branchable object storage buckets and their objects.
        /// </summary>
        public BucketsClient Buckets { get; }

        /// <summary>
        /// These methods allow you to view consumption details for your Neon account.
        /// </summary>
        public ConsumptionClient Consumption { get; }

        /// <summary>
        /// These methods allow you to issue and manage scoped credentials on your Neon branches.
        /// </summary>
        public CredentialsClient Credentials { get; }

        /// <summary>
        ///
        /// </summary>
        public DataAPIClient DataAPI { get; }

        /// <summary>
        /// These methods allow you to create and manage compute endpoints in your Neon project. For related information, see [Manage compute endpoints](https://neon.com/docs/manage/endpoints).
        /// </summary>
        public EndpointClient Endpoint { get; }

        /// <summary>
        /// These methods allow you to create and manage functions on your Neon branches.
        /// </summary>
        public FunctionsClient Functions { get; }

        /// <summary>
        /// These methods allow you to query logs emitted by services running on your Neon branches.
        /// </summary>
        public LogsClient Logs { get; }

        /// <summary>
        /// These methods allow you to view operation details for your Neon project. For related information, see [Operations](https://neon.com/docs/manage/operations).
        /// </summary>
        public OperationClient Operation { get; }

        /// <summary>
        /// These methods allow you to manage your Neon organizations.
        /// </summary>
        public OrganizationsClient Organizations { get; }

        /// <summary>
        /// These methods allow you to create and manage Neon projects. For related information, see [Manage projects](https://neon.com/docs/manage/projects).
        /// </summary>
        public ProjectClient Project { get; }

        /// <summary>
        /// These methods allow you to enable and manage Realtime on your branches.
        /// </summary>
        public RealtimeClient Realtime { get; }

        /// <summary>
        /// These methods allow you to inspect Neon regions.
        /// </summary>
        public RegionClient Region { get; }

        /// <summary>
        /// These methods allow you to create and manage snapshots.
        /// </summary>
        public SnapshotClient Snapshot { get; }

        /// <summary>
        /// These methods allow you to inspect branchable object storage state for Neon branches.
        /// </summary>
        public StorageClient Storage { get; }

        /// <summary>
        /// These methods allow you to manage your Neon user account.
        /// </summary>
        public UsersClient Users { get; }

    }
}