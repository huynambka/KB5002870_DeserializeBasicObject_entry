using System;
using System.Collections.Specialized;
using System.Web;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

internal static class UrlManager
{
	private const string FileSyncUrlFileIdQSKey = "FileId";

	private const string FileSyncUrlTenantIdQSKey = "TenantId";

	private const string FileSyncUrlSyncFileTypeQSKey = "SyncFileType";

	public static Uri GetFileSyncUrl(IFileSyncRequest fileSyncRequest)
	{
		ArgumentValidator.ThrowIfNull("fileSyncRequest", fileSyncRequest);
		ArgumentValidator.ThrowIfEmpty("fileSyncRequest.TenantId", fileSyncRequest.TenantId);
		ArgumentValidator.ThrowIfNull("fileSyncRequest.SyncSvcUrl", fileSyncRequest.SyncSvcUrl);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(fileSyncRequest.SyncSvcUrl.Query);
		nameValueCollection.Set("TenantId", fileSyncRequest.TenantId.ToString());
		nameValueCollection.Set("SyncFileType", fileSyncRequest.FileType.ToString());
		if (string.IsNullOrWhiteSpace(fileSyncRequest.FileId))
		{
			nameValueCollection.Remove("FileId");
		}
		else
		{
			nameValueCollection.Set("FileId", fileSyncRequest.FileId);
		}
		UriBuilder uriBuilder = new UriBuilder(fileSyncRequest.SyncSvcUrl);
		uriBuilder.Query = nameValueCollection.ToString();
		return uriBuilder.Uri;
	}
}
