using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossApplicationPeer
{
	private const string FullTextEnabledKey = "FullTextEnabled";

	private static readonly Lazy<IDictionary<ushort, string>> SPTimeZones = new Lazy<IDictionary<ushort, string>>(InitializeTimeZones, LazyThreadSafetyMode.PublicationOnly);

	private SafeSPWeb m_web;

	private SafeSPSite m_site;

	private ApplicationConfiguration m_applicationConfiguration;

	private TimeZoneInfo m_timeZoneInfo;

	private bool? m_fullTextEnabled;

	public string Name { get; private set; }

	public string Title => m_web.GetAppInstanceForAppWeb().Title;

	public Uri Url { get; private set; }

	public Uri AppIsolatedUrl => new Uri(m_web.Url, UriKind.RelativeOrAbsolute);

	public Uri AlternateUrl => new Uri(m_web.NonHostHeaderUrl, UriKind.RelativeOrAbsolute);

	public Uri ServerRelativeUrl { get; private set; }

	public CultureInfo Culture { get; private set; }

	public uint LocaleId { get; private set; }

	public uint UserLocaleId { get; private set; }

	public CultureInfo UICulture { get; private set; }

	public int UIVersion => m_web.UIVersion;

	public TimeZoneInfo TimeZoneInformation
	{
		get
		{
			if (m_timeZoneInfo != null)
			{
				return m_timeZoneInfo;
			}
			throw new TimeZoneNotFoundException();
		}
	}

	public bool? FullTextEnabled
	{
		get
		{
			return m_fullTextEnabled;
		}
		set
		{
			m_fullTextEnabled = value;
			SetFtsEnabledPropertyOnWeb(m_web, value);
			MossHostHelperMethods.RunAsSiteSystemAccount(m_web, delegate(SafeSPWeb spWebWithSystemAccount)
			{
				SetFtsEnabledPropertyOnWeb(spWebWithSystemAccount, value);
				spWebWithSystemAccount.Update();
			});
		}
	}

	public SafeSPWeb Web => m_web;

	public SafeSPSite Site => m_site;

	public SPListCollection Lists => m_web.Lists;

	public IUserPeer CurrentUser { get; private set; }

	public SPWorkflowManager WorkflowManager => m_site.WorkflowManager;

	public SPFeatureCollection Features => m_web.Features;

	public Hashtable AllProperties => m_web.AllProperties;

	public SPBasePermissions EffectiveBasePermissions => m_web.EffectiveBasePermissions;

	public SPFolderCollection Folders => m_web.Folders;

	public bool AllowUnsafeUpdates
	{
		get
		{
			return m_web.AllowUnsafeUpdates;
		}
		set
		{
			m_web.AllowUnsafeUpdates = value;
		}
	}

	public SPRegionalSettings RegionalSettings
	{
		get
		{
			SafeSPContext context = m_web.Context;
			return context.RegionalSettings;
		}
	}

	public SPRegionalSettings WebRegionalSettings => m_web.RegionalSettings;

	public Guid ID { get; private set; }

	public SPPropertyBag Properties => m_web.Properties;

	public string LayoutsFolder => m_web.LayoutsFolder;

	public bool ReadOnly => m_web.Site.ReadOnly;

	public IDictionary<string, object> HostSpecificInfo
	{
		get
		{
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteId", m_web.Site.ID);
			dictionary.Add("SiteSubscriptionId", (m_web.Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(m_web.Site.SiteSubscription.Id) : Guid.Empty);
			dictionary.Add("AppInstanceId", m_web.GetAppInstanceForAppWeb().Id);
			return dictionary;
		}
	}

	public string ApplicationSecretId => ApplicationConfiguration.ApplicationSecretId;

	public string DatabaseName => ApplicationConfiguration.DatabaseName;

	public Guid ServerReferenceId => ApplicationConfiguration.ServerReferenceId;

	public DateTime? LastAccessedDate => m_web.AppDatabaseLastAccessedDate;

	public SPAppDatabaseStorageState StorageState => m_web.AppDatabaseStorageState;

	private ApplicationConfiguration ApplicationConfiguration
	{
		get
		{
			if (m_applicationConfiguration == null)
			{
				m_applicationConfiguration = GetApplicationConfiguration(m_web);
			}
			return m_applicationConfiguration;
		}
	}

	public MossApplicationPeer(SafeSPSite site, SafeSPWeb web)
	{
		m_site = site;
		m_web = web;
		Name = m_web.Name;
		Url = new Uri(m_web.Url, UriKind.RelativeOrAbsolute);
		ServerRelativeUrl = new Uri(m_web.ServerRelativeUrl, UriKind.RelativeOrAbsolute);
		Culture = m_web.UICulture;
		UICulture = m_web.UICulture;
		ID = m_web.ID;
		LocaleId = m_web.RegionalSettings.LocaleId;
		UserLocaleId = RegionalSettings.LocaleId;
		SetTimeZoneInformation();
		if (m_web.CurrentUser != null)
		{
			CurrentUser = new MossUserPeer(m_web.CurrentUser);
		}
		m_applicationConfiguration = TryGetDatabaseInformation(m_web);
		SetFullTextEnabled();
	}

	public MossApplicationPeer(SafeSPWeb web)
		: this(web.Site, web)
	{
	}

	public DateTimeFormatInfo GetCurrentDateTimeFormat()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		SPRegionalSettings regionalSettings = RegionalSettings;
		DateOptions val = new DateOptions(regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)regionalSettings.CalendarType, (string)null, (string)null, regionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), SPUtility.GetTimeSpanFromTimeZone(regionalSettings.TimeZone).ToString(), (string)null);
		val.DateTimeFormat.ShortDatePattern = val.ShortDatePattern;
		return val.DateTimeFormat;
	}

	public string GetFileAsString(string url)
	{
		return m_web.GetFileAsString(url);
	}

	public SPFolder GetFolder(string url)
	{
		return m_web.GetFolder(url);
	}

	public SPList GetBindableList(string name)
	{
		if (string.Equals(name, "UserInfo", StringComparison.Ordinal) || string.Equals(name, m_web.SiteUserInfoList.Title, StringComparison.Ordinal))
		{
			return m_web.SiteUserInfoList;
		}
		return m_web.Lists[name];
	}

	public SPList GetBindableList(Guid guid)
	{
		if (guid == m_web.SiteUserInfoList.ID)
		{
			return m_web.SiteUserInfoList;
		}
		return m_web.Lists[guid];
	}

	public void ApplyWebTemplate(string webTemplate)
	{
		m_web.ApplyWebTemplate(webTemplate);
	}

	public string ProcessBatchData(string batchData)
	{
		return m_web.ProcessBatchData(batchData);
	}

	public void Update()
	{
		m_web.Update();
	}

	public SPList GetCatalog(SPListTemplateType typeCatalog)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return m_web.GetCatalog(typeCatalog);
	}

	public SPFile GetFile(string url)
	{
		return m_web.GetFile(url);
	}

	public void AllowAnonymousOperations()
	{
		m_web.BypassUseRemoteApis();
	}

	public void Delete()
	{
		if (((SPBaseCollection)m_web.Webs).Count != 0)
		{
			throw new ApplicationDesignException(AccessServerMessageId.WebService_DeleteApplicationWithSubwebs, m_web.Name);
		}
		try
		{
			m_web.Delete();
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(1581986u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "Application.Delete: Application does not exist or has already been deleted.");
		}
	}

	public static bool ValidateCanary()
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

	public static int GetCanaryTimeout()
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

	public string MakeFullUrl(string strUrl)
	{
		SafeSPSite site = m_site;
		if (site == null)
		{
			site = m_web.Site;
		}
		return site?.MakeFullUrl(strUrl);
	}

	public static string ThemedImageClusterUrl(string imageFilename, string themeKey)
	{
		return SPUtility.GetThemedImageUrl("/_layouts/15/images/" + imageFilename, themeKey);
	}

	internal static ApplicationConfiguration GetApplicationConfiguration(SafeSPWeb web)
	{
		ValidateWeb(web);
		return new ApplicationConfiguration(web.ID, new Uri(web.Url), web.AppDatabaseServerReferenceId, web.AppDatabaseName, (int)web.Language, web.AppDatabaseTargetApplicationId);
	}

	internal static IDatabaseConfiguration GetDatabaseConfiguration(SafeSPWeb web)
	{
		ValidateWeb(web);
		return new DatabaseConfiguration(new DatabaseServerConfiguration(web.AppDatabaseServerReferenceId), web.AppDatabaseName, (int)web.Language, web.AppDatabaseTargetApplicationId);
	}

	private static void ValidateWeb(SafeSPWeb web)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(web.AppDatabaseName))
		{
			return;
		}
		if (web.IsAccessWeb)
		{
			SPAppInstance appInstance = web.ParentWeb.GetAppInstance(web.AppInstanceId);
			if (appInstance != null && (int)appInstance.Status != 5)
			{
				ULS.SendTraceTag(3724704u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationPeer.GetDatabaseInformation: The web '{0}' has no associated database. AppInstance: Id='{1}'; Status='{2}'.", web.Url, appInstance.Id, appInstance.Status);
			}
			else
			{
				ULS.SendMappedEventTag(1665184u, ULSEvent.eventAccSrvNoApplicationInfoForApp_s, web.Url);
			}
		}
		throw new ConfigurationException(AccessServerMessageId.NoApplicationDatabaseInformation);
	}

	private static ApplicationConfiguration TryGetDatabaseInformation(SafeSPWeb web)
	{
		ApplicationConfiguration result = null;
		try
		{
			result = GetApplicationConfiguration(web);
		}
		catch (ConfigurationException ex)
		{
			if (ex.ExceptionMessage.Id != AccessServerMessageId.NoApplicationDatabaseInformation)
			{
				ULS.SendTraceTag(3028935u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationPeer.TryGetDatabaseInformation: Configuration exception {0} occurred.", ex);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(3028936u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossApplicationPeer.TryGetDatabaseInformation: An unknown exception {0} occurred.", ex2);
		}
		return result;
	}

	private static bool IsErrorCanaryFailure(int errorCode)
	{
		switch (errorCode)
		{
		case -2130575252:
			ULS.SendTraceTag(1955866u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationPeer.IsErrorCanaryFailure: Canary timed out.");
			return true;
		case -2130575251:
			ULS.SendTraceTag(1955867u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationPeer.IsErrorCanaryFailure: Canary is missing, invalid, or has been tampered with.");
			return true;
		default:
			ULS.SendTraceTag(1955868u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossApplicationPeer.IsErrorCanaryFailure: Non-canary error code returned: {0}", errorCode);
			return false;
		}
	}

	private static void SetFtsEnabledPropertyOnWeb(SafeSPWeb web, bool? fullTextEnabled)
	{
		if (fullTextEnabled.HasValue)
		{
			web.AllProperties["FullTextEnabled"] = fullTextEnabled.Value.ToString();
		}
		else
		{
			web.AllProperties.Remove("FullTextEnabled");
		}
	}

	private static IDictionary<ushort, string> InitializeTimeZones()
	{
		Dictionary<ushort, string> dictionary = new Dictionary<ushort, string>();
		foreach (TimeZoneInfo systemTimeZone in TimeZoneInfo.GetSystemTimeZones())
		{
			string id = systemTimeZone.Id;
			try
			{
				ushort timeZoneIDByKeyName = SPRegionalSettings.GetTimeZoneIDByKeyName(id);
				dictionary.Add(timeZoneIDByKeyName, id);
				ULS.SendTraceTag(2883747u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationPeer.InitializeTimeZones: SharePoint time zone ID={0} mapped to system time zone '{1}'.", timeZoneIDByKeyName, id);
			}
			catch (KeyNotFoundException)
			{
				ULS.SendTraceTag(2883776u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationPeer.InitializeTimeZones: No SharePoint time zone exists for system time zone '{0}'", id);
			}
		}
		return dictionary;
	}

	private void SetTimeZoneInformation()
	{
		SPTimeZone timeZone = WebRegionalSettings.TimeZone;
		if (SPTimeZones.Value.TryGetValue(timeZone.ID, out var value))
		{
			m_timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(value);
			ULS.SendTraceTag(7169416u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossApplicationPeer.TimeZoneInformation: Found mapping for SharePoint time zone with ID={0} and Description='{1}' to system time zone {2}", timeZone.ID, timeZone.Description, value);
		}
		else
		{
			ULS.SendTraceTag(7169417u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossApplicationPeer.TimeZoneInformation: No mapping exists for SharePoint time zone with ID={0} and Description='{1}'", timeZone.ID, timeZone.Description);
		}
	}

	private void SetFullTextEnabled()
	{
		if (m_web.AllProperties.ContainsKey("FullTextEnabled") && bool.TryParse(m_web.AllProperties["FullTextEnabled"] as string, out var result))
		{
			m_fullTextEnabled = result;
		}
		m_fullTextEnabled = null;
	}
}
