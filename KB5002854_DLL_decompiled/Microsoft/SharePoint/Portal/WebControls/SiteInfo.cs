using System;
using System.Collections;
using System.Data.SqlTypes;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Caching;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Infrastructure;
using Microsoft.SharePoint.Portal.Topology;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SiteInfo : ISiteInfo
{
	internal enum RichTextSupportLevel
	{
		NoText,
		SimpleText,
		HtmlText
	}

	private const string SiteInfoCacheKey_Prefix = "SPS_SiteInfo";

	protected const int CacheTimeoutDefaultInSeconds = 60;

	protected const string SiteInfoCacheTimeoutAppSettingsKey = "SiteInfoCacheTimeoutInSeconds";

	protected const string LTRDirectionKey = "LTR";

	protected const string RTLDirectionKey = "RTL";

	protected const string LeftAlignAttributeValue = "left";

	protected const string RightAlignAttributeValue = "right";

	private string m_strSiteUrl = string.Empty;

	private string m_strSiteRelativeUrl = string.Empty;

	private string m_strLayoutsUrl = string.Empty;

	private string m_strLayoutsUrlToSite = string.Empty;

	private string m_strDocumentLibraryUrl = string.Empty;

	private string m_strSiteTitle = string.Empty;

	private string m_strSiteDescription = string.Empty;

	private int m_nWebTemplateID;

	private CultureInfo m_ciSiteUICulture;

	private CultureInfo m_ciSiteCulture;

	private CultureInfo m_ciSiteSortCulture;

	private short m_nCalendarType;

	private bool m_fUse24HourTime;

	private Microsoft.SharePoint.Portal.Infrastructure.SharePointTimeZone m_stzSite;

	private string m_strCollation = string.Empty;

	private Hashtable m_HashtableHiddenCategories = new Hashtable();

	private bool m_fCanUsePortalContextCurrent;

	private RichTextSupportLevel m_CategoryListingRichText;

	private string m_PortalLogoImageUrl = string.Empty;

	private string m_PortalCSSUrl = string.Empty;

	private string m_TeamSitesCreationNavigateUrl = string.Empty;

	private string m_PortalRecoveryBackupInformation = string.Empty;

	private string m_PortalRecoveryRestoreInformation = string.Empty;

	private DateTime m_dtProductExpires = DateTime.MinValue;

	[Obsolete("This method is obsolete.")]
	public string SiteDefaultFullUrl
	{
		get
		{
			if (m_fCanUsePortalContextCurrent && PortalContext.Current != null)
			{
				string siteUrl = PortalContext.Current.SiteUrl;
				return StringUtility.AppendIfNotLastChar(siteUrl, '/');
			}
			return m_strSiteUrl;
		}
	}

	[Obsolete]
	public static string VirtualServerUrl
	{
		get
		{
			Uri virtualServerUrl = VirtualServer.GetVirtualServerUrl(HttpContext.Current.Request.ServerVariables["INSTANCE_ID"]);
			return virtualServerUrl.AbsoluteUri;
		}
	}

	[Obsolete("This method is obsolete.")]
	public string SiteUrlRelativeToServer
	{
		get
		{
			if (m_fCanUsePortalContextCurrent && PortalContext.Current != null)
			{
				string siteUrlPath = PortalContext.Current.SiteUrlPath;
				return StringUtility.AppendIfNotLastChar(siteUrlPath, '/');
			}
			return m_strSiteRelativeUrl;
		}
	}

	public string LayoutsUrlRelativeToServer => m_strLayoutsUrl;

	public string LayoutsUrlRelativeToSite => m_strLayoutsUrlToSite;

	[Obsolete("This method is obsolete.")]
	public string DocumentLibraryFullUrl
	{
		get
		{
			if (m_fCanUsePortalContextCurrent && PortalContext.Current != null)
			{
				string workspaceUrl = PortalContext.Current.WorkspaceUrl;
				return StringUtility.AppendIfNotLastChar(workspaceUrl, '/');
			}
			return m_strDocumentLibraryUrl;
		}
	}

	public string SiteTitle => m_strSiteTitle;

	public string SiteDescription => m_strSiteDescription;

	public int WebTemplateID => m_nWebTemplateID;

	public CultureInfo SiteUICulture => m_ciSiteUICulture;

	public CultureInfo SiteCulture => m_ciSiteCulture;

	public CultureInfo SiteSortCulture => m_ciSiteSortCulture;

	public short CalendarType => m_nCalendarType;

	public bool Use24HourTime => m_fUse24HourTime;

	public Microsoft.SharePoint.Portal.Infrastructure.SharePointTimeZone SharePointTimeZone => m_stzSite;

	public string Collation => m_strCollation;

	internal RichTextSupportLevel CategoryListingRichText => m_CategoryListingRichText;

	public string PortalLogoImageUrl => m_PortalLogoImageUrl;

	public string PortalCSSUrl => m_PortalCSSUrl;

	public string TeamSitesCreationNavigateUrl => m_TeamSitesCreationNavigateUrl;

	public string PortalRecoveryBackupInformation => m_PortalRecoveryBackupInformation;

	public DateTime ProductExpiration => m_dtProductExpires;

	public string PortalRecoveryRestoreInformation => m_PortalRecoveryRestoreInformation;

	public Hashtable HiddenCategories => m_HashtableHiddenCategories;

	public static bool IsUICultureRTL
	{
		get
		{
			string text = StringResourceManager.GetString((LocStringId)52);
			if (text.Equals("RTL", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
	}

	public static string GetSiteUIDirection
	{
		get
		{
			if (IsUICultureRTL)
			{
				return "RTL";
			}
			return "LTR";
		}
	}

	public DateTime SiteNow => ToSiteTime(DateTime.UtcNow);

	[Obsolete("This method is obsolete.")]
	public static string GetSiteInfoCacheKey(PortalContext ctx)
	{
		if (ctx == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "ctx");
		}
		return "SPS_SiteInfo" + ctx.SiteIdAsString;
	}

	[Obsolete("This method is obsolete.")]
	internal static string GlobalAdminUrl()
	{
		return GlobalAdminUrl(PortalContext.Current);
	}

	[Obsolete("This method is obsolete.")]
	internal static string GlobalAdminUrl(PortalContext pc)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPGlobalAdmin val = new SPGlobalAdmin();
		if (!val.IsCurrentUserGlobalAdmin())
		{
			return null;
		}
		Uri adminPortUrl = val.AdminPortUrl;
		if (null == adminPortUrl)
		{
			return null;
		}
		string canonicalUrl = PortalApplication.GetCanonicalUrl(adminPortUrl.AbsoluteUri);
		PortalZone zone = PortalZone.NoZone;
		if (pc != null)
		{
			zone = pc.Zone;
		}
		string mappedUrl = PortalApplication.GetMappedUrl(canonicalUrl, zone);
		return StringUtility.AppendIfNotLastChar(mappedUrl, '/');
	}

	public static SPWeb CurrentWeb()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7265));
		}
		return SPControl.GetContextWeb(current);
	}

	internal static bool HasPermissions(SPRights permissionMask)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return HasPermissions(permissionMask, CurrentWeb());
	}

	internal static bool HasPermissions(SPRights permissionMask, SPWeb currentWeb)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (currentWeb == null)
		{
			throw new ArgumentNullException("currentWeb");
		}
		return ((SPSecurableObject)currentWeb).DoesUserHavePermissions(SPUtility.ConvertSPRightsToSPBasePermissions(permissionMask));
	}

	public static SPWeb RootWeb()
	{
		return CurrentWeb().Site.RootWeb;
	}

	public static SiteInfo GetSiteInfo()
	{
		return GetSiteInfo(PortalContext.Current, fAllowPortalApplicationRefresh: false);
	}

	[Obsolete("This method is obsolete.")]
	public static SiteInfo GetSiteInfo(PortalContext ctx)
	{
		return GetSiteInfo(ctx, fAllowPortalApplicationRefresh: false);
	}

	public ISiteInfo GetSiteInfoForCurrentHttpContext()
	{
		return GetSiteInfo();
	}

	[Obsolete("This method is obsolete.")]
	public ISiteInfo GetSiteInfoForPortalContext(PortalContext ctx)
	{
		return GetSiteInfo(ctx);
	}

	[Obsolete("This method is obsolete.")]
	internal static SiteInfo GetCachedSiteInfoInstance(PortalContext ctx)
	{
		SiteInfo siteInfo = null;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			string siteInfoCacheKey = GetSiteInfoCacheKey(ctx);
			siteInfo = current.Items[siteInfoCacheKey] as SiteInfo;
			if (siteInfo == null)
			{
				siteInfo = current.Cache[siteInfoCacheKey] as SiteInfo;
				if (siteInfo != null)
				{
					current.Items[siteInfoCacheKey] = siteInfo;
				}
			}
		}
		return siteInfo;
	}

	[Obsolete("This method is obsolete.")]
	internal static SiteInfo GetSiteInfo(PortalContext ctx, bool fAllowPortalApplicationRefresh)
	{
		if (!fAllowPortalApplicationRefresh)
		{
			SiteInfo cachedSiteInfoInstance = GetCachedSiteInfoInstance(ctx);
			if (cachedSiteInfoInstance != null)
			{
				return cachedSiteInfoInstance;
			}
		}
		SiteInfo siteInfo = null;
		lock ("LTR")
		{
			if (!fAllowPortalApplicationRefresh)
			{
				SiteInfo cachedSiteInfoInstance2 = GetCachedSiteInfoInstance(ctx);
				if (cachedSiteInfoInstance2 != null)
				{
					return cachedSiteInfoInstance2;
				}
			}
			siteInfo = GetNewSiteInfo(ctx, fAllowPortalApplicationRefresh);
			if (HttpContext.Current == null)
			{
				return siteInfo;
			}
			int webConfigEntryAsPositiveInt = AppInfo.GetWebConfigEntryAsPositiveInt("SiteInfoCacheTimeoutInSeconds", 60);
			string siteInfoCacheKey = GetSiteInfoCacheKey(ctx);
			HttpContext.Current.Cache.Insert(siteInfoCacheKey, siteInfo, null, DateTime.Now.AddSeconds(webConfigEntryAsPositiveInt), TimeSpan.Zero, CacheItemPriority.High, null);
			return siteInfo;
		}
	}

	[Obsolete("This method is obsolete.")]
	public ISiteInfo GetNewSiteInfoInstance(PortalContext ctx, bool fAllowPortalApplicationRefresh)
	{
		return GetNewSiteInfo(ctx, fAllowPortalApplicationRefresh);
	}

	[Obsolete("This method is obsolete.")]
	public static SiteInfo GetNewSiteInfo()
	{
		return GetNewSiteInfo(fAllowPortalApplicationRefresh: false);
	}

	[Obsolete("This method is obsolete.")]
	public static SiteInfo GetNewSiteInfo(bool fAllowPortalApplicationRefresh)
	{
		PortalContext current = PortalContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7267));
		}
		SiteInfo newSiteInfo = GetNewSiteInfo(current, fAllowPortalApplicationRefresh);
		newSiteInfo.m_fCanUsePortalContextCurrent = true;
		return newSiteInfo;
	}

	[Obsolete("This method is obsolete.")]
	public static SiteInfo GetNewSiteInfo(PortalContext ctx)
	{
		return GetNewSiteInfo(ctx, fAllowPortalApplicationRefresh: false);
	}

	[Obsolete("This method is obsolete.")]
	public static SiteInfo GetNewSiteInfo(PortalContext ctx, bool fAllowPortalApplicationRefresh)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		ULS.SendTraceTag(930116216u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "SiteInfo::GetNewSiteInfo");
		if (ctx == null)
		{
			throw new ArgumentNullException("ctx", StringResourceManager.GetString((LocStringId)7308));
		}
		SiteInfo si = new SiteInfo();
		try
		{
			si.m_dtProductExpires = Licensing.ExpirationDate(SPServer.Local);
		}
		catch (LicensingException)
		{
			si.m_dtProductExpires = SqlDateTime.MinValue.Value;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(930116217u, ULSCat.msoulscat_SPS_WebParts, ex2, "Exception thrown while getting product expiration date/time");
			throw;
		}
		string siteUrl = ctx.SiteUrl;
		if (siteUrl == null || siteUrl.Length <= 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7268));
		}
		siteUrl = StringUtility.AppendIfNotLastChar(siteUrl, '/');
		si.m_strSiteUrl = siteUrl;
		checked
		{
			try
			{
				Guid siteId = ctx.SiteId;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Expected O, but got Unknown
					SPSite val2 = new SPSite(siteId);
					try
					{
						SPWeb rootWeb = val2.RootWeb;
						si.m_strSiteTitle = rootWeb.Title;
						si.m_strSiteDescription = rootWeb.Description;
						si.m_nWebTemplateID = rootWeb.WebTemplateId;
						string key = "PortalLogoImageUrl";
						string key2 = "PortalCSSUrl";
						string key3 = "TeamSitesCreationNavigateUrl";
						if (rootWeb.AllProperties[key] is string canonicalUrl)
						{
							si.m_PortalLogoImageUrl = PortalApplication.GetMappedUrl(canonicalUrl, ctx.Zone);
						}
						if (rootWeb.AllProperties[key2] is string canonicalUrl2)
						{
							si.m_PortalCSSUrl = PortalApplication.GetMappedUrl(canonicalUrl2, ctx.Zone);
						}
						if (rootWeb.AllProperties[key3] is string canonicalUrl3)
						{
							si.m_TeamSitesCreationNavigateUrl = PortalApplication.GetMappedUrl(canonicalUrl3, ctx.Zone);
						}
						si.m_ciSiteUICulture = new CultureInfo((int)rootWeb.Language);
						si.m_ciSiteCulture = rootWeb.Locale;
						si.m_fUse24HourTime = rootWeb.RegionalSettings.Time24;
						si.m_nCalendarType = rootWeb.RegionalSettings.CalendarType;
						si.m_stzSite = new Microsoft.SharePoint.Portal.Infrastructure.SharePointTimeZone(rootWeb.RegionalSettings.TimeZone.ID);
						si.m_strCollation = ServerApplication.rgsCollationNames[rootWeb.RegionalSettings.Collation];
						si.m_ciSiteSortCulture = new CultureInfo(ServerApplication.rgpLCIDs[rootWeb.RegionalSettings.Collation]);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				});
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(959541605u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Unexpected, "Exception thrown while getting web properties data from root web: {0}", ex3);
				throw;
			}
			if (HttpContext.Current != null)
			{
				SPWeb val = CurrentWeb();
				si.m_ciSiteUICulture = new CultureInfo((int)val.Language);
				si.m_ciSiteCulture = val.Locale;
				si.m_fUse24HourTime = val.RegionalSettings.Time24;
				si.m_nCalendarType = val.RegionalSettings.CalendarType;
				si.m_stzSite = new Microsoft.SharePoint.Portal.Infrastructure.SharePointTimeZone(val.RegionalSettings.TimeZone.ID);
				si.m_strCollation = ServerApplication.rgsCollationNames[val.RegionalSettings.Collation];
				si.m_ciSiteSortCulture = new CultureInfo(ServerApplication.rgpLCIDs[val.RegionalSettings.Collation]);
			}
			string siteUrlPath = ctx.SiteUrlPath;
			siteUrlPath = StringUtility.AppendIfNotLastChar(siteUrlPath, '/');
			si.m_strSiteRelativeUrl = siteUrlPath;
			si.m_strLayoutsUrl = siteUrlPath + "_layouts/" + si.m_ciSiteUICulture.LCID.ToString(NumberFormatInfo.CurrentInfo) + "/";
			si.m_strLayoutsUrlToSite = "_layouts/" + si.m_ciSiteUICulture.LCID.ToString(NumberFormatInfo.CurrentInfo) + "/";
			string workspaceUrl = ctx.WorkspaceUrl;
			if (workspaceUrl == null && fAllowPortalApplicationRefresh)
			{
				workspaceUrl = ctx.WorkspaceUrl;
			}
			workspaceUrl = StringUtility.AppendIfNotLastChar(workspaceUrl, '/');
			si.m_strDocumentLibraryUrl = workspaceUrl;
			si.m_CategoryListingRichText = RichTextSupportLevel.HtmlText;
			ULS.SendTraceTag(930116400u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "SiteInfo::GetNewSiteInfo");
			return si;
		}
	}

	public static void RedirectToErrorPageIfProductHasExpired()
	{
		if (ServerContext.Current != null && ServerContext.Current.HasExpired)
		{
			ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)1122));
		}
	}

	public static void RedirectToErrorPageIfBrowserNotSupportedForSiteAdmin()
	{
		if (HttpContext.Current == null)
		{
			return;
		}
		HttpRequest request = HttpContext.Current.Request;
		if (!SearchCommon.IsIE5Plus(request.Browser))
		{
			string[] segments = SPAlternateUrl.ContextUri.Segments;
			string firstString = segments[checked(segments.Length - 1)];
			if (StringSupport.StringCompareInvariantCulture(firstString, "spnewlisting.aspx", ignoreCase: true) != 0)
			{
				ErrorUtils.RedirectToStandardErrorPage((LocStringId)5853);
			}
		}
	}

	public static void RedirectToErrorPageIfBrowserNotSupportedForGlobalAdmin()
	{
		if (HttpContext.Current == null)
		{
			return;
		}
		HttpRequest request = HttpContext.Current.Request;
		if (!SearchCommon.IsIE5Plus(request.Browser))
		{
			string currentExecutionFilePath = request.CurrentExecutionFilePath;
			if (StringSupport.StringCompareInvariantCulture(currentExecutionFilePath, "/_layouts/error.aspx", ignoreCase: true) != 0)
			{
				ErrorUtils.RedirectToStandardErrorPage((LocStringId)5853);
			}
		}
	}

	public static string GetLeftAlignValue()
	{
		if (IsUICultureRTL)
		{
			return "right";
		}
		return "left";
	}

	public static string GetRightAlignValue()
	{
		if (IsUICultureRTL)
		{
			return "left";
		}
		return "right";
	}

	public static string ReverseAlignValueIfRTL(string strAlignValue)
	{
		if (strAlignValue == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "strAlignValue");
		}
		if (IsUICultureRTL)
		{
			if (strAlignValue.Equals("left", StringComparison.OrdinalIgnoreCase))
			{
				return "right";
			}
			if (strAlignValue.Equals("right", StringComparison.OrdinalIgnoreCase))
			{
				return "left";
			}
		}
		return strAlignValue;
	}

	public static void ReverseAlignIfRTL(WebControl ctl)
	{
		if (ctl == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "ctl");
		}
		if (ctl.Attributes == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "ctl.Attributes");
		}
		if (IsUICultureRTL)
		{
			string text = ctl.Attributes["align"];
			if (text != null)
			{
				ctl.Attributes["align"] = ReverseAlignValueIfRTL(text);
			}
		}
	}

	public static void ReverseAlignIfRTL(HtmlControl ctl)
	{
		if (ctl == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "ctl");
		}
		if (ctl.Attributes == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "ctl.Attributes");
		}
		if (IsUICultureRTL)
		{
			string text = ctl.Attributes["align"];
			if (text != null)
			{
				ctl.Attributes["align"] = ReverseAlignValueIfRTL(text);
			}
		}
	}

	public static string GetExampleDateFormat()
	{
		return SPUtility.GetExampleDateFormat(CurrentWeb(), StringResourceManager.GetString((LocStringId)1750), StringResourceManager.GetString((LocStringId)1751), StringResourceManager.GetString((LocStringId)1752));
	}

	public static string GetExampleDateNoYearFormat()
	{
		return SPUtility.FormatDate(CurrentWeb(), DateTime.Now, (SPDateFormat)4);
	}

	public static string GetExampleDateTimeFormat()
	{
		string exampleDateFormat = GetExampleDateFormat();
		string empty = string.Empty;
		SPWeb val = CurrentWeb();
		empty = ((!val.RegionalSettings.Time24) ? ("11" + val.RegionalSettings.TimeSeparator + "00 " + val.RegionalSettings.PM) : ("23" + val.RegionalSettings.TimeSeparator + "00"));
		return exampleDateFormat + " " + empty;
	}

	public DateTime ToSiteTime(DateTime dtInUTC)
	{
		if (dtInUTC.Year == DateTime.MinValue.Year || dtInUTC.Year == DateTime.MaxValue.Year)
		{
			return dtInUTC;
		}
		return SharePointTimeZone.ConvertUTCToSiteTime(dtInUTC);
	}

	public DateTime ToUniversalTime(DateTime dtInSiteTimeZone)
	{
		if (dtInSiteTimeZone.Year == DateTime.MinValue.Year || dtInSiteTimeZone.Year == DateTime.MaxValue.Year)
		{
			return dtInSiteTimeZone;
		}
		return SharePointTimeZone.ConvertSiteTimeToUTC(dtInSiteTimeZone);
	}

	internal string FormatDateTimeValue(DateTime dtInUTC, SPDateFormat dfToUse)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected I4, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		string result = string.Empty;
		if (CurrentWeb() != null)
		{
			result = SPUtility.FormatDate(CurrentWeb(), dtInUTC, dfToUse);
		}
		else
		{
			switch ((int)dfToUse)
			{
			case 1:
				result = dtInUTC.ToShortDateString();
				break;
			case 0:
				result = dtInUTC.ToShortDateString() + " " + dtInUTC.ToShortTimeString();
				break;
			case 2:
				result = dtInUTC.ToShortTimeString();
				break;
			}
		}
		return result;
	}

	internal string FormatShortDate(DateTime dtInUTC)
	{
		return FormatDateTimeValue(dtInUTC, (SPDateFormat)1);
	}

	internal string FormatShortDateAndTime(DateTime dtInUTC)
	{
		return FormatDateTimeValue(dtInUTC, (SPDateFormat)0);
	}

	public string FormatShortDateFromSiteTime(DateTime dtInSiteTimeZone)
	{
		return FormatShortDate(ToUniversalTime(dtInSiteTimeZone));
	}

	public string FormatShortDateFromUniversalTime(DateTime dtInUTC)
	{
		return FormatShortDateFromUniversalTime(dtInUTC, fIgnoreMaxAndMin: false);
	}

	internal string FormatShortDateFromUniversalTime(DateTime dtInUTC, bool fIgnoreMaxAndMin)
	{
		DateTime dtInUTC2 = dtInUTC;
		if (fIgnoreMaxAndMin && (dtInUTC == SqlDateTime.MinValue.Value || dtInUTC == SqlDateTime.MaxValue.Value))
		{
			dtInUTC2 = ToUniversalTime(dtInUTC);
		}
		return FormatShortDate(dtInUTC2);
	}

	public string FormatShortDateAndTimeFromSiteTime(DateTime dtInSiteTimeZone)
	{
		return FormatShortDateAndTime(ToUniversalTime(dtInSiteTimeZone));
	}

	public string FormatShortDateAndTimeFromUniversalTime(DateTime dtInUTC)
	{
		return FormatShortDateAndTime(dtInUTC);
	}

	public DateTime ParseDateToSiteTime(string strDateInSiteTimeZone)
	{
		return ToSiteTime(ParseDateTimeToUniversalTime(strDateInSiteTimeZone, null, fIgnoreMaxAndMin: false));
	}

	public DateTime ParseDateToUniversalTime(string strDateInSiteTimeZone)
	{
		return ParseDateTimeToUniversalTime(strDateInSiteTimeZone, null, fIgnoreMaxAndMin: false);
	}

	internal DateTime ParseDateTimeToUniversalTime(string strDateTimeInSiteTimeZone, bool fIgnoreMaxAndMin)
	{
		string text = strDateTimeInSiteTimeZone.Trim();
		string strTimeInSiteTimeZone = null;
		int num = text.IndexOf(' ');
		if (num > 0)
		{
			strTimeInSiteTimeZone = text.Substring(checked(num + 1));
			text = text.Substring(0, num);
			try
			{
				strTimeInSiteTimeZone = DateTime.Parse(strTimeInSiteTimeZone, DateTimeFormatInfo.CurrentInfo).ToString("HH:mm:ss", DateTimeFormatInfo.CurrentInfo).Trim();
			}
			catch (Exception)
			{
				return new DateTime(0L);
			}
		}
		return ParseDateTimeToUniversalTime(text.Trim(), strTimeInSiteTimeZone, fIgnoreMaxAndMin);
	}

	internal DateTime ParseDateTimeToUniversalTime(string strDateInSiteTimeZone, string strTimeInSiteTimeZone, bool fIgnoreMaxAndMin)
	{
		if (strTimeInSiteTimeZone == null)
		{
			strTimeInSiteTimeZone = string.Empty;
		}
		DateTime minValue = DateTime.MinValue;
		minValue = ((CurrentWeb() == null) ? DateTime.Parse(strDateInSiteTimeZone + " " + strTimeInSiteTimeZone, DateTimeFormatInfo.CurrentInfo) : SPUtility.ParseDate(CurrentWeb(), strDateInSiteTimeZone, strTimeInSiteTimeZone, false));
		if (fIgnoreMaxAndMin && (minValue == SqlDateTime.MinValue.Value || minValue == SqlDateTime.MaxValue.Value))
		{
			return minValue;
		}
		return ToUniversalTime(minValue);
	}

	public bool IsValidSiteTimeShortDateFormat(string strDateToTest)
	{
		if (strDateToTest == null)
		{
			return false;
		}
		if (strDateToTest.Length < 1)
		{
			return true;
		}
		try
		{
			DateTime dateTime = ParseDateToUniversalTime(strDateToTest);
			if (dateTime == new DateTime(0L))
			{
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
