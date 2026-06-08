using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SkypeForBusiness;

[DataContract]
public class SkypeForBusinessUsersBlockedAuditRecord : SkypeForBusinessBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string TelephoneNumber { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Reason { get; set; }

	public SkypeForBusinessUsersBlockedAuditRecord()
	{
		base.RecordType = AuditLogRecordType.SkypeForBusinessUsersBlocked;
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
