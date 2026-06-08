using System.Collections.Generic;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.AppSettingsProviders;

public class UnifiedHeaderAppSettingsProvider : IAppSettingsProvider
{
	private const string O365ShellServiceProxyAllowList = "O365ShellServiceProxyAllowList";

	private const string O365ShellServiceIsEnabled = "O365ShellServiceIsEnabled";

	private const string UseO365ShellServiceAppSettingName = "UseO365ShellService";

	public static bool UseO365ShellService(BaseDocument baseDoc)
	{
		if (ConfigSettingsUtil.ListValueContainsEntry("O365ShellServiceProxyAllowList", baseDoc.FileSource) && Config.GetClusterSpecificValueWithFallback("O365ShellServiceIsEnabled", defaultValue: false))
		{
			return !string.IsNullOrEmpty(baseDoc.HostAuthenticationId);
		}
		return false;
	}

	public Dictionary<string, string> GetAppSettings(BaseDocument baseDoc)
	{
		return new Dictionary<string, string> { 
		{
			"UseO365ShellService",
			UseO365ShellService(baseDoc).ToString().ToLowerInvariant()
		} };
	}
}
