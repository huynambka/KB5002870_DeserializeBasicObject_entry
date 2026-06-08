using System;
using System.Reflection;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class OpenIEnumerableService : IGenericService
{
	private readonly ServiceTable _table;

	public ServiceLifetime Lifetime => ServiceLifetime.Transient;

	public OpenIEnumerableService(ServiceTable table)
	{
		_table = table;
	}

	public IService GetService(Type closedServiceType)
	{
		Type type = closedServiceType.GetTypeInfo().GenericTypeArguments[0];
		if (!_table.TryGetEntry(type, out var entry))
		{
			return null;
		}
		return new ClosedIEnumerableService(type, entry);
	}
}
