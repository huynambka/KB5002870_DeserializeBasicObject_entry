using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

[DataContract]
internal class AadGraphAssignedPlan
{
	[DataMember(Name = "capabilityStatus")]
	public string CapabilityStatus { get; set; }

	[DataMember(Name = "service")]
	public string Service { get; set; }

	[DataMember(Name = "servicePlanId")]
	public Guid ServicePlanId { get; set; }
}
