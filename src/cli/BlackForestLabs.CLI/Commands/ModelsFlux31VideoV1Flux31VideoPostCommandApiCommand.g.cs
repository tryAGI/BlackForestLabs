#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace BlackForestLabs.CLI.Commands;

internal static partial class ModelsFlux31VideoV1Flux31VideoPostCommandApiCommand
{
    private static Option<string?> User { get; } = new(
        name: @"--user")
    {
        Description = @"Opaque identifier for the end user supplied by the calling platform.",
    };

    private static Option<string> Prompt { get; } = new(
        name: @"--prompt")
    {
        Description = @"Free-form prompt describing the video.",
        Required = true,
    };

    private static Option<global::BlackForestLabs.Flux31VideoInputsMode?> Mode { get; } = new(
        name: @"--mode")
    {
        Description = @"Speed and quality trade-off.",
    };

    private static Option<string?> StartFrame { get; } = new(
        name: @"--start-frame")
    {
        Description = @"Image to video: the first frame of the video, an http(s) URL or base64. Cannot be sent together with `references`.",
    };

    private static Option<global::System.Collections.Generic.IList<global::BlackForestLabs.Flux31VideoReference>?> References { get; } = new(
        name: @"--references")
    {
        Description = @"Reference to video: 1 to 8 references, each {type: image | video | audio, url (http(s)) or base64}; image and audio up to 20 MB, video up to 50 MB. Labelled IMAGE_n / VIDEO_n / AUDIO_n by their order within a type, for the prompt to refer to. Cannot be sent together with `start_frame`.",
    };

    private static Option<global::BlackForestLabs.AnyOf<global::BlackForestLabs.Flux31VideoInputsAspectRatio?, string>?> AspectRatio { get; } = new(
        name: @"--aspect-ratio")
    {
        Description = @"Output aspect ratio. `auto` lets the harness choose from the prompt and any inputs.",
    };

    private static Option<global::BlackForestLabs.AnyOf<int?, string>?> Duration { get; } = new(
        name: @"--duration")
    {
        Description = @"Video duration in whole seconds, 5 to 20. `auto` lets the harness choose from the prompt and any inputs.",
    };

    private static Option<global::BlackForestLabs.Flux31VideoInputsResolution?> Resolution { get; } = new(
        name: @"--resolution")
    {
        Description = @"Video resolution class: `hd`, or `fhd`/`qhd`/`uhd` for a higher-resolution result finished by the video upsampler.",
    };

    private static Option<string?> Version { get; } = new(
        name: @"--version")
    {
        Description = @"Endpoint version. `latest` serves the current release.",
    };

    private static Option<int?> SafetyTolerance { get; } = new(
        name: @"--safety-tolerance")
    {
        Description = @"Harm moderation tolerance from 0 to 6, with 0 the strictest. Without an approved organization moderation policy the maximum is 4.",
    };

    private static Option<string?> WebhookUrl { get; } = new(
        name: @"--webhook-url")
    {
        Description = @"URL to receive webhook notifications",
    };

    private static Option<string?> WebhookSecret { get; } = new(
        name: @"--webhook-secret")
    {
        Description = @"Sent back as the X-Webhook-Secret header of the webhook call.",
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
        var command = new Command(commandName ?? @"flux31-video-v1-flux31-video-post", @"Generate a video with FLUX 3.1.
Submits a video generation task to FLUX 3.1. The task follows from the inputs: text to video with no media, image to video with `start_frame`, or reference to video with `references` (images, videos and audio); not both. `mode` is fast or quality.");
                        command.Options.Add(User);
                        command.Options.Add(Prompt);
                        command.Options.Add(Mode);
                        command.Options.Add(StartFrame);
                        command.Options.Add(References);
                        command.Options.Add(AspectRatio);
                        command.Options.Add(Duration);
                        command.Options.Add(Resolution);
                        command.Options.Add(Version);
                        command.Options.Add(SafetyTolerance);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::BlackForestLabs.Flux31VideoInputs>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::BlackForestLabs.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var user = CliRuntime.WasSpecified(parseResult, User) ? parseResult.GetValue(User) : (__requestBase is { } __UserBaseValue ? __UserBaseValue.User : default);
                        var prompt = parseResult.GetRequiredValue(Prompt);
                        var mode = CliRuntime.WasSpecified(parseResult, Mode) ? parseResult.GetValue(Mode) : (__requestBase is { } __ModeBaseValue ? __ModeBaseValue.Mode : default);
                        var startFrame = CliRuntime.WasSpecified(parseResult, StartFrame) ? parseResult.GetValue(StartFrame) : (__requestBase is { } __StartFrameBaseValue ? __StartFrameBaseValue.StartFrame : default);
                        var references = CliRuntime.WasSpecified(parseResult, References) ? parseResult.GetValue(References) : (__requestBase is { } __ReferencesBaseValue ? __ReferencesBaseValue.References : default);
                        var aspectRatio = CliRuntime.WasSpecified(parseResult, AspectRatio) ? parseResult.GetValue(AspectRatio) : (__requestBase is { } __AspectRatioBaseValue ? __AspectRatioBaseValue.AspectRatio : default);
                        var duration = CliRuntime.WasSpecified(parseResult, Duration) ? parseResult.GetValue(Duration) : (__requestBase is { } __DurationBaseValue ? __DurationBaseValue.Duration : default);
                        var resolution = CliRuntime.WasSpecified(parseResult, Resolution) ? parseResult.GetValue(Resolution) : (__requestBase is { } __ResolutionBaseValue ? __ResolutionBaseValue.Resolution : default);
                        var version = CliRuntime.WasSpecified(parseResult, Version) ? parseResult.GetValue(Version) : (__requestBase is { } __VersionBaseValue ? __VersionBaseValue.Version : default);
                        var safetyTolerance = CliRuntime.WasSpecified(parseResult, SafetyTolerance) ? parseResult.GetValue(SafetyTolerance) : (__requestBase is { } __SafetyToleranceBaseValue ? __SafetyToleranceBaseValue.SafetyTolerance : default);
                        var webhookUrl = CliRuntime.WasSpecified(parseResult, WebhookUrl) ? parseResult.GetValue(WebhookUrl) : (__requestBase is { } __WebhookUrlBaseValue ? __WebhookUrlBaseValue.WebhookUrl : default);
                        var webhookSecret = CliRuntime.WasSpecified(parseResult, WebhookSecret) ? parseResult.GetValue(WebhookSecret) : (__requestBase is { } __WebhookSecretBaseValue ? __WebhookSecretBaseValue.WebhookSecret : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Models.Flux31VideoV1Flux31VideoPostAsync(
                                    user: user,
                                    prompt: prompt,
                                    mode: mode,
                                    startFrame: startFrame,
                                    references: references,
                                    aspectRatio: aspectRatio,
                                    duration: duration,
                                    resolution: resolution,
                                    version: version,
                                    safetyTolerance: safetyTolerance,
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