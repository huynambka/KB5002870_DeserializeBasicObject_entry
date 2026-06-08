using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal sealed class ServiceProxyPoolsManager<TWebservice> : IDisposable
{
	private const uint DefaultMaxNumberOfProxiesInPool = 5u;

	private static ConcurrentDictionary<ServiceProxyIdentity, Lazy<ServiceProxyPool<TWebservice>>> proxyPools;

	private static ServiceProxyPoolsManager<TWebservice> instance;

	private bool disposed;

	public static ServiceProxyPoolsManager<TWebservice> Instance => instance;

	static ServiceProxyPoolsManager()
	{
		proxyPools = new ConcurrentDictionary<ServiceProxyIdentity, Lazy<ServiceProxyPool<TWebservice>>>();
		instance = new ServiceProxyPoolsManager<TWebservice>();
	}

	private ServiceProxyPoolsManager()
	{
	}

	~ServiceProxyPoolsManager()
	{
		Dispose(disposing: false);
	}

	public ServiceProxyPool<TWebservice> GetOrCreateProxyPool(ServiceProxyIdentity identity, ExecutionLog logProvider)
	{
		ArgumentValidator.ThrowIfNull("identity", identity);
		ArgumentValidator.ThrowIfNull("logProvider", logProvider);
		return proxyPools.GetOrAddSafe(identity, delegate(ServiceProxyIdentity proxyPool)
		{
			string name = typeof(TWebservice).Name;
			string hostName = proxyPool.ToString();
			return new ServiceProxyPool<TWebservice>(name, hostName, 5u, CreateChannelFactoryInstance(identity), logProvider);
		});
	}

	public void Dispose()
	{
		if (!disposed)
		{
			Dispose(disposing: true);
		}
	}

	private ChannelFactory<TWebservice> CreateChannelFactoryInstance(ServiceProxyIdentity identity)
	{
		WSHttpBinding wSHttpBinding = new WSHttpBinding(SecurityMode.Transport);
		wSHttpBinding.MaxReceivedMessageSize = 26214400L;
		wSHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Certificate;
		ChannelFactory<TWebservice> channelFactory = new ChannelFactory<TWebservice>(wSHttpBinding, identity.EndpointAddress);
		if (channelFactory.Credentials != null)
		{
			channelFactory.Credentials.ClientCertificate.Certificate = identity.Certificate;
		}
		return channelFactory;
	}

	private void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		foreach (KeyValuePair<ServiceProxyIdentity, Lazy<ServiceProxyPool<TWebservice>>> proxyPool in proxyPools)
		{
			proxyPool.Value.Value.Dispose();
		}
		disposed = true;
		if (disposing)
		{
			GC.SuppressFinalize(this);
		}
	}
}
