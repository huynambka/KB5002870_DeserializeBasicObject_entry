using System;
using System.Globalization;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Security;
using Microsoft.Office.Project.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Services;

public static class ServiceWCFUtility
{
	private static RoundRobinServiceLoadBalancer s_loadBalancer = new RoundRobinServiceLoadBalancer();

	public static void WarmUp()
	{
		ULS.SendTraceTag(21288259u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Warming up the load balancer. Server counts are: {0}", s_loadBalancer.ServerCount);
	}

	public static Uri CreateEndpointUri(Guid? serverId, int tcpPort)
	{
		string text = "localhost";
		if (serverId.HasValue)
		{
			SPServer val = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)[serverId.Value];
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				throw new ArgumentException("The specified serverId is not valid", "serverId");
			}
			text = val.Address;
		}
		return new Uri(string.Format(CultureInfo.InvariantCulture, "net.tcp://{0}:{1}", new object[2] { text, tcpPort }));
	}

	public static ChannelFactory<TServiceInterface> CreateChannelFactoryForServiceCalls<TServiceInterface>(string serviceLoggingName, Binding binding, params IEndpointBehavior[] endpointBehaviors)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Client channel factory creation for " + serviceLoggingName + " Service", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ChannelFactory<TServiceInterface> factory = new ChannelFactory<TServiceInterface>(binding);
			ULS.SendTraceTag(35401736u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Created Channel factory for " + serviceLoggingName);
			factory.Credentials.Windows.AllowedImpersonationLevel = TokenImpersonationLevel.Impersonation;
			foreach (IEndpointBehavior item in endpointBehaviors)
			{
				factory.Endpoint.Behaviors.Add(item);
			}
			ULS.SendTraceTag(35401737u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Opening factory for " + serviceLoggingName);
			factory.Open();
			ULS.SendTraceTag(35401738u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Opened factory for " + serviceLoggingName);
			EventHandler value = delegate
			{
				if (factory != null)
				{
					factory.Close();
					factory = null;
				}
			};
			AppDomain.CurrentDomain.DomainUnload += value;
			AppDomain.CurrentDomain.ProcessExit += value;
			return factory;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static TServiceInterface GetClientChannelForService<TServiceInterface>(string serviceLoggingName, IChannelFactory<TServiceInterface> channelFactory, EndpointIdentity serviceEndpointIdentity, int tcpPort, Guid? requestedServerId) where TServiceInterface : class
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Connecting to " + serviceLoggingName + " service", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			bool flag = !requestedServerId.HasValue;
			if (flag)
			{
				ULS.SendTraceTag(35401739u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Requested Server already exists: " + requestedServerId);
			}
			int num = (flag ? Math.Min(s_loadBalancer.ServerCount, 15) : 3);
			while (true)
			{
				ULS.SendTraceTag(35401740u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Remaining attempts to connect: " + num);
				num--;
				Guid guid = (flag ? s_loadBalancer.GetNextOnlineServerId() : requestedServerId.Value);
				ULS.SendTraceTag(35401741u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Will attempt to connect to server " + guid);
				IClientChannel client = null;
				Uri serviceUri = CreateEndpointUri(guid, tcpPort);
				ULS.SendTraceTag(35401742u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Service URI to connect to: " + serviceUri);
				try
				{
					client = channelFactory.CreateChannel(new EndpointAddress(serviceUri, serviceEndpointIdentity)) as IClientChannel;
					client.Faulted += delegate
					{
						client.Abort();
					};
					ULS.SendTraceTag(35401743u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Created channel to connect to: " + serviceUri);
					SecurityContext.RunAsProcess(delegate
					{
						ULS.SendTraceTag(35401744u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Opening connection to: " + serviceUri);
						client.Open();
						ULS.SendTraceTag(35401745u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Opened connection to: " + serviceUri);
					});
					ULS.SendTraceTag(7878492u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Verbose, "Successfully connected to: " + serviceUri);
					s_loadBalancer.SetConnectionSuccessResult(guid);
					return client as TServiceInterface;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7878493u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.High, "Failed to connect to {0} Service instance on serverId {1} with uri {2}: {3}", serviceLoggingName, guid, serviceUri, ex);
					s_loadBalancer.SetConnectionResultFromException(guid, ex);
					if (client != null)
					{
						client.Close();
						client.Dispose();
					}
					if (num <= 0 || !RoundRobinServiceLoadBalancer.IsExceptionRetriable(ex))
					{
						throw;
					}
					ULS.SendTraceTag(17044182u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Verbose, "Retrying connection attempt to {0} Service instance", serviceLoggingName);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static EndpointIdentity CreateEndpointIdentityForService(SPProcessIdentity serviceIdentity)
	{
		string upnName;
		try
		{
			upnName = WindowsSecurity.TranslateUserName(serviceIdentity.Username, DS_NAME_FORMAT.DS_NT4_ACCOUNT_NAME, DS_NAME_FORMAT.DS_USER_PRINCIPAL_NAME);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8754070u, ULSCat.msoulscat_PS_BackendCommunication, ULSTraceLevel.Medium, "Failed to convert service identity '{0}' to UPN form.   Falling back to NTLM authentication.  Exception: {1}", serviceIdentity.Username, ex);
			upnName = string.Empty;
		}
		return EndpointIdentity.CreateUpnIdentity(upnName);
	}
}
