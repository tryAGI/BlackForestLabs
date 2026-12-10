
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// image, video or audio.
    /// </summary>
    public enum Flux31VideoReferenceType
    {
        /// <summary>
        ///
        /// </summary>
        Audio,
        /// <summary>
        ///
        /// </summary>
        Image,
        /// <summary>
        ///
        /// </summary>
        Video,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class Flux31VideoReferenceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Flux31VideoReferenceType value)
        {
            return value switch
            {
                Flux31VideoReferenceType.Audio => "audio",
                Flux31VideoReferenceType.Image => "image",
                Flux31VideoReferenceType.Video => "video",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Flux31VideoReferenceType? ToEnum(string value)
        {
            return value switch
            {
                "audio" => Flux31VideoReferenceType.Audio,
                "image" => Flux31VideoReferenceType.Image,
                "video" => Flux31VideoReferenceType.Video,
                _ => null,
            };
        }
    }
}