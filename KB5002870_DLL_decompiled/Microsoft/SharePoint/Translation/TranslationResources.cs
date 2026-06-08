using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.SharePoint.Translation;

internal static class TranslationResources
{
	private static Assembly assembly = Assembly.Load("Microsoft.SharePoint.Translation.Intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");

	private static ResourceManager resourceManager = new ResourceManager("Microsoft.SharePoint.Translation.Strings", assembly);

	internal static string GetString(string resourceName)
	{
		return GetStringCore(resourceName, CultureInfo.CurrentUICulture);
	}

	internal static string GetStringCore(string resourceName, CultureInfo culture)
	{
		return resourceManager.GetString(resourceName, culture);
	}

	internal static string GetFormattedString(string resourceName, params object[] args)
	{
		return GetFormattedStringCore(resourceName, CultureInfo.CurrentUICulture, args);
	}

	internal static string GetFormattedStringCore(string resourceName, CultureInfo culture, params object[] args)
	{
		return string.Format(culture, GetStringCore(resourceName, culture), args);
	}
}
