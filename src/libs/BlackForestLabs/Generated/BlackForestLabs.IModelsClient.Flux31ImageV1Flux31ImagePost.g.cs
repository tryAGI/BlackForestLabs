#nullable enable

namespace BlackForestLabs
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// Generate or edit an image with FLUX 3.1.<br/>
        /// Submits a FLUX 3.1 image task: a prompt, optionally with images.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::BlackForestLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse>> Flux31ImageV1Flux31ImagePostAsync(

            global::BlackForestLabs.Flux31ImageInputs request,
            global::BlackForestLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate or edit an image with FLUX 3.1.<br/>
        /// Submits a FLUX 3.1 image task: a prompt, optionally with images.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::BlackForestLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::BlackForestLabs.AutoSDKHttpResponse<global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse>>> Flux31ImageV1Flux31ImagePostAsResponseAsync(

            global::BlackForestLabs.Flux31ImageInputs request,
            global::BlackForestLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate or edit an image with FLUX 3.1.<br/>
        /// Submits a FLUX 3.1 image task: a prompt, optionally with images.
        /// </summary>
        /// <param name="user">
        /// Opaque identifier for the end user supplied by the calling platform.
        /// </param>
        /// <param name="prompt">
        /// Free-form prompt describing the image.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse>> Flux31ImageV1Flux31ImagePostAsync(
            string prompt,
            string? user = default,
            global::BlackForestLabs.AnyOf<string, global::System.Collections.Generic.IList<string>>? images = default,
            string? mask = default,
            global::BlackForestLabs.Flux31ImageInputsAspectRatio? aspectRatio = default,
            global::BlackForestLabs.Flux31ImageInputsResolution? resolution = default,
            int? width = default,
            int? height = default,
            int? safetyTolerance = default,
            global::BlackForestLabs.Flux31ImageInputsGrounding? grounding = default,
            global::System.Collections.Generic.IList<global::BlackForestLabs.Flux31BoundingBox>? boundingBoxes = default,
            string? version = default,
            global::BlackForestLabs.Flux31ImageInputsMode? mode = default,
            global::BlackForestLabs.Flux31ImageInputsOutputFormat? outputFormat = default,
            string? webhookUrl = default,
            string? webhookSecret = default,
            global::BlackForestLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}