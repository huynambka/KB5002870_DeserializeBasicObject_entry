using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAuditEntryCollection : SPBaseCollection
{
	private const string O365UnifiedAuditingURL = "https://outlook.office365.com/psws/service.svc/UnifiedAuditLog";

	private const int MaxDaysForUnifiedAuditLogQuery = 90;

	private bool m_fNeedToFetch;

	private SPAuditQuery m_query;

	private bool m_UseUnifiedAuditStoreForReporting;

	private List<SPAuditEntry> alEntries;

	public SPAuditEntry this[int index]
	{
		get
		{
			EnsureAuditData();
			if (index < 0 || index >= alEntries.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return alEntries[index];
		}
	}

	internal override bool IsDirty => m_fNeedToFetch;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureAuditData();
			return alEntries.Count;
		}
	}

	internal SPAuditEntryCollection(SPAuditQuery query)
	{
		m_fNeedToFetch = true;
		m_query = query;
		alEntries = new List<SPAuditEntry>((int)Math.Min(query.RowLimit, 256u));
		m_UseUnifiedAuditStoreForReporting = false;
		if (SPGlobal.IsSPO && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseUnifiedAuditStoreForReporting))
		{
			m_UseUnifiedAuditStoreForReporting = true;
		}
	}

	internal override object ItemAtIndex(int index)
	{
		return this[index];
	}

	public void CopyTo(SPAuditEntry[] array, int index)
	{
		if (array.Rank != 1 || Count + index > array.Length)
		{
			throw new ArgumentException(SPResource.GetString("AuditingArgumentException", "array", "CopyTo"));
		}
		for (int i = 0; i < Count; i++)
		{
			array[index + i] = ItemAtIndex(i) as SPAuditEntry;
		}
	}

	internal override void Undirty()
	{
		EnsureAuditData();
	}

	private void EnsureAuditData()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		if (m_UseUnifiedAuditStoreForReporting)
		{
			EnsureAuditDataFromUnifiedAuditing();
		}
		else
		{
			EnsureAuditDataFromContentDB();
		}
		stopwatch.Stop();
		ULS.SendTraceTag(36233502u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully Auditing Generated report[{0}]. isUnifiedEvent:{1}, timeElapsed(ms):{2}, recordEntry{3}", m_query.Site.SiteId.ToString(), m_UseUnifiedAuditStoreForReporting, stopwatch.ElapsedMilliseconds, alEntries.Count);
	}

	private void EnsureAuditDataFromContentDB()
	{
		if (!m_fNeedToFetch)
		{
			return;
		}
		if (m_query.RowLimit == 0 || m_query.RowLimit > int.MaxValue)
		{
			throw new ArgumentException(SPResource.GetString("AuditingQueryRowLimitOutOfRange"));
		}
		if (m_query.HasMoreItems == false)
		{
			throw new InvalidOperationException();
		}
		if (!m_query.Site.RootWeb.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		bool flag = m_query.RowLimit < int.MaxValue;
		int num;
		int num2;
		if (flag)
		{
			num = (int)m_query.RowLimit;
			num2 = num + 1;
		}
		else
		{
			num2 = (int)m_query.RowLimit;
			num = num2;
		}
		StringBuilder stringBuilder = null;
		if (m_query.IsSetEvents)
		{
			List<SPAuditEventType> events = m_query.Events;
			stringBuilder = new StringBuilder(events.Count * 11);
			for (int i = 0; i < events.Count; i++)
			{
				stringBuilder.Append(((int)events[i]).ToString(CultureInfo.InvariantCulture));
				if (i < events.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
		}
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetAuditEntries(num2, m_query.Site.ID, StartTime: m_query.IsSetStartTime ? new DateTime?(m_query.StartTime) : ((DateTime?)null), EndTime: m_query.IsSetEndTime ? new DateTime?(m_query.EndTime) : ((DateTime?)null), EventCSV: m_query.IsSetEvents ? stringBuilder.ToString() : null, UserId: m_query.IsSetUser ? new int?(m_query.User) : ((int?)null), ItemId: m_query.IsSetListItemId ? new Guid?(m_query.ListItemId) : ((Guid?)null), DirName: (!m_query.IsSetListItemId && m_query.IsSetListId) ? m_query.DirName : null))
		{
			using SqlDataReader sqlDataReader = m_query.Site.SqlSession.ExecuteReader(sPSqlCommand);
			DateTime dateTime = DateTime.MaxValue;
			while (sqlDataReader.Read())
			{
				SPAuditEntry sPAuditEntry = ParseDataReaderRow(sqlDataReader);
				if (alEntries.Count < num)
				{
					alEntries.Add(sPAuditEntry);
					continue;
				}
				if (!flag)
				{
					break;
				}
				if (alEntries[0].Occurred == sPAuditEntry.Occurred)
				{
					throw new ArgumentException("RowLimit");
				}
				int num3 = alEntries.Count - 1;
				while (alEntries[num3].Occurred == sPAuditEntry.Occurred)
				{
					alEntries.RemoveAt(num3);
					num3--;
				}
				dateTime = alEntries[num3].Occurred;
				break;
			}
			if (flag)
			{
				m_query.SetHasMoreItemsForNextStart(dateTime < DateTime.MaxValue, dateTime);
			}
		}
		m_fNeedToFetch = false;
	}

	private static SPAuditEntry ParseDataReaderRow(SqlDataReader dr)
	{
		return new SPAuditEntry(dr.GetGuid(0), dr.GetGuid(1), (SPAuditItemType)dr.GetInt16(2), dr.IsDBNull(3) ? (-1) : dr.GetInt32(3), dr.IsDBNull(4) ? null : dr.GetString(4), dr.IsDBNull(5) ? null : dr.GetString(5), dr.IsDBNull(6) ? null : dr.GetString(6), dr.IsDBNull(7) ? SPAuditLocationType.Invalid : ((SPAuditLocationType)dr.GetByte(7)), dr.GetDateTime(8), (SPAuditEventType)dr.GetInt32(9), dr.IsDBNull(10) ? null : dr.GetString(10), (SPAuditEventSource)dr.GetByte(11), dr.IsDBNull(12) ? null : dr.GetString(12), dr.IsDBNull(13) ? null : dr.GetString(13), dr.IsDBNull(14) ? ((int?)null) : new int?(dr.GetInt32(14)));
	}

	private void EnsureAuditDataFromUnifiedAuditing()
	{
		if (!m_fNeedToFetch)
		{
			return;
		}
		if (m_query.RowLimit == 0 || m_query.RowLimit > int.MaxValue)
		{
			throw new ArgumentException(SPResource.GetString("AuditingQueryRowLimitOutOfRange"));
		}
		if (m_query.HasMoreItems == false)
		{
			throw new InvalidOperationException();
		}
		if (!m_query.Site.RootWeb.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		StringBuilder stringBuilder = null;
		if (m_query.IsSetEvents)
		{
			List<SPAuditEventType> events = m_query.Events;
			stringBuilder = new StringBuilder(events.Count * 32);
			for (int i = 0; i < events.Count; i++)
			{
				for (int j = 0; j < SPLegacyToUnifiedAuditEventConvertor.Instance.GetSharePointAuditOperation(events[i]).Length; j++)
				{
					stringBuilder.Append(SPLegacyToUnifiedAuditEventConvertor.Instance.GetSharePointAuditOperation(events[i])[j].ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(",");
				}
			}
		}
		else
		{
			stringBuilder = new StringBuilder(512);
			foreach (KeyValuePair<SPAuditEventType, SharePointAuditOperation[]> item in SPLegacyToUnifiedAuditEventConvertor.AuditEventToAuditOperationMap)
			{
				SharePointAuditOperation[] value = item.Value;
				foreach (SharePointAuditOperation sharePointAuditOperation in value)
				{
					stringBuilder.Append(sharePointAuditOperation.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(",");
				}
			}
		}
		string text = stringBuilder.ToString().TrimEnd(',');
		uint num = 0u;
		if (text.Length > 0)
		{
			num = FetchUnifiedAuditRecords(text);
		}
		ULS.SendTraceTag(36233503u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "EnsureAuditDataFromUnifiedAuditing[{0}] Ready to fetch auditREcords from UnifiedAuditing. Events:{1}; QueryEventCount:{2}; RecordsFetched:{3}", m_query.Site.SiteId.ToString(), text, m_query.Events.Count, num);
		m_fNeedToFetch = false;
	}

	private uint FetchUnifiedAuditRecords(string eventsStr)
	{
		if ((DateTime.UtcNow - m_query.StartTime).Days > 90)
		{
			m_query.SetRangeStart(DateTime.UtcNow - TimeSpan.FromDays(90.0));
		}
		_ = m_query.Site.SiteId;
		if (Guid.Empty.Equals(m_query.Site.SiteId) || m_query.StartTime >= m_query.EndTime)
		{
			throw new ArgumentException("FetchUnifiedAuditRecords: Invalid argument");
		}
		uint num = m_query.RowLimit;
		UnifiedQueryRecordDataSetCommand unifiedQueryRecordDataSetCommand = new UnifiedQueryRecordDataSetCommand(useLargeDataSetCommand: false);
		SPUserIdentityHelper idHelper = new SPUserIdentityHelper(m_query.Site.RootWeb.Users);
		string userId = (m_query.IsSetUser ? m_query.Site.RootWeb.Users.GetByID(m_query.User).Email : "");
		HashSet<string> recordSet = new HashSet<string>();
		uint num2 = 0u;
		uint num3 = 0u;
		DateTime endTime = m_query.EndTime;
		DateTime dateTime = m_query.EndTime;
		bool flag = false;
		SPServiceContext current = SPServiceContext.Current;
		if (!SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(current, out var authenticationRealm))
		{
			authenticationRealm = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(current);
		}
		ICredentials appCredentials = SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, null, authenticationRealm);
		do
		{
			flag = false;
			num3 = 0u;
			string sessionId = Guid.NewGuid().ToString();
			endTime = dateTime;
			uint num4 = 0u;
			uint num5 = 0u;
			do
			{
				uint resultCount = 0u;
				DateTime lastSessionEndTime = DateTime.MinValue;
				string unifiedAuditQueryString = UnifiedAuditingUtility.GetUnifiedAuditQueryString(m_query.Site.SiteId.ToString(), eventsStr, m_query.IsSetListItemId ? m_query.ListItemId.ToString() : (m_query.IsSetListId ? m_query.DirName : null), sessionId, unifiedQueryRecordDataSetCommand.SessionCommand, m_query.StartTime, endTime, userId, (num > unifiedQueryRecordDataSetCommand.OptimalQueryPageSize) ? unifiedQueryRecordDataSetCommand.OptimalQueryPageSize : num);
				num4 = FetchUnifiedAuditRecordsInternal(unifiedAuditQueryString, appCredentials, idHelper, recordSet, out lastSessionEndTime, out resultCount);
				num -= num4;
				if (num3 == 0)
				{
					num5 = resultCount;
				}
				if (num4 != 0)
				{
					dateTime = lastSessionEndTime;
				}
				num3 += num4;
			}
			while (num4 != 0);
			if (num5 > num3)
			{
				flag = true;
			}
			num2 += num3;
			ULS.SendTraceTag(36233504u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully parsed UnifiedXML[session] Site{0}: ResultCountFromXML{1}, TotalSessionResult:{2}, hasMoreData:{3}, lastSessionEndTime:{4}", m_query.Site.SiteId.ToString(), num5, num3, flag, dateTime.ToString());
		}
		while (num3 != 0 && num != 0 && flag && dateTime != DateTime.MinValue);
		m_query.SetHasMoreItemsForNextEndLimit(flag && dateTime > m_query.StartTime, dateTime);
		return num2;
	}

	private uint FetchUnifiedAuditRecordsInternal(string queryString, ICredentials appCredentials, SPUserIdentityHelper idHelper, HashSet<string> recordSet, out DateTime lastSessionEndTime, out uint resultCount)
	{
		uint num = 0u;
		lastSessionEndTime = DateTime.MinValue;
		resultCount = 0u;
		Stopwatch stopwatch = new Stopwatch();
		long num2 = 0L;
		HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://outlook.office365.com/psws/service.svc/UnifiedAuditLog?" + queryString);
		HttpWebResponse response = null;
		request.PreAuthenticate = true;
		request.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		request.Credentials = appCredentials;
		stopwatch.Start();
		UnifiedAuditingUtility.WebRequestWithRetry(delegate
		{
			response = (HttpWebResponse)request.GetResponse();
		});
		num2 = stopwatch.ElapsedMilliseconds;
		stopwatch.Restart();
		if (response.ContentLength <= 0)
		{
			return 0u;
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.Load(response.GetResponseStream());
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("content");
			int count = elementsByTagName.Count;
			foreach (XmlElement item2 in elementsByTagName)
			{
				if (!item2.HasChildNodes)
				{
					continue;
				}
				foreach (XmlElement childNode in item2.ChildNodes)
				{
					if (!childNode.HasChildNodes)
					{
						break;
					}
					num++;
					string recordJSONString = null;
					string recType = null;
					string item = null;
					foreach (XmlElement item3 in childNode)
					{
						switch (item3.Name)
						{
						case "d:Identity":
							item = item3.InnerText;
							break;
						case "d:RecordType":
							recType = item3.InnerText;
							break;
						case "d:AuditData":
							recordJSONString = item3.InnerText;
							break;
						case "d:CreationDate":
							if (num == count)
							{
								DateTime.TryParse(item3.InnerText, out lastSessionEndTime);
							}
							break;
						case "d:ResultCount":
							if (num == count)
							{
								uint.TryParse(item3.InnerText, out resultCount);
							}
							break;
						}
					}
					if (!recordSet.Contains(item))
					{
						recordSet.Add(item);
						SPAuditEntry sPAuditEntryFromUnifiedAuditJSON = UnifiedAuditingUtility.GetSPAuditEntryFromUnifiedAuditJSON(recordJSONString, recType, idHelper);
						if (sPAuditEntryFromUnifiedAuditJSON != null)
						{
							alEntries.Add(sPAuditEntryFromUnifiedAuditJSON);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36233505u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "FetchUnifiedAuditRecordsInternal Exception while parsingUnifiedLogs: Site{0}: resultInPage{1}, ContentLength:{2}, ElapsedTime(ms):{3} Exception:{4}", m_query.Site.SiteId.ToString(), num, response.ContentLength, stopwatch.ElapsedMilliseconds, ex.ToString());
			throw;
		}
		ULS.SendTraceTag(36233506u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully parsed UnifiedXML[Page] Site{0}: resultInPage{1}, httpRequestTime(ms):{2}, ParseTime(ms):{3}", m_query.Site.SiteId.ToString(), num, num2, stopwatch.ElapsedMilliseconds);
		return num;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("<AuditData>");
		for (int i = 0; i < alEntries.Count; i++)
		{
			stringBuilder.Append(alEntries[i].ToString());
		}
		stringBuilder.Append("</AuditData>");
		return stringBuilder.ToString();
	}
}
