using System;
using System.Net;
using System.Text;
using System.Threading;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

internal class UnifiedAuditingUtility
{
	internal static string GetUnifiedAuditQueryString(string siteID, string eventsStr, string objectId, string sessionId, string SessionCommand, DateTime startDate, DateTime endDate, string userId, uint recordCount)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		if (siteID != null && siteID.Length > 0)
		{
			stringBuilder.AppendFormat("SiteIds={0}&", siteID);
		}
		if (eventsStr != null && eventsStr.Length > 0)
		{
			stringBuilder.AppendFormat("Operations={0}&", eventsStr);
		}
		stringBuilder.AppendFormat("StartDate={0}&", SPHttpUtility.UrlKeyValueEncode(startDate.ToString()));
		stringBuilder.AppendFormat("EndDate={0}&", SPHttpUtility.UrlKeyValueEncode(endDate.ToString()));
		stringBuilder.AppendFormat("ResultSize={0}&", recordCount);
		stringBuilder.AppendFormat("RecordType={0},{1},{2}&", AuditLogRecordType.SharePoint.ToString(), AuditLogRecordType.SharePointFileOperation.ToString(), AuditLogRecordType.SharePointSharingOperation.ToString());
		if (sessionId != null && sessionId.Length > 0)
		{
			stringBuilder.AppendFormat("SessionId={0}&", sessionId);
		}
		if (SessionCommand != null && SessionCommand.Length > 0)
		{
			stringBuilder.AppendFormat("SessionCommand={0}&", SessionCommand);
		}
		if (userId != null && userId.Length > 0)
		{
			stringBuilder.AppendFormat("UserIds={0}&", userId);
		}
		if (objectId != null && objectId.Length > 0)
		{
			stringBuilder.AppendFormat("ObjectIds={0}&", objectId);
		}
		return stringBuilder.ToString();
	}

	internal static SPAuditEntry GetSPAuditEntryFromUnifiedAuditJSON(string recordJSONString, string recType, SPUserIdentityHelper IdHelper)
	{
		if (recordJSONString == null || recType == null)
		{
			return null;
		}
		try
		{
			SharePointBaseAuditRecord sharePointBaseAuditRecord = null;
			switch ((AuditLogRecordType)Enum.Parse(typeof(AuditLogRecordType), recType))
			{
			case AuditLogRecordType.SharePointFileOperation:
				sharePointBaseAuditRecord = JsonConvert.DeserializeObject<SharePointFileOperationAuditRecord>(recordJSONString);
				break;
			case AuditLogRecordType.SharePointSharingOperation:
				sharePointBaseAuditRecord = JsonConvert.DeserializeObject<SharePointSharingOperationAuditRecord>(recordJSONString);
				break;
			case AuditLogRecordType.SharePoint:
				sharePointBaseAuditRecord = JsonConvert.DeserializeObject<SharePointAuditRecord>(recordJSONString);
				break;
			default:
				ULS.SendTraceTag(36233507u, (ULSCat)0, (ULSTraceLevel)20, "getSPAuditEntryFromUnifiedAuditJSON: invalidRecordType[{0}] ", new object[1] { recType });
				break;
			}
			if (sharePointBaseAuditRecord == null)
			{
				ULS.SendTraceTag(36233536u, (ULSCat)0, (ULSTraceLevel)20, "getSPAuditEntryFromUnifiedAuditJSON: JsontConvert Failed. RecordType {0}", new object[1] { recType });
				return null;
			}
			return new SPAuditEntry((!sharePointBaseAuditRecord.Site.HasValue) ? Guid.Empty : sharePointBaseAuditRecord.Site.Value, (!sharePointBaseAuditRecord.ListItemUniqueId.HasValue) ? Guid.Empty : sharePointBaseAuditRecord.ListItemUniqueId.Value, SPLegacyToUnifiedAuditEventConvertor.Instance.GetSPAuditItemType(sharePointBaseAuditRecord.ItemType), IdHelper.GetUserByEmailID(sharePointBaseAuditRecord.UserId), string.Empty, sharePointBaseAuditRecord.ClientIP, sharePointBaseAuditRecord.ObjectId, SPAuditLocationType.Url, sharePointBaseAuditRecord.CreationTime, SPLegacyToUnifiedAuditEventConvertor.Instance.GetSPAuditEventType(sharePointBaseAuditRecord.Operation), string.Empty, SPAuditEventSource.SharePoint, string.Empty, recordJSONString, null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36233537u, (ULSCat)0, (ULSTraceLevel)20, "getSPAuditEntryFromUnifiedAuditJSON: Failed. Exception {0}, RecordType:{1}", new object[2] { ex.Message, recType });
			throw;
		}
	}

	private static bool IsTransient(Exception ex)
	{
		if (!(ex is WebException ex2))
		{
			return false;
		}
		if (ex2.Status == WebExceptionStatus.ConnectionClosed || ex2.Status == WebExceptionStatus.Timeout || ex2.Status == WebExceptionStatus.RequestCanceled)
		{
			return true;
		}
		return false;
	}

	internal static void WebRequestWithRetry(Action codeToRun)
	{
		int num = 0;
		int num2 = 3;
		while (num < num2)
		{
			try
			{
				codeToRun();
				break;
			}
			catch (Exception ex)
			{
				if (num >= num2 || !IsTransient(ex))
				{
					ULS.SendTraceTag(36233538u, (ULSCat)0, (ULSTraceLevel)20, "RetryRequestFailed[0]: Exception {1}", new object[2]
					{
						num2,
						ex.ToString()
					});
					throw;
				}
				num++;
				Thread.Sleep(100);
			}
		}
	}
}
