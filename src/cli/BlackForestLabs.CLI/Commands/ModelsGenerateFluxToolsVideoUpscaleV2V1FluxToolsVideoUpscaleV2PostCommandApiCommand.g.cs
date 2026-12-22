#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace BlackForestLabs.CLI.Commands;

internal static partial class ModelsGenerateFluxToolsVideoUpscaleV2V1FluxToolsVideoUpscaleV2PostCommandApiCommand
{
    private static readonly Flux3VideoUpscaleInputsOptionSet Flux3VideoUpscaleInputsOptionSetOptions = Flux3VideoUpscaleInputsOptionSet.Create();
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
                        command.Options.Add(Flux3VideoUpscaleInputsOptionSetOptions.User);
                        command.Options.Add(Flux3VideoUpscaleInputsOptionSetOptions.InputVideo);
                        command.Options.Add(Flux3VideoUpscaleInputsOptionSetOptions.Prompt);
                        command.Options.Add(Flux3VideoUpscaleInputsOptionSetOptions.Creativity);
                        command.Options.Add(Flux3VideoUpscaleInputsOptionSetOptions.UpscaleFactor);
                        command.Options.Add(Flux3VideoUpscaleInputsOptionSetOptions.SafetyTolerance);
                        command.Options.Add(Flux3VideoUpscaleInputsOptionSetOptions.WebhookUrl);
                        command.Options.Add(Flux3VideoUpscaleInputsOptionSetOptions.WebhookSecret);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::BlackForestLabs.Flux3VideoUpscaleInputs>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::BlackForestLabs.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);                        var user = CliRuntime.WasSpecified(parseResult, Flux3VideoUpscaleInputsOptionSetOptions.User) ? parseResult.GetValue(Flux3VideoUpscaleInputsOptionSetOptions.User) : (__requestBase is { } __UserBaseValue ? __UserBaseValue.User : default);
                        var inputVideo = parseResult.GetRequiredValue(Flux3VideoUpscaleInputsOptionSetOptions.InputVideo);
                        var prompt = CliRuntime.WasSpecified(parseResult, Flux3VideoUpscaleInputsOptionSetOptions.Prompt) ? parseResult.GetValue(Flux3VideoUpscaleInputsOptionSetOptions.Prompt) : (__requestBase is { } __PromptBaseValue ? __PromptBaseValue.Prompt : default);
                        var creativity = CliRuntime.WasSpecified(parseResult, Flux3VideoUpscaleInputsOptionSetOptions.Creativity) ? parseResult.GetValue(Flux3VideoUpscaleInputsOptionSetOptions.Creativity) : (__requestBase is { } __CreativityBaseValue ? __CreativityBaseValue.Creativity : default);
                        var upscaleFactor = CliRuntime.WasSpecified(parseResult, Flux3VideoUpscaleInputsOptionSetOptions.UpscaleFactor) ? parseResult.GetValue(Flux3VideoUpscaleInputsOptionSetOptions.UpscaleFactor) : (__requestBase is { } __UpscaleFactorBaseValue ? __UpscaleFactorBaseValue.UpscaleFactor : default);
                        var safetyTolerance = CliRuntime.WasSpecified(parseResult, Flux3VideoUpscaleInputsOptionSetOptions.SafetyTolerance) ? parseResult.GetValue(Flux3VideoUpscaleInputsOptionSetOptions.SafetyTolerance) : (__requestBase is { } __SafetyToleranceBaseValue ? __SafetyToleranceBaseValue.SafetyTolerance : default);
                        var webhookUrl = CliRuntime.WasSpecified(parseResult, Flux3VideoUpscaleInputsOptionSetOptions.WebhookUrl) ? parseResult.GetValue(Flux3VideoUpscaleInputsOptionSetOptions.WebhookUrl) : (__requestBase is { } __WebhookUrlBaseValue ? __WebhookUrlBaseValue.WebhookUrl : default);
                        var webhookSecret = CliRuntime.WasSpecified(parseResult, Flux3VideoUpscaleInputsOptionSetOptions.WebhookSecret) ? parseResult.GetValue(Flux3VideoUpscaleInputsOptionSetOptions.WebhookSecret) : (__requestBase is { } __WebhookSecretBaseValue ? __WebhookSecretBaseValue.WebhookSecret : default);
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