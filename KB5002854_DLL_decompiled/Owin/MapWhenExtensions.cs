using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Owin;
using Microsoft.Owin.Mapping;

namespace Owin;

public static class MapWhenExtensions
{
	public static IAppBuilder MapWhen(this IAppBuilder app, Func<IOwinContext, bool> predicate, Action<IAppBuilder> configuration)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (predicate == null)
		{
			throw new ArgumentNullException("predicate");
		}
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		MapWhenOptions mapWhenOptions = new MapWhenOptions();
		mapWhenOptions.Predicate = predicate;
		MapWhenOptions mapWhenOptions2 = mapWhenOptions;
		IAppBuilder result = app.Use<MapWhenMiddleware>(new object[1] { mapWhenOptions2 });
		IAppBuilder val = app.New();
		configuration(val);
		mapWhenOptions2.Branch = (Func<IDictionary<string, object>, Task>)val.Build(typeof(Func<IDictionary<string, object>, Task>));
		return result;
	}

	public static IAppBuilder MapWhenAsync(this IAppBuilder app, Func<IOwinContext, Task<bool>> predicate, Action<IAppBuilder> configuration)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (predicate == null)
		{
			throw new ArgumentNullException("predicate");
		}
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		MapWhenOptions mapWhenOptions = new MapWhenOptions();
		mapWhenOptions.PredicateAsync = predicate;
		MapWhenOptions mapWhenOptions2 = mapWhenOptions;
		IAppBuilder result = app.Use<MapWhenMiddleware>(new object[1] { mapWhenOptions2 });
		IAppBuilder val = app.New();
		configuration(val);
		mapWhenOptions2.Branch = (Func<IDictionary<string, object>, Task>)val.Build(typeof(Func<IDictionary<string, object>, Task>));
		return result;
	}
}
