using System.Text.RegularExpressions;

namespace Microsoft.Office.Access.Services;

public static class EncodeSpacesInStringUtility
{
	public const string ReplaceString = " ";

	public const string EncodingChar = "_";

	public const string EncodingCharEncoded = "__";

	public const string ReplaceStringEncoding = "_s_";

	public static string EncodeSpacesInString(string str)
	{
		if (SharedHelper.IsStringNullOrEmpty(str))
		{
			return "";
		}
		str = StringReplace(str, "_", "__");
		str = StringReplace(str, " ", "_s_");
		return str;
	}

	public static string DecodeSpacesInString(string str)
	{
		if (SharedHelper.IsStringNullOrEmpty(str))
		{
			return "";
		}
		string text = "";
		int num = 0;
		while (num < str.Length)
		{
			string subString = GetSubString(str, num, num + 1);
			if (subString == "_")
			{
				if (num + "__".Length <= str.Length && GetSubString(str, num, num + "__".Length) == "__")
				{
					text += "_";
					num += "__".Length;
					continue;
				}
				if (num + "_s_".Length > str.Length || !(GetSubString(str, num, num + "_s_".Length) == "_s_"))
				{
					return null;
				}
				text += " ";
				num += "_s_".Length;
			}
			else
			{
				if (!(subString != " "))
				{
					return null;
				}
				text += subString;
				num++;
			}
		}
		return text;
	}

	public static string NormalizeString(string str)
	{
		if (SharedHelper.IsStringNullOrEmpty(str))
		{
			return "";
		}
		string text = "";
		if (!IsValidFirstJavascriptFunctionCharacter(str))
		{
			text += "_";
		}
		for (int i = 0; i < str.Length; i++)
		{
			string subString = GetSubString(str, i, i + 1);
			if (!IsValidJavascriptFunctionString(subString))
			{
				object obj = text;
				text = string.Concat(obj, "_", GetCharCode(subString), "_");
			}
			else
			{
				text += subString;
			}
		}
		return text;
	}

	private static bool IsValidFirstJavascriptFunctionCharacter(string str)
	{
		str = GetSubString(str, 0, 1);
		if (!IsValidJavascriptFunctionString(str))
		{
			return false;
		}
		return !IsFirstCharacterADigit(str);
	}

	private static string StringReplace(string str, string oldValue, string newValue)
	{
		return str.Replace(oldValue, newValue);
	}

	private static string GetSubString(string str, int startIndex, int endIndex)
	{
		return str.Substring(startIndex, endIndex - startIndex);
	}

	private static bool IsValidJavascriptFunctionString(string str)
	{
		return !Regex.IsMatch(str, "([!-/:-@^])");
	}

	private static bool IsFirstCharacterADigit(string str)
	{
		return char.IsDigit(str, 0);
	}

	private static int GetCharCode(string str)
	{
		return str.ToCharArray()[0];
	}
}
