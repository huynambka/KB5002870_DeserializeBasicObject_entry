using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MicrosoftTeams;

[DataContract]
public class MicrosoftTeamsSettingsOperationAuditRecord : MicrosoftTeamsAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public Microsoft.Office.Audit.Schema.ModifiedProperty ModifiedProperty { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> ExtendedProperties { get; set; }

	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string Name { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<OldValue>")]
	public string OldValue { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<NewValue>")]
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

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
