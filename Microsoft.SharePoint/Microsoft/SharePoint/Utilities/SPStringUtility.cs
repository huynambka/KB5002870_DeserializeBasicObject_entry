using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002041 RID: 8257
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPStringUtility
	{
		// Token: 0x06014536 RID: 83254 RVA: 0x007DD6BC File Offset: 0x007DB8BC
		protected SPStringUtility()
		{
		}

		// Token: 0x06014537 RID: 83255 RVA: 0x007DD6C4 File Offset: 0x007DB8C4
		public static string RemoveNonAlphaNumericChars(string value)
		{
			if (value == null || value.Length == 0)
			{
				return value;
			}
			return Regex.Replace(value, "[^a-zA-Z_0-9]+", string.Empty, RegexOptions.Compiled);
		}

		// Token: 0x06014538 RID: 83256 RVA: 0x007DD6E4 File Offset: 0x007DB8E4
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
				if ((c & '￠') != '\0')
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014539 RID: 83257 RVA: 0x007DD73C File Offset: 0x007DB93C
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
				int num = (int)c;
				if (num > 127 || (!char.IsLetter(c) && !char.IsNumber(c) && SPStringUtility.IsBadSymbol(c)))
				{
					stringBuilder.AppendFormat("_x00{0:x2}_", num);
				}
				else
				{
					if (i == 0 && !char.IsLetter(c) && c != '_')
					{
						stringBuilder.Append('_');
					}
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601453A RID: 83258 RVA: 0x007DD7DC File Offset: 0x007DB9DC
		private static bool IsBadSymbol(char ch)
		{
			if (ch <= '/')
			{
				switch (ch)
				{
				case ' ':
				case '"':
				case '#':
				case '%':
				case '&':
				case '*':
					break;
				case '!':
				case '$':
				case '\'':
				case '(':
				case ')':
					return false;
				default:
					if (ch != '/')
					{
						return false;
					}
					break;
				}
			}
			else
			{
				switch (ch)
				{
				case ':':
				case '<':
				case '>':
				case '?':
					break;
				case ';':
				case '=':
					return false;
				default:
					if (ch != '\\')
					{
						switch (ch)
						{
						case '{':
						case '|':
						case '}':
						case '~':
							break;
						default:
							return false;
						}
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x0601453B RID: 83259 RVA: 0x007DD870 File Offset: 0x007DBA70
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

		// Token: 0x0601453C RID: 83260 RVA: 0x007DD900 File Offset: 0x007DBB00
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

		// Token: 0x0601453D RID: 83261 RVA: 0x007DDA04 File Offset: 0x007DBC04
		internal static string EnsureValidString(string value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			return value;
		}

		// Token: 0x0601453E RID: 83262 RVA: 0x007DDA10 File Offset: 0x007DBC10
		internal static bool HasPrefix(string prefixAndValue, string prefix)
		{
			return !string.IsNullOrEmpty(prefix) && !string.IsNullOrEmpty(prefixAndValue) && prefix.Length <= prefixAndValue.Length && prefixAndValue.IndexOf(prefix, StringComparison.InvariantCultureIgnoreCase) == 0;
		}

		// Token: 0x0601453F RID: 83263 RVA: 0x007DDA4E File Offset: 0x007DBC4E
		internal static string GetValueAfterPrefix(string prefixAndValue, string prefix)
		{
			if (!SPStringUtility.HasPrefix(prefixAndValue, prefix))
			{
				return null;
			}
			if (prefix.Length == prefixAndValue.Length)
			{
				return string.Empty;
			}
			return prefixAndValue.Substring(prefix.Length);
		}

		// Token: 0x06014540 RID: 83264 RVA: 0x007DDA7C File Offset: 0x007DBC7C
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

		// Token: 0x0400D4E2 RID: 54498
		private const int bufferSize = 255;
	}
}
