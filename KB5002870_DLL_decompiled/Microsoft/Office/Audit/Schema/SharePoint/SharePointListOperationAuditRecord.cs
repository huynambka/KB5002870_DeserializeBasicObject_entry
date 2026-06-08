using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SharePoint;

[DataContract]
public class SharePointListOperationAuditRecord : SharePointBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string ListTitle { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ListBaseType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ListBaseTemplateType { get; set; }

	public SharePointListOperationAuditRecord()
	{
		base.RecordType = AuditLogRecordType.SharePointListOperation;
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
