using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.CRM;

[DataContract]
public abstract class CRMBaseAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string CrmOrganizationUniqueName { get; set; }

	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string InstanceUrl { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ItemUrl { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ItemType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string UserAgent { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> Fields { get; set; }

	protected CRMBaseAuditRecord()
	{
		base.Workload = WorkloadType.CRM.ToString();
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
