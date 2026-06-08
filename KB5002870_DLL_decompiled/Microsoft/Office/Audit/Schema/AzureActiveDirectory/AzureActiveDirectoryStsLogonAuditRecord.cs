using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory;

[DataContract]
public class AzureActiveDirectoryStsLogonAuditRecord : AzureActiveDirectoryAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string ApplicationId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Client { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string LogonError { get; set; }

	public AzureActiveDirectoryStsLogonAuditRecord()
	{
		base.RecordType = AuditLogRecordType.AzureActiveDirectoryStsLogon;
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
