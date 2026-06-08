using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.Office.Server.Utilities;

internal static class HttpUrlEncoder
{
	internal enum UrlPart
	{
		UserInfo,
		Path,
		Query,
		Fragment
	}

	internal enum UrlConversion
	{
		None,
		IriToLax,
		LaxToNone,
		NoneToLax,
		LaxToIri,
		LaxToUri
	}

	private enum WhenToEncode
	{
		UriAndIri,
		UriOnly,
		Never,
		IfAlreadyEncoded,
		Always
	}

	private const int FirstUcsCharacter = 160;

	private static readonly WhenToEncode[][] characterMaps;

	private static readonly int[] utf8ByteCountMap;

	static HttpUrlEncoder()
	{
		characterMaps = new WhenToEncode[4][];
		for (UrlPart urlPart = UrlPart.UserInfo; urlPart < (UrlPart)4; urlPart = checked(urlPart + 1))
		{
			WhenToEncode[] array = new WhenToEncode[160];
			characterMaps[(int)urlPart] = array;
			for (char c = '\0'; c < '\u00a0'; c = (char)checked((ushort)(c + 1)))
			{
				string source;
				string source2;
				switch (urlPart)
				{
				case UrlPart.UserInfo:
					source = "%";
					source2 = "/?#";
					break;
				case UrlPart.Path:
					source = "%/";
					source2 = "?#";
					break;
				case UrlPart.Query:
					source = "%&=";
					source2 = "?#";
					break;
				default:
					source = "%";
					source2 = "?#";
					break;
				}
				if (source.Contains(c))
				{
					array[(uint)c] = WhenToEncode.IfAlreadyEncoded;
				}
				else if (source2.Contains(c))
				{
					array[(uint)c] = WhenToEncode.Always;
				}
				else
				{
					bool flag = Regex.IsMatch(c.ToString(), "[a-zA-Z0-9]");
					string source3 = "-._~!$&'()*+,;=:@/";
					if (flag || source3.Contains(c))
					{
						array[(uint)c] = WhenToEncode.Never;
					}
					else
					{
						string source4 = " ^`";
						if (source4.Contains(c))
						{
							array[(uint)c] = WhenToEncode.UriOnly;
						}
						else
						{
							array[(uint)c] = WhenToEncode.UriAndIri;
						}
					}
				}
			}
		}
		characterMaps[2][43] = WhenToEncode.UriAndIri;
		utf8ByteCountMap = new int[256];
		for (int i = 0; i < 256; i = checked(i + 1))
		{
			int num = 1;
			if ((i & 0xE0) == 192)
			{
				num = 2;
			}
			else if ((i & 0xF0) == 224)
			{
				num = 3;
			}
			else if ((i & 0xF8) == 240)
			{
				num = 4;
			}
			else if ((i & 0xFC) == 248)
			{
				num = 5;
			}
			else if ((i & 0xFE) == 252)
			{
				num = 6;
			}
			utf8ByteCountMap[i] = num;
		}
	}

	internal static bool TryConvertUrlPart(string input, UrlPart part, UrlConversion conversion, out string result, out Exception parseException)
	{
		result = null;
		parseException = null;
		if (string.IsNullOrEmpty(input) || conversion == UrlConversion.None)
		{
			result = input;
			return true;
		}
		WhenToEncode[] array = characterMaps[(int)part];
		int length = input.Length;
		checked
		{
			StringBuilder stringBuilder = new StringBuilder(length * 4);
			int index = 0;
			switch (part)
			{
			case UrlPart.Query:
				if (input[0] == '?' && conversion != UrlConversion.LaxToNone && conversion != UrlConversion.NoneToLax)
				{
					stringBuilder.Append('?');
					index++;
				}
				break;
			case UrlPart.Fragment:
				if (input[0] == '#' && conversion != UrlConversion.LaxToNone && conversion != UrlConversion.NoneToLax)
				{
					stringBuilder.Append('#');
					index++;
				}
				break;
			}
			byte[] array2 = null;
			while (index < length)
			{
				char c = input[index];
				if (part == UrlPart.Query)
				{
					switch (c)
					{
					case '+':
						if (conversion == UrlConversion.IriToLax)
						{
							stringBuilder.Append(' ');
							index++;
							continue;
						}
						break;
					case ' ':
						if (conversion == UrlConversion.LaxToIri || conversion == UrlConversion.LaxToUri)
						{
							stringBuilder.Append('+');
							index++;
							continue;
						}
						break;
					}
				}
				char[] array3 = null;
				bool flag = false;
				if (c == '%' && conversion != UrlConversion.NoneToLax)
				{
					flag = true;
					if (!TryParseHex(input, ref index, out var parsedCharacter, out parseException))
					{
						return false;
					}
					if (parsedCharacter < 160)
					{
						unchecked
						{
							c = (char)checked((ushort)parsedCharacter);
						}
					}
					else
					{
						if (array2 == null)
						{
							array2 = new byte[16];
						}
						int num = utf8ByteCountMap[parsedCharacter];
						array2[0] = (byte)parsedCharacter;
						for (int i = 1; i < num; i++)
						{
							if (!TryParseHex(input, ref index, out parsedCharacter, out parseException))
							{
								return false;
							}
							array2[i] = (byte)parsedCharacter;
						}
						char[] chars = Encoding.UTF8.GetChars(array2, 0, num);
						if (chars.Length == 0)
						{
							parseException = new UriFormatException(StringResourceManager.GetString("HttpUrlInvalidUtf8Sequence"));
							return false;
						}
						c = chars[0];
						if (chars.Length > 1)
						{
							array3 = chars;
						}
					}
				}
				else
				{
					index++;
					if (char.IsHighSurrogate(c))
					{
						char c2 = '\0';
						if (index < length)
						{
							c2 = input[index];
						}
						if (!char.IsLowSurrogate(c2))
						{
							parseException = new UriFormatException(StringResourceManager.GetString("HttpUrlInvalidUtf16Sequence"));
							return false;
						}
						array3 = new char[2] { c, c2 };
						index++;
					}
				}
				bool flag2 = false;
				if (conversion != UrlConversion.LaxToNone)
				{
					flag2 = ((c >= '\u00a0') ? (conversion == UrlConversion.LaxToUri) : (array[unchecked((uint)c)] switch
					{
						WhenToEncode.UriOnly => conversion == UrlConversion.LaxToUri, 
						WhenToEncode.UriAndIri => conversion == UrlConversion.LaxToIri || conversion == UrlConversion.LaxToUri, 
						WhenToEncode.Never => false, 
						WhenToEncode.IfAlreadyEncoded => flag || conversion == UrlConversion.NoneToLax, 
						_ => true, 
					}));
				}
				if (!flag2)
				{
					if (array3 == null)
					{
						stringBuilder.Append(c);
					}
					else
					{
						stringBuilder.Append(array3);
					}
					continue;
				}
				if ((c & 0x7F) == c)
				{
					stringBuilder.Append(Uri.HexEscape(c));
					continue;
				}
				byte[] bytes = Encoding.UTF8.GetBytes(array3 ?? new char[1] { c });
				for (int j = 0; j < bytes.Length; j++)
				{
					stringBuilder.Append(Uri.HexEscape(unchecked((char)bytes[j])));
				}
			}
			result = stringBuilder.ToString();
			return true;
		}
	}

	internal static string ConvertUrlPart(string input, UrlPart part, UrlConversion conversion)
	{
		if (!TryConvertUrlPart(input, part, conversion, out var result, out var parseException))
		{
			throw parseException;
		}
		return result;
	}

	private static bool TryParseHex(string input, ref int index, out int parsedCharacter, out Exception parseException)
	{
		int num = index;
		parsedCharacter = Uri.HexUnescape(input, ref index);
		if (index != checked(num + 3))
		{
			parseException = new UriFormatException(StringResourceManager.GetString("HttpUrlInvalidPercentEncoding"));
			return false;
		}
		parseException = null;
		return true;
	}

	internal static bool IsNonAsciiString(string text)
	{
		for (int i = 0; i < text.Length; i = checked(i + 1))
		{
			if (text[i] >= '\u00a0')
			{
				return true;
			}
		}
		return false;
	}
}
