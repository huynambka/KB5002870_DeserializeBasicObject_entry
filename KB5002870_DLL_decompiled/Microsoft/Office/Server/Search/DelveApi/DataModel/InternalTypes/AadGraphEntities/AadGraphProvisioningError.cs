using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

[DataContract]
internal class AadGraphProvisioningError
{
	[DataMember(Name = "errorDetail")]
	public string ErrorDetail { get; set; }

	[DataMember(Name = "resolved")]
	public bool Resolved { get; set; }

	[DataMember(Name = "serviceInstance")]
	public string ServiceInstance { get; set; }

	[DataMember(Name = "timestamp")]
	public DateTime? TimeStamp { get; set; }
}
