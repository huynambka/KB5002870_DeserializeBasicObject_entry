using System;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Threading;

namespace Microsoft.Office.SecureStoreService.Server;

internal static class Resources
{
	private static object syncRoot;

	private static readonly ResourceManager resourceManager;

	public static ResourceManager ResourceManager => resourceManager;

	static Resources()
	{
		syncRoot = new object();
		if (resourceManager != null)
		{
			return;
		}
		lock (syncRoot)
		{
			if (resourceManager == null)
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				AssemblyName assemblyName = new AssemblyName();
				AssemblyName name = executingAssembly.GetName();
				assemblyName.Name = "Microsoft.Office.SecureStoreService.Intl";
				assemblyName.Version = name.Version;
				assemblyName.SetPublicKey(name.GetPublicKey());
				assemblyName.CultureInfo = CultureInfo.InvariantCulture;
				Assembly assembly = Assembly.Load(assemblyName);
				resourceManager = new ResourceManager(name.Name, assembly);
			}
		}
	}

	internal static string GetResourceString(string resourceId, params object[] args)
	{
		if (resourceId == null || resourceId.Length == 0)
		{
			throw new ArgumentNullException("resourceId");
		}
		string text = resourceManager.GetString(resourceId, Thread.CurrentThread.CurrentCulture);
		if (text == null || text.Length == 0)
		{
			throw new ArgumentNullException("resourceId");
		}
		if (args != null)
		{
			return string.Format(Thread.CurrentThread.CurrentCulture, text, args);
		}
		return text;
	}
}
