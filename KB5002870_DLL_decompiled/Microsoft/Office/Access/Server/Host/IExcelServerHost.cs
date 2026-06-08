using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.ServiceModel;
using System.Web;

namespace Microsoft.Office.Access.Server.Host;

internal interface IExcelServerHost
{
	ExcelServerSettingsContainer Settings { get; }

	EcsInstanceInformation[] EcsList { get; }

	bool UseHttpsForWebServices { get; }

	bool ManagedServicesOnly { get; }

	string CurrentUserName { get; }

	string UserFriendlyDisplayName { get; }

	string CurrentUserSid { get; }

	Guid RequestSiteId { get; }

	bool IsWindowsAuthenticationMode { get; }

	bool IsProductEnabled { get; }

	string HostBinaryPath { get; }

	string MuiPath { get; }

	string XlsConverterSandboxLocation { get; }

	string XlsConverterProcessName { get; }

	string XlsSandboxConversionRootDir { get; }

	string CacheDirectory { get; }

	string BuildVersion { get; }

	ISimplePerfCounterAdapter PerfCounterAdapter { get; }

	AccessModel DetermineAccessModel();

	bool IsLocalInstanceOnline();

	string GetLocalEcsServerId();

	bool ApplicationExists(string applicationName);

	string GetApplicationName();

	SortedList<string, int> GetInstalledUICultures();

	void RunWithElevatedPrivileges(CodeToRunElevated codeToRunElevated);

	ExcelServerRegionalSettings GetCurrentRegionalSettings();

	object GetUserToken(byte[] userToken);

	void GetCurrentUserToken(out byte[] userToken, out int userTokenTtl);

	IExcelServerFileLockerHost GetFileLockerInstance();

	IExcelServerFileLoaderHost CreateFileLoader();

	Uri FixupWorkbookUri(string originalUri);

	Uri CanonicalizeWorkbookUri(Uri originalUri);

	string StringRepresentationOfUrlToSendDown(Uri uri);

	bool ApiSiteContextExists();

	void ApiDisposeHost();

	bool IsFeatureEnabled(ExcelServerFeature feature);

	void ConfigureServiceHost(ServiceHost serviceHost);

	bool TryGetSubscriberIdFromDocumentUrl(string documentUrl, out string subscriberId);

	WindowsIdentity TryGetWindowsIdentity(IIdentity userIdentity);

	bool IsWindowsIdentityAvailable(IIdentity userIdentity);

	bool IsClaimsIdentity(IIdentity identity);

	bool IsClaimsIdentityEqual(IIdentity identity1, IIdentity identity2);

	IHostExecutionContext CaptureExecutionContext();

	string FixUpHelpToken(string helpToken);

	T GetSettingValue<T>(string settingName, T defaultValue);

	string GetRequestZone(HttpContext httpContext);

	void AddZoneClaimToUserIdentity(IIdentity identity, string zone);
}
