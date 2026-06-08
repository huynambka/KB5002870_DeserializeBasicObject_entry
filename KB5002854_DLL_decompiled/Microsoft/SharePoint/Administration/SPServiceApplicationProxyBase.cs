using System;
using System.Configuration;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPServiceApplicationProxyBase<IServiceApplication> : SPIisWebServiceApplicationProxy
{
	private string m_EndpointConfigurationName;

	private ChannelFactory<IServiceApplication> m_ChannelFactory;

	private object m_ChannelFactoryLock = new object();

	protected abstract SPRoundRobinServiceLoadBalancer LoadBalancer { get; }

	public SPServiceApplicationProxyBase()
	{
	}

	internal SPServiceApplicationProxyBase(string name, SPIisWebServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, serviceProxy, serviceApplicationAddress)
	{
	}

	public override void Provision()
	{
		LoadBalancer.Provision();
		base.Provision();
		Update();
	}

	public override void Unprovision(bool deleteData)
	{
		LoadBalancer.Unprovision();
		base.Unprovision(deleteData);
		Update();
	}

	protected void ExecuteOnChannel(bool requireDelegation, Action<IServiceApplication> codeBlock)
	{
		SPServiceLoadBalancerContext sPServiceLoadBalancerContext = LoadBalancer.BeginOperation();
		try
		{
			IChannel channel = (IChannel)(object)GetChannel(requireDelegation, sPServiceLoadBalancerContext.EndpointAddress);
			try
			{
				codeBlock((IServiceApplication)channel);
				channel.Close();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(295371u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception returned from back end service. {0}", ex.ToString());
				throw ProcessServiceCallException(ex, sPServiceLoadBalancerContext);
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

	private IServiceApplication GetChannel(bool requireDelegation, Uri address)
	{
		EndpointAddress address2 = new EndpointAddress(address);
		string endpointConfigurationName = GetEndpointConfigurationName(address);
		if (m_ChannelFactory == null || !endpointConfigurationName.Equals(m_EndpointConfigurationName))
		{
			lock (m_ChannelFactoryLock)
			{
				if (m_ChannelFactory == null || !endpointConfigurationName.Equals(m_EndpointConfigurationName))
				{
					m_ChannelFactory = CreateChannelFactory<IServiceApplication>(endpointConfigurationName);
					m_EndpointConfigurationName = endpointConfigurationName;
				}
			}
		}
		if (requireDelegation)
		{
			return m_ChannelFactory.CreateChannelActingAsLoggedOnUser(address2);
		}
		return m_ChannelFactory.CreateChannelAsProcess(address2);
	}

	private ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
	{
		string clientConfigurationPath = GetClientConfigurationPath();
		Configuration configuration = OpenClientConfiguration(clientConfigurationPath);
		ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
		configurationChannelFactory.ConfigureCredentials(SPServiceAuthenticationMode.Claims);
		return configurationChannelFactory;
	}

	protected abstract string GetEndpointConfigurationName(Uri address);

	protected virtual Exception ProcessServiceCallException(Exception ex, SPServiceLoadBalancerContext context)
	{
		return ex;
	}

	protected abstract string GetClientConfigurationPath();
}
