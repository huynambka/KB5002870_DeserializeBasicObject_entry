using System;

namespace Microsoft.SharePoint.Administration;

[Serializable]
public enum SPRequestManagementRuleMatchType
{
	Equals,
	Regex,
	StartsWith,
	EndsWith,
	Contains,
	NotContains
}
