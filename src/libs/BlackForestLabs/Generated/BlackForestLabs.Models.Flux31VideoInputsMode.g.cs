
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// Speed and quality trade-off.<br/>
    /// Default Value: quality
    /// </summary>
    public enum Flux31VideoInputsMode
    {
        /// <summary>
        ///
        /// </summary>
        Fast,
        /// <summary>
        ///
        /// </summary>
        Quality,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class Flux31VideoInputsModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Flux31VideoInputsMode value)
        {
            return value switch
            {
                Flux31VideoInputsMode.Fast => "fast",
                Flux31VideoInputsMode.Quality => "quality",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Flux31VideoInputsMode? ToEnum(string value)
        {
            return value switch
            {
                "fast" => Flux31VideoInputsMode.Fast,
                "quality" => Flux31VideoInputsMode.Quality,
                _ => null,
            };
        }
    }
}