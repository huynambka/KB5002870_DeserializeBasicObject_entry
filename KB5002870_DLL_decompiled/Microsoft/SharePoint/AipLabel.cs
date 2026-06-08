using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class AipLabel
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "name")]
	public string Name { get; set; }

	[DataMember(Name = "flags")]
	public int Flags { get; set; }

	[DataMember]
	public string UserEmail { get; set; }

	[DataMember]
	public DateTime LabelWrittenTime { get; set; }
}
