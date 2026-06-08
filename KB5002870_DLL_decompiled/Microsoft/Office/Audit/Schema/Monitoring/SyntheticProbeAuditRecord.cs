using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Monitoring;

[DataContract]
public class SyntheticProbeAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public SyntheticProbeKind Kind { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Comment { get; set; }

	public SyntheticProbeAuditRecord()
	{
		base.RecordType = AuditLogRecordType.SyntheticProbe;
		base.Workload = WorkloadType.SyntheticProbe.ToString();
	}

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
	}

	public override void Visit(IAuditRecordVisitor visitor)
	{
		visitor.Visit(this);
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
