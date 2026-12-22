#nullable enable

using System.CommandLine;

namespace BlackForestLabs.CLI.Commands;

internal sealed record Flux3VideoUpscaleInputsOptionSet(
    Option<string?> User,
                     Option<string> InputVideo,
                     Option<string?> Prompt,
                     Option<int?> Creativity,
                     Option<double?> UpscaleFactor,
                     Option<int?> SafetyTolerance,
                     Option<string?> WebhookUrl,
                     Option<string?> WebhookSecret)
{
    public static Flux3VideoUpscaleInputsOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new Flux3VideoUpscaleInputsOptionSet(
                        User: new Option<string?>($"--{normalizedPrefix}user")
                {
                    Description = @"Opaque identifier for the end user supplied by the calling platform.",
                },
                InputVideo: new Option<string>($"--{normalizedPrefix}input-video")
                {
                    Description = @"The clip to upscale: base64-encoded mp4 (max 50MB) or an http(s) URL. The output keeps the clip's own frames and frame rate up to 30 fps; a faster clip keeps every second frame (or every nth), so 50 fps comes back at 25 fps and 60 fps at 30 fps. Clips up to 60 seconds are upscaled whole; a clip slightly over 60 seconds is upscaled up to that mark, and one well over is rejected. At most 2560x1440 (3.7 megapixels) per frame: this endpoint upscales toward 4K, so downscale a larger source before submitting it.",
                    Required = true,
                },
                Prompt: new Option<string?>($"--{normalizedPrefix}prompt")
                {
                    Description = @"Optional description of the clip's content, steering the enhanced detail. Describe the scene in full sentences: creative mode skips phrases of three words or fewer and anything about sound. Leave empty for a neutral upscale.",
                },
                Creativity: new Option<int?>($"--{normalizedPrefix}creativity")
                {
                    Description = @"Upscale behavior: 0 preserves the source precisely; 1 allows creative detail enhancement.",
                },
                UpscaleFactor: new Option<double?>($"--{normalizedPrefix}upscale-factor")
                {
                    Description = @"Output scaling relative to the source resolution: 1 to 5 in creative mode, 1 to 3 in precise mode; 1 refines the clip at its own size. The output preserves the source aspect ratio and is capped at a 13.75 MP frame, so a source too large for the requested factor is upscaled by less (a 720p source reaches about 3.9x).",
                },
                SafetyTolerance: new Option<int?>($"--{normalizedPrefix}safety-tolerance")
                {
                    Description = @"Harm moderation tolerance from 0 to 6, with 0 the strictest. Without an approved organization moderation policy the maximum is 4.",
                },
                WebhookUrl: new Option<string?>($"--{normalizedPrefix}webhook-url")
                {
                    Description = @"URL to receive the result callback.",
                },
                WebhookSecret: new Option<string?>($"--{normalizedPrefix}webhook-secret")
                {
                    Description = @"Secret echoed in the webhook signature header.",
                }
        );
    }
}