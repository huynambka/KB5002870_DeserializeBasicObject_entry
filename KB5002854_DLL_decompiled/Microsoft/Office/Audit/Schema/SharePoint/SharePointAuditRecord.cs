using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SharePoint;

[DataContract]
public class SharePointAuditRecord : SharePointBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string CustomEvent { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string EventData { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<ModifiedProperty> ModifiedProperties { get; set; }

	public SharePointAuditRecord()
	{
		base.RecordType = AuditLogRecordType.SharePoint;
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
