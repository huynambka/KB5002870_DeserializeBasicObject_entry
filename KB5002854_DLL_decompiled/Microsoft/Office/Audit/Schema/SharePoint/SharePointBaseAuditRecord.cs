using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SharePoint;

[DataContract]
public abstract class SharePointBaseAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public Guid? Site { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ItemType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string EventSource { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SourceName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string UserAgent { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string MachineDomainInfo { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string MachineId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? WebId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? ListItemUniqueId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? CustomUniqueId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? ListId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? CorrelationId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ApplicationId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ApplicationDisplayName { get; set; }

	protected SharePointBaseAuditRecord()
	{
		base.Workload = WorkloadType.SharePoint.ToString();
	}

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
		if (!Enum.TryParse<SharePointAuditOperation>(base.Operation, ignoreCase: false, out var _))
		{
			throw new InvalidAuditOperationException(base.RecordType, base.Operation);
		}
	}
}
