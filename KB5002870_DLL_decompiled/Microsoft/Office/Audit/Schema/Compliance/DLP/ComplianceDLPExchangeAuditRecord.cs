using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP;

[DataContract]
public class ComplianceDLPExchangeAuditRecord : ComplianceDLPBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public SharePointMetaDataInfo SharePointMetaData { get; set; }

	public ComplianceDLPExchangeAuditRecord()
	{
		base.RecordType = AuditLogRecordType.ComplianceDLPExchange;
		base.Workload = WorkloadType.Exchange.ToString();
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
