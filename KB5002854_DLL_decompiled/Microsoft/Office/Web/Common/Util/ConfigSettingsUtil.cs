using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Web;

namespace Microsoft.Office.Web.Common.Util;

public static class ConfigSettingsUtil
{
	private const string NoChromeParamName = "wdnc";

	private const string CoreModeParamName = "core";

	private const string HideHeaderParamName = "hh";

	private const string UIEmbedParamName = "uiembed";

	private const string DynamicGzipCompressionHeaderName = "X-DynamicGzipCompression";

	public static bool ListValueContainsEntry(string settingName, string entry, StringComparison stringComparison = StringComparison.OrdinalIgnoreCase)
	{
		if (!Config.TryGetValue<List<string>>(settingName, out var value))
		{
			return false;
		}
		foreach (string item in value)
		{
			if (item.Equals(entry, stringComparison))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsViewerChromeHidden(NameValueCollection queryString)
	{
		return CheckIsNoChrome(queryString);
	}

	public static bool CheckIsNoChrome(NameValueCollection queryString)
	{
		bool result = false;
		if (Config.GetValue("NoChromeIsEnabled", defaultValue: false))
		{
			result = "1" == queryString["wdnc"] || CheckIsCoreMode(queryString);
		}
		return result;
	}

	public static bool CheckIsCoreMode(NameValueCollection queryString)
	{
		bool result = false;
		if (Config.GetValue("CoreModeIsEnabled", defaultValue: false))
		{
			result = "1" == queryString["core"];
		}
		return result;
	}

	public static bool IsHeaderHidden(NameValueCollection queryString)
	{
		if (!("1" == queryString["hh"]))
		{
			return CheckIsNoChrome(queryString);
		}
		return true;
	}

	public static void MergeDictionaries<TKey, TValue>(Dictionary<TKey, TValue> targetDictionary, Dictionary<TKey, TValue> sourceDictionary)
	{
		foreach (KeyValuePair<TKey, TValue> item in sourceDictionary)
		{
			if (item.Value == null)
			{
				targetDictionary.Remove(item.Key);
			}
			else
			{
				targetDictionary[item.Key] = item.Value;
			}
		}
	}

	public static string GetSessionIdFromCurrentContextItems()
	{
		return GetSessionIdFromContextItems(HttpContext.Current);
	}

	public static string GetSessionIdFromContextItems(HttpContext httpContext)
	{
		object obj;
		if (httpContext != null)
		{
			obj = httpContext.Items["X-UserSessionId"] as string;
			if (obj == null)
			{
				return string.Empty;
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static bool IsGoLocalEnvironment()
	{
		string value = Config.GetValue("WacDatacenterGoLocalUrlPrefixes", string.Empty);
		if (!string.IsNullOrEmpty(value))
		{
			string[] array = value.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			string machineCluster = ServiceInstanceFinder.MachineCluster;
			if (array != null && array.Length != 0 && !string.IsNullOrEmpty(machineCluster))
			{
				return array.Contains(machineCluster, StringComparer.InvariantCultureIgnoreCase);
			}
		}
		return false;
	}

	public static bool IsDynamicGzipEnabledInExcel(NameValueCollection requestHeaders)
	{
		bool flag = Config.GetValue("ExcelDynamicGzipCompressionEnabled", defaultValue: false) && requestHeaders != null && !string.IsNullOrEmpty(requestHeaders["X-DynamicGzipCompression"]) && requestHeaders["X-DynamicGzipCompression"] == "1";
		Log.TraceTag(37835415u, (LogCategory)686, Log.Level.Verbose, "ConfigSettingsUtil.IsDynamicGzipEnabledInExcel: {0}", flag);
		return flag;
	}
}
