using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory;

[DataContract]
public class AzureActiveDirectoryAuditRecord : AzureActiveDirectoryBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public List<IdentityTypeValuePair> Actor { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ActorContextId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ActorIpAddress { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string InterSystemsId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string IntraSystemId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SupportTicketId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<IdentityTypeValuePair> Target { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string TargetContextId { get; set; }

	public AzureActiveDirectoryAuditRecord()
	{
		base.RecordType = AuditLogRecordType.AzureActiveDirectory;
	}

	public override void Initialize()
	{
		base.Initialize();
		if (Actor != null)
		{
			foreach (IdentityTypeValuePair item in Actor)
			{
				item.Initialize();
			}
		}
		if (Target == null)
		{
			return;
		}
		foreach (IdentityTypeValuePair item2 in Target)
		{
			item2.Initialize();
		}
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
