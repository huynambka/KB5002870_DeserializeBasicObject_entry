using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.DataCenterSecurity;

[DataContract]
public abstract class DataCenterSecurityBaseAuditRecord : AuditRecord
{
	[DataMember(IsRequired = true)]
	public DataCenterSecurityEventType DataCenterSecurityEventType { get; set; }

	protected DataCenterSecurityBaseAuditRecord()
	{
		base.Workload = WorkloadType.DataCenterSecurity.ToString();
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
