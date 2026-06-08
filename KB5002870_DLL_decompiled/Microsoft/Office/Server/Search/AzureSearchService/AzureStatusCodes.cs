namespace Microsoft.Office.Server.Search.AzureSearchService;

internal enum AzureStatusCodes
{
	Lost,
	Processing,
	Indexed,
	Failed,
	CheckStatusFailed,
	CheckStatusThrottling
}
