using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPListItemLastModifiedDateCollection : SPBaseCollection
{
	private enum RowSetColumns
	{
		Min = 0,
		ArrayIndex = 0,
		WebId = 1,
		ListId = 2,
		Modified = 3,
		LastDeleted = 4,
		Max = 5
	}

	private class Comparer : Comparer<SPListItemLastModifiedDate>
	{
		internal Comparer()
		{
		}

		public override int Compare(SPListItemLastModifiedDate lm1, SPListItemLastModifiedDate lm2)
		{
			return string.Compare(lm1.DatabaseId.ToString() + lm1.SiteId.ToString() + lm1.ListRootFolderUrl.OriginalString, lm2.DatabaseId.ToString() + lm2.SiteId.ToString() + lm2.ListRootFolderUrl.OriginalString, StringComparison.Ordinal);
		}
	}

	private SPWebApplication m_wa;

	private Guid m_subscriptionId;

	private ArrayList m_rglm;

	private bool m_fIsDirty = true;

	internal override bool IsDirty => m_fIsDirty;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			InitModifiedDateCollection();
			return m_rglm.Count;
		}
	}

	public SPListItemLastModifiedDate this[int iIndex]
	{
		get
		{
			InitModifiedDateCollection();
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException("iIndex");
			}
			return (SPListItemLastModifiedDate)m_rglm[iIndex];
		}
	}

	internal SPListItemLastModifiedDateCollection(SPWebApplication wa, SPListItemLastModifiedDateQuery lmq)
	{
		m_wa = wa;
		m_subscriptionId = lmq.SubscriptionId;
		m_rglm = lmq.LastModifiedArray;
	}

	internal void InitModifiedDateCollection()
	{
		if (!m_fIsDirty)
		{
			return;
		}
		using (new SPMonitoredScope("InitModifiedDateCollection", (uint)(50 * m_rglm.Count * 2), new SPSqlQueryCounter(m_rglm.Count * 2)))
		{
			QuerySiteCacheForDatabaseIds();
			m_rglm.Sort(new Comparer());
			QueryContentDatabaseForModifiedDates();
			m_fIsDirty = false;
		}
	}

	private void QuerySiteCacheForDatabaseIds()
	{
		ULS.SendTraceTag(1442325u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "QuerySiteCacheForDatabaseIds() - processing {0} entries.", m_rglm.Count);
		foreach (SPListItemLastModifiedDate item in m_rglm)
		{
			Uri requestUri = item.ListRootFolderUrl;
			Guid applicationId = Guid.Empty;
			Guid contentDatabaseId = Guid.Empty;
			Guid siteId = Guid.Empty;
			Guid siteSubscriptionId = Guid.Empty;
			bool lookupRequiredContext = false;
			bool hostHeaderIsSiteName = false;
			bool flag = false;
			bool appWebRequest = false;
			string appHostHeaderRedirectDomain = null;
			string appSiteDomainPrefix = null;
			string subscriptionName = null;
			string appSiteDomainId = null;
			item.ClearResults();
			try
			{
				SPSite.LookupSiteInfo(m_wa.Farm, contextSite: false, swapSchemeForPathBasedSites: false, ref requestUri, out lookupRequiredContext, out applicationId, out contentDatabaseId, out siteId, out siteSubscriptionId, out SPUrlZone _, out string _, out hostHeaderIsSiteName, out appWebRequest, out appHostHeaderRedirectDomain, out appSiteDomainPrefix, out subscriptionName, out appSiteDomainId, out Uri _);
				flag = true;
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(1442326u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LookupSiteInfo failed for {0}", requestUri);
			}
			if (m_subscriptionId != Guid.Empty && m_subscriptionId != siteSubscriptionId)
			{
				flag = false;
			}
			if (flag)
			{
				item.DatabaseId = contentDatabaseId;
				item.SiteId = siteId;
				item.SubscriptionId = siteSubscriptionId;
			}
		}
	}

	private void QueryContentDatabaseForModifiedDates()
	{
		if (m_rglm.Count <= 0)
		{
			return;
		}
		int i = 0;
		Guid databaseId = ((SPListItemLastModifiedDate)m_rglm[0]).DatabaseId;
		while (i < m_rglm.Count)
		{
			SPContentDatabase sPContentDatabase = m_wa.ContentDatabases[databaseId];
			string strDirName;
			string strLeafName;
			if (SPGlobal.Allow400CharacterFileNames && sPContentDatabase.Supports400CharFileNames)
			{
				SPStoredProceduresContent.tvpLastItemModified400 LastItemModifiedTable;
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetLastItemModifiedDates400(out LastItemModifiedTable))
				{
					for (; i < m_rglm.Count; i++)
					{
						SPListItemLastModifiedDate sPListItemLastModifiedDate = (SPListItemLastModifiedDate)m_rglm[i];
						if (databaseId != sPListItemLastModifiedDate.DatabaseId)
						{
							databaseId = sPListItemLastModifiedDate.DatabaseId;
							break;
						}
						if (sPContentDatabase != null)
						{
							string strSvrUrl = SPEncode.UrlDecodeAsUrl(sPListItemLastModifiedDate.ListRootFolderUrl.AbsolutePath);
							SPUtility.ServerUrlToStoreUrlComponents(strSvrUrl, out strDirName, out strLeafName);
							if (strDirName.Length <= 400 && strLeafName.Length <= 400)
							{
								LastItemModifiedTable.Add(i, sPListItemLastModifiedDate.SiteId, strDirName, strLeafName);
							}
						}
						else if (databaseId != Guid.Empty)
						{
							ULS.SendTraceTag(20575311u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Database {0} not found for {1}", databaseId, sPListItemLastModifiedDate.ListRootFolderUrl);
						}
					}
					if (sPContentDatabase == null)
					{
						continue;
					}
					using SqlDataReader sqlDataReader = sPContentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
					while (true)
					{
						if (sqlDataReader.Read())
						{
							if (!sqlDataReader.IsDBNull(3))
							{
								int @int = sqlDataReader.GetInt32(0);
								((SPListItemLastModifiedDate)m_rglm[@int]).WebId = sqlDataReader.GetGuid(1);
								((SPListItemLastModifiedDate)m_rglm[@int]).ListId = sqlDataReader.GetGuid(2);
								((SPListItemLastModifiedDate)m_rglm[@int]).LastItemModifiedDate = sqlDataReader.GetDateTime(3);
								((SPListItemLastModifiedDate)m_rglm[@int]).LastItemDeletedDate = sqlDataReader.GetDateTime(4);
							}
						}
						else if (!sqlDataReader.NextResult())
						{
							break;
						}
					}
				}
				continue;
			}
			SPStoredProceduresContent.tvpLastItemModified256Leaf LastItemModifiedTable2;
			using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_GetLastItemModifiedDates256Leaf(out LastItemModifiedTable2);
			for (; i < m_rglm.Count; i++)
			{
				SPListItemLastModifiedDate sPListItemLastModifiedDate2 = (SPListItemLastModifiedDate)m_rglm[i];
				if (databaseId != sPListItemLastModifiedDate2.DatabaseId)
				{
					databaseId = sPListItemLastModifiedDate2.DatabaseId;
					break;
				}
				if (sPContentDatabase != null)
				{
					string strSvrUrl2 = SPEncode.UrlDecodeAsUrl(sPListItemLastModifiedDate2.ListRootFolderUrl.AbsolutePath);
					SPUtility.ServerUrlToStoreUrlComponents(strSvrUrl2, out strDirName, out strLeafName);
					if (strDirName.Length <= 256 && strLeafName.Length <= 260)
					{
						LastItemModifiedTable2.Add(i, sPListItemLastModifiedDate2.SiteId, strDirName, strLeafName);
					}
				}
				else if (databaseId != Guid.Empty)
				{
					ULS.SendTraceTag(6104775u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Database {0} not found for {1}", databaseId, sPListItemLastModifiedDate2.ListRootFolderUrl);
				}
			}
			if (sPContentDatabase == null)
			{
				continue;
			}
			using SqlDataReader sqlDataReader2 = sPContentDatabase.SqlSession.ExecuteReader(sPSqlCommand2);
			while (true)
			{
				if (sqlDataReader2.Read())
				{
					if (!sqlDataReader2.IsDBNull(3))
					{
						int int2 = sqlDataReader2.GetInt32(0);
						((SPListItemLastModifiedDate)m_rglm[int2]).WebId = sqlDataReader2.GetGuid(1);
						((SPListItemLastModifiedDate)m_rglm[int2]).ListId = sqlDataReader2.GetGuid(2);
						((SPListItemLastModifiedDate)m_rglm[int2]).LastItemModifiedDate = sqlDataReader2.GetDateTime(3);
						((SPListItemLastModifiedDate)m_rglm[int2]).LastItemDeletedDate = sqlDataReader2.GetDateTime(4);
					}
				}
				else if (!sqlDataReader2.NextResult())
				{
					break;
				}
			}
		}
	}

	internal override object ItemAtIndex(int rowIndex)
	{
		return this[rowIndex];
	}

	internal override void Undirty()
	{
		InitModifiedDateCollection();
	}
}
