using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E08 RID: 7688
	internal static class PatternCompression
	{
		// Token: 0x06012F48 RID: 77640 RVA: 0x0074A678 File Offset: 0x00748878
		internal static string Compress(string source)
		{
			if (string.IsNullOrEmpty(source))
			{
				return source;
			}
			string hostName = PatternCompression.GetHostName(source);
			IList<string> list = new List<string>();
			foreach (KeyValuePair<string[], int[]> keyValuePair in PatternCompression.patternSearchOrder)
			{
				if (PatternCompression.Match(hostName, keyValuePair.Key, ref list))
				{
					foreach (int num in keyValuePair.Value)
					{
						if (PatternCompression.Match(source, PatternCompression.parsedPatternTable[num], ref list))
						{
							return PatternCompression.CompressToNewString(num, list.ToArray<string>());
						}
					}
				}
			}
			return source;
		}

		// Token: 0x06012F49 RID: 77641 RVA: 0x0074A734 File Offset: 0x00748934
		internal static string Decompress(string s, ShortDomainLinkType shortDomainLinkType)
		{
			s = s.TrimEnd(new char[] { '/' });
			string[] array = s.Split(new char[] { '/' });
			int num = -1;
			try
			{
				num = Convert.ToInt32(array[0]);
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(21803805U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.Decompress(): No pattern id exist.");
				throw;
			}
			if (num < 0 || num >= PatternCompression.patterns.Length)
			{
				ULS.SendTraceTag(21803806U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.Decompress(): No matched pattern id.");
				throw new FormatException(string.Format("Incorrect pattern ID: {0}.", num));
			}
			IList<string> list = new List<string>();
			for (int i = 1; i < array.Length; i++)
			{
				switch (shortDomainLinkType)
				{
				case ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl:
				case ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl:
					list.Add(PatternCompression.RemoveEscapeChar(array[i]));
					break;
				case ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl2:
				case ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl2:
					list.Add(PatternCompression.RemoveEscapeCharForShortDomainLinkType2(array[i]));
					break;
				default:
					ULS.SendTraceTag(22824006U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.Decompress(): Invalid ShortDomainLinkType to decompress.");
					throw new FormatException("Invalid ShortDomainLinkType to decompress.");
				}
			}
			if (list.Count != PatternCompression.argumentCountInPatterns[num])
			{
				ULS.SendTraceTag(21803807U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.Decompress(): Invalid format string to decompress. Argument count not match.");
				throw new FormatException("Invalid format string to decompress.");
			}
			return string.Format(PatternCompression.patterns[num], list.ToArray<object>());
		}

		// Token: 0x06012F4A RID: 77642 RVA: 0x0074A898 File Offset: 0x00748A98
		internal static string DecompressHostName(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				ULS.SendTraceTag(21803808U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.DecompressHostName(): Argument s cannot be null or empty.");
				throw new ArgumentNullException("PatternCompression.DecompressHostName(): Argument s cannot be null or empty.");
			}
			s = s.Trim(new char[] { '/' });
			ShortDomainLinkType shortDomainLinkType = ShortDomainLinkType.Unknown;
			if (s.StartsWith("z!d"))
			{
				shortDomainLinkType = ShortDomainLinkType.DirectLinkInShortDomainUrl;
				s = s.Substring("z!d".Length);
			}
			else if (s.StartsWith("z!s"))
			{
				shortDomainLinkType = ShortDomainLinkType.SharingLinkInShortDomainUrl;
				s = s.Substring("z!s".Length);
			}
			else if (s.StartsWith("z!i"))
			{
				shortDomainLinkType = ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl2;
				s = s.Substring("z!i".Length);
			}
			else
			{
				if (!s.StartsWith("z!h"))
				{
					ULS.SendTraceTag(21803809U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.DecompressHostName(): Invalid compressed short domain url format.");
					throw new FormatException("PatternCompression.DecompressHostName(): Invalid compressed short domain url format.");
				}
				shortDomainLinkType = ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl2;
				s = s.Substring("z!h".Length);
			}
			string[] array = s.Split(new char[] { '/' });
			int num = -1;
			if (array.Length < 2)
			{
				ULS.SendTraceTag(21803810U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.DecompressHostName(): Need at least 2 segments to decompress short domain url host name.");
				throw new FormatException("PatternCompression.DecompressHostName(): Need at least 2 segments to decompress short domain url host name.");
			}
			if (array[0] == string.Empty)
			{
				return array[1];
			}
			try
			{
				num = Convert.ToInt32(array[0]);
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(21803811U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.DecompressHostName(): No pattern id exist.");
				throw new FormatException("PatternCompression.DecompressHostName(): No pattern id exist.", ex);
			}
			string text = string.Empty;
			try
			{
				text = PatternCompression.patterns[num];
			}
			catch (IndexOutOfRangeException ex2)
			{
				ULS.SendTraceTag(21803840U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.DecompressHostName(): Not existing pattern id.");
				throw new FormatException("PatternCompression.DecompressHostName(): Not existing pattern id.", ex2);
			}
			int num2 = text.IndexOf("/");
			if (num2 != -1)
			{
				text = text.Substring(0, num2);
			}
			if (text.IndexOf("{") == -1)
			{
				return text;
			}
			if (shortDomainLinkType == ShortDomainLinkType.DirectLinkInShortDomainUrl || shortDomainLinkType == ShortDomainLinkType.SharingLinkInShortDomainUrl)
			{
				return string.Format(text, PatternCompression.RemoveEscapeChar(array[1]));
			}
			return string.Format(text, PatternCompression.RemoveEscapeCharForShortDomainLinkType2(array[1]));
		}

		// Token: 0x06012F4B RID: 77643 RVA: 0x0074AAC4 File Offset: 0x00748CC4
		private static IDictionary<string[], int[]> InitializePatternSearchOrder()
		{
			IDictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
			string text = string.Empty;
			for (int i = 0; i < PatternCompression.patterns.Length; i++)
			{
				text = PatternCompression.GetHostName(PatternCompression.patterns[i]);
				if (!dictionary.ContainsKey(text))
				{
					dictionary.Add(text, new List<int>());
					dictionary[text].Add(i);
				}
				else
				{
					dictionary[text].Add(i);
				}
			}
			string[] array = dictionary.Keys.ToArray<string>();
			Array.Sort<string>(array, new PatternCompression.HostNameComparer());
			IDictionary<string[], int[]> dictionary2 = new Dictionary<string[], int[]>();
			int num = 0;
			foreach (string text2 in array)
			{
				string[] array3 = PatternCompression.ParsePattern(text2, ref num);
				int[] array4 = dictionary[text2].ToArray();
				Array.Sort<int>(array4, new PatternCompression.PatternComparer(PatternCompression.patterns));
				dictionary2.Add(array3, array4);
			}
			return dictionary2;
		}

		// Token: 0x06012F4C RID: 77644 RVA: 0x0074ABA4 File Offset: 0x00748DA4
		private static string GetHostName(string s)
		{
			int num = s.IndexOf('/');
			if (num == -1)
			{
				return s;
			}
			return s.Substring(0, num);
		}

		// Token: 0x06012F4D RID: 77645 RVA: 0x0074ABC8 File Offset: 0x00748DC8
		private static string[][] GeneratePatternTable()
		{
			if (PatternCompression.patterns.Distinct<string>().ToArray<string>().Length != PatternCompression.patterns.Length)
			{
				ULS.SendTraceTag(22824007U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, string.Format("PatternCompression.GeneratePatternTable(): There are duplicate patterns in Patterns array. Please remove it before check in code change.", new object[0]));
				throw new FormatException(string.Format("Duplicate patterns in Patterns arry. Please remove it before check in code change.", new object[0]));
			}
			List<string[]> list = new List<string[]>();
			int num = 0;
			for (int i = 0; i < PatternCompression.patterns.Length; i++)
			{
				if (PatternCompression.patterns[i][0] == '/')
				{
					ULS.SendTraceTag(21803841U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, string.Format("PatternCompression.GeneratePatternTable(): Invalid pattern format. Pattern: {0}.", PatternCompression.patterns[i]));
					throw new FormatException(string.Format("Compression cannot start from /. Compression pattern: {0}.", PatternCompression.patterns[i]));
				}
				list.Add(PatternCompression.ParsePattern(PatternCompression.patterns[i], ref num));
				PatternCompression.argumentCountInPatterns[i] = num;
			}
			return list.ToArray();
		}

		// Token: 0x06012F4E RID: 77646 RVA: 0x0074ACAC File Offset: 0x00748EAC
		internal static string[] ParsePattern(string pattern, ref int argumentCount)
		{
			if (string.IsNullOrEmpty(pattern))
			{
				ULS.SendTraceTag(21803842U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Pattern cannot be null or empty.");
				throw new ArgumentNullException("pattern");
			}
			int num = -1;
			int num2 = -1;
			bool flag = false;
			List<string> list = new List<string>();
			string text = string.Empty;
			int num3 = -1;
			int num4 = -1;
			int num5 = -1;
			bool flag2 = true;
			for (int i = 0; i < pattern.Length; i++)
			{
				if (pattern[i] == '{')
				{
					if (num > num2)
					{
						ULS.SendTraceTag(21803843U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Invalid pattern format. Reason: { happens after {.");
						throw new FormatException("Invalid pattern format. Reason: { happens after {.");
					}
					num = i;
					flag = num2 != -1 && num2 == num - 1;
					if (num2 != -1 && !flag)
					{
						list.Add(pattern.Substring(num2 + 1, num - num2 - 1));
					}
				}
				else if (pattern[i] == '}')
				{
					if (num2 > num)
					{
						ULS.SendTraceTag(21803844U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Invalid pattern format. Reason: } happens after }");
						throw new FormatException("Invalid pattern format. Reason: } happens after }");
					}
					if (num == -1)
					{
						ULS.SendTraceTag(21803845U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Invalid pattern format. Reason: } happens without { in front.");
						throw new FormatException("Invalid pattern format. Reason: } happens without { in front.");
					}
					num2 = i;
					text = pattern.Substring(num + 1, num2 - num - 1);
					try
					{
						num5 = Convert.ToInt32(text);
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(21803846U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Invalid pattern number between { and }.");
						throw;
					}
					if (flag)
					{
						if (num4 == num3)
						{
							if (num5 >= num3)
							{
								ULS.SendTraceTag(21803847U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): For consecutive arguemnts, if prior argument number equals to current max argument number, this argument number must be less than current max number.");
								throw new FormatException("For consecutive arguemnts, if prior argument number equals to current max argument number, this argument number must be less than current max number.");
							}
						}
						else if (num4 < num3 && num5 > num3 + 1)
						{
							ULS.SendTraceTag(21803848U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): For consecutive arguemnts, if prior argument is less than current max argument number, this argument number must be less than or equal to current max argument number + 1.");
							throw new FormatException("For consecutive arguemnts, if prior argument is less than current max argument number, this argument number must be less than or equal to current max argument number + 1.");
						}
					}
					else
					{
						if (num4 == -1 && num5 != 0)
						{
							ULS.SendTraceTag(21803849U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Arg number must start from 0");
							throw new FormatException("Arg number must start from 0");
						}
						if (num5 != num4 + 1)
						{
							ULS.SendTraceTag(21803850U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, string.Format("PatternCompression.ParsePattern(): Arg number {0} must be equal to (prior arg number + 1)", num5));
							throw new FormatException(string.Format("Arg number {0} must be equal to (prior arg number + 1)", num5));
						}
					}
					if (flag2 && num5 > 0)
					{
						ULS.SendTraceTag(21803851U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, string.Format("PatternCompression.ParsePattern(): Violate pattern rule number 3: If the first argument is located before first /, it must be the only one argument before first /. Compression pattern: {0}", pattern));
						throw new FormatException(string.Format("Violate pattern rule number 3: If the first argument is located before first /, it must be the only one argument before first /. Compression pattern: {0}", pattern));
					}
					list.Add("{" + num5.ToString() + "}");
					num4 = num5;
					num3 = Math.Max(num3, num4);
				}
				else if (pattern[i] == '/')
				{
					flag2 = false;
				}
			}
			if (num > num2)
			{
				ULS.SendTraceTag(21803852U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Only find { but no }");
				throw new FormatException("Only find { but no }");
			}
			if (num2 != pattern.Length - 1)
			{
				list.Add(pattern.Substring(num2 + 1, pattern.Length - num2 - 1));
			}
			argumentCount = num3 + 1;
			return list.ToArray();
		}

		// Token: 0x06012F4F RID: 77647 RVA: 0x0074AFC0 File Offset: 0x007491C0
		internal static bool Match(string src, string[] pattern, ref IList<string> args)
		{
			int num = 0;
			int num2 = 0;
			int num3 = -1;
			string text = string.Empty;
			args.Clear();
			int i = 0;
			while (i < pattern.Length)
			{
				text = pattern[i];
				if (!PatternCompression.IsArg(text))
				{
					goto IL_0080;
				}
				int argNumber = PatternCompression.GetArgNumber(text);
				if (argNumber < args.Count)
				{
					text = args[argNumber];
					goto IL_0080;
				}
				num3 = argNumber;
				args.Add(string.Empty);
				if (i == pattern.Length - 1)
				{
					args[num3] = src.Substring(num2);
					num2 = src.Length;
				}
				IL_010E:
				i++;
				continue;
				try
				{
					IL_0080:
					if (num3 == -1 || args[num3] != string.Empty)
					{
						if (string.Compare(src, num, text, 0, text.Length) != 0)
						{
							return false;
						}
					}
					else
					{
						num = src.IndexOf(text, num, StringComparison.InvariantCulture);
						if (num == -1)
						{
							return false;
						}
					}
					if (num3 != -1 && args[num3] == string.Empty)
					{
						args[num3] = src.Substring(num2, num - num2);
					}
				}
				catch (ArgumentOutOfRangeException)
				{
					return false;
				}
				catch (IndexOutOfRangeException)
				{
					return false;
				}
				num += text.Length;
				num2 = num;
				goto IL_010E;
			}
			if (num2 != src.Length)
			{
				return false;
			}
			foreach (string text2 in args)
			{
				if (string.IsNullOrEmpty(text2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06012F50 RID: 77648 RVA: 0x0074B15C File Offset: 0x0074935C
		private static string CompressToNewString(int patternId, string[] args)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(patternId.ToString());
			foreach (string text in args)
			{
				stringBuilder.Append('/');
				for (int j = 0; j < text.Length; j++)
				{
					if (text[j] == '/')
					{
						stringBuilder.Append(PatternCompression.escapeCharactersForSlash);
					}
					else if (text[j] == '-')
					{
						stringBuilder.Append(PatternCompression.escapeCharactersForDash);
					}
					else
					{
						stringBuilder.Append(text[j]);
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06012F51 RID: 77649 RVA: 0x0074B1F6 File Offset: 0x007493F6
		private static bool IsArg(string s)
		{
			return s[0] == '{' && s[s.Length - 1] == '}';
		}

		// Token: 0x06012F52 RID: 77650 RVA: 0x0074B218 File Offset: 0x00749418
		private static int GetArgNumber(string s)
		{
			return Convert.ToInt32(s.Substring(1, s.Length - 2));
		}

		// Token: 0x06012F53 RID: 77651 RVA: 0x0074B230 File Offset: 0x00749430
		private static string RemoveEscapeChar(string s)
		{
			char[] array = new char[s.Length];
			int i = 0;
			int num = 0;
			while (i < s.Length)
			{
				if (s[i] == PatternCompression.escapeCharacter)
				{
					if (i + 1 < s.Length && s[i + 1] == PatternCompression.escapeCharacter)
					{
						array[num] = PatternCompression.escapeCharacter;
						i++;
					}
					else
					{
						array[num] = '/';
					}
				}
				else
				{
					array[num] = s[i];
				}
				i++;
				num++;
			}
			return new string(array, 0, num);
		}

		// Token: 0x06012F54 RID: 77652 RVA: 0x0074B2B0 File Offset: 0x007494B0
		private static string RemoveEscapeCharForShortDomainLinkType2(string s)
		{
			char[] array = new char[s.Length];
			int i = 0;
			int num = 0;
			while (i < s.Length)
			{
				if (s[i] == PatternCompression.escapeCharactersForSlash[0] && i + 1 < s.Length)
				{
					if (s[i + 1] == PatternCompression.escapeCharactersForSlash[1])
					{
						array[num] = '/';
						i++;
					}
					else if (s[i + 1] == PatternCompression.escapeCharactersForDash[1])
					{
						array[num] = '-';
						i++;
					}
				}
				else
				{
					array[num] = s[i];
				}
				i++;
				num++;
			}
			return new string(array, 0, num);
		}

		// Token: 0x0400C6B5 RID: 50869
		private static readonly string[] patterns = new string[]
		{
			"{0}/Shared%20Documents/{1}", "{0}/_layouts/15/guestaccess.aspx", "{0}/personal/{1}", "{0}/personal/{1}/_layouts/15/guestaccess.aspx", "{0}/personal/{1}/Documents/{2}", "{0}.sharepoint.com", "{0}.sharepoint.com/{1}", "{0}.sharepoint.com/{1}/Shared%20Documents/{2}", "{0}.sharepoint.com/Shared%20Documents/{1}", "{0}.sharepoint.com/_layouts/15/guestaccess.aspx",
			"{0}.sharepoint.com/{1}/_layouts/15/guestaccess.aspx", "{0}.sharepoint.cn", "{0}.sharepoint.cn/{1}", "{0}.sharepoint.cn/{1}/Shared%20Documents/{2}", "{0}.sharepoint.cn/Shared%20Documents/{1}", "{0}.sharepoint.cn/_layouts/15/guestaccess.aspx", "{0}.sharepoint.cn/{1}/_layouts/15/guestaccess.aspx", "{0}.sharepoint.de", "{0}.sharepoint.de/{1}", "{0}.sharepoint.de/{1}/Shared%20Documents/{2}",
			"{0}.sharepoint.de/Shared%20Documents/{1}", "{0}.sharepoint.de/_layouts/15/guestaccess.aspx", "{0}.sharepoint.de/{1}/_layouts/15/guestaccess.aspx", "{0}.spoppe.com", "{0}.spoppe.com/{1}", "{0}.spoppe.com/{1}/Shared%20Documents/{2}", "{0}.spoppe.com/Shared%20Documents/{1}", "{0}.spoppe.com/_layouts/15/guestaccess.aspx", "{0}.spoppe.com/{1}/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.com",
			"{0}-my.sharepoint.com/{1}", "{0}-my.sharepoint.com/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.com/{1}/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.com/personal/{1}", "{0}-my.sharepoint.com/personal/{1}/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.com/personal/{1}/Documents/{2}", "{0}-my.sharepoint.com/personal/{1}{0}{2}", "{0}-my.sharepoint.com/personal/{1}{0}{2}/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.com/personal/{1}{0}{2}/Documents/{3}", "{0}-my.sharepoint.cn",
			"{0}-my.sharepoint.cn/{1}", "{0}-my.sharepoint.cn/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.cn/{1}/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.cn/personal/{1}", "{0}-my.sharepoint.cn/personal/{1}/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.cn/personal/{1}/Documents/{2}", "{0}-my.sharepoint.cn/personal/{1}{0}{2}", "{0}-my.sharepoint.cn/personal/{1}{0}{2}/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.cn/personal/{1}{0}{2}/Documents/{3}", "{0}-my.sharepoint.de",
			"{0}-my.sharepoint.de/{1}", "{0}-my.sharepoint.de/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.de/{1}/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.de/personal/{1}", "{0}-my.sharepoint.de/personal/{1}/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.de/personal/{1}/Documents/{2}", "{0}-my.sharepoint.de/personal/{1}{0}{2}", "{0}-my.sharepoint.de/personal/{1}{0}{2}/_layouts/15/guestaccess.aspx", "{0}-my.sharepoint.de/personal/{1}{0}{2}/Documents/{3}", "{0}-my.spoppe.com",
			"{0}-my.spoppe.com/{1}", "{0}-my.spoppe.com/_layouts/15/guestaccess.aspx", "{0}-my.spoppe.com/{1}/_layouts/15/guestaccess.aspx", "{0}-my.spoppe.com/personal/{1}", "{0}-my.spoppe.com/personal/{1}/_layouts/15/guestaccess.aspx", "{0}-my.spoppe.com/personal/{1}/Documents/{2}", "{0}-my.spoppe.com/personal/{1}{0}{2}", "{0}-my.spoppe.com/personal/{1}{0}{2}/_layouts/15/guestaccess.aspx", "{0}-my.spoppe.com/personal/{1}{0}{2}/Documents/{3}", "{0}.spgrid.com",
			"{0}.spgrid.com/{1}", "{0}.spgrid.com/{1}/Shared%20Documents/{2}", "{0}.spgrid.com/Shared%20Documents/{1}", "{0}.spgrid.com/_layouts/15/guestaccess.aspx", "{0}.spgrid.com/{1}/_layouts/15/guestaccess.aspx", "{0}-my.spgrid.com", "{0}-my.spgrid.com/{1}", "{0}-my.spgrid.com/_layouts/15/guestaccess.aspx", "{0}-my.spgrid.com/{1}/_layouts/15/guestaccess.aspx", "{0}-my.spgrid.com/personal/{1}",
			"{0}-my.spgrid.com/personal/{1}/_layouts/15/guestaccess.aspx", "{0}-my.spgrid.com/personal/{1}/Documents/{2}", "{0}-my.spgrid.com/personal/{1}{0}{2}", "{0}-my.spgrid.com/personal/{1}{0}{2}/_layouts/15/guestaccess.aspx", "{0}-my.spgrid.com/personal/{1}{0}{2}/Documents/{3}", "{0}.sharepoint.com/teams/{1}", "{0}.sharepoint.com/sites/{1}", "{0}.sharepoint.com/teams/{1}/Shared%20Documents/{2}", "{0}.sharepoint.com/sites/{1}/Shared%20Documents/{2}", "{0}.sharepoint.com/teams/{1}/_layouts/15/guestaccess.aspx",
			"{0}.sharepoint.com/sites/{1}/_layouts/15/guestaccess.aspx", "{0}.sharepoint.cn/teams/{1}", "{0}.sharepoint.cn/sites/{1}", "{0}.sharepoint.cn/teams/{1}/Shared%20Documents/{2}", "{0}.sharepoint.cn/sites/{1}/Shared%20Documents/{2}", "{0}.sharepoint.cn/teams/{1}/_layouts/15/guestaccess.aspx", "{0}.sharepoint.cn/sites/{1}/_layouts/15/guestaccess.aspx", "{0}.sharepoint.de/teams/{1}", "{0}.sharepoint.de/sites/{1}", "{0}.sharepoint.de/teams/{1}/Shared%20Documents/{2}",
			"{0}.sharepoint.de/sites/{1}/Shared%20Documents/{2}", "{0}.sharepoint.de/teams/{1}/_layouts/15/guestaccess.aspx", "{0}.sharepoint.de/sites/{1}/_layouts/15/guestaccess.aspx", "{0}.spoppe.com/teams/{1}", "{0}.spoppe.com/sites/{1}", "{0}.spoppe.com/teams/{1}/Shared%20Documents/{2}", "{0}.spoppe.com/sites/{1}/Shared%20Documents/{2}", "{0}.spoppe.com/teams/{1}/_layouts/15/guestaccess.aspx", "{0}.spoppe.com/sites/{1}/_layouts/15/guestaccess.aspx", "{0}.spgrid.com/teams/{1}",
			"{0}.spgrid.com/sites/{1}", "{0}.spgrid.com/teams/{1}/Shared%20Documents/{2}", "{0}.spgrid.com/sites/{1}/Shared%20Documents/{2}", "{0}.spgrid.com/teams/{1}/_layouts/15/guestaccess.aspx", "{0}.spgrid.com/sites/{1}/_layouts/15/guestaccess.aspx"
		};

		// Token: 0x0400C6B6 RID: 50870
		private static int[] argumentCountInPatterns = new int[PatternCompression.patterns.Length];

		// Token: 0x0400C6B7 RID: 50871
		private static string[][] parsedPatternTable = PatternCompression.GeneratePatternTable();

		// Token: 0x0400C6B8 RID: 50872
		private static IDictionary<string[], int[]> patternSearchOrder = PatternCompression.InitializePatternSearchOrder();

		// Token: 0x0400C6B9 RID: 50873
		private static readonly char escapeCharacter = '-';

		// Token: 0x0400C6BA RID: 50874
		private static readonly string escapeCharactersForSlash = "-!";

		// Token: 0x0400C6BB RID: 50875
		private static readonly string escapeCharactersForDash = "--";

		// Token: 0x02001E09 RID: 7689
		private class PatternComparer : IComparer<int>
		{
			// Token: 0x06012F56 RID: 77654 RVA: 0x0074B7B4 File Offset: 0x007499B4
			internal PatternComparer(string[] comparePatterns)
			{
				IList<string> list = new List<string>();
				foreach (string text in comparePatterns)
				{
					list.Add(text.Replace("{", "").Replace("}", ""));
				}
				this.patterns = list.ToArray<string>();
			}

			// Token: 0x06012F57 RID: 77655 RVA: 0x0074B814 File Offset: 0x00749A14
			public int Compare(int x, int y)
			{
				if (this.patterns[x].Length > this.patterns[y].Length)
				{
					return -1;
				}
				if (this.patterns[x].Length < this.patterns[y].Length)
				{
					return 1;
				}
				return string.Compare(this.patterns[x], this.patterns[y], StringComparison.Ordinal);
			}

			// Token: 0x0400C6BC RID: 50876
			private string[] patterns;
		}

		// Token: 0x02001E0A RID: 7690
		private class HostNameComparer : IComparer<string>
		{
			// Token: 0x06012F58 RID: 77656 RVA: 0x0074B873 File Offset: 0x00749A73
			public int Compare(string x, string y)
			{
				if (x.Length > y.Length)
				{
					return -1;
				}
				if (x.Length < y.Length)
				{
					return 1;
				}
				return string.Compare(x, y, StringComparison.Ordinal);
			}
		}
	}
}
