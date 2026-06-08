using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftFlow;

[DataContract]
public class MicrosoftFlowAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string UserUPN { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string FlowDetailsUrl { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public UserAccess UserTypeInitiated { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string FlowConnectorNames { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string RecipientUPN { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public SharingPermissionType SharingPermission { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string LicenseDisplayName { get; set; }

	public MicrosoftFlowAuditRecord()
	{
		base.RecordType = AuditLogRecordType.MicrosoftFlow;
		base.Workload = WorkloadType.MicrosoftFlow.ToString();
	}

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
		if (!Enum.TryParse<MicrosoftFlowAuditOperation>(base.Operation, ignoreCase: false, out var _))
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
