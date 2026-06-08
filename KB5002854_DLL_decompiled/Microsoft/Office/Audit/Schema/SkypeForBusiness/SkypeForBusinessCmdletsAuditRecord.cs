using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SkypeForBusiness;

[DataContract]
public class SkypeForBusinessCmdletsAuditRecord : SkypeForBusinessBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string CmdletVersion { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ClientApplicationName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> Parameters { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<ModifiedProperty> ModifiedProperties { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OriginatingServer { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? ExternalAccess { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ObjectName { get; set; }

	public SkypeForBusinessCmdletsAuditRecord()
	{
		base.RecordType = AuditLogRecordType.SkypeForBusinessCmdlets;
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
