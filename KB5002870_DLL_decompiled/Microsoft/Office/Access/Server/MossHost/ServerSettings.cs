using System.Collections.Specialized;
using System.Globalization;
using Microsoft.Office.Access.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.MossHost;

internal class ServerSettings
{
	private const int BytesInMegabytes = 1048576;

	private ExcelServerSettingsContainer m_settings;

	internal static int MaxColumns => Application.ColumnsMax;

	internal static int MaxRows => Application.RowsMax;

	internal static int MaxSources => Application.SourcesMax;

	internal static int MaxOutputCalculatedColumns => Application.OutputCalculatedColumnsMax;

	internal static int MaxOrderBy => Application.OrderByMax;

	internal static bool AllowOuterJoins => Application.OuterJoinsAllowed;

	internal static bool AllowNonRemotableQueries => Application.NonRemotableQueriesAllowed;

	internal static int MaxRecordsInTable => Application.RecordsInTableMax;

	internal static int ApplicationLogMaxSize => Application.ApplicationLogSizeMax;

	internal static int MaxRequestDuration => Application.RequestDurationMax;

	internal static int MaxSessionsPerUser => Application.SessionsPerUserMax;

	internal static int MaxSessionsPerAnonymousUser => Application.SessionsPerAnonymousUserMax;

	internal static int CacheTimeout => Application.CacheTimeout;

	internal static int MaxSessionMemory => Application.SessionMemoryMax;

	internal static int MaxPrivateBytes => Application.PrivateBytesMax;

	internal static int MaxTemplateSize => Application.TemplateSizeMax;

	internal ExcelServerSettingsContainer EcsSettings => m_settings;

	private static AccessServerWebServiceApplication Application => AccessServerWebServiceApplication.GetLocal(null);

	internal ServerSettings()
	{
		m_settings = new ExcelServerSettingsContainer();
	}

	internal static AccessServerWebServiceApplication GetApplication(SPSite site)
	{
		return AccessServerWebServiceApplication.GetLocal(site);
	}

	internal void InitEcsSettings(AccessServerWebServiceApplication application)
	{
		InitEcsSettings(EcsSettings, application);
	}

	private static void InitEcsSettings(ExcelServerSettingsContainer ecsSettings, AccessServerWebServiceApplication application)
	{
		string groupName = ExcelServerSettingAttribute.Group.EcsSessionManagement.ToString();
		string groupName2 = ExcelServerSettingAttribute.Group.EcsMemoryUtilization.ToString();
		string groupName3 = ExcelServerSettingAttribute.Group.EcsSecurity.ToString();
		string newValue = string.Format(CultureInfo.InvariantCulture.NumberFormat, "{0}", new object[1] { application.SessionsPerUserMax });
		string newValue2 = string.Format(CultureInfo.InvariantCulture.NumberFormat, "{0}", new object[1] { application.PrivateBytesMax });
		string newValue3 = string.Format(CultureInfo.InvariantCulture.NumberFormat, "{0}", new object[1] { application.SessionsPerAnonymousUserMax });
		ecsSettings.SetSetting(groupName, "MaxSessionsPerUser", newValue);
		ecsSettings.SetSetting(groupName2, "MaxPrivateBytes", newValue2);
		ecsSettings.SetSetting(groupName, "MaxSiteCollectionAnonymousSessions", newValue3);
		ecsSettings.SetSetting(groupName3, "AllowCrossDomainAccess", "false");
		AddTrustedLocation(ecsSettings, ExcelConstants.SpecialHttp, application.CacheTimeout, application.RequestDurationMax, application.SessionMemoryMax);
		AddTrustedLocation(ecsSettings, ExcelConstants.SpecialHttps, application.CacheTimeout, application.RequestDurationMax, application.SessionMemoryMax);
	}

	private static void AddTrustedLocation(ExcelServerSettingsContainer ecsSettings, string uriString, int timeout, int maxRequestDuration, int sessionMemoryMax)
	{
		TrustedLocation trustedLocation = new TrustedLocation(uriString, LocationType.SharePoint, includeChildren: true, AllowExternalData.None, allowUdfs: false, "Access Services Trusted Location");
		if (ecsSettings.TrustedLocationList.Contains(trustedLocation))
		{
			StringDictionary stringDictionary = new StringDictionary();
			stringDictionary["Location"] = uriString;
			trustedLocation = (TrustedLocation)ecsSettings.TrustedLocationList.Get(stringDictionary);
		}
		trustedLocation.GetSetting("Location").SetValueDirect(uriString);
		ValueSetting setting = trustedLocation.GetSetting("NewWorkbookSessionTimeout");
		setting.SetValue(timeout.ToString(CultureInfo.InvariantCulture));
		setting = trustedLocation.GetSetting("MaxRequestDuration");
		setting.SetValue(maxRequestDuration.ToString(CultureInfo.InvariantCulture));
		setting = trustedLocation.GetSetting("MaxSessionMemory");
		setting.SetValue(sessionMemoryMax.ToString(CultureInfo.InvariantCulture));
		if (!ecsSettings.TrustedLocationList.Contains(trustedLocation))
		{
			ecsSettings.TrustedLocationList.Add(trustedLocation);
		}
	}
}
