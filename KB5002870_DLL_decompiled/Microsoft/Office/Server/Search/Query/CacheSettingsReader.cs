using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal static class CacheSettingsReader
{
	private const string SearchResultsCacheEnabled = "SearchResultsCacheEnabled";

	private const string SearchResultsCacheTimeToLiveInSeconds = "SearchResultsCacheTTLinSeconds";

	private const string SearchResultsCacheKeyPrefix = "SearchResultsCacheKeyPrefix";

	internal static string CacheKeyPrefix(SPWebApplication webApp)
	{
		string text = string.Empty;
		if ((SPPersistedObject)(object)webApp != (SPPersistedObject)null)
		{
			text = ((SPPersistedObject)webApp).Properties["SearchResultsCacheKeyPrefix"] as string;
			if (text == null)
			{
				text = string.Empty;
			}
		}
		return text;
	}

	internal static bool IsEnabled(SPWebApplication webApp)
	{
		bool result = true;
		bool flag = false;
		object obj = ((SPPersistedObject)webApp).Properties["SearchResultsCacheEnabled"];
		if (obj != null)
		{
			switch (Convert.GetTypeCode(obj))
			{
			case TypeCode.String:
			{
				string stringFromObject = GetStringFromObject(obj);
				if (!string.IsNullOrEmpty(stringFromObject))
				{
					flag = bool.TryParse(stringFromObject, out result);
					result = flag && result;
				}
				break;
			}
			case TypeCode.Boolean:
				result = (bool)obj;
				break;
			}
		}
		return result;
	}

	internal static TimeSpan TimeToLive(SPWebApplication webApp)
	{
		int num = 0;
		TimeSpan result = TimeSpan.MinValue;
		bool flag = false;
		object obj = ((SPPersistedObject)webApp).Properties["SearchResultsCacheTTLinSeconds"];
		if (obj != null)
		{
			switch (Convert.GetTypeCode(obj))
			{
			case TypeCode.String:
			{
				string text = obj as string;
				if (!string.IsNullOrEmpty(text))
				{
					int result2 = 0;
					if (int.TryParse(text, out result2))
					{
						num = result2;
					}
				}
				break;
			}
			case TypeCode.Int32:
				num = (int)obj;
				break;
			}
			if (num != 0)
			{
				result = TimeSpan.FromSeconds(num);
			}
		}
		return result;
	}

	internal static string GetStringFromObject(object strObj)
	{
		string text = strObj as string;
		if (text == null)
		{
			text = strObj as string;
		}
		return text;
	}
}
