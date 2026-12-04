
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// Output image format.<br/>
    /// Default Value: jpeg
    /// </summary>
    public enum Flux31ImageInputsOutputFormat
    {
        /// <summary>
        ///
        /// </summary>
        Jpeg,
        /// <summary>
        ///
        /// </summary>
        Png,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class Flux31ImageInputsOutputFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Flux31ImageInputsOutputFormat value)
        {
            return value switch
            {
                Flux31ImageInputsOutputFormat.Jpeg => "jpeg",
                Flux31ImageInputsOutputFormat.Png => "png",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Flux31ImageInputsOutputFormat? ToEnum(string value)
        {
            return value switch
            {
                "jpeg" => Flux31ImageInputsOutputFormat.Jpeg,
                "png" => Flux31ImageInputsOutputFormat.Png,
                _ => null,
            };
        }
    }
}