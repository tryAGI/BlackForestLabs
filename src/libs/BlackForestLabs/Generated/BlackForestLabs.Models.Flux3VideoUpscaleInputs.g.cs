
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class Flux3VideoUpscaleInputs
    {
        /// <summary>
        /// Opaque identifier for the end user supplied by the calling platform.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user")]
        public string? User { get; set; }

        /// <summary>
        /// The clip to upscale: base64-encoded mp4 (max 50MB) or an http(s) URL. The output keeps the clip's own frames and frame rate up to 30 fps; a faster clip keeps every second frame (or every nth), so 50 fps comes back at 25 fps and 60 fps at 30 fps. Clips up to 60 seconds are upscaled whole; a clip slightly over 60 seconds is upscaled up to that mark, and one well over is rejected. At most 2560x1440 (3.7 megapixels) per frame: this endpoint upscales toward 4K, so downscale a larger source before submitting it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_video")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InputVideo { get; set; }

        /// <summary>
        /// Optional description of the clip's content, steering the enhanced detail. Describe the scene in full sentences: creative mode skips phrases of three words or fewer and anything about sound. Leave empty for a neutral upscale.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        public string? Prompt { get; set; }

        /// <summary>
        /// Upscale behavior: 0 preserves the source precisely; 1 allows creative detail enhancement.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creativity")]
        public int? Creativity { get; set; }

        /// <summary>
        /// Output scaling relative to the source resolution: 1 to 5 in creative mode, 1 to 3 in precise mode; 1 refines the clip at its own size. The output preserves the source aspect ratio and is capped at a 13.75 MP frame, so a source too large for the requested factor is upscaled by less (a 720p source reaches about 3.9x).<br/>
        /// Default Value: 2F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("upscale_factor")]
        public double? UpscaleFactor { get; set; }

        /// <summary>
        /// Harm moderation tolerance from 0 to 6, with 0 the strictest. Without an approved organization moderation policy the maximum is 4.<br/>
        /// Default Value: 2
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("safety_tolerance")]
        public int? SafetyTolerance { get; set; }

        /// <summary>
        /// URL to receive the result callback.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_url")]
        public string? WebhookUrl { get; set; }

        /// <summary>
        /// Secret echoed in the webhook signature header.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_secret")]
        public string? WebhookSecret { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Flux3VideoUpscaleInputs" /> class.
        /// </summary>
        /// <param name="inputVideo">
        /// The clip to upscale: base64-encoded mp4 (max 50MB) or an http(s) URL. The output keeps the clip's own frames and frame rate up to 30 fps; a faster clip keeps every second frame (or every nth), so 50 fps comes back at 25 fps and 60 fps at 30 fps. Clips up to 60 seconds are upscaled whole; a clip slightly over 60 seconds is upscaled up to that mark, and one well over is rejected. At most 2560x1440 (3.7 megapixels) per frame: this endpoint upscales toward 4K, so downscale a larger source before submitting it.
        /// </param>
        /// <param name="user">
        /// Opaque identifier for the end user supplied by the calling platform.
        /// </param>
        /// <param name="prompt">
        /// Optional description of the clip's content, steering the enhanced detail. Describe the scene in full sentences: creative mode skips phrases of three words or fewer and anything about sound. Leave empty for a neutral upscale.
        /// </param>
        /// <param name="creativity">
        /// Upscale behavior: 0 preserves the source precisely; 1 allows creative detail enhancement.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="upscaleFactor">
        /// Output scaling relative to the source resolution: 1 to 5 in creative mode, 1 to 3 in precise mode; 1 refines the clip at its own size. The output preserves the source aspect ratio and is capped at a 13.75 MP frame, so a source too large for the requested factor is upscaled by less (a 720p source reaches about 3.9x).<br/>
        /// Default Value: 2F
        /// </param>
        /// <param name="safetyTolerance">
        /// Harm moderation tolerance from 0 to 6, with 0 the strictest. Without an approved organization moderation policy the maximum is 4.<br/>
        /// Default Value: 2
        /// </param>
        /// <param name="webhookUrl">
        /// URL to receive the result callback.
        /// </param>
        /// <param name="webhookSecret">
        /// Secret echoed in the webhook signature header.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Flux3VideoUpscaleInputs(
            string inputVideo,
            string? user,
            string? prompt,
            int? creativity,
            double? upscaleFactor,
            int? safetyTolerance,
            string? webhookUrl,
            string? webhookSecret)
        {
            this.User = user;
            this.InputVideo = inputVideo ?? throw new global::System.ArgumentNullException(nameof(inputVideo));
            this.Prompt = prompt;
            this.Creativity = creativity;
            this.UpscaleFactor = upscaleFactor;
            this.SafetyTolerance = safetyTolerance;
            this.WebhookUrl = webhookUrl;
            this.WebhookSecret = webhookSecret;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Flux3VideoUpscaleInputs" /> class.
        /// </summary>
        public Flux3VideoUpscaleInputs()
        {
        }

    }
}