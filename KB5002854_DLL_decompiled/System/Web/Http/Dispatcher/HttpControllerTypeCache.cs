using System.Collections.Generic;
using System.Linq;

namespace System.Web.Http.Dispatcher;

internal sealed class HttpControllerTypeCache
{
	private readonly HttpConfiguration _configuration;

	private readonly Lazy<Dictionary<string, ILookup<string, Type>>> _cache;

	internal Dictionary<string, ILookup<string, Type>> Cache => _cache.Value;

	public HttpControllerTypeCache(HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		_configuration = configuration;
		_cache = new Lazy<Dictionary<string, ILookup<string, Type>>>(InitializeCache);
	}

	public ICollection<Type> GetControllerTypes(string controllerName)
	{
		if (string.IsNullOrEmpty(controllerName))
		{
			throw Error.ArgumentNullOrEmpty("controllerName");
		}
		HashSet<Type> hashSet = new HashSet<Type>();
		if (_cache.Value.TryGetValue(controllerName, out var value))
		{
			foreach (IGrouping<string, Type> item in value)
			{
				hashSet.UnionWith(item);
			}
		}
		return hashSet;
	}

	private Dictionary<string, ILookup<string, Type>> InitializeCache()
	{
		IAssembliesResolver assembliesResolver = _configuration.Services.GetAssembliesResolver();
		IHttpControllerTypeResolver httpControllerTypeResolver = _configuration.Services.GetHttpControllerTypeResolver();
		ICollection<Type> controllerTypes = httpControllerTypeResolver.GetControllerTypes(assembliesResolver);
		IEnumerable<IGrouping<string, Type>> source = controllerTypes.GroupBy((Type t) => t.Name.Substring(0, t.Name.Length - DefaultHttpControllerSelector.ControllerSuffix.Length), StringComparer.OrdinalIgnoreCase);
		return source.ToDictionary((IGrouping<string, Type> g) => g.Key, (IGrouping<string, Type> g) => g.ToLookup((Type t) => t.Namespace ?? string.Empty, StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase);
	}
}
