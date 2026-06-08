using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.SkypeForBusiness;

[DataContract]
public class SkypeForBusinessCmdletsAuditRecord : SkypeForBusinessBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string CmdletVersion { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ClientApplicationName { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<Parameters>")]
	public List<NameValuePair> Parameters { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<ModifiedProperties>")]
	public List<Microsoft.Office.Audit.Schema.ModifiedProperty> ModifiedProperties { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OriginatingServer { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? ExternalAccess { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<ObjectName>")]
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

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
