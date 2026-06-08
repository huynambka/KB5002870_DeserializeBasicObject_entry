namespace Microsoft.Office.Server.Search.Administration;

internal enum SearchApplicationState
{
	Backup = 1,
	Restore = 2,
	Rebalance = 4,
	MovePartitions = 8,
	AddCrawlStore = 0x10,
	RemoveCrawlStore = 0x20,
	MoveLinkPartitions = 0x40,
	RepartitioningIndex = 0x80
}
