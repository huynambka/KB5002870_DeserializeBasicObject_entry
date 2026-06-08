using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Sway;

[DataContract]
public class SwayAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public ObjectType ObjectType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Endpoint Endpoint { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string BrowserName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public DeviceType DeviceType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SwayLookupId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SiteUrl { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public OperationResult OperationResult { get; set; }

	public SwayAuditRecord()
	{
		base.RecordType = AuditLogRecordType.Sway;
		base.Workload = WorkloadType.Sway.ToString();
	}

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
		if (!Enum.TryParse<SwayAuditOperation>(base.Operation, ignoreCase: false, out var _))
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
