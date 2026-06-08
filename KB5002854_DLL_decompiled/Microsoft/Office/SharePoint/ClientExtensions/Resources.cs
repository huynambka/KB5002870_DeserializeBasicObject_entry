using System.Globalization;
using System.Reflection;
using System.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.SharePoint.ClientExtensions;

internal static class Resources
{
	private static object syncRoot;

	private static ResourceManager resourceManager;

	public static ResourceManager ResourceManager
	{
		get
		{
			if (resourceManager == null)
			{
				lock (syncRoot)
				{
					if (resourceManager == null)
					{
						Assembly executingAssembly = Assembly.GetExecutingAssembly();
						AssemblyName assemblyName = new AssemblyName();
						AssemblyName name = executingAssembly.GetName();
						assemblyName.Name = name.Name + ".Intl";
						assemblyName.Version = name.Version;
						assemblyName.SetPublicKey(name.GetPublicKey());
						assemblyName.CultureInfo = CultureInfo.InvariantCulture;
						Assembly assembly = Assembly.Load(assemblyName);
						resourceManager = new ResourceManager(name.Name, assembly);
					}
				}
			}
			return resourceManager;
		}
	}

	static Resources()
	{
		syncRoot = new object();
	}

	public static string GetVersionedString15(string name)
	{
		return GetVersionedString15(SPUtility.ContextCompatibilityLevel, name);
	}

	public static string GetVersionedString15(SPSite site, string name)
	{
		return GetVersionedString15(site.CompatibilityLevel, name);
	}

	private static string GetVersionedString15(int compatibilityLevel, string name)
	{
		if (compatibilityLevel >= 15)
		{
			name += "_15";
		}
		return ResourceManager.GetString(name);
	}
}
