using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal static class CoffinUtilities
{
	private static Regex urlRegex = new Regex("/((default|allitems|index)\\.([a-z]+))?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal static string ToString<T>(IEnumerable<T> arr)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (T item in arr)
		{
			stringBuilder.AppendFormat("{0} ", item);
		}
		return stringBuilder.ToString(0, stringBuilder.Length - 1);
	}

	internal static T[] ConvertToArrayOf<T>(string values, char separator)
	{
		List<T> list = new List<T>();
		string[] array = values.Split(separator);
		foreach (string text in array)
		{
			string text2 = text.Trim();
			if (text2.Length > 0)
			{
				list.Add((T)Convert.ChangeType(text2, typeof(T)));
			}
		}
		return list.ToArray();
	}

	internal static string NormalizeUrl(string strUrlSrc)
	{
		string text = strUrlSrc.Trim('"', '\'', ' ').ToLower();
		if (text.IndexOf("://") < 0)
		{
			text = "http://" + text;
		}
		try
		{
			Uri uri = new Uri(text);
			text = uri.ToString();
		}
		catch (UriFormatException)
		{
		}
		if (text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			int num = text.IndexOf('?');
			if (num >= 0)
			{
				int num2 = text.IndexOf('#', num);
				if (num2 >= 0)
				{
					text = text.Remove(num2);
				}
			}
			text = urlRegex.Replace(text, "");
		}
		return text;
	}
}
