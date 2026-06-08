using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.CRM;

[DataContract]
public class CRMEntityOperationAuditRecord : CRMBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public Guid? EntityId { get; set; }

	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string EntityName { get; set; }

	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string Message { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Query { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string PrimaryFieldValue { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string UserUpn { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OperationType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? IsCustomEntity { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string QueryResults { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ServiceName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? ServiceContextId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ServiceContextIdType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? SystemUserId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? CorrelationId { get; set; }

	public CRMEntityOperationAuditRecord()
	{
		base.RecordType = AuditLogRecordType.CRM;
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
