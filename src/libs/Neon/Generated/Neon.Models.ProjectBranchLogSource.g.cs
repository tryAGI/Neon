
#nullable enable

namespace Neon
{
    /// <summary>
    /// The Neon service that emitted the log record.
    /// </summary>
    public enum ProjectBranchLogSource
    {
        /// <summary>
        ///
        /// </summary>
        AiGateway,
        /// <summary>
        ///
        /// </summary>
        Function,
        /// <summary>
        ///
        /// </summary>
        NeonAuth,
        /// <summary>
        ///
        /// </summary>
        PgEndpoint,
        /// <summary>
        ///
        /// </summary>
        Storage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectBranchLogSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectBranchLogSource value)
        {
            return value switch
            {
                ProjectBranchLogSource.AiGateway => "ai_gateway",
                ProjectBranchLogSource.Function => "function",
                ProjectBranchLogSource.NeonAuth => "neon_auth",
                ProjectBranchLogSource.PgEndpoint => "pg_endpoint",
                ProjectBranchLogSource.Storage => "storage",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectBranchLogSource? ToEnum(string value)
        {
            return value switch
            {
                "ai_gateway" => ProjectBranchLogSource.AiGateway,
                "function" => ProjectBranchLogSource.Function,
                "neon_auth" => ProjectBranchLogSource.NeonAuth,
                "pg_endpoint" => ProjectBranchLogSource.PgEndpoint,
                "storage" => ProjectBranchLogSource.Storage,
                _ => null,
            };
        }
    }
}