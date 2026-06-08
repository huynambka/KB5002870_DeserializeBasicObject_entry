using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Vroom.Models.Attributes;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.SitesApi.Facets;

namespace Microsoft.Vroom.Models.SitesApi;

[DataContract(Name = "list", Namespace = "oneDrive")]
[EntityType]
public class List : BaseItem
{
	[DataMember(Name = "displayName")]
	public string DisplayName { get; set; }

	[Contained]
	[DataMember(Name = "drives")]
	public IEnumerable<Drive> Drives { get; set; }

	[Contained(SingletonTarget = "drives", SingletonKey = "me")]
	[DataMember(Name = "drive")]
	public Drive Drive { get; set; }

	[Contained]
	[DataMember(Name = "items")]
	public ListItemsFacet Items { get; set; }

	[DataMember(Name = "listInfo")]
	public ListInfoFacet ListInfo { get; set; }

	[DataMember(Name = "system")]
	public SystemFacet System { get; set; }
}
