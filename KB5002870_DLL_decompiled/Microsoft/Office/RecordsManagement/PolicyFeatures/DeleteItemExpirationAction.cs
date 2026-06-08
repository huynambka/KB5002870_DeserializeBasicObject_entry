using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Net;
using System.Xml;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.RecordsManagement.SearchAndProcess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

internal class DeleteItemExpirationAction : BaseExpirationAction
{
	private const string AllIndexedItemsQuery = "";

	private const string SearchFullUrlKey = "FullUrl";

	private const string CreatedItemHoldPeriodFormatString = "Created>={0}";

	private const string ModifiedItemHoldPeriodFormatString = "(Created>={0} OR LastModifiedTime>={0})";

	private const int CrawlLogErrorLevel_Warning = 1;

	private const int CrawlLogErrorLevel_Error = 2;

	private bool m_bRecycle;

	private HoldSettings m_holdSettings;

	private TenantHoldSettings m_tenantHoldSettings;

	private bool m_tenantOnHold;

	private string m_webServerRelativeUrl;

	private bool m_bWebOnHold;

	private IList<HoldInfo> m_applicableHolds;

	private IList<HoldInfo> m_applicableTenantHolds;

	private bool m_bWebUsesQBE;

	private bool m_bWebTimeBasedOnly = true;

	private DateTime m_WebOldestCreatedTimeBasedHoldDate = DateTime.MaxValue;

	private DateTime m_WebOldestModifiedTimeBasedHoldDate = DateTime.MaxValue;

	private bool m_bPreservationList;

	private HashSet<string> m_recordsOkToDelete;

	private static Guid SetRetentionSearchClientKillSwitch = new Guid("F953FA99-9B30-42C8-945E-A5A7C42819F7");

	private ExpirationPostActions DefaultActions
	{
		get
		{
			if (m_bRecycle)
			{
				return ExpirationPostActions.Audit | ExpirationPostActions.Recycle;
			}
			return ExpirationPostActions.Audit | ExpirationPostActions.Delete;
		}
	}

	protected override void PrepareForSite(SPSite site)
	{
		base.PrepareForSite(site);
		m_holdSettings = new HoldSettings(site);
		if (SPComplianceUtility.IsGlobalHoldFlightEnabled(site) && site.SiteSubscription != null)
		{
			m_tenantHoldSettings = new TenantHoldSettings(site.SiteSubscription);
		}
	}

	protected override void PrepareForWeb(SPWeb web)
	{
		base.PrepareForWeb(web);
		m_webServerRelativeUrl = web.ServerRelativeUrl;
		m_applicableHolds = null;
		m_bWebUsesQBE = false;
		m_bWebTimeBasedOnly = true;
		m_bWebOnHold = m_holdSettings != null && m_holdSettings.IsOnHold(web.ServerRelativeUrl, out m_applicableHolds, out m_bWebUsesQBE, out m_bWebTimeBasedOnly);
		List<HoldInfo> excludedHolds = m_holdSettings.GetExcludedHolds();
		bool flag = PreservationUtility.IsExcluded(web, m_tenantHoldSettings, excludedHolds);
		m_tenantOnHold = !flag && m_tenantHoldSettings != null && m_tenantHoldSettings.HasHold(web.Site, out m_applicableTenantHolds);
		if (m_applicableTenantHolds == null)
		{
			return;
		}
		if (m_applicableHolds != null)
		{
			foreach (HoldInfo applicableTenantHold in m_applicableTenantHolds)
			{
				m_applicableHolds.Add(applicableTenantHold);
			}
			return;
		}
		m_applicableHolds = m_applicableTenantHolds;
	}

	private void PreparePreservationListInQBE(SPList list)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Generate preservation list expiration manifest for site " + list.ParentWebUrl);
		try
		{
			if (SearchAndProcessUtilities.GetSearchEngine(list.ParentWeb.Site) is ISearchProvider2 searchProvider)
			{
				ProcessQuery(searchProvider, list, "", null, DateTime.MaxValue, HoldPeriodSourceColumn.Created, m_recordsOkToDelete, include: true);
				if (m_recordsOkToDelete.Count <= 0)
				{
					return;
				}
				string fullUrl = SPUtility.GetFullUrl(list.ParentWeb.Site, SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.ServerRelativePath));
				ProcessCrawlLog(searchProvider, list.ParentWeb.Site, fullUrl, m_recordsOkToDelete, 1);
				if (m_recordsOkToDelete.Count <= 0)
				{
					return;
				}
				ProcessCrawlLog(searchProvider, list.ParentWeb.Site, fullUrl, m_recordsOkToDelete, 2);
				{
					foreach (HoldInfo applicableHold in m_applicableHolds)
					{
						if (m_recordsOkToDelete.Count != 0)
						{
							ProcessQuery(searchProvider, list, applicableHold.Query, applicableHold.Culture, applicableHold.TimeBasedHoldDate, applicableHold.ItemHoldPeriodSourceColumn, m_recordsOkToDelete, include: false);
							continue;
						}
						break;
					}
					return;
				}
			}
			ULS.SendTraceTag(2359447u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Search and process search engine does not implement ISearchProvider2, so QBE processing is disabled.");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void UpdateTimeBasedHoldDates()
	{
		m_WebOldestCreatedTimeBasedHoldDate = DateTime.UtcNow;
		m_WebOldestModifiedTimeBasedHoldDate = DateTime.UtcNow;
		foreach (HoldInfo applicableHold in m_applicableHolds)
		{
			if (applicableHold.ItemHoldPeriod > 0)
			{
				DateTime timeBasedHoldDate = applicableHold.TimeBasedHoldDate;
				switch (applicableHold.ItemHoldPeriodSourceColumn)
				{
				case HoldPeriodSourceColumn.Created:
					if (m_WebOldestCreatedTimeBasedHoldDate > timeBasedHoldDate)
					{
						m_WebOldestCreatedTimeBasedHoldDate = timeBasedHoldDate;
					}
					break;
				case HoldPeriodSourceColumn.Modified:
					if (m_WebOldestModifiedTimeBasedHoldDate > timeBasedHoldDate)
					{
						m_WebOldestModifiedTimeBasedHoldDate = timeBasedHoldDate;
					}
					break;
				}
				continue;
			}
			m_WebOldestModifiedTimeBasedHoldDate = DateTime.MinValue;
			m_WebOldestCreatedTimeBasedHoldDate = DateTime.MinValue;
			break;
		}
	}

	protected override void PrepareForList(SPList list)
	{
		base.PrepareForList(list);
		if (m_recordsOkToDelete != null)
		{
			m_recordsOkToDelete.Clear();
		}
		m_bPreservationList = PreservationUtility.IsPreservationList(list);
		if (!m_bPreservationList)
		{
			return;
		}
		ULS.SendTraceTag(95199u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Preparing to run preservation list retention action for preservation list in web {0}, which is {1}on hold and does {2}use QBE.", list.ParentWebUrl, m_bWebOnHold ? string.Empty : "not ", m_bWebUsesQBE ? string.Empty : "not ");
		if ((!m_bWebOnHold && !m_tenantOnHold) || list.ItemCount <= 0)
		{
			return;
		}
		if (m_recordsOkToDelete == null)
		{
			m_recordsOkToDelete = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		}
		try
		{
			if (m_bWebOnHold)
			{
				PreparePreservationListInQBE(list);
			}
			else if (m_tenantOnHold)
			{
				UpdateTimeBasedHoldDates();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2359448u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "QBE processing failed. {2}{0} {2}Stack: {2}{1}", ex.Message, ex.StackTrace, Environment.NewLine);
			m_recordsOkToDelete.Clear();
		}
	}

	private static void ProcessCrawlLog(ISearchProvider2 searchProvider, SPSite site, string fullListURL, HashSet<string> manifest, int errorLevel)
	{
		try
		{
			DataTable crawledUrls = searchProvider.GetCrawledUrls(site, getCountOnly: false, 2147483647L, fullListURL, isLike: true, -1, errorLevel, -1, DateTime.MinValue, DateTime.MaxValue);
			foreach (DataRow row in crawledUrls.Rows)
			{
				string text = row["FullUrl"] as string;
				if (!string.IsNullOrEmpty(text))
				{
					text = CommonUtilities.GetServerRelativeUrlFromFullUrl(text);
					manifest.Remove(text);
				}
			}
		}
		catch
		{
			ULS.SendTraceTag(2127111u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Preservation: Query Based Expiration: Unable to retrieve crawl log entries for list [{0}], with errorLevel [{1}]", fullListURL, errorLevel);
			throw;
		}
	}

	private static bool ShouldSetRetentionSearchClient()
	{
		return !SPKillSwitch.IsActivated(SetRetentionSearchClientKillSwitch, "01/23/2018", "SetRetentionSearchClientKillSwitch");
	}

	private static void ProcessQuery(ISearchProvider searchProvider, SPList list, string query, CultureInfo culture, DateTime tbhDate, HoldPeriodSourceColumn tbhSourceColumn, HashSet<string> manifest, bool include)
	{
		try
		{
			SearchParameters searchParameters = new SearchParameters();
			string keywordQuery;
			if (tbhDate != DateTime.MaxValue)
			{
				string format = "Created>={0}";
				switch (tbhSourceColumn)
				{
				case HoldPeriodSourceColumn.Created:
					format = "Created>={0}";
					break;
				case HoldPeriodSourceColumn.Modified:
					format = "(Created>={0} OR LastModifiedTime>={0})";
					break;
				}
				string item = string.Format(CultureInfo.InvariantCulture, format, new object[1] { tbhDate.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture) });
				List<string> list2 = new List<string>(2);
				list2.Add(query);
				list2.Add(item);
				keywordQuery = DiscoverySearchKQLQueryBuilder.ConcatenateQueries(list2, false);
			}
			else
			{
				keywordQuery = query;
			}
			searchParameters.KeywordQuery = keywordQuery;
			searchParameters.ContextualScopePath = SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(list.ParentWeb.Path), SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.Path));
			searchParameters.EnableQueryRules = false;
			searchParameters.EnableStemming = false;
			if (ShouldSetRetentionSearchClient())
			{
				searchParameters.ClientType = "IPRetentionSearch";
			}
			if (culture != null)
			{
				searchParameters.LCID = culture.LCID;
			}
			SPSite site = list.ParentWeb.Site;
			if (SPComplianceUtility.IsAppAuthSearchFlightEnabled(site))
			{
				ICredentials appAuthCredentials = SPComplianceUtility.GetAppAuthCredentials(site);
				searchParameters.Credentials = appAuthCredentials;
			}
			ISearchEnumerator searchEnumerator = searchProvider.PerformSearch(searchParameters, list.ParentWeb);
			while (searchEnumerator.MoveNext())
			{
				if (searchEnumerator.IsNull)
				{
					continue;
				}
				string text = (string)searchEnumerator.Current;
				if (!string.IsNullOrEmpty(text))
				{
					text = CommonUtilities.GetServerRelativeUrlFromFullUrl(text);
					if (include)
					{
						manifest.Add(text);
					}
					else
					{
						manifest.Remove(text);
					}
				}
			}
		}
		catch
		{
			ULS.SendTraceTag(2127112u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Preservation: Query Based Expiration: Unable to retrieve search results for list [{0}]", list.RootFolder.ServerRelativePath);
			throw;
		}
	}

	public DeleteItemExpirationAction(bool bRecycle)
	{
		m_bRecycle = bRecycle;
	}

	protected override ExpirationPostActions RunExpirationWithPostActions(SPListItem item, XmlNode parametersData, DateTime expireDate)
	{
		if (!m_bWebOnHold && !m_tenantOnHold)
		{
			return DefaultActions;
		}
		if (m_bPreservationList)
		{
			if (m_bWebOnHold)
			{
				string item2 = SPUrlUtility.CombineUrl(m_webServerRelativeUrl, item.Url);
				if (m_recordsOkToDelete != null && m_recordsOkToDelete.Contains(item2))
				{
					ULS.SendTraceTag(22675780u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Deleting item {0} from preservation library in web {1}, siteUrl {2}, siteId {3}", ((SPItem)item).ID, item.Web.ID, item.Web.Site.Url, item.Web.Site.ID);
					return DefaultActions;
				}
			}
			else if (m_tenantOnHold && m_WebOldestCreatedTimeBasedHoldDate > PreservationUtility.GetCreatedDate(item) && m_WebOldestModifiedTimeBasedHoldDate > PreservationUtility.GetModifiedDate(item))
			{
				ULS.SendTraceTag(22675781u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Deleting item {0} from preservation library in web {1}, siteUrl {2}, siteId {3}", ((SPItem)item).ID, item.Web.ID, item.Web.Site.Url, item.Web.Site.ID);
				return DefaultActions;
			}
		}
		else if (m_bWebUsesQBE)
		{
			return DefaultActions;
		}
		return ExpirationPostActions.None;
	}
}
