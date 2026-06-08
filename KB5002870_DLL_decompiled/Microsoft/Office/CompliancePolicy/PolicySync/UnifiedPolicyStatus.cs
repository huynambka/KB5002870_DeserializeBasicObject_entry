using System;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[Serializable]
public sealed class UnifiedPolicyStatus
{
	[DataMember]
	public Guid TenantId { get; set; }

	[DataMember]
	public ConfigurationObjectType ObjectType { get; set; }

	[DataMember]
	public Guid ObjectId { get; set; }

	[DataMember]
	public Guid? ParentObjectId { get; set; }

	[DataMember]
	public PolicyVersion Version { get; set; }

	[DataMember]
	public Workload Workload { get; set; }

	[DataMember]
	public UnifiedPolicyErrorCode ErrorCode { get; set; }

	[DataMember]
	public string ErrorMessage { get; set; }

	[DataMember]
	public DateTime WhenProcessedUTC { get; set; }

	[DataMember]
	public Mode Mode { get; set; }

	[DataMember]
	public string AdditionalDiagnostics { get; set; }

	[DataMember(IsRequired = false)]
	public string Instance { get; set; }

	public UnifiedPolicyStatus()
	{
		Version = PolicyVersion.Empty;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"TenantId:{TenantId},");
		stringBuilder.Append($"ObjectType:{ObjectType},");
		_ = ObjectId;
		stringBuilder.Append($"ObjectId:{ObjectId.ToString()},");
		stringBuilder.Append($"ParentObjectId:{ParentObjectId},");
		stringBuilder.Append(string.Format("Version:{0},", (Version == null) ? "<null>" : ((Guid)Version/*cast due to .constrained prefix*/).ToString()));
		stringBuilder.Append($"Workload:{Workload},");
		stringBuilder.Append($"ErrorCode:{ErrorCode},");
		stringBuilder.Append($"ErrorMessage:{ErrorMessage},");
		stringBuilder.Append($"WhenProcessedUTC:{WhenProcessedUTC},");
		stringBuilder.Append($"Mode:{Mode},");
		stringBuilder.Append($"AdditionalDiagnostics:{AdditionalDiagnostics}");
		stringBuilder.Append($"Instance:{Instance}");
		return stringBuilder.ToString();
	}

	internal UnifiedPolicyStatus Clone()
	{
		return (UnifiedPolicyStatus)MemberwiseClone();
	}
}
