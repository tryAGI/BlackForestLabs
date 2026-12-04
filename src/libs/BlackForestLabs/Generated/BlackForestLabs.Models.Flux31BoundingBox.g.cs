
#nullable enable

namespace BlackForestLabs
{
    /// <summary>
    /// Where one object goes in the output.
    /// </summary>
    public sealed partial class Flux31BoundingBox
    {
        /// <summary>
        /// Name of the object. Default: `obj_N`, N = its position.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Description of the object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("desc")]
        public string? Desc { get; set; }

        /// <summary>
        /// Box in the output: [y_min, x_min, y_max, x_max], 0-1 from the top-left corner.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bbox")]
        public global::System.Collections.Generic.IList<double>? Bbox { get; set; }

        /// <summary>
        /// Edits: `ref_image_N` for an object from input image N, or `target` for a new object. Used with `src_bbox` / `tgt_bbox` instead of `bbox`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from")]
        public string? From { get; set; }

        /// <summary>
        /// Edits: box of the object in its input image, same format as `bbox`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("src_bbox")]
        public global::System.Collections.Generic.IList<double>? SrcBbox { get; set; }

        /// <summary>
        /// Edits: box of the object in the output, same format as `bbox`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tgt_bbox")]
        public global::System.Collections.Generic.IList<double>? TgtBbox { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Flux31BoundingBox" /> class.
        /// </summary>
        /// <param name="id">
        /// Name of the object. Default: `obj_N`, N = its position.
        /// </param>
        /// <param name="desc">
        /// Description of the object.
        /// </param>
        /// <param name="bbox">
        /// Box in the output: [y_min, x_min, y_max, x_max], 0-1 from the top-left corner.
        /// </param>
        /// <param name="from">
        /// Edits: `ref_image_N` for an object from input image N, or `target` for a new object. Used with `src_bbox` / `tgt_bbox` instead of `bbox`.
        /// </param>
        /// <param name="srcBbox">
        /// Edits: box of the object in its input image, same format as `bbox`.
        /// </param>
        /// <param name="tgtBbox">
        /// Edits: box of the object in the output, same format as `bbox`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Flux31BoundingBox(
            string? id,
            string? desc,
            global::System.Collections.Generic.IList<double>? bbox,
            string? from,
            global::System.Collections.Generic.IList<double>? srcBbox,
            global::System.Collections.Generic.IList<double>? tgtBbox)
        {
            this.Id = id;
            this.Desc = desc;
            this.Bbox = bbox;
            this.From = from;
            this.SrcBbox = srcBbox;
            this.TgtBbox = tgtBbox;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Flux31BoundingBox" /> class.
        /// </summary>
        public Flux31BoundingBox()
        {
        }

    }
}