using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Yammer;

[DataContract]
public class YammerAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public int? TargetYammerUserId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string TargetUserId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? ActorYammerUserId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ActorUserId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? YammerNetworkId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string FileName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string GroupName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? IsPrivate { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? FileId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? VersionId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? MessageId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? IsNetworkAdmin { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? IsVerifiedAdmin { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DataExportType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? IsSoftDelete { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string NetworkType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? IsInvited { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? HadRequestedToJoin { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? IsGuest { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? IsNewUser { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? UsagePolicyId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? UsagePolicyVersion { get; set; }

	public YammerAuditRecord()
	{
		base.RecordType = AuditLogRecordType.Yammer;
		base.Workload = WorkloadType.Yammer.ToString();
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
