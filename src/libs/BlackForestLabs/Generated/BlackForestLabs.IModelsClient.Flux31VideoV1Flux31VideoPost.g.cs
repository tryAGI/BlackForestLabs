#nullable enable

namespace BlackForestLabs
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// Generate a video with FLUX 3.1.<br/>
        /// Submits a video generation task to FLUX 3.1. The task follows from the inputs: text to video with no media, image to video with `start_frame`, or reference to video with `references` (images, videos and audio); not both. `mode` is fast or quality.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::BlackForestLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse>> Flux31VideoV1Flux31VideoPostAsync(

            global::BlackForestLabs.Flux31VideoInputs request,
            global::BlackForestLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate a video with FLUX 3.1.<br/>
        /// Submits a video generation task to FLUX 3.1. The task follows from the inputs: text to video with no media, image to video with `start_frame`, or reference to video with `references` (images, videos and audio); not both. `mode` is fast or quality.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::BlackForestLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::BlackForestLabs.AutoSDKHttpResponse<global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse>>> Flux31VideoV1Flux31VideoPostAsResponseAsync(

            global::BlackForestLabs.Flux31VideoInputs request,
            global::BlackForestLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate a video with FLUX 3.1.<br/>
        /// Submits a video generation task to FLUX 3.1. The task follows from the inputs: text to video with no media, image to video with `start_frame`, or reference to video with `references` (images, videos and audio); not both. `mode` is fast or quality.
        /// </summary>
        /// <param name="user">
        /// Opaque identifier for the end user supplied by the calling platform.
        /// </param>
        /// <param name="prompt">
        /// Free-form prompt describing the video.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse>> Flux31VideoV1Flux31VideoPostAsync(
            string prompt,
            string? user = default,
            global::BlackForestLabs.Flux31VideoInputsMode? mode = default,
            string? startFrame = default,
            global::System.Collections.Generic.IList<global::BlackForestLabs.Flux31VideoReference>? references = default,
            global::BlackForestLabs.AnyOf<global::BlackForestLabs.Flux31VideoInputsAspectRatio?, string>? aspectRatio = default,
            global::BlackForestLabs.AnyOf<int?, string>? duration = default,
            global::BlackForestLabs.Flux31VideoInputsResolution? resolution = default,
            string? version = default,
            int? safetyTolerance = default,
            string? webhookUrl = default,
            string? webhookSecret = default,
            global::BlackForestLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}