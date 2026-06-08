namespace Microsoft.Office.Server.Search.Administration;

internal enum FilterType
{
	Query,
	ToReview,
	Expired,
	PromotedResultContains,
	AllActive,
	AllInactive,
	HasPromotedResults,
	HasResultBlocks,
	HasChangeQueries,
	None
}
