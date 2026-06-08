using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class Video
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "encodingBitrate", EmitDefaultValue = false)]
	public uint? EncodingBitrate { get; set; }

	[DataMember(Name = "fourCC", EmitDefaultValue = false)]
	public string FourCC { get; set; }

	[DataMember(Name = "frameHeight", EmitDefaultValue = false)]
	public uint? FrameHeight { get; set; }

	[DataMember(Name = "frameRate", EmitDefaultValue = false)]
	public uint? FrameRate { get; set; }

	[DataMember(Name = "frameWidth", EmitDefaultValue = false)]
	public uint? FrameWidth { get; set; }

	[DataMember(Name = "manifestMetadata", EmitDefaultValue = false)]
	public string ManifestMetadata { get; set; }
}
