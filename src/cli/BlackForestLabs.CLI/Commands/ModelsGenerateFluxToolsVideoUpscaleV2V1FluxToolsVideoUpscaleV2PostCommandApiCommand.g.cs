#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace BlackForestLabs.CLI.Commands;

internal static partial class ModelsGenerateFluxToolsVideoUpscaleV2V1FluxToolsVideoUpscaleV2PostCommandApiCommand
{
    private static Option<string?> User { get; } = new(
        name: @"--user")
    {
        Description = @"Opaque identifier for the end user supplied by the calling platform.",
    };

    private static Option<string> InputVideo { get; } = new(
        name: @"--input-video")
    {
        Description = @"The clip to upscale: base64-encoded mp4 (max 50MB) or an http(s) URL. The output keeps the clip's own frames and frame rate up to 30 fps; a faster clip keeps every second frame (or every nth), so 50 fps comes back at 25 fps and 60 fps at 30 fps. Clips up to 60 seconds are upscaled whole; a clip slightly over 60 seconds is upscaled up to that mark, and one well over is rejected. At most 2560x1440 (3.7 megapixels) per frame: this endpoint upscales toward 4K, so downscale a larger source before submitting it.",
        Required = true,
    };

    private static Option<string?> Prompt { get; } = new(
        name: @"--prompt")
    {
        Description = @"Optional description of the clip's content, steering the enhanced detail in precise mode. Creative mode always upscales with its own neutral instruction.",
    };

    private static Option<int?> Creativity { get; } = new(
        name: @"--creativity")
    {
        Description = @"Upscale behavior: 0 preserves the source precisely; 1 allows creative detail enhancement.",
    };

    private static Option<double?> UpscaleFactor { get; } = new(
        name: @"--upscale-factor")
    {
        Description = @"Output scaling relative to the source resolution: 1 to 5 in creative mode, 1 to 3 in precise mode; 1 refines the clip at its own size. The output preserves the source aspect ratio and is capped at a 13.75 MP frame, so a source too large for the requested factor is upscaled by less (a 720p source reaches about 3.9x).",
    };

    private static Option<int?> SafetyTolerance { get; } = new(
        name: @"--safety-tolerance")
    {
        Description = @"Harm moderation tolerance from 0 to 6, with 0 the strictest. Without an approved organization moderation policy the maximum is 4.",
    };

    private static Option<string?> WebhookUrl { get; } = new(
        name: @"--webhook-url")
    {
        Description = @"URL to receive the result callback.",
    };

    private static Option<string?> WebhookSecret { get; } = new(
        name: @"--webhook-secret")
    {
        Description = @"Secret echoed in the webhook signature header.",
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
        var command = new Command(commandName ?? @"generate-flux-tools-video-upscale-v2-v1-flux-tools-video-upscale-v2-post", @"Upscale a video with FLUX 3 (v2).
Submits a video upscaling task: 1x-5x super-resolution of the source clip, up to 3x in precise mode (up to 2560x1440 in, 13.75 MP output frames), at its own frame rate up to 30 fps, for clips up to 60 seconds; clips well past 60 seconds are rejected. Choose between creative detail enhancement (1) and precise, source-faithful upscaling (0).");
                        command.Options.Add(User);
                        command.Options.Add(InputVideo);
                        command.Options.Add(Prompt);
                        command.Options.Add(Creativity);
                        command.Options.Add(UpscaleFactor);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::BlackForestLabs.Flux3VideoUpscaleV2Inputs>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::BlackForestLabs.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var user = CliRuntime.WasSpecified(parseResult, User) ? parseResult.GetValue(User) : (__requestBase is { } __UserBaseValue ? __UserBaseValue.User : default);
                        var inputVideo = parseResult.GetRequiredValue(InputVideo);
                        var prompt = CliRuntime.WasSpecified(parseResult, Prompt) ? parseResult.GetValue(Prompt) : (__requestBase is { } __PromptBaseValue ? __PromptBaseValue.Prompt : default);
                        var creativity = CliRuntime.WasSpecified(parseResult, Creativity) ? parseResult.GetValue(Creativity) : (__requestBase is { } __CreativityBaseValue ? __CreativityBaseValue.Creativity : default);
                        var upscaleFactor = CliRuntime.WasSpecified(parseResult, UpscaleFactor) ? parseResult.GetValue(UpscaleFactor) : (__requestBase is { } __UpscaleFactorBaseValue ? __UpscaleFactorBaseValue.UpscaleFactor : default);
                        var safetyTolerance = CliRuntime.WasSpecified(parseResult, SafetyTolerance) ? parseResult.GetValue(SafetyTolerance) : (__requestBase is { } __SafetyToleranceBaseValue ? __SafetyToleranceBaseValue.SafetyTolerance : default);
                        var webhookUrl = CliRuntime.WasSpecified(parseResult, WebhookUrl) ? parseResult.GetValue(WebhookUrl) : (__requestBase is { } __WebhookUrlBaseValue ? __WebhookUrlBaseValue.WebhookUrl : default);
                        var webhookSecret = CliRuntime.WasSpecified(parseResult, WebhookSecret) ? parseResult.GetValue(WebhookSecret) : (__requestBase is { } __WebhookSecretBaseValue ? __WebhookSecretBaseValue.WebhookSecret : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Models.GenerateFluxToolsVideoUpscaleV2V1FluxToolsVideoUpscaleV2PostAsync(
                                    user: user,
                                    inputVideo: inputVideo,
                                    prompt: prompt,
                                    creativity: creativity,
                                    upscaleFactor: upscaleFactor,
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