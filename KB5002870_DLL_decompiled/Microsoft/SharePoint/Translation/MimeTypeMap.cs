using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Translation;

internal static class MimeTypeMap
{
	private static Dictionary<string, string> mimeTypeMap;

	private static string defaultMimeType = "text/plain";

	internal static string GetMimeTypeFromFile(SPFile file)
	{
		if (mimeTypeMap == null)
		{
			GenerateMimeMap();
		}
		string name = file.Name;
		int num = name.LastIndexOf('.');
		if (num == -1)
		{
			return defaultMimeType;
		}
		string text = name.Substring(num).ToUpperInvariant();
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1639010u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "MimeTypeMap.GetMimeTypeFromFile: File has empty or null extension, assuming default.  (File: {0}, Extension: {1}, Default: {2})", name, text, defaultMimeType);
			string text2 = defaultMimeType;
		}
		try
		{
			return mimeTypeMap[text];
		}
		catch (KeyNotFoundException)
		{
			ULS.SendTraceTag(1639011u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "MimeTypeMap.GetMimeTypeFromFile: File has unknown extension, assuming default.  (File: {0}, Extension: {1}, Default: {2})", name, text, defaultMimeType);
			return defaultMimeType;
		}
	}

	private static void GenerateMimeMap()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		mimeTypeMap = new Dictionary<string, string>();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			ServerManager val = new ServerManager();
			try
			{
				Configuration applicationHostConfiguration = val.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent");
				ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
				foreach (ConfigurationElement item in (ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection)
				{
					string text = (string)item.GetAttribute("fileExtension").Value;
					string value = (string)item.GetAttribute("mimeType").Value;
					mimeTypeMap.Add(text.ToUpperInvariant(), value);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}
}
