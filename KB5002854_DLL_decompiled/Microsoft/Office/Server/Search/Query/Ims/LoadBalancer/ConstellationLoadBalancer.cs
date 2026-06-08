using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.CoreServices.Utils.Azure.TenantRouting;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.ContentProcessing.StorageComponent;

namespace Microsoft.Office.Server.Search.Query.Ims.LoadBalancer;

internal class ConstellationLoadBalancer : IDisposable
{
	private sealed class TenantRoutingClientFactory : ITenantRoutingClientFactory
	{
		private readonly ConstellationLoadBalancer loadBalancer;

		public TenantRoutingClientFactory(ConstellationLoadBalancer loadBalancer)
		{
			this.loadBalancer = loadBalancer;
		}

		public ITenantRoutingClient Create()
		{
			return (ITenantRoutingClient)(object)TenantRoutingClient.CreateTenantRoutingClient(loadBalancer.azureApiConfiguration, (IAzureCredentialsService)(object)new AzureCredentialsService(), Process.GetCurrentProcess().ProcessName, false, loadBalancer.throwOnFailure, (Func<IAzureApiConfiguration>)null);
		}
	}

	private const int AzureRefreshInterval = 54000;

	private readonly ConcurrentDictionary<string, ImsLoadBalancer> loadBalancers = new ConcurrentDictionary<string, ImsLoadBalancer>();

	private readonly object configurationMutex = new object();

	private readonly ISearchQueryServiceApplication searchQueryServiceApplication;

	private AzureBackedQueryRoutingService routingService;

	private ITenantRoutingClient tenantRoutingClient;

	private IAzureApiConfiguration azureApiConfiguration;

	private Timer azureConfigRefresher;

	private bool initialized;

	private readonly ITenantRoutingClientFactory tenantRoutingClientFactory;

	private readonly bool throwOnFailure;

	public ConstellationLoadBalancer(ISearchQueryServiceApplication searchQueryServiceApplication, bool throwOnFailure)
	{
		this.searchQueryServiceApplication = searchQueryServiceApplication;
		this.throwOnFailure = throwOnFailure;
		tenantRoutingClientFactory = (ITenantRoutingClientFactory)(object)new TenantRoutingClientFactory(this);
	}

	public ConstellationLoadBalancer(ISearchQueryServiceApplication searchQueryServiceApplication, ITenantRoutingClientFactory tenantRoutingClientFactory, bool throwOnFailure)
	{
		this.searchQueryServiceApplication = searchQueryServiceApplication;
		this.tenantRoutingClientFactory = tenantRoutingClientFactory;
		this.throwOnFailure = throwOnFailure;
	}

	public ImsLoadBalancer GetLoadBalancer(Guid tenantId, Guid siteCollectionId, ImsLoadBalancer.ImsExecuteDelegate doImsQueryExecute, ImsClientSettings clientSettings)
	{
		ULS.SendTraceTag(17073242u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Looking up ImsLoadBalancer for tenant {0}", tenantId);
		AzureBackedQueryRoutingService azureBackedQueryRoutingService;
		lock (configurationMutex)
		{
			if (azureApiConfiguration == null)
			{
				if (!initialized)
				{
					Init();
				}
				if (azureApiConfiguration == null)
				{
					ULS.SendTraceTag(17073243u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Azure Configuration is null");
					if (throwOnFailure)
					{
						throw new UnknownEndpointException("Azure configuration is null");
					}
					return null;
				}
			}
			azureBackedQueryRoutingService = routingService;
		}
		if (azureBackedQueryRoutingService != null)
		{
			IList<ConstellationInfo> targetEndpoints = azureBackedQueryRoutingService.GetTargetEndpoints(tenantId, siteCollectionId, graphQuery: false);
			if (targetEndpoints != null && targetEndpoints.Any())
			{
				ConstellationInfo val = targetEndpoints.First();
				string name = val.Name;
				if (!loadBalancers.TryGetValue(name, out var value))
				{
					ULS.SendTraceTag(17073244u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Creating new IMS loadbalancer for constellation {0}", name);
					value = new ImsLoadBalancer(name, tenantRoutingClient, doImsQueryExecute, clientSettings);
					loadBalancers.TryAdd(name, value);
				}
				return value;
			}
		}
		ULS.SendTraceTag(17073245u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Unable to find loadbalancer for tenant {0}", tenantId);
		if (throwOnFailure)
		{
			throw new UnknownEndpointException($"Unable to find loadbalancer for tenant {tenantId}");
		}
		return null;
	}

	public void Init()
	{
		try
		{
			bool flag = false;
			lock (configurationMutex)
			{
				if (!initialized)
				{
					azureApiConfiguration = searchQueryServiceApplication.GetAzureApiConfiguration();
					azureConfigRefresher = new Timer(delegate
					{
						try
						{
							IAzureApiConfiguration newConfig = searchQueryServiceApplication.GetAzureApiConfiguration();
							if (ConfigChanged(newConfig))
							{
								AzureBackedQueryRoutingService azureBackedQueryRoutingService;
								lock (configurationMutex)
								{
									azureApiConfiguration = newConfig;
									azureBackedQueryRoutingService = routingService;
									tenantRoutingClient = CreateRoutingClient();
									routingService = new AzureBackedQueryRoutingService(tenantRoutingClient, () => false);
									routingService.LongPollInterval = true;
								}
								routingService.StartPolling();
								azureBackedQueryRoutingService?.Dispose();
							}
							azureConfigRefresher.Change(54000, -1);
						}
						catch (Exception ex4)
						{
							ULS.SendTraceTag(17876564u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Uncaught exception while trying to refresh azure config: {0}", ex4);
						}
					}, null, -1, -1);
					tenantRoutingClient = CreateRoutingClient();
					routingService = new AzureBackedQueryRoutingService(tenantRoutingClient, () => false);
					routingService.LongPollInterval = true;
					azureConfigRefresher.Change(54000, -1);
					initialized = true;
					flag = true;
				}
			}
			if (flag)
			{
				routingService.StartPolling();
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(17073246u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Uncaught exception while initializing ConstellationLoadBalancer: {0}", ex3);
		}
	}

	private ITenantRoutingClient CreateRoutingClient()
	{
		return tenantRoutingClientFactory.Create();
	}

	private bool ConfigChanged(IAzureApiConfiguration newConfig)
	{
		IAzureApiConfiguration val;
		lock (configurationMutex)
		{
			val = azureApiConfiguration;
		}
		return !AzureApiConfigurationHelper.Equals(val, newConfig);
	}

	public void Dispose()
	{
		Timer timer;
		AzureBackedQueryRoutingService azureBackedQueryRoutingService;
		lock (configurationMutex)
		{
			timer = azureConfigRefresher;
			azureConfigRefresher = null;
			azureBackedQueryRoutingService = routingService;
			routingService = null;
		}
		timer?.Dispose();
		azureBackedQueryRoutingService?.Dispose();
	}
}
