using System.Runtime.Serialization;
using Microsoft.Vroom.Models.Attributes;

namespace Microsoft.Vroom.Models.SitesApi.Facets;

[ComplexType]
[DataContract(Name = "contentTypeFacet", Namespace = "oneDrive")]
public class ContentTypeReferenceFacet : VroomObject
{
	[DataMember(Name = "id")]
	public string Id { get; set; }
}
