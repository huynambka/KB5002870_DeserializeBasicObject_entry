using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftTeams;

[DataContract]
public class MicrosoftTeamsAddOnsAuditRecord : MicrosoftTeamsAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public AddOnType AddOnType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string AddOnName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string AddOnGuid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string TabType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string AddOnTypeString { get; set; }

	public MicrosoftTeamsAddOnsAuditRecord()
	{
		base.RecordType = AuditLogRecordType.MicrosoftTeamsAddOns;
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
