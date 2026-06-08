using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;
using Owin;
using Owin.Loader;

namespace Microsoft.Owin.Host.SystemWeb;

internal static class OwinBuilder
{
	internal static bool IsAutomaticAppStartupEnabled
	{
		get
		{
			string text = ConfigurationManager.AppSettings["owin:AutomaticAppStartup"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				return string.Equals("true", text, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	internal static Action<IAppBuilder> GetAppStartup()
	{
		string text = ConfigurationManager.AppSettings["owin:AppStartup"];
		DefaultLoader defaultLoader = new DefaultLoader(new ReferencedAssembliesWrapper());
		IList<string> list = new List<string>();
		Action<IAppBuilder> action = defaultLoader.Load(text ?? string.Empty, list);
		if (action == null)
		{
			throw new EntryPointNotFoundException(Resources.Exception_AppLoderFailure + Environment.NewLine + " - " + string.Join(Environment.NewLine + " - ", list) + (IsAutomaticAppStartupEnabled ? (Environment.NewLine + Resources.Exception_HowToDisableAutoAppStartup) : string.Empty) + Environment.NewLine + Resources.Exception_HowToSpecifyAppStartup);
		}
		return action;
	}

	internal static OwinAppContext Build()
	{
		Action<IAppBuilder> appStartup = GetAppStartup();
		return Build(appStartup);
	}

	internal static OwinAppContext Build(Func<IDictionary<string, object>, Task> app)
	{
		return Build(delegate(IAppBuilder builder)
		{
			builder.Use((object)(Func<object, object>)((object _) => app), new object[0]);
		});
	}

	internal static OwinAppContext Build(Action<IAppBuilder> startup)
	{
		if (startup == null)
		{
			throw new ArgumentNullException("startup");
		}
		OwinAppContext owinAppContext = new OwinAppContext();
		owinAppContext.Initialize(startup);
		return owinAppContext;
	}
}
