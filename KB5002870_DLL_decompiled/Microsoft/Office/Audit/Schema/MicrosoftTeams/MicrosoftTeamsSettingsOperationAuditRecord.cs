using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftTeams;

[DataContract]
public class MicrosoftTeamsSettingsOperationAuditRecord : MicrosoftTeamsAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public ModifiedProperty ModifiedProperty { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> ExtendedProperties { get; set; }

	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string Name { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OldValue { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string NewValue { get; set; }

	public MicrosoftTeamsSettingsOperationAuditRecord()
	{
		base.RecordType = AuditLogRecordType.MicrosoftTeamsSettingsOperation;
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
