namespace Microsoft.Office.Server.Search.Administration;

public enum CrawlComponentState
{
	Uninitialized = 0,
	Ready = 1,
	Disabled = 3,
	Remount = 4,
	Inactive = 5,
	DisableForRemove = 6
}
