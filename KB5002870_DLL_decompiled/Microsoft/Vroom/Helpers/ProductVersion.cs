using System;
using System.Diagnostics;
using System.Reflection;

namespace Microsoft.Vroom.Helpers;

public static class ProductVersion
{
	private static readonly Lazy<string> LazyVersion = new Lazy<string>(delegate
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		if (executingAssembly.Location != null)
		{
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(executingAssembly.Location);
			return versionInfo.ProductVersion;
		}
		return string.Empty;
	});

	public static string Get()
	{
		return LazyVersion.Value;
	}
}
