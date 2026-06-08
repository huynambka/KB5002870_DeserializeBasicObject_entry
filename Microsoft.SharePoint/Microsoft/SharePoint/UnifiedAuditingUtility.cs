using System;
using System.Net;
using System.Text;
using System.Threading;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint
{
	// Token: 0x0200175C RID: 5980
	internal class UnifiedAuditingUtility
	{
		// Token: 0x0600F7D3 RID: 63443 RVA: 0x0060B938 File Offset: 0x00609B38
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

		// Token: 0x0600F7D4 RID: 63444 RVA: 0x0060BA70 File Offset: 0x00609C70
		internal static SPAuditEntry GetSPAuditEntryFromUnifiedAuditJSON(string recordJSONString, string recType, SPUserIdentityHelper IdHelper)
		{
			if (recordJSONString == null || recType == null)
			{
				return null;
			}
			SPAuditEntry spauditEntry;
			try
			{
				SharePointBaseAuditRecord sharePointBaseAuditRecord = null;
				AuditLogRecordType auditLogRecordType = (AuditLogRecordType)Enum.Parse(typeof(AuditLogRecordType), recType);
				AuditLogRecordType auditLogRecordType2 = auditLogRecordType;
				switch (auditLogRecordType2)
				{
				case AuditLogRecordType.SharePoint:
					sharePointBaseAuditRecord = JsonConvert.DeserializeObject<SharePointAuditRecord>(recordJSONString);
					goto IL_007C;
				case AuditLogRecordType.SyntheticProbe:
					break;
				case AuditLogRecordType.SharePointFileOperation:
					sharePointBaseAuditRecord = JsonConvert.DeserializeObject<SharePointFileOperationAuditRecord>(recordJSONString);
					goto IL_007C;
				default:
					if (auditLogRecordType2 == AuditLogRecordType.SharePointSharingOperation)
					{
						sharePointBaseAuditRecord = JsonConvert.DeserializeObject<SharePointSharingOperationAuditRecord>(recordJSONString);
						goto IL_007C;
					}
					break;
				}
				ULS.SendTraceTag(36233507U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "getSPAuditEntryFromUnifiedAuditJSON: invalidRecordType[{0}] ", new object[] { recType });
				IL_007C:
				if (sharePointBaseAuditRecord == null)
				{
					ULS.SendTraceTag(36233536U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "getSPAuditEntryFromUnifiedAuditJSON: JsontConvert Failed. RecordType {0}", new object[] { recType });
					spauditEntry = null;
				}
				else
				{
					spauditEntry = new SPAuditEntry((sharePointBaseAuditRecord.Site == null) ? Guid.Empty : sharePointBaseAuditRecord.Site.Value, (sharePointBaseAuditRecord.ListItemUniqueId == null) ? Guid.Empty : sharePointBaseAuditRecord.ListItemUniqueId.Value, SPLegacyToUnifiedAuditEventConvertor.Instance.GetSPAuditItemType(sharePointBaseAuditRecord.ItemType), IdHelper.GetUserByEmailID(sharePointBaseAuditRecord.UserId), string.Empty, sharePointBaseAuditRecord.ClientIP, sharePointBaseAuditRecord.ObjectId, SPAuditLocationType.Url, sharePointBaseAuditRecord.CreationTime, SPLegacyToUnifiedAuditEventConvertor.Instance.GetSPAuditEventType(sharePointBaseAuditRecord.Operation), string.Empty, SPAuditEventSource.SharePoint, string.Empty, recordJSONString, null);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36233537U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "getSPAuditEntryFromUnifiedAuditJSON: Failed. Exception {0}, RecordType:{1}", new object[] { ex.Message, recType });
				throw;
			}
			return spauditEntry;
		}

		// Token: 0x0600F7D5 RID: 63445 RVA: 0x0060BC20 File Offset: 0x00609E20
		private static bool IsTransient(Exception ex)
		{
			WebException ex2 = ex as WebException;
			return ex2 != null && (ex2.Status == WebExceptionStatus.ConnectionClosed || ex2.Status == WebExceptionStatus.Timeout || ex2.Status == WebExceptionStatus.RequestCanceled);
		}

		// Token: 0x0600F7D6 RID: 63446 RVA: 0x0060BC58 File Offset: 0x00609E58
		internal static void WebRequestWithRetry(Action codeToRun)
		{
			int i = 0;
			int num = 3;
			while (i < num)
			{
				try
				{
					codeToRun();
					break;
				}
				catch (Exception ex)
				{
					if (i >= num || !UnifiedAuditingUtility.IsTransient(ex))
					{
						ULS.SendTraceTag(36233538U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RetryRequestFailed[0]: Exception {1}", new object[]
						{
							num,
							ex.ToString()
						});
						throw;
					}
					i++;
					Thread.Sleep(100);
				}
			}
		}
	}
}
