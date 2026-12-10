
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// One reference, labelled IMAGE_n / VIDEO_n / AUDIO_n by its order<br/>
    /// among the references of its type.
    /// </summary>
    public sealed partial class Flux31VideoReference
    {
        /// <summary>
        /// image, video or audio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::BlackForestLabs.JsonConverters.Flux31VideoReferenceTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::BlackForestLabs.Flux31VideoReferenceType Type { get; set; }

        /// <summary>
        /// Public http(s) URL; set this or base64.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Raw base64 or a data URI; set this or url. An audio data URI's mime type sets the file format (raw base64 audio is read as wav).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("base64")]
        public string? Base64 { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Flux31VideoReference" /> class.
        /// </summary>
        /// <param name="type">
        /// image, video or audio.
        /// </param>
        /// <param name="url">
        /// Public http(s) URL; set this or base64.
        /// </param>
        /// <param name="base64">
        /// Raw base64 or a data URI; set this or url. An audio data URI's mime type sets the file format (raw base64 audio is read as wav).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Flux31VideoReference(
            global::BlackForestLabs.Flux31VideoReferenceType type,
            string? url,
            string? base64)
        {
            this.Type = type;
            this.Url = url;
            this.Base64 = base64;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Flux31VideoReference" /> class.
        /// </summary>
        public Flux31VideoReference()
        {
        }

    }
}