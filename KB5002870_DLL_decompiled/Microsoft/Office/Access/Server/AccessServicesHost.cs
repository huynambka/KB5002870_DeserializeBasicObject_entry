using System;
using System.Configuration;
using System.Security.Principal;
using System.ServiceModel;
using System.Web;
using Microsoft.Office.Access.Server.Host;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Server;

internal sealed class AccessServicesHost : Microsoft.Office.Access.Server.Host.MossHost
{
	internal new static class Constants
	{
		internal const int ClientMaxArrayLength = 2097152;

		internal const int ClientMaxReadPoolSize = 1073741824;

		internal const int ClientMaxReceivedMessageSize = 1073741824;

		internal const int ClientMaxBufferPoolSize = 1073741824;

		internal const int ClientMaxStringContentLength = 1073741824;

		internal const int StsMaxReceivedMessageSize = 1073741824;

		internal const int StsMaxBufferPoolSize = 1073741824;

		internal const string InsecureEndpointName = "http";

		internal const string SecureEndpointName = "https";

		internal const string ClientConfigPath = "WebClients\\AccessServer";
	}

	private const int ReaderQuotaMaximumSize = int.MaxValue;

	private static object s_lock = new object();

	private static AccessServicesHost s_host;

	private static ServerSettings s_settings;

	public static AccessServicesHost Host => CurrentHost;

	public static AccessServicesHost CurrentHost
	{
		get
		{
			if (s_host == null)
			{
				lock (s_lock)
				{
					if (s_host == null)
					{
						s_host = new AccessServicesHost();
					}
				}
			}
			return s_host;
		}
	}

	public static ServerSettings AdsSettings
	{
		get
		{
			if (s_settings == null)
			{
				lock (s_lock)
				{
					if (s_settings == null)
					{
						s_settings = new ServerSettings();
					}
				}
			}
			return s_settings;
		}
	}

	public override ExcelServerSettingsContainer Settings => AdsSettings.EcsSettings;

	public override EcsInstanceInformation[] EcsList => AccessServerWebServiceApplication.Local.EcsList;

	public override bool ManagedServicesOnly => true;

	public override bool UseHttpsForWebServices => AccessServerWebServiceApplication.Local.UseHttpsForWebServices;

	internal IExcelServerProxyHost ProxyHost => this;

	protected override Configuration ClientConfiguration => AccessServerWebServiceApplicationProxy.ClientConfiguration;

	protected override string ClientConfigurationPath => AccessServerWebServiceApplicationProxy.ClientConfigurationPath;

	public override AccessModel DetermineAccessModel()
	{
		return base.DetermineAccessModel();
	}

	public override bool IsLocalInstanceOnline()
	{
		return AccessServerWebServiceInstance.IsLocalInstanceOnline;
	}

	public override string GetLocalEcsServerId()
	{
		return AccessServerWebServiceApplication.GetLocalAdsServerId();
	}

	public override bool ApplicationExists(string sspName)
	{
		return (SPPersistedObject)(object)AccessServerWebService.Local.GetWebApplicationByName(sspName) != (SPPersistedObject)null;
	}

	public override string GetApplicationName()
	{
		return ((SPPersistedObject)AccessServerWebServiceApplication.Local).Name;
	}

	public override ExcelServerRegionalSettings GetCurrentRegionalSettings()
	{
		return base.GetCurrentRegionalSettings();
	}

	public override string GetRequestZone(HttpContext httpContext)
	{
		return string.Empty;
	}

	public override void AddZoneClaimToUserIdentity(IIdentity identity, string zone)
	{
	}

	protected override EndpointAddress GetEndpointAddress(Uri serverUrl)
	{
		EndpointAddress endpointAddress = new EndpointAddress(serverUrl);
		ULS.SendTraceTag(1681076335u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "AccessServicesHost.GetEndpointAddress: Server endpoint Uri: {0}.", endpointAddress.Uri);
		return endpointAddress;
	}

	protected override string GetEndpointConfigurationName(Uri serverUrl)
	{
		if (!(serverUrl.Scheme == Uri.UriSchemeHttps))
		{
			return "http";
		}
		return "https";
	}
}
