using System.Collections.Generic;
using System.Net.Http;

namespace System.Web.Http.Routing;

public interface IHttpRoute
{
	string RouteTemplate { get; }

	IDictionary<string, object> Defaults { get; }

	IDictionary<string, object> Constraints { get; }

	IDictionary<string, object> DataTokens { get; }

	HttpMessageHandler Handler { get; }

	IHttpRouteData GetRouteData(string virtualPathRoot, HttpRequestMessage request);

	IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, IDictionary<string, object> values);
}
