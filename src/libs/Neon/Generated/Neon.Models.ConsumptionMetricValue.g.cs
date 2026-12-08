
#nullable enable

namespace Neon
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConsumptionMetricValue
    {
        /// <summary>
        /// Name of the consumption metric, such as compute_time or data_storage_bytes_hour.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metric_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MetricName { get; set; }

        /// <summary>
        /// Measured quantity for the metric named by `metric_name`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Value { get; set; }

        /// <summary>
        /// AI Gateway model the value belongs to, as the model's short id listed by<br/>
        /// `/v1/models` (for example `claude-opus-4-8`). Present only when the request sets<br/>
        /// `group_by=model`. Usage that has no model name is reported as `unknown`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConsumptionMetricValue" /> class.
        /// </summary>
        /// <param name="metricName">
        /// Name of the consumption metric, such as compute_time or data_storage_bytes_hour.
        /// </param>
        /// <param name="value">
        /// Measured quantity for the metric named by `metric_name`.
        /// </param>
        /// <param name="model">
        /// AI Gateway model the value belongs to, as the model's short id listed by<br/>
        /// `/v1/models` (for example `claude-opus-4-8`). Present only when the request sets<br/>
        /// `group_by=model`. Usage that has no model name is reported as `unknown`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConsumptionMetricValue(
            string metricName,
            int value,
            string? model)
        {
            this.MetricName = metricName ?? throw new global::System.ArgumentNullException(nameof(metricName));
            this.Value = value;
            this.Model = model;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConsumptionMetricValue" /> class.
        /// </summary>
        public ConsumptionMetricValue()
        {
        }

    }
}