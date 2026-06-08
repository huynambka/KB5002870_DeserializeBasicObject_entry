using System.Runtime.Serialization;
using Microsoft.Vroom.Models.SharePoint;

namespace Microsoft.Vroom.Models.Facets;

[Caml("MediaServiceMetadata")]
[DataContract(Name = "mediaService", Namespace = "oneDrive")]
public class MediaServiceFacet : CustomFacet
{
	[DataMember]
	public string Metadata { get; set; }

	public MediaServiceFacet()
	{
		((Facet)this).Name = "mediaService";
	}
}
