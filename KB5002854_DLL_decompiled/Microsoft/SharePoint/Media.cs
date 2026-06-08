using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[DataContract]
public class Media
{
	[JsonExtensionData]
	public Dictionary<string, object> AdditionalProperties { get; set; }

	[DataMember(Name = "author", EmitDefaultValue = false)]
	public string[] Author { get; set; }

	[DataMember(Name = "copyright", EmitDefaultValue = false)]
	public string Copyright { get; set; }

	[DataMember(Name = "drm", EmitDefaultValue = false)]
	public bool? Drm { get; set; }

	[DataMember(Name = "duration", EmitDefaultValue = false)]
	public ulong? Duration { get; set; }

	[DataMember(Name = "keywords", EmitDefaultValue = false)]
	public string[] Keywords { get; set; }

	[DataMember(Name = "rating", EmitDefaultValue = false)]
	public uint? Rating { get; set; }

	[DataMember(Name = "title", EmitDefaultValue = false)]
	public string Title { get; set; }

	[DataMember(Name = "year", EmitDefaultValue = false)]
	public uint? Year { get; set; }
}
