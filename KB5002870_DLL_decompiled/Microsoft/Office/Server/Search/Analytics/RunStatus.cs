namespace Microsoft.Office.Server.Search.Analytics;

internal enum RunStatus
{
	Successful,
	FailedOnce,
	FailedTwiceOrMore,
	FailedDoNotCleanCache,
	DoCacheClean
}
