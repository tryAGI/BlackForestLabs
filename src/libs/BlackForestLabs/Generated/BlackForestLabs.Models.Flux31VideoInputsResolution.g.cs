
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// Video resolution class: `hd`, or `fhd`/`qhd`/`uhd` for a higher-resolution result finished by the video upsampler.<br/>
    /// Default Value: hd
    /// </summary>
    public enum Flux31VideoInputsResolution
    {
        /// <summary>
        /// `hd`, or `fhd`/`qhd`/`uhd` for a higher-resolution result finished by the video upsampler.
        /// </summary>
        Fhd,
        /// <summary>
        /// `hd`, or `fhd`/`qhd`/`uhd` for a higher-resolution result finished by the video upsampler.
        /// </summary>
        Hd,
        /// <summary>
        /// `hd`, or `fhd`/`qhd`/`uhd` for a higher-resolution result finished by the video upsampler.
        /// </summary>
        Qhd,
        /// <summary>
        /// `hd`, or `fhd`/`qhd`/`uhd` for a higher-resolution result finished by the video upsampler.
        /// </summary>
        Uhd,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class Flux31VideoInputsResolutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Flux31VideoInputsResolution value)
        {
            return value switch
            {
                Flux31VideoInputsResolution.Fhd => "fhd",
                Flux31VideoInputsResolution.Hd => "hd",
                Flux31VideoInputsResolution.Qhd => "qhd",
                Flux31VideoInputsResolution.Uhd => "uhd",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Flux31VideoInputsResolution? ToEnum(string value)
        {
            return value switch
            {
                "fhd" => Flux31VideoInputsResolution.Fhd,
                "hd" => Flux31VideoInputsResolution.Hd,
                "qhd" => Flux31VideoInputsResolution.Qhd,
                "uhd" => Flux31VideoInputsResolution.Uhd,
                _ => null,
            };
        }
    }
}