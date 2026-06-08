using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http;

public class HttpRouteCollection : ICollection<IHttpRoute>, IEnumerable<IHttpRoute>, IEnumerable, IDisposable
{
	private static readonly Uri _referenceBaseAddress = new Uri("http://localhost");

	private readonly string _virtualPathRoot;

	private readonly List<IHttpRoute> _collection = new List<IHttpRoute>();

	private readonly IDictionary<string, IHttpRoute> _dictionary = new Dictionary<string, IHttpRoute>(StringComparer.OrdinalIgnoreCase);

	private bool _disposed;

	public virtual string VirtualPathRoot => _virtualPathRoot;

	public virtual int Count => _collection.Count;

	public virtual bool IsReadOnly => false;

	public virtual IHttpRoute this[int index] => _collection[index];

	public virtual IHttpRoute this[string name] => _dictionary[name];

	public HttpRouteCollection()
		: this("/")
	{
	}

	public HttpRouteCollection(string virtualPathRoot)
	{
		if (virtualPathRoot == null)
		{
			throw Error.ArgumentNull("virtualPathRoot");
		}
		Uri uri = new Uri(_referenceBaseAddress, virtualPathRoot);
		_virtualPathRoot = "/" + uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
	}

	public virtual IHttpRouteData GetRouteData(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		for (int i = 0; i < _collection.Count; i++)
		{
			string virtualPathRoot = GetVirtualPathRoot(request.GetRequestContext());
			IHttpRouteData routeData = _collection[i].GetRouteData(virtualPathRoot, request);
			if (routeData != null)
			{
				return routeData;
			}
		}
		return null;
	}

	public virtual IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, string name, IDictionary<string, object> values)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		if (!_dictionary.TryGetValue(name, out var value))
		{
			throw Error.Argument("name", SRResources.RouteCollection_NameNotFound, name);
		}
		IHttpVirtualPathData virtualPath = value.GetVirtualPath(request, values);
		if (virtualPath == null)
		{
			return null;
		}
		string text = GetVirtualPathRoot(request.GetRequestContext());
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			text += "/";
		}
		return new HttpVirtualPathData(virtualPath.Route, text + virtualPath.VirtualPath);
	}

	private string GetVirtualPathRoot(HttpRequestContext requestContext)
	{
		if (requestContext != null)
		{
			return requestContext.VirtualPathRoot ?? string.Empty;
		}
		return _virtualPathRoot;
	}

	public IHttpRoute CreateRoute(string routeTemplate, object defaults, object constraints)
	{
		IDictionary<string, object> dataTokens = new Dictionary<string, object>();
		return CreateRoute(routeTemplate, new HttpRouteValueDictionary(defaults), new HttpRouteValueDictionary(constraints), dataTokens, null);
	}

	public IHttpRoute CreateRoute(string routeTemplate, IDictionary<string, object> defaults, IDictionary<string, object> constraints, IDictionary<string, object> dataTokens)
	{
		return CreateRoute(routeTemplate, defaults, constraints, dataTokens, null);
	}

	public virtual IHttpRoute CreateRoute(string routeTemplate, IDictionary<string, object> defaults, IDictionary<string, object> constraints, IDictionary<string, object> dataTokens, HttpMessageHandler handler)
	{
		HttpRouteValueDictionary defaults2 = new HttpRouteValueDictionary(defaults);
		HttpRouteValueDictionary httpRouteValueDictionary = new HttpRouteValueDictionary(constraints);
		HttpRouteValueDictionary dataTokens2 = new HttpRouteValueDictionary(dataTokens);
		foreach (KeyValuePair<string, object> item in httpRouteValueDictionary)
		{
			ValidateConstraint(routeTemplate, item.Key, item.Value);
		}
		return new HttpRoute(routeTemplate, defaults2, httpRouteValueDictionary, dataTokens2, handler);
	}

	protected virtual void ValidateConstraint(string routeTemplate, string name, object constraint)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		if (constraint == null)
		{
			throw Error.ArgumentNull("constraint");
		}
		HttpRoute.ValidateConstraint(routeTemplate, name, constraint);
	}

	void ICollection<IHttpRoute>.Add(IHttpRoute route)
	{
		throw Error.NotSupported(SRResources.Route_AddRemoveWithNoKeyNotSupported, typeof(HttpRouteCollection).Name);
	}

	public virtual void Add(string name, IHttpRoute route)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		if (route == null)
		{
			throw Error.ArgumentNull("route");
		}
		_dictionary.Add(name, route);
		_collection.Add(route);
	}

	public virtual void Clear()
	{
		_dictionary.Clear();
		_collection.Clear();
	}

	public virtual bool Contains(IHttpRoute item)
	{
		if (item == null)
		{
			throw Error.ArgumentNull("item");
		}
		return _collection.Contains(item);
	}

	public virtual bool ContainsKey(string name)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		return _dictionary.ContainsKey(name);
	}

	public virtual void CopyTo(IHttpRoute[] array, int arrayIndex)
	{
		_collection.CopyTo(array, arrayIndex);
	}

	public virtual void CopyTo(KeyValuePair<string, IHttpRoute>[] array, int arrayIndex)
	{
		_dictionary.CopyTo(array, arrayIndex);
	}

	public virtual void Insert(int index, string name, IHttpRoute value)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		if (value == null)
		{
			throw Error.ArgumentNull("value");
		}
		if (_collection[index] != null)
		{
			_dictionary.Add(name, value);
			_collection.Insert(index, value);
		}
	}

	bool ICollection<IHttpRoute>.Remove(IHttpRoute route)
	{
		throw Error.NotSupported(SRResources.Route_AddRemoveWithNoKeyNotSupported, typeof(HttpRouteCollection).Name);
	}

	public virtual bool Remove(string name)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		if (_dictionary.TryGetValue(name, out var value))
		{
			bool result = _dictionary.Remove(name);
			_collection.Remove(value);
			return result;
		}
		return false;
	}

	public virtual IEnumerator<IHttpRoute> GetEnumerator()
	{
		return _collection.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return OnGetEnumerator();
	}

	protected virtual IEnumerator OnGetEnumerator()
	{
		return _collection.GetEnumerator();
	}

	public virtual bool TryGetValue(string name, out IHttpRoute route)
	{
		return _dictionary.TryGetValue(name, out route);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			HashSet<IDisposable> hashSet = new HashSet<IDisposable>();
			using (IEnumerator<IHttpRoute> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IHttpRoute current = enumerator.Current;
					if (current.Handler != null)
					{
						hashSet.Add(current.Handler);
					}
				}
			}
			foreach (IDisposable item in hashSet)
			{
				item.Dispose();
			}
		}
		_disposed = true;
	}
}
