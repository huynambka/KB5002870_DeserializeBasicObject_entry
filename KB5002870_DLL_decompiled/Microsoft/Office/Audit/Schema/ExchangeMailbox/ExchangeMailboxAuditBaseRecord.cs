using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox;

[DataContract]
public abstract class ExchangeMailboxAuditBaseRecord : AuditRecord
{
	[DataMember(IsRequired = true)]
	public LogonType LogonType { get; set; }

	[DataMember(IsRequired = true)]
	public LogonType InternalLogonType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? MailboxGuid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string MailboxOwnerUPN { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string MailboxOwnerSid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string MailboxOwnerMasterAccountSid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string LogonUserSid { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string LogonUserDisplayName { get; set; }

	[DataMember(IsRequired = true)]
	public bool ExternalAccess { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OriginatingServer { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OrganizationName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ClientInfoString { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ClientIPAddress { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ClientMachineName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ClientProcessName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ClientVersion { get; set; }

	protected ExchangeMailboxAuditBaseRecord()
	{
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
}
