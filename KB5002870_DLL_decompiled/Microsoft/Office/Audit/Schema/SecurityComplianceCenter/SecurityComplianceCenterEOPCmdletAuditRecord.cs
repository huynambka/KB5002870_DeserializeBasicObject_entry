using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SecurityComplianceCenter;

[DataContract]
public class SecurityComplianceCenterEOPCmdletAuditRecord : SecurityComplianceCenterBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public DateTime? StartTime { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ClientRequestId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string CmdletVersion { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string EffectiveOrganization { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string UserServicePlan { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ClientApplication { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string NonPIIParameters { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Parameters { get; set; }

	public SecurityComplianceCenterEOPCmdletAuditRecord()
	{
		base.RecordType = AuditLogRecordType.SecurityComplianceCenterEOPCmdlet;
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
