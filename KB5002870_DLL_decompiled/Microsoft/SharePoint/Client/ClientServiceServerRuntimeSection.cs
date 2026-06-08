using System.Configuration;
using System.Web.Configuration;

namespace Microsoft.SharePoint.Client;

internal class ClientServiceServerRuntimeSection : ConfigurationSection
{
	internal const string ConfigNodePath = "microsoft.sharepoint.client/serverRuntime";

	[ConfigurationProperty("hostTypes")]
	internal ClientServiceHostElementCollection HostTypes => (ClientServiceHostElementCollection)base["hostTypes"];

	[ConfigurationProperty("proxyAssemblies")]
	internal AssemblyCollection ProxyAssemblies => (AssemblyCollection)base["proxyAssemblies"];
}
