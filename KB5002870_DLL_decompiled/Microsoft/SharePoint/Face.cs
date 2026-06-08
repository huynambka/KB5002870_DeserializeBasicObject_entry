using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class Face
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "estimatedAge", EmitDefaultValue = false)]
	public float? EstimatedAge { get; set; }

	[DataMember(Name = "estimatedGender", EmitDefaultValue = false)]
	public string EstimatedGender { get; set; }

	[DataMember(Name = "estimatedGenderConfidence", EmitDefaultValue = false)]
	public float? EstimatedGenderConfidence { get; set; }

	[DataMember(Name = "features", EmitDefaultValue = false)]
	public byte[] Features { get; set; }

	[DataMember(Name = "score", EmitDefaultValue = false)]
	public float Score { get; set; }
}
