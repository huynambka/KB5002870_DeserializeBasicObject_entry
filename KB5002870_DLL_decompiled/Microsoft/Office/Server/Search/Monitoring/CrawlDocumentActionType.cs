namespace Microsoft.Office.Server.Search.Monitoring;

internal enum CrawlDocumentActionType
{
	AddModify = 0,
	Delete = 1,
	SecurityOnly = 2,
	NoIndex = 3,
	NotModified = 4,
	AnchorCrawl = 5,
	Other = 6,
	SingleThreadedFD = 4096,
	Error = 8192,
	Retry = 16384
}
