using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Utility;

[DataContract]
internal class assignedPlan
{
	[DataMember]
	public string capabilityStatus { get; set; }

	[DataMember]
	public string service { get; set; }

	[DataMember]
	public Guid servicePlanId { get; set; }
}
