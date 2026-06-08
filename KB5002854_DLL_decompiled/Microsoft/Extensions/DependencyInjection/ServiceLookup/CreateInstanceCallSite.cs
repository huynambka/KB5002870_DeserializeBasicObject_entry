using System;
using System.Linq.Expressions;
using System.Runtime.ExceptionServices;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class CreateInstanceCallSite : IServiceCallSite
{
	private readonly ServiceDescriptor _descriptor;

	public CreateInstanceCallSite(ServiceDescriptor descriptor)
	{
		_descriptor = descriptor;
	}

	public object Invoke(ServiceProvider provider)
	{
		try
		{
			return Activator.CreateInstance(_descriptor.ImplementationType);
		}
		catch (Exception ex) when (ex.InnerException != null)
		{
			ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
			throw;
		}
	}

	public Expression Build(Expression provider)
	{
		return Expression.New(_descriptor.ImplementationType);
	}
}
