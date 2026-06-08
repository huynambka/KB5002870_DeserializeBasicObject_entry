using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

[DataContract]
internal class AadGraphServicePlanInfo
{
	[DataMember(Name = "servicePlanId")]
	public Guid ServicePlanId { get; set; }

	[DataMember(Name = "servicePlanName")]
	public string ServicePlanName { get; set; }
}
