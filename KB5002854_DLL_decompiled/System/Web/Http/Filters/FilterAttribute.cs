using System.Collections.Concurrent;
using System.Linq;
using System.Web.Http.Internal;

namespace System.Web.Http.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
public abstract class FilterAttribute : Attribute, IFilter
{
	private static readonly ConcurrentDictionary<Type, bool> _attributeUsageCache = new ConcurrentDictionary<Type, bool>();

	public virtual bool AllowMultiple => AllowsMultiple(GetType());

	private static bool AllowsMultiple(Type attributeType)
	{
		return _attributeUsageCache.GetOrAdd(attributeType, (Type type) => type.GetCustomAttributes<AttributeUsageAttribute>(inherit: true).First().AllowMultiple);
	}
}
