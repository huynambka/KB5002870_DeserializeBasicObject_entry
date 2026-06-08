using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Portal;

[DataContract(Name = "HybridInternalSuiteData")]
internal class HybridInternalSuiteData
{
	[DataMember]
	public string NavBarDataHybrid { get; set; }

	[DataMember]
	public string ExtensionData { get; set; }
}
