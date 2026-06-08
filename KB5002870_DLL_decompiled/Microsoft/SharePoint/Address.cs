using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

public class Address
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "address", EmitDefaultValue = false)]
	public string EnglishAddress { get; set; }

	[DataMember(Name = "localizedAddress", EmitDefaultValue = false)]
	public string LocalizedAddress { get; set; }

	[IgnoreDataMember]
	public string SearchableAddress { get; set; }
}
