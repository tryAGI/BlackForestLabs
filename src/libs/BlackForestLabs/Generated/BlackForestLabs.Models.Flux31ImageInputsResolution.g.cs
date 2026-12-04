
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// Output size. `1MP` to `16MP`: megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.<br/>
    /// Default Value: auto
    /// </summary>
    public enum Flux31ImageInputsResolution
    {
        /// <summary>
        ///
        /// </summary>
        x12mp,
        /// <summary>
        /// megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.
        /// </summary>
        x16mp,
        /// <summary>
        /// megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.
        /// </summary>
        x1mp,
        /// <summary>
        /// megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.
        /// </summary>
        x1k,
        /// <summary>
        ///
        /// </summary>
        x2mp,
        /// <summary>
        /// megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.
        /// </summary>
        x2k,
        /// <summary>
        ///
        /// </summary>
        x4mp,
        /// <summary>
        /// megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.
        /// </summary>
        x4k,
        /// <summary>
        ///
        /// </summary>
        x8mp,
        /// <summary>
        /// megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.
        /// </summary>
        Auto,
        /// <summary>
        /// megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.
        /// </summary>
        Fhd,
        /// <summary>
        /// megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.
        /// </summary>
        Hd,
        /// <summary>
        /// megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.
        /// </summary>
        MatchFirstImage,
        /// <summary>
        /// megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.
        /// </summary>
        Qhd,
        /// <summary>
        /// megapixels. `1k` / `2k` / `4k`: the pixels of a 1024 / 2048 / 4096 square. `hd` / `fhd` / `qhd` / `uhd`: 1280x720 / 1920x1080 / 2560x1440 / 3840x2160, which also sets the aspect ratio. `match_first_image`: the first image's pixel count. `auto`: chosen from the prompt. Ignored when `width` and `height` are set.
        /// </summary>
        Uhd,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class Flux31ImageInputsResolutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Flux31ImageInputsResolution value)
        {
            return value switch
            {
                Flux31ImageInputsResolution.x12mp => "12MP",
                Flux31ImageInputsResolution.x16mp => "16MP",
                Flux31ImageInputsResolution.x1mp => "1MP",
                Flux31ImageInputsResolution.x1k => "1k",
                Flux31ImageInputsResolution.x2mp => "2MP",
                Flux31ImageInputsResolution.x2k => "2k",
                Flux31ImageInputsResolution.x4mp => "4MP",
                Flux31ImageInputsResolution.x4k => "4k",
                Flux31ImageInputsResolution.x8mp => "8MP",
                Flux31ImageInputsResolution.Auto => "auto",
                Flux31ImageInputsResolution.Fhd => "fhd",
                Flux31ImageInputsResolution.Hd => "hd",
                Flux31ImageInputsResolution.MatchFirstImage => "match_first_image",
                Flux31ImageInputsResolution.Qhd => "qhd",
                Flux31ImageInputsResolution.Uhd => "uhd",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Flux31ImageInputsResolution? ToEnum(string value)
        {
            return value switch
            {
                "12MP" => Flux31ImageInputsResolution.x12mp,
                "16MP" => Flux31ImageInputsResolution.x16mp,
                "1MP" => Flux31ImageInputsResolution.x1mp,
                "1k" => Flux31ImageInputsResolution.x1k,
                "2MP" => Flux31ImageInputsResolution.x2mp,
                "2k" => Flux31ImageInputsResolution.x2k,
                "4MP" => Flux31ImageInputsResolution.x4mp,
                "4k" => Flux31ImageInputsResolution.x4k,
                "8MP" => Flux31ImageInputsResolution.x8mp,
                "auto" => Flux31ImageInputsResolution.Auto,
                "fhd" => Flux31ImageInputsResolution.Fhd,
                "hd" => Flux31ImageInputsResolution.Hd,
                "match_first_image" => Flux31ImageInputsResolution.MatchFirstImage,
                "qhd" => Flux31ImageInputsResolution.Qhd,
                "uhd" => Flux31ImageInputsResolution.Uhd,
                _ => null,
            };
        }
    }
}