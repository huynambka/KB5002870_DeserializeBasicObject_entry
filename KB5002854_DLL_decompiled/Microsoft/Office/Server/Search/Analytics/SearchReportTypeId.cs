namespace Microsoft.Office.Server.Search.Analytics;

public enum SearchReportTypeId
{
	Invalid = 0,
	TopQuery = 1,
	FailedQuery = 2,
	NoResultsQuery = 3,
	BestBetUsage = 4,
	RuleFired = 5,
	RuleFiredPromotedResultClicked = 6,
	RuleFiredResultClicked = 7,
	First = 1,
	Last = 7
}
