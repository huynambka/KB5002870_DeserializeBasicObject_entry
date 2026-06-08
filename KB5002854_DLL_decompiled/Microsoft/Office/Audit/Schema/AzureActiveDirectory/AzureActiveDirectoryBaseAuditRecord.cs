using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory;

[DataContract]
public abstract class AzureActiveDirectoryBaseAuditRecord : AuditRecord
{
	[DataMember(IsRequired = true)]
	public AzureActiveDirectoryEventType AzureActiveDirectoryEventType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> ExtendedProperties { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<ModifiedProperty> ModifiedProperties { get; set; }

	protected AzureActiveDirectoryBaseAuditRecord()
	{
		base.Workload = WorkloadType.AzureActiveDirectory.ToString();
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
