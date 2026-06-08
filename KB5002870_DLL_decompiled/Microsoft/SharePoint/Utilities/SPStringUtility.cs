using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPStringUtility
{
	private const int bufferSize = 255;

	protected SPStringUtility()
	{
	}

	public static string RemoveNonAlphaNumericChars(string value)
	{
		if (value == null || value.Length == 0)
		{
			return value;
		}
		return Regex.Replace(value, "[^a-zA-Z_0-9]+", string.Empty, RegexOptions.Compiled);
	}

	public static string RemoveControlChars(string value)
	{
		if (value == null || value.Length == 0)
		{
			return value;
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		int length = value.Length;
		for (int i = 0; i < length; i++)
		{
			char c = value[i];
			if ((c & 0xFFE0) != 0)
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	internal static string EncodeNonAlphaNumericalAsciiChars(string value)
	{
		if (value == null || value.Length == 0)
		{
			return value;
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		int length = value.Length;
		for (int i = 0; i < length; i++)
		{
			char c = value[i];
			int num = c;
			if (num > 127 || (!char.IsLetter(c) && !char.IsNumber(c) && IsBadSymbol(c)))
			{
				stringBuilder.AppendFormat("_x00{0:x2}_", num);
				continue;
			}
			if (i == 0 && !char.IsLetter(c) && c != '_')
			{
				stringBuilder.Append('_');
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}

	private static bool IsBadSymbol(char ch)
	{
		switch (ch)
		{
		case ' ':
		case '"':
		case '#':
		case '%':
		case '&':
		case '*':
		case '/':
		case ':':
		case '<':
		case '>':
		case '?':
		case '\\':
		case '{':
		case '|':
		case '}':
		case '~':
			return true;
		default:
			return false;
		}
	}

	internal static string DecodeFriendly(string str)
	{
		StringBuilder stringBuilder = new StringBuilder(str.Length);
		for (int i = 0; i < str.Length; i++)
		{
			if (str[i] == '_' && str[i + 1] == 'x' && str[i + 6] == '_')
			{
				stringBuilder.Append((char)int.Parse(str.Substring(i + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat));
				i += 6;
			}
			else
			{
				stringBuilder.Append(str[i]);
			}
		}
		return stringBuilder.ToString();
	}

	internal static string EscapedCodeToLower(string str)
	{
		StringBuilder stringBuilder = new StringBuilder(str.Length);
		for (int i = 0; i < str.Length; i++)
		{
			if (str[i] == '_' && i < str.Length - 6 && str[i + 1] == 'x')
			{
				stringBuilder.Append(str[i++]);
				stringBuilder.Append(str[i++]);
				stringBuilder.Append(char.ToLower(str[i++], CultureInfo.InvariantCulture));
				stringBuilder.Append(char.ToLower(str[i++], CultureInfo.InvariantCulture));
				stringBuilder.Append(char.ToLower(str[i++], CultureInfo.InvariantCulture));
				stringBuilder.Append(char.ToLower(str[i++], CultureInfo.InvariantCulture));
			}
			stringBuilder.Append(str[i]);
		}
		return stringBuilder.ToString();
	}

	internal static string EnsureValidString(string value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		return value;
	}

	internal static bool HasPrefix(string prefixAndValue, string prefix)
	{
		if (string.IsNullOrEmpty(prefix) || string.IsNullOrEmpty(prefixAndValue))
		{
			return false;
		}
		if (prefix.Length > prefixAndValue.Length)
		{
			return false;
		}
		if (prefixAndValue.IndexOf(prefix, StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	internal static string GetValueAfterPrefix(string prefixAndValue, string prefix)
	{
		if (!HasPrefix(prefixAndValue, prefix))
		{
			return null;
		}
		if (prefix.Length == prefixAndValue.Length)
		{
			return string.Empty;
		}
		return prefixAndValue.Substring(prefix.Length);
	}

	public static string SubstringSurrogateAware(string str, int startIndex, int length)
	{
		if (string.IsNullOrEmpty(str))
		{
			return str;
		}
		if (startIndex < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		if (length < 0)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		if (length == 0)
		{
			return string.Empty;
		}
		if (startIndex > 0 && char.IsSurrogate(str, startIndex - 1))
		{
			startIndex--;
		}
		if (startIndex + length < str.Length && char.IsSurrogate(str, startIndex + length - 1))
		{
			length--;
		}
		return str.Substring(startIndex, length);
	}
}
