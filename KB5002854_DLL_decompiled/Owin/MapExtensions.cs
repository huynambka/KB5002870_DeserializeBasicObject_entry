using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Owin;
using Microsoft.Owin.Mapping;

namespace Owin;

public static class MapExtensions
{
	public static IAppBuilder Map(this IAppBuilder app, string pathMatch, Action<IAppBuilder> configuration)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (pathMatch == null)
		{
			throw new ArgumentNullException("pathMatch");
		}
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		if (!string.IsNullOrEmpty(pathMatch) && pathMatch.EndsWith("/", StringComparison.Ordinal))
		{
			throw new ArgumentException(Resources.Exception_PathMustNotEndWithSlash, "pathMatch");
		}
		return app.Map(new PathString(pathMatch), configuration);
	}

	public static IAppBuilder Map(this IAppBuilder app, PathString pathMatch, Action<IAppBuilder> configuration)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		if (pathMatch.HasValue && pathMatch.Value.EndsWith("/", StringComparison.Ordinal))
		{
			throw new ArgumentException(Resources.Exception_PathMustNotEndWithSlash, "pathMatch");
		}
		MapOptions mapOptions = new MapOptions();
		mapOptions.PathMatch = pathMatch;
		MapOptions mapOptions2 = mapOptions;
		IAppBuilder result = app.Use<MapMiddleware>(new object[1] { mapOptions2 });
		IAppBuilder val = app.New();
		configuration(val);
		mapOptions2.Branch = (Func<IDictionary<string, object>, Task>)val.Build(typeof(Func<IDictionary<string, object>, Task>));
		return result;
	}
}
