using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http.Routing;

namespace System.Web.OData.Routing;

public class ODataRoute : HttpRoute
{
	private static readonly string _escapedHashMark = Uri.HexEscape('#');

	private static readonly string _escapedQuestionMark = Uri.HexEscape('?');

	private bool _canGenerateDirectLink;

	public string RoutePrefix { get; private set; }

	public ODataPathRouteConstraint PathRouteConstraint { get; private set; }

	public IHttpRouteConstraint RouteConstraint { get; private set; }

	internal bool CanGenerateDirectLink => _canGenerateDirectLink;

	public ODataRoute(string routePrefix, ODataPathRouteConstraint pathConstraint)
		: this(routePrefix, (IHttpRouteConstraint)(object)pathConstraint, null, null, null, null)
	{
	}

	public ODataRoute(string routePrefix, IHttpRouteConstraint routeConstraint)
		: this(routePrefix, routeConstraint, null, null, null, null)
	{
	}

	public ODataRoute(string routePrefix, ODataPathRouteConstraint pathConstraint, HttpRouteValueDictionary defaults, HttpRouteValueDictionary constraints, HttpRouteValueDictionary dataTokens, HttpMessageHandler handler)
		: this(routePrefix, (IHttpRouteConstraint)(object)pathConstraint, defaults, constraints, dataTokens, handler)
	{
	}

	public ODataRoute(string routePrefix, IHttpRouteConstraint routeConstraint, HttpRouteValueDictionary defaults, HttpRouteValueDictionary constraints, HttpRouteValueDictionary dataTokens, HttpMessageHandler handler)
		: base(GetRouteTemplate(routePrefix), defaults, constraints, dataTokens, handler)
	{
		RoutePrefix = routePrefix;
		PathRouteConstraint = routeConstraint as ODataPathRouteConstraint;
		RouteConstraint = routeConstraint;
		_canGenerateDirectLink = routePrefix == null || routePrefix.IndexOf('{') == -1;
		if (routeConstraint != null)
		{
			((HttpRoute)this).Constraints.Add(ODataRouteConstants.ConstraintName, routeConstraint);
		}
		((HttpRoute)this).Constraints.Add(ODataRouteConstants.VersionConstraintName, new ODataVersionConstraint());
	}

	public override IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, IDictionary<string, object> values)
	{
		if (values != null && values.Keys.Contains(HttpRoute.HttpRouteKey, StringComparer.OrdinalIgnoreCase) && values.TryGetValue(ODataRouteConstants.ODataPath, out var value) && value is string odataPath)
		{
			if (!_canGenerateDirectLink)
			{
				return ((HttpRoute)this).GetVirtualPath(request, values);
			}
			return (IHttpVirtualPathData)(object)GenerateLinkDirectly(odataPath);
		}
		return null;
	}

	[Obsolete("The version constraint is relaxed by default")]
	public ODataRoute HasRelaxedODataVersionConstraint()
	{
		return SetODataVersionConstraint(isRelaxedMatch: true);
	}

	private ODataRoute SetODataVersionConstraint(bool isRelaxedMatch)
	{
		if (((HttpRoute)this).Constraints.TryGetValue(ODataRouteConstants.VersionConstraintName, out var value))
		{
			((ODataVersionConstraint)value).IsRelaxedMatch = isRelaxedMatch;
		}
		return this;
	}

	internal HttpVirtualPathData GenerateLinkDirectly(string odataPath)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		string str = CombinePathSegments(RoutePrefix, odataPath);
		str = UriEncode(str);
		return new HttpVirtualPathData((IHttpRoute)(object)this, str);
	}

	private static string GetRouteTemplate(string prefix)
	{
		if (!string.IsNullOrEmpty(prefix))
		{
			return prefix + '/' + ODataRouteConstants.ODataPathTemplate;
		}
		return ODataRouteConstants.ODataPathTemplate;
	}

	private static string CombinePathSegments(string routePrefix, string odataPath)
	{
		if (string.IsNullOrEmpty(routePrefix))
		{
			return odataPath;
		}
		if (!string.IsNullOrEmpty(odataPath))
		{
			return routePrefix + '/' + odataPath;
		}
		return routePrefix;
	}

	private static string UriEncode(string str)
	{
		string text = Uri.EscapeUriString(str);
		text = text.Replace("#", _escapedHashMark);
		return text.Replace("?", _escapedQuestionMark);
	}
}
