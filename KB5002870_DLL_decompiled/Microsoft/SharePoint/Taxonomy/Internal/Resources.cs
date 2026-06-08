using System;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal static class Resources
{
	private static Assembly resourceAssembly = Assembly.Load("Microsoft.SharePoint.Taxonomy.intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");

	private static ResourceManager resourceManager = new ResourceManager("Microsoft.SharePoint.Taxonomy.Strings", resourceAssembly);

	private static ResourceManager resourceBrandStringManager = new ResourceManager("Microsoft.SharePoint.Taxonomy.BrandStrings", resourceAssembly);

	internal static string GetString(string resourceName)
	{
		return resourceManager.GetString(resourceName, Thread.CurrentThread.CurrentUICulture);
	}

	internal static string GetString(string resourceName, int lcid)
	{
		CultureInfo culture = new CultureInfo(lcid);
		return resourceManager.GetString(resourceName, culture);
	}

	internal static string GetBrandString(string resourceName)
	{
		return resourceBrandStringManager.GetString(resourceName, Thread.CurrentThread.CurrentUICulture);
	}

	internal static string GetBrandStringEx(string resourceName, CultureInfo culture)
	{
		return resourceBrandStringManager.GetString(resourceName, culture);
	}

	internal static string GetFormattedString(string resourceName, params object[] args)
	{
		return string.Format(Thread.CurrentThread.CurrentUICulture, GetString(resourceName), args);
	}

	internal static string GetFormattedBrandString(string resourceName, params object[] args)
	{
		return string.Format(Thread.CurrentThread.CurrentUICulture, GetBrandString(resourceName), args);
	}

	internal static string GetStringEx(string resourceName, CultureInfo culture)
	{
		return resourceManager.GetString(resourceName, culture);
	}

	internal static string GetFormattedStringEx(string resourceName, CultureInfo culture, params object[] args)
	{
		return string.Format(culture, GetStringEx(resourceName, culture), args);
	}

	internal static string GetStringEx(ResourceFileType fileType, string fullResourceName)
	{
		string text = null;
		switch (fileType)
		{
		case ResourceFileType.CentralAdmin:
		case ResourceFileType.SiteAdmin:
		case ResourceFileType.Templates:
			return SPUtility.GetLocalizedString(fullResourceName, (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
		case ResourceFileType.Satellite:
			return GetString(fullResourceName);
		default:
			throw new ArgumentOutOfRangeException("fileType");
		}
	}

	internal static string GetStringFromAssembly(string assemblyName, string baseName, string stringId)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		if (executingAssembly != null)
		{
			AssemblyName name = executingAssembly.GetName();
			if (name != null)
			{
				AssemblyName assemblyName2 = new AssemblyName();
				assemblyName2.Name = assemblyName;
				assemblyName2.Version = name.Version;
				assemblyName2.SetPublicKey(name.GetPublicKey());
				assemblyName2.CultureInfo = CultureInfo.InvariantCulture;
				Assembly assembly = Assembly.Load(assemblyName2);
				if (assembly != null)
				{
					ResourceManager resourceManager = new ResourceManager(baseName, assembly);
					if (resourceManager != null)
					{
						return resourceManager.GetString(stringId);
					}
				}
			}
		}
		return null;
	}
}
