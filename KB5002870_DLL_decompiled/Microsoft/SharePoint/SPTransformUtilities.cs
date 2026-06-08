using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.HtmlTrans;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Obsolete("This class is obsolete.", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPTransformUtilities
{
	[Obsolete("This member is obsolete.", false)]
	public static BrowserType GetBrowserType(string userAgent)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		switch (Regex.Match(userAgent, "^\\s*([\\w\\/\\s]+)").ToString())
		{
		case "Mozilla/4":
			return (BrowserType)1;
		case "Mozilla/1":
		case "Mozilla/2":
		case "Mozilla/3":
			return (BrowserType)0;
		default:
			return (BrowserType)1;
		}
	}

	[Obsolete("This member is obsolete.", false)]
	public static SPTransformCacheType GetCacheType(string userAgent)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		SPTransformCacheType result = SPTransformCacheType.IE3;
		BrowserType browserType = GetBrowserType(userAgent);
		switch ((int)browserType)
		{
		case 0:
			result = SPTransformCacheType.IE3;
			break;
		case 1:
			result = SPTransformCacheType.IE4;
			break;
		case 2:
			throw new Exception("Unknown cache type");
		}
		return result;
	}

	[Obsolete("This member is obsolete.", false)]
	public static string GenerateTaskName(string originalFile, BrowserType bt)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Expected I4, but got Unknown
		return originalFile + ((int)bt).ToString(NumberFormatInfo.InvariantInfo) + "htmltrans";
	}

	public static string GenerateTaskName(string originalFile)
	{
		return originalFile + "doctrans";
	}
}
