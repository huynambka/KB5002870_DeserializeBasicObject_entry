using System;
using System.Configuration;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Access.Services.Administration;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.MossHost;

internal sealed class AccessServicesHost : IAccessServicesHostInstance
{
	private class QueueUserWorkItemState
	{
		public SPServiceContext ServiceContext { get; private set; }

		public WaitCallback Callback { get; private set; }

		public object State { get; private set; }

		public QueueUserWorkItemState(SPServiceContext serviceContext, WaitCallback callback, object state)
		{
			ServiceContext = serviceContext;
			Callback = callback;
			State = state;
		}
	}

	internal static class Constants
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

		internal const string ClientConfigPath = "WebClients\\AccessServices";
	}

	private const int ReaderQuotaMaximumSize = int.MaxValue;

	private static object s_lock = new object();

	private static ServerSettings s_settings;

	private AccessServicesWebServiceApplication m_accessServicesWebServiceApplication;

	public static IExcelServerHost Host => ExcelServerHost.Host;

	public static IExcelServerProxyHost ProxyHost => Host as IExcelServerProxyHost;

	public static AccessServicesHost CurrentHost => AccessServicesWebServiceApplication.Local.AccessServicesHost;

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

	public IExcelServerSettingsContainer Settings => AdsSettings.EcsSettings;

	public static EcsInstanceInformation[] EcsList => AccessServicesWebServiceApplication.Local.EcsList;

	public bool ManagedServicesOnly => true;

	public bool IsProductEnabled => Host.IsProductEnabled;

	public bool UseHttpsForWebServices => m_accessServicesWebServiceApplication.UseHttpsForWebServices;

	internal static Configuration ClientConfiguration => AccessServicesWebServiceApplicationProxy.ClientConfiguration;

	internal static string ClientConfigurationPath => AccessServicesWebServiceApplicationProxy.ClientConfigurationPath;

	public AccessServicesHost(AccessServicesWebServiceApplication accessServicesWebServiceApplication)
	{
		m_accessServicesWebServiceApplication = accessServicesWebServiceApplication;
	}

	public static void ConfigureServiceHost(ServiceHost serviceHost)
	{
		Host.ConfigureServiceHost(serviceHost);
	}

	public bool IsLocalInstanceOnline()
	{
		return AccessServicesWebServiceInstance.IsLocalInstanceOnline;
	}

	public static string GetLocalEcsServerId()
	{
		return AccessServicesWebServiceApplication.GetLocalAdsServerId();
	}

	public bool ApplicationExists(string sspName)
	{
		return (SPPersistedObject)(object)AccessServicesWebService.Local.GetWebApplicationByName(sspName) != (SPPersistedObject)null;
	}

	public string GetApplicationName()
	{
		return ((SPPersistedObject)m_accessServicesWebServiceApplication).Name;
	}

	public ExcelServerRegionalSettings GetCurrentRegionalSettings()
	{
		return Host.GetCurrentRegionalSettings();
	}

	public IServiceConfiguration GetServiceConfiguration()
	{
		return m_accessServicesWebServiceApplication;
	}

	public IDatabaseServer GetServerConfiguration(Guid refId)
	{
		return m_accessServicesWebServiceApplication.DatabaseServerGroups.GetDatabaseServer(refId);
	}

	public bool QueueUserWorkItem(WaitCallback callback, object state)
	{
		QueueUserWorkItemState state2 = new QueueUserWorkItemState(SPServiceContext.Current, callback, state);
		return ThreadPool.QueueUserWorkItem(QueueUserWorkItemThreadProc, state2);
	}

	private void QueueUserWorkItemThreadProc(object state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		QueueUserWorkItemState queueUserWorkItemState = (QueueUserWorkItemState)state;
		SPServiceContextScope val = new SPServiceContextScope(queueUserWorkItemState.ServiceContext);
		try
		{
			queueUserWorkItemState.Callback(queueUserWorkItemState.State);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static EndpointAddress GetEndpointAddress(Uri serverUrl)
	{
		EndpointAddress endpointAddress = new EndpointAddress(serverUrl);
		ULS.SendTraceTag(405509u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "AccessServicesHost.GetEndpointAddress: Server endpoint Uri: {0}.", endpointAddress.Uri);
		return endpointAddress;
	}

	internal static string GetEndpointConfigurationName(Uri serverUrl)
	{
		if (!(serverUrl.Scheme == Uri.UriSchemeHttps))
		{
			return "http";
		}
		return "https";
	}
}
