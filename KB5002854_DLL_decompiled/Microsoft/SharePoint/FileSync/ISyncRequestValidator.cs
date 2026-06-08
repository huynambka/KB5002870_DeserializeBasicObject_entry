using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal interface ISyncRequestValidator
{
	HttpStatusCode StatusCode { get; }

	string ClientErrorCode { get; }

	int MaxItemCount { get; }

	int ItemDepth { get; }

	int PageIndex { get; }

	int PageSize { get; }

	SyncView SyncViewType { get; }

	string SyncToken { get; }

	string SyncScopeID { get; }

	string ResourceID { get; }

	SyncChangeBatch SyncChanges { get; }

	BitsUploadInfo UploadInfo { get; }

	SyncSubscriptionCreationParameters SubscriptionCreateInfo { get; }

	string ETagToMatch { get; }

	bool IsValid(SyncRequestContext context);
}
