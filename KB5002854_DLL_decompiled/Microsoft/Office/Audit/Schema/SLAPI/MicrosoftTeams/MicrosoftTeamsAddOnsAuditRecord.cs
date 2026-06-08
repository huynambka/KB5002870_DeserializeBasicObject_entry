using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MicrosoftTeams;

[DataContract]
public class MicrosoftTeamsAddOnsAuditRecord : MicrosoftTeamsAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public AddOnType AddOnType { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<AddOnName>")]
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

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
