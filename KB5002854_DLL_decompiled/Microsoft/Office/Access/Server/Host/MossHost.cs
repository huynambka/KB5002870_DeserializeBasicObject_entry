using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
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
using Microsoft.Office.Access.Server.Extensions;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.WebControls;
using Microsoft.Win32;

namespace Microsoft.Office.Access.Server.Host;

internal class MossHost : IExcelServerHost, IExcelServerProxyHost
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
				ULS.SendTraceTag(5276864u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostExecutionContext.Capture: SPServiceContext was null.");
				return null;
			}
			ULS.SendTraceTag(5276865u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostExecutionContext.Capture: SPServiceContext was not null.");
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
				ULS.SendTraceTag(5276866u, UlsInformation.CalculationServer, ULSTraceLevel.High, "MossHostExecutionContext.Inherit: Got an OOM when trying inherit host context.");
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
		internal const string QueryStringAllowTyping = "allowtyping";

		internal const string QueryStringId = "id";

		internal const string QueryStringEdit = "edit";

		internal const string QueryStringNew = "new";

		internal const string QueryStringRange = "range";

		internal const string QueryStringSaveLocation = "SaveLocation";

		internal const string ClientConfigPath = "WebClients\\ExcelServer";

		internal const string InsecureEndpointRelativeAddress = "";

		internal const string SecureEndpointRelativeAddress = "";

		internal const string PublishInsecureEndpointName = "http";

		internal const string PublishSecureEndpointName = "https";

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

	private static readonly Dictionary<string, string> s_responseHeaders = new Dictionary<string, string> { { "X-FRAME-OPTIONS", "SAMEORIGIN" } };

	private static readonly Guid ExcelServerDeactivateProgrammabilityFeatureId = new Guid("7C939EA0-196E-4759-AD06-8BC2A64ED4E5");

	private static IExcelServerFileLockerHost s_fileLocker = new MossHostFileLocker();

	private GetConfigurationCallback m_getConfigurationProvider;

	private string[] m_extensionsToLoad = new string[1] { "HostExtensionWac" };

	private List<IHostExtension> m_extensionList = new List<IHostExtension>();

	public virtual ExcelServerSettingsContainer Settings => AccessServicesHost.AdsSettings.EcsSettings;

	public virtual EcsInstanceInformation[] EcsList => AccessServicesHost.CurrentHost.EcsList;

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

	public virtual string HostBinaryPath => string.Empty;

	public virtual string MuiPath
	{
		get
		{
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				string text = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0", "MUIPath", null) as string;
				if (string.IsNullOrEmpty(text))
				{
					throw new InvalidOperationException("The Office Server registry key (HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0\\MUIPath) is missing.");
				}
				if (!Directory.Exists(text))
				{
					throw new InvalidOperationException("The Office Server MUI path ('" + text + "') is missing.");
				}
				if (!text.EndsWith("\\", ignoreCase: false, CultureInfo.InvariantCulture))
				{
					text += "\\";
				}
				return text;
			}
		}
	}

	public string XlsConverterSandboxLocation
	{
		get
		{
			throw new InvalidOperationException("XLS is not supported in MOSS, converter path should never be requested");
		}
	}

	public string XlsConverterProcessName
	{
		get
		{
			throw new InvalidOperationException("XLS is not supported in MOSS, converter process name should never be requested");
		}
	}

	public string XlsSandboxConversionRootDir
	{
		get
		{
			throw new InvalidOperationException("XLS is not supported in MOSS, converter root dir should never be requested");
		}
	}

	public bool AllowFeedback => false;

	public string SavedWorkbookOpenForEditMethod => "nw";

	public bool UseParentHelpFunction => true;

	public string CacheDirectory => null;

	public string BuildVersion => string.Empty;

	public GetConfigurationCallback ClientConfigurationProvider
	{
		set
		{
			m_getConfigurationProvider = value;
		}
	}

	public ISimplePerfCounterAdapter PerfCounterAdapter => new ExcelServerPerfCounterAdapterMoss();

	public static bool HasConfigurationFile => AccessServerWebServiceApplicationProxy.OnlyClientConfiguration != null;

	protected virtual Configuration ClientConfiguration => AccessServerWebServiceApplicationProxy.ClientConfiguration;

	protected virtual string ClientConfigurationPath => AccessServerWebServiceApplicationProxy.ClientConfigurationPath;

	protected List<IHostExtension> HostExtensions => m_extensionList;

	private Configuration ClientConfigurationInternal
	{
		get
		{
			if (m_getConfigurationProvider != null)
			{
				return m_getConfigurationProvider(ClientConfigurationPath);
			}
			return ClientConfiguration;
		}
	}

	private static SPWeb CurrentWeb
	{
		get
		{
			bool flag = HttpContext.Current != null;
			ULS.SendTraceTag(5276758u, UlsInformation.Wfe, ULSTraceLevel.High, "HttpContext.Current != null is '{0}'.  MossHost.CurrentWeb: Always expecting an HttpContext, otherwise can't determine the web. This may happen a few times following an iisreset due to our preload provider.", flag.ToString());
			return SPControl.GetContextWeb(HttpContext.Current);
		}
	}

	private static SPUser CurrentUser => CurrentWeb.CurrentUser;

	public bool BrowserCeipEnabled()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		if (SPContext.Current.Web.UIVersion < 4)
		{
			return false;
		}
		bool result = false;
		try
		{
			SPFarm local = SPFarm.Local;
			SPDiagnosticsService local2 = SPDiagnosticsService.Local;
			if (local2.CEIPEnabled && ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPWebService>().BrowserCEIPEnabled)
			{
				SPSite site = SPContext.Current.Site;
				SPWebApplication webApplication = site.WebApplication;
				if ((SPPersistedObject)(object)webApplication != (SPPersistedObject)null)
				{
					result = webApplication.BrowserCEIPEnabled;
					if (result)
					{
						SPSiteSubscription siteSubscription = site.SiteSubscription;
						if (siteSubscription != null)
						{
							SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
							try
							{
								bool.TryParse(((StringDictionary)(object)site.RootWeb.Properties)["BrowserCEIPEnabled"], out result);
							}
							finally
							{
								((IDisposable)val)?.Dispose();
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is UnauthorizedAccessException)
			{
				ULS.SendTraceTag(5276759u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "MossHost.BrowserCeipEnabled: Access to RootWeb denied");
			}
			result = false;
		}
		return result;
	}

	public virtual AccessModel DetermineAccessModel()
	{
		return AccessModel.Claims;
	}

	public virtual bool IsLocalInstanceOnline()
	{
		return AccessServicesHost.CurrentHost.IsLocalInstanceOnline();
	}

	public virtual string GetLocalEcsServerId()
	{
		return AccessServerWebServiceApplication.GetLocalAdsServerId();
	}

	public virtual bool ApplicationExists(string applicationName)
	{
		return (SPPersistedObject)(object)AccessServerWebService.Local.GetWebApplicationByName(applicationName) != (SPPersistedObject)null;
	}

	public virtual string GetApplicationName()
	{
		return ((SPPersistedObject)AccessServerWebServiceApplication.Local).Name;
	}

	public virtual SortedList<string, int> GetInstalledUICultures()
	{
		SortedList<string, int> sortedList = new SortedList<string, int>(StringComparer.InvariantCultureIgnoreCase);
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			ULS.SendTraceTag(5276761u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.GetInstalledUICultures: Retrieving the list of currently installed UI cultures.");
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
			ULS.SendTraceTag(5276764u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.GetInstalledUICultures: Security exception, probably import on a cold server");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(5276765u, UlsInformation.CalculationServer, ex2, "MossHost.GetInstalledUICultures: Unexpected exception");
			throw;
		}
		ULS.SendTraceTag(5276766u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.GetInstalledUICultures: Retrieved the following installed UI cultures: {0}", stringBuilder.ToString());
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
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		SPContext current = SPContext.Current;
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		int num;
		SPTimeZoneInformation timeZoneInformation;
		try
		{
			SPSecurity.CatchAccessDeniedException = false;
			SPRegionalSettings regionalSettings = current.RegionalSettings;
			num = (int)regionalSettings.LocaleId;
			timeZoneInformation = regionalSettings.TimeZone.Information;
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(5276768u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.GetCurrentRegionalSettings: UnauthorizedAccessException because the current user does not have access to the path (probably the root site). Falling back to the thread cultures UI={0}, Data={1}", currentUICulture.Name, Thread.CurrentThread.CurrentCulture.Name);
			num = Thread.CurrentThread.CurrentCulture.LCID;
			timeZoneInformation = default(SPTimeZoneInformation);
		}
		catch (SecurityException)
		{
			ULS.SendTraceTag(5276769u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.GetCurrentRegionalSettings: Security exception, probably import on a cold server. Falling back to the thread cultures UI={0}, Data={1}", currentUICulture.Name, Thread.CurrentThread.CurrentCulture.Name);
			num = Thread.CurrentThread.CurrentCulture.LCID;
			timeZoneInformation = default(SPTimeZoneInformation);
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
		}
		if (!ExcelServerRegionalSettings.TryGetCultureInfo(num, out var cultureInfo))
		{
			ULS.SendTraceTag(5276770u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "MossHost.GetCurrentRegionalSettings: The data culture ID ({0}) is not a valid .NET culture.", num);
			throw new InvalidOperationException();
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
				ULS.SendTraceTag(5276800u, UlsInformation.CalculationServer, ULSTraceLevel.High, "MossHost.GetCurrentUserToken: The UserTokenTtl is set to {0} minutes which is too low for scenarios that require using the cached token for background operations (autosave, lock manipulation); please consider increasing the token TTL value in your enviroment.", timeSpan.TotalMinutes);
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

	public virtual Uri FixupWorkbookUri(string originalUri)
	{
		Uri uri = null;
		try
		{
			uri = new Uri(originalUri);
			return new Uri(uri.GetLeftPart(UriPartial.Query));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5276801u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.FixupWorkbookUri: Failed with the following exception. OriginalUri={0} Exception={1}", originalUri, ex);
			throw;
		}
	}

	public virtual string GetRequestZone(HttpContext httpContext)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		if (httpContext != null)
		{
			SPContext context = SPContext.GetContext(httpContext);
			if (context != null)
			{
				text = ((object)context.Site.Zone).ToString();
				ULS.SendTraceTag(5276804u, UlsInformation.Wfe, ULSTraceLevel.VerboseEx, "MossHost.GetRequestZone: zone = {0}", text);
			}
		}
		return text;
	}

	public virtual void AddZoneClaimToUserIdentity(IIdentity identity, string zone)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		MossHostHelperMethods.AddZoneClaimToUserIdentity((IClaimsIdentity)identity, zone);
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

	public virtual bool ApiSiteContextExists()
	{
		bool result = false;
		try
		{
			if (HttpContext.Current != null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				result = contextWeb != null;
			}
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(5276805u, UlsInformation.Api, ULSTraceLevel.Medium, "MossHost.ApiSiteContextExists: Site context is missing.");
		}
		return result;
	}

	public virtual void ApiDisposeHost()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb != null)
		{
			if (contextWeb.Site != null)
			{
				contextWeb.Site.Close();
			}
			contextWeb.Close();
		}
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
		ULS.SendTraceTag(5276806u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.ConfigureServiceHost: About to configure service.");
		try
		{
			SPIisWebServiceApplication.ConfigureServiceHost((ServiceHostBase)serviceHost, (SPServiceAuthenticationMode)0);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5276807u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.ConfigureServiceHost: Service configuration failed with the following exception: {0}.", ex);
			throw;
		}
		ULS.SendTraceTag(5276808u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.ConfigureServiceHost: Service configuration succeeded.");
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
		ULS.SendTraceTag(5276809u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.CreateServiceChannel<{0}>: About to create service channel in Claims mode.", typeof(T).Name);
		try
		{
			T result = SPChannelFactoryOperations.CreateChannelActingAsLoggedOnUser<T>(factory, endpointAddress);
			ULS.SendTraceTag(5276810u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.CreateServiceChannel<{0}>: Service channel created.", typeof(T).Name);
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5276811u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.CreateServiceChannel<{0}>: Failed with the following exception: {1}.", typeof(T).Name, ex);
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
		if (m_getConfigurationProvider == null)
		{
			_ = ClientConfiguration;
			ULS.SendTraceTag(5276813u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.EnsureClientConfigurationLoaded called.");
		}
	}

	public string RebaseUriToZone(HttpContext context, string uri)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SPContext context2 = SPContext.GetContext(context);
		return MossHostHelperMethods.RebaseUriToZone(new Uri(uri), context2.Site.Zone).ToString();
	}

	public bool TryGetSubscriberIdFromDocumentUrl(string documentUrl, out string subscriberId)
	{
		_ = RequestSiteId;
		subscriberId = RequestSiteId.ToString();
		return true;
	}

	public WindowsIdentity TryGetWindowsIdentity(IIdentity userIdentity)
	{
		ExceptionHelper.VerifyArgumentNonNull(userIdentity, "userIdentity");
		WindowsIdentity wi = userIdentity as WindowsIdentity;
		if (wi != null)
		{
			ULS.SendTraceTag(5276815u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.TryGetWindowsIdentity: Current identity is WindowsIdentity.");
			wi = HelperMethods.CloneWindowsIdentity(wi);
		}
		else
		{
			IClaimsIdentity val = (IClaimsIdentity)((userIdentity is IClaimsIdentity) ? userIdentity : null);
			if (val == null)
			{
				ULS.SendTraceTag(5276816u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Cannot get WindowsIdentity: identity is not a Windows or a Claims identity.");
			}
			else
			{
				ULS.SendTraceTag(5276817u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.TryGetWindowsIdentity: Current identity is ClaimsIdentity. We need to get a WindowsIdentity.");
				MossHostHelperMethods.MethodToRun action = delegate
				{
					if (SPSecurityContext.IsWindowsIdentityAvailable)
					{
						try
						{
							wi = SPSecurityContext.GetWindowsIdentity();
							return;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(5276819u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.TryGetWindowsIdentity: Failed to get WindowsIdentity from IClaimsIdentity. SPSecurityContext.GetWindowsIdentity() threw exception: {0}", ex);
							return;
						}
					}
					ULS.SendTraceTag(5276820u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.TryGetWindowsIdentity: Cannot get WindowsIdentity: identity is a Claims identity, but does not have a Windows token.");
				};
				MossHostHelperMethods.WithEnsureClaimsIdentitySetOnThread(val, action);
			}
		}
		return wi;
	}

	public bool IsWindowsIdentityAvailable(IIdentity userIdentity)
	{
		bool result = false;
		if (userIdentity is WindowsIdentity)
		{
			result = true;
		}
		else
		{
			IClaimsIdentity val = (IClaimsIdentity)((userIdentity is IClaimsIdentity) ? userIdentity : null);
			if (val != null)
			{
				MossHostHelperMethods.WithEnsureClaimsIdentitySetOnThread(val, delegate
				{
					result = SPSecurityContext.IsWindowsIdentityAvailable;
				});
			}
		}
		return result;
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

	public string FixUpHelpToken(string helpToken)
	{
		return null;
	}

	public T GetSettingValue<T>(string settingName, T defaultValue)
	{
		return defaultValue;
	}

	protected virtual EndpointAddress GetEndpointAddress(Uri serverUrl)
	{
		EndpointAddress endpointAddress = new EndpointAddress(serverUrl);
		ULS.SendTraceTag(5276822u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.GetEndpointAddress: Server endpoint Uri: {0}.", endpointAddress.Uri);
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
		ULS.SendTraceTag(5276823u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.CreateServiceChannelFactory<{0}>: About to create factory.", typeof(T).Name);
		ChannelFactory<T> channelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, ClientConfigurationInternal, null);
		SPServiceAuthenticationMode val = (SPServiceAuthenticationMode)0;
		SPChannelFactoryOperations.ConfigureCredentials<T>(channelFactory, val);
		ULS.SendTraceTag(5276824u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.CreateServiceChannelFactory<{0}>: Created factory: ConfigurationName = {1}; Authentication mode = {2}.", typeof(T).Name, endpointConfigurationName, val);
		return channelFactory;
	}

	private void LoadHostExtensions()
	{
		m_extensionList.Clear();
		string[] extensionsToLoad = m_extensionsToLoad;
		foreach (string text in extensionsToLoad)
		{
			if (TryCreateHostExtension(text, out var extension))
			{
				ULS.SendTraceTag(5276825u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.LoadHostExtensions: Successfully created host extension {0}", text);
				m_extensionList.Add(extension);
			}
			else
			{
				ULS.SendTraceTag(5276826u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.LoadHostExtensions: Failed to create host extension {0}", text);
			}
		}
		string text2;
		try
		{
			text2 = ConfigurationManager.AppSettings.Get("CustomExtension");
		}
		catch (ConfigurationErrorsException ex)
		{
			ULS.SendTraceTag(5276827u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelServerHost.CreateHost: Couldn't access appSettings. exception: {0}", ex);
			throw;
		}
		if (!string.IsNullOrEmpty(text2))
		{
			if (TryCreateHostExtensionFromFullyQualified(text2, out var extension2))
			{
				m_extensionList.Add(extension2);
				return;
			}
			ULS.ShipAssertTag(5276828u, UlsInformation.CalculationServer, false, "MossHost.LoadHostExtensions: Failed to create custom host extension {0}", text2);
		}
	}

	private static bool TryCreateHostExtension(string className, out IHostExtension extension)
	{
		string text = "Microsoft.Office.Excel.Server." + className;
		string text2 = text + "." + className;
		ULS.SendTraceTag(5276829u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHost.TryCreateHostExtension: Attempting to create host extension {0}", text2);
		try
		{
			AssemblyName assemblyName = new AssemblyName(Assembly.GetExecutingAssembly().FullName);
			assemblyName.Name = text;
			Assembly assembly = Assembly.Load(assemblyName);
			extension = assembly.CreateInstance(text2) as IHostExtension;
			return extension != null;
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(5276831u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.TryCreateHostExtension: Host extension {0} not present", text2);
			extension = null;
			return false;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(5276832u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "MossHost.TryCreateHostExtension: Failed to create extension {0}. {1}", text2, ex2);
			throw;
		}
	}

	private static bool TryCreateHostExtensionFromFullyQualified(string fullyQualifiedAssemblyName, out IHostExtension extension)
	{
		try
		{
			Type type = Type.GetType(fullyQualifiedAssemblyName);
			ConstructorInfo constructorInfo = null;
			if (type != null)
			{
				constructorInfo = type.GetConstructor(new Type[0]);
			}
			else
			{
				ULS.SendTraceTag(5276833u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.TryCreateHostExtensionFromFullyQualified: Could not load type {0}", fullyQualifiedAssemblyName);
			}
			if (constructorInfo != null)
			{
				extension = constructorInfo.Invoke(new object[0]) as IHostExtension;
			}
			else
			{
				ULS.SendTraceTag(5276834u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.TryCreateHostExtensionFromFullyQualified: Type {0} doesn't have a constructor that takes 0 arguments and cannot be loaded.", fullyQualifiedAssemblyName);
				extension = null;
			}
		}
		catch (TypeLoadException)
		{
			ULS.SendTraceTag(5276835u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHost.TryCreateHostExtensionFromFullyQualified: Could not load type: {0}", fullyQualifiedAssemblyName);
			throw;
		}
		return extension != null;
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

	private static bool IsFeatureEnabledInSite(SPSite site, Guid featureId)
	{
		return site.Features[featureId] != null;
	}
}
