using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal class PolicyPackageData
{
	public Guid PolicyId { get; set; }

	public List<RulePackageData> Rules { get; set; }
}
