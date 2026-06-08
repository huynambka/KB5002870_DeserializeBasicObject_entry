using System.Runtime.Serialization;
using Microsoft.Vroom.Models.Attributes;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.SitesApi.Facets;

namespace Microsoft.Vroom.Models.SitesApi;

[DataContract(Name = "site", Namespace = "oneDrive")]
[EntitySetName("sites")]
[EntityType]
public class Site : BaseItem
{
	[DataMember(Name = "analytics")]
	public ItemAnalytics ItemAnalytics { get; set; }

	[Contained]
	[DataMember(Name = "items")]
	public ListItemsFacet Items { get; set; }

	[Contained]
	[DataMember(Name = "lists")]
	public ListsFacet Lists { get; set; }

	[DataMember(Name = "siteCollection")]
	public SiteCollectionFacet SiteCollection { get; set; }

	[DataMember(Name = "root")]
	public RootFacet Root { get; set; }

	[DataMember(Name = "title")]
	public string Title { get; set; }
}
