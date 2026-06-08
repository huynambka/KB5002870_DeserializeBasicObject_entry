using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;

[DataContract]
public abstract class ComplianceDLPClassificationBaseAuditRecord : ComplianceBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public ClassificationInfo ClassificationInfo { get; set; }

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
	}
}
