using System;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class ServiceScope : IServiceScope, IDisposable
{
	private readonly ServiceProvider _scopedProvider;

	public IServiceProvider ServiceProvider => _scopedProvider;

	public ServiceScope(ServiceProvider scopedProvider)
	{
		_scopedProvider = scopedProvider;
	}

	public void Dispose()
	{
		_scopedProvider.Dispose();
	}
}
