using System;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionContainerBuilderExtensions
{
	public static IServiceProvider BuildServiceProvider(this IServiceCollection services)
	{
		return new ServiceProvider(services);
	}
}
