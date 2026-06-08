using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal static class PatternCompression
{
	private class PatternComparer : IComparer<int>
	{
		private string[] patterns;

		internal PatternComparer(string[] comparePatterns)
		{
			IList<string> list = new List<string>();
			foreach (string text in comparePatterns)
			{
				list.Add(text.Replace("{", "").Replace("}", ""));
			}
			patterns = list.ToArray();
		}

		public int Compare(int x, int y)
		{
			if (patterns[x].Length > patterns[y].Length)
			{
				return -1;
			}
			if (patterns[x].Length < patterns[y].Length)
			{
				return 1;
			}
			return string.Compare(patterns[x], patterns[y], StringComparison.Ordinal);
		}
	}

	private class HostNameComparer : IComparer<string>
	{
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

	private static readonly string[] patterns = new string[115]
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

	private static int[] argumentCountInPatterns = new int[patterns.Length];

	private static string[][] parsedPatternTable = GeneratePatternTable();

	private static IDictionary<string[], int[]> patternSearchOrder = InitializePatternSearchOrder();

	private static readonly char escapeCharacter = '-';

	private static readonly string escapeCharactersForSlash = "-!";

	private static readonly string escapeCharactersForDash = "--";

	internal static string Compress(string source)
	{
		if (string.IsNullOrEmpty(source))
		{
			return source;
		}
		string hostName = GetHostName(source);
		IList<string> args = new List<string>();
		foreach (KeyValuePair<string[], int[]> item in patternSearchOrder)
		{
			if (!Match(hostName, item.Key, ref args))
			{
				continue;
			}
			int[] value = item.Value;
			foreach (int num in value)
			{
				if (Match(source, parsedPatternTable[num], ref args))
				{
					return CompressToNewString(num, args.ToArray());
				}
			}
		}
		return source;
	}

	internal static string Decompress(string s, ShortDomainLinkType shortDomainLinkType)
	{
		s = s.TrimEnd('/');
		string[] array = s.Split('/');
		int num = -1;
		try
		{
			num = Convert.ToInt32(array[0]);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(21803805u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.Decompress(): No pattern id exist.");
			throw;
		}
		if (num < 0 || num >= patterns.Length)
		{
			ULS.SendTraceTag(21803806u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.Decompress(): No matched pattern id.");
			throw new FormatException($"Incorrect pattern ID: {num}.");
		}
		IList<string> list = new List<string>();
		for (int i = 1; i < array.Length; i++)
		{
			switch (shortDomainLinkType)
			{
			case ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl:
			case ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl:
				list.Add(RemoveEscapeChar(array[i]));
				break;
			case ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl2:
			case ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl2:
				list.Add(RemoveEscapeCharForShortDomainLinkType2(array[i]));
				break;
			default:
				ULS.SendTraceTag(22824006u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.Decompress(): Invalid ShortDomainLinkType to decompress.");
				throw new FormatException("Invalid ShortDomainLinkType to decompress.");
			}
		}
		if (list.Count != argumentCountInPatterns[num])
		{
			ULS.SendTraceTag(21803807u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.Decompress(): Invalid format string to decompress. Argument count not match.");
			throw new FormatException("Invalid format string to decompress.");
		}
		return string.Format(patterns[num], ((IEnumerable<object>)list).ToArray());
	}

	internal static string DecompressHostName(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			ULS.SendTraceTag(21803808u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.DecompressHostName(): Argument s cannot be null or empty.");
			throw new ArgumentNullException("PatternCompression.DecompressHostName(): Argument s cannot be null or empty.");
		}
		s = s.Trim('/');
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
				ULS.SendTraceTag(21803809u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.DecompressHostName(): Invalid compressed short domain url format.");
				throw new FormatException("PatternCompression.DecompressHostName(): Invalid compressed short domain url format.");
			}
			shortDomainLinkType = ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl2;
			s = s.Substring("z!h".Length);
		}
		string[] array = s.Split('/');
		int num = -1;
		if (array.Length < 2)
		{
			ULS.SendTraceTag(21803810u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.DecompressHostName(): Need at least 2 segments to decompress short domain url host name.");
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
		catch (FormatException innerException)
		{
			ULS.SendTraceTag(21803811u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.DecompressHostName(): No pattern id exist.");
			throw new FormatException("PatternCompression.DecompressHostName(): No pattern id exist.", innerException);
		}
		string empty = string.Empty;
		try
		{
			empty = patterns[num];
		}
		catch (IndexOutOfRangeException innerException2)
		{
			ULS.SendTraceTag(21803840u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.DecompressHostName(): Not existing pattern id.");
			throw new FormatException("PatternCompression.DecompressHostName(): Not existing pattern id.", innerException2);
		}
		int num2 = empty.IndexOf("/");
		if (num2 != -1)
		{
			empty = empty.Substring(0, num2);
		}
		if (empty.IndexOf("{") == -1)
		{
			return empty;
		}
		if (shortDomainLinkType == ShortDomainLinkType.DirectLinkInShortDomainUrl || shortDomainLinkType == ShortDomainLinkType.SharingLinkInShortDomainUrl)
		{
			return string.Format(empty, RemoveEscapeChar(array[1]));
		}
		return string.Format(empty, RemoveEscapeCharForShortDomainLinkType2(array[1]));
	}

	private static IDictionary<string[], int[]> InitializePatternSearchOrder()
	{
		IDictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
		string empty = string.Empty;
		for (int i = 0; i < patterns.Length; i++)
		{
			empty = GetHostName(patterns[i]);
			if (!dictionary.ContainsKey(empty))
			{
				dictionary.Add(empty, new List<int>());
				dictionary[empty].Add(i);
			}
			else
			{
				dictionary[empty].Add(i);
			}
		}
		string[] array = dictionary.Keys.ToArray();
		Array.Sort(array, new HostNameComparer());
		IDictionary<string[], int[]> dictionary2 = new Dictionary<string[], int[]>();
		int argumentCount = 0;
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] key = ParsePattern(text, ref argumentCount);
			int[] array3 = dictionary[text].ToArray();
			Array.Sort(array3, new PatternComparer(patterns));
			dictionary2.Add(key, array3);
		}
		return dictionary2;
	}

	private static string GetHostName(string s)
	{
		int num = s.IndexOf('/');
		if (num == -1)
		{
			return s;
		}
		return s.Substring(0, num);
	}

	private static string[][] GeneratePatternTable()
	{
		if (patterns.Distinct().ToArray().Length != patterns.Length)
		{
			ULS.SendTraceTag(22824007u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, $"PatternCompression.GeneratePatternTable(): There are duplicate patterns in Patterns array. Please remove it before check in code change.");
			throw new FormatException($"Duplicate patterns in Patterns arry. Please remove it before check in code change.");
		}
		List<string[]> list = new List<string[]>();
		int argumentCount = 0;
		for (int i = 0; i < patterns.Length; i++)
		{
			if (patterns[i][0] == '/')
			{
				ULS.SendTraceTag(21803841u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, $"PatternCompression.GeneratePatternTable(): Invalid pattern format. Pattern: {patterns[i]}.");
				throw new FormatException($"Compression cannot start from /. Compression pattern: {patterns[i]}.");
			}
			list.Add(ParsePattern(patterns[i], ref argumentCount));
			argumentCountInPatterns[i] = argumentCount;
		}
		return list.ToArray();
	}

	internal static string[] ParsePattern(string pattern, ref int argumentCount)
	{
		if (string.IsNullOrEmpty(pattern))
		{
			ULS.SendTraceTag(21803842u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Pattern cannot be null or empty.");
			throw new ArgumentNullException("pattern");
		}
		int num = -1;
		int num2 = -1;
		bool flag = false;
		List<string> list = new List<string>();
		string empty = string.Empty;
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
					ULS.SendTraceTag(21803843u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Invalid pattern format. Reason: { happens after {.");
					throw new FormatException("Invalid pattern format. Reason: { happens after {.");
				}
				num = i;
				flag = ((num2 != -1 && num2 == num - 1) ? true : false);
				if (num2 != -1 && !flag)
				{
					list.Add(pattern.Substring(num2 + 1, num - num2 - 1));
				}
			}
			else if (pattern[i] == '}')
			{
				if (num2 > num)
				{
					ULS.SendTraceTag(21803844u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Invalid pattern format. Reason: } happens after }");
					throw new FormatException("Invalid pattern format. Reason: } happens after }");
				}
				if (num == -1)
				{
					ULS.SendTraceTag(21803845u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Invalid pattern format. Reason: } happens without { in front.");
					throw new FormatException("Invalid pattern format. Reason: } happens without { in front.");
				}
				num2 = i;
				empty = pattern.Substring(num + 1, num2 - num - 1);
				try
				{
					num5 = Convert.ToInt32(empty);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(21803846u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Invalid pattern number between { and }.");
					throw;
				}
				if (flag)
				{
					if (num4 == num3)
					{
						if (num5 >= num3)
						{
							ULS.SendTraceTag(21803847u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): For consecutive arguemnts, if prior argument number equals to current max argument number, this argument number must be less than current max number.");
							throw new FormatException("For consecutive arguemnts, if prior argument number equals to current max argument number, this argument number must be less than current max number.");
						}
					}
					else if (num4 < num3 && num5 > num3 + 1)
					{
						ULS.SendTraceTag(21803848u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): For consecutive arguemnts, if prior argument is less than current max argument number, this argument number must be less than or equal to current max argument number + 1.");
						throw new FormatException("For consecutive arguemnts, if prior argument is less than current max argument number, this argument number must be less than or equal to current max argument number + 1.");
					}
				}
				else
				{
					if (num4 == -1 && num5 != 0)
					{
						ULS.SendTraceTag(21803849u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Arg number must start from 0");
						throw new FormatException("Arg number must start from 0");
					}
					if (num5 != num4 + 1)
					{
						ULS.SendTraceTag(21803850u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, $"PatternCompression.ParsePattern(): Arg number {num5} must be equal to (prior arg number + 1)");
						throw new FormatException($"Arg number {num5} must be equal to (prior arg number + 1)");
					}
				}
				if (flag2 && num5 > 0)
				{
					ULS.SendTraceTag(21803851u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, $"PatternCompression.ParsePattern(): Violate pattern rule number 3: If the first argument is located before first /, it must be the only one argument before first /. Compression pattern: {pattern}");
					throw new FormatException($"Violate pattern rule number 3: If the first argument is located before first /, it must be the only one argument before first /. Compression pattern: {pattern}");
				}
				list.Add("{" + num5 + "}");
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
			ULS.SendTraceTag(21803852u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PatternCompression.ParsePattern(): Only find { but no }");
			throw new FormatException("Only find { but no }");
		}
		if (num2 != pattern.Length - 1)
		{
			list.Add(pattern.Substring(num2 + 1, pattern.Length - num2 - 1));
		}
		argumentCount = num3 + 1;
		return list.ToArray();
	}

	internal static bool Match(string src, string[] pattern, ref IList<string> args)
	{
		int num = 0;
		int num2 = 0;
		int num3 = -1;
		int num4 = -1;
		string empty = string.Empty;
		args.Clear();
		for (int i = 0; i < pattern.Length; i++)
		{
			empty = pattern[i];
			if (IsArg(empty))
			{
				num4 = GetArgNumber(empty);
				if (num4 >= args.Count)
				{
					num3 = num4;
					args.Add(string.Empty);
					if (i == pattern.Length - 1)
					{
						args[num3] = src.Substring(num2);
						num2 = src.Length;
					}
					continue;
				}
				empty = args[num4];
			}
			try
			{
				if (num3 == -1 || args[num3] != string.Empty)
				{
					if (string.Compare(src, num, empty, 0, empty.Length) != 0)
					{
						return false;
					}
				}
				else
				{
					num = src.IndexOf(empty, num, StringComparison.InvariantCulture);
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
			num += empty.Length;
			num2 = num;
		}
		if (num2 != src.Length)
		{
			return false;
		}
		foreach (string arg in args)
		{
			if (string.IsNullOrEmpty(arg))
			{
				return false;
			}
		}
		return true;
	}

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
					stringBuilder.Append(escapeCharactersForSlash);
				}
				else if (text[j] == '-')
				{
					stringBuilder.Append(escapeCharactersForDash);
				}
				else
				{
					stringBuilder.Append(text[j]);
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static bool IsArg(string s)
	{
		if (s[0] == '{' && s[s.Length - 1] == '}')
		{
			return true;
		}
		return false;
	}

	private static int GetArgNumber(string s)
	{
		return Convert.ToInt32(s.Substring(1, s.Length - 2));
	}

	private static string RemoveEscapeChar(string s)
	{
		char[] array = new char[s.Length];
		int num = 0;
		int num2 = 0;
		while (num < s.Length)
		{
			if (s[num] == escapeCharacter)
			{
				if (num + 1 < s.Length && s[num + 1] == escapeCharacter)
				{
					array[num2] = escapeCharacter;
					num++;
				}
				else
				{
					array[num2] = '/';
				}
			}
			else
			{
				array[num2] = s[num];
			}
			num++;
			num2++;
		}
		return new string(array, 0, num2);
	}

	private static string RemoveEscapeCharForShortDomainLinkType2(string s)
	{
		char[] array = new char[s.Length];
		int num = 0;
		int num2 = 0;
		while (num < s.Length)
		{
			if (s[num] == escapeCharactersForSlash[0] && num + 1 < s.Length)
			{
				if (s[num + 1] == escapeCharactersForSlash[1])
				{
					array[num2] = '/';
					num++;
				}
				else if (s[num + 1] == escapeCharactersForDash[1])
				{
					array[num2] = '-';
					num++;
				}
			}
			else
			{
				array[num2] = s[num];
			}
			num++;
			num2++;
		}
		return new string(array, 0, num2);
	}
}
