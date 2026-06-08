using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftTeams;

[DataContract]
public class MicrosoftTeamsAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string MessageId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string MeetupId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<Member> Members { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string TeamName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string TeamGuid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ChannelName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ChannelGuid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<KeyValuePair> ExtraProperties { get; set; }

	public MicrosoftTeamsAuditRecord()
	{
		base.RecordType = AuditLogRecordType.MicrosoftTeams;
		base.Workload = WorkloadType.MicrosoftTeams.ToString();
	}

	public override void Initialize()
	{
		base.Initialize();
		if (Members != null)
		{
			foreach (Member member in Members)
			{
				member.Initialize();
			}
		}
		if (ExtraProperties == null)
		{
			return;
		}
		foreach (KeyValuePair extraProperty in ExtraProperties)
		{
			extraProperty.Initialize();
		}
	}

	public override void Validate()
	{
		base.Validate();
		if (!Enum.TryParse<MicrosoftTeamsAuditOperation>(base.Operation, ignoreCase: false, out var _))
		{
			throw new InvalidAuditOperationException(base.RecordType, base.Operation);
		}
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
