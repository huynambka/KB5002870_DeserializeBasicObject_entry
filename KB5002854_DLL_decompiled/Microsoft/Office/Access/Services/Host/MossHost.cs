using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Security;
using System.Security.AccessControl;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Configuration;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Access.Services.Extensions;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.Win32;

namespace Microsoft.Office.Access.Services.Host;

internal class MossHost : IAccessServicesHost, IExcelServerHost, IExcelServerProxyHost
{
	private static class FactoryInfo<TChannel>
	{
		private static LockInfo s_lock = new LockInfo();

		private static ChannelFactory<TChannel> s_factory;

		private static string s_endpointConfigurationName;

		public static ChannelFactory<TChannel> Factory
		{
			get
			{
				return s_factory;
			}
			set
			{
				s_factory = value;
			}
		}

		public static string EndpointConfigurationName
		{
			get
			{
				return s_endpointConfigurationName;
			}
			set
			{
				s_endpointConfigurationName = value;
			}
		}

		public static LockInfo Lock => s_lock;
	}

	private class MossHostExecutionContext : IHostExecutionContext
	{
		private SPServiceContext m_serviceContext;

		public static MossHostExecutionContext Capture()
		{
			SPServiceContext current = SPServiceContext.Current;
			if (current == (SPServiceContext)null)
			{
				ULS.SendTraceTag(405577u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostExecutionContext.Capture: SPServiceContext was null.");
				return null;
			}
			ULS.SendTraceTag(405578u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostExecutionContext.Capture: SPServiceContext was not null.");
			return new MossHostExecutionContext(current);
		}

		public IDisposable Inherit()
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			SPServiceContextScope result = null;
			try
			{
				result = new SPServiceContextScope(m_serviceContext);
			}
			catch (OutOfMemoryException)
			{
				ULS.SendTraceTag(405579u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "MossHostExecutionContext.Inherit: Got an OOM when trying inherit host context.");
			}
			return (IDisposable)result;
		}

		private MossHostExecutionContext(SPServiceContext context)
		{
			m_serviceContext = context;
		}
	}

	internal static class Constants
	{
		internal const string ConfigInsecureEndpointName = "http";

		internal const string ConfigSecureEndpointName = "https";
	}

	private const string ServerRoleSingleServer = "SINGLESERVER";

	private const string ServerRoleWfe = "WFE";

	private const string ServerRoleApplicationServer = "APPLICATION";

	private const string MuiPathRegistryKey = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0";

	private const string MuiPathRegistryName = "MUIPath";

	private const string IntlDllName = "xlsrvintl.dll";

	private const string PathSeparator = "\\";

	private const string ExtensionBaseNamespace = "Microsoft.Office.Excel.Server";

	private const string CustomExtensionSettingKey = "CustomExtension";

	private const string InstalledLanguagesRegistryKey = "SOFTWARE\\Microsoft\\Office Server\\16.0\\InstalledLanguages";

	private const ExcelServerFeature EnabledWssFeatures = ExcelServerFeature.GetImageAllowSize | ExcelServerFeature.ExternalData;

	private const ExcelServerFeature EnabledFeaturesMoss = ExcelServerFeature.GetImageAllowSize | ExcelServerFeature.RestApi | ExcelServerFeature.ExternalData | ExcelServerFeature.JSOM | ExcelServerFeature.API | ExcelServerFeature.Evaluation | ExcelServerFeature.WebPart;

	private const ExcelServerFeature EnabledFeaturesWac = ExcelServerFeature.GetImageAllowSize | ExcelServerFeature.ExternalData | ExcelServerFeature.Editing | ExcelServerFeature.ScratchPad;

	private static readonly TimeSpan MinutesBeforeExpiration = new TimeSpan(0, 15, 0);

	private static IExcelServerFileLockerHost s_fileLocker = new MossHostFileLocker();

	private List<IHostExtension> m_extensionList = new List<IHostExtension>();

	private bool? isCNHosted;

	private MossListCsdlWriter m_listCsdlWriter = new MossListCsdlWriter();

	private MossListDataLinkFactory m_listDataLinkFactory = new MossListDataLinkFactory();

	public int HostId => 0;

	public virtual IAccessServicesHostSettings Settings => AccessServicesHost.AdsSettings.EcsSettings;

	public virtual EcsInstanceInformation[] EcsList => AccessServicesHost.EcsList;

	public virtual bool UseHttpsForWebServices => AccessServicesHost.CurrentHost.UseHttpsForWebServices;

	public virtual bool ManagedServicesOnly => false;

	public virtual string CurrentUserName
	{
		get
		{
			SPUser currentUser = CurrentUser;
			if (currentUser != null)
			{
				return ((SPPrincipal)currentUser).LoginName;
			}
			return WindowsIdentity.GetCurrent().Name;
		}
	}

	public string UserFriendlyDisplayName
	{
		get
		{
			SPUser currentUser = CurrentUser;
			if (currentUser != null)
			{
				return ((SPPrincipal)currentUser).Name;
			}
			return string.Empty;
		}
	}

	public virtual string CurrentUserSid
	{
		get
		{
			SPUser currentUser = CurrentUser;
			if (currentUser == null)
			{
				return ExcelConstants.AnonymousUserSecurityIdentifier.Value;
			}
			if (IsWindowsAuthenticationMode)
			{
				return currentUser.Sid;
			}
			return ExcelConstants.FormsAuthSecurityIdentifier.Value;
		}
	}

	public virtual Guid RequestSiteId => CurrentWeb.Site.ID;

	public bool HasRequestSiteId => HasCurrentWeb;

	public virtual bool IsWindowsAuthenticationMode => SPSecurity.AuthenticationMode == System.Web.Configuration.AuthenticationMode.Windows;

	public virtual bool IsProductEnabled
	{
		get
		{
			if (IsFeatureEnabled(ExcelServerFeature.Evaluation))
			{
				return !Licensing.HasExpired;
			}
			return true;
		}
	}

	public string CacheDirectory => null;

	public string BuildVersion => string.Empty;

	public ISimplePerfCounterAdapter PerfCounterAdapter => new ExcelServerPerfCounterAdapterMoss();

	public bool IsCorrectlyProvisioned
	{
		get
		{
			try
			{
				AccessServicesWebServiceApplication.GetLocal();
				return true;
			}
			catch (InvalidOperationException)
			{
				return false;
			}
		}
	}

	public bool HasConfigurationFile => AccessServicesWebServiceApplicationProxy.OnlyClientConfiguration != null;

	public bool SettingsAvailable => AccessServicesHost.CurrentHost.Settings != null;

	public bool IsCNHosted
	{
		get
		{
			if (!isCNHosted.HasValue)
			{
				try
				{
					if ((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null)
					{
						isCNHosted = SPFarm.Local.InitializationSettings.GetValue<bool>("TenantXP_IsCNHosted");
					}
					else
					{
						isCNHosted = false;
					}
				}
				catch (Exception)
				{
					isCNHosted = false;
				}
			}
			return isCNHosted.Value;
		}
	}

	protected virtual Configuration ClientConfiguration => AccessServicesWebServiceApplicationProxy.ClientConfiguration;

	private Configuration ClientConfigurationInternal => ClientConfiguration;

	private static SafeSPWeb CurrentWeb => GetContextSite().Web;

	private static bool HasCurrentWeb
	{
		get
		{
			if (HttpContext.Current != null)
			{
				return SafeSPControl.GetContextWeb(HttpContext.Current) != null;
			}
			return false;
		}
	}

	private static SPUser CurrentUser
	{
		get
		{
			if (HasCurrentWeb)
			{
				return (CurrentWeb != null) ? CurrentWeb.CurrentUser : null;
			}
			return null;
		}
	}

	public IListCsdlWriter ListCsdlWriter => m_listCsdlWriter;

	public IListDataLinkFactory ListDataLinkFactory => m_listDataLinkFactory;

	public string AppPrincipalIdentifier
	{
		get
		{
			string result = null;
			SPAppRequestContext current = SPAppRequestContext.Current;
			if (current != null)
			{
				result = current.AppIdentifier;
			}
			return result;
		}
	}

	public IAccessServicesResourceConsumptionProvider AccessServicesResourceConsumptionProviderInstance => AccessServicesResourceConsumptionProvider.Local;

	public IResponseTimeUsageProvider ResponseTimeUsageProviderInstance => ResponseTimeUsageProvider.Local;

	public virtual string GetLocalEcsServerId()
	{
		return AccessServicesWebServiceApplication.GetLocalAdsServerId();
	}

	public virtual SortedList<string, int> GetInstalledUICultures()
	{
		SortedList<string, int> sortedList = new SortedList<string, int>(StringComparer.OrdinalIgnoreCase);
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			ULS.SendTraceTag(405522u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.GetInstalledUICultures: Retrieving the list of currently installed UI cultures.");
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0\\InstalledLanguages", RegistryKeyPermissionCheck.ReadSubTree, RegistryRights.ExecuteKey);
				string[] valueNames = registryKey.GetValueNames();
				foreach (string text in valueNames)
				{
					if (!string.IsNullOrEmpty(text) && ExcelServerRegionalSettings.TryGetCultureInfo(text, out var cultureInfo))
					{
						sortedList.Add(cultureInfo.Name, cultureInfo.LCID);
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append("; ");
						}
						stringBuilder.Append(cultureInfo.Name);
					}
				}
			}
			if (sortedList.Count == 0)
			{
				throw new InvalidOperationException("OSG reports that there are no installed languages.");
			}
		}
		catch (SecurityException)
		{
			ULS.SendTraceTag(405525u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.GetInstalledUICultures: Security exception, probably import on a cold server");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(405526u, UlsInformation.CalculationServer, ex2, "MossHost.GetInstalledUICultures: Unexpected exception");
			throw;
		}
		ULS.SendTraceTag(405527u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.GetInstalledUICultures: Retrieved the following installed UI cultures: {0}", stringBuilder.ToString());
		return sortedList;
	}

	public virtual void RunWithElevatedPrivileges(CodeToRunElevated codeToRunElevated)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		CodeToRunElevated val = (CodeToRunElevated)delegate
		{
			codeToRunElevated();
		};
		SPSecurity.RunWithElevatedPrivileges(val);
	}

	public virtual ExcelServerRegionalSettings GetCurrentRegionalSettings()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		SafeSPContext contextSite = GetContextSite();
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
		SPTimeZoneInformation timeZoneInformation = default(SPTimeZoneInformation);
		if (contextSite != null)
		{
			bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
			try
			{
				SPSecurity.CatchAccessDeniedException = false;
				SPRegionalSettings regionalSettings = contextSite.RegionalSettings;
				cultureInfo = CultureInfo.GetCultureInfo((int)regionalSettings.LocaleId);
				timeZoneInformation = regionalSettings.TimeZone.Information;
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(405529u, UlsInformation.Wfe, ULSTraceLevel.Medium, "MossHost.GetCurrentRegionalSettings: The current user does not have access to the path (probably the root site). Falling back to current thread cultures. UI Culture: '{0}'. Data Culture: '{1}'.", currentUICulture.Name, cultureInfo.Name);
			}
			catch (SecurityException)
			{
				ULS.SendTraceTag(405530u, UlsInformation.Wfe, ULSTraceLevel.Medium, "MossHost.GetCurrentRegionalSettings: A security exception occurred. This may be caused by an import on a cold server. Falling back to current thread cultures. UI Culture: '{0}'. Data Culture: '{1}'.", currentUICulture.Name, cultureInfo.Name);
			}
			finally
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			}
		}
		else
		{
			ULS.SendTraceTag(1651346u, UlsInformation.Wfe, ULSTraceLevel.Medium, "MossHost.GetCurrentRegionalSettings: No SharePoint context available. Falling back to current thread cultures. Falling back to current thread cultures. UI Culture: '{0}'. Data Culture: '{1}'.", currentUICulture.Name, cultureInfo.Name);
		}
		return new ExcelServerRegionalSettings(currentUICulture, cultureInfo, SPTimeZoneInformationToTimeZoneInformation(timeZoneInformation));
	}

	public virtual object GetUserToken(byte[] userToken)
	{
		return null;
	}

	public virtual void GetCurrentUserToken(out byte[] userToken, out int userTokenTtl)
	{
		SPUser currentUser = CurrentUser;
		if (currentUser != null)
		{
			userToken = ((SPPrincipal)currentUser).ParentWeb.Site.UserToken.BinaryToken;
			TimeSpan timeSpan = SPWebService.ContentService.TokenTimeout.Subtract(MinutesBeforeExpiration);
			if (timeSpan.TotalMinutes < 0.0)
			{
				timeSpan = SPWebService.ContentService.TokenTimeout;
				ULS.SendTraceTag(405533u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.GetCurrentUserToken: The UserTokenTtl is set to {0} minutes which is too low for scenarios that require using the cached token for background operations (autosave, lock manipulation); please consider increasing the token TTL value in your enviroment.", timeSpan.TotalMinutes);
			}
			userTokenTtl = (int)timeSpan.TotalMinutes;
		}
		else
		{
			userToken = null;
			userTokenTtl = 0;
		}
	}

	public virtual IExcelServerFileLockerHost GetFileLockerInstance()
	{
		return s_fileLocker;
	}

	public virtual IExcelServerFileLoaderHost CreateFileLoader()
	{
		return new MossHostFileLoader();
	}

	public virtual string GetRequestZone(HttpContext httpContext)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		if (httpContext != null)
		{
			SafeSPContext safeSPContext = new SafeSPContext(SPContext.GetContext(httpContext));
			if (safeSPContext != null)
			{
				text = ((object)safeSPContext.Site.Zone).ToString();
				ULS.SendTraceTag(405536u, UlsInformation.Wfe, ULSTraceLevel.VerboseEx, "MossHost.GetRequestZone: zone = {0}", text);
			}
		}
		return text;
	}

	public virtual Uri CanonicalizeWorkbookUri(Uri originalUri)
	{
		Uri uri = MossHostHelperMethods.RebaseUriToZone(originalUri, (SPUrlZone)0);
		return new Uri(uri.AbsoluteUri);
	}

	public virtual string StringRepresentationOfUrlToSendDown(Uri uri)
	{
		return uri.ToString();
	}

	public bool IsFeatureEnabled(ExcelServerFeature feature)
	{
		bool flag = (feature & (ExcelServerFeature.GetImageAllowSize | ExcelServerFeature.RestApi | ExcelServerFeature.ExternalData | ExcelServerFeature.JSOM | ExcelServerFeature.API | ExcelServerFeature.Evaluation | ExcelServerFeature.WebPart)) == feature;
		bool flag2 = (feature & (ExcelServerFeature.GetImageAllowSize | ExcelServerFeature.ExternalData | ExcelServerFeature.Editing | ExcelServerFeature.ScratchPad)) == feature;
		if (!flag || !IsMossEnterpriseEnabled())
		{
			if (flag2)
			{
				return IsWacExtensionEnabled();
			}
			return false;
		}
		return true;
	}

	public void ConfigureServiceHost(ServiceHost serviceHost)
	{
		ULS.SendTraceTag(405537u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.ConfigureServiceHost: About to configure service.");
		try
		{
			SPIisWebServiceApplication.ConfigureServiceHost((ServiceHostBase)serviceHost, (SPServiceAuthenticationMode)0);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(405538u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.ConfigureServiceHost: Service configuration failed with the following exception: {0}.", ex);
			throw;
		}
		ULS.SendTraceTag(405539u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.ConfigureServiceHost: Service configuration succeeded.");
	}

	public T CreateServiceChannel<T>(Uri serverUrl, bool delegateUser)
	{
		string endpointConfigurationName = GetEndpointConfigurationName(serverUrl);
		if (FactoryInfo<T>.Factory == null || endpointConfigurationName != FactoryInfo<T>.EndpointConfigurationName)
		{
			using (new ExcelServerLock(FactoryInfo<T>.Lock))
			{
				if (FactoryInfo<T>.Factory == null || endpointConfigurationName != FactoryInfo<T>.EndpointConfigurationName)
				{
					FactoryInfo<T>.Factory = CreateServiceChannelFactory<T>(endpointConfigurationName);
					FactoryInfo<T>.EndpointConfigurationName = endpointConfigurationName;
				}
			}
		}
		ChannelFactory<T> factory = FactoryInfo<T>.Factory;
		EndpointAddress endpointAddress = GetEndpointAddress(serverUrl);
		ULS.SendTraceTag(405568u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.CreateServiceChannel<{0}>: About to create service channel in Claims mode.", typeof(T).Name);
		try
		{
			T result = SPChannelFactoryOperations.CreateChannelActingAsLoggedOnUser<T>(factory, endpointAddress);
			ULS.SendTraceTag(405569u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.CreateServiceChannel<{0}>: Service channel created.", typeof(T).Name);
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(405570u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.CreateServiceChannel<{0}>: Failed with the following exception: {1}.", typeof(T).Name, ex);
			throw;
		}
	}

	public IDisposable CreateNonUserServiceContextScope()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
		return (IDisposable)new SPServiceContextScope(context);
	}

	public void EnsureClientConfigurationLoaded()
	{
		_ = ClientConfiguration;
		ULS.SendTraceTag(405572u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.EnsureClientConfigurationLoaded called.");
	}

	public bool TryGetSubscriberIdFromDocumentUrl(string documentUrl, out string subscriberId)
	{
		_ = RequestSiteId;
		subscriberId = RequestSiteId.ToString();
		return true;
	}

	public bool IsClaimsIdentity(IIdentity identity)
	{
		return identity is IClaimsIdentity;
	}

	public bool IsClaimsIdentityEqual(IIdentity identity1, IIdentity identity2)
	{
		IClaimsIdentity val = (IClaimsIdentity)((identity1 is IClaimsIdentity) ? identity1 : null);
		IClaimsIdentity val2 = (IClaimsIdentity)((identity2 is IClaimsIdentity) ? identity2 : null);
		if (val == null || val2 == null)
		{
			return false;
		}
		return SPClaimExtensionMethods.NameEquals(val, (object)val2);
	}

	public IHostExecutionContext CaptureExecutionContext()
	{
		return MossHostExecutionContext.Capture();
	}

	public ITrustedLocation GetTrustedLocation(Uri uri)
	{
		return TrustedLocation.GetTrustedLocation(uri);
	}

	protected virtual EndpointAddress GetEndpointAddress(Uri serverUrl)
	{
		EndpointAddress endpointAddress = new EndpointAddress(serverUrl);
		ULS.SendTraceTag(405574u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.GetEndpointAddress: Server endpoint Uri: {0}.", endpointAddress.Uri);
		return endpointAddress;
	}

	protected virtual string GetEndpointConfigurationName(Uri serverUrl)
	{
		if (!(serverUrl.Scheme == Uri.UriSchemeHttps))
		{
			return "http";
		}
		return "https";
	}

	protected virtual ChannelFactory<T> CreateServiceChannelFactory<T>(string endpointConfigurationName)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(405575u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.CreateServiceChannelFactory<{0}>: About to create factory.", typeof(T).Name);
		ChannelFactory<T> channelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, ClientConfigurationInternal, null);
		SPServiceAuthenticationMode val = (SPServiceAuthenticationMode)0;
		SPChannelFactoryOperations.ConfigureCredentials<T>(channelFactory, val);
		ULS.SendTraceTag(405576u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.CreateServiceChannelFactory<{0}>: Created factory: ConfigurationName = {1}; Authentication mode = {2}.", typeof(T).Name, endpointConfigurationName, val);
		return channelFactory;
	}

	private bool IsWacExtensionEnabled()
	{
		bool flag = false;
		foreach (IHostExtension extension in m_extensionList)
		{
			flag |= extension.IsEditingEnabled();
		}
		return flag;
	}

	private static bool IsMossEnterpriseEnabled()
	{
		return SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerPremiumTrial, SetupLicensingConstants.Acid.OfficeServerPremium);
	}

	private static SystemTime SPSystemTimeToSystemTime(SPSystemTime systemTime)
	{
		return new SystemTime(((SPSystemTime)(ref systemTime)).Year, ((SPSystemTime)(ref systemTime)).Month, ((SPSystemTime)(ref systemTime)).DayOfWeek, ((SPSystemTime)(ref systemTime)).Day, ((SPSystemTime)(ref systemTime)).Hour, ((SPSystemTime)(ref systemTime)).Minute, ((SPSystemTime)(ref systemTime)).Second, ((SPSystemTime)(ref systemTime)).Milliseconds);
	}

	private static TimeZoneInformation SPTimeZoneInformationToTimeZoneInformation(SPTimeZoneInformation timeZoneInformation)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return new TimeZoneInformation(((SPTimeZoneInformation)(ref timeZoneInformation)).Bias, SPSystemTimeToSystemTime(((SPTimeZoneInformation)(ref timeZoneInformation)).StandardDate), ((SPTimeZoneInformation)(ref timeZoneInformation)).StandardBias, SPSystemTimeToSystemTime(((SPTimeZoneInformation)(ref timeZoneInformation)).DaylightDate), ((SPTimeZoneInformation)(ref timeZoneInformation)).DaylightBias);
	}

	internal static SafeSPContext GetContextSite()
	{
		SPContext current = SPContext.Current;
		if (current != null)
		{
			return new SafeSPContext(current);
		}
		return null;
	}
}
