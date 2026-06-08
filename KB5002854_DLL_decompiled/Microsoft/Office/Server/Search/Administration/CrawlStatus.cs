namespace Microsoft.Office.Server.Search.Administration;

public enum CrawlStatus
{
	Idle = 0,
	CrawlingFull = 1,
	Paused = 2,
	Throttled = 3,
	Recovering = 4,
	ShuttingDown = 5,
	CrawlingIncremental = 6,
	ProcessingNotifications = 7,
	CrawlStopping = 8,
	CrawlPausing = 9,
	CrawlResuming = 11,
	CrawlStarting = 12,
	CrawlCompleting = 13
}
