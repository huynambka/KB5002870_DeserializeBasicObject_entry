using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA;

internal class LocalizedSiteMapInfo
{
	private static Lazy<LocalizedSiteMapInfo> _emptySiteMap = new Lazy<LocalizedSiteMapInfo>(delegate
	{
		LocalizedSiteMapInfo localizedSiteMapInfo = new LocalizedSiteMapInfo(expandedLinks: true);
		localizedSiteMapInfo.IsDummySiteMapCache = true;
		localizedSiteMapInfo.AddEntriesFromSiteMapDataSet(new SiteMapDataSet.SiteMapDataTable(), null);
		return localizedSiteMapInfo;
	});

	private static readonly IDictionary<Guid, string> pageGuidToPageTitleToken = new Dictionary<Guid, string>
	{
		{
			PageGuid.Approvals,
			"SITEMAP_APPROVAL_CENTER"
		},
		{
			PageGuid.Category_BusinessIntelligence,
			"SITEMAP_BUSINESS_INTELLIGENCE"
		},
		{
			PageGuid.Category_Main,
			"SITEMAP_PROJECT_WEB_APP"
		},
		{
			PageGuid.Category_MyWork,
			"SITEMAP_MY_WORK"
		},
		{
			PageGuid.Category_PersonalSettings,
			"SITEMAP_PERSONAL_SETTINGS"
		},
		{
			PageGuid.Category_PortfolioOptimizer,
			"SITEMAP_STRATEGY"
		},
		{
			PageGuid.Category_Projects,
			"SITEMAP_PROJECTS"
		},
		{
			PageGuid.Category_Reports,
			"SITEMAP_REPORTS"
		},
		{
			PageGuid.Category_Resources,
			"SITEMAP_RESOURCES"
		},
		{
			PageGuid.Category_ServerSettings,
			"SITEMAP_SERVER_SETTINGS"
		},
		{
			PageGuid.Category_Settings,
			"SITEMAP_SETTINGS"
		},
		{
			PageGuid.Default,
			"SITEMAP_HOME"
		},
		{
			PageGuid.DriverPrioritizationList,
			"SITEMAP_DRIVER_PRIORITIZATION"
		},
		{
			PageGuid.Drivers,
			"SITEMAP_DRIVER_LIBRARY"
		},
		{
			PageGuid.IssueRiskCenter,
			"SITEMAP_ISSUES_AND_RISKS"
		},
		{
			PageGuid.ManageDelegations,
			"SITEMAP_SET_UP_MY_DELEGATIONS"
		},
		{
			PageGuid.MgrNotification,
			"SITEMAP_MANAGE_MY_RESOURCE_ALERTS"
		},
		{
			PageGuid.MyLWP,
			"SITEMAP_PROPOSALS_AND_ACTIVITIES"
		},
		{
			PageGuid.MyTSSummary,
			"SITEMAP_MANAGE_TIMESHEETS"
		},
		{
			PageGuid.PortfolioOpenDialog,
			"SITEMAP_PORTFOLIO_ANALYSES"
		},
		{
			PageGuid.Projects,
			"SITEMAP_PROJECT_CENTER"
		},
		{
			PageGuid.Resources,
			"SITEMAP_RESOURCE_CENTER"
		},
		{
			PageGuid.Rules,
			"SITEMAP_RULES"
		},
		{
			PageGuid.SelfNotification,
			"SITEMAP_MANAGE_MY_ALERTS"
		},
		{
			PageGuid.SRHome,
			"SITEMAP_STATUS_REPORTS"
		},
		{
			PageGuid.Tasks,
			"SITEMAP_TASKS"
		},
		{
			PageGuid.Timesheet,
			"SITEMAP_TIMESHEET"
		},
		{
			PageGuid.WorkflowTasks,
			"SITEMAP_WORKFLOW_APPROVALS"
		}
	};

	public static LocalizedSiteMapInfo EmptySiteMap => _emptySiteMap.Value;

	public Dictionary<string, SiteMapValue> KeyLookup { get; set; }

	public SiteMapValue RootNode { get; set; }

	public bool ExpandedLinks { get; private set; }

	internal bool IsDummySiteMapCache { get; private set; }

	internal string PwaRelativeUrl { get; private set; }

	public LocalizedSiteMapInfo(bool expandedLinks)
	{
		KeyLookup = new Dictionary<string, SiteMapValue>();
		ExpandedLinks = expandedLinks;
		PwaRelativeUrl = ((SPContext.Current != null) ? SPContext.Current.Web.ServerRelativeUrl : string.Empty);
	}

	public void AddEntriesFromSiteMapDataSet(SiteMapDataSet.SiteMapDataTable siteMapDataTable, CultureInfo culture)
	{
		ULS.SendTraceTag(583510u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Building PWA Site map cache, SiteMapType: QuickLaunch");
		RootNode = LoadPWASiteMapData(siteMapDataTable, Guid.Empty, SiteMapType.QuickLaunch, culture);
		ULS.ShipAssertTag(583511u, ULSCat.msoulscat_PS_ProjectWebAccess, RootNode != null);
		ULS.SendTraceTag(583512u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Building PWA Site map global page, SiteMapType: GlobalPageCache");
		LoadPWASiteMapData(siteMapDataTable, Guid.Empty, SiteMapType.GlobalPageCache, culture);
	}

	private SiteMapValue LoadPWASiteMapData(SiteMapDataSet.SiteMapDataTable siteMapDataTable, Guid nodeID, SiteMapType siteMapType, CultureInfo culture)
	{
		SiteMapDataSet.SiteMapRow siteMapRow = null;
		SiteMapDataSet.SiteMapRow[] array = null;
		byte bSiteMapType = (byte)siteMapType;
		if (nodeID == Guid.Empty)
		{
			siteMapRow = siteMapDataTable.Rows.OfType<SiteMapDataSet.SiteMapRow>().FirstOrDefault((SiteMapDataSet.SiteMapRow smVal) => smVal.SM_PARENT_UID == Guid.Empty && smVal.SM_TYPE == bSiteMapType);
		}
		else
		{
			siteMapRow = siteMapDataTable.FindBySM_UIDSM_TYPE(nodeID, bSiteMapType);
		}
		if (siteMapRow == null)
		{
			ULS.SendTraceTag(7348385u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Could not find a site map row in the SiteMap DataSet for nodeID = {0}, SiteMapType = {1}", nodeID, bSiteMapType);
			if (!IsDummySiteMapCache)
			{
				return null;
			}
			return BuildEmptyRootNode();
		}
		SiteMapValue siteMapValue = new SiteMapValue();
		siteMapValue.BuiltIn = siteMapRow.SM_DEFAULT;
		siteMapValue.PwaServerRelativeUrl = PwaRelativeUrl;
		AddKeyAndUrl(siteMapValue, siteMapRow);
		siteMapValue.SiteMapUid = siteMapRow.SM_UID;
		siteMapValue.Title = GetLocalizedSiteMapTitle(siteMapRow.SM_UID, culture);
		siteMapValue.CustomTitle = (siteMapRow.IsSM_CUSTOM_TITLENull() ? null : siteMapRow.SM_CUSTOM_TITLE);
		siteMapValue.CustomUrl = (siteMapRow.IsSM_CUSTOM_URLNull() ? null : siteMapRow.SM_CUSTOM_URL);
		siteMapValue.HelpID = (siteMapRow.IsSM_HELP_IDNull() ? null : siteMapRow.SM_HELP_ID);
		siteMapValue.IsHidden = !siteMapRow.IsSM_HIDDENNull() && siteMapRow.SM_HIDDEN;
		siteMapValue.Order = siteMapRow.SM_ORDER;
		array = (from smVal in siteMapDataTable.Rows.OfType<SiteMapDataSet.SiteMapRow>()
			where smVal.SM_PARENT_UID == siteMapRow.SM_UID && smVal.SM_TYPE == bSiteMapType
			select smVal).ToArray();
		if (array != null)
		{
			SiteMapDataSet.SiteMapRow[] array2 = array;
			foreach (SiteMapDataSet.SiteMapRow siteMapRow2 in array2)
			{
				SiteMapValue siteMapValue2 = LoadPWASiteMapData(siteMapDataTable, siteMapRow2.SM_UID, siteMapType, culture);
				if (siteMapValue2 != null)
				{
					siteMapValue.AddChild(siteMapValue2);
					continue;
				}
				ULS.SendTraceTag(7348386u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "LoadPWASiteMapData return an empty child for SM_UID = {0}, SM_TYPE = {1}", siteMapRow.SM_UID, bSiteMapType);
			}
		}
		AddToKeyLookup(siteMapValue.Key, siteMapValue);
		return siteMapValue;
	}

	private SiteMapValue BuildEmptyRootNode()
	{
		ULS.SendTraceTag(918159u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Location is not PWA, building an empty site map root node");
		string text = HttpContext.Current.Request.RawUrl.ToLowerInvariant();
		SiteMapValue siteMapValue = new SiteMapValue();
		siteMapValue.Key = text;
		siteMapValue.Url = text;
		siteMapValue.CustomTitle = "RootNode";
		siteMapValue.CustomUrl = text;
		siteMapValue.BuiltIn = true;
		siteMapValue.Order = 0;
		return siteMapValue;
	}

	private void AddKeyAndUrl(SiteMapValue siteMapValue, SiteMapDataSet.SiteMapRow siteMapRow)
	{
		string key = string.Empty;
		string url = string.Empty;
		string text = string.Empty;
		if (siteMapValue.BuiltIn)
		{
			ULS.ShipAssertTag(1648837u, ULSCat.msoulscat_PS_ProjectWebAccess, !siteMapRow.IsSM_URLNull(), "SM_URL should not be DBNull for built-in sitemap node SM_UID = {0}", siteMapRow.SM_UID);
			if (!siteMapRow.IsSM_URLNull())
			{
				text = siteMapRow.SM_URL;
			}
			if (!string.IsNullOrEmpty(text))
			{
				key = SPUrlUtility.CombineUrl(PJContext.Current.ServerRelativeUrl, text);
				url = text;
			}
		}
		else
		{
			ULS.ShipAssertTag(583513u, ULSCat.msoulscat_PS_ProjectWebAccess, !siteMapRow.IsSM_CUSTOM_URLNull(), "SM_CUSTOM_URL should not be DBNull for custom sitemap node SM_UID = {0}", siteMapRow.SM_UID);
			if (!siteMapRow.IsSM_CUSTOM_URLNull())
			{
				text = siteMapRow.SM_CUSTOM_URL;
			}
			if (string.IsNullOrEmpty(text))
			{
				key = PSUtility.NewSequentialUid().ToString("D");
			}
			else
			{
				key = ((!text.StartsWith("http", StringComparison.OrdinalIgnoreCase)) ? SPUrlUtility.CombineUrl(PJContext.Current.ServerRelativeUrl, text) : text);
				url = text;
			}
		}
		siteMapValue.Key = key;
		siteMapValue.Url = url;
	}

	internal SiteMapValue LookupSiteMapValue(string key)
	{
		SiteMapValue value = null;
		KeyLookup.TryGetValue(key.ToLowerInvariant(), out value);
		return value;
	}

	internal void AddToKeyLookup(string key, SiteMapValue newSiteMapValue)
	{
		string key2 = newSiteMapValue.Key.ToLowerInvariant();
		if (!KeyLookup.ContainsKey(key2))
		{
			KeyLookup.Add(key2, newSiteMapValue);
		}
	}

	public static string GetLocalizedSiteMapTitle(Guid smUid, CultureInfo culture)
	{
		if (pageGuidToPageTitleToken.TryGetValue(smUid, out var value))
		{
			return PJUtility.GetLocalizedString(value, culture);
		}
		return string.Empty;
	}
}
