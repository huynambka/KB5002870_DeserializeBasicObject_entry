using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

[DataContract]
internal class AadGraphProvisionedPlan
{
	[DataMember(Name = "capabilityStatus")]
	public string CapabilityStatus { get; set; }

	[DataMember(Name = "provisioningStatus")]
	public string ProvisioningStatus { get; set; }

	[DataMember(Name = "service")]
	public string Service { get; set; }
}
