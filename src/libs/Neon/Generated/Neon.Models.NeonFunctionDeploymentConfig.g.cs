
#nullable enable

namespace Neon
{
    /// <summary>
    /// The deployment's config variables, name to value. Omitted when<br/>
    /// there are none. Config values are encrypted at rest but are<br/>
    /// returned here. To change one, deploy it in `config`; to remove it,<br/>
    /// deploy it with an empty value in `config`; to make it a secret,<br/>
    /// deploy it with a value in `environment`.
    /// </summary>
    public sealed partial class NeonFunctionDeploymentConfig
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}