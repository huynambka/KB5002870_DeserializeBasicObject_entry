using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeAdmin;

[DataContract]
public class ExchangeAdminAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string ModifiedObjectResolvedName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> Parameters { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<ModifiedProperty> ModifiedProperties { get; set; }

	[DataMember(IsRequired = true)]
	public bool ExternalAccess { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OriginatingServer { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OrganizationName { get; set; }

	public ExchangeAdminAuditRecord()
	{
		base.RecordType = AuditLogRecordType.ExchangeAdmin;
		base.Workload = WorkloadType.Exchange.ToString();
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
