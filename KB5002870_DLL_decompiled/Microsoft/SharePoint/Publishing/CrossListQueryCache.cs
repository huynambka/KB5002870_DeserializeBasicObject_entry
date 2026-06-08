using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CrossListQueryCache
{
	internal class SortedStringComparer : IComparer<string>
	{
		private bool ascending;

		private StringComparer stringComparer;

		public SortedStringComparer(bool ascending)
		{
			this.ascending = ascending;
			stringComparer = StringComparer.CurrentCultureIgnoreCase;
		}

		public int Compare(string a, string b)
		{
			return checked(stringComparer.Compare(a, b) * (ascending ? 1 : (-1)));
		}
	}

	private CrossListQueryInfo queryInfo;

	private SiteDataResults results;

	private string logData;

	public CrossListQueryCache(CrossListQueryInfo queryCacheInfo)
	{
		queryInfo = queryCacheInfo;
		logData = "";
	}

	public CrossListQueryCache(CrossListQueryInfo queryCacheInfo, string logInfo)
	{
		queryInfo = queryCacheInfo;
		logData = logInfo;
	}

	public DataTable GetSiteData(SPSite site)
	{
		SiteDataResults siteDataResults = GetSiteDataResults(site, useSpQueryOnList: false);
		return siteDataResults.Data;
	}

	public SiteDataResults GetSiteDataResults(SPSite site, bool useSpQueryOnList)
	{
		return GetSiteDataResults(site, queryInfo.WebUrl, useSpQueryOnList);
	}

	public DataTable GetSiteData(SPSite site, string webUrl)
	{
		SiteDataResults siteDataResults = GetSiteDataResults(site, webUrl, useSpQueryOnList: false);
		return siteDataResults.Data;
	}

	public SiteDataResults GetSiteDataResults(SPSite site, string webUrl, bool useSpQueryOnList)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		SiteDataResults siteDataResults = null;
		if (queryInfo.UseCache && queryInfo.Query.IndexOf("<UserId/>", StringComparison.OrdinalIgnoreCase) == -1)
		{
			ICacheManager manager = CacheManagerFactory.GetManager(site);
			ICachedArea cachedArea = null;
			if (string.IsNullOrEmpty(webUrl))
			{
				cachedArea = manager.ObjectFactory.RootArea;
			}
			else
			{
				cachedArea = manager.ObjectFactory.CreateWebFromUrl(webUrl);
				if (cachedArea == null)
				{
					bool shouldDisposeWeb;
					SPWeb web = ContentByQueryWebPart.getWeb(webUrl, out shouldDisposeWeb);
					try
					{
						siteDataResults = GetSiteDataResults(web, useSpQueryOnList);
					}
					finally
					{
						if (shouldDisposeWeb)
						{
							ContentByQueryWebPart.DisposeWeb(web);
						}
					}
				}
			}
			if (siteDataResults == null)
			{
				siteDataResults = GetSiteDataResults(cachedArea, useSpQueryOnList);
			}
		}
		else if (string.IsNullOrEmpty(webUrl))
		{
			siteDataResults = GetSiteDataResults(site.RootWeb, useSpQueryOnList);
		}
		else
		{
			bool shouldDisposeWeb2;
			SPWeb web2 = ContentByQueryWebPart.getWeb(webUrl, out shouldDisposeWeb2);
			try
			{
				siteDataResults = GetSiteDataResults(web2, useSpQueryOnList);
			}
			finally
			{
				if (shouldDisposeWeb2)
				{
					ContentByQueryWebPart.DisposeWeb(web2);
				}
			}
		}
		return siteDataResults;
	}

	private SiteDataResults GetSiteDataResults(ICachedArea ca, bool useSpQueryOnList)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		if (results == null)
		{
			SPSiteDataQuery val = new SPSiteDataQuery();
			val.Query = queryInfo.Query;
			val.Lists = queryInfo.Lists;
			if (queryInfo.RowLimit != uint.MaxValue)
			{
				val.RowLimit = queryInfo.RowLimit;
			}
			val.ViewFields = queryInfo.ViewFields;
			val.Webs = queryInfo.Webs;
			if (queryInfo.RequestThrottleOverride)
			{
				val.QueryThrottleMode = (SPQueryThrottleOption)1;
			}
			return GetSiteDataResults(ca, null, val, useSpQueryOnList);
		}
		return results;
	}

	public DataTable GetSiteData(SPWeb web)
	{
		SiteDataResults siteDataResults = GetSiteDataResults(web, useSpQueryOnList: false);
		return siteDataResults.Data;
	}

	public SiteDataResults GetSiteDataResults(SPWeb web, bool useSpQueryOnList)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		if (results == null)
		{
			SPSiteDataQuery val = new SPSiteDataQuery();
			val.Query = queryInfo.Query;
			val.Lists = queryInfo.Lists;
			if (queryInfo.RowLimit != uint.MaxValue)
			{
				val.RowLimit = queryInfo.RowLimit;
			}
			val.ViewFields = queryInfo.ViewFields;
			val.Webs = queryInfo.Webs;
			if (queryInfo.RequestThrottleOverride)
			{
				val.QueryThrottleMode = (SPQueryThrottleOption)1;
			}
			return GetSiteDataResults(web, val, useSpQueryOnList);
		}
		return results;
	}

	private SiteDataResults GetSiteDataResults(ICachedArea cachedArea, SPWeb web, SPSiteDataQuery query, bool useSpQueryOnList)
	{
		//IL_0095: Expected O, but got Unknown
		if (results == null)
		{
			try
			{
				ULS.SendTraceTag(947288376u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "FeatureUsageEvent: CrossListQueryCache::GetSiteData() - Query: {0} Url: {1}. {2}", QueryToStringFormat(query), ContextUrl(), logData);
				if (queryInfo.UseCache && cachedArea != null)
				{
					results = cachedArea.GetCrossListQueryResults(query, SPContext.Current.Web, onlyPopulateCache: false, useSpQueryOnList, 0);
				}
				else
				{
					CommonUtilities.ConfirmNotNull(web, "web");
					results = CachedAreaUtils.GetSiteData(web, query, useSpQueryOnList);
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(947288377u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "CrossListQueryCache::GetSiteData() caught exception ({0}) for query:\n '{1}' at url: {2}. {3}", ex2, QueryToStringFormat(query), ContextUrl(), logData);
				ULSEvent.eventCmsCBQCouldNotIssueQuery_ssss.Send(QueryToStringFormat(query), ((Exception)(object)ex2).Message, ContextUrl(), logData);
				throw;
			}
			catch (ArgumentException ex3)
			{
				ULS.SendExceptionTag(947288417u, ULSCat.msoulscat_CMS_Publishing, ex3, "CrossListQueryCache::GetSiteData() caught exception for query:\n '{0}' at url: {1}. {2}", QueryToStringFormat(query), ContextUrl(), logData);
				ULSEvent.eventCmsCBQCouldNotIssueQuery_ssss.Send(QueryToStringFormat(query), ex3.Message, ContextUrl(), logData);
				throw;
			}
			catch (InvalidOperationException ex4)
			{
				ULS.SendTraceTag(947288418u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CrossListQueryCache::GetSiteData() caught exception ({0}) for query:\n '{1}' at url: {2}. {3}", ex4, QueryToStringFormat(query), ContextUrl(), logData);
				ULSEvent.eventCmsCBQCouldNotIssueQuery_ssss.Send(QueryToStringFormat(query), ex4.Message, ContextUrl(), logData);
				throw;
			}
			catch (FileNotFoundException ex5)
			{
				ULS.SendTraceTag(947288419u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CrossListQueryCache::GetSiteData() caught exception ({0}) for query:\n '{1}' at url: {2}. {3}", ex5, QueryToStringFormat(query), ContextUrl(), logData);
				ULSEvent.eventCmsCBQCouldNotIssueQuery_ssss.Send(QueryToStringFormat(query), ex5.Message, ContextUrl(), logData);
				throw;
			}
			catch (SqlException ex6)
			{
				ULS.SendExceptionTag(947288420u, ULSCat.msoulscat_CMS_Publishing, ex6, "CrossListQueryCache::GetSiteData() caught exception for query:\n '{0}' at url: {1}. {2}", QueryToStringFormat(query), ContextUrl(), logData);
				ULSEvent.eventCmsCBQCouldNotIssueQuery_ssss.Send(QueryToStringFormat(query), ex6.Message, ContextUrl(), logData);
				throw;
			}
			catch (UnauthorizedAccessException ex7)
			{
				ULS.SendExceptionTag(947288421u, ULSCat.msoulscat_CMS_Publishing, ex7, "CrossListQueryCache::GetSiteData() caught exception for query:\n '{0}' at url: {1}. {2}", QueryToStringFormat(query), ContextUrl(), logData);
				ULSEvent.eventCmsCBQCouldNotIssueQuery_ssss.Send(QueryToStringFormat(query), ex7.Message, ContextUrl(), logData);
				throw;
			}
			finally
			{
				if (results == null)
				{
					DataTable dataTable = new DataTable();
					dataTable.Locale = CultureInfo.InvariantCulture;
					results = new SiteDataResults(dataTable, isPartial: true);
				}
			}
			if (queryInfo.FilterByAudience || queryInfo.GroupByAudience)
			{
				FilterContentByQueryListItemsByAudience();
			}
		}
		return results;
	}

	public DataTable GetSiteData(SPWeb web, SPSiteDataQuery query)
	{
		SiteDataResults siteDataResults = GetSiteDataResults(web, query, useSpQueryOnList: false);
		return siteDataResults.Data;
	}

	public SiteDataResults GetSiteDataResults(SPWeb web, SPSiteDataQuery query, bool useSpQueryOnList)
	{
		return GetSiteDataResults(null, web, query, useSpQueryOnList);
	}

	public static string ContextUrl()
	{
		SPContext current = SPContext.Current;
		if (current != null)
		{
			return current.Web.ServerRelativeUrl;
		}
		return "";
	}

	private static string QueryToStringFormat(SPSiteDataQuery query)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("<ViewFields>");
		stringBuilder.Append(query.ViewFields);
		stringBuilder.Append("</ViewFields>");
		stringBuilder.Append(query.Lists);
		stringBuilder.Append(query.Webs);
		if (query.RowLimit != uint.MaxValue)
		{
			stringBuilder.Append("<RowLimit>");
			stringBuilder.Append(query.RowLimit);
			stringBuilder.Append("</RowLimit>");
		}
		stringBuilder.Append("<Query>");
		stringBuilder.Append(query.Query);
		stringBuilder.Append("</Query>");
		return stringBuilder.ToString();
	}

	private void FilterContentByQueryListItemsByAudience()
	{
		if (queryInfo.GroupByAudience)
		{
			AudienceLoader audienceLoader = AudienceLoader.GetAudienceLoader();
			ArrayList userAudienceIDs = audienceLoader.GetUserAudienceIDs(needAudienceName: true);
			IDictionary<string, ArrayList> dictionary = BuildItemAudienceHashs();
			SortedDictionary<string, ArrayList> sortedDictionary = new SortedDictionary<string, ArrayList>(new SortedStringComparer(queryInfo.GroupByAscending));
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			foreach (AudienceNameID item in userAudienceIDs)
			{
				ArrayList arrayList = dictionary[item.AudienceID];
				if (arrayList != null)
				{
					switch (item.AudienceType)
					{
					case AudienceType.Global:
						AudienceLoader.RegisterAudienceFetchedDuringPageRequest(item.GlobalAudienceID, isMember: true);
						break;
					case AudienceType.DL:
						AudienceLoader.RegisterAudienceFetchedDuringPageRequest(item.DLDistinguishedName, isMember: true);
						break;
					case AudienceType.SharePointGroup:
						AudienceLoader.RegisterSharePointGroupFetchedDuringPageRequest(item.SharePointGroupName, isMember: true);
						break;
					}
					string key = item.AudienceName + GetAudienceNameUniqueSuffix(item);
					dictionary2[key] = item.AudienceName;
					sortedDictionary.Add(key, arrayList);
				}
			}
			DataTable dataTable = results.Data.Clone();
			foreach (string key2 in sortedDictionary.Keys)
			{
				ArrayList arrayList2 = sortedDictionary[key2];
				foreach (DataRow item2 in arrayList2)
				{
					CloneDataRowForAudienceGrouping(dataTable, item2, dictionary2[key2]);
				}
			}
			results.Data = dataTable;
			return;
		}
		int num = 0;
		uint num2 = queryInfo.RowLimit / 5;
		AudienceLoader audienceLoader2 = AudienceLoader.GetAudienceLoader();
		List<DataRow> list = new List<DataRow>();
		foreach (DataRow row in results.Data.Rows)
		{
			string audienceTextRepresentation = row[queryInfo.AudienceFieldId] as string;
			if (num >= num2 || !AudienceManager.IsCurrentUserInAudienceOf(audienceLoader2, audienceTextRepresentation, queryInfo.ShowUntargetedItems))
			{
				list.Add(row);
			}
			else
			{
				num = checked(num + 1);
			}
		}
		foreach (DataRow item3 in list)
		{
			item3.Delete();
		}
		results.Data.AcceptChanges();
	}

	private static void CloneDataRowForAudienceGrouping(DataTable table, DataRow row, string audienceDisplayName)
	{
		DataRow dataRow = table.Rows.Add(row.ItemArray);
		dataRow[CrossListQueryCacheConstants.AudienceFieldColumnId] = audienceDisplayName;
		dataRow.AcceptChanges();
	}

	private IDictionary<string, ArrayList> BuildItemAudienceHashs()
	{
		IDictionary<string, ArrayList> dictionary = new Dictionary<string, ArrayList>(AudienceLoader.GetDLComparer());
		string key = AudienceManager.GUID_AllPortalUser.ToString();
		dictionary.Add(key, new ArrayList());
		string[] globalAudienceIDs = null;
		string[] dlDistinguishedNames = null;
		string[] sharePointGroupNames = null;
		foreach (DataRow row in results.Data.Rows)
		{
			string text = (string)row[queryInfo.AudienceFieldId];
			if (string.IsNullOrEmpty(text) && queryInfo.ShowUntargetedItems)
			{
				dictionary[key].Add(row);
				continue;
			}
			AudienceManager.GetAudienceIDsFromText(text, out globalAudienceIDs, out dlDistinguishedNames, out sharePointGroupNames);
			string[] array = globalAudienceIDs;
			foreach (string text2 in array)
			{
				if (!dictionary.ContainsKey(text2))
				{
					dictionary.Add(text2, new ArrayList());
					AudienceLoader.RegisterAudienceFetchedDuringPageRequest(new Guid(text2), isMember: false);
				}
				dictionary[text2].Add(row);
			}
			string[] array2 = dlDistinguishedNames;
			foreach (string text3 in array2)
			{
				if (!dictionary.ContainsKey(text3))
				{
					dictionary.Add(text3, new ArrayList());
					AudienceLoader.RegisterAudienceFetchedDuringPageRequest(text3, isMember: false);
				}
				dictionary[text3].Add(row);
			}
			string[] array3 = sharePointGroupNames;
			foreach (string text4 in array3)
			{
				if (!dictionary.ContainsKey(text4))
				{
					dictionary.Add(text4, new ArrayList());
					AudienceLoader.RegisterSharePointGroupFetchedDuringPageRequest(text4, isMember: false);
				}
				dictionary[text4].Add(row);
			}
		}
		return dictionary;
	}

	internal static string GetAudienceNameUniqueSuffix(AudienceNameID audienceNameID)
	{
		if (audienceNameID == null)
		{
			throw new ArgumentNullException("audienceNameID");
		}
		return audienceNameID.AudienceType switch
		{
			AudienceType.Global => audienceNameID.GlobalAudienceID.ToString() + 'G', 
			AudienceType.DL => audienceNameID.DLDistinguishedName + 'D', 
			AudienceType.SharePointGroup => audienceNameID.SharePointGroupName + Guid.NewGuid().ToString() + 'S', 
			_ => throw new InvalidEnumArgumentException("audienceType", (int)audienceNameID.AudienceType, typeof(AudienceType)), 
		};
	}
}
