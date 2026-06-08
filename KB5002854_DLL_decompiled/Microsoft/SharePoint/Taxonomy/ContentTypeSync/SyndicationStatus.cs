namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync;

public enum SyndicationStatus
{
	None,
	Publishing,
	TimeStampRetrieving,
	PackageRetrieving,
	Importing,
	ImportingContentType,
	ImportingNonContentType,
	ContentTypeUnsharing,
	PreCheck,
	SiteRefreshing,
	WorkflowImporting,
	ContentTypePolicyDirtyBagUpdating,
	ContentTypeSealing,
	TimeStampUpdating,
	LogTrimming,
	LogSynchronizing,
	Unpublishing,
	Failed,
	Succeeded
}
