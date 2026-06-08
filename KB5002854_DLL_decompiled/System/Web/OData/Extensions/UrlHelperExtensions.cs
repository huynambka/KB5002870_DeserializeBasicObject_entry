using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Routing;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Extensions;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class UrlHelperExtensions
{
	public static string CreateODataLink(this UrlHelper urlHelper, params ODataPathSegment[] segments)
	{
		return urlHelper.CreateODataLink((IList<ODataPathSegment>)segments);
	}

	public static string CreateODataLink(this UrlHelper urlHelper, IList<ODataPathSegment> segments)
	{
		if (urlHelper == null)
		{
			throw Error.ArgumentNull("urlHelper");
		}
		HttpRequestMessage request = urlHelper.Request;
		string routeName = request.ODataProperties().RouteName;
		if (string.IsNullOrEmpty(routeName))
		{
			throw Error.InvalidOperation(SRResources.RequestMustHaveODataRouteName);
		}
		IODataPathHandler pathHandler = request.GetPathHandler();
		return urlHelper.CreateODataLink(routeName, pathHandler, segments);
	}

	public static string CreateODataLink(this UrlHelper urlHelper, string routeName, IODataPathHandler pathHandler, IList<ODataPathSegment> segments)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (urlHelper == null)
		{
			throw Error.ArgumentNull("urlHelper");
		}
		if (pathHandler == null)
		{
			throw Error.ArgumentNull("pathHandler");
		}
		string value = pathHandler.Link(new ODataPath((IEnumerable<ODataPathSegment>)segments));
		HttpRouteValueDictionary val = new HttpRouteValueDictionary();
		((Dictionary<string, object>)(object)val).Add(ODataRouteConstants.ODataPath, (object)value);
		return urlHelper.Link(routeName, (IDictionary<string, object>)val);
	}
}
