
#nullable enable

namespace Neon
{
    /// <summary>
    /// The function's runtime. Without it, a new function runs on<br/>
    /// `nodejs24` and an existing one keeps its runtime; a function's<br/>
    /// runtime never changes, so naming a different one is refused.<br/>
    /// `python314` runs a Python ASGI app from a bundle the Neon CLI<br/>
    /// builds. It is available only to accounts it is enabled for;<br/>
    /// others get HTTP 403 with code `function_runtime_unavailable`.
    /// </summary>
    public enum FunctionDeployRequestRuntime
    {
        /// <summary>
        ///
        /// </summary>
        Nodejs24,
        /// <summary>
        ///
        /// </summary>
        Python314,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FunctionDeployRequestRuntimeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FunctionDeployRequestRuntime value)
        {
            return value switch
            {
                FunctionDeployRequestRuntime.Nodejs24 => "nodejs24",
                FunctionDeployRequestRuntime.Python314 => "python314",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FunctionDeployRequestRuntime? ToEnum(string value)
        {
            return value switch
            {
                "nodejs24" => FunctionDeployRequestRuntime.Nodejs24,
                "python314" => FunctionDeployRequestRuntime.Python314,
                _ => null,
            };
        }
    }
}