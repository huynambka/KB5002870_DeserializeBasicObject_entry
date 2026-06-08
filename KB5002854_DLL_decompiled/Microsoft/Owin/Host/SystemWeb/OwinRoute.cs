using System;
using System.Web;
using System.Web.Routing;

namespace Microsoft.Owin.Host.SystemWeb;

internal sealed class OwinRoute : RouteBase
{
	private readonly string _pathBase;

	private readonly Func<OwinAppContext> _appAccessor;

	internal OwinRoute(string pathBase, Func<OwinAppContext> appAccessor)
	{
		_pathBase = Utils.NormalizePath(HttpRuntime.AppDomainAppVirtualPath) + Utils.NormalizePath(pathBase);
		_appAccessor = appAccessor;
	}

	public override RouteData GetRouteData(HttpContextBase httpContext)
	{
		if (httpContext == null)
		{
			throw new ArgumentNullException("httpContext");
		}
		string text = httpContext.Request.CurrentExecutionFilePath + httpContext.Request.PathInfo;
		int length = text.Length;
		int length2 = _pathBase.Length;
		if (length < length2)
		{
			return null;
		}
		if (length > length2 && text[length2] != '/')
		{
			return null;
		}
		if (!text.StartsWith(_pathBase, StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return new RouteData(this, new OwinRouteHandler(_pathBase, text.Substring(length2), _appAccessor));
	}

	public override VirtualPathData GetVirtualPath(RequestContext requestContext, RouteValueDictionary values)
	{
		return null;
	}
}
