using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.PowerBI;

[DataContract]
public abstract class PowerBIBaseAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string Activity { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string UserAgent { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Environment { get; set; }

	protected PowerBIBaseAuditRecord()
	{
		base.Workload = WorkloadType.PowerBI.ToString();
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
