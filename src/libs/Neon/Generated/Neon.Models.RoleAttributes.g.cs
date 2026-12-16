
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RoleAttributes
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdb")]
        public bool? Createdb { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createrole")]
        public bool? Createrole { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bypassrls")]
        public bool? Bypassrls { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleAttributes" /> class.
        /// </summary>
        /// <param name="createdb"></param>
        /// <param name="createrole"></param>
        /// <param name="bypassrls"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RoleAttributes(
            bool? createdb,
            bool? createrole,
            bool? bypassrls)
        {
            this.Createdb = createdb;
            this.Createrole = createrole;
            this.Bypassrls = bypassrls;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleAttributes" /> class.
        /// </summary>
        public RoleAttributes()
        {
        }

    }
}