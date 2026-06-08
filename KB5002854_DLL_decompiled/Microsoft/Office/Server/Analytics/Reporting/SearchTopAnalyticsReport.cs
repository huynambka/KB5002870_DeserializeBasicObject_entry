using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.Web;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Reporting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Analytics.Reporting;

internal sealed class SearchTopAnalyticsReport : IReportDataSource, IDisposable
{
	internal enum Columns
	{
		WorksheetName,
		WorksheetTitle,
		ReportType,
		ReportDescription,
		ReportDescriptionUrl,
		Name,
		Url,
		RowCount,
		CountFixed
	}

	internal class QueryReportDataEx
	{
		public Guid Scope;

		public string Query;

		public int TotalCount;

		public int FailedCount;

		public int ApplicableCount;

		public double ApplicableQueryPercentage
		{
			get
			{
				if (TotalCount <= FailedCount)
				{
					return 0.0;
				}
				return (double)ApplicableCount / (double)(TotalCount - FailedCount);
			}
		}

		public QueryReportDataEx(Guid scope, string query)
			: this(scope, query, 0, 0)
		{
		}

		public QueryReportDataEx(Guid scope, string query, int totalCount, int applicableCount)
		{
			Scope = scope;
			Query = query;
			TotalCount = totalCount;
			FailedCount = 0;
			ApplicableCount = applicableCount;
		}

		public QueryReportDataEx(QueryReportData reportData, int applicableCount)
			: this(reportData.Scope, reportData.Query, reportData.Count, applicableCount)
		{
		}

		public virtual void AggregateFrom(QueryReportDataEx child)
		{
			TotalCount += child.TotalCount;
			FailedCount += child.FailedCount;
			ApplicableCount += child.ApplicableCount;
		}
	}

	private class BestBetReportData : QueryReportDataEx
	{
		public QueryRuleDetails Details;

		public int FiredCount;

		private Dictionary<string, Tuple<string, string, int>> m_bestBetHits;

		public Dictionary<string, Tuple<string, string, int>> BestBetHits => m_bestBetHits;

		public BestBetReportData(IDictionary<Guid, BestBet> allBestBets, Guid scope, QueryRuleDetails details)
			: base(scope, details.Rule.Id.ToString("D"))
		{
			Init(allBestBets, details, 0);
		}

		public BestBetReportData(IDictionary<Guid, BestBet> allBestBets, QueryReportData reportData, QueryRuleDetails details)
			: base(reportData.Scope, reportData.Query)
		{
			Init(allBestBets, details, reportData.Count);
		}

		private void Init(IDictionary<Guid, BestBet> allBestBets, QueryRuleDetails details, int firedCount)
		{
			Details = details;
			FiredCount = firedCount;
			QueryRule rule = details.Rule;
			IEnumerable<BestBet> bestBets = GetBestBets(allBestBets, rule);
			if (bestBets == null)
			{
				return;
			}
			m_bestBetHits = new Dictionary<string, Tuple<string, string, int>>(StringComparer.OrdinalIgnoreCase);
			foreach (BestBet item in bestBets)
			{
				if (item.Url != null)
				{
					string text = item.Url.ToString();
					m_bestBetHits[text] = Tuple.Create(item.Title, text, 0);
				}
			}
		}

		private static IEnumerable<BestBet> GetBestBets(IDictionary<Guid, BestBet> allBestBets, QueryRule rule)
		{
			if (rule != null && rule.AssignBestBetsAction != null && rule.AssignBestBetsAction.BestBetIds != null && allBestBets != null && allBestBets.Count > 0)
			{
				List<BestBet> list = new List<BestBet>();
				{
					foreach (Guid item in (OrderedCollectionBase<Guid>)(object)rule.AssignBestBetsAction.BestBetIds)
					{
						if (allBestBets.TryGetValue(item, out var value))
						{
							list.Add(value);
						}
					}
					return list;
				}
			}
			return null;
		}

		public void RecordBestBetHits(string bestBetUrl, int hits)
		{
			if (BestBetHits != null && BestBetHits.TryGetValue(bestBetUrl, out var value))
			{
				BestBetHits[bestBetUrl] = Tuple.Create(value.Item1, value.Item2, value.Item3 + hits);
				return;
			}
			ULS.SendTraceTag(1978393u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.High, "Skipping best bet hit for best bet {0} for query rule {1} because it cannot be found.", bestBetUrl, Query);
		}

		public override void AggregateFrom(QueryReportDataEx baseChild)
		{
			base.AggregateFrom(baseChild);
			if (!(baseChild is BestBetReportData bestBetReportData))
			{
				return;
			}
			FiredCount += bestBetReportData.FiredCount;
			if (bestBetReportData.BestBetHits == null)
			{
				return;
			}
			foreach (Tuple<string, string, int> value in bestBetReportData.BestBetHits.Values)
			{
				RecordBestBetHits(value.Item2, value.Item3);
			}
		}
	}

	private class QueryRuleDetails
	{
		public QueryRule Rule;

		private int m_termCount = -1;

		public Guid Id => Rule.Id;

		public string DisplayName => Rule.DisplayName;

		public SearchObjectLevel RawOwnerType => Rule.Owner.Level;

		public string OwnerType
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected I4, but got Unknown
				SearchObjectLevel rawOwnerType = RawOwnerType;
				return (int)rawOwnerType switch
				{
					0 => Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsSearchOwnerTypeWeb), 
					1 => Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsSearchOwnerTypeSite), 
					2 => Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsSearchOwnerTypeTenant), 
					3 => Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsSearchOwnerTypeService), 
					_ => string.Empty, 
				};
			}
		}

		public int Terms
		{
			get
			{
				if (m_termCount < 0)
				{
					m_termCount = 0;
					foreach (QueryCondition item in (OrderedCollectionBase<QueryCondition>)(object)Rule.QueryConditions)
					{
						TaxonomyDictionaryCondition val = (TaxonomyDictionaryCondition)(object)((item is TaxonomyDictionaryCondition) ? item : null);
						if (val != null)
						{
							m_termCount += val.CompiledTermsCount;
						}
					}
				}
				return m_termCount;
			}
		}

		public QueryRuleDetails(QueryRule rule)
		{
			Rule = rule;
		}

		public Tuple<string, string> DetermineOwnerUri(SPSite site, Dictionary<Tuple<Guid, Guid>, Tuple<string, string>> ownerUriCache)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Invalid comparison between Unknown and I4
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Invalid comparison between Unknown and I4
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Expected O, but got Unknown
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Expected O, but got Unknown
			Tuple<string, string> value = Tuple.Create(string.Empty, string.Empty);
			SearchObjectLevel level = Rule.Owner.Level;
			bool flag = (int)level == 0;
			bool flag2 = (int)level == 1;
			if (flag || flag2)
			{
				Guid sPSiteId = Rule.Owner.SPSiteId;
				Guid guid = (flag ? Rule.Owner.SPWebId : Guid.Empty);
				Tuple<Guid, Guid> tuple = Tuple.Create(sPSiteId, guid);
				if (!ownerUriCache.TryGetValue(tuple, out value))
				{
					if (flag)
					{
						try
						{
							if (sPSiteId == site.ID)
							{
								SPWeb val = site.OpenWeb(guid);
								try
								{
									value = Tuple.Create(val.Title, val.Url);
								}
								finally
								{
									((IDisposable)val)?.Dispose();
								}
							}
							else
							{
								SPSite val2 = new SPSite(sPSiteId);
								try
								{
									if (val2 != null)
									{
										SPWeb val3 = site.OpenWeb(guid);
										try
										{
											value = Tuple.Create(val3.Title, val3.Url);
										}
										finally
										{
											((IDisposable)val3)?.Dispose();
										}
									}
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1978390u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Medium, "Could not retrieve query rule owner for web {0} from site {1}. This may be expected if the rule is defined in a separate farm or the user does not have access to that site:\n{2}", guid, sPSiteId, ex.ToString());
						}
					}
					else if (sPSiteId == site.ID)
					{
						value = Tuple.Create(site.RootWeb.Title, site.Url);
					}
					else
					{
						try
						{
							SPSite val4 = new SPSite(sPSiteId);
							try
							{
								if (val4 != null)
								{
									value = Tuple.Create(val4.RootWeb.Title, val4.Url);
								}
							}
							finally
							{
								((IDisposable)val4)?.Dispose();
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(2155616u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Medium, "Could not retrieve query rule owner for site {0}. This may be expected if the rule is defined in a separate farm or the user does not have access to that site.\n{2}", tuple, sPSiteId, ex2.ToString());
						}
					}
					ownerUriCache[tuple] = value;
				}
			}
			return value;
		}

		public string GetViewRuleUrl(bool serviceAppScopedReport, SPSite site, Guid searchAppId)
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			if (site == null)
			{
				throw new ArgumentException("site");
			}
			string format = (serviceAppScopedReport ? "/_admin/search/editqueryrule.aspx?view=1&Id={1}&level={2}" : "/_layouts/15/editqueryrule.aspx?view=1&Id={1}&level={2}");
			return site.MakeFullUrl(string.Format(CultureInfo.InvariantCulture, format, new object[3]
			{
				site.CompatibilityLevel,
				Id,
				GetQueryRulePageLevel(RawOwnerType, searchAppId)
			}));
		}
	}

	public const string TimeFrameDaily = "Day";

	public const string TimeFrameMonthly = "Month";

	internal const int MaxMonthsSearch = 13;

	internal const int MaxRows = 1000;

	private const int maxQueryRules = 5000;

	internal static readonly Guid[] ReportIds;

	internal static readonly PolicyResourceManager.Ids[] ReportNameIds;

	internal static readonly string[] ReportCategories;

	internal static readonly PolicyResourceManager.Ids ReportSubcategoryId;

	internal static readonly PolicyResourceManager.Ids[] ReportDescriptionIds;

	internal static readonly Hashtable[] ReportDefaultQueries;

	private static readonly int BestBetHitPrefix;

	private SPSite m_site;

	private SPWeb m_web;

	private AnalyticsReport.ReportScope m_scope;

	private SearchReportTypeId m_reportType;

	private bool m_bDaily;

	private Guid m_searchAppId;

	private SearchServiceApplication m_ssa;

	private SearchServiceApplicationProxy m_ssaproxy;

	private FederationManager m_sfedmgr;

	private QueryRuleCollection m_queryRules;

	private Dictionary<Guid, BestBet> m_allBestBets;

	private Dictionary<Guid, QueryRuleDetails> m_queryRuleDetails;

	private Dictionary<Tuple<Guid, Guid>, Tuple<string, string>> m_ownerUriCache;

	private int m_cTimePeriodsMax;

	private int m_cTimePeriodsProcessed;

	private DateTime m_timePeriod;

	private string[] m_rgstrColData;

	private AnalyticsReport.ReportScope Scope => m_scope;

	private bool ServiceAppScopedReport => m_scope == AnalyticsReport.ReportScope.ServiceApplication;

	private bool TenantAdminScopedReport => m_scope == AnalyticsReport.ReportScope.Tenant;

	private Guid TenantId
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

	private ISearchServiceApplication SearchServiceApp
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

	private FederationManager FederationManager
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

	bool IReportDataSource.HasMoreData
	{
		get
		{
			if (m_cTimePeriodsProcessed < m_cTimePeriodsMax)
			{
				return m_rgstrColData != null;
			}
			return false;
		}
	}

	static SearchTopAnalyticsReport()
	{
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		ReportIds = new Guid[16]
		{
			new Guid("{06DBB459-B6EF-46d1-9BFC-DEAE4B2BDA2D}"),
			new Guid("{8CF96EE8-C905-4301-BDC4-8FDCB557A3D3}"),
			new Guid("{5DD1C2FB-6048-440c-A60F-53B292E26CAC}"),
			new Guid("{73BD0B5A-08D9-4cd8-AD5B-EB49754A8949}"),
			new Guid("{6BFD13F3-048F-474f-A155-D799848BE4F1}"),
			new Guid("{6AE835FA-3C64-40a7-9E90-4F24453F2DFE}"),
			new Guid("{8B28F21C-4BDB-44b3-ADBE-01FDBE96E901}"),
			new Guid("{95AC3AEA-0564-4a7e-A0FC-F8FDFAB333F6}"),
			new Guid("{56928342-6E3B-4382-A14D-3F5F4F8B6979}"),
			new Guid("{A0A26A8C-BF99-48f4-A679-C283DE58A0C4}"),
			new Guid("{E628CB24-27F3-4331-A683-669B5D9B37F0}"),
			new Guid("{FBC9E2C1-49C9-44e7-8B6D-80D21C23F612}"),
			new Guid("{5E97860F-0595-4a07-B6C2-222E784DC3A8}"),
			new Guid("{318556B1-CABC-4fad-BBD5-C1BF8ED97AB1}"),
			new Guid("{22A16AE2-DED9-499d-934A-D2DDC00D406A}"),
			new Guid("{F1D70093-6FA0-4701-909D-C0ED502E3DF8}")
		};
		ReportNameIds = new PolicyResourceManager.Ids[8]
		{
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsTopQueriesDaily,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsTopQueriesMonthly,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsNoClickThroughDaily,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsNoClickThroughMonthly,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsNoResultsDaily,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsNoResultsMonthly,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsBestBetClickThroughDaily,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsBestBetClickThroughMonthly
		};
		ReportCategories = new string[2] { "AnalyticsSiteCollection", "AnalyticsSearch" };
		ReportSubcategoryId = PolicyResourceManager.Ids.Reporting_OOBReportAnalyticsSearchSubcategory;
		ReportDescriptionIds = new PolicyResourceManager.Ids[8]
		{
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsTopQueriesDescription,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsTopQueriesDescription,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsNoClickThroughDescription,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsNoClickThroughDescription,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsNoResultsDescription,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsNoResultsDescription,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsBestBetClickThroughDescription,
			PolicyResourceManager.Ids.Reporting_OOBReportSearchAnalyticsBestBetClickThroughDescription
		};
		BestBetHitPrefix = Guid.Empty.ToString("D").Length;
		bool[] array = new bool[2] { true, false };
		ReportDefaultQueries = new Hashtable[array.Length * 7];
		int num = 0;
		for (int i = 1; i <= 7; i++)
		{
			SearchReportTypeId reportType = (SearchReportTypeId)i;
			bool[] array2 = array;
			foreach (bool bDaily in array2)
			{
				ReportDefaultQueries[num] = CreateQuery(reportType, bDaily);
				num++;
			}
		}
	}

	private SearchTopAnalyticsReport()
	{
	}

	private static int GetReportIndex(SearchReportTypeId reportType, bool bDaily)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected I4, but got Unknown
		return 2 * (reportType - 1) + !bDaily;
	}

	public static ReportBase Create(SPSite site, SearchReportTypeId reportType, bool bDaily)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		int reportIndex = GetReportIndex(reportType, bDaily);
		return new ExcelTemplateReport(site, Utility.GetResourceString(ReportNameIds[reportIndex]), Utility.GetResourceString(ReportDescriptionIds[reportIndex]), GetTemplateFileName(site.CompatibilityLevel), typeof(SearchTopAnalyticsReport).FullName, typeof(SearchTopAnalyticsReportGenerator).FullName);
	}

	private static Hashtable CreateQuery(SearchReportTypeId reportType, bool bDaily)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected I4, but got Unknown
		Hashtable hashtable = new Hashtable(2);
		hashtable["Type"] = ((int)reportType).ToString(CultureInfo.InvariantCulture);
		hashtable["TimeFrame"] = (bDaily ? "Day" : "Month");
		return hashtable;
	}

	public static int AggregateReports(SPSite site, SearchReportTypeId reportType, bool bDaily, SPFolder folder)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		Hashtable query = CreateQuery(reportType, bDaily);
		ReportBase report = Create(site, reportType, bDaily);
		return report.AggregateReports(query, folder, (int reportNo) => ReportBase.GenerateReportFileName(PolicyResourceManager.Ids.IDS_Null, report.DefaultReportName, DateTime.Now, reportNo));
	}

	public static int AggregateReports(SPSite site, SearchReportTypeId reportType, bool bDaily, DirectoryInfo folder)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		Hashtable query = CreateQuery(reportType, bDaily);
		ReportBase report = Create(site, reportType, bDaily);
		return report.AggregateReports(query, folder, (int reportNo) => ReportBase.GenerateReportFileName(PolicyResourceManager.Ids.IDS_Null, report.DefaultReportName, DateTime.Now, reportNo));
	}

	public static void GenerateAndTransmitReport(SPSite site, SearchReportTypeId reportType, bool bDaily, HttpContext context)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		Hashtable query = CreateQuery(reportType, bDaily);
		ReportBase reportBase = Create(site, reportType, bDaily);
		reportBase.GenerateAndTransmitReport(query, context);
	}

	void IDisposable.Dispose()
	{
	}

	void IReportDataSource.StartQuery(SPSite site, Hashtable query)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		m_site = site;
		AnalyticsReport.ParseQuery(site, query, out m_scope, out m_web, out m_searchAppId, out m_ssa, out m_ssaproxy);
		string s = query["Type"] as string;
		string text = query["TimeFrame"] as string;
		m_reportType = (SearchReportTypeId)int.Parse(s, CultureInfo.InvariantCulture);
		if (string.IsNullOrEmpty(text) || text.Equals("Day", StringComparison.OrdinalIgnoreCase))
		{
			m_bDaily = true;
		}
		if ((int)m_reportType == 4)
		{
			QueryRuleManager queryRuleMgr = (((SPPersistedObject)(object)m_ssa != (SPPersistedObject)null) ? new QueryRuleManager(m_ssa) : new QueryRuleManager(m_ssaproxy));
			if ((ServiceAppScopedReport || TenantAdminScopedReport || !LoadQueryRules(queryRuleMgr, includeHigherLevels: true, includeLowerLevels: true, out m_queryRules, out m_allBestBets)) && !LoadQueryRules(queryRuleMgr, includeHigherLevels: true, includeLowerLevels: false, out m_queryRules, out m_allBestBets) && !LoadQueryRules(queryRuleMgr, includeHigherLevels: false, includeLowerLevels: false, out m_queryRules, out m_allBestBets))
			{
				throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsSearchTooManyQueryRules, 5000));
			}
			m_queryRuleDetails = new Dictionary<Guid, QueryRuleDetails>(m_queryRules.Count);
			foreach (QueryRule queryRule in m_queryRules)
			{
				m_queryRuleDetails[queryRule.Id] = new QueryRuleDetails(queryRule);
			}
			m_ownerUriCache = new Dictionary<Tuple<Guid, Guid>, Tuple<string, string>>();
		}
		m_timePeriod = Utility.GetUserCurrentLocalTime(m_site.RootWeb);
		if (m_bDaily)
		{
			m_timePeriod = m_timePeriod.AddDays(-1.0);
			m_cTimePeriodsMax = AnalyticsItemData.DailyHistoryLimit - 1;
		}
		else
		{
			if (m_timePeriod.Day == 1)
			{
				m_timePeriod = m_timePeriod.AddMonths(-1);
			}
			m_cTimePeriodsMax = 12;
		}
		m_rgstrColData = new string[8 + 1000 * SearchTopAnalyticsReportGenerator.DetermineMaxColumns(m_reportType, includeUrlCols: true)];
	}

	private bool LoadQueryRules(QueryRuleManager queryRuleMgr, bool includeHigherLevels, bool includeLowerLevels, out QueryRuleCollection queryRules, out Dictionary<Guid, BestBet> allBestBets)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		SearchQueryUsageAnalyticsReport.GetSearchObjectFilter(Scope, m_web, includeHigherLevels, includeLowerLevels, out var _, out var searchobjfilter);
		queryRules = queryRuleMgr.GetQueryRules(searchobjfilter);
		if (queryRules == null || queryRules.Count == 0 || queryRules.Count > 5000)
		{
			queryRules = null;
			allBestBets = null;
			return false;
		}
		allBestBets = new Dictionary<Guid, BestBet>();
		HashSet<SearchObjectOwner> hashSet = new HashSet<SearchObjectOwner>();
		foreach (QueryRule queryRule in queryRules)
		{
			if (!hashSet.Add(queryRule.Owner))
			{
				continue;
			}
			SPWeb val = m_web;
			bool flag = false;
			try
			{
				if ((int)queryRule.Owner.Level == 0 && val.ID != queryRule.Owner.SPWebId)
				{
					val = m_site.OpenWeb(queryRule.Owner.SPWebId);
					flag = true;
				}
				SearchObjectOwner val2 = new SearchObjectOwner(queryRule.Owner.Level, val);
				SearchObjectFilter val3 = new SearchObjectFilter(val2);
				BestBetCollection bestBets = queryRuleMgr.GetBestBets(val3);
				foreach (BestBet item in bestBets)
				{
					allBestBets[item.Id] = item;
				}
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(17150272u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.High, "File not found <name>{0}</name> - Skipping query rule for SPWebId: {1}", ex.FileName, queryRule.Owner.SPWebId);
			}
			finally
			{
				if (flag && val != null)
				{
					val.Dispose();
				}
			}
		}
		return true;
	}

	void IReportDataSource.StartReport(Hashtable parameters)
	{
	}

	string[] IReportDataSource.GetNextDataRow()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected I4, but got Unknown
		bool flag = false;
		while (!flag && m_cTimePeriodsProcessed < m_cTimePeriodsMax)
		{
			string text = ReportBase.StrPrettyDateInWebLocale(m_site.RootWeb, m_timePeriod, (SPDateFormat)(m_bDaily ? 1 : 5));
			int reportIndex = GetReportIndex(m_reportType, m_bDaily);
			string resourceString = Utility.GetResourceString(ReportNameIds[reportIndex]);
			string resourceString2 = Utility.GetResourceString(ReportDescriptionIds[reportIndex]);
			string reportDescriptionUrl = GetReportDescriptionUrl();
			string resourceString3 = Utility.GetResourceString(PolicyResourceManager.Ids.SearchTopAnalyticsReportWorksheetTitle, resourceString, text);
			string oStr = AnalyticsReport.SanitizeWorksheetName(text);
			m_rgstrColData[0] = ReportBase.StrPrettyPrint(oStr);
			m_rgstrColData[1] = ReportBase.StrPrettyPrint(resourceString3);
			m_rgstrColData[2] = ReportBase.StrPrettyPrint(((int)m_reportType).ToString(CultureInfo.InvariantCulture));
			m_rgstrColData[3] = ReportBase.StrPrettyPrint(resourceString2);
			m_rgstrColData[4] = ReportBase.StrPrettyPrint(reportDescriptionUrl);
			m_rgstrColData[5] = ReportBase.StrPrettyPrint(AnalyticsReport.GetReportScopeName(Scope, m_site.RootWeb.Title, m_site.Url));
			m_rgstrColData[6] = ReportBase.StrPrettyPrint(m_site.Url);
			int dataIdx = 8;
			int num = FetchRows(ref dataIdx);
			m_rgstrColData[7] = ReportBase.StrPrettyPrint(num);
			m_cTimePeriodsProcessed++;
			if (m_bDaily)
			{
				m_timePeriod = m_timePeriod.AddDays(-1.0);
			}
			else
			{
				m_timePeriod = m_timePeriod.AddMonths(-1);
			}
			flag = true;
		}
		if (!flag && m_rgstrColData != null)
		{
			m_rgstrColData = null;
		}
		return m_rgstrColData;
	}

	private string GetReportDescriptionUrl()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)m_reportType != 1)
		{
			return GetViewRulesUrl();
		}
		return string.Empty;
	}

	private string GetViewRulesUrl()
	{
		return m_site.MakeFullUrl(string.Format(CultureInfo.InvariantCulture, "/_layouts/{0}/listqueryrules.aspx?level={1}", new object[2]
		{
			m_site.CompatibilityLevel,
			GetQueryRulePageLevel((SearchObjectLevel)Scope, m_searchAppId)
		}));
	}

	private static string GetQueryRulePageLevel(SearchObjectLevel level, Guid searchAppId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		return (int)level switch
		{
			0 => "site", 
			1 => "sitecol", 
			2 => "tenant", 
			3 => "service&appid=" + searchAppId.ToString(), 
			_ => string.Empty, 
		};
	}

	private int FetchRows(ref int dataIdx)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			bool flag = (int)m_reportType == 1;
			bool flag2 = (int)m_reportType == 4;
			Guid guid;
			Guid guid2;
			if (ServiceAppScopedReport)
			{
				guid = Guid.Empty;
				guid2 = Guid.Empty;
			}
			else if (TenantAdminScopedReport)
			{
				guid = TenantId;
				guid2 = TenantId;
			}
			else
			{
				guid = TenantId;
				guid2 = m_site.ID;
			}
			DateTime dateTime = new DateTime(m_timePeriod.Ticks, DateTimeKind.Utc);
			IList<QueryReportData> searchReport = ((IAnalyticsServiceApplication)SearchServiceApp).GetSearchReport((!flag2) ? 1 : 5, guid, guid2, dateTime, m_bDaily, 1000u);
			List<QueryReportDataEx> queries = (flag ? GetTopQueryData(guid, guid2, searchReport) : ((!flag2) ? GetApplicableQueryData(guid, guid2, searchReport) : GetBestBetQueryData(guid, guid2, searchReport)));
			return FillQueryData(queries, ref dataIdx);
		}
		catch (FaultException ex)
		{
			ULS.SendTraceTag(843866u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Unexpected, "Could not retrieve search top {0} report data for {1}:\n{2}", m_reportType, m_site.Url, ex.ToString());
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportUnavailable), (Exception)ex);
		}
	}

	private List<QueryReportDataEx> GetTopQueryData(Guid tenantId, Guid siteId, IList<QueryReportData> topQueries)
	{
		if (topQueries != null && topQueries.Count > 0)
		{
			IAnalyticsItemData queryCount = SearchQueryUsageAnalyticsReport.GetQueryCount(SearchServiceApp, Scope, 4, tenantId, siteId, Guid.Empty);
			int num = ((queryCount != null) ? queryCount.TotalHits : 0);
			if (num > 0)
			{
				List<QueryReportDataEx> list = new List<QueryReportDataEx>(topQueries.Count);
				foreach (QueryReportData topQuery in topQueries)
				{
					list.Add(new QueryReportDataEx(topQuery.Scope, topQuery.Query, num, topQuery.Count));
				}
				list.Sort(CompareTopReportData);
				return list;
			}
		}
		return null;
	}

	private List<QueryReportDataEx> GetBestBetQueryData(Guid tenantId, Guid siteId, IList<QueryReportData> topQueries)
	{
		List<QueryReportDataEx> list = new List<QueryReportDataEx>(topQueries.Count);
		if (topQueries != null && topQueries.Count > 0)
		{
			foreach (QueryReportData topQuery in topQueries)
			{
				if (Guid.TryParse(topQuery.Query, out var result) && m_queryRuleDetails.TryGetValue(result, out var value))
				{
					list.Add(new BestBetReportData(m_allBestBets, topQuery, value));
					continue;
				}
				ULS.SendTraceTag(1978392u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.High, "Skipping queries with query rule '{0}' because it cannot be found at or above the current scope.", topQuery.Query);
			}
			if (list.Count > 0)
			{
				list.Sort(CompareQueryReportDataExByQuery);
				IList<QueryReportData> ilist = ((IAnalyticsServiceApplication)SearchServiceApp).GetSearchReport(7, tenantId, siteId, m_timePeriod, m_bDaily, 1000u);
				if (ilist != null && ilist.Count > 0)
				{
					Utility.SortIList(ref ilist, CompareQueryReportDataByQuery);
					MergeQueries(list, ilist, CompareQueryReportDataByQuery2, delegate(QueryReportDataEx topQuery, QueryReportData applicableQuery)
					{
						topQuery.TotalCount = applicableQuery.Count;
					});
					IList<QueryReportData> ilist2 = ((IAnalyticsServiceApplication)SearchServiceApp).GetSearchReport(6, tenantId, siteId, m_timePeriod, m_bDaily, 1000u);
					if (ilist2 != null && ilist2.Count > 0)
					{
						Utility.SortIList(ref ilist2, CompareQueryReportDataByQuery);
						MergeQueries(list, ilist2, MergeBestBetReportDataWithBestBetHit, delegate(QueryReportDataEx topQuery, QueryReportData applicableQuery)
						{
							BestBetReportData bestBetReportData = (BestBetReportData)topQuery;
							string bestBetUrl = applicableQuery.Query.Substring(BestBetHitPrefix);
							bestBetReportData.RecordBestBetHits(bestBetUrl, applicableQuery.Count);
						});
					}
				}
			}
		}
		if (m_queryRuleDetails.Count > 0)
		{
			List<QueryReportDataEx> list2 = new List<QueryReportDataEx>(m_queryRuleDetails.Count);
			foreach (QueryRuleDetails value2 in m_queryRuleDetails.Values)
			{
				list2.Add(new BestBetReportData(m_allBestBets, Guid.Empty, value2));
			}
			if (list.Count > 0)
			{
				list2.Sort(CompareQueryReportDataExByQueryIgnoreScope);
				list.Sort(CompareQueryReportDataExByQueryIgnoreScope);
				MergeQueries(list2, list, CompareQueryReportDataExByQueryIgnoreScope, delegate(QueryReportDataEx rollupQuery, QueryReportDataEx scopeSpecificQuery)
				{
					BestBetReportData bestBetReportData = (BestBetReportData)rollupQuery;
					bestBetReportData.AggregateFrom((BestBetReportData)scopeSpecificQuery);
				});
			}
			list.AddRange(list2);
		}
		list.Sort(CompareBestBetReportData);
		return list;
	}

	private List<QueryReportDataEx> GetApplicableQueryData(Guid tenantId, Guid siteId, IList<QueryReportData> topQueries)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		if (topQueries != null && topQueries.Count > 0)
		{
			IList<QueryReportData> ilist = ((IAnalyticsServiceApplication)SearchServiceApp).GetSearchReport((int)m_reportType, tenantId, siteId, m_timePeriod, m_bDaily, 1000u);
			if (ilist != null && ilist.Count > 0)
			{
				Utility.SortIList(ref topQueries, CompareQueryReportDataByQuery);
				Utility.SortIList(ref ilist, CompareQueryReportDataByQuery);
				List<QueryReportDataEx> queries = new List<QueryReportDataEx>(ilist.Count);
				MergeQueries(topQueries, ilist, CompareQueryReportDataByQuery, delegate(QueryReportData topQuery, QueryReportData applicableQuery)
				{
					queries.Add(new QueryReportDataEx(topQuery, applicableQuery.Count));
				});
				queries.Sort(CompareKVPQueryReportDataByCountDesc);
				return queries;
			}
		}
		return null;
	}

	private int FillQueryData(List<QueryReportDataEx> queries, ref int dataIdx)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		bool isTopQueryReport = (int)m_reportType == 1;
		bool flag = (int)m_reportType == 4;
		if (queries == null || queries.Count == 0)
		{
			ULS.SendTraceTag(2119258u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Verbose, "No report data for search top {0} report data for scope {1}, url {2}", m_reportType, Scope, m_site.Url);
			return 0;
		}
		IEnumerable<QueryReportDataEx> enumerable = ((!flag) ? queries.Where((QueryReportDataEx queryData) => queryData.TotalCount > 0 && queryData.TotalCount > queryData.FailedCount) : queries.Where((QueryReportDataEx queryData) => queryData.Scope == Guid.Empty || ((BestBetReportData)queryData).FiredCount > 0));
		Guid? guid = null;
		string value = null;
		List<Guid> list = new List<Guid>();
		string resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.SearchReportAllSources);
		foreach (QueryReportDataEx item in enumerable)
		{
			if (!(item.Scope == Guid.Empty) && (!guid.HasValue || guid.Value != item.Scope))
			{
				guid = item.Scope;
				list.Add(item.Scope);
			}
		}
		IDictionary<Guid, string> sourceNamesByIds = FederationManager.GetSourceNamesByIds((IEnumerable<Guid>)list);
		guid = null;
		foreach (QueryReportDataEx item2 in enumerable)
		{
			if (!guid.HasValue || guid.Value != item2.Scope)
			{
				guid = item2.Scope;
				if (item2.Scope == Guid.Empty)
				{
					value = resourceString;
				}
				else if (!sourceNamesByIds.TryGetValue(item2.Scope, out value))
				{
					value = null;
					ULS.SendTraceTag(1650709u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.High, "Skipping queries with query scope '{0}' because it cannot be found.", item2.Scope);
				}
			}
			if (value == null)
			{
				ULS.SendTraceTag(1650710u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Medium, "Skipping query {0} with query scope '{1}' because the query scope cannot be found.", item2.Query, item2.Scope);
			}
			else
			{
				num = ((!flag) ? (num + FillQueryData(item2, isTopQueryReport, value, ref dataIdx)) : (num + FillBestBetData((BestBetReportData)item2, value, ref dataIdx)));
			}
		}
		return num;
	}

	private int FillQueryData(QueryReportDataEx queryData, bool isTopQueryReport, string scopeName, ref int dataIdx)
	{
		m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(scopeName);
		m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(queryData.Query);
		m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(isTopQueryReport ? queryData.ApplicableCount : queryData.TotalCount);
		double num = Math.Round(100.0 * queryData.ApplicableQueryPercentage, 2);
		m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(num);
		return 1;
	}

	private int FillBestBetData(BestBetReportData bestBetData, string scopeName, ref int dataIdx)
	{
		int num = 0;
		if (bestBetData.BestBetHits != null && bestBetData.BestBetHits.Count > 0)
		{
			List<Tuple<string, string, int>> list = new List<Tuple<string, string, int>>(bestBetData.BestBetHits.Values);
			list.Sort((Tuple<string, string, int> bestBetHitData1, Tuple<string, string, int> bestBetHitData2) => bestBetHitData1.Item3.CompareTo(bestBetHitData2.Item3));
			foreach (Tuple<string, string, int> item in list)
			{
				num += FillBestBetData(bestBetData, scopeName, item, ref dataIdx);
			}
		}
		else
		{
			num += FillBestBetData(bestBetData, scopeName, null, ref dataIdx);
		}
		return num;
	}

	private int FillBestBetData(BestBetReportData bestBetData, string scopeName, Tuple<string, string, int> bestBetHitData, ref int dataIdx)
	{
		if (dataIdx + 100 >= m_rgstrColData.Length)
		{
			string[] array = new string[m_rgstrColData.Length * 2];
			m_rgstrColData.CopyTo(array, 0);
			m_rgstrColData = array;
		}
		m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(scopeName);
		m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(bestBetData.Details.DisplayName);
		m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(bestBetData.Details.GetViewRuleUrl(ServiceAppScopedReport, m_site, m_searchAppId));
		Tuple<string, string> tuple = bestBetData.Details.DetermineOwnerUri(m_site, m_ownerUriCache);
		if (tuple != null)
		{
			m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(tuple.Item1);
			m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(tuple.Item2);
		}
		else
		{
			m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(string.Empty);
			m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(string.Empty);
		}
		m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(bestBetData.Details.OwnerType);
		m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(bestBetData.Details.Terms);
		m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(bestBetData.FiredCount);
		if (bestBetHitData != null)
		{
			m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(bestBetHitData.Item1);
			m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(bestBetHitData.Item2);
			bestBetData.ApplicableCount = bestBetHitData.Item3;
			m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(bestBetData.ApplicableCount);
			double num = Math.Round(100.0 * bestBetData.ApplicableQueryPercentage, 2);
			m_rgstrColData[dataIdx++] = ReportBase.StrPrettyPrint(num);
		}
		else
		{
			dataIdx += 4;
		}
		return 1;
	}

	private static void MergeQueries<T1, T2>(IList<T1> topQueries, IList<T2> applicableQueries, Func<T1, T2, int> comparer, Action<T1, T2> mergeFunc)
	{
		int num = 0;
		IEnumerator<T1> enumerator = topQueries.GetEnumerator();
		IEnumerator<T2> enumerator2 = applicableQueries.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return;
		}
		while (num == 0 && enumerator2.MoveNext())
		{
			do
			{
				num = comparer(enumerator.Current, enumerator2.Current);
				if (num < 0)
				{
					if (!enumerator.MoveNext())
					{
						break;
					}
				}
				else if (num > 0)
				{
					if (!enumerator2.MoveNext())
					{
						break;
					}
				}
				else
				{
					mergeFunc(enumerator.Current, enumerator2.Current);
				}
			}
			while (num != 0);
		}
	}

	private static int CompareQueryReportDataByQuery(QueryReportData data1, QueryReportData data2)
	{
		if (data1 == null)
		{
			if (data2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (data2 == null)
		{
			return 1;
		}
		if (data1.Scope != data2.Scope)
		{
			return data1.Scope.CompareTo(data2.Scope);
		}
		return string.Compare(data1.Query, data2.Query, StringComparison.OrdinalIgnoreCase);
	}

	private static int CompareQueryReportDataByQuery2(QueryReportDataEx data1, QueryReportData data2)
	{
		if (data2 == null)
		{
			return 1;
		}
		if (data1.Scope != data2.Scope)
		{
			return data1.Scope.CompareTo(data2.Scope);
		}
		return string.Compare(data1.Query, data2.Query, StringComparison.OrdinalIgnoreCase);
	}

	private static int CompareQueryReportDataExByQuery(QueryReportDataEx data1, QueryReportDataEx data2)
	{
		if (data2 == null)
		{
			return 1;
		}
		if (data1.Scope != data2.Scope)
		{
			return data1.Scope.CompareTo(data2.Scope);
		}
		return string.Compare(data1.Query, data2.Query, StringComparison.OrdinalIgnoreCase);
	}

	private static int CompareQueryReportDataExByQueryIgnoreScope(QueryReportDataEx data1, QueryReportDataEx data2)
	{
		if (data2 == null)
		{
			return 1;
		}
		return string.Compare(data1.Query, data2.Query, StringComparison.OrdinalIgnoreCase);
	}

	private static int MergeBestBetReportDataWithBestBetHit(QueryReportDataEx data1, QueryReportData data2)
	{
		if (data2 == null)
		{
			return 1;
		}
		if (data1.Scope != data2.Scope)
		{
			return data1.Scope.CompareTo(data2.Scope);
		}
		if (data2.Query.StartsWith(data1.Query, StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}
		return string.Compare(data1.Query, data2.Query, StringComparison.OrdinalIgnoreCase);
	}

	private static int CompareKVPQueryReportDataByCountDesc(QueryReportDataEx data1, QueryReportDataEx data2)
	{
		if (data1.Scope != data2.Scope)
		{
			return data1.Scope.CompareTo(data2.Scope);
		}
		int num = data2.TotalCount.CompareTo(data1.TotalCount);
		if (num == 0)
		{
			num = string.Compare(data1.Query, data2.Query, StringComparison.OrdinalIgnoreCase);
		}
		return num;
	}

	private static int CompareTopReportData(QueryReportDataEx data1, QueryReportDataEx data2)
	{
		if (data1.Scope != data2.Scope)
		{
			return data1.Scope.CompareTo(data2.Scope);
		}
		int num = data2.ApplicableCount.CompareTo(data1.ApplicableCount);
		if (num == 0)
		{
			num = string.Compare(data1.Query, data2.Query, StringComparison.OrdinalIgnoreCase);
		}
		return num;
	}

	private static bool CheckDescendentLevels(SearchObjectLevel level)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)level != 3)
		{
			return (int)level == 2;
		}
		return true;
	}

	private static int CompareSearchOwner(SearchObjectOwner owner1, SearchObjectOwner owner2)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (owner1 == null)
		{
			if (owner2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (owner2 == null)
		{
			return 1;
		}
		int num;
		if (CheckDescendentLevels(owner1.Level) && CheckDescendentLevels(owner2.Level))
		{
			num = owner1.SPSiteId.CompareTo(owner2.SPSiteId);
			if (num == 0)
			{
				num = ((Enum)owner2.Level).CompareTo((object)owner1.Level);
				if (num == 0 && (int)owner1.Level == 0)
				{
					num = owner1.SPWebId.CompareTo(owner2.SPWebId);
				}
			}
		}
		else
		{
			num = ((Enum)owner2.Level).CompareTo((object)owner1.Level);
		}
		return num;
	}

	private static int CompareBestBetReportData(QueryReportDataEx data1, QueryReportDataEx data2)
	{
		if (data1.Scope != data2.Scope)
		{
			return data1.Scope.CompareTo(data2.Scope);
		}
		BestBetReportData bestBetReportData = data1 as BestBetReportData;
		BestBetReportData bestBetReportData2 = data2 as BestBetReportData;
		int num = CompareSearchOwner(bestBetReportData.Details.Rule.Owner, bestBetReportData2.Details.Rule.Owner);
		if (num == 0)
		{
			num = bestBetReportData2.FiredCount.CompareTo(bestBetReportData.FiredCount);
			if (num == 0)
			{
				num = data1.ApplicableQueryPercentage.CompareTo(data2.ApplicableQueryPercentage);
				if (num == 0)
				{
					num = string.Compare(bestBetReportData.Details.Rule.DisplayName, bestBetReportData2.Details.Rule.DisplayName, StringComparison.CurrentCulture);
					if (num == 0)
					{
						num = string.Compare(data1.Query, data2.Query, StringComparison.OrdinalIgnoreCase);
					}
				}
			}
		}
		return num;
	}

	internal static int CompareResultSource(ISource source1, ISource source2)
	{
		if (source1 == null)
		{
			if (source2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (source2 == null)
		{
			return 1;
		}
		int num = CompareSearchOwner(source1.Owner, source2.Owner);
		if (num == 0)
		{
			num = string.Compare(source1.Name, source2.Name, StringComparison.CurrentCulture);
			if (num == 0)
			{
				num = source1.Id.CompareTo(source2.Id);
			}
		}
		return num;
	}

	internal static string GetTemplateFileName(int siteCompatibilityLevel)
	{
		return Path.Combine(ReportingFeatureReceiver.GetReportTemplatesDirectory(siteCompatibilityLevel), "analytics.xlsx");
	}
}
