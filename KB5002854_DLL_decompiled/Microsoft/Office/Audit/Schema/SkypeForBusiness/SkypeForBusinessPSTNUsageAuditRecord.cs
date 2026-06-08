using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SkypeForBusiness;

[DataContract]
public class SkypeForBusinessPSTNUsageAuditRecord : SkypeForBusinessBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string TelephoneNumber { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string CallID { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Location { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string CallDuration { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Currency { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public float? CallCharge { get; set; }

	public SkypeForBusinessPSTNUsageAuditRecord()
	{
		base.RecordType = AuditLogRecordType.SkypeForBusinessPSTNUsage;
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
