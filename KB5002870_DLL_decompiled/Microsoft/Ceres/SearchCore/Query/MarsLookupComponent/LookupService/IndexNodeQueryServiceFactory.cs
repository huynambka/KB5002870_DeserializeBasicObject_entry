using System;
using Microsoft.Ceres.CoreServices.Transport;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class IndexNodeQueryServiceFactory : IIndexNodeQueryServiceFactory
{
	private readonly string localEndpoint;

	private readonly IWcfTransportConfigurator transportConfigurator;

	public IIndexNodeQueryService LocalService { get; set; }

	public IndexNodeQueryServiceFactory(string localEndpoint, IWcfTransportConfigurator transportConfigurator)
	{
		this.localEndpoint = localEndpoint;
		this.transportConfigurator = transportConfigurator;
	}

	public IIndexNodeQueryService Create(string endpoint)
	{
		if (LocalService != null && IsLocalEndpoint(endpoint))
		{
			return LocalService;
		}
		RemoteIndexNodeQueryService remoteIndexNodeQueryService = new RemoteIndexNodeQueryService(endpoint, transportConfigurator);
		remoteIndexNodeQueryService.Initialize();
		return (IIndexNodeQueryService)(object)remoteIndexNodeQueryService;
	}

	private bool IsLocalEndpoint(string endpoint)
	{
		return string.Equals(localEndpoint, endpoint, StringComparison.Ordinal);
	}
}
