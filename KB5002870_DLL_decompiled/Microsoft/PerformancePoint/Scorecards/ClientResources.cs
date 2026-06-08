using System;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.PerformancePoint.Scorecards;

public static class ClientResources
{
	private static ResourceManager _stringResources;

	private static string RMGetString(string name, CultureInfo uiCulture)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (_stringResources == null)
		{
			_stringResources = new ResourceManager("Microsoft.PerformancePoint.Scorecards.ppsma.client", Assembly.GetExecutingAssembly());
		}
		string text = _stringResources.GetString(name, uiCulture);
		if (text == null)
		{
			throw new ArgumentNullException("name");
		}
		return text;
	}

	public static string GetString(string name)
	{
		if (ServerGlobalResources.IsEnabled)
		{
			return ServerGlobalResources.GetString("ppsma.Client", name);
		}
		return RMGetString(name, CultureInfo.CurrentUICulture);
	}

	public static string GetStringUICulture(string name, CultureInfo uiCulture)
	{
		if (ServerGlobalResources.IsEnabled)
		{
			return ServerGlobalResources.GetStringUICulture("ppsma.Client", name, uiCulture);
		}
		return RMGetString(name, uiCulture);
	}
}
