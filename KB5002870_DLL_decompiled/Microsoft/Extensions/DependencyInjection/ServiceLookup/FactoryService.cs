using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class FactoryService : IService, IServiceCallSite
{
	private readonly ServiceDescriptor _descriptor;

	public IService Next { get; set; }

	public ServiceLifetime Lifetime => _descriptor.Lifetime;

	public FactoryService(ServiceDescriptor descriptor)
	{
		_descriptor = descriptor;
	}

	public IServiceCallSite CreateCallSite(ServiceProvider provider, ISet<Type> callSiteChain)
	{
		return this;
	}

	public object Invoke(ServiceProvider provider)
	{
		return _descriptor.ImplementationFactory(provider);
	}

	public Expression Build(Expression provider)
	{
		return Expression.Invoke((Expression<Func<IServiceProvider, object>>)((IServiceProvider serviceProvider) => _descriptor.ImplementationFactory(serviceProvider)), provider);
	}
}
