using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class PhotoHeuristics
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "adultImageLikelihood")]
	public float? AdultImageLikelihood { get; set; }

	[DataMember(Name = "blur")]
	public float? Blur { get; set; }

	[DataMember(Name = "brightness")]
	public float? Brightness { get; set; }

	[DataMember(Name = "contrast")]
	public float? Contrast { get; set; }

	[DataMember(Name = "photoDnaHash")]
	public byte[] PhotoDnaHash { get; set; }

	[DataMember(Name = "score")]
	public float? Score { get; set; }

	[DataMember(Name = "sharpness")]
	public float? Sharpness { get; set; }

	[DataMember(Name = "simplicity")]
	public float? Simplicity { get; set; }

	[DataMember(Name = "status")]
	public string Status { get; set; }
}
