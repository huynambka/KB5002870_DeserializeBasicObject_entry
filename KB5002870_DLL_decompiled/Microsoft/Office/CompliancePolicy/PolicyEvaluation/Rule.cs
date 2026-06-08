using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class Rule
{
	public Guid StorageId { get; set; }

	public string RuleXmlBlob { get; set; }
}
