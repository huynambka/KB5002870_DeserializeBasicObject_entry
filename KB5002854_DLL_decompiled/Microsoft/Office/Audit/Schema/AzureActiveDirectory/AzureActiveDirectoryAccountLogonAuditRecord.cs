using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory;

[DataContract]
public class AzureActiveDirectoryAccountLogonAuditRecord : AzureActiveDirectoryBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string Application { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Client { get; set; }

	[DataMember(IsRequired = true)]
	public int LoginStatus { get; set; }

	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string UserDomain { get; set; }

	public AzureActiveDirectoryAccountLogonAuditRecord()
	{
		base.RecordType = AuditLogRecordType.AzureActiveDirectoryAccountLogon;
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
