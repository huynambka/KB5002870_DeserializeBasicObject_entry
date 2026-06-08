using System;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint;

internal static class SPEnvironment
{
	private const string Environment_BlackForest = "blackforest";

	private const string Environment_EDog = "edog";

	private const string Environment_Gallatin = "gallatin";

	private const string Environment_O365Test = "o365test";

	private const string Environment_Prod = "prod";

	private const string Environment_ProdBubble = "prodbubble";

	private const string MossRegistryRoot = "SOFTWARE\\Microsoft\\Office Server\\16.0";

	private const string SubstrateEndpointHost_Prod = "substrate.office.com";

	private static readonly Lazy<string> m_graphEndpointHost = new Lazy<string>(GetGraphEndpointHost);

	private static readonly Lazy<string> m_mruEndpointHost = new Lazy<string>(GetMruEndpointHost);

	private static readonly Lazy<bool> m_isMediaServiceSupported = new Lazy<bool>(GetIsMediaServiceSupported);

	private static readonly Lazy<string> m_name = new Lazy<string>(GetName);

	public static string GraphEndpointHost => m_graphEndpointHost.Value;

	public static string SubstrateEndpointHost => "substrate.office.com";

	public static string MRUEndpointHost => m_mruEndpointHost.Value;

	public static bool IsMediaServiceSupported => m_isMediaServiceSupported.Value;

	internal static bool IsSpo => SPFarm.IsSPO;

	internal static bool IsBlackForest => Name == "blackforest";

	private static string Name => m_name.Value;

	private static string GetGraphEndpointHost()
	{
		string result = string.Empty;
		string name = Name;
		switch (name)
		{
		case "blackforest":
			result = "graph.microsoft.de";
			break;
		case "edog":
		case "o365test":
			result = "graph.microsoft-ppe.com";
			break;
		case "gallatin":
			result = "microsoftgraph.chinacloudapi.cn ";
			break;
		case "prod":
		case "prodbubble":
			result = "graph.microsoft.com";
			break;
		default:
			ULS.SendTraceTag(25236041u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to determine Graph endpoint for environment '{0}'", name);
			break;
		}
		return result;
	}

	private static string GetMruEndpointHost()
	{
		string result = string.Empty;
		string name = Name;
		switch (name)
		{
		case "edog":
			result = "https://ocws.edog.officeapps.live.com";
			break;
		case "o365test":
		case "gallatin":
		case "blackforest":
		case "prod":
		case "prodbubble":
		case "DProd":
			result = "https://ocws.officeapps.live.com";
			break;
		default:
			ULS.SendTraceTag(36282379u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to determine MRU endpoint for environment '{0}'", name);
			break;
		}
		return result;
	}

	private static bool GetIsMediaServiceSupported()
	{
		string name = Name;
		if (!string.IsNullOrEmpty(name))
		{
			return name != "gallatin";
		}
		return false;
	}

	private static string GetName()
	{
		string result = string.Empty;
		string text = null;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0\\Directory"))
		{
			if (registryKey != null)
			{
				text = registryKey.GetValue("ConfigurationPath", null) as string;
			}
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			text = text.ToLower();
			string fileName = Path.GetFileName(text);
			if (fileName.StartsWith("client_") && fileName.EndsWith(".config"))
			{
				result = fileName.Substring("client_".Length, fileName.Length - "client_".Length - ".config".Length);
			}
		}
		return result;
	}
}
