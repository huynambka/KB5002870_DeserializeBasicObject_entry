using System.Runtime.Serialization;
using Microsoft.Vroom.Models.Attributes;
using Microsoft.Vroom.Models.SitesApi.Facets;

namespace Microsoft.Vroom.Models.SitesApi;

[DataContract(Name = "listItem", Namespace = "oneDrive")]
[EntityType]
public class ListItem : BaseItem
{
	[DataMember(Name = "analytics")]
	public ItemAnalytics ItemAnalytics { get; set; }

	[DataMember(Name = "contentType")]
	public ContentTypeReferenceFacet ContentType { get; set; }

	[DataMember(Name = "driveItem")]
	public Item DriveItem { get; set; }
}
