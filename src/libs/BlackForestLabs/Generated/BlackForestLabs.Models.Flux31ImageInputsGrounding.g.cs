
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// Web lookups for reference images and facts. `auto`: the model decides per request. `force`: always look things up. `off`: never look anything up.<br/>
    /// Default Value: off
    /// </summary>
    public enum Flux31ImageInputsGrounding
    {
        /// <summary>
        /// the model decides per request. `force`: always look things up. `off`: never look anything up.
        /// </summary>
        Auto,
        /// <summary>
        /// the model decides per request. `force`: always look things up. `off`: never look anything up.
        /// </summary>
        Force,
        /// <summary>
        /// the model decides per request. `force`: always look things up. `off`: never look anything up.
        /// </summary>
        Off,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class Flux31ImageInputsGroundingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Flux31ImageInputsGrounding value)
        {
            return value switch
            {
                Flux31ImageInputsGrounding.Auto => "auto",
                Flux31ImageInputsGrounding.Force => "force",
                Flux31ImageInputsGrounding.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Flux31ImageInputsGrounding? ToEnum(string value)
        {
            return value switch
            {
                "auto" => Flux31ImageInputsGrounding.Auto,
                "force" => Flux31ImageInputsGrounding.Force,
                "off" => Flux31ImageInputsGrounding.Off,
                _ => null,
            };
        }
    }
}