using System.Collections.Generic;
using System.Configuration;
using System.Web.Configuration;

namespace Microsoft.SharePoint.Client;

internal class SimpleClientServiceHost : ClientServiceHost
{
	public override IEnumerable<string> ProxyAssemblyNames
	{
		get
		{
			List<string> list = new List<string>();
			ClientServiceServerRuntimeSection clientServiceServerRuntimeSection = (ClientServiceServerRuntimeSection)ConfigurationManager.GetSection("microsoft.sharepoint.client/serverRuntime");
			if (clientServiceServerRuntimeSection != null && clientServiceServerRuntimeSection.ProxyAssemblies != null)
			{
				foreach (AssemblyInfo proxyAssembly in clientServiceServerRuntimeSection.ProxyAssemblies)
				{
					list.Add(proxyAssembly.Assembly);
				}
			}
			return list;
		}
	}

	public override ClientRequestServiceSettings ClientRequestServiceSettings
	{
		get
		{
			ClientRequestServiceSettings clientRequestServiceSettings = base.ClientRequestServiceSettings;
			clientRequestServiceSettings.ApiMetadataEnabled = true;
			return clientRequestServiceSettings;
		}
	}
}
