using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class SyncEnumerationResponseBuilder : SyncQueryResponseBuilder
{
	protected override string GetContentType()
	{
		return "Application/Web3s+xml";
	}

	protected HttpStatusCode GetSyncStatusFromEnum(SyncQueryResults responseData, out string syncStatus, out string strResyncNeededType)
	{
		strResyncNeededType = null;
		switch (responseData.SyncStatus)
		{
		case SyncStatus.NotSet:
			syncStatus = null;
			return HttpStatusCode.OK;
		case SyncStatus.FullData:
			syncStatus = "FullData";
			return HttpStatusCode.OK;
		case SyncStatus.Incremental:
			syncStatus = "IncrementalChanges";
			return HttpStatusCode.OK;
		case SyncStatus.NoChanges:
			syncStatus = "NoChanges";
			return HttpStatusCode.NotModified;
		case SyncStatus.ResyncNeeded:
			syncStatus = "ResyncNeeded";
			switch (responseData.ResyncNeededType)
			{
			case ResyncNeededType.NotSet:
				strResyncNeededType = "Reupload";
				break;
			case ResyncNeededType.Reupload:
				strResyncNeededType = "Reupload";
				break;
			case ResyncNeededType.DifferentialUpload:
				strResyncNeededType = "DifferentialUpload";
				break;
			case ResyncNeededType.ResetReupload:
				strResyncNeededType = "ResetReupload";
				break;
			default:
				ULS.SendTraceTag(17306261u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncEnumerationResponseBuilder.GetSyncStatusFromEnum: unknown ResyncNeededType value: {0}", responseData.ResyncNeededType);
				throw new ClientSyncInternalServerErrorException();
			}
			return HttpStatusCode.OK;
		default:
			ULS.SendTraceTag(4485474u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncEnumerationResponseBuilder.GetSyncStatusFromEnum: unknown SyncStatus value: {0}", responseData.SyncStatus);
			throw new ClientSyncInternalServerErrorException();
		}
	}

	protected override HttpStatusCode GetHttpStatusCode(SyncQueryResults responseData)
	{
		string syncStatus;
		string strResyncNeededType;
		return GetSyncStatusFromEnum(responseData, out syncStatus, out strResyncNeededType);
	}

	protected override Stream GetResponseContentStream(SyncQueryResults responseData)
	{
		if (responseData.SyncStatus == SyncStatus.NoChanges || responseData.SyncStatus == SyncStatus.ResyncNeeded)
		{
			return new MemoryStream(0);
		}
		return base.GetResponseContentStream(responseData);
	}

	protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, SyncQueryResults responseData)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		GetSyncStatusFromEnum(responseData, out var syncStatus, out var strResyncNeededType);
		nameValueCollection.Add("X-SyncStatus", syncStatus);
		if (responseData.SyncStatus == SyncStatus.ResyncNeeded && !string.IsNullOrEmpty(strResyncNeededType))
		{
			nameValueCollection.Add("X-ResyncAction", strResyncNeededType);
		}
		string quotaStateStringValue = SyncUtils.GetQuotaStateStringValue(responseData.QuotaState);
		if (!string.IsNullOrEmpty(quotaStateStringValue))
		{
			nameValueCollection.Add("X-QuotaState", quotaStateStringValue);
		}
		if (responseData.SyncRestrictions != SyncRestrictedFeatures.None)
		{
			nameValueCollection.Add("X-SyncRestrictions", responseData.SyncRestrictions.ToString());
		}
		if (responseData.ResyncReason != null)
		{
			nameValueCollection.Add("X-ResyncReason", responseData.ResyncReason);
		}
		if (responseData.IrmState != null)
		{
			nameValueCollection.Add("X-IrmEnabled", responseData.IrmState.Enabled.ToString());
			if (responseData.IrmState.Reject)
			{
				nameValueCollection.Add("X-IrmReject", responseData.IrmState.Reject.ToString());
			}
			if (responseData.IrmState.DocumentAccessExpireDays > 0)
			{
				nameValueCollection.Add("X-IrmDocumentAccessExpireDays", responseData.IrmState.DocumentAccessExpireDays.ToString(CultureInfo.InvariantCulture));
			}
			if (!SPInformationRightsManagementSettingsCommon.DisableIrmPolicySettingsState)
			{
				nameValueCollection.Add("X-IrmPolicyState", responseData.IrmState.PolicyState.ToString(CultureInfo.InvariantCulture));
			}
		}
		if (responseData.SyncStatus != SyncStatus.ResyncNeeded)
		{
			if (responseData.SyncToken == null)
			{
				throw new ClientSyncInternalServerErrorException("Sync response: sync token is null.");
			}
			string encodedString = SyncToken.GetEncodedString(responseData.SyncToken);
			if (string.IsNullOrWhiteSpace(encodedString))
			{
				ULS.SendTraceTag(5608784u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Sync response: sync token is invalid. SyncToken: [{0}]", responseData.SyncToken);
				throw new ClientSyncInternalServerErrorException("Sync response: sync token is invalid.");
			}
			nameValueCollection.Add("X-SyncToken", encodedString);
			if (responseData.SyncToken.IsParsableFileEnumeration)
			{
				nameValueCollection.Add("X-ParsableFileEnumeration", "True");
			}
			if (responseData.SyncToken.HasMoreData)
			{
				nameValueCollection.Add("X-HasMoreData", "True");
			}
			if (responseData.EmitFlatRecords)
			{
				nameValueCollection.Add("X-ResponseStructure", "Flat");
			}
		}
		return nameValueCollection;
	}
}
