using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.OneDrive;

[DataContract]
public class OneDriveAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public ObjectType ObjectType { get; set; }

	public OneDriveAuditRecord()
	{
		base.RecordType = AuditLogRecordType.OneDrive;
		base.Workload = WorkloadType.OneDrive.ToString();
	}

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
		if (!Enum.TryParse<OneDriveAuditOperation>(base.Operation, ignoreCase: false, out var _))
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
