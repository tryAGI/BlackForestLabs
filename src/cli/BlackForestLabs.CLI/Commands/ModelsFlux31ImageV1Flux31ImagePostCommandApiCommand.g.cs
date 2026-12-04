#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace BlackForestLabs.CLI.Commands;

internal static partial class ModelsFlux31ImageV1Flux31ImagePostCommandApiCommand
{
    private static Option<string?> User { get; } = new(
        name: @"--user")
    {
        Description = @"Opaque identifier for the end user supplied by the calling platform.",
    };

    private static Option<string> Prompt { get; } = new(
        name: @"--prompt")
    {
        Description = @"Free-form prompt describing the image.",
        Required = true,
    };

    private static Option<global::BlackForestLabs.AnyOf<string, global::System.Collections.Generic.IList<string>>?> Images { get; } = new(
        name: @"--images")
    {
        Description = @"Input image(s), up to 10 (9 with `mask`): URL or base64, 20 MB each at most.",
    };

    private static Option<string?> Mask { get; } = new(
        name: @"--mask")
    {
        Description = @"Mask for a local edit. Image 1 (the first of `images`) is the target image of the local edit: white may change, black is kept. URL or base64, at image 1's aspect ratio. With `mask`, `images` takes at most 9 images: the mask counts as image 10. A black-and-white mask can also be sent as one of `images`.",
    };

    private static Option<global::BlackForestLabs.Flux31ImageInputsAspectRatio?> AspectRatio { get; } = new(
        name: @"--aspect-ratio")
    {
        Description = @"Output aspect ratio. `auto`: chosen from the prompt. `match_first_image`: the first image's. Ignored when `width` and `height` are set.",
    };

    private static Option<global::BlackForestLabs.Flux31ImageInputsResolution?> Resolution { get; } = new(
        name: @"--resolution")
    {
        Description = @"Output size. `1MP` to `16MP`: megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.",
    };

    private static Option<int?> Width { get; } = new(
        name: @"--width")
    {
        Description = @"Output width in pixels; set together with `height`. width x height: 250000 to 16822272 pixels, aspect ratio within 8:1.",
    };

    private static Option<int?> Height { get; } = new(
        name: @"--height")
    {
        Description = @"Output height in pixels; set together with `width`.",
    };

    private static Option<int?> SafetyTolerance { get; } = new(
        name: @"--safety-tolerance")
    {
        Description = @"Harm moderation tolerance from 0 to 7, with 0 the strictest. The route and organization determine the approved maximum and per-category ceilings. Unapproved levels return 422 with approved levels.",
    };

    private static Option<global::BlackForestLabs.Flux31ImageInputsGrounding?> Grounding { get; } = new(
        name: @"--grounding")
    {
        Description = @"Web lookups for reference images and facts. `auto`: the model decides per request. `force`: always look things up. `off`: never look anything up.",
    };

    private static Option<global::System.Collections.Generic.IList<global::BlackForestLabs.Flux31BoundingBox>?> BoundingBoxes { get; } = new(
        name: @"--bounding-boxes")
    {
        Description = @"Where objects go in the output, at most 32 boxes.",
    };

    private static Option<string?> Version { get; } = new(
        name: @"--version")
    {
        Description = @"Version of the endpoint's behavior.",
    };

    private static Option<global::BlackForestLabs.Flux31ImageInputsMode?> Mode { get; } = new(
        name: @"--mode")
    {
        Description = @"Speed and quality trade-off.",
    };

    private static Option<global::BlackForestLabs.Flux31ImageInputsOutputFormat?> OutputFormat { get; } = new(
        name: @"--output-format")
    {
        Description = @"Output image format.",
    };

    private static Option<string?> WebhookUrl { get; } = new(
        name: @"--webhook-url")
    {
        Description = @"URL to receive webhook notifications",
    };

    private static Option<string?> WebhookSecret { get; } = new(
        name: @"--webhook-secret")
    {
        Description = @"Optional secret for webhook signature verification",
    };
      private static Option<string?> Input { get; } = new(@"--input")
      {
          Description = "Load request JSON from a file path, '-' for stdin, or an inline JSON object/array string.",
      };

      private static Option<string?> RequestJson { get; } = new(@"--request-json")
      {
          Description = "Request body as JSON.",
          Hidden = true,
      };

      private static Option<string?> RequestFile { get; } = new(@"--request-file")
      {
          Description = "Path to a JSON request file, or '-' for stdin.",
          Hidden = true,
      };

                    private static string FormatResponse(ParseResult parseResult, global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse> value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
                    {
                        string? text = null;
                        CustomizeResponseText(parseResult, value, ref text);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            return text;
                        }

                        var hints = new Dictionary<string, CliFormatHint>(StringComparer.OrdinalIgnoreCase)
                        {
                        };
                        CustomizeResponseFormatHints(hints);
                        return CliRuntime.FormatHumanReadable(value, context, truncateLongStrings, hints);
                    }

                    static partial void CustomizeResponseText(ParseResult parseResult, global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse> value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"flux31-image-v1-flux31-image-post", @"Generate or edit an image with FLUX 3.1.
Submits a FLUX 3.1 image task: a prompt, optionally with images.");
                        command.Options.Add(User);
                        command.Options.Add(Prompt);
                        command.Options.Add(Images);
                        command.Options.Add(Mask);
                        command.Options.Add(AspectRatio);
                        command.Options.Add(Resolution);
                        command.Options.Add(Width);
                        command.Options.Add(Height);
                        command.Options.Add(SafetyTolerance);
                        command.Options.Add(Grounding);
                        command.Options.Add(BoundingBoxes);
                        command.Options.Add(Version);
                        command.Options.Add(Mode);
                        command.Options.Add(OutputFormat);
                        command.Options.Add(WebhookUrl);
                        command.Options.Add(WebhookSecret);
          command.Options.Add(Input);
          command.Options.Add(RequestJson);
          command.Options.Add(RequestFile);
          command.Validators.Add(result =>
          {
              var hasInput = result.GetResult(Input) is not null;
              var hasRequestJson = result.GetResult(RequestJson) is not null;
              var hasRequestFile = result.GetResult(RequestFile) is not null;
              var specifiedCount = (hasInput ? 1 : 0) + (hasRequestJson ? 1 : 0) + (hasRequestFile ? 1 : 0);
              if (specifiedCount > 1)
              {
                  result.AddError(@"Specify at most one of --input, --request-json, or --request-file.");
              }
          });

        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::BlackForestLabs.Flux31ImageInputs>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::BlackForestLabs.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var user = CliRuntime.WasSpecified(parseResult, User) ? parseResult.GetValue(User) : (__requestBase is { } __UserBaseValue ? __UserBaseValue.User : default);
                        var prompt = parseResult.GetRequiredValue(Prompt);
                        var images = CliRuntime.WasSpecified(parseResult, Images) ? parseResult.GetValue(Images) : (__requestBase is { } __ImagesBaseValue ? __ImagesBaseValue.Images : default);
                        var mask = CliRuntime.WasSpecified(parseResult, Mask) ? parseResult.GetValue(Mask) : (__requestBase is { } __MaskBaseValue ? __MaskBaseValue.Mask : default);
                        var aspectRatio = CliRuntime.WasSpecified(parseResult, AspectRatio) ? parseResult.GetValue(AspectRatio) : (__requestBase is { } __AspectRatioBaseValue ? __AspectRatioBaseValue.AspectRatio : default);
                        var resolution = CliRuntime.WasSpecified(parseResult, Resolution) ? parseResult.GetValue(Resolution) : (__requestBase is { } __ResolutionBaseValue ? __ResolutionBaseValue.Resolution : default);
                        var width = CliRuntime.WasSpecified(parseResult, Width) ? parseResult.GetValue(Width) : (__requestBase is { } __WidthBaseValue ? __WidthBaseValue.Width : default);
                        var height = CliRuntime.WasSpecified(parseResult, Height) ? parseResult.GetValue(Height) : (__requestBase is { } __HeightBaseValue ? __HeightBaseValue.Height : default);
                        var safetyTolerance = CliRuntime.WasSpecified(parseResult, SafetyTolerance) ? parseResult.GetValue(SafetyTolerance) : (__requestBase is { } __SafetyToleranceBaseValue ? __SafetyToleranceBaseValue.SafetyTolerance : default);
                        var grounding = CliRuntime.WasSpecified(parseResult, Grounding) ? parseResult.GetValue(Grounding) : (__requestBase is { } __GroundingBaseValue ? __GroundingBaseValue.Grounding : default);
                        var boundingBoxes = CliRuntime.WasSpecified(parseResult, BoundingBoxes) ? parseResult.GetValue(BoundingBoxes) : (__requestBase is { } __BoundingBoxesBaseValue ? __BoundingBoxesBaseValue.BoundingBoxes : default);
                        var version = CliRuntime.WasSpecified(parseResult, Version) ? parseResult.GetValue(Version) : (__requestBase is { } __VersionBaseValue ? __VersionBaseValue.Version : default);
                        var mode = CliRuntime.WasSpecified(parseResult, Mode) ? parseResult.GetValue(Mode) : (__requestBase is { } __ModeBaseValue ? __ModeBaseValue.Mode : default);
                        var outputFormat = CliRuntime.WasSpecified(parseResult, OutputFormat) ? parseResult.GetValue(OutputFormat) : (__requestBase is { } __OutputFormatBaseValue ? __OutputFormatBaseValue.OutputFormat : default);
                        var webhookUrl = CliRuntime.WasSpecified(parseResult, WebhookUrl) ? parseResult.GetValue(WebhookUrl) : (__requestBase is { } __WebhookUrlBaseValue ? __WebhookUrlBaseValue.WebhookUrl : default);
                        var webhookSecret = CliRuntime.WasSpecified(parseResult, WebhookSecret) ? parseResult.GetValue(WebhookSecret) : (__requestBase is { } __WebhookSecretBaseValue ? __WebhookSecretBaseValue.WebhookSecret : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Models.Flux31ImageV1Flux31ImagePostAsync(
                                    user: user,
                                    prompt: prompt,
                                    images: images,
                                    mask: mask,
                                    aspectRatio: aspectRatio,
                                    resolution: resolution,
                                    width: width,
                                    height: height,
                                    safetyTolerance: safetyTolerance,
                                    grounding: grounding,
                                    boundingBoxes: boundingBoxes,
                                    version: version,
                                    mode: mode,
                                    outputFormat: outputFormat,
                                    webhookUrl: webhookUrl,
                                    webhookSecret: webhookSecret,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::BlackForestLabs.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}