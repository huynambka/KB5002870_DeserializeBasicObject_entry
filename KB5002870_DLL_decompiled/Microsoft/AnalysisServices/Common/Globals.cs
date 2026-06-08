using System;

namespace Microsoft.AnalysisServices.Common;

public static class Globals
{
	public const string CustomXMLSchemaCollectionClassTypeGuid = "000CDB0D-0000-0000-C000-000000000046";

	public static string Application_Title { get; set; }

	public static void SetStringResourceCulture()
	{
		SRCommon.Culture = LocaleManager.CurrentUICulture;
	}

	public static bool IsWindows8orHigher()
	{
		if (Environment.OSVersion.Version.Major != 6 || Environment.OSVersion.Version.Minor < 2)
		{
			return Environment.OSVersion.Version.Major >= 7;
		}
		return true;
	}
}
