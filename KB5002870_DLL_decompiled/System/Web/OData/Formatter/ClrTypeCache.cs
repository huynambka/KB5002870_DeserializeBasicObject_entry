using System.Collections.Concurrent;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter;

internal class ClrTypeCache
{
	private ConcurrentDictionary<Type, IEdmTypeReference> _cache = new ConcurrentDictionary<Type, IEdmTypeReference>();

	public IEdmTypeReference GetEdmType(Type clrType, IEdmModel model)
	{
		if (!_cache.TryGetValue(clrType, out var value))
		{
			value = model.GetEdmTypeReference(clrType);
			_cache[clrType] = value;
		}
		return value;
	}
}
