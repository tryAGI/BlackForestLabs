
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// One body for every task: text to video with no media, image to video<br/>
    /// with `start_frame`, or reference to video with `references` (not both).
    /// </summary>
    public sealed partial class Flux31VideoInputs
    {
        /// <summary>
        /// Opaque identifier for the end user supplied by the calling platform.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user")]
        public string? User { get; set; }

        /// <summary>
        /// Free-form prompt describing the video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Prompt { get; set; }

        /// <summary>
        /// Speed and quality trade-off.<br/>
        /// Default Value: quality
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::BlackForestLabs.JsonConverters.Flux31VideoInputsModeJsonConverter))]
        public global::BlackForestLabs.Flux31VideoInputsMode? Mode { get; set; }

        /// <summary>
        /// Image to video: the first frame of the video, an http(s) URL or base64. Cannot be sent together with `references`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_frame")]
        public string? StartFrame { get; set; }

        /// <summary>
        /// Reference to video: 1 to 8 references, each {type: image | video | audio, url (http(s)) or base64}; image and audio up to 20 MB, video up to 50 MB. Labelled IMAGE_n / VIDEO_n / AUDIO_n by their order within a type, for the prompt to refer to. Cannot be sent together with `start_frame`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("references")]
        public global::System.Collections.Generic.IList<global::BlackForestLabs.Flux31VideoReference>? References { get; set; }

        /// <summary>
        /// Output aspect ratio. `auto` lets the harness choose from the prompt and any inputs.<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aspect_ratio")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::BlackForestLabs.JsonConverters.AnyOfJsonConverter<global::BlackForestLabs.Flux31VideoInputsAspectRatio?, string>))]
        public global::BlackForestLabs.AnyOf<global::BlackForestLabs.Flux31VideoInputsAspectRatio?, string>? AspectRatio { get; set; }

        /// <summary>
        /// Video duration in whole seconds, 5 to 20. `auto` lets the harness choose from the prompt and any inputs.<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::BlackForestLabs.JsonConverters.AnyOfJsonConverter<int?, string>))]
        public global::BlackForestLabs.AnyOf<int?, string>? Duration { get; set; }

        /// <summary>
        /// Video resolution class: `hd`, or `fhd`/`qhd`/`uhd` for a higher-resolution result finished by the video upsampler.<br/>
        /// Default Value: hd
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::BlackForestLabs.JsonConverters.Flux31VideoInputsResolutionJsonConverter))]
        public global::BlackForestLabs.Flux31VideoInputsResolution? Resolution { get; set; }

        /// <summary>
        /// Endpoint version. `latest` serves the current release.<br/>
        /// Default Value: latest
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// Harm moderation tolerance from 0 to 6, with 0 the strictest. Without an approved organization moderation policy the maximum is 4.<br/>
        /// Default Value: 2
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("safety_tolerance")]
        public int? SafetyTolerance { get; set; }

        /// <summary>
        /// URL to receive webhook notifications
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_url")]
        public string? WebhookUrl { get; set; }

        /// <summary>
        /// Sent back as the X-Webhook-Secret header of the webhook call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_secret")]
        public string? WebhookSecret { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Flux31VideoInputs" /> class.
        /// </summary>
        /// <param name="prompt">
        /// Free-form prompt describing the video.
        /// </param>
        /// <param name="user">
        /// Opaque identifier for the end user supplied by the calling platform.
        /// </param>
        /// <param name="mode">
        /// Speed and quality trade-off.<br/>
        /// Default Value: quality
        /// </param>
        /// <param name="startFrame">
        /// Image to video: the first frame of the video, an http(s) URL or base64. Cannot be sent together with `references`.
        /// </param>
        /// <param name="references">
        /// Reference to video: 1 to 8 references, each {type: image | video | audio, url (http(s)) or base64}; image and audio up to 20 MB, video up to 50 MB. Labelled IMAGE_n / VIDEO_n / AUDIO_n by their order within a type, for the prompt to refer to. Cannot be sent together with `start_frame`.
        /// </param>
        /// <param name="aspectRatio">
        /// Output aspect ratio. `auto` lets the harness choose from the prompt and any inputs.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="duration">
        /// Video duration in whole seconds, 5 to 20. `auto` lets the harness choose from the prompt and any inputs.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="resolution">
        /// Video resolution class: `hd`, or `fhd`/`qhd`/`uhd` for a higher-resolution result finished by the video upsampler.<br/>
        /// Default Value: hd
        /// </param>
        /// <param name="version">
        /// Endpoint version. `latest` serves the current release.<br/>
        /// Default Value: latest
        /// </param>
        /// <param name="safetyTolerance">
        /// Harm moderation tolerance from 0 to 6, with 0 the strictest. Without an approved organization moderation policy the maximum is 4.<br/>
        /// Default Value: 2
        /// </param>
        /// <param name="webhookUrl">
        /// URL to receive webhook notifications
        /// </param>
        /// <param name="webhookSecret">
        /// Sent back as the X-Webhook-Secret header of the webhook call.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Flux31VideoInputs(
            string prompt,
            string? user,
            global::BlackForestLabs.Flux31VideoInputsMode? mode,
            string? startFrame,
            global::System.Collections.Generic.IList<global::BlackForestLabs.Flux31VideoReference>? references,
            global::BlackForestLabs.AnyOf<global::BlackForestLabs.Flux31VideoInputsAspectRatio?, string>? aspectRatio,
            global::BlackForestLabs.AnyOf<int?, string>? duration,
            global::BlackForestLabs.Flux31VideoInputsResolution? resolution,
            string? version,
            int? safetyTolerance,
            string? webhookUrl,
            string? webhookSecret)
        {
            this.User = user;
            this.Prompt = prompt ?? throw new global::System.ArgumentNullException(nameof(prompt));
            this.Mode = mode;
            this.StartFrame = startFrame;
            this.References = references;
            this.AspectRatio = aspectRatio;
            this.Duration = duration;
            this.Resolution = resolution;
            this.Version = version;
            this.SafetyTolerance = safetyTolerance;
            this.WebhookUrl = webhookUrl;
            this.WebhookSecret = webhookSecret;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Flux31VideoInputs" /> class.
        /// </summary>
        public Flux31VideoInputs()
        {
        }

    }
}