namespace Microsoft.SharePoint.FileSync;

internal interface ISyncQuery
{
	QueryType QueryType { get; }

	IPagingKnowledge PageKnowledge { get; set; }

	ISyncView View { get; set; }

	ResyncSupportFlags ResyncSupport { get; }

	SyncKnowledge SyncKnowledge { get; }
}
