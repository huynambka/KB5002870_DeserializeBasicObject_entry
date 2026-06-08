using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.Storage;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Online.TokenManagerForAlchemy.ConsumerEndpoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossApplicationHost : IApplicationHostPeer
{
	public bool Valid => SafeSPControl.GetContextWeb(HttpContext.Current)?.Exists ?? false;

	public bool CatchAccessDeniedException
	{
		get
		{
			return SPSecurity.CatchAccessDeniedException;
		}
		set
		{
			SPSecurity.CatchAccessDeniedException = value;
		}
	}

	public IResources Resources => new MossResources();

	public string DisplayNameOfPrincipal(string input)
	{
		SPWeb web = SPContext.Current.Web;
		SPPrincipalInfo val = SPUtility.ResolvePrincipal(web, input, (SPPrincipalType)15, (SPPrincipalSource)15, (SPUserCollection)null, false);
		if (val != null)
		{
			return val.DisplayName;
		}
		return string.Empty;
	}

	public static RequestApplication GetRequestApplication(SafeSPWeb web)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		MossApplicationPeer mossApplicationPeer = new MossApplicationPeer(web);
		return new RequestApplication(mossApplicationPeer.ID, mossApplicationPeer.Site.ID, mossApplicationPeer.Url, mossApplicationPeer.ServerRelativeUrl, mossApplicationPeer.AlternateUrl, new Uri(SPUtility.ReplaceEmbeddedPrefixedUrlsWithServerRelativeUrls("~siteLayouts/accsvc/"), UriKind.Relative), mossApplicationPeer.Name, mossApplicationPeer.Title, mossApplicationPeer.Culture, mossApplicationPeer.LocaleId, mossApplicationPeer.UICulture, mossApplicationPeer.UserLocaleId, mossApplicationPeer.UIVersion, mossApplicationPeer.TimeZoneInformation, mossApplicationPeer.LayoutsFolder, mossApplicationPeer.ServerReferenceId, mossApplicationPeer.DatabaseName, mossApplicationPeer.ApplicationSecretId, mossApplicationPeer.LastAccessedDate, ((object)mossApplicationPeer.StorageState).ToString(), mossApplicationPeer.ReadOnly, mossApplicationPeer.GetCurrentDateTimeFormat(), AnonymousAccessMode.ReadOnly);
	}

	public static RequestUser GetRequestUser(SafeSPWeb web)
	{
		MossCurrentUser mossCurrentUser = new MossCurrentUser(web);
		return new RequestUser(mossCurrentUser.Name, mossCurrentUser.Email, mossCurrentUser.LoginName, mossCurrentUser.GetAuthenticatedRole(), mossCurrentUser.IsAuthenticated);
	}

	public static RequestContext GetRequestContext(SafeSPWeb web)
	{
		RequestApplication requestApplication = (web.IsAccessWeb ? GetRequestApplication(web) : null);
		RequestUser requestUser = GetRequestUser(web);
		return new RequestContext(new Uri(web.Url), requestApplication, requestUser);
	}

	public static string CreateThemedImageClusterUrl(string imageFilename, string themeKey)
	{
		return SPUtility.GetThemedImageUrl("/_layouts/15/images/" + imageFilename, themeKey);
	}

	public RequestContext GetRequestContext()
	{
		SafeSPWeb web = new SafeSPWeb(SPContext.Current);
		return GetRequestContext(web);
	}

	public void ValidateApplicationEntryPoint()
	{
		SafeSPContext contextSite = Microsoft.Office.Access.Services.Host.MossHost.GetContextSite();
		if (contextSite != null && string.IsNullOrEmpty(GetSiteCollectionRelativeUrl(contextSite)))
		{
			throw new ApplicationDesignException(AccessServerMessageId.WebService_InvalidApplicationEndPoint, contextSite.Site.Url);
		}
	}

	private static string GetSiteCollectionRelativeUrl(SafeSPContext context)
	{
		return new Uri(context.Site.Url).MakeRelativeUri(new Uri(context.Web.Url)).ToString();
	}

	public void HandleAccessDenied(Exception ex)
	{
		SPUtility.HandleAccessDenied(ex);
	}

	public string GetLocalizedString(string source, string resource, uint lcid)
	{
		return SPUtility.GetLocalizedString(source, resource, lcid);
	}

	public bool Redirect(string url)
	{
		return SPUtility.Redirect(url, (SPRedirectFlags)0, HttpContext.Current);
	}

	public bool RedirectToPage(string pagePath)
	{
		return SPUtility.Redirect(pagePath, (SPRedirectFlags)5, HttpContext.Current);
	}

	public void TransferToErrorPage(string message, string linkText, string linkUrl)
	{
		SPUtility.TransferToErrorPage(message, linkText, linkUrl);
	}

	public int LocalToJulianDay(int year, int month, int day)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		SimpleDate val = new SimpleDate(year, month, day);
		return SPIntlCal.LocalToJulianDay((SPCalendarType)1, ref val);
	}

	public void RegisterScriptMenu(Page page, HttpContext context)
	{
		HtcMenuClientFiles.RegisterScript(page, context);
	}

	public void RegisterScriptAfterUI(Page page, string name, bool localizable, bool defer)
	{
		ScriptLink.RegisterScriptAfterUI(page, name, localizable, defer);
	}

	public void RegisterScript(Page page, string name, bool localizable, bool defer)
	{
		ScriptLink.Register(page, name, localizable, defer);
	}

	public string GetApplicationPoolAccountName()
	{
		return AccessServicesWebServiceApplication.Local.GetApplicationPoolAccount().Value;
	}

	public int GetMaxDatabasesPerLogicalServer()
	{
		return AccessServicesWebServiceApplication.Local.MaxDatabasesPerLogicalServer;
	}

	public bool IsHosted()
	{
		return AccessServicesWebServiceApplication.Local.Hosted;
	}

	public Uri GetRequestUrl()
	{
		return SPAlternateUrl.ContextUri;
	}

	public string GetMarketPlaceServiceUrl()
	{
		Uri uri = null;
		try
		{
			uri = new Uri(SPUtility.GetMarketplaceAppInfoQueryUrl());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5882762u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationHost.MarketPlaceAppInfoUrl returned: '{0}'.", ex.Message);
		}
		if (!(uri != null))
		{
			return null;
		}
		return uri.Scheme + "://" + uri.Host;
	}

	public string GetWebUrl()
	{
		SafeSPWeb contextWeb = SafeSPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb.Exists)
		{
			return contextWeb.Url;
		}
		string text = GetRequestUrl().AbsoluteUri;
		int num = text.LastIndexOf("_vti_bin", StringComparison.OrdinalIgnoreCase);
		if (num != -1)
		{
			text = text.Substring(0, num);
		}
		return text;
	}

	public ISecureStoreManager GetSecureStoreManager(LoginType loginType)
	{
		return SecureStoreFactory.Create(loginType);
	}

	public ISecureStoreManager GetSecureStoreManager(LoginType loginType, SPServiceContext context)
	{
		return new SecureStoreManager(loginType, context);
	}

	public BlobStorage GetBlobStorage(BlobStorageType storageType, NetworkCredential credential, IBlobStorage secondaryStorage)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AzureEnvironment val = (AzureEnvironment)(ApplicationHost.SessionHost.IsCNHosted ? 1 : 0);
		return (BlobStorage)(object)AzureBlobStorage.GetInstance(credential, secondaryStorage, val);
	}

	public DatabaseStorageHost GetDatabaseStorageHost(DatabaseStorageType storageType, Guid siteId, Guid webId)
	{
		return SPDatabaseHost.GetInstance(storageType, siteId, webId);
	}

	public IMonitoredScopePeer CreateMonitoredScopePeer(string trace, uint? executionThreshold)
	{
		if (!executionThreshold.HasValue)
		{
			return new MossMonitoredScope(trace);
		}
		return new MossMonitoredScope(trace, executionThreshold.Value);
	}

	public bool CheckUserHasAccessServicesLicense()
	{
		bool flag = true;
		using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFE, "MossApplicationHost.CheckUserHasAccessServicesLicense"))
		{
			if (ContextScope.Current.User.IsAuthenticated)
			{
				flag = SPContext.Current.Site.WebApplication.IsUserLicensedForEntity("AccessServices");
			}
		}
		ULS.SendTraceTag(2424993u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationHost.CheckUserHasAccessServicesLicense returned: '{0}'.", flag);
		return flag;
	}

	public bool IsAccessServicesEnabled(string siteUrl)
	{
		using SafeSPSite site = new SafeSPSite(siteUrl);
		return IsAccessServicesEnabled(site);
	}

	public bool IsAccessServicesEnabled(Guid siteId)
	{
		using SafeSPSite site = new SafeSPSite(siteId);
		return IsAccessServicesEnabled(site);
	}

	private static bool IsAccessServicesEnabled(SafeSPSite site)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(new Guid("BB97FC65-5500-43F5-899C-33E9279A0996"), "3/27/2018", "Access_MossApplicationHost_DeprecationOptoutProbeTenant") && SharePointHelperMethods.CheckIfHeartbeatTenantUrl(site.Url))
			{
				ULS.SendTraceTag(36726307u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationHost.IsNewAppEnabled: Url: {0} is for Heartbeat site. Enable apps for the tenant.", site.Url);
				return true;
			}
			bool flag = DatabaseProviderSettings.IsEnabled(site.SiteSubscription);
			ULS.SendTraceTag(2425024u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationHost.IsAccessServicesEnabled returned: '{0}'.", flag);
			return flag;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2425025u, ULSCat.msoulscat_ACCSRV_Host, ex, "MossApplicationHost.IsAccessServicesEnabled - An unhandled internal exception has occurred");
			throw;
		}
	}

	public bool IsAccessServicesNewAppEnabled(string siteUrl)
	{
		using SafeSPSite site = new SafeSPSite(siteUrl);
		return IsAccessServicesNewAppEnabled(site);
	}

	public bool IsAccessServicesNewAppEnabled(Guid siteId)
	{
		using SafeSPSite site = new SafeSPSite(siteId);
		return IsAccessServicesNewAppEnabled(site);
	}

	private static bool IsAccessServicesNewAppEnabled(SafeSPSite site)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(new Guid("BB97FC65-5500-43F5-899C-33E9279A0996"), "3/27/2018", "Access_MossApplicationHost_DeprecationOptoutProbeTenant") && SharePointHelperMethods.CheckIfHeartbeatTenantUrl(site.Url))
			{
				ULS.SendTraceTag(36726336u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationHost.IsNewAppEnabled: Url: {0} is for Heartbeat site. Allow the tenant for new apps.", site.Url);
				return true;
			}
			bool flag = DatabaseProviderSettings.IsNewAppEnabled(site.SiteSubscription);
			ULS.SendTraceTag(22421646u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationHost.IsAccessServicesNewAppEnabled returned: '{0}'.", flag);
			return flag;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(22421647u, ULSCat.msoulscat_ACCSRV_Host, ex, "MossApplicationHost.IsAccessServicesNewAppEnabled - An unhandled internal exception has occurred");
			throw;
		}
	}

	public string BuildDatePickerQueryString()
	{
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		SPContext current = SPContext.Current;
		SPRegionalSettings regionalSettings = current.RegionalSettings;
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFE, "MossApplicationHost.BuildDatePickerQueryString"))
		{
			string name = Enum.GetName(typeof(SPCalendarType), regionalSettings.CalendarType);
			monitoredScopeToLogResponseData.AppendNote("CalendarType", name);
			monitoredScopeToLogResponseData.AppendNote("LocaleId", regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture));
		}
		StringBuilder stringBuilder = new StringBuilder(current.Web.ServerRelativeUrl.ToString());
		if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] != '/')
		{
			stringBuilder.Append("/");
		}
		stringBuilder.Append(SPUtility.GetLayoutsFolder(current.Site) + "/iframe.aspx");
		stringBuilder.Append("?&cal=");
		stringBuilder.Append((int)regionalSettings.CalendarType);
		stringBuilder.Append("&lcid=");
		stringBuilder.Append((int)regionalSettings.LocaleId);
		stringBuilder.Append("&langid=");
		stringBuilder.Append(Thread.CurrentThread.CurrentUICulture.LCID);
		stringBuilder.Append("&tz=");
		stringBuilder.Append(SPUtility.GetTimeSpanFromTimeZone(regionalSettings.TimeZone).ToString());
		stringBuilder.Append("&ww=");
		StringBuilder stringBuilder2 = new StringBuilder(7);
		for (int num = 6; num >= 0; num--)
		{
			stringBuilder2.Append((((regionalSettings.WorkDays >> num) & 1) == 0) ? "0" : "1");
		}
		stringBuilder.Append(stringBuilder2);
		stringBuilder.Append("&fdow=");
		stringBuilder.Append((int)regionalSettings.FirstDayOfWeek);
		stringBuilder.Append("&fwoy=");
		stringBuilder.Append(regionalSettings.FirstWeekOfYear);
		stringBuilder.Append("&hj=");
		stringBuilder.Append(regionalSettings.AdjustHijriDays);
		stringBuilder.Append("&swn=");
		stringBuilder.Append(regionalSettings.ShowWeeks);
		DateTime dateTime = new DateTime(1900, 1, 1);
		DateTime dateTime2 = new DateTime(8900, 12, 31);
		SimpleDate val = new SimpleDate(dateTime.Year, dateTime.Month, dateTime.Day);
		int value = SPIntlCal.LocalToJulianDay((SPCalendarType)1, ref val);
		SimpleDate val2 = new SimpleDate(dateTime2.Year, dateTime2.Month, dateTime2.Day);
		int value2 = SPIntlCal.LocalToJulianDay((SPCalendarType)1, ref val2);
		stringBuilder.Append("&minjday=");
		stringBuilder.Append(value);
		stringBuilder.Append("&maxjday=");
		stringBuilder.Append(value2);
		stringBuilder.Append("&date=");
		return stringBuilder.ToString();
	}

	public string GetAppName()
	{
		SPContext current = SPContext.Current;
		return current.Web.Title;
	}

	public string GetUserCulture()
	{
		string result = "";
		try
		{
			int localeId = (int)SPContext.Current.RegionalSettings.LocaleId;
			CultureInfo cultureInfo = new CultureInfo(localeId);
			result = cultureInfo.Name;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5796568u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossApplicationHost.GetUserCulture: Failed with Exception: {0}", ex);
		}
		return result;
	}

	public bool ValidateCanary()
	{
		//IL_001b: Expected O, but got Unknown
		try
		{
			return SPUtility.ValidateFormDigest();
		}
		catch (COMException ex)
		{
			if (!IsErrorCanaryFailure(ex.ErrorCode))
			{
				throw;
			}
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			if (!IsErrorCanaryFailure(ex3.ErrorCode))
			{
				throw;
			}
		}
		return false;
	}

	public void RegisterAlchemyAppToAAD(List<Uri> redirectUrls)
	{
		Guid iD = ContextScope.Current.Application.ID;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRaddataConnectToExchange))
		{
			AADOperator.RegisterApp(iD, redirectUrls);
		}
	}

	public void RegisterAlchemyAppToAAD(List<Uri> redirectUrls, Dictionary<Guid, List<Guid>> permissionList)
	{
		Guid iD = ContextScope.Current.Application.ID;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRaddataConnectToExchange))
		{
			AADOperator.RegisterApp(iD, redirectUrls, permissionList);
		}
	}

	public void DeregisterAlchemyAppFromAAD()
	{
		Guid iD = ContextScope.Current.Application.ID;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRaddataConnectToExchange))
		{
			AADOperator.DeregisterApp(iD);
		}
	}

	public void SetAppRequireResourceAccessScope(Dictionary<Guid, List<Guid>> permissionList)
	{
		Guid iD = ContextScope.Current.Application.ID;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRaddataConnectToExchange))
		{
			AADOperator.SetAppRequireResourceAccessScope(iD, permissionList);
		}
	}

	private static bool IsErrorCanaryFailure(int errorCode)
	{
		switch (errorCode)
		{
		case -2130575252:
			ULS.SendTraceTag(3028932u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationPeer.IsErrorCanaryFailure: Canary timed out.");
			return true;
		case -2130575251:
			ULS.SendTraceTag(3028933u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationPeer.IsErrorCanaryFailure: Canary is missing, invalid, or has been tampered with.");
			return true;
		default:
			ULS.SendTraceTag(3028934u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossApplicationPeer.IsErrorCanaryFailure: Non-canary error code returned: {0}", errorCode);
			return false;
		}
	}

	public int GetCanaryTimeout()
	{
		SPFormDigestSettings formDigestSettings = SPContext.Current.Site.WebApplication.FormDigestSettings;
		if (formDigestSettings.Enabled)
		{
			double num = formDigestSettings.Timeout.TotalMilliseconds;
			if (num > 2147483647.0)
			{
				num = 2147483647.0;
			}
			return Convert.ToInt32(num * 0.8);
		}
		return 0;
	}

	public void SetAppPrincipalIdentifier(string appPrincipalIdentifier)
	{
		SPAppRequestContext.InitCurrent(appPrincipalIdentifier);
	}

	public string MakeFullUrl(string strUrl)
	{
		SPSite site = SPContext.Current.Site;
		if (site != null)
		{
			return site.MakeFullUrl(strUrl);
		}
		return null;
	}

	public string GetBrowserCacheSafeLayoutsUrl(string filename)
	{
		return Microsoft.Office.Access.Services.OM.Encoding.UrlPathEncode(SPUtility.MakeBrowserCacheSafeLayoutsUrl(filename, false), allowHashParameter: true);
	}

	public string ThemedImageClusterUrl(string imageFilename, string themeKey)
	{
		return CreateThemedImageClusterUrl(imageFilename, themeKey);
	}

	public void SendEmail(Guid siteId, string fromName, string to, string cc, string bcc, string subject, string body)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0021: Expected O, but got Unknown
		SPSite val = new SPSite(siteId);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				SPUtility.SendEmail(val2, fromName, to, cc, bcc, subject, body);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				if (((Exception)(object)ex2).Message.Equals(SPResource.GetString(val2.UICulture, "SendEmailInvalidRecipients", new object[0]), StringComparison.CurrentCulture))
				{
					throw new InvalidEmailRecipientException((Exception)(object)ex2);
				}
				throw;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
