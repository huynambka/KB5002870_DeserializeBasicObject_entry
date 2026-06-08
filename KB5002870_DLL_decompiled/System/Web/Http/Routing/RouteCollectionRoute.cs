using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing;

internal class RouteCollectionRoute : IHttpRoute, IReadOnlyCollection<IHttpRoute>, IEnumerable<IHttpRoute>, IEnumerable
{
	private class RouteCollectionRouteData : IHttpRouteData
	{
		public IHttpRoute Route { get; private set; }

		public IDictionary<string, object> Values { get; private set; }

		public RouteCollectionRouteData(IHttpRoute parent, IHttpRouteData[] subRouteDatas)
		{
			Route = parent;
			Values = new HttpRouteValueDictionary { { "MS_SubRoutes", subRouteDatas } };
		}
	}

	public const string SubRouteDataKey = "MS_SubRoutes";

	private IReadOnlyCollection<IHttpRoute> _subRoutes;

	private static readonly IDictionary<string, object> _empty = EmptyReadOnlyDictionary<string, object>.Value;

	private bool _beingInitialized;

	private IReadOnlyCollection<IHttpRoute> SubRoutes
	{
		get
		{
			if (_subRoutes == null)
			{
				string message = Error.Format(SRResources.Object_NotYetInitialized);
				throw new InvalidOperationException(message);
			}
			return _subRoutes;
		}
	}

	public string RouteTemplate => string.Empty;

	public IDictionary<string, object> Defaults => _empty;

	public IDictionary<string, object> Constraints => _empty;

	public IDictionary<string, object> DataTokens => null;

	public HttpMessageHandler Handler => null;

	public int Count => SubRoutes.Count;

	public void EnsureInitialized(Func<IReadOnlyCollection<IHttpRoute>> initializer)
	{
		if (_beingInitialized && _subRoutes == null)
		{
			return;
		}
		try
		{
			_beingInitialized = true;
			_subRoutes = initializer();
		}
		finally
		{
			_beingInitialized = false;
		}
	}

	public IHttpRouteData GetRouteData(string virtualPathRoot, HttpRequestMessage request)
	{
		List<IHttpRouteData> list = new List<IHttpRouteData>();
		foreach (IHttpRoute subRoute in SubRoutes)
		{
			IHttpRouteData routeData = subRoute.GetRouteData(virtualPathRoot, request);
			if (routeData != null)
			{
				list.Add(routeData);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return new RouteCollectionRouteData(this, list.ToArray());
	}

	public IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, IDictionary<string, object> values)
	{
		return null;
	}

	public IEnumerator<IHttpRoute> GetEnumerator()
	{
		return SubRoutes.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return SubRoutes.GetEnumerator();
	}
}
