namespace Microsoft.Office.Server.Search.Administration;

internal enum CrawlComponentSummaryState
{
	Initializing,
	Online,
	NotResponding,
	Recovering,
	Disabled,
	Deleting
}
