using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using System.Web;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Reporting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Analytics.Reporting;

internal class AnalyticsReport : IReportDataSource, IDisposable
{
	internal enum UsageReportScope
	{
		Item,
		Site,
		SiteCollection
	}

	internal enum AnalyticsItemDataColumn
	{
		WorksheetName,
		WorksheetTitle,
		ReportDescription,
		Name,
		Url,
		LastProcessingDate,
		TotalHits,
		TotalUniqueUsers,
		DailyLabels,
		DailyHits,
		DailyUniqueUsers,
		MonthlyLabels,
		MonthlyHits,
		MonthlyUniqueUsers,
		Count
	}

	protected internal enum ReportScope
	{
		Item = 100,
		Web = 0,
		Site = 1,
		Tenant = 2,
		ServiceApplication = 3
	}

	private class AnalyticsEventTypeDefinitionComparer : IComparer<AnalyticsEventTypeDefinition>
	{
		public int Compare(AnalyticsEventTypeDefinition def1, AnalyticsEventTypeDefinition def2)
		{
			if (def1 == null)
			{
				throw new ArgumentNullException("def1");
			}
			if (def2 == null)
			{
				throw new ArgumentNullException("def2");
			}
			return def1.EventTypeId.CompareTo(def2.EventTypeId);
		}
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected sealed class EmptyAnalyticsItemData : IAnalyticsItemData
	{
		private int m_eventType;

		private Guid m_tenantId;

		private Guid m_siteId;

		private string m_itemId;

		public int EventType => m_eventType;

		public Guid SiteId => m_siteId;

		public Guid? ScopeId => null;

		public Guid TenantId => m_tenantId;

		public string ItemId => m_itemId;

		public DateTime LastProcessingTime => DateTime.MinValue;

		public DateTime CurrentDate => DateTime.UtcNow.Date;

		public int TotalHits => 0;

		public int TotalUniqueUsers => 0;

		public int LastProcessingHits => 0;

		public int LastProcessingUniqueUsers => 0;

		internal EmptyAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, string itemId)
		{
			m_eventType = eventType;
			m_tenantId = tenantId;
			m_siteId = siteId;
			m_itemId = itemId;
		}

		public void GetDailyData(DateTime date, out int hits, out int uniqueUsers)
		{
			hits = 0;
			uniqueUsers = 0;
		}

		public void GetMonthlyData(DateTime date, out int hits, out int uniqueUsers)
		{
			hits = 0;
			uniqueUsers = 0;
		}

		public int GetHitCountForDay(DateTime date)
		{
			GetDailyData(date, out var hits, out var _);
			return hits;
		}

		public int GetUniqueUsersCountForDay(DateTime date)
		{
			GetDailyData(date, out var _, out var uniqueUsers);
			return uniqueUsers;
		}

		public int GetHitCountForMonth(DateTime date)
		{
			GetMonthlyData(date, out var hits, out var _);
			return hits;
		}

		public int GetUniqueUsersCountForMonth(DateTime date)
		{
			GetMonthlyData(date, out var _, out var uniqueUsers);
			return uniqueUsers;
		}
	}

	internal static readonly Guid[] ReportIds = new Guid[3]
	{
		new Guid("{0CBE63CE-F471-428c-84B6-D4EF12AA34A8}"),
		new Guid("{24FB1098-CEDE-4067-9E43-EC8D22063C1B}"),
		new Guid("{6BBF6E1C-D79A-45da-9BA0-D0C3332BF6E2}")
	};

	internal static readonly PolicyResourceManager.Ids ReportNameId = PolicyResourceManager.Ids.Reporting_OOBReportAnalyticsName;

	internal static readonly string[] ReportCategories = new string[3] { "Analytics", "AnalyticsSite", "AnalyticsSiteCollection" };

	internal static readonly PolicyResourceManager.Ids ReportSubcategoryId = PolicyResourceManager.Ids.Reporting_OOBReportAnalyticsUsageSubcategory;

	internal static readonly PolicyResourceManager.Ids[] ReportDescriptionIds = new PolicyResourceManager.Ids[3]
	{
		PolicyResourceManager.Ids.Reporting_OOBReportAnalyticsDescription,
		PolicyResourceManager.Ids.Reporting_OOBReportAnalyticsSiteDescription,
		PolicyResourceManager.Ids.Reporting_OOBReportAnalyticsSiteCollectionDescription
	};

	private SPSite m_site;

	private SPWeb m_web;

	private ReportScope m_scope;

	private SPList m_list;

	private SPListItem m_item;

	private string m_itemUrl;

	private Guid m_searchAppId;

	private SearchServiceApplication m_ssa;

	private SearchServiceApplicationProxy m_ssaproxy;

	private FederationManager m_sfedmgr;

	private int m_itemIdIndex;

	private int[] m_itemIds;

	private string m_strOverrideItemUrl;

	private int m_eventTypeIndex;

	private int[] m_eventTypes;

	private string[] m_eventTypeNames;

	private HashSet<string> m_existingWorksheets = new HashSet<string>();

	private int worksheetSequenceNo = 1;

	private string[] m_rgstrColData = new string[14];

	public virtual bool HasMoreData
	{
		get
		{
			if (m_eventTypes != null && m_eventTypes.Length > 0)
			{
				if (m_itemIds == null || m_itemIdIndex >= m_itemIds.Length)
				{
					if (m_itemIds == null)
					{
						return m_eventTypeIndex < m_eventTypes.Length;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	protected ReportScope Scope => m_scope;

	protected bool ServiceAppScopedReport => m_scope == ReportScope.ServiceApplication;

	protected bool TenantAdminScopedReport => m_scope == ReportScope.Tenant;

	protected bool WebScopedReport
	{
		get
		{
			if (m_scope != ReportScope.Web)
			{
				return m_scope == ReportScope.Item;
			}
			return true;
		}
	}

	protected Guid TenantId
	{
		get
		{
			if (m_site.SiteSubscription == null)
			{
				return Guid.Empty;
			}
			return SPSiteSubscriptionIdentifier.op_Implicit(m_site.SiteSubscription.Id);
		}
	}

	protected SPSite Site => m_site;

	protected internal SPWeb Web => m_web;

	protected Guid SearchAppId => m_searchAppId;

	protected ISearchServiceApplication SearchServiceApp
	{
		get
		{
			if ((SPPersistedObject)(object)m_ssa != (SPPersistedObject)null)
			{
				return (ISearchServiceApplication)(object)m_ssa;
			}
			return (ISearchServiceApplication)(object)m_ssaproxy;
		}
	}

	protected FederationManager FederationManager
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected O, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			if (m_sfedmgr == null)
			{
				if ((SPPersistedObject)(object)m_ssa != (SPPersistedObject)null)
				{
					m_sfedmgr = new FederationManager(m_ssa);
				}
				else
				{
					m_sfedmgr = new FederationManager(m_ssaproxy);
				}
			}
			return m_sfedmgr;
		}
	}

	protected int EventTypeIndex
	{
		get
		{
			return m_eventTypeIndex;
		}
		set
		{
			m_eventTypeIndex = value;
		}
	}

	protected IList<int> EventTypes => m_eventTypes;

	protected IList<string> EventTypeNames => m_eventTypeNames;

	protected AnalyticsReport()
	{
	}

	protected internal static ReportBase Create(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return new ExcelTemplateReport(site, Utility.GetResourceString(ReportNameId), Utility.GetResourceString(ReportDescriptionIds[0]), GetTemplateFileName(site.CompatibilityLevel), typeof(AnalyticsReport).FullName, typeof(AnalyticsReportGenerator).FullName);
	}

	private static int AggregateReports(SPSite site, Hashtable query, SPFolder folder)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		ReportBase report = Create(site);
		return report.AggregateReports(query, folder, (int reportNo) => ReportBase.GenerateReportFileName(PolicyResourceManager.Ids.IDS_Null, report.DefaultReportName, DateTime.Now, reportNo));
	}

	public static int AggregateReports(SPSite site, SPFolder folder)
	{
		return AggregateReports(site, new Hashtable(), folder);
	}

	public static int AggregateReports(SPWeb web, SPFolder folder)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		Hashtable hashtable = new Hashtable(1);
		hashtable["web"] = web.ID.ToString();
		return AggregateReports(web.Site, hashtable, folder);
	}

	public static int AggregateReports(SPList list, string itemIds, SPFolder folder)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		Hashtable hashtable = new Hashtable(3);
		hashtable["web"] = list.ParentWeb.ID.ToString();
		hashtable["List"] = list.ID.ToString();
		hashtable["ID"] = itemIds;
		return AggregateReports(list.ParentWeb.Site, hashtable, folder);
	}

	public static int AggregateReports(SPListItem item, SPFolder folder)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return AggregateReports(item.ParentList, ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture), folder);
	}

	private static int AggregateReports(SPSite site, Hashtable query, DirectoryInfo folder)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		ReportBase report = Create(site);
		return report.AggregateReports(query, folder, (int reportNo) => ReportBase.GenerateReportFileName(PolicyResourceManager.Ids.IDS_Null, report.DefaultReportName, DateTime.Now, reportNo));
	}

	public static int AggregateReports(SPSite site, DirectoryInfo folder)
	{
		return AggregateReports(site, new Hashtable(), folder);
	}

	public static int AggregateReports(SPWeb web, DirectoryInfo folder)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		Hashtable hashtable = new Hashtable(1);
		hashtable["web"] = web.ID.ToString();
		return AggregateReports(web.Site, hashtable, folder);
	}

	public static int AggregateReports(SPList list, string itemIds, DirectoryInfo folder)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		Hashtable hashtable = new Hashtable(3);
		hashtable["web"] = list.ParentWeb.ID.ToString();
		hashtable["List"] = list.ID.ToString();
		hashtable["ID"] = itemIds;
		return AggregateReports(list.ParentWeb.Site, hashtable, folder);
	}

	public static int AggregateReports(SPListItem item, DirectoryInfo folder)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return AggregateReports(item.ParentList, ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture), folder);
	}

	private static void GenerateAndTransmitReport(SPSite site, Hashtable query, HttpContext context)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		ReportBase reportBase = Create(site);
		reportBase.GenerateAndTransmitReport(query, context);
	}

	public static void GenerateAndTransmitReport(SPList list, string itemIds, HttpContext context)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (string.IsNullOrEmpty(itemIds))
		{
			throw new ArgumentNullException("itemIds");
		}
		Hashtable hashtable = new Hashtable(3);
		hashtable["web"] = list.ParentWeb.ID.ToString();
		hashtable["List"] = list.ID.ToString();
		hashtable["ID"] = itemIds;
		GenerateAndTransmitReport(list.ParentWeb.Site, hashtable, context);
	}

	public static void GenerateAndTransmitReport(SPListItem item, HttpContext context)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		GenerateAndTransmitReport(item.ParentList, ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture), context);
	}

	public virtual void Dispose()
	{
		if (m_web != null)
		{
			if (WebScopedReport)
			{
				m_web.Close();
			}
			m_web = null;
		}
	}

	void IReportDataSource.StartQuery(SPSite site, Hashtable query)
	{
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		ParseQuery(site, query);
		if (m_scope == ReportScope.Item && m_itemIds.Length == 1)
		{
			m_strOverrideItemUrl = query["ItemUrl"] as string;
		}
		string text = query["Type"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(',');
			m_eventTypes = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				m_eventTypes[i] = int.Parse(array[i], CultureInfo.InvariantCulture);
			}
		}
		try
		{
			if (m_eventTypes == null)
			{
				IList<AnalyticsEventTypeDefinition> list = DetermineEventTypes(SearchServiceApp, m_itemIds != null && m_itemIds.Length > 1);
				m_eventTypeNames = new string[list.Count];
				m_eventTypes = new int[list.Count];
				for (int j = 0; j < m_eventTypes.Length; j++)
				{
					m_eventTypes[j] = list[j].EventTypeId;
					m_eventTypeNames[j] = list[j].EventName;
				}
			}
			else
			{
				m_eventTypeNames = new string[m_eventTypes.Length];
				for (int k = 0; k < m_eventTypes.Length; k++)
				{
					int eventType = m_eventTypes[k];
					AnalyticsEventTypeDefinition eventType2 = GetEventType(SearchServiceApp, eventType);
					if (eventType2 == null)
					{
						throw new ArgumentException("query");
					}
					m_eventTypeNames[k] = eventType2.EventName;
				}
			}
			for (int l = 0; l < m_eventTypeNames.Length - 1; l++)
			{
				int num = Array.IndexOf(m_eventTypeNames, m_eventTypeNames[l], l + 1);
				if (num > 0)
				{
					m_eventTypeNames[num] = "[" + m_eventTypes[num].ToString(CultureInfo.InvariantCulture) + "] " + m_eventTypeNames[num];
				}
			}
		}
		catch (FaultException ex)
		{
			ULS.SendTraceTag(843863u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Unexpected, "Could not retrieve analytics event definitions for {0}:\n{1}", m_site.Url, ex.ToString());
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportUnavailable), (Exception)ex);
		}
	}

	internal static void ParseQuery(SPSite site, Hashtable query, out ReportScope scope, out SPWeb web, out Guid searchAppId, out SearchServiceApplication ssa, out SearchServiceApplicationProxy ssaproxy)
	{
		ParseQuery(site, query, out scope, out web, out var _, out var _, out searchAppId, out ssa, out ssaproxy);
		if (scope < ReportScope.Site)
		{
			throw new InvalidOperationException();
		}
	}

	private static void ParseQuery(SPSite site, Hashtable query, out ReportScope scope, out SPWeb web, out SPList list, out int[] itemIds, out Guid searchAppId, out SearchServiceApplication ssa, out SearchServiceApplicationProxy ssaproxy)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Invalid comparison between Unknown and I4
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		string text = query["web"] as string;
		string text2 = query["List"] as string;
		string text3 = query["ID"] as string;
		string text4 = query["AppId"] as string;
		list = null;
		itemIds = null;
		scope = ReportScope.Site;
		if (!string.IsNullOrEmpty(text))
		{
			scope = ReportScope.Web;
			web = site.OpenWeb(new Guid(text));
			if (!string.IsNullOrEmpty(text2))
			{
				list = web.Lists[new Guid(text2)];
				if (!string.IsNullOrEmpty(text3))
				{
					string[] array = text3.Split(',');
					scope = ReportScope.Item;
					itemIds = new int[array.Length];
					for (int i = 0; i < array.Length; i++)
					{
						itemIds[i] = int.Parse(array[i], CultureInfo.InvariantCulture);
					}
				}
			}
		}
		else
		{
			web = site.RootWeb;
		}
		if ((int)site.AdministrationSiteType == 1)
		{
			scope = ReportScope.Tenant;
		}
		if (!string.IsNullOrEmpty(text4))
		{
			searchAppId = new Guid(text4);
			scope = ReportScope.ServiceApplication;
			ssa = ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).GetValue<SearchServiceApplication>(searchAppId);
			ssaproxy = null;
		}
		else
		{
			searchAppId = Guid.Empty;
			ssa = null;
			ssaproxy = CommonUtility.GetSearchApplicationProxy(site);
		}
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null && (SPPersistedObject)(object)ssaproxy == (SPPersistedObject)null)
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportUnavailable));
		}
	}

	protected virtual void ParseQuery(SPSite site, Hashtable query)
	{
		m_site = site;
		ParseQuery(m_site, query, out m_scope, out m_web, out m_list, out m_itemIds, out m_searchAppId, out m_ssa, out m_ssaproxy);
	}

	protected static AnalyticsEventTypeDefinition GetEventType(ISearchServiceApplication ssa, Guid tenantId, int eventType)
	{
		if (ssa == null)
		{
			return null;
		}
		return ((IAnalyticsServiceApplication)ssa).GetAnalyticsEventTypeDefinition(tenantId, eventType);
	}

	protected AnalyticsEventTypeDefinition GetEventType(ISearchServiceApplication ssa, int eventType)
	{
		return GetEventType(ssa, TenantId, eventType);
	}

	internal static IList<AnalyticsEventTypeDefinition> DetermineEventTypes(SPSite site, ISearchServiceApplication ssa, bool multiItemQuery)
	{
		Guid tenantId = ((site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(site.SiteSubscription.Id) : Guid.Empty);
		return DetermineEventTypes(ssa, tenantId, multiItemQuery);
	}

	internal static IList<AnalyticsEventTypeDefinition> DetermineEventTypes(ISearchServiceApplication ssa, Guid tenantId, bool multiItemQuery)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected I4, but got Unknown
		if (ssa == null)
		{
			return null;
		}
		if (multiItemQuery)
		{
			return (IList<AnalyticsEventTypeDefinition>)(object)new AnalyticsEventTypeDefinition[1] { GetEventType(ssa, tenantId, 1) };
		}
		IList<AnalyticsEventTypeDefinition> list = null;
		List<AnalyticsEventTypeDefinition> list2 = new List<AnalyticsEventTypeDefinition>();
		list = ((IAnalyticsServiceApplication)ssa).GetAnalyticsEventTypeDefinitions(tenantId, (AnalyticsEventTypes)3);
		if (list != null)
		{
			foreach (AnalyticsEventTypeDefinition item in list)
			{
				if (AnalyticsEventTypeDefinition.IsCustomEventTypeId(item.EventTypeId))
				{
					list2.Add(item);
				}
				else if (AnalyticsEventTypeDefinition.IsStandardEventTypeId(item.EventTypeId))
				{
					StandardEventTypeId val = (StandardEventTypeId)item.EventTypeId;
					switch (val - 1)
					{
					case 0:
					case 1:
					case 2:
						list2.Add(item);
						break;
					}
				}
			}
			list2.Sort(new AnalyticsEventTypeDefinitionComparer());
		}
		return list2;
	}

	protected virtual IList<AnalyticsEventTypeDefinition> DetermineEventTypes(ISearchServiceApplication ssa, bool multiItemQuery)
	{
		return DetermineEventTypes(m_site, ssa, multiItemQuery);
	}

	void IReportDataSource.StartReport(Hashtable parameters)
	{
	}

	string[] IReportDataSource.GetNextDataRow()
	{
		bool flag = false;
		flag = GetNextAnalyticsItemData(SearchServiceApp, out var analyticsItemData, out var strWorksheetName, out var strWorksheetTitle, out var strReportDescription, out var strName, out var strUrl);
		if (flag)
		{
			FillInColumnData(analyticsItemData, strWorksheetName, strWorksheetTitle, strReportDescription, strName, strUrl);
		}
		if (!flag && m_rgstrColData != null)
		{
			m_rgstrColData = null;
		}
		return m_rgstrColData;
	}

	private string GetItemUrlMatchQueryText(out bool isFurl)
	{
		StringBuilder stringBuilder = new StringBuilder();
		isFurl = !string.IsNullOrEmpty(m_strOverrideItemUrl) && !string.IsNullOrEmpty(TaxonomyNavigation.GetPageUrlForFriendlyUrl(m_site, m_strOverrideItemUrl));
		if (isFurl)
		{
			stringBuilder.AppendFormat("Path=\"{0}\"", SPEncode.UrlDecodeAsUrl(m_strOverrideItemUrl));
		}
		else
		{
			stringBuilder.Append("path:");
			stringBuilder.Append(HttpUtility.UrlPathEncode(m_site.MakeFullUrl(m_list.RootFolder.ServerRelativeUrl)));
			stringBuilder.Append(" listitemid:");
			stringBuilder.Append(((SPItem)m_item).ID);
			if (string.IsNullOrEmpty(m_list.RootFolder.ServerRelativeUrl) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TWSAnalyticsFixUrlLookup))
			{
				stringBuilder.Append(" listId:\"");
				stringBuilder.Append(m_list.ID);
				stringBuilder.Append("\"");
				ULS.SendTraceTag(36771787u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Medium, "Analytics Reporting ServerRelativeUrl is empty/null. Absolute path: <name>[{0}]</name>", stringBuilder.ToString());
			}
		}
		return stringBuilder.ToString();
	}

	private string DetermineItemUrl(out bool isFurl)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		if (m_item == null || m_list == null || m_web == null || m_site == null)
		{
			throw new InvalidOperationException();
		}
		KeywordQuery val = new KeywordQuery(m_site);
		try
		{
			((Query)val).RowLimit = 1;
			((Query)val).QueryText = GetItemUrlMatchQueryText(out isFurl);
			SearchExecutor val2 = new SearchExecutor();
			ResultTableCollection val3 = val2.ExecuteQuery((Query)(object)val);
			foreach (ResultTable item in val3.Filter("TableType", KnownTableTypes.RelevantResults))
			{
				if (item != null && item.ResultRows.Count == 1 && item.Table.Columns.Contains("Path"))
				{
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TWSAnalyticsFixUrlLookup))
					{
						ULS.SendTraceTag(36771788u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Medium, "Analytics Reporting Query for <name>[{0}]</name> TotalHits[{1}]", ((Query)val).QueryText, item.TotalRows);
					}
					return item.Table.Rows[0]["Path"].ToString();
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(1710275u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Medium, "Could not retrieve search index entry corresponding to the item at {0} with id={1}", m_list.RootFolder.ServerRelativeUrl, ((SPItem)m_item).ID);
		isFurl = false;
		return SPUrlUtility.CombineUrl(m_web.Url, m_item.Url);
	}

	protected virtual bool GetNextAnalyticsItemData(ISearchServiceApplication ssa, out IAnalyticsItemData analyticsItemData, out string strWorksheetName, out string strWorksheetTitle, out string strReportDescription, out string strName, out string strUrl)
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		string text = null;
		bool isFurl = false;
		analyticsItemData = null;
		strWorksheetName = null;
		strWorksheetTitle = null;
		strReportDescription = null;
		strName = null;
		strUrl = null;
		if (m_itemIds != null)
		{
			while (!flag && m_itemIds != null && m_itemIdIndex < m_itemIds.Length)
			{
				if (m_eventTypeIndex >= m_eventTypes.Length)
				{
					m_eventTypeIndex = 0;
					m_item = null;
					m_itemUrl = null;
					m_itemIdIndex++;
					continue;
				}
				if (m_item == null)
				{
					m_item = m_list.GetItemById(m_itemIds[m_itemIdIndex]);
					m_itemUrl = DetermineItemUrl(out isFurl);
					ULS.SendTraceTag(1856285u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Verbose, "Using url {0} for item {1} in list {2}", m_itemUrl, ((SPItem)m_item).ID, m_list.RootFolder.ServerRelativeUrl);
				}
				if (ssa != null)
				{
					try
					{
						analyticsItemData = (IAnalyticsItemData)(object)((IAnalyticsServiceApplication)ssa).GetAnalyticsItemData(m_eventTypes[m_eventTypeIndex], TenantId, m_site.ID, m_itemUrl);
					}
					catch (FaultException ex)
					{
						ULS.SendTraceTag(656522u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Unexpected, "Could not retrieve analytics item data for {0}:\n{1}", m_itemUrl, ex.ToString());
						throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportUnavailable), (Exception)ex);
					}
					if (analyticsItemData == null && m_eventTypes[m_eventTypeIndex] == 1)
					{
						analyticsItemData = (IAnalyticsItemData)(object)new EmptyAnalyticsItemData(m_eventTypes[m_eventTypeIndex], TenantId, m_site.ID, m_itemUrl);
					}
					flag = analyticsItemData != null;
					if (flag)
					{
						text = m_eventTypeNames[m_eventTypeIndex];
						strName = (isFurl ? m_itemUrl : m_item.DisplayName);
						strUrl = m_itemUrl;
						strWorksheetName = GenerateWorksheetName((m_itemIds.Length > 1) ? strName : text);
					}
					m_eventTypeIndex++;
					continue;
				}
				throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportUnavailable));
			}
		}
		else
		{
			while (!flag && m_eventTypeIndex < m_eventTypes.Length)
			{
				if (ssa != null)
				{
					try
					{
						if (TenantAdminScopedReport)
						{
							analyticsItemData = (IAnalyticsItemData)(object)((IAnalyticsServiceApplication)ssa).GetTenantAnalyticsItemData(m_eventTypes[m_eventTypeIndex], TenantId);
						}
						else
						{
							analyticsItemData = (IAnalyticsItemData)(object)((IAnalyticsServiceApplication)ssa).GetRollupAnalyticsItemData(m_eventTypes[m_eventTypeIndex], TenantId, m_site.ID, WebScopedReport ? m_web.ID : Guid.Empty);
						}
					}
					catch (FaultException ex2)
					{
						ULS.SendTraceTag(656523u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Unexpected, "Could not retrieve rollup analytics item data for {0}:\n{1}", m_web.Url, ex2.ToString());
						throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportUnavailable), (Exception)ex2);
					}
					if (analyticsItemData == null && m_eventTypes[m_eventTypeIndex] == 1)
					{
						analyticsItemData = (IAnalyticsItemData)(object)new EmptyAnalyticsItemData(m_eventTypes[m_eventTypeIndex], TenantId, m_site.ID, m_web.Url);
					}
					flag = analyticsItemData != null;
					if (flag)
					{
						text = m_eventTypeNames[m_eventTypeIndex];
						strWorksheetName = GenerateWorksheetName(text);
						strName = m_web.Title;
						strUrl = m_web.Url;
					}
					m_eventTypeIndex++;
					continue;
				}
				throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportUnavailable));
			}
		}
		if (flag)
		{
			strWorksheetTitle = Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportWorksheetTitle, text);
		}
		return flag;
	}

	protected string GenerateWorksheetName(string strName)
	{
		return GenerateWorksheetName(strName, m_existingWorksheets, ref worksheetSequenceNo);
	}

	private static string GenerateWorksheetName(string strName, HashSet<string> existingWorksheets, ref int sequenceNo)
	{
		string strWorksheetName = SanitizeWorksheetName(strName);
		string text = UniquifyAndTrimWorksheetName(strWorksheetName, "...", forceSuffix: false);
		while (existingWorksheets.Contains(text))
		{
			string strSuffix = "_" + sequenceNo.ToString(CultureInfo.InvariantCulture);
			sequenceNo++;
			text = UniquifyAndTrimWorksheetName(strWorksheetName, strSuffix, forceSuffix: true);
		}
		existingWorksheets.Add(text);
		return text;
	}

	protected internal static string SanitizeWorksheetName(string strWorksheetName)
	{
		return ReportBase.GetReportFileName(strWorksheetName, encodeSpace: false);
	}

	private static string UniquifyAndTrimWorksheetName(string strWorksheetName, string strSuffix, bool forceSuffix)
	{
		if (string.IsNullOrEmpty(strWorksheetName))
		{
			throw new ArgumentNullException("strWorksheetName");
		}
		if (string.IsNullOrEmpty(strSuffix))
		{
			throw new ArgumentNullException("strSuffix");
		}
		int num = 31;
		if (forceSuffix)
		{
			num -= strSuffix.Length;
		}
		if (strWorksheetName.Length > num || forceSuffix)
		{
			if (strWorksheetName.Length > num)
			{
				strWorksheetName = strWorksheetName.Substring(0, 31 - strSuffix.Length);
			}
			strWorksheetName += strSuffix;
		}
		return strWorksheetName;
	}

	internal static string GetReportScopeName(ReportScope scope, string strName, string strUrl)
	{
		if (string.IsNullOrEmpty(strName))
		{
			strName = strUrl;
		}
		PolicyResourceManager.Ids ids = PolicyResourceManager.Ids.IDS_Null;
		switch (scope)
		{
		case ReportScope.Item:
			ids = PolicyResourceManager.Ids.AnalyticsReportScopeTitleItem;
			break;
		case ReportScope.Web:
			ids = PolicyResourceManager.Ids.AnalyticsReportScopeTitleWeb;
			break;
		case ReportScope.Site:
			ids = PolicyResourceManager.Ids.AnalyticsReportScopeTitleSite;
			break;
		case ReportScope.Tenant:
			ids = PolicyResourceManager.Ids.AnalyticsReportScopeTitleTenant;
			break;
		case ReportScope.ServiceApplication:
			ids = PolicyResourceManager.Ids.AnalyticsReportScopeTitleService;
			break;
		}
		return Utility.GetResourceString(ids, strName);
	}

	private void FillInColumnData(IAnalyticsItemData analyticsItemData, string strWorksheetName, string strWorksheetTitle, string strReportDescription, string strName, string strUrl)
	{
		m_rgstrColData[0] = ReportBase.StrPrettyPrint(strWorksheetName);
		m_rgstrColData[1] = ReportBase.StrPrettyPrint(strWorksheetTitle);
		m_rgstrColData[2] = ReportBase.StrPrettyPrint(strReportDescription);
		m_rgstrColData[3] = ReportBase.StrPrettyPrint(GetReportScopeName(Scope, strName, strUrl));
		m_rgstrColData[4] = ReportBase.StrPrettyPrint(strUrl);
		m_rgstrColData[6] = ReportBase.StrPrettyPrint(analyticsItemData.TotalHits);
		m_rgstrColData[7] = ReportBase.StrPrettyPrint(analyticsItemData.TotalUniqueUsers);
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		DateTime lastProcessingTime = analyticsItemData.LastProcessingTime;
		AggregateHits(analyticsItemData, monthly: false, stringBuilder, stringBuilder2, stringBuilder3, ref lastProcessingTime);
		m_rgstrColData[8] = stringBuilder.ToString();
		m_rgstrColData[9] = stringBuilder2.ToString();
		m_rgstrColData[10] = stringBuilder3.ToString();
		AggregateHits(analyticsItemData, monthly: true, stringBuilder, stringBuilder2, stringBuilder3, ref lastProcessingTime);
		m_rgstrColData[11] = stringBuilder.ToString();
		m_rgstrColData[12] = stringBuilder2.ToString();
		m_rgstrColData[13] = stringBuilder3.ToString();
		m_rgstrColData[5] = ReportBase.StrPrettyDateInWebLocale(m_web, lastProcessingTime);
	}

	private static void AggregateHits(IAnalyticsItemData analyticsItemData, bool monthly, StringBuilder bufLabels, StringBuilder bufHits, StringBuilder bufUniqueUsers, ref DateTime lastProcessingTime)
	{
		bufLabels.Length = 0;
		bufHits.Length = 0;
		bufUniqueUsers.Length = 0;
		bool flag = analyticsItemData.EventType != 4;
		int num = (monthly ? (AnalyticsItemData.MonthlyHistoryLimit - 1) : AnalyticsItemData.DailyHistoryLimit) - 1;
		DateTime currentDate = analyticsItemData.CurrentDate;
		currentDate = ((!monthly) ? currentDate.AddDays(-1 * num) : currentDate.AddMonths(-1 * (num - ((currentDate.Day != 1) ? 1 : 0))));
		int num2 = default(int);
		int num3 = default(int);
		for (int i = 0; i < num; i++)
		{
			if (i > 0)
			{
				bufLabels.Append(SPFieldMultiChoiceValue.Delimiter);
				bufHits.Append(SPFieldMultiChoiceValue.Delimiter);
				if (flag)
				{
					bufUniqueUsers.Append(SPFieldMultiChoiceValue.Delimiter);
				}
			}
			string value;
			if (monthly)
			{
				value = ReportBase.StrPrettyPrint(currentDate);
				analyticsItemData.GetMonthlyData(currentDate, ref num2, ref num3);
				currentDate = currentDate.AddMonths(1);
			}
			else
			{
				value = ReportBase.StrPrettyPrint(currentDate);
				analyticsItemData.GetDailyData(currentDate, ref num2, ref num3);
				if (num2 > 0 && currentDate > lastProcessingTime)
				{
					lastProcessingTime = currentDate;
				}
				currentDate = currentDate.AddDays(1.0);
			}
			bufLabels.Append(value);
			bufHits.Append(num2.ToString(CultureInfo.InvariantCulture));
			if (flag)
			{
				bufUniqueUsers.Append(num3.ToString(CultureInfo.InvariantCulture));
			}
		}
	}

	internal static string GetTemplateFileName(int siteCompatibilityLevel)
	{
		return Path.Combine(ReportingFeatureReceiver.GetReportTemplatesDirectory(siteCompatibilityLevel), "analytics.xlsx");
	}
}
