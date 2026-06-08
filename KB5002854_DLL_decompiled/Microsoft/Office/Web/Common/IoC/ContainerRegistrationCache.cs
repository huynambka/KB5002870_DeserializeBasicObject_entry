using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.IoC;

internal class ContainerRegistrationCache
{
	private StringDictionary<IContainerRegistrationInternal> _cache = new StringDictionary<IContainerRegistrationInternal>();

	public void StoreRegistration<T>(IContainerRegistrationInternal registration) where T : class
	{
		_cache[typeof(T).GetName()] = registration;
	}

	public bool TryLookupRegistration(Type type, out IContainerRegistrationInternal registration)
	{
		return _cache.TryGetValue(type.GetName(), out registration);
	}
}
