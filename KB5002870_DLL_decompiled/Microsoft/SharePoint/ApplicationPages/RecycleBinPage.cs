using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RecycleBinPage : LayoutsPageBase
{
	private const string c_queryparm_mysite = "mysite";

	private const int INT_E_ERROR_FILE_EXISTS = -2147024816;

	private const int INT_E_ERROR_FILE_NOT_FOUND = -2147024815;

	private const int SiteRecycleBinRowLimit = 200;

	private const int RecycleBinRowLimit = 50;

	private const int GearPageThreshold = 1;

	private static readonly Guid SecurityTrimmingKillSwitch = new Guid("abee692c-14c0-47c0-927c-a4e1daa12e4d");

	private static readonly Guid CheckODBKillSwitch = new Guid("D0EBBEF9-E755-426E-909B-8A07D05C7C10");

	private static readonly Guid SPListNextWebOptOut = new Guid("52E14B6F-B1BB-4969-B89B-C4FAA56745EF");

	private static readonly Guid SPListNextSiteOptOut = new Guid("E3540C7D-6BEA-403C-A224-1A12EAFEE4C4");

	private bool m_isClientRender;

	protected Repeater repeaterItems;

	protected HtmlTableRow noItemsMessage;

	protected bool m_admin;

	protected bool m_group;

	protected bool m_isMySiteRecycleBin;

	protected bool m_isQuickLaunchNavigation;

	protected string pageName = "RecycleBin";

	private SPPageReliabilityMonitor monitor;

	private SPRecycleBinItemCollectionPosition m_itemCollectionPosition = SPRecycleBinItemCollectionPosition.FirstPage;

	private SPRecycleBinItemCollectionPosition m_nextItemCollectionPosition;

	private bool m_isRedZoneFixFlightEnabled;

	private bool m_isRedZoneFixFlightEnabled_2;

	private SPRecycleBinOrderBy m_orderBy = (SPRecycleBinOrderBy)3;

	private bool m_isAscending;

	private int m_firstItemIndex = 1;

	private int m_nextPageFirstItemIndex = 1;

	private bool m_showFirstStageItems = true;

	private static readonly char[] s_rgchDelim = new char[1] { ',' };

	private SPRecycleBinItemCollectionPosition ItemCollectionPosition => m_itemCollectionPosition;

	private SPRecycleBinItemCollectionPosition NextItemCollectionPosition => m_nextItemCollectionPosition;

	protected bool IsRedZoneFixFlightEnabled => m_isRedZoneFixFlightEnabled;

	protected bool IsRedZoneFixFlightEnabled_2 => m_isRedZoneFixFlightEnabled_2;

	protected SPRecycleBinOrderBy OrderBy => m_orderBy;

	protected bool IsAscending => m_isAscending;

	protected string RedirectPageUrl
	{
		get
		{
			if (m_group)
			{
				if (m_admin)
				{
					return "GroupOwnerRecycleBin.aspx";
				}
				return "GroupRecycleBin.aspx";
			}
			if (IsRedZoneFixFlightEnabled)
			{
				if (!m_admin)
				{
					return "RecycleBin.aspx";
				}
				return GetAdminPageUrl(ShowFirstStageItems);
			}
			if (!m_admin)
			{
				return "RecycleBin.aspx";
			}
			if (ShowFirstStageItems)
			{
				if (!IsMySiteRecycleBin)
				{
					return "AdminRecycleBin.aspx";
				}
				return SPUtilityInternal.AppendQueryStringParameterToUrl("AdminRecycleBin.aspx", "mysite", "1");
			}
			if (!IsMySiteRecycleBin)
			{
				return "AdminRecycleBin.aspx?View=2";
			}
			return SPUtilityInternal.AppendQueryStringParameterToUrl("AdminRecycleBin.aspx?View=2", "mysite", "1");
		}
	}

	protected string ActionUrl
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
			if (value != null)
			{
				return SPUtilityInternal.AppendQueryStringParameterToUrl(RedirectPageUrl, "Source", value);
			}
			return RedirectPageUrl;
		}
	}

	protected int FirstItemIndex => m_firstItemIndex;

	protected int NextPageFirstItemIndex => m_nextPageFirstItemIndex;

	public bool ShowFirstStageItems
	{
		get
		{
			return m_showFirstStageItems;
		}
		set
		{
			m_showFirstStageItems = value;
		}
	}

	public SPWebApplication WebApplication => ((UnsecuredLayoutsPageBase)this).Site.WebApplication;

	public override RequestResources RequestResources
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			RequestResources requestResources = ((UnsecuredLayoutsPageBase)this).RequestResources;
			return (RequestResources)(requestResources | 1);
		}
	}

	protected bool IsFirstPage => ItemCollectionPosition == SPRecycleBinItemCollectionPosition.FirstPage;

	protected bool HasNextPage => NextItemCollectionPosition != null;

	protected string PagingInfo => ItemCollectionPosition.PagingInfo;

	protected string NextPagePagingInfo => NextItemCollectionPosition.PagingInfo;

	public bool IsMySiteRecycleBin => m_isMySiteRecycleBin;

	protected override bool ShouldClientRender(out string manifestName, out string scenarioName)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Invalid comparison between Unknown and I4
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		manifestName = "RecycleBin";
		scenarioName = "RecycleBinScenario";
		m_isClientRender = false;
		if (m_group)
		{
			return false;
		}
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			return false;
		}
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListRecycleBin))
		{
			return false;
		}
		SPWeb web = SPContext.Current.Web;
		string name;
		if (!SPKillSwitch.IsActivated(CheckODBKillSwitch, "05/26/2016", "Check ODB settings") && web.WebTemplateId == 21)
		{
			if (!SPFarm.IsSPO)
			{
				if ((int)SPFarm.Local.OneDriveUserExperienceVersion == 1)
				{
					return false;
				}
			}
			else
			{
				SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
				if (siteSubscription != null)
				{
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
					if (settings != null)
					{
						bool flag = false;
						if (settings.TryGetProperty("ODBNewUXOff", ref flag) && flag)
						{
							ULS.SendTraceTag(23662598u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Found ODBNewUXOff site subscription property with value {0}.", new object[1] { flag });
							return false;
						}
					}
				}
			}
			name = "odbnu";
		}
		else
		{
			if ((!SPFarm.IsSPO && (int)SPFarm.Local.SPListUserExperienceVersion == 1) || (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextSettings) && web.SiteSubscriptionSettingsCache.SPListNewUXOff))
			{
				string arg = (SPFarm.IsSPO ? "Tenant" : "Farm Setting");
				ULS.SendTraceTag(23331473u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, $"RecycleBinNext - {arg} OFF");
				SPUserEngagement.WriteLog($"RecycleBinNext_{arg}OFF", (Dictionary<string, object>)null);
				return false;
			}
			name = "splnu";
		}
		HttpContext current = HttpContext.Current;
		HttpCookie httpCookie = current.Request.Cookies[name];
		if (httpCookie != null && httpCookie.Value == "0")
		{
			ULS.SendTraceTag(23331474u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "RecycleBinNext - User OFF");
			SPUserEngagement.WriteLog("RecycleBinNext_UserOFF", (Dictionary<string, object>)null);
			return false;
		}
		if (web.Site != null && web.Site.Features[SPListNextSiteOptOut] != null)
		{
			ULS.SendTraceTag(23331475u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "RecycleBinNext - Site OFF");
			SPUserEngagement.WriteLog("RecycleBin_SiteOFF", (Dictionary<string, object>)null);
			return false;
		}
		if (web.Features[SPListNextWebOptOut] != null)
		{
			ULS.SendTraceTag(23331476u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "RecycleBinNext - Web OFF");
			SPUserEngagement.WriteLog("RecycleBin_WebOFF", (Dictionary<string, object>)null);
			return false;
		}
		m_isClientRender = true;
		return true;
	}

	protected string GetArrowHtml(SPRecycleBinOrderBy orderBy)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (m_orderBy == orderBy)
		{
			if (m_isAscending)
			{
				return "<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/sort.gif\" alt=\"" + SPResource.GetString("VersionsSortAscending", new object[0]) + "\" border=\"0\" />";
			}
			return "<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/rsort.gif\" alt=\"" + SPResource.GetString("VersionsSortDescending", new object[0]) + "\" border=\"0\" />";
		}
		return null;
	}

	public override void Dispose()
	{
		((Control)this).Dispose();
		if (monitor != null)
		{
			((SPReliabilityMonitorBase)monitor).Dispose();
		}
	}

	protected override void CreateChildControls()
	{
		try
		{
			((UnsecuredLayoutsPageBase)this).CreateChildControls();
		}
		catch (Exception ex)
		{
			uint tag = GetTag(TaggingUtilities.ReserveTag(8439497u), TaggingUtilities.ReserveTag(8439498u));
			monitor.UnexpectedFailure(ex, "CreateChildControls", ((Control)(object)this).Context, tag);
			throw;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		uint tag = GetTag(TaggingUtilities.ReserveTag(8196672u), TaggingUtilities.ReserveTag(8196673u));
		uint tag2 = GetTag(TaggingUtilities.ReserveTag(8196682u), TaggingUtilities.ReserveTag(8196683u));
		uint tag3 = GetTag(TaggingUtilities.ReserveTag(8439499u), TaggingUtilities.ReserveTag(8439501u));
		uint tag4 = GetTag(TaggingUtilities.ReserveTag(8439500u), TaggingUtilities.ReserveTag(8439502u));
		monitor = new SPPageReliabilityMonitor(pageName, tag, tag2, tag3, tag4, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			((UnsecuredLayoutsPageBase)this).RequiresHighReliability = true;
			((LayoutsPageBase)this).OnPreInit(e);
			m_isRedZoneFixFlightEnabled = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RecycleBinRedZoneFixes);
			m_isRedZoneFixFlightEnabled_2 = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RecycleBinRedZoneFixes2);
			m_isMySiteRecycleBin = false;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LeftNavRecycleBin) && !string.IsNullOrEmpty(SPContext.Current.HttpRequestContext.Request.Url.ToString()) && SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "mysite", "1", StringComparison.OrdinalIgnoreCase))
			{
				m_isMySiteRecycleBin = true;
			}
			m_isQuickLaunchNavigation = false;
			if (IsRedZoneFixFlightEnabled && !string.IsNullOrEmpty(SPContext.Current.HttpRequestContext.Request.Url.ToString()) && SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "ql", "1", StringComparison.OrdinalIgnoreCase))
			{
				m_isQuickLaunchNavigation = true;
			}
			if (m_isMySiteRecycleBin)
			{
				SPReliabilityMonitorBase.WriteUsageTag(5616646u, "RecycleBin page load from left nav", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			}
			else
			{
				SPReliabilityMonitorBase.WriteUsageTag(5616647u, "RecycleBin page load from site settings or site contents", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			}
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				if (IsRedZoneFixFlightEnabled_2)
				{
					SPReliabilityMonitorBase.WriteUsageTag(6697807u, "RecycleBin RedZone Fixes 2 flight enabled", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
				}
				else
				{
					SPReliabilityMonitorBase.WriteUsageTag(6697808u, "RecycleBin RedZone Fixes 2 flight disabled", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
				}
			}
		}
		catch (Exception ex)
		{
			uint tag5 = GetTag(TaggingUtilities.ReserveTag(8439503u), TaggingUtilities.ReserveTag(8439504u));
			monitor.UnexpectedFailure(ex, "OnPreInit", ((Control)(object)this).Context, tag5);
			throw;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		try
		{
			((UnsecuredLayoutsPageBase)this).OnInit(e);
		}
		catch (Exception ex)
		{
			uint tag = GetTag(TaggingUtilities.ReserveTag(8439505u), TaggingUtilities.ReserveTag(8439506u));
			monitor.UnexpectedFailure(ex, "OnInit", ((Control)(object)this).Context, tag);
			throw;
		}
	}

	protected override void OnInitComplete(EventArgs e)
	{
		try
		{
			((Page)this).OnInitComplete(e);
		}
		catch (Exception ex)
		{
			uint tag = GetTag(TaggingUtilities.ReserveTag(8439507u), TaggingUtilities.ReserveTag(8439508u));
			monitor.UnexpectedFailure(ex, "OnInitComplete", ((Control)(object)this).Context, tag);
			throw;
		}
	}

	protected override void OnPreLoad(EventArgs e)
	{
		try
		{
			((Page)this).OnPreLoad(e);
		}
		catch (Exception ex)
		{
			uint tag = GetTag(TaggingUtilities.ReserveTag(8439509u), TaggingUtilities.ReserveTag(8439510u));
			monitor.UnexpectedFailure(ex, "OnPreLoad", ((Control)(object)this).Context, tag);
			throw;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Expected O, but got Unknown
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Expected O, but got Unknown
		try
		{
			((LayoutsPageBase)this).OnLoad(e);
			if (m_isClientRender)
			{
				return;
			}
			if (IsMySiteRecycleBin && ((Control)(object)this).Controls[0].FindControl("PlaceHolderLeftNavBar").FindControl("QuickLaunchSiteMap") is SiteMapDataSource siteMapDataSource)
			{
				siteMapDataSource.SiteMapProvider = "MySiteDocumentStaticProvider";
			}
			if (SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "View", "2", StringComparison.Ordinal))
			{
				ShowFirstStageItems = false;
			}
			else
			{
				ShowFirstStageItems = true;
			}
			if (m_admin)
			{
				if (ShowFirstStageItems)
				{
					((Control)(object)this).Controls[0].FindControl("PlaceHolderMain").FindControl("Toolbar2").Visible = false;
				}
				else
				{
					((Control)(object)this).Controls[0].FindControl("PlaceHolderMain").FindControl("Toolbar1").Visible = false;
				}
			}
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "hdnPostBack", (SPRequestParameterSource)1);
			if (CUtil.FValidString(value) && value == "y")
			{
				if (m_isMySiteRecycleBin)
				{
					SPReliabilityMonitorBase.WriteUsageTag(5616648u, "RecycleBin Postback action from left nav", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
				}
				else
				{
					SPReliabilityMonitorBase.WriteUsageTag(5616649u, "RecycleBin Postback action from site settings or site contents", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
				}
				m_orderBy = (SPRecycleBinOrderBy)SPRequestParameterUtility.GetValue<int>(((Page)this).Request, "orderBy", (SPRequestParameterSource)1);
				m_isAscending = SPRequestParameterUtility.GetValue<int>(((Page)this).Request, "isAscending", (SPRequestParameterSource)1) == 1;
				m_firstItemIndex = SPRequestParameterUtility.GetValue<int>(((Page)this).Request, "firstItemIndex", (SPRequestParameterSource)1);
				string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "actionID", (SPRequestParameterSource)1);
				if (IsRedZoneFixFlightEnabled)
				{
					LogMonitoredAction(value2, TaggingUtilities.ReserveTag(6636573u), TaggingUtilities.ReserveTag(6636574u), TaggingUtilities.ReserveTag(6636575u), TaggingUtilities.ReserveTag(6636576u));
				}
				switch (value2)
				{
				case "Empty":
				case "Delete":
				case "Restore":
					switch (value2)
					{
					case "Empty":
						if (m_isMySiteRecycleBin)
						{
							SPReliabilityMonitorBase.WriteUsageTag(5616650u, "RecycleBin Empty action from left nav", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
						}
						else
						{
							SPReliabilityMonitorBase.WriteUsageTag(5616651u, "RecycleBin Empty action from site settings or site contents", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
						}
						if (IsRedZoneFixFlightEnabled)
						{
							LogMonitoredAction(value2, TaggingUtilities.ReserveTag(6636577u), TaggingUtilities.ReserveTag(6636578u), TaggingUtilities.ReserveTag(6636579u), TaggingUtilities.ReserveTag(6636608u));
						}
						break;
					case "Delete":
						if (m_isMySiteRecycleBin)
						{
							SPReliabilityMonitorBase.WriteUsageTag(5616652u, "RecycleBin Delete action from left nav", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
						}
						else
						{
							SPReliabilityMonitorBase.WriteUsageTag(5616653u, "RecycleBin Delete action from site settings or site contents", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
						}
						if (IsRedZoneFixFlightEnabled)
						{
							LogMonitoredAction(value2, TaggingUtilities.ReserveTag(6636609u), TaggingUtilities.ReserveTag(6636610u), TaggingUtilities.ReserveTag(6636611u), TaggingUtilities.ReserveTag(6636612u));
						}
						break;
					case "Restore":
						if (m_isMySiteRecycleBin)
						{
							SPReliabilityMonitorBase.WriteUsageTag(5616654u, "RecycleBin Restore action from left nav", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
						}
						else
						{
							SPReliabilityMonitorBase.WriteUsageTag(5616655u, "RecycleBin Restore action from site settings or site contents", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
						}
						if (IsRedZoneFixFlightEnabled)
						{
							LogMonitoredAction(value2, TaggingUtilities.ReserveTag(6636613u), TaggingUtilities.ReserveTag(6636614u), TaggingUtilities.ReserveTag(6636615u), TaggingUtilities.ReserveTag(6636616u));
						}
						break;
					}
					if (SPRequestParameterUtility.GetValue<int>(((Page)this).Request, "firstPage", (SPRequestParameterSource)1) == 1)
					{
						m_itemCollectionPosition = SPRecycleBinItemCollectionPosition.FirstPage;
					}
					else
					{
						m_itemCollectionPosition = new SPRecycleBinItemCollectionPosition(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "itemCollectionPosition", (SPRequestParameterSource)1));
					}
					ProcessAction(value2, SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "binitems", (SPRequestParameterSource)1));
					if (IsRedZoneFixFlightEnabled)
					{
						LogMonitoredAction("Redirect", TaggingUtilities.ReserveTag(6636617u), TaggingUtilities.ReserveTag(6636618u), TaggingUtilities.ReserveTag(6636619u), TaggingUtilities.ReserveTag(6636620u));
					}
					SPUtility.Redirect(RedirectPageUrl, (SPRedirectFlags)21, ((Control)(object)this).Context);
					break;
				case "OrderBy":
					m_itemCollectionPosition = SPRecycleBinItemCollectionPosition.FirstPage;
					break;
				case "NextPage":
					if (SPRequestParameterUtility.GetValue<int>(((Page)this).Request, "nextPage", (SPRequestParameterSource)1) == 0)
					{
						throw new ArgumentException("nextPage");
					}
					m_firstItemIndex = SPRequestParameterUtility.GetValue<int>(((Page)this).Request, "nextPageFirstItemIndex", (SPRequestParameterSource)1);
					m_itemCollectionPosition = new SPRecycleBinItemCollectionPosition(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "nextItemCollectionPosition", (SPRequestParameterSource)1));
					break;
				case "SwitchToFirstStage":
					ShowFirstStageItems = true;
					m_itemCollectionPosition = SPRecycleBinItemCollectionPosition.FirstPage;
					break;
				case "SwitchToSecondStage":
					ShowFirstStageItems = false;
					m_itemCollectionPosition = SPRecycleBinItemCollectionPosition.FirstPage;
					break;
				default:
					throw new ArgumentException("actionID");
				}
			}
			else if (IsRedZoneFixFlightEnabled)
			{
				LogMonitoredAction("PageLoad", TaggingUtilities.ReserveTag(6636621u), TaggingUtilities.ReserveTag(6636622u), TaggingUtilities.ReserveTag(6636623u), TaggingUtilities.ReserveTag(6636624u));
			}
			ListRecycleBinContent();
		}
		catch (Exception ex)
		{
			int hResult = ex.HResult;
			if (ex is SPException && hResult == -2147024816)
			{
				uint tag = GetTag(TaggingUtilities.ReserveTag(16832150u), TaggingUtilities.ReserveTag(16832151u));
				((SPReliabilityMonitorBase)monitor).ExpectedFailure(tag, "Cannot restore a file/folder/list with the same name that exists in the library.", (Dictionary<string, object>)null);
			}
			else if (ex is SPException && hResult == -2147024815)
			{
				uint tag2 = GetTag(TaggingUtilities.ReserveTag(9179470u), TaggingUtilities.ReserveTag(16778653u));
				((SPReliabilityMonitorBase)monitor).ExpectedFailure(tag2, "Cannot restore/delete a file that has already been restored/deleted.", (Dictionary<string, object>)null);
			}
			else
			{
				uint tag3 = GetTag(TaggingUtilities.ReserveTag(8196674u), TaggingUtilities.ReserveTag(8196676u));
				monitor.UnexpectedFailure(ex, "OnLoad", ((Control)(object)this).Context, tag3);
			}
			throw;
		}
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		try
		{
			((LayoutsPageBase)this).OnLoadComplete(e);
		}
		catch (Exception ex)
		{
			uint tag = GetTag(TaggingUtilities.ReserveTag(8439511u), TaggingUtilities.ReserveTag(8439512u));
			monitor.UnexpectedFailure(ex, "OnLoadComplete", ((Control)(object)this).Context, tag);
			throw;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		}
		catch (Exception ex)
		{
			uint tag = GetTag(TaggingUtilities.ReserveTag(8439513u), TaggingUtilities.ReserveTag(8439514u));
			monitor.UnexpectedFailure(ex, "OnPreRender", ((Control)(object)this).Context, tag);
			throw;
		}
	}

	protected override void OnPreRenderComplete(EventArgs e)
	{
		try
		{
			((Page)this).OnPreRenderComplete(e);
		}
		catch (Exception ex)
		{
			uint tag = GetTag(TaggingUtilities.ReserveTag(8439515u), TaggingUtilities.ReserveTag(8439516u));
			monitor.UnexpectedFailure(ex, "OnPreRenderComplete", ((Control)(object)this).Context, tag);
			throw;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		try
		{
			((UnsecuredLayoutsPageBase)this).Render(writer);
		}
		catch (Exception ex)
		{
			uint tag = GetTag(TaggingUtilities.ReserveTag(8196678u), TaggingUtilities.ReserveTag(8196680u));
			monitor.UnexpectedFailure(ex, "Render", ((Control)(object)this).Context, tag);
			throw;
		}
		((SPReliabilityMonitorBase)monitor).Success((Dictionary<string, object>)null);
	}

	protected override void OnSaveStateComplete(EventArgs e)
	{
		try
		{
			((Page)this).OnSaveStateComplete(e);
		}
		catch (Exception ex)
		{
			uint tag = GetTag(TaggingUtilities.ReserveTag(8439517u), TaggingUtilities.ReserveTag(8439518u));
			monitor.UnexpectedFailure(ex, "OnSaveStateComplete", ((Control)(object)this).Context, tag);
			throw;
		}
	}

	protected override void OnUnload(EventArgs e)
	{
		try
		{
			monitor.HandleRedirectionFailureIfNecessary(((Control)(object)this).Context);
			((Control)this).OnUnload(e);
		}
		catch (Exception ex)
		{
			uint tag = GetTag(TaggingUtilities.ReserveTag(8439519u), TaggingUtilities.ReserveTag(8439520u));
			monitor.UnexpectedFailure(ex, "OnUnload", ((Control)(object)this).Context, tag);
			throw;
		}
	}

	protected void ListRecycleBinContent()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Expected O, but got Unknown
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected O, but got Unknown
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Invalid comparison between Unknown and I4
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Invalid comparison between Unknown and I4
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Invalid comparison between Unknown and I4
		SPRecycleBinQuery val = new SPRecycleBinQuery();
		val.ItemCollectionPosition = m_itemCollectionPosition;
		val.OrderBy = m_orderBy;
		val.IsAscending = m_isAscending;
		if (ShowFirstStageItems)
		{
			val.ItemState = (SPRecycleBinItemState)1;
		}
		else
		{
			val.ItemState = (SPRecycleBinItemState)2;
		}
		SPRecycleBinItemCollection recycleBinItems;
		if (m_admin)
		{
			val.RowLimit = 200;
			recycleBinItems = ((UnsecuredLayoutsPageBase)this).Site.GetRecycleBinItems(val);
		}
		else
		{
			val.RowLimit = 50;
			if (!SPKillSwitch.IsActivated(SecurityTrimmingKillSwitch, "12/7/2016", "Security trimming new api"))
			{
				val.ShowOnlyMyItems = false;
			}
			recycleBinItems = ((UnsecuredLayoutsPageBase)this).Web.GetRecycleBinItems(val);
		}
		m_nextItemCollectionPosition = recycleBinItems.ItemCollectionPosition;
		if (((SPBaseCollection)recycleBinItems).Count == 0)
		{
			noItemsMessage.Visible = true;
			repeaterItems.Visible = false;
			return;
		}
		m_nextPageFirstItemIndex = m_firstItemIndex + ((SPBaseCollection)recycleBinItems).Count;
		noItemsMessage.Visible = false;
		repeaterItems.Visible = true;
		bool effectivePresenceEnabled = ((UnsecuredLayoutsPageBase)this).Web.EffectivePresenceEnabled;
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("ID", typeof(string)));
		dataTable.Columns.Add(new DataColumn("IconHtml", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Title", typeof(string)));
		dataTable.Columns.Add(new DataColumn("TitleToolTip", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ItemType", typeof(string)));
		dataTable.Columns.Add(new DataColumn("LocationLink", typeof(string)));
		if (m_admin)
		{
			dataTable.Columns.Add(new DataColumn("DeletedBy", typeof(string)));
			dataTable.Columns.Add(new DataColumn("IMNControlDeletedBy", typeof(string)));
		}
		dataTable.Columns.Add(new DataColumn("CreatedBy", typeof(string)));
		dataTable.Columns.Add(new DataColumn("IMNControl", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Deleted", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Size", typeof(string)));
		int num = 0;
		IDictionary<int, SPPrincipalInfo> dictionary = null;
		if (effectivePresenceEnabled)
		{
			Dictionary<int, object> dictionary2 = new Dictionary<int, object>();
			foreach (SPRecycleBinItem item in (SPBaseCollection)recycleBinItems)
			{
				SPRecycleBinItem val2 = item;
				if (m_admin && val2.DeletedById > 0 && !dictionary2.ContainsKey(val2.DeletedById))
				{
					dictionary2.Add(val2.DeletedById, null);
				}
				if (val2.AuthorId > 0 && !dictionary2.ContainsKey(val2.AuthorId))
				{
					dictionary2.Add(val2.AuthorId, null);
				}
			}
			List<int> list = new List<int>();
			list.AddRange(dictionary2.Keys);
			dictionary = SPUtility.GetPrincipalInfoByIds(((UnsecuredLayoutsPageBase)this).Web, (IList<int>)list);
		}
		foreach (SPRecycleBinItem item2 in (SPBaseCollection)recycleBinItems)
		{
			SPRecycleBinItem val3 = item2;
			DataRow dataRow = dataTable.NewRow();
			bool flag = false;
			dataRow["ID"] = val3.ID.ToString();
			if (string.IsNullOrEmpty(val3.Title))
			{
				string titleAlternative = val3.TitleAlternative;
				if (!string.IsNullOrEmpty(titleAlternative))
				{
					dataRow["Title"] = titleAlternative;
					flag = true;
				}
			}
			if (!flag)
			{
				dataRow["Title"] = DetermineItemTitle(val3.Title);
			}
			string text = (string)dataRow["Title"];
			if ((int)val3.ItemType == 9)
			{
				text = SPResource.GetString("RelatedItemsToolTip", new object[1] { (string)dataRow["Title"] });
			}
			dataRow["TitleToolTip"] = text;
			if (val3.ImageUrl != null)
			{
				dataRow["IconHtml"] = "<img height=\"16\" width=\"16\" border=\"0\" alt='" + SPHttpUtility.HtmlEncode(text) + "' src='" + SPHttpUtility.UrlPathEncode(val3.ImageUrl, false) + "' />";
			}
			dataRow["ItemType"] = ((object)val3.ItemType).ToString().ToLowerInvariant();
			if (val3.DirName.Length > 0)
			{
				string text2 = SPEncode.HtmlEncode(val3.DirName);
				string text3 = SPHttpUtility.UrlPathEncode(val3.DirName, false);
				if ((int)val3.ItemType == 4 && text3.EndsWith("Lists"))
				{
					string text4 = val3.Web.ServerRelativeUrl.Substring(1);
					if (text4.Length == 0 && text3 == "Lists")
					{
						text3 = SPUtility.ContextLayoutsFolder + "/viewlsts.aspx";
					}
					else if (text3 == text4 + "/Lists")
					{
						text3 = text4 + "/" + SPUtility.ContextLayoutsFolder + "/viewlsts.aspx";
					}
				}
				dataRow["LocationLink"] = "<a href=\"/" + text3 + "\">/" + text2 + "</a>";
			}
			else
			{
				dataRow["LocationLink"] = "<a href=\"/\">/</a>";
			}
			if (m_admin)
			{
				dataRow["DeletedBy"] = "<a href='userdisp.aspx?ID=" + val3.DeletedById + "'>" + SPEncode.HtmlEncode(val3.DeletedByName) + "</a>";
				if (effectivePresenceEnabled && val3.DeletedByName != null && dictionary != null && dictionary.ContainsKey(val3.DeletedById))
				{
					dataRow["IMNControlDeletedBy"] = SPUtility.GetImnPawnHtml(dictionary[val3.DeletedById].SIPAddress, dictionary[val3.DeletedById].Email);
					num++;
				}
			}
			if (val3.AuthorId != -1)
			{
				dataRow["CreatedBy"] = "<a href='userdisp.aspx?ID=" + val3.AuthorId + "'>" + SPEncode.HtmlEncode(val3.AuthorName) + "</a>";
				if (effectivePresenceEnabled && dictionary != null && dictionary.ContainsKey(val3.AuthorId))
				{
					dataRow["IMNControl"] = SPUtility.GetImnPawnHtml(dictionary[val3.AuthorId].SIPAddress, dictionary[val3.AuthorId].Email);
					num++;
				}
			}
			dataRow["Deleted"] = SPUtility.FormatDate(((UnsecuredLayoutsPageBase)this).Web, val3.DeletedDate, (SPDateFormat)0);
			if ((int)val3.ItemType == 10)
			{
				dataRow["Size"] = SPHttpUtility.HtmlEncode(SPResource.GetString("Unknown", new object[0]));
			}
			else
			{
				dataRow["Size"] = SPHttpUtility.HtmlEncode(SPUtility.FormatSize(val3.Size));
			}
			dataTable.Rows.Add(dataRow);
		}
		if (dataTable.Rows.Count > 0)
		{
			repeaterItems.DataSource = dataTable;
			repeaterItems.DataBind();
		}
	}

	private void ProcessAction(string action, string guidString)
	{
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		SPWebApplication webApplication = ((UnsecuredLayoutsPageBase)this).Site.WebApplication;
		bool flag = webApplication.SecondStageRecycleBinQuota > 0;
		SPRecycleBinItemCollection val = (SPRecycleBinItemCollection)(m_admin ? ((UnsecuredLayoutsPageBase)this).Site.RecycleBin : (SPKillSwitch.IsActivated(SecurityTrimmingKillSwitch, "12/7/2016", "Security trimming new api") ? ((object)((UnsecuredLayoutsPageBase)this).Web.RecycleBin) : ((object)new SPRecycleBinItemCollection(((UnsecuredLayoutsPageBase)this).Web, false))));
		SPLongOperation val2 = null;
		try
		{
			if (action == "Empty")
			{
				if (((SPBaseCollection)val).Count > 1)
				{
					val2 = new SPLongOperation((Page)(object)this);
					val2.Begin();
				}
				if (flag)
				{
					val.MoveAllToSecondStage();
				}
				else
				{
					val.DeleteAll();
				}
				if (val2 != null)
				{
					val2.End(RedirectPageUrl, (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null);
				}
			}
			else
			{
				if (guidString == null || guidString.Length == 0)
				{
					return;
				}
				if (guidString.Length > 7400)
				{
					throw new SPException(SPResource.GetString("TooManyItemsToDelete", new object[0]));
				}
				string[] array = ((Page)this).Server.UrlDecode(guidString).Split(s_rgchDelim);
				if (array == null)
				{
					return;
				}
				Guid[] array2 = new Guid[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					ref Guid reference = ref array2[i];
					reference = new Guid(array[i]);
				}
				if (array2.Length > 1)
				{
					val2 = new SPLongOperation((Page)(object)this);
					val2.Begin();
				}
				try
				{
					if (action == "Delete")
					{
						if ((m_admin && !ShowFirstStageItems) || !flag)
						{
							val.Delete(array2);
						}
						else
						{
							val.MoveToSecondStage(array2);
						}
					}
					else
					{
						val.Restore(array2, false, true, false);
					}
				}
				catch (ArgumentException)
				{
					throw new SPException(SPResource.GetString("RecycleBinItemNotFoundError", new object[0]), -2147024815);
				}
				if (val2 != null)
				{
					val2.End(RedirectPageUrl, (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null);
				}
			}
		}
		finally
		{
			if (val2 != null)
			{
				val2.Dispose();
			}
		}
	}

	private void LogMonitoredAction(string action, uint mySiteLeftNavTag, uint mySiteRegularTag, uint teamSiteLeftNavTag, uint teamSiteRegularTag)
	{
		if (SPContext.Current == null || SPContext.Current.Web == null || SPUtility.ContextCompatibilityLevel < 15)
		{
			return;
		}
		bool flag = SPContext.Current.Web.WebTemplate == "SPSPERS";
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		bool flag2 = currentUser != null && currentUser.IsSiteAuditor;
		Dictionary<string, object> dictionary = new Dictionary<string, object>(3);
		dictionary.Add("isSiteAdmin", flag2);
		dictionary.Add("action", action);
		dictionary.Add("template", SPContext.Current.Web.WebTemplate);
		if (flag)
		{
			if (m_isMySiteRecycleBin || m_isQuickLaunchNavigation)
			{
				SPReliabilityMonitorBase.WriteUsageTag(mySiteLeftNavTag, "RecycleBin action from left nav on My Site", (string)null, default(Guid), dictionary, (string)null);
			}
			else
			{
				SPReliabilityMonitorBase.WriteUsageTag(mySiteRegularTag, "RecycleBin action from site settings or site contents on My Site", (string)null, default(Guid), dictionary, (string)null);
			}
		}
		else if (m_isQuickLaunchNavigation)
		{
			SPReliabilityMonitorBase.WriteUsageTag(teamSiteLeftNavTag, "RecycleBin action from Quick Launch on Team Site", (string)null, default(Guid), dictionary, (string)null);
		}
		else
		{
			SPReliabilityMonitorBase.WriteUsageTag(teamSiteRegularTag, "RecycleBin action from site settings or site contents on Team Site", (string)null, default(Guid), dictionary, (string)null);
		}
	}

	private uint GetTag(uint groupRecycleBinTag, uint recycleBinTag)
	{
		if (m_group)
		{
			return groupRecycleBinTag;
		}
		return recycleBinTag;
	}

	protected string GetAdminPageUrl(bool isFirstStage)
	{
		string text = (isFirstStage ? "AdminRecycleBin.aspx" : "AdminRecycleBin.aspx?View=2");
		if (IsMySiteRecycleBin)
		{
			return SPUtilityInternal.AppendQueryStringParameterToUrl(text, "mysite", "1");
		}
		if (m_isQuickLaunchNavigation)
		{
			return SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ql", "1");
		}
		return text;
	}

	protected string DetermineItemTitle(string title)
	{
		if (string.IsNullOrEmpty(title))
		{
			title = SPResource.GetString("NoTitle", new object[0]);
		}
		return title;
	}
}
