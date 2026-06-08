using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;

[DataContract]
public abstract class ComplianceDLPBaseAuditRecord : ComplianceBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public bool? SensitiveInfoDetectionIsIncluded { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<PolicyMatchInfo> PolicyDetails { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public ExceptionInfo ExceptionInfo { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? IncidentId { get; set; }

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
	}
}
