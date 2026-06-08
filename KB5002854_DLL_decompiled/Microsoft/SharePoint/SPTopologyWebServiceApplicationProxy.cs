using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Guid("F32CA51C-739F-49B9-980E-B1339CB29051")]
internal class SPTopologyWebServiceApplicationProxy : SPIisWebServiceApplicationProxy, ITopologyWebServiceApplication
{
	private delegate void CodeBlock(ITopologyWebServiceApplication serviceApplication);

	private const string EndpointConfigurationName = "";

	[Persisted]
	private SPRoundRobinServiceLoadBalancer m_LoadBalancer;

	[Persisted]
	private Guid m_ApplicationId;

	private ChannelFactory<ITopologyWebServiceApplication> m_ChannelFactory;

	private object m_ChannelFactoryLock = new object();

	internal Guid ApplicationId => m_ApplicationId;

	public override string DisplayName => string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("TopologyServiceAppProxyDisplayName"), new object[1] { Name });

	public override string TypeName => SPResource.GetString("TopologyServiceApplicationProxyTypeName");

	public SPTopologyWebServiceApplicationProxy()
	{
	}

	internal SPTopologyWebServiceApplicationProxy(string name, SPTopologyWebServiceProxy proxy, SPLoadBalancedUri serviceApplicationAddress)
		: base(name, proxy, serviceApplicationAddress.TopologyServiceUri)
	{
		m_ApplicationId = serviceApplicationAddress.TopologyId;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public ReadOnlyCollection<Uri> GetEndPoints(Guid serviceId)
	{
		if (serviceId.Equals(Guid.Empty))
		{
			throw new ArgumentNullException("serviceId");
		}
		ReadOnlyCollection<Uri> endpointList = null;
		SPFarm farm = base.Farm;
		if (null == farm)
		{
			throw new InvalidOperationException();
		}
		SPTopologyWebServiceApplication sPTopologyWebServiceApplication = farm.GetObject(m_ApplicationId) as SPTopologyWebServiceApplication;
		IServiceEndpoint serviceEndpoint = null;
		if (farm.GetObject(serviceId) is ISharedServiceApplication sharedServiceApplication)
		{
			serviceEndpoint = sharedServiceApplication.DefaultEndpoint;
			if (serviceEndpoint == null)
			{
				ULS.SendTraceTag(1668101496u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The application with id '{0}' has been found, but the default endpoint is null.", serviceId.ToString());
				throw new InvalidOperationException(SPResource.GetString("ApplicationDefaultEndpointNull"));
			}
		}
		if (null != sPTopologyWebServiceApplication && serviceEndpoint != null)
		{
			List<Uri> list = new List<Uri>(serviceEndpoint.ListenUris);
			endpointList = new ReadOnlyCollection<Uri>(list);
		}
		else
		{
			for (int i = 0; i < 5; i++)
			{
				try
				{
					ExecuteOnChannel("SPTopologyWebServiceApplicationProxy.GetEndPoints", delegate(ITopologyWebServiceApplication channel)
					{
						endpointList = channel.GetEndPoints(serviceId);
					});
				}
				catch
				{
					if (4 <= i)
					{
						throw;
					}
					continue;
				}
				break;
			}
		}
		return endpointList;
	}

	public ReadOnlyCollection<SPSharedServiceApplicationInfo> EnumerateSharedServiceApplications()
	{
		using (new SPMonitoredScope("ExecuteOnChannel: SPTopologyWebServiceApplicationProxy.EnumerateSharedServiceApplications"))
		{
			ReadOnlyCollection<SPSharedServiceApplicationInfo> readOnlyCollection = null;
			SPServiceLoadBalancerContext sPServiceLoadBalancerContext = m_LoadBalancer.BeginOperation();
			return EnumerateSharedServiceApplications(sPServiceLoadBalancerContext.EndpointAddress, sPServiceLoadBalancerContext);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static ReadOnlyCollection<SPSharedServiceApplicationInfo> EnumerateSharedServiceApplications(Uri endpointAddress, SPServiceLoadBalancerContext loadBalancerContext)
	{
		ReadOnlyCollection<SPSharedServiceApplicationInfo> readOnlyCollection = null;
		try
		{
			IChannel channel = (IChannel)StaticGetChannel(endpointAddress);
			try
			{
				readOnlyCollection = ((ITopologyWebServiceApplication)channel).EnumerateSharedServiceApplications();
				channel.Close();
				return readOnlyCollection;
			}
			catch (Exception ex)
			{
				ProcessCommonExceptions(endpointAddress, "SPTopologyWebServiceApplicationProxy.EnumerateSharedServiceApplications", ex, loadBalancerContext);
				throw;
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
		}
		finally
		{
			loadBalancerContext?.EndOperation();
		}
	}

	private void ExecuteOnChannel(string operationName, CodeBlock codeBlock)
	{
		using (new SPMonitoredScope("ExecuteOnChannel:" + operationName))
		{
			SPServiceLoadBalancerContext sPServiceLoadBalancerContext = m_LoadBalancer.BeginOperation();
			try
			{
				IChannel channel = (IChannel)GetChannel(sPServiceLoadBalancerContext.EndpointAddress);
				try
				{
					codeBlock((ITopologyWebServiceApplication)channel);
					channel.Close();
				}
				catch (Exception ex)
				{
					ProcessCommonExceptions(sPServiceLoadBalancerContext.EndpointAddress, operationName, ex, sPServiceLoadBalancerContext);
					throw;
				}
				finally
				{
					if (channel.State != CommunicationState.Closed)
					{
						channel.Abort();
					}
				}
			}
			finally
			{
				sPServiceLoadBalancerContext.EndOperation();
			}
		}
	}

	private static ITopologyWebServiceApplication StaticGetChannel(Uri address)
	{
		EndpointAddress address2 = new EndpointAddress(address);
		ChannelFactory<ITopologyWebServiceApplication> factory = CreateChannelFactory<ITopologyWebServiceApplication>("");
		return factory.CreateChannelActingAsLoggedOnUser(address2);
	}

	private ITopologyWebServiceApplication GetChannel(Uri address)
	{
		EndpointAddress address2 = new EndpointAddress(address);
		if (m_ChannelFactory == null)
		{
			lock (m_ChannelFactoryLock)
			{
				if (m_ChannelFactory == null)
				{
					m_ChannelFactory = CreateChannelFactory<ITopologyWebServiceApplication>("");
				}
			}
		}
		return m_ChannelFactory.CreateChannelActingAsLoggedOnUser(address2);
	}

	private static ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
	{
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\Topology");
		Configuration configuration = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
		ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
		configurationChannelFactory.ConfigureCredentials(SPServiceAuthenticationMode.Claims);
		return configurationChannelFactory;
	}

	private static void ProcessCommonExceptions(Uri endpointAddress, string operationName, Exception ex, SPServiceLoadBalancerContext context)
	{
		if (ex is FaultException<SPTopologyWebServiceApplicationFault> ex2)
		{
			string faultReason = ex2.Detail.FaultReason;
			ULS.SendTraceTag(1702261300u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An exception occurred when calling {0} on service {1} : {2}", operationName, endpointAddress, faultReason);
			throw new InvalidOperationException(faultReason);
		}
		ULS.SendTraceTag(1702261301u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An exception occurred when calling {0} on service {1} : {2}", operationName, endpointAddress, ex.ToString());
		if (!(ex is FaultException) && (ex is CommunicationException || ex is TimeoutException))
		{
			context.Status = SPServiceLoadBalancerStatus.Failed;
		}
	}

	public override void Provision()
	{
		ULS.SendTraceTag(862746681u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the topology web service application proxy");
		base.Provision();
		SPConnectedServiceApplicationCollection sPConnectedServiceApplicationCollection = new SPConnectedServiceApplicationCollection(this);
		SPConnectedServiceApplication newObj = new SPConnectedServiceApplication(m_ApplicationId.ToString(), m_ApplicationId, ServiceEndpointUri, this);
		newObj = sPConnectedServiceApplicationCollection.Ensure(newObj);
		m_LoadBalancer = new SPRoundRobinServiceLoadBalancer(ServiceEndpointUri, newObj.Id);
		m_LoadBalancer.Provision();
		Update();
		ULS.SendTraceTag(862746723u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the topology web service application proxy");
	}

	public override void Unprovision(bool deleteData)
	{
		SPConnectedServiceApplicationCollection sPConnectedServiceApplicationCollection = new SPConnectedServiceApplicationCollection(this);
		if (sPConnectedServiceApplicationCollection.Count > 1)
		{
			throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationProxyCannotBeDeleted"));
		}
		ULS.SendTraceTag(862746730u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the topology web service application proxy");
		m_LoadBalancer.Unprovision();
		base.Unprovision(deleteData);
		ULS.SendTraceTag(862746982u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully unprovisioned the topology web service application proxy");
	}

	public override void Delete()
	{
		SPConnectedServiceApplicationCollection sPConnectedServiceApplicationCollection = new SPConnectedServiceApplicationCollection(this);
		if (sPConnectedServiceApplicationCollection.Count > 1)
		{
			throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationProxyCannotBeDeleted"));
		}
		base.Delete();
	}
}
