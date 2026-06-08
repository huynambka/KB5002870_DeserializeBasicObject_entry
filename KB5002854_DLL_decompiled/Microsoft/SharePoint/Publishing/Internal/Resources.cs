using System;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class Resources
{
	private static Assembly resourceAssembly = Assembly.Load("Microsoft.SharePoint.Publishing.intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");

	private static SPResourceManager resourceManager = new SPResourceManager("Microsoft.SharePoint.Publishing.Strings", resourceAssembly);

	private static SPResourceManager resourceBrandStringManager = new SPResourceManager("Microsoft.SharePoint.Publishing.BrandStrings", resourceAssembly);

	private static Assembly resourceAssemblyDM = Assembly.Load("Microsoft.Office.DocumentManagement.intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");

	private static SPResourceManager resourceManagerDM = new SPResourceManager("Microsoft.Office.DocumentManagement.Intl", resourceAssemblyDM);

	internal static string GetString(string resourceName)
	{
		return ((ResourceManager)(object)resourceManager).GetString(resourceName, Thread.CurrentThread.CurrentUICulture);
	}

	internal static string GetBrandString(string resourceName)
	{
		return ((ResourceManager)(object)resourceBrandStringManager).GetString(resourceName, Thread.CurrentThread.CurrentUICulture);
	}

	internal static string GetBrandStringEx(string resourceName, CultureInfo culture)
	{
		return ((ResourceManager)(object)resourceBrandStringManager).GetString(resourceName, culture);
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
		return ((ResourceManager)(object)resourceManager).GetString(resourceName, culture);
	}

	internal static string GetFormattedStringEx(string resourceName, CultureInfo culture, params object[] args)
	{
		return string.Format(culture, GetStringEx(resourceName, culture), args);
	}

	internal static string GetString(ResourceFileType fileType, string shortResourceName)
	{
		return GetString(fileType, shortResourceName, useUICulture: true);
	}

	internal static string GetString(ResourceFileType fileType, string shortResourceName, bool useUICulture)
	{
		if (useUICulture)
		{
			return ServerResources.GetString(fileType, shortResourceName, CultureInfo.CurrentUICulture);
		}
		return ServerResources.GetString(fileType, shortResourceName, CultureInfo.CurrentCulture);
	}

	internal static string GetStringEx(ResourceFileType fileType, string fullResourceName)
	{
		string text = null;
		switch (fileType)
		{
		case ResourceFileType.CentralAdmin:
		case ResourceFileType.SiteAdmin:
		case ResourceFileType.Templates:
		case ResourceFileType.STSTemplate:
		case ResourceFileType.SearchAdmin:
			return SPUtility.GetLocalizedString(fullResourceName, (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
		case ResourceFileType.Satellite:
			return GetString(fullResourceName);
		default:
			throw new ArgumentOutOfRangeException("fileType");
		}
	}

	internal static string GetStringExViaSPUtility(string fullResourceName)
	{
		return SPUtility.GetLocalizedString(fullResourceName, (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
	}

	internal static string GetStringFromAssembly(string assemblyName, string baseName, string stringId)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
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
					SPResourceManager val = new SPResourceManager(baseName, assembly);
					if (val != null)
					{
						return ((ResourceManager)(object)val).GetString(stringId);
					}
				}
			}
		}
		return null;
	}

	internal static string GetDocumentManagementString(string resourceName)
	{
		return ((ResourceManager)(object)resourceManagerDM).GetString(resourceName, Thread.CurrentThread.CurrentUICulture);
	}
}
