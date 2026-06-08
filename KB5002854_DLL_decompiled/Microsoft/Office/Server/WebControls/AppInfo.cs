using System;
using System.Configuration;
using System.Globalization;
using System.Security.Permissions;

namespace Microsoft.Office.Server.WebControls;

internal class AppInfo
{
	public const string WebConfigValueNamePrefix = "SPS-";

	[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
	public static string GetWebConfigEntry(string strConfigEntryName)
	{
		return ConfigurationManager.AppSettings["SPS-" + strConfigEntryName];
	}

	public static int GetWebConfigEntryAsInt(string strConfigEntryName, int nDefaultValue)
	{
		int result = nDefaultValue;
		try
		{
			string webConfigEntry = GetWebConfigEntry(strConfigEntryName);
			if (webConfigEntry != null && webConfigEntry.Length > 0)
			{
				result = int.Parse(webConfigEntry, NumberFormatInfo.InvariantInfo);
			}
		}
		catch (Exception)
		{
			result = nDefaultValue;
		}
		return result;
	}

	public static int GetWebConfigEntryAsPositiveInt(string strConfigEntryName, int nDefaultValue)
	{
		int webConfigEntryAsInt = GetWebConfigEntryAsInt(strConfigEntryName, nDefaultValue);
		if (webConfigEntryAsInt < 0)
		{
			return nDefaultValue;
		}
		return webConfigEntryAsInt;
	}
}
