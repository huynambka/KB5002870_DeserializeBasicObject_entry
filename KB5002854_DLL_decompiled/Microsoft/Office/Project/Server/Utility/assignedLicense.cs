using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Utility;

[DataContract]
internal class assignedLicense
{
	[DataMember]
	public Guid[] disabledPlans { get; set; }

	[DataMember]
	public string skuId { get; set; }
}
