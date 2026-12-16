
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class NeonFunctionDeployment
    {
        /// <summary>
        /// The deployment id, which is the platform version number (monotonic per function).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Id { get; set; }

        /// <summary>
        /// Build lifecycle status of the deployment.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Neon.JsonConverters.NeonFunctionDeploymentStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Neon.NeonFunctionDeploymentStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory_mib")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MemoryMib { get; set; }

        /// <summary>
        /// The ceiling set for this deployment, the most WebSocket connections one instance holds at once. Absent means Neon's default applies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("concurrency")]
        public int? Concurrency { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runtime")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Runtime { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        /// The NAMES of ALL the deployment's environment variables, secrets<br/>
        /// and config alike, sorted. Omitted when there are none. `secrets`<br/>
        /// and `config` split the same names by class.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment")]
        public global::System.Collections.Generic.IList<string>? Environment { get; set; }

        /// <summary>
        /// The NAMES of the deployment's secret variables, sorted. Omitted<br/>
        /// when there are none. Secret values are encrypted at rest and are<br/>
        /// never returned — they are write-only. To change a value, deploy<br/>
        /// the variable with the new value in `environment`; to remove it,<br/>
        /// deploy it with an empty value in `environment`. A secret can never<br/>
        /// become config.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secrets")]
        public global::System.Collections.Generic.IList<string>? Secrets { get; set; }

        /// <summary>
        /// The deployment's config variables, name to value. Omitted when<br/>
        /// there are none. Config values are encrypted at rest but are<br/>
        /// returned here. To change one, deploy it in `config`; to remove it,<br/>
        /// deploy it with an empty value in `config`; to make it a secret,<br/>
        /// deploy it with a value in `environment`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        public global::System.Collections.Generic.Dictionary<string, string>? Config { get; set; }

        /// <summary>
        /// Human-readable reason the deployment build failed. Present only<br/>
        /// when `status` is `failed`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="NeonFunctionDeployment" /> class.
        /// </summary>
        /// <param name="id">
        /// The deployment id, which is the platform version number (monotonic per function).
        /// </param>
        /// <param name="status">
        /// Build lifecycle status of the deployment.
        /// </param>
        /// <param name="memoryMib"></param>
        /// <param name="runtime"></param>
        /// <param name="createdAt"></param>
        /// <param name="concurrency">
        /// The ceiling set for this deployment, the most WebSocket connections one instance holds at once. Absent means Neon's default applies.
        /// </param>
        /// <param name="environment">
        /// The NAMES of ALL the deployment's environment variables, secrets<br/>
        /// and config alike, sorted. Omitted when there are none. `secrets`<br/>
        /// and `config` split the same names by class.
        /// </param>
        /// <param name="secrets">
        /// The NAMES of the deployment's secret variables, sorted. Omitted<br/>
        /// when there are none. Secret values are encrypted at rest and are<br/>
        /// never returned — they are write-only. To change a value, deploy<br/>
        /// the variable with the new value in `environment`; to remove it,<br/>
        /// deploy it with an empty value in `environment`. A secret can never<br/>
        /// become config.
        /// </param>
        /// <param name="config">
        /// The deployment's config variables, name to value. Omitted when<br/>
        /// there are none. Config values are encrypted at rest but are<br/>
        /// returned here. To change one, deploy it in `config`; to remove it,<br/>
        /// deploy it with an empty value in `config`; to make it a secret,<br/>
        /// deploy it with a value in `environment`.
        /// </param>
        /// <param name="error">
        /// Human-readable reason the deployment build failed. Present only<br/>
        /// when `status` is `failed`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public NeonFunctionDeployment(
            int id,
            global::Neon.NeonFunctionDeploymentStatus status,
            int memoryMib,
            string runtime,
            string createdAt,
            int? concurrency,
            global::System.Collections.Generic.IList<string>? environment,
            global::System.Collections.Generic.IList<string>? secrets,
            global::System.Collections.Generic.Dictionary<string, string>? config,
            string? error)
        {
            this.Id = id;
            this.Status = status;
            this.MemoryMib = memoryMib;
            this.Concurrency = concurrency;
            this.Runtime = runtime ?? throw new global::System.ArgumentNullException(nameof(runtime));
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.Environment = environment;
            this.Secrets = secrets;
            this.Config = config;
            this.Error = error;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NeonFunctionDeployment" /> class.
        /// </summary>
        public NeonFunctionDeployment()
        {
        }

    }
}