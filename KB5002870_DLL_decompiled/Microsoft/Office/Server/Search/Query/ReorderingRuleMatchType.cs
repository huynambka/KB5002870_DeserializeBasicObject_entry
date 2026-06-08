using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "ReorderingRuleMatchType")]
public enum ReorderingRuleMatchType
{
	ResultContainsKeyword,
	TitleContainsKeyword,
	TitleMatchesKeyword,
	UrlStartsWith,
	UrlExactlyMatches,
	ContentTypeIs,
	FileExtensionMatches,
	ResultHasTag,
	ManualCondition
}
