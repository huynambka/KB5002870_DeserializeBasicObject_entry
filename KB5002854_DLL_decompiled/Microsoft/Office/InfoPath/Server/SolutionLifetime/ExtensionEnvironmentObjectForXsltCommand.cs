using System;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class ExtensionEnvironmentObjectForXsltCommand
{
	internal ExtensionEnvironmentObjectForXsltCommand()
	{
	}

	public static bool isbrowser()
	{
		return IsBrowserInternal();
	}

	public static bool ismobile()
	{
		return IsMobileInternal();
	}

	internal static bool IsBrowserInternal()
	{
		return GetEnvironment().IsBrowser;
	}

	internal static bool IsMobileInternal()
	{
		return GetEnvironment().IsMobile;
	}

	private static Environment GetEnvironment()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		ApplicationHost.EnsureApplication();
		Application val = (Application)AppDomain.CurrentDomain.GetData("ServerApplication");
		return val.Environment;
	}
}
