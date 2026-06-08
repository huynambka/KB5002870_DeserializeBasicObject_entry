using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

internal static class SPMobileChoiceParser
{
	internal static string ToViewText(string str, int limit)
	{
		if (string.IsNullOrEmpty(str))
		{
			return string.Empty;
		}
		return SPMobileUtility.GetEllipsisString(str, limit);
	}

	internal static string ToDisplayText(string str, int limit)
	{
		if (string.IsNullOrEmpty(str))
		{
			return string.Empty;
		}
		if (limit > 0)
		{
			string text = "; ";
			int num = IndexOfNthOccurrence(str, text, limit);
			if (num != -1)
			{
				string text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileEllipsisSymbol");
				return str.Remove(num + text.Length) + text2;
			}
		}
		return str;
	}

	internal static int IndexOfNthOccurrence(string source, string targetString, int n)
	{
		int num = -1;
		if (!string.IsNullOrEmpty(source))
		{
			StringComparison comparisonType = StringComparison.Ordinal;
			num = source.IndexOf(targetString, 0, comparisonType);
			for (int i = 1; i < n; i++)
			{
				if (num == -1)
				{
					break;
				}
				num = source.IndexOf(targetString, num + targetString.Length, comparisonType);
			}
		}
		return num;
	}

	internal static string Parse(string str, int textLimit)
	{
		if (!string.IsNullOrEmpty(str))
		{
			string text = ";#";
			int num = str.IndexOf(text, StringComparison.Ordinal);
			if (num == -1)
			{
				return SPMobileUtility.GetEllipsisString(str, textLimit);
			}
			string text2 = "; ";
			string[] separator = new string[1] { text };
			StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
			if (!str.EndsWith(text, StringComparison.Ordinal))
			{
				int num2 = 3;
				string[] array = str.Split(separator, num2, options);
				if (array.Length == num2)
				{
					return Parse(array[1], textLimit) + text2 + Parse(array[2], textLimit);
				}
				if (array.Length == num2 - 1)
				{
					return Parse(array[1], textLimit);
				}
			}
			else if (num == 0)
			{
				int num3 = 2;
				string[] array2 = str.Split(separator, num3, options);
				if (array2.Length == num3)
				{
					return Parse(array2[0], textLimit) + text2 + Parse(text + array2[1], textLimit);
				}
				if (array2.Length == num3 - 1)
				{
					return Parse(array2[0], textLimit);
				}
			}
		}
		return string.Empty;
	}
}
