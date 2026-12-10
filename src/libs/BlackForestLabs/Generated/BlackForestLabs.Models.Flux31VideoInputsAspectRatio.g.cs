
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum Flux31VideoInputsAspectRatio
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
        x21_9,
        /// <summary>
        ///
        /// </summary>
        x2_1,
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
        x9_16,
        /// <summary>
        ///
        /// </summary>
        x9_21,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class Flux31VideoInputsAspectRatioExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Flux31VideoInputsAspectRatio value)
        {
            return value switch
            {
                Flux31VideoInputsAspectRatio.x16_9 => "16:9",
                Flux31VideoInputsAspectRatio.x1_1 => "1:1",
                Flux31VideoInputsAspectRatio.x21_9 => "21:9",
                Flux31VideoInputsAspectRatio.x2_1 => "2:1",
                Flux31VideoInputsAspectRatio.x3_4 => "3:4",
                Flux31VideoInputsAspectRatio.x4_3 => "4:3",
                Flux31VideoInputsAspectRatio.x9_16 => "9:16",
                Flux31VideoInputsAspectRatio.x9_21 => "9:21",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Flux31VideoInputsAspectRatio? ToEnum(string value)
        {
            return value switch
            {
                "16:9" => Flux31VideoInputsAspectRatio.x16_9,
                "1:1" => Flux31VideoInputsAspectRatio.x1_1,
                "21:9" => Flux31VideoInputsAspectRatio.x21_9,
                "2:1" => Flux31VideoInputsAspectRatio.x2_1,
                "3:4" => Flux31VideoInputsAspectRatio.x3_4,
                "4:3" => Flux31VideoInputsAspectRatio.x4_3,
                "9:16" => Flux31VideoInputsAspectRatio.x9_16,
                "9:21" => Flux31VideoInputsAspectRatio.x9_21,
                _ => null,
            };
        }
    }
}