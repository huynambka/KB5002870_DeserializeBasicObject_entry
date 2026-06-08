using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class TextEntity
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "entityType")]
	public string EntityType { get; set; }

	[DataMember(Name = "text")]
	public string Text { get; set; }
}
