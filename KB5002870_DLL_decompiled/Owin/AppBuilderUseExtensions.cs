using System;
using System.Threading.Tasks;
using Microsoft.Owin;
using Microsoft.Owin.Extensions;

namespace Owin;

public static class AppBuilderUseExtensions
{
	public static IAppBuilder Use<T>(this IAppBuilder app, params object[] args)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		return app.Use((object)typeof(T), args);
	}

	public static void Run(this IAppBuilder app, Func<IOwinContext, Task> handler)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (handler == null)
		{
			throw new ArgumentNullException("handler");
		}
		app.Use<UseHandlerMiddleware>(new object[1] { handler });
	}

	public static IAppBuilder Use(this IAppBuilder app, Func<IOwinContext, Func<Task>, Task> handler)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (handler == null)
		{
			throw new ArgumentNullException("handler");
		}
		return app.Use<UseHandlerMiddleware>(new object[1] { handler });
	}
}
