using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

[DataContract]
internal class AadGraphSubscribedSku
{
	[DataMember(Name = "capabilityStatus")]
	public string CapabilityStatus { get; set; }

	[DataMember(Name = "consumedUnits")]
	public int ConsumedUnits { get; set; }

	[DataMember(Name = "objectId")]
	public string ObjectId { get; set; }

	[DataMember(Name = "prepaidUnits")]
	public AadGraphLicenseUnitsDetail PrepaidUnits { get; set; }

	[DataMember(Name = "servicePlans")]
	public List<AadGraphServicePlanInfo> ServicePlans { get; set; }

	[DataMember(Name = "skuId")]
	public Guid SkuId { get; set; }

	[DataMember(Name = "skuPartNumber")]
	public string SkuPartNumber { get; set; }
}
