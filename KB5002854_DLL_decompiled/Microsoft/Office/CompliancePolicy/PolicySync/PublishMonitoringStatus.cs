using System;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[Serializable]
public class PublishMonitoringStatus
{
	[DataMember]
	public Guid TenantId { get; set; }

	[DataMember]
	public ConfigurationObjectType ObjectType { get; set; }

	[DataMember]
	public Guid ObjectId { get; set; }

	[DataMember]
	public PolicyVersion Version { get; set; }

	[DataMember]
	public Workload Workload { get; set; }

	[DataMember]
	public UnifiedPolicyMonitoringStage Stage { get; set; }

	[DataMember]
	public string Status { get; set; }

	[DataMember]
	public string Message { get; set; }

	[DataMember]
	public string CorrelationId { get; set; }

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"ObjectId:{ObjectId},");
		stringBuilder.Append($"ObjectType:{ObjectType},");
		stringBuilder.Append(string.Format("Version:{0},", (Version == null) ? "<null>" : ((Guid)Version/*cast due to .constrained prefix*/).ToString()));
		stringBuilder.Append($"Workload:{Workload},");
		stringBuilder.Append($"Stage:{Stage},");
		stringBuilder.Append($"Status:{Status},");
		return stringBuilder.ToString();
	}

	internal PublishMonitoringStatus Clone()
	{
		return (PublishMonitoringStatus)MemberwiseClone();
	}
}
