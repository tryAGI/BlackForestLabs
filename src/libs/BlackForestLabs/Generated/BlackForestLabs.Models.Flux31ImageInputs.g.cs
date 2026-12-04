
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// FLUX 3.1 Image: text-to-image, or editing with up to 10 images.
    /// </summary>
    public sealed partial class Flux31ImageInputs
    {
        /// <summary>
        /// Opaque identifier for the end user supplied by the calling platform.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user")]
        public string? User { get; set; }

        /// <summary>
        /// Free-form prompt describing the image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Prompt { get; set; }

        /// <summary>
        /// Input image(s), up to 10 (9 with `mask`): URL or base64, 20 MB each at most.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("images")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::BlackForestLabs.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>))]
        public global::BlackForestLabs.AnyOf<string, global::System.Collections.Generic.IList<string>>? Images { get; set; }

        /// <summary>
        /// Mask for a local edit. Image 1 (the first of `images`) is the target image of the local edit: white may change, black is kept. URL or base64, at image 1's aspect ratio. With `mask`, `images` takes at most 9 images: the mask counts as image 10. A black-and-white mask can also be sent as one of `images`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mask")]
        public string? Mask { get; set; }

        /// <summary>
        /// Output aspect ratio. `auto`: chosen from the prompt. `match_first_image`: the first image's. Ignored when `width` and `height` are set.<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aspect_ratio")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::BlackForestLabs.JsonConverters.Flux31ImageInputsAspectRatioJsonConverter))]
        public global::BlackForestLabs.Flux31ImageInputsAspectRatio? AspectRatio { get; set; }

        /// <summary>
        /// Output size. `1MP` to `16MP`: megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::BlackForestLabs.JsonConverters.Flux31ImageInputsResolutionJsonConverter))]
        public global::BlackForestLabs.Flux31ImageInputsResolution? Resolution { get; set; }

        /// <summary>
        /// Output width in pixels; set together with `height`. width x height: 250000 to 16822272 pixels, aspect ratio within 8:1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("width")]
        public int? Width { get; set; }

        /// <summary>
        /// Output height in pixels; set together with `width`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("height")]
        public int? Height { get; set; }

        /// <summary>
        /// Harm moderation tolerance from 0 to 7, with 0 the strictest. The route and organization determine the approved maximum and per-category ceilings. Unapproved levels return 422 with approved levels.<br/>
        /// Default Value: 2
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("safety_tolerance")]
        public int? SafetyTolerance { get; set; }

        /// <summary>
        /// Web lookups for reference images and facts. `auto`: the model decides per request. `force`: always look things up. `off`: never look anything up.<br/>
        /// Default Value: off
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("grounding")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::BlackForestLabs.JsonConverters.Flux31ImageInputsGroundingJsonConverter))]
        public global::BlackForestLabs.Flux31ImageInputsGrounding? Grounding { get; set; }

        /// <summary>
        /// Where objects go in the output, at most 32 boxes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bounding_boxes")]
        public global::System.Collections.Generic.IList<global::BlackForestLabs.Flux31BoundingBox>? BoundingBoxes { get; set; }

        /// <summary>
        /// Version of the endpoint's behavior.<br/>
        /// Default Value: latest
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// Speed and quality trade-off.<br/>
        /// Default Value: quality
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::BlackForestLabs.JsonConverters.Flux31ImageInputsModeJsonConverter))]
        public global::BlackForestLabs.Flux31ImageInputsMode? Mode { get; set; }

        /// <summary>
        /// Output image format.<br/>
        /// Default Value: jpeg
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::BlackForestLabs.JsonConverters.Flux31ImageInputsOutputFormatJsonConverter))]
        public global::BlackForestLabs.Flux31ImageInputsOutputFormat? OutputFormat { get; set; }

        /// <summary>
        /// URL to receive webhook notifications
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_url")]
        public string? WebhookUrl { get; set; }

        /// <summary>
        /// Optional secret for webhook signature verification
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_secret")]
        public string? WebhookSecret { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Flux31ImageInputs" /> class.
        /// </summary>
        /// <param name="prompt">
        /// Free-form prompt describing the image.
        /// </param>
        /// <param name="user">
        /// Opaque identifier for the end user supplied by the calling platform.
        /// </param>
        /// <param name="images">
        /// Input image(s), up to 10 (9 with `mask`): URL or base64, 20 MB each at most.
        /// </param>
        /// <param name="mask">
        /// Mask for a local edit. Image 1 (the first of `images`) is the target image of the local edit: white may change, black is kept. URL or base64, at image 1's aspect ratio. With `mask`, `images` takes at most 9 images: the mask counts as image 10. A black-and-white mask can also be sent as one of `images`.
        /// </param>
        /// <param name="aspectRatio">
        /// Output aspect ratio. `auto`: chosen from the prompt. `match_first_image`: the first image's. Ignored when `width` and `height` are set.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="resolution">
        /// Output size. `1MP` to `16MP`: megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="width">
        /// Output width in pixels; set together with `height`. width x height: 250000 to 16822272 pixels, aspect ratio within 8:1.
        /// </param>
        /// <param name="height">
        /// Output height in pixels; set together with `width`.
        /// </param>
        /// <param name="safetyTolerance">
        /// Harm moderation tolerance from 0 to 7, with 0 the strictest. The route and organization determine the approved maximum and per-category ceilings. Unapproved levels return 422 with approved levels.<br/>
        /// Default Value: 2
        /// </param>
        /// <param name="grounding">
        /// Web lookups for reference images and facts. `auto`: the model decides per request. `force`: always look things up. `off`: never look anything up.<br/>
        /// Default Value: off
        /// </param>
        /// <param name="boundingBoxes">
        /// Where objects go in the output, at most 32 boxes.
        /// </param>
        /// <param name="version">
        /// Version of the endpoint's behavior.<br/>
        /// Default Value: latest
        /// </param>
        /// <param name="mode">
        /// Speed and quality trade-off.<br/>
        /// Default Value: quality
        /// </param>
        /// <param name="outputFormat">
        /// Output image format.<br/>
        /// Default Value: jpeg
        /// </param>
        /// <param name="webhookUrl">
        /// URL to receive webhook notifications
        /// </param>
        /// <param name="webhookSecret">
        /// Optional secret for webhook signature verification
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Flux31ImageInputs(
            string prompt,
            string? user,
            global::BlackForestLabs.AnyOf<string, global::System.Collections.Generic.IList<string>>? images,
            string? mask,
            global::BlackForestLabs.Flux31ImageInputsAspectRatio? aspectRatio,
            global::BlackForestLabs.Flux31ImageInputsResolution? resolution,
            int? width,
            int? height,
            int? safetyTolerance,
            global::BlackForestLabs.Flux31ImageInputsGrounding? grounding,
            global::System.Collections.Generic.IList<global::BlackForestLabs.Flux31BoundingBox>? boundingBoxes,
            string? version,
            global::BlackForestLabs.Flux31ImageInputsMode? mode,
            global::BlackForestLabs.Flux31ImageInputsOutputFormat? outputFormat,
            string? webhookUrl,
            string? webhookSecret)
        {
            this.User = user;
            this.Prompt = prompt ?? throw new global::System.ArgumentNullException(nameof(prompt));
            this.Images = images;
            this.Mask = mask;
            this.AspectRatio = aspectRatio;
            this.Resolution = resolution;
            this.Width = width;
            this.Height = height;
            this.SafetyTolerance = safetyTolerance;
            this.Grounding = grounding;
            this.BoundingBoxes = boundingBoxes;
            this.Version = version;
            this.Mode = mode;
            this.OutputFormat = outputFormat;
            this.WebhookUrl = webhookUrl;
            this.WebhookSecret = webhookSecret;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Flux31ImageInputs" /> class.
        /// </summary>
        public Flux31ImageInputs()
        {
        }

    }
}