using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class ImageCaption
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "caption")]
	public string Caption { get; set; }

	[DataMember(Name = "confidence")]
	public double Confidence { get; set; }
}
