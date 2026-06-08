using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[DataContract]
public class ReviewItemExtendedProperties
{
	[DataMember]
	public string OriginalItemFullUrl { get; set; }

	[DataMember]
	public string OriginalItemAssetId { get; set; }

	[DataMember]
	public string OriginalItemTagId { get; set; }
}
