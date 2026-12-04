
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// Speed and quality trade-off.<br/>
    /// Default Value: quality
    /// </summary>
    public enum Flux31ImageInputsMode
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
    public static class Flux31ImageInputsModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Flux31ImageInputsMode value)
        {
            return value switch
            {
                Flux31ImageInputsMode.Fast => "fast",
                Flux31ImageInputsMode.Quality => "quality",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Flux31ImageInputsMode? ToEnum(string value)
        {
            return value switch
            {
                "fast" => Flux31ImageInputsMode.Fast,
                "quality" => Flux31ImageInputsMode.Quality,
                _ => null,
            };
        }
    }
}