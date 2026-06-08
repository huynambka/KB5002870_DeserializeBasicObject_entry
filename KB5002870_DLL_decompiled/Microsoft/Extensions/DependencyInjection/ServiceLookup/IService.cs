using System;
using System.Collections.Generic;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal interface IService
{
	IService Next { get; set; }

	ServiceLifetime Lifetime { get; }

	IServiceCallSite CreateCallSite(ServiceProvider provider, ISet<Type> callSiteChain);
}
