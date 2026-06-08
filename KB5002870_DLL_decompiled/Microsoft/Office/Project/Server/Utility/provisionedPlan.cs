using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Utility;

[DataContract]
internal class provisionedPlan
{
	[DataMember]
	public string capabilityStatus { get; set; }

	[DataMember]
	public string provisioningStatus { get; set; }

	[DataMember]
	public string service { get; set; }
}
