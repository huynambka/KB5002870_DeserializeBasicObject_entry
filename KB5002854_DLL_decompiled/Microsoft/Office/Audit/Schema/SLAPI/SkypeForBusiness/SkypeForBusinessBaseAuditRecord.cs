using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.SkypeForBusiness;

[DataContract]
public abstract class SkypeForBusinessBaseAuditRecord : AuditRecord
{
	[DataMember(IsRequired = true)]
	public SkypeForBusinessEventType SkypeForBusinessEventType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string TenantName { get; set; }

	protected SkypeForBusinessBaseAuditRecord()
	{
		base.Workload = WorkloadType.SkypeForBusiness.ToString();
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
