using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.Instrumentation.Utilities;

internal class HeaderFilter
{
	private Dictionary<string, HeaderFilterProperty> exactMatchingFilters = new Dictionary<string, HeaderFilterProperty>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, HeaderFilterProperty> prefixFilters = new Dictionary<string, HeaderFilterProperty>(StringComparer.OrdinalIgnoreCase);

	internal HeaderFilter()
	{
	}

	internal void Add(string headerName, HeaderMatchingFlag matchingFlag, bool isPii, HeaderLoggingLevel loggingLevel)
	{
		HeaderFilterProperty value = new HeaderFilterProperty(isPii, loggingLevel);
		if (exactMatchingFilters.ContainsKey(headerName))
		{
			exactMatchingFilters.Remove(headerName);
		}
		if (prefixFilters.ContainsKey(headerName))
		{
			prefixFilters.Remove(headerName);
		}
		switch (matchingFlag)
		{
		case HeaderMatchingFlag.ExactMatch:
			exactMatchingFilters.Add(headerName, value);
			break;
		case HeaderMatchingFlag.Prefix:
			prefixFilters.Add(headerName, value);
			break;
		}
	}

	internal HeaderFilterProperty GetHeaderFilterProperty(string headerName)
	{
		if (exactMatchingFilters.ContainsKey(headerName))
		{
			return exactMatchingFilters[headerName];
		}
		foreach (string key in prefixFilters.Keys)
		{
			if (headerName.StartsWith(key, StringComparison.OrdinalIgnoreCase))
			{
				return prefixFilters[key];
			}
		}
		return null;
	}

	internal List<string[]> InitializeHeaders(NameValueCollection headers)
	{
		if (headers == null || headers.Count == 0)
		{
			return null;
		}
		List<string[]> list = new List<string[]>();
		for (int i = 0; i < headers.Count; i++)
		{
			string key = headers.GetKey(i);
			HeaderFilterProperty headerFilterProperty = GetHeaderFilterProperty(key);
			if (headerFilterProperty == null || headerFilterProperty.LoggingLevel == HeaderLoggingLevel.NameOnly)
			{
				list.Add(new string[2] { key, null });
			}
			else if (headerFilterProperty.LoggingLevel == HeaderLoggingLevel.NameAndValue)
			{
				string[] values = headers.GetValues(i);
				foreach (string text in values)
				{
					list.Add(new string[2] { key, text });
				}
			}
		}
		return list;
	}
}
