using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal static class SPRequestManagementUtility
{
	private const char RangeUnitSplit = '=';

	private static readonly char[] RangeValueSplit = new char[1] { ',' };

	private static readonly char[] RangeLengthSplit = new char[1] { '-' };

	private static readonly char[] HttpTrimCharacters = new char[6] { '\t', '\n', '\v', '\f', '\r', ' ' };

	internal static IEnumerable<SPRangeHeaderValue> ParseRangeHeader(string[] inputValues)
	{
		try
		{
			foreach (string rangeValue in inputValues)
			{
				string[] ranges = rangeValue.Split(RangeValueSplit, StringSplitOptions.None);
				try
				{
					string[] array = ranges;
					foreach (string range in array)
					{
						int tokenIndex = range.IndexOf('=');
						if (tokenIndex <= 0)
						{
							continue;
						}
						SPRangeHeaderValue value = new SPRangeHeaderValue
						{
							Unit = range.Substring(0, tokenIndex)
						};
						string splitValue = range.Substring(tokenIndex + 1);
						string[] split = splitValue.Split(RangeLengthSplit, StringSplitOptions.None);
						if (split.Length == 2)
						{
							long length = 0L;
							if (split[0].Length != 0 && long.TryParse(split[0], out length) && length >= 0)
							{
								value.Start = length;
							}
							if (split[1].Length != 0 && long.TryParse(split[1], out length) && length >= 0)
							{
								value.End = length;
							}
							yield return value;
						}
					}
				}
				finally
				{
				}
			}
		}
		finally
		{
		}
	}

	internal static string TrimHeaderValue(string value)
	{
		return value.Trim(HttpTrimCharacters);
	}

	internal static WebHeaderCollection GetWebHeaderFromNameValue(NameValueCollection from)
	{
		WebHeaderCollection webHeaderCollection = new WebHeaderCollection();
		for (int i = 0; i < from.Count; i++)
		{
			string key = from.GetKey(i);
			string[] values = from.GetValues(i);
			if (values != null)
			{
				for (int j = 0; j < values.Length; j++)
				{
					if (ContainsBadHeaderCharacters(values[j]))
					{
						ULS.SendTraceTag(2176155u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Header '{0}' contains invalid character with value '{1}'", key, values[j]);
					}
					else
					{
						webHeaderCollection.Add(key, values[j]);
					}
				}
			}
			else
			{
				webHeaderCollection.Add(key, null);
			}
		}
		return webHeaderCollection;
	}

	internal static bool ContainsBadHeaderCharacters(string headerValue)
	{
		if (!string.IsNullOrEmpty(headerValue))
		{
			headerValue = TrimHeaderValue(headerValue);
			int num = 0;
			for (int i = 0; i < headerValue.Length; i++)
			{
				char c = (char)(0xFF & headerValue[i]);
				switch (num)
				{
				case 0:
					if (c == '\r')
					{
						num = 1;
					}
					else if (c == '\n')
					{
						num = 2;
					}
					else if (c == '\u007f' || (c < ' ' && c != '\t'))
					{
						return true;
					}
					break;
				case 1:
					if (c != '\n')
					{
						return true;
					}
					num = 2;
					break;
				case 2:
					if (c != ' ' && c != '\t')
					{
						return true;
					}
					num = 0;
					break;
				}
			}
			if (num != 0)
			{
				return true;
			}
		}
		return false;
	}
}
