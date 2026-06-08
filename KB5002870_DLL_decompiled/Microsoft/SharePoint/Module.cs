using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class Module
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "module")]
	public string Name { get; set; }

	[DataMember(Name = "version")]
	public int Version { get; set; }
}
