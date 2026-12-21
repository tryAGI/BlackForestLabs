
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace BlackForestLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AsyncResponse? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AsyncWebhookResponse? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.CreditsResponse? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.DeleteFinetuneInputs? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.DeleteFinetuneResponse? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.FinetuneDetailResponse? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.FinetuneFluxUltraInput? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.OutputFormat? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux2DeblurInputs? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux2EraseInputs? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux2FlexInputs? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux2Inputs? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux2KleinInputs? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux2KleinTryonInputs? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31BoundingBox? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31ImageInputs? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<string, global::System.Collections.Generic.IList<string>>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31ImageInputsAspectRatio? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31ImageInputsResolution? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31ImageInputsGrounding? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::BlackForestLabs.Flux31BoundingBox>? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31ImageInputsMode? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31ImageInputsOutputFormat? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31VideoInputs? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31VideoInputsMode? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::BlackForestLabs.Flux31VideoReference>? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31VideoReference? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<global::BlackForestLabs.Flux31VideoInputsAspectRatio?, string>? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31VideoInputsAspectRatio? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<int?, string>? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31VideoInputsResolution? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux31VideoReferenceType? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3ImageInputs? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<global::BlackForestLabs.Flux3ImageInputsAspectRatio?, string>? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3ImageInputsAspectRatio? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3ImageInputsResolution? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3ImageKleinInputs? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<global::BlackForestLabs.Flux3ImageKleinInputsAspectRatio?, string>? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3ImageKleinInputsAspectRatio? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3ImageKleinInputsResolution? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3ImageKleinInputsOutputFormat? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoDraftEnhanceInputs? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoDraftEnhanceInputsResolution? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoI2VInputs? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<global::BlackForestLabs.Flux3VideoI2VInputsAspectRatio?, string>? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoI2VInputsAspectRatio? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoI2VInputsResolution? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<string, global::System.Collections.Generic.IList<global::BlackForestLabs.AnyOf<double?, string>>, global::System.Collections.Generic.IList<string>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::BlackForestLabs.AnyOf<double?, string>>>>? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::BlackForestLabs.AnyOf<double?, string>>? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<double?, string>? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::BlackForestLabs.AnyOf<double?, string>>>? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoInputsBody? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoT2VInputs? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoV2VInputs? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoInputsBodyDiscriminator? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoInputsBodyDiscriminatorMode? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<global::BlackForestLabs.Flux3VideoT2VInputsAspectRatio?, string>? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoT2VInputsAspectRatio? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoT2VInputsResolution? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoUpscaleInputs? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoUpscaleV2Inputs? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<global::BlackForestLabs.Flux3VideoV2VInputsAspectRatio?, string>? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoV2VInputsAspectRatio? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoV2VInputsResolution? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.Flux3VideoVE2VNamedInputs? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.FluxDevInputs? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.FluxKontextProInputs? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.FluxOutpaintingInputs? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.FluxOutpaintingInputsMode? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.FluxPro11Inputs? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.FluxProExpandInputs? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.FluxProFillInputs? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.FluxUltraInput? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.HTTPValidationError? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::BlackForestLabs.ValidationError>? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.ValidationError? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.MyFinetunesResponse? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.ResultResponse? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.StatusResponse? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.SettledCostResultResponse? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::BlackForestLabs.AnyOf<string, int?>>? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<string, int?>? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<global::BlackForestLabs.AsyncResponse, global::BlackForestLabs.AsyncWebhookResponse>? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<global::BlackForestLabs.SettledCostResultResponse, global::BlackForestLabs.ResultResponse>? Type91 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<string, global::System.Collections.Generic.List<string>>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::BlackForestLabs.Flux31BoundingBox>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::BlackForestLabs.Flux31VideoReference>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::BlackForestLabs.AnyOf<string, global::System.Collections.Generic.List<global::BlackForestLabs.AnyOf<double?, string>>, global::System.Collections.Generic.List<string>, global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::BlackForestLabs.AnyOf<double?, string>>>>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::BlackForestLabs.AnyOf<double?, string>>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::BlackForestLabs.AnyOf<double?, string>>>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::BlackForestLabs.ValidationError>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::BlackForestLabs.AnyOf<string, int?>>? ListType10 { get; set; }
    }
}