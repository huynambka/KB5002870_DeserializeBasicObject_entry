using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RuleOverrideOptions")]
[SubsetCallableType]
internal enum SPRuleOverrideOptions
{
	None,
	Allow,
	AllowWithJustification
}
