using System;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Threading;

namespace Microsoft.Office.Server.PowerPoint.Resources;

internal static class ResourceManager
{
	private const string ResourceAssemblyFullName = "Microsoft.Office.Server.PowerPoint.Intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	private const string ResourceRootName = "Microsoft.Office.Server.PowerPoint";

	private static Assembly resourceAssembly = Assembly.Load("Microsoft.Office.Server.PowerPoint.Intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");

	private static System.Resources.ResourceManager resourceManager = new System.Resources.ResourceManager("Microsoft.Office.Server.PowerPoint", resourceAssembly);

	public static string GetString(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		return resourceManager.GetString(name);
	}

	public static string GetString(string name, params object[] arguments)
	{
		string format = GetString(name);
		return string.Format(Thread.CurrentThread.CurrentCulture, format, arguments);
	}

	public static string GetStringForSpecifiedCulture(string name, CultureInfo cultureInfo)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		return resourceManager.GetString(name, cultureInfo);
	}
}
