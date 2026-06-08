using System.Configuration;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class VersionedAppDeobfuscatorFactory : IVersionedAppDeobfuscatorFactory
{
	public ICallstackDeobfuscator Build(string version, ObfuscatedResourcesAppSubfolder appSubfolder)
	{
		DeobfuscatorResourcesLoader deobfuscatorResourcesLoader = (string.IsNullOrEmpty(ConfigurationManager.AppSettings["IsAutopilot"]) ? new DeobfuscatorResourcesLoaderOnDatacenter() : ((!StaticContentServiceLayoutIsExpected()) ? ((DeobfuscatorResourcesLoader)new DeobfuscatorResourcesLoaderOnLocal()) : ((DeobfuscatorResourcesLoader)new DeobfuscatorResourcesLoaderOnAutopilot())));
		return new VersionedAppDeobfuscator(version, appSubfolder, deobfuscatorResourcesLoader, deobfuscatorResourcesLoader);
	}

	private static bool StaticContentServiceLayoutIsExpected()
	{
		return Config.GetClusterSpecificValueWithFallback("StaticContentServiceShouldRun", defaultValue: false);
	}
}
