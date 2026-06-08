using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.DataCenterSecurity;

[DataContract]
public class DataCenterSecurityCmdletAuditRecord : DataCenterSecurityBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public DateTime? StartTime { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string EffectiveOrganization { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public DateTime? ElevationTime { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ElevationApprover { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public DateTime? ElevationApprovedTime { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? ElevationRequestId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ElevationRole { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? ElevationDuration { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string GenericInfo { get; set; }

	public DataCenterSecurityCmdletAuditRecord()
	{
		base.RecordType = AuditLogRecordType.DataCenterSecurityCmdlet;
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
