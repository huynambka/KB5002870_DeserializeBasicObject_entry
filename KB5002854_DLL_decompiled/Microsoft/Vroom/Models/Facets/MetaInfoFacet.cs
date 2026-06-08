using System.Runtime.Serialization;
using Microsoft.Vroom.Models.SharePoint;

namespace Microsoft.Vroom.Models.Facets;

[Caml("MetaInfo")]
[DataContract(Name = "metaInfo", Namespace = "oneDrive")]
public class MetaInfoFacet : CustomFacet
{
	[DataMember]
	public string MetaInfo { get; set; }

	public MetaInfoFacet()
	{
		((Facet)this).Name = "metaInfo";
	}
}
