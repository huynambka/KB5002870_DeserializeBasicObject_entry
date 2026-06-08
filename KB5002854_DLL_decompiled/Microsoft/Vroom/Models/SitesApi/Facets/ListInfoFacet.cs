using System.Runtime.Serialization;
using Microsoft.Vroom.Models.Attributes;

namespace Microsoft.Vroom.Models.SitesApi.Facets;

[ComplexType]
[DataContract(Name = "listInfo", Namespace = "oneDrive")]
public class ListInfoFacet : VroomObject
{
	[DataMember(Name = "contentTypesEnabled")]
	public bool ContentTypesEnabled { get; set; }

	[DataMember(Name = "hidden")]
	public bool Hidden { get; set; }

	[DataMember(Name = "template")]
	public string Template { get; set; }
}
