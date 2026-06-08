using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox;

[DataContract]
public class ExchangeAggregatedOperationRecord : ExchangeMailboxAuditBaseRecord
{
	[DataMember(EmitDefaultValue = false)]
	public int? OperationCount { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? AggregateDurationInSeconds { get; set; }

	public ExchangeAggregatedOperationRecord()
	{
		base.RecordType = AuditLogRecordType.ExchangeAggregatedOperation;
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
