using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class ServiceProviderService : IService, IServiceCallSite
{
	public IService Next { get; set; }

	public ServiceLifetime Lifetime => ServiceLifetime.Scoped;

	public IServiceCallSite CreateCallSite(ServiceProvider provider, ISet<Type> callSiteChain)
	{
		return this;
	}

	public object Invoke(ServiceProvider provider)
	{
		return provider;
	}

	public Expression Build(Expression provider)
	{
		return provider;
	}
}
