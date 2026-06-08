using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http;
using System.Web.Http.Batch;
using System.Web.Http.Routing;

namespace System.Web.Http;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class HttpRouteCollectionExtensions
{
	private sealed class IgnoreHttpRouteInternal : HttpRoute
	{
		public IgnoreHttpRouteInternal(string routeTemplate, HttpRouteValueDictionary constraints, HttpMessageHandler handler)
			: base(routeTemplate, null, constraints, null, handler)
		{
		}

		public override IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, IDictionary<string, object> values)
		{
			return null;
		}
	}

	public static IHttpRoute MapHttpRoute(this HttpRouteCollection routes, string name, string routeTemplate)
	{
		return routes.MapHttpRoute(name, routeTemplate, null, null, null);
	}

	public static IHttpRoute MapHttpRoute(this HttpRouteCollection routes, string name, string routeTemplate, object defaults)
	{
		return routes.MapHttpRoute(name, routeTemplate, defaults, null, null);
	}

	public static IHttpRoute MapHttpRoute(this HttpRouteCollection routes, string name, string routeTemplate, object defaults, object constraints)
	{
		return routes.MapHttpRoute(name, routeTemplate, defaults, constraints, null);
	}

	public static IHttpRoute MapHttpRoute(this HttpRouteCollection routes, string name, string routeTemplate, object defaults, object constraints, HttpMessageHandler handler)
	{
		if (routes == null)
		{
			throw Error.ArgumentNull("routes");
		}
		HttpRouteValueDictionary defaults2 = new HttpRouteValueDictionary(defaults);
		HttpRouteValueDictionary constraints2 = new HttpRouteValueDictionary(constraints);
		IHttpRoute httpRoute = routes.CreateRoute(routeTemplate, defaults2, constraints2, null, handler);
		routes.Add(name, httpRoute);
		return httpRoute;
	}

	public static IHttpRoute MapHttpBatchRoute(this HttpRouteCollection routes, string routeName, string routeTemplate, HttpBatchHandler batchHandler)
	{
		return routes.MapHttpRoute(routeName, routeTemplate, null, null, batchHandler);
	}

	public static IHttpRoute IgnoreRoute(this HttpRouteCollection routes, string routeName, string routeTemplate)
	{
		return routes.IgnoreRoute(routeName, routeTemplate, null);
	}

	public static IHttpRoute IgnoreRoute(this HttpRouteCollection routes, string routeName, string routeTemplate, object constraints)
	{
		if (routes == null)
		{
			throw new ArgumentNullException("routes");
		}
		if (routeName == null)
		{
			throw new ArgumentNullException("routeName");
		}
		if (routeTemplate == null)
		{
			throw new ArgumentNullException("routeTemplate");
		}
		IgnoreHttpRouteInternal ignoreHttpRouteInternal = new IgnoreHttpRouteInternal(routeTemplate, new HttpRouteValueDictionary(constraints), new StopRoutingHandler());
		routes.Add(routeName, ignoreHttpRouteInternal);
		return ignoreHttpRouteInternal;
	}
}
