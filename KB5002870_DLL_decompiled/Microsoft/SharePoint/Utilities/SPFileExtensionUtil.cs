using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

internal static class SPFileExtensionUtil
{
	public const int MaximumNumOfStoredExtensions = 1024;

	public const int MaximumExtensionLength = 128;

	public static bool IsValidFileType(string str)
	{
		return Regex.IsMatch(str, "^[a-zA-Z0-9_~-]+$", RegexOptions.Compiled);
	}

	public static string NormalizeFileType(string str)
	{
		string text = str.TrimStart('.');
		return text.ToLower(CultureInfo.InvariantCulture);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static void ValidateInputExtension(string extension)
	{
		bool flag = true;
		string message = string.Empty;
		if (extension.Length > 128)
		{
			flag = false;
			message = SPResource.GetString("BlockedTypeTooLong", extension.Length, 128);
		}
		if (!IsValidFileType(extension))
		{
			flag = false;
			message = SPResource.GetString("BlockedTypeInvalid");
		}
		if (!flag)
		{
			throw new ArgumentException(message);
		}
	}

	public static List<string> GetDefaultWebFileExtensionList()
	{
		List<string> list = new List<string>();
		list.Add("aspx");
		list.Add("master");
		list.Add("xap");
		list.Add("swf");
		list.Add("jar");
		list.Add("asmx");
		list.Add("ascx");
		list.Add("xsf");
		list.Add("htc");
		return list;
	}
}
