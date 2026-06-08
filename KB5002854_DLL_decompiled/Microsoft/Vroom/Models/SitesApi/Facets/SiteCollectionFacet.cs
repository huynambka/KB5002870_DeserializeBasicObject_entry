using System.Runtime.Serialization;
using Microsoft.Vroom.Models.Attributes;

namespace Microsoft.Vroom.Models.SitesApi.Facets;

[ComplexType]
[DataContract(Name = "siteCollection", Namespace = "oneDrive")]
public class SiteCollectionFacet : VroomObject
{
	[DataMember(Name = "hostName")]
	public string HostName { get; set; }
}
