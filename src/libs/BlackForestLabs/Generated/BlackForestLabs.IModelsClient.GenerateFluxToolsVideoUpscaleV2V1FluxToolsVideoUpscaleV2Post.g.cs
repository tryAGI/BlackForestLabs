#nullable enable

namespace BlackForestLabs
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// Upscale a video with FLUX 3 (v2).<br/>
        /// Submits a video upscaling task: 1x-5x super-resolution of the source clip, up to 3x in precise mode (up to 2560x1440 in, 13.75 MP output frames), at its own frame rate up to 30 fps, for clips up to 60 seconds; clips well past 60 seconds are rejected. Choose between creative detail enhancement (1) and precise, source-faithful upscaling (0).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::BlackForestLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse>> GenerateFluxToolsVideoUpscaleV2V1FluxToolsVideoUpscaleV2PostAsync(

            global::BlackForestLabs.Flux3VideoUpscaleInputs request,
            global::BlackForestLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upscale a video with FLUX 3 (v2).<br/>
        /// Submits a video upscaling task: 1x-5x super-resolution of the source clip, up to 3x in precise mode (up to 2560x1440 in, 13.75 MP output frames), at its own frame rate up to 30 fps, for clips up to 60 seconds; clips well past 60 seconds are rejected. Choose between creative detail enhancement (1) and precise, source-faithful upscaling (0).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::BlackForestLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::BlackForestLabs.AutoSDKHttpResponse<global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse>>> GenerateFluxToolsVideoUpscaleV2V1FluxToolsVideoUpscaleV2PostAsResponseAsync(

            global::BlackForestLabs.Flux3VideoUpscaleInputs request,
            global::BlackForestLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upscale a video with FLUX 3 (v2).<br/>
        /// Submits a video upscaling task: 1x-5x super-resolution of the source clip, up to 3x in precise mode (up to 2560x1440 in, 13.75 MP output frames), at its own frame rate up to 30 fps, for clips up to 60 seconds; clips well past 60 seconds are rejected. Choose between creative detail enhancement (1) and precise, source-faithful upscaling (0).
        /// </summary>
        /// <param name="user">
        /// Opaque identifier for the end user supplied by the calling platform.
        /// </param>
        /// <param name="inputVideo">
        /// The clip to upscale: base64-encoded mp4 (max 50MB) or an http(s) URL. The output keeps the clip's own frames and frame rate up to 30 fps; a faster clip keeps every second frame (or every nth), so 50 fps comes back at 25 fps and 60 fps at 30 fps. Clips up to 60 seconds are upscaled whole; a clip slightly over 60 seconds is upscaled up to that mark, and one well over is rejected. At most 2560x1440 (3.7 megapixels) per frame: this endpoint upscales toward 4K, so downscale a larger source before submitting it.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse>> GenerateFluxToolsVideoUpscaleV2V1FluxToolsVideoUpscaleV2PostAsync(
            string inputVideo,
            string? user = default,
            string? prompt = default,
            int? creativity = default,
            double? upscaleFactor = default,
            int? safetyTolerance = default,
            string? webhookUrl = default,
            string? webhookSecret = default,
            global::BlackForestLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}