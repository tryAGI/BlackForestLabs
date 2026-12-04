
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// Output aspect ratio. `auto`: chosen from the prompt. `match_first_image`: the first image's. Ignored when `width` and `height` are set.<br/>
    /// Default Value: auto
    /// </summary>
    public enum Flux31ImageInputsAspectRatio
    {
        /// <summary>
        ///
        /// </summary>
        x16_9,
        /// <summary>
        ///
        /// </summary>
        x1_1,
        /// <summary>
        ///
        /// </summary>
        x1_2,
        /// <summary>
        ///
        /// </summary>
        x21_9,
        /// <summary>
        ///
        /// </summary>
        x2_1,
        /// <summary>
        ///
        /// </summary>
        x2_3,
        /// <summary>
        ///
        /// </summary>
        x3_2,
        /// <summary>
        ///
        /// </summary>
        x3_4,
        /// <summary>
        ///
        /// </summary>
        x4_3,
        /// <summary>
        ///
        /// </summary>
        x4_5,
        /// <summary>
        ///
        /// </summary>
        x5_4,
        /// <summary>
        ///
        /// </summary>
        x5_7,
        /// <summary>
        ///
        /// </summary>
        x7_5,
        /// <summary>
        ///
        /// </summary>
        x9_16,
        /// <summary>
        ///
        /// </summary>
        x9_21,
        /// <summary>
        /// chosen from the prompt. `match_first_image`: the first image's. Ignored when `width` and `height` are set.
        /// </summary>
        Auto,
        /// <summary>
        /// chosen from the prompt. `match_first_image`: the first image's. Ignored when `width` and `height` are set.
        /// </summary>
        MatchFirstImage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class Flux31ImageInputsAspectRatioExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Flux31ImageInputsAspectRatio value)
        {
            return value switch
            {
                Flux31ImageInputsAspectRatio.x16_9 => "16:9",
                Flux31ImageInputsAspectRatio.x1_1 => "1:1",
                Flux31ImageInputsAspectRatio.x1_2 => "1:2",
                Flux31ImageInputsAspectRatio.x21_9 => "21:9",
                Flux31ImageInputsAspectRatio.x2_1 => "2:1",
                Flux31ImageInputsAspectRatio.x2_3 => "2:3",
                Flux31ImageInputsAspectRatio.x3_2 => "3:2",
                Flux31ImageInputsAspectRatio.x3_4 => "3:4",
                Flux31ImageInputsAspectRatio.x4_3 => "4:3",
                Flux31ImageInputsAspectRatio.x4_5 => "4:5",
                Flux31ImageInputsAspectRatio.x5_4 => "5:4",
                Flux31ImageInputsAspectRatio.x5_7 => "5:7",
                Flux31ImageInputsAspectRatio.x7_5 => "7:5",
                Flux31ImageInputsAspectRatio.x9_16 => "9:16",
                Flux31ImageInputsAspectRatio.x9_21 => "9:21",
                Flux31ImageInputsAspectRatio.Auto => "auto",
                Flux31ImageInputsAspectRatio.MatchFirstImage => "match_first_image",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Flux31ImageInputsAspectRatio? ToEnum(string value)
        {
            return value switch
            {
                "16:9" => Flux31ImageInputsAspectRatio.x16_9,
                "1:1" => Flux31ImageInputsAspectRatio.x1_1,
                "1:2" => Flux31ImageInputsAspectRatio.x1_2,
                "21:9" => Flux31ImageInputsAspectRatio.x21_9,
                "2:1" => Flux31ImageInputsAspectRatio.x2_1,
                "2:3" => Flux31ImageInputsAspectRatio.x2_3,
                "3:2" => Flux31ImageInputsAspectRatio.x3_2,
                "3:4" => Flux31ImageInputsAspectRatio.x3_4,
                "4:3" => Flux31ImageInputsAspectRatio.x4_3,
                "4:5" => Flux31ImageInputsAspectRatio.x4_5,
                "5:4" => Flux31ImageInputsAspectRatio.x5_4,
                "5:7" => Flux31ImageInputsAspectRatio.x5_7,
                "7:5" => Flux31ImageInputsAspectRatio.x7_5,
                "9:16" => Flux31ImageInputsAspectRatio.x9_16,
                "9:21" => Flux31ImageInputsAspectRatio.x9_21,
                "auto" => Flux31ImageInputsAspectRatio.Auto,
                "match_first_image" => Flux31ImageInputsAspectRatio.MatchFirstImage,
                _ => null,
            };
        }
    }
}