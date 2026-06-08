using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

[DataContract]
internal class AadGraphAssignedLicense
{
	[DataMember(Name = "disabledPlans")]
	public Guid[] DisabledPlans { get; set; }

	[DataMember(Name = "skuId")]
	public Guid SkuId { get; set; }
}
