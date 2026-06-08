using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.ServiceModel;
using System.Web;

namespace Microsoft.Office.Access.Services.Host;

internal interface IExcelServerHost
{
	EcsInstanceInformation[] EcsList { get; }

	bool UseHttpsForWebServices { get; }

	bool ManagedServicesOnly { get; }

	string CurrentUserName { get; }

	string UserFriendlyDisplayName { get; }

	string CurrentUserSid { get; }

	Guid RequestSiteId { get; }

	bool HasRequestSiteId { get; }

	bool IsWindowsAuthenticationMode { get; }

	bool IsProductEnabled { get; }

	string CacheDirectory { get; }

	string BuildVersion { get; }

	ISimplePerfCounterAdapter PerfCounterAdapter { get; }

	string GetLocalEcsServerId();

	SortedList<string, int> GetInstalledUICultures();

	void RunWithElevatedPrivileges(CodeToRunElevated codeToRunElevated);

	ExcelServerRegionalSettings GetCurrentRegionalSettings();

	object GetUserToken(byte[] userToken);

	void GetCurrentUserToken(out byte[] userToken, out int userTokenTtl);

	IExcelServerFileLockerHost GetFileLockerInstance();

	IExcelServerFileLoaderHost CreateFileLoader();

	Uri CanonicalizeWorkbookUri(Uri originalUri);

	string StringRepresentationOfUrlToSendDown(Uri uri);

	bool IsFeatureEnabled(ExcelServerFeature feature);

	void ConfigureServiceHost(ServiceHost serviceHost);

	bool TryGetSubscriberIdFromDocumentUrl(string documentUrl, out string subscriberId);

	bool IsClaimsIdentity(IIdentity identity);

	bool IsClaimsIdentityEqual(IIdentity identity1, IIdentity identity2);

	IHostExecutionContext CaptureExecutionContext();

	string GetRequestZone(HttpContext httpContext);
}
