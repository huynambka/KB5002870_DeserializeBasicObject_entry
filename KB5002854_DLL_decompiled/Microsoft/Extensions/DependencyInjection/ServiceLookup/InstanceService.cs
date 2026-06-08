using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class InstanceService : IService, IServiceCallSite
{
	private readonly ServiceDescriptor _descriptor;

	public IService Next { get; set; }

	public ServiceLifetime Lifetime => _descriptor.Lifetime;

	public InstanceService(ServiceDescriptor descriptor)
	{
		_descriptor = descriptor;
	}

	public IServiceCallSite CreateCallSite(ServiceProvider provider, ISet<Type> callSiteChain)
	{
		return this;
	}

	public object Invoke(ServiceProvider provider)
	{
		return _descriptor.ImplementationInstance;
	}

	public Expression Build(Expression provider)
	{
		return Expression.Constant(_descriptor.ImplementationInstance, _descriptor.ServiceType);
	}
}
