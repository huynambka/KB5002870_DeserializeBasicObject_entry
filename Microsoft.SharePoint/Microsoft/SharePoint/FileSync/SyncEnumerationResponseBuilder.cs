using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200341B RID: 13339
	internal class SyncEnumerationResponseBuilder : SyncQueryResponseBuilder
	{
		// Token: 0x0601F223 RID: 127523 RVA: 0x00AB5A25 File Offset: 0x00AB3C25
		protected override string GetContentType()
		{
			return "Application/Web3s+xml";
		}

		// Token: 0x0601F224 RID: 127524 RVA: 0x00AB5A2C File Offset: 0x00AB3C2C
		protected HttpStatusCode GetSyncStatusFromEnum(SyncQueryResults responseData, out string syncStatus, out string strResyncNeededType)
		{
			strResyncNeededType = null;
			switch (responseData.SyncStatus)
			{
			case SyncStatus.NotSet:
				syncStatus = null;
				return HttpStatusCode.OK;
			case SyncStatus.NoChanges:
				syncStatus = "NoChanges";
				return HttpStatusCode.NotModified;
			case SyncStatus.FullData:
				syncStatus = "FullData";
				return HttpStatusCode.OK;
			case SyncStatus.Incremental:
				syncStatus = "IncrementalChanges";
				return HttpStatusCode.OK;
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
					ULS.SendTraceTag(17306261U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncEnumerationResponseBuilder.GetSyncStatusFromEnum: unknown ResyncNeededType value: {0}", new object[] { responseData.ResyncNeededType });
					throw new ClientSyncInternalServerErrorException();
				}
				return HttpStatusCode.OK;
			default:
				ULS.SendTraceTag(4485474U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncEnumerationResponseBuilder.GetSyncStatusFromEnum: unknown SyncStatus value: {0}", new object[] { responseData.SyncStatus });
				throw new ClientSyncInternalServerErrorException();
			}
		}

		// Token: 0x0601F225 RID: 127525 RVA: 0x00AB5B48 File Offset: 0x00AB3D48
		protected override HttpStatusCode GetHttpStatusCode(SyncQueryResults responseData)
		{
			string text;
			string text2;
			return this.GetSyncStatusFromEnum(responseData, out text, out text2);
		}

		// Token: 0x0601F226 RID: 127526 RVA: 0x00AB5B60 File Offset: 0x00AB3D60
		protected override Stream GetResponseContentStream(SyncQueryResults responseData)
		{
			if (responseData.SyncStatus == SyncStatus.NoChanges || responseData.SyncStatus == SyncStatus.ResyncNeeded)
			{
				return new MemoryStream(0);
			}
			return base.GetResponseContentStream(responseData);
		}

		// Token: 0x0601F227 RID: 127527 RVA: 0x00AB5B84 File Offset: 0x00AB3D84
		protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, SyncQueryResults responseData)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			string text;
			string text2;
			this.GetSyncStatusFromEnum(responseData, out text, out text2);
			nameValueCollection.Add("X-SyncStatus", text);
			if (responseData.SyncStatus == SyncStatus.ResyncNeeded && !string.IsNullOrEmpty(text2))
			{
				nameValueCollection.Add("X-ResyncAction", text2);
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
				string encodedString = SyncToken.GetEncodedString(responseData.SyncToken, false);
				if (string.IsNullOrWhiteSpace(encodedString))
				{
					ULS.SendTraceTag(5608784U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Sync response: sync token is invalid. SyncToken: [{0}]", new object[] { responseData.SyncToken });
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
}
