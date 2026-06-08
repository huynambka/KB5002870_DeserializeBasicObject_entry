using System;
using System.Runtime.Serialization;
using Microsoft.Vroom.Models.SharePoint;

namespace Microsoft.Vroom.Models.Facets;

[Caml("_ComplianceTagWrittenTime")]
[DataContract(Name = "compliance", Namespace = "oneDrive")]
public class ComplianceFacet : CustomFacet
{
	[DataMember]
	public DateTimeOffset? TagWrittenTime { get; set; }

	public ComplianceFacet()
	{
		((Facet)this).Name = "compliance";
	}
}
