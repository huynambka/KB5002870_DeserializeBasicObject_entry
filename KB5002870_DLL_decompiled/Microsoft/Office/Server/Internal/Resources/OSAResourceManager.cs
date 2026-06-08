using System.Globalization;
using System.Web;

namespace Microsoft.Office.Server.Internal.Resources;

internal static class OSAResourceManager
{
	private const string ResourceObjectName = "OfficeServerAdmin";

	internal static string GetString(string resourceName)
	{
		return GetString(resourceName, CultureInfo.CurrentUICulture);
	}

	internal static string GetString(string resourceName, CultureInfo cultureInfo)
	{
		return (string)HttpContext.GetGlobalResourceObject("OfficeServerAdmin", resourceName, cultureInfo);
	}
}
