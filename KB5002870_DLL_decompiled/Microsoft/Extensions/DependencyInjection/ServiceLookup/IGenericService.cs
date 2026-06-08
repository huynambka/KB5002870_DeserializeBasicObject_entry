using System;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal interface IGenericService
{
	ServiceLifetime Lifetime { get; }

	IService GetService(Type closedServiceType);
}
