using System;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[Flags]
public enum SPPolicyEvaluationInfoEnums
{
	DlpAccessScope = 1,
	ApplicablePolicies = 2,
	OverriddenRules = 4,
	MatchedRules = 8
}
