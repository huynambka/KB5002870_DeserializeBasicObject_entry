using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.SecurityComplianceCenter;

[DataContract]
public abstract class SecurityComplianceCenterBaseAuditRecord : AuditRecord
{
	[DataMember(IsRequired = true)]
	public SecurityComplianceCenterEventType SecurityComplianceCenterEventType { get; set; }

	protected SecurityComplianceCenterBaseAuditRecord()
	{
		base.Workload = WorkloadType.SecurityComplianceCenter.ToString();
	}

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
	}
}
