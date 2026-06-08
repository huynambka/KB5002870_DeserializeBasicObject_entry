using System.Runtime.Serialization;

namespace Microsoft.Vroom.Models.Facets;

[DataContract(Name = "sharepointIds", Namespace = "oneDrive")]
public class SharepointIdFacet : CustomFacet
{
	[DataMember]
	public string ListId { get; set; }

	[DataMember]
	public string ListItemId { get; set; }

	[DataMember]
	public string ListItemUniqueId { get; set; }

	[DataMember]
	public string SiteId { get; set; }

	[DataMember]
	public string SiteUrl { get; set; }

	[DataMember]
	public string SyncResourceId { get; set; }

	[DataMember]
	public string TenantDisplayName { get; set; }

	[DataMember]
	public string TenantId { get; set; }

	[DataMember]
	public string WebId { get; set; }

	public SharepointIdFacet()
	{
		((Facet)this).Name = "sharepointIds";
	}
}
