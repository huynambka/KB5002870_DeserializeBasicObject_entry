using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class Location
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "altitude", EmitDefaultValue = false)]
	public double? Altitude { get; set; }

	[DataMember(Name = "latitude", EmitDefaultValue = false)]
	public double? Latitude { get; set; }

	[DataMember(Name = "longitude", EmitDefaultValue = false)]
	public double? Longitude { get; set; }
}
