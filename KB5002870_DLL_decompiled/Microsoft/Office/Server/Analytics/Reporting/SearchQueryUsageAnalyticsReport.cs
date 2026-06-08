using System;
using System.Collections;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Analytics.Reporting;

internal class SearchQueryUsageAnalyticsReport : AnalyticsReport
{
	private const int maxResultSources = 200;

	internal new static readonly Guid[] ReportIds = new Guid[2]
	{
		new Guid("{DF46E7FB-8AB0-4ce8-8851-6868A7D986AB}"),
		new Guid("{21BE5DFF-C853-4259-AB01-EE8B2F6590C7}")
	};

	internal new static readonly PolicyResourceManager.Ids ReportNameId = PolicyResourceManager.Ids.Reporting_OOBReportAnalyticsSearchQueriesName;

	internal new static readonly string[] ReportCategories = new string[2] { "AnalyticsSiteCollection", "AnalyticsSearch" };

	internal new static readonly PolicyResourceManager.Ids ReportSubcategoryId = PolicyResourceManager.Ids.Reporting_OOBReportAnalyticsUsageSubcategory;

	internal static readonly PolicyResourceManager.Ids ReportDescriptionId = PolicyResourceManager.Ids.Reporting_OOBReportAnalyticsSearchQueriesDescription;

	private int m_scopeIdIndex;

	private Guid[] m_scopeIds;

	private string[] m_scopeNames;

	public override bool HasMoreData
	{
		get
		{
			if (base.EventTypes != null && base.EventTypes.Count > 0)
			{
				if (m_scopeIds == null || m_scopeIdIndex >= m_scopeIds.Length)
				{
					return base.EventTypeIndex < base.EventTypes.Count;
				}
				return true;
			}
			return false;
		}
	}

	private SearchQueryUsageAnalyticsReport()
	{
	}

	internal static void GetSearchObjectFilter(ReportScope scope, SPWeb web, bool includeHigherLevels, bool includeLowerLevels, out SearchObjectOwner searchobjowner, out SearchObjectFilter searchobjfilter)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		searchobjowner = new SearchObjectOwner((SearchObjectLevel)(scope switch
		{
			ReportScope.ServiceApplication => 3, 
			ReportScope.Tenant => 2, 
			ReportScope.Web => 0, 
			_ => 1, 
		}), web);
		searchobjfilter = new SearchObjectFilter(searchobjowner);
		searchobjfilter.IncludeHigherLevel = includeHigherLevels;
		searchobjfilter.IncludeLowerLevels = includeLowerLevels;
	}

	protected override void ParseQuery(SPSite site, Hashtable query)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		base.ParseQuery(site, query);
		List<Guid> scopeIds = new List<Guid>();
		List<string> scopeNames = new List<string>();
		if ((base.ServiceAppScopedReport || !LoadResultSources(includeHigherLevels: true, includeLowerLevels: true, out scopeIds, out scopeNames)) && !LoadResultSources(includeHigherLevels: true, includeLowerLevels: false, out scopeIds, out scopeNames) && !LoadResultSources(includeHigherLevels: false, includeLowerLevels: false, out scopeIds, out scopeNames))
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsSearchTooManyResultSources, 200));
		}
		if (scopeIds.Count > 0)
		{
			m_scopeIds = scopeIds.ToArray();
			m_scopeNames = scopeNames.ToArray();
		}
	}

	private bool LoadResultSources(bool includeHigherLevels, bool includeLowerLevels, out List<Guid> scopeIds, out List<string> scopeNames)
	{
		GetSearchObjectFilter(base.Scope, base.Web, includeHigherLevels, includeLowerLevels, out var _, out var searchobjfilter);
		IEnumerable<ReadOnlySource> enumerable = base.FederationManager.ListReadOnlySources(searchobjfilter, false);
		scopeIds = new List<Guid>();
		scopeNames = new List<string>();
		scopeIds.Add(Guid.Empty);
		scopeNames.Add(Utility.GetResourceString(PolicyResourceManager.Ids.SearchReportAllSources));
		if (enumerable != null)
		{
			List<ReadOnlySource> list = new List<ReadOnlySource>(enumerable);
			list.Sort(SearchTopAnalyticsReport.CompareResultSource);
			foreach (ReadOnlySource item in list)
			{
				scopeIds.Add(item.Id);
				scopeNames.Add(item.Name);
			}
		}
		return scopeIds.Count <= 200;
	}

	protected override IList<AnalyticsEventTypeDefinition> DetermineEventTypes(ISearchServiceApplication ssa, bool multiItemQuery)
	{
		AnalyticsEventTypeDefinition eventType = AnalyticsReport.GetEventType(ssa, base.TenantId, 4);
		return (IList<AnalyticsEventTypeDefinition>)(object)new AnalyticsEventTypeDefinition[1] { eventType };
	}

	internal static IAnalyticsItemData GetQueryCount(ISearchServiceApplication ssa, ReportScope reportScope, int eventType, Guid tenantId, Guid siteId, Guid scopeId)
	{
		if (reportScope == ReportScope.ServiceApplication || reportScope == ReportScope.Tenant)
		{
			if (scopeId == Guid.Empty)
			{
				return (IAnalyticsItemData)(object)((IAnalyticsServiceApplication)ssa).GetTenantAnalyticsItemData(eventType, tenantId);
			}
			return (IAnalyticsItemData)(object)((IAnalyticsServiceApplication)ssa).GetRollupAnalyticsItemData(eventType, tenantId, scopeId, Guid.Empty);
		}
		return (IAnalyticsItemData)(object)((IAnalyticsServiceApplication)ssa).GetRollupAnalyticsItemData(eventType, tenantId, siteId, scopeId);
	}

	protected override bool GetNextAnalyticsItemData(ISearchServiceApplication ssa, out IAnalyticsItemData analyticsItemData, out string strWorksheetName, out string strWorksheetTitle, out string strReportDescription, out string strName, out string strUrl)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		analyticsItemData = null;
		strWorksheetName = null;
		strWorksheetTitle = null;
		strReportDescription = null;
		strName = null;
		strUrl = null;
		if (m_scopeIds != null)
		{
			SPSite site = base.Site;
			Guid tenantId;
			Guid siteId;
			if (base.ServiceAppScopedReport)
			{
				tenantId = Guid.Empty;
				siteId = Guid.Empty;
			}
			else if (base.TenantAdminScopedReport)
			{
				tenantId = base.TenantId;
				siteId = base.TenantId;
			}
			else
			{
				tenantId = base.TenantId;
				siteId = site.ID;
			}
			while (!flag && m_scopeIds != null && m_scopeIdIndex < m_scopeIds.Length)
			{
				if (base.EventTypeIndex >= base.EventTypes.Count)
				{
					base.EventTypeIndex = 0;
					m_scopeIdIndex++;
					continue;
				}
				if (ssa != null)
				{
					try
					{
						analyticsItemData = GetQueryCount(ssa, base.Scope, base.EventTypes[base.EventTypeIndex], tenantId, siteId, m_scopeIds[m_scopeIdIndex]);
					}
					catch (FaultException ex)
					{
						ULS.SendTraceTag(843864u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Unexpected, "Could not retrieve search count data for {0}:\n{1}", site.Url, ex.ToString());
						throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportUnavailable), (Exception)ex);
					}
					flag = analyticsItemData != null;
					if (flag)
					{
						strWorksheetName = GenerateWorksheetName(m_scopeNames[m_scopeIdIndex]);
						strWorksheetTitle = Utility.GetResourceString(PolicyResourceManager.Ids.SearchAnalyticsReportWorksheetTitle, strWorksheetName);
						strReportDescription = Utility.GetResourceString(ReportDescriptionId);
						strName = site.RootWeb.Title;
						strUrl = site.Url;
					}
					base.EventTypeIndex++;
					continue;
				}
				throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportUnavailable));
			}
		}
		return flag;
	}
}
