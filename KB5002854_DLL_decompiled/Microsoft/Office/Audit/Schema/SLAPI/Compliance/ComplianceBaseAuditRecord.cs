using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance;

[DataContract]
public abstract class ComplianceBaseAuditRecord : AuditRecord
{
	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
	}
}
