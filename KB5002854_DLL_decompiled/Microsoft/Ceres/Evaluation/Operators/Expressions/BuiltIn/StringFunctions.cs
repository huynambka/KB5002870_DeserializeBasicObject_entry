using System;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Ceres.Common.IOBuffer.Utf8;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

public static class StringFunctions
{
	[FunctionInfo("Checks whether the input string is null or empty.")]
	[Groups("Boolean")]
	[Groups("String")]
	public static bool? IsNullOrEmpty(string input)
	{
		return string.IsNullOrEmpty(input);
	}

	[FunctionInfo("Converts a string to lowercase.")]
	[Groups("String")]
	public static string ToLower(string arg)
	{
		return arg?.ToLowerInvariant();
	}

	[FunctionInfo("Converts an object to lowercase string representation.")]
	[Groups("String")]
	public static string ToLower(object arg)
	{
		return arg?.ToString().ToLowerInvariant();
	}

	[FunctionInfo("Converts a string to uppercase.")]
	[Groups("String")]
	public static string ToUpper(string arg)
	{
		return arg?.ToUpperInvariant();
	}

	[FunctionInfo("Finds the length of a string.")]
	[Groups("String")]
	public static int? Length(string arg)
	{
		return arg?.Length;
	}

	[FunctionInfo("Determines if a string starts with a specified prefix.")]
	[Groups("Boolean")]
	[Groups("String")]
	public static bool? StartsWith(string arg, string prefix)
	{
		if (arg == null || prefix == null)
		{
			return null;
		}
		return arg.StartsWith(prefix, StringComparison.Ordinal);
	}

	[FunctionInfo("Checks if a string ends with a given suffix.")]
	[Groups("Boolean")]
	[Groups("String")]
	public static bool? EndsWith(string arg, string suffix)
	{
		if (arg == null || suffix == null)
		{
			return null;
		}
		return arg.EndsWith(suffix, StringComparison.Ordinal);
	}

	[FunctionInfo("Extracts a substring from a string.")]
	[Groups("String")]
	public static string Substring(string arg, int? start, int? length)
	{
		if (arg == null || !start.HasValue || !length.HasValue)
		{
			return null;
		}
		return arg.Substring(start.Value, length.Value);
	}

	[FunctionInfo("Extracts a substring from a string.")]
	[Groups("String")]
	public static string Substring(string arg, int? start)
	{
		if (arg == null || !start.HasValue)
		{
			return null;
		}
		return arg.Substring(start.Value);
	}

	[FunctionInfo("Concatenates two strings.")]
	[Groups("String")]
	public static string Concat(string first, string second)
	{
		if (first == null && second == null)
		{
			return null;
		}
		return first + second;
	}

	[FunctionInfo("Locates the first occurrence of a string in another.")]
	[Groups("String")]
	public static int? IndexOf(string arg, string toFind)
	{
		if (arg == null || toFind == null)
		{
			return null;
		}
		return arg.IndexOf(toFind, StringComparison.Ordinal);
	}

	[FunctionInfo("Locates the last occurence of a string in another.")]
	[Groups("String")]
	public static int? LastIndexOf(string arg, string toFind)
	{
		if (arg == null || toFind == null)
		{
			return null;
		}
		return arg.LastIndexOf(toFind, StringComparison.Ordinal);
	}

	[FunctionInfo("Checks if a string is contained in another string.")]
	[Groups("Boolean")]
	[Groups("String")]
	public static bool? Contains(string arg, string contained)
	{
		if (arg == null || contained == null)
		{
			return null;
		}
		return arg.Contains(contained);
	}

	[FunctionInfo("Replaces all occurrences of a string in another.")]
	[Groups("String")]
	public static string Replace(string arg, string oldValue, string newValue)
	{
		if (arg == null || oldValue == null || newValue == null)
		{
			return null;
		}
		return arg.Replace(oldValue, newValue);
	}

	[FunctionInfo("Replaces all occurrences of a character in a string.")]
	[Groups("String")]
	public static string Replace(string arg, char? oldValue, char? newValue)
	{
		if (arg == null || !((int?)oldValue).HasValue || !((int?)newValue).HasValue)
		{
			return null;
		}
		return arg.Replace(oldValue.Value, newValue.Value);
	}

	[FunctionInfo("Returns the character represented by the integer.")]
	[Groups("String")]
	public static char? Char(int? value)
	{
		if (!value.HasValue)
		{
			return null;
		}
		return (char)value.Value;
	}

	[FunctionInfo("Returns the character represented by the integer as a string.")]
	[Groups("String")]
	public static string CharAsString(int? value)
	{
		if (!value.HasValue)
		{
			return null;
		}
		return new string((char)value.Value, 1);
	}

	[FunctionInfo("Removes all non alphanumeric characters from a string.")]
	[Groups("String")]
	public static string LettersAndDigits(string arg)
	{
		if (arg == null)
		{
			return arg;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in arg)
		{
			if (char.IsLetterOrDigit(c) || c == ' ')
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	[FunctionInfo("Removes a set of characters from a string.")]
	[Groups("String")]
	public static string Remove(string arg, string chars)
	{
		if (arg == null)
		{
			return arg;
		}
		if (string.IsNullOrEmpty(chars))
		{
			return arg;
		}
		char[] array = chars.ToCharArray();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in arg)
		{
			bool flag = false;
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] == c)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	[FunctionInfo("Encode a string to a SafeString.")]
	[Groups("String")]
	public static SafeString ToSafeString(string arg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		return new SafeString(arg);
	}

	[FunctionInfo("Trims a string.")]
	[Groups("String")]
	public static string Trim(string value)
	{
		return value?.Trim();
	}

	private static RegexOptions GetRegexOptions(RegexOptionConstant options)
	{
		RegexOptions regexOptions = RegexOptions.None;
		if (options == RegexOptionConstant.None)
		{
			regexOptions = regexOptions;
		}
		if (options == RegexOptionConstant.Compiled)
		{
			regexOptions |= RegexOptions.Compiled;
		}
		if (options == RegexOptionConstant.CultureInvariant)
		{
			regexOptions |= RegexOptions.CultureInvariant;
		}
		if (options == RegexOptionConstant.ECMAScript)
		{
			regexOptions |= RegexOptions.ECMAScript;
		}
		if (options == RegexOptionConstant.ExplicitCapture)
		{
			regexOptions |= RegexOptions.ExplicitCapture;
		}
		if (options == RegexOptionConstant.IgnoreCase)
		{
			regexOptions |= RegexOptions.IgnoreCase;
		}
		if (options == RegexOptionConstant.IgnorePatternWhitespace)
		{
			regexOptions |= RegexOptions.IgnorePatternWhitespace;
		}
		if (options == RegexOptionConstant.Multiline)
		{
			regexOptions |= RegexOptions.Multiline;
		}
		if (options == RegexOptionConstant.RightToLeft)
		{
			regexOptions |= RegexOptions.RightToLeft;
		}
		if (options == RegexOptionConstant.Singleline)
		{
			regexOptions |= RegexOptions.Singleline;
		}
		return regexOptions;
	}

	[FunctionInfo("Escapes the regular expression metacharacters from a string.")]
	[Groups("String")]
	public static string Escape(string pattern)
	{
		if (pattern == null)
		{
			return null;
		}
		return Regex.Escape(pattern);
	}

	[FunctionInfo("Unescapes the regular expression metacharacters from a string.")]
	[Groups("String")]
	public static string Unescape(string pattern)
	{
		if (pattern == null)
		{
			return null;
		}
		return Regex.Unescape(pattern);
	}

	[FunctionInfo("Check if the supplied regex have a match within the input string.")]
	[Groups("Boolean")]
	[Groups("String")]
	public static bool? IsMatch(string input, string pattern)
	{
		if (input == null || pattern == null)
		{
			return null;
		}
		return Regex.IsMatch(input, pattern);
	}

	[FunctionInfo("Given a set of regex options, checks if the supplied regex matches within the string.")]
	[Groups("Boolean")]
	[Groups("String")]
	public static bool? IsMatch(string input, string pattern, RegexOptionConstant options)
	{
		if (input == null || pattern == null)
		{
			return null;
		}
		return Regex.IsMatch(input, pattern, GetRegexOptions(options));
	}

	[FunctionInfo("Check if the supplied regex matches within the string starting from a specified position.")]
	[Groups("Boolean")]
	[Groups("String")]
	public static bool? IsMatch(string input, string pattern, int? start)
	{
		if (input == null || pattern == null || !start.HasValue)
		{
			return null;
		}
		Regex regex = new Regex(pattern);
		return regex.IsMatch(input, start.Value);
	}

	[FunctionInfo("Given a set of regex options, checks if the supplied regex matches within the string starting from a specified position.")]
	[Groups("Boolean")]
	[Groups("String")]
	public static bool? IsMatch(string input, string pattern, int? start, RegexOptionConstant options)
	{
		if (input == null || pattern == null || !start.HasValue)
		{
			return null;
		}
		return IsMatch(input.Substring(start.Value), pattern, options);
	}

	[FunctionInfo("Searches the string for the first occurence of the regex match.")]
	[Groups("String")]
	public static string Match(string input, string pattern)
	{
		if (input == null || pattern == null)
		{
			return null;
		}
		Match match = Regex.Match(input, pattern);
		if (!match.Success)
		{
			return null;
		}
		return match.Value;
	}

	[FunctionInfo("Given a set of regex options searches the string for the first occurence of the regex match.")]
	[Groups("String")]
	public static string Match(string input, string pattern, RegexOptionConstant options)
	{
		if (input == null || pattern == null)
		{
			return null;
		}
		Match match = Regex.Match(input, pattern, GetRegexOptions(options));
		if (!match.Success)
		{
			return null;
		}
		return match.Value;
	}

	[FunctionInfo("Searches the string for the first occurence of the regex match starting from a specified position.")]
	[Groups("String")]
	public static string Match(string input, string pattern, int? start)
	{
		if (input == null || pattern == null || !start.HasValue)
		{
			return null;
		}
		Regex regex = new Regex(pattern);
		Match match = regex.Match(input, start.Value);
		if (!match.Success)
		{
			return null;
		}
		return match.Value;
	}

	[FunctionInfo("Given a set of regex options, searches the string for the firstoccurence of the regex match starting from a specified position.")]
	[Groups("String")]
	public static string Match(string input, string pattern, int? start, RegexOptionConstant options)
	{
		if (input == null || pattern == null || !start.HasValue)
		{
			return null;
		}
		return Match(input.Substring(start.Value), pattern, options);
	}

	[FunctionInfo("Searches the string for the first occurence of the regex match withinthe substring starting from a specified position and having a specified length.")]
	[Groups("String")]
	public static string Match(string input, string pattern, int? start, int? length)
	{
		if (input == null || pattern == null || !start.HasValue || !length.HasValue)
		{
			return null;
		}
		if (input.Length - start < length)
		{
			length = input.Length - start;
		}
		Regex regex = new Regex(pattern);
		Match match = regex.Match(input, start.Value, length.Value);
		if (!match.Success)
		{
			return null;
		}
		return match.Value;
	}

	[FunctionInfo("Searches the string for the first occurence of the regex match withinthe substring starting from a specified position and having a specified length.")]
	[Groups("String")]
	public static string Match(string input, string pattern, int? start, int? length, RegexOptionConstant options)
	{
		if (input == null || pattern == null || !start.HasValue || !length.HasValue)
		{
			return null;
		}
		if (input.Length - start < length)
		{
			length = input.Length - start;
		}
		return Match(input.Substring(start.Value, length.Value), pattern, options);
	}

	[FunctionInfo("Searches the string for all ocurrences of the regex match.")]
	[Groups("String")]
	public static string[] Matches(string input, string pattern)
	{
		if (input == null || pattern == null)
		{
			return null;
		}
		MatchCollection matchCollection = Regex.Matches(input, pattern);
		string[] array = new string[matchCollection.Count];
		for (int i = 0; i < matchCollection.Count; i++)
		{
			array[i] = matchCollection[i].Value;
		}
		return array;
	}

	[FunctionInfo("Given a set of regex options, searches the string for all ocurrences of the regex match.")]
	[Groups("String")]
	public static string[] Matches(string input, string pattern, RegexOptionConstant options)
	{
		if (input == null || pattern == null)
		{
			return null;
		}
		MatchCollection matchCollection = Regex.Matches(input, pattern, GetRegexOptions(options));
		string[] array = new string[matchCollection.Count];
		for (int i = 0; i < matchCollection.Count; i++)
		{
			array[i] = matchCollection[i].Value;
		}
		return array;
	}

	[FunctionInfo("Searches the string for all ocurrences of the regex match starting from a specified position.")]
	[Groups("String")]
	public static string[] Matches(string input, string pattern, int? start)
	{
		if (input == null || pattern == null || !start.HasValue)
		{
			return null;
		}
		Regex regex = new Regex(pattern);
		MatchCollection matchCollection = regex.Matches(input, start.Value);
		string[] array = new string[matchCollection.Count];
		for (int i = 0; i <= matchCollection.Count; i++)
		{
			array[i] = matchCollection[i].Value;
		}
		return array;
	}

	[FunctionInfo("Given a set of regex options, searches the string for all ocurrences of the regex match starting from a specified position.")]
	[Groups("String")]
	public static string[] Matches(string input, string pattern, int? start, RegexOptionConstant options)
	{
		if (input == null || pattern == null || !start.HasValue)
		{
			return null;
		}
		return Matches(input.Substring(start.Value), pattern);
	}

	[FunctionInfo("Returns a string array that contains the substrings in this string that are delimited by a specified string.")]
	[Groups("String")]
	public static string[] Split(string input, string separator, StringSplitOptions options)
	{
		return input?.Split(new string[1] { separator }, options);
	}

	[FunctionInfo("Replaces all strings that match a specified regular expression. ")]
	[Groups("String")]
	public static string ReplaceRegex(string input, string pattern, string replacement)
	{
		if (input == null || pattern == null || replacement == null)
		{
			return null;
		}
		return Regex.Replace(input, pattern, replacement);
	}

	[FunctionInfo("Given a set of regex options, replaces all strings that match a specified regular expression. ")]
	[Groups("String")]
	public static string ReplaceRegex(string input, string pattern, string replacement, RegexOptionConstant options)
	{
		if (input == null || pattern == null || replacement == null)
		{
			return null;
		}
		return Regex.Replace(input, pattern, replacement, GetRegexOptions(options));
	}

	[FunctionInfo("Replaces specified number of strings that match a specified regular expression.")]
	[Groups("String")]
	public static string ReplaceRegex(string input, string pattern, string replacement, int? count)
	{
		if (input == null || pattern == null || replacement == null || !count.HasValue)
		{
			return null;
		}
		Regex regex = new Regex(pattern);
		return regex.Replace(input, replacement, count.Value);
	}

	[FunctionInfo("Given a set of regex options, replaces specified number of strings that match a specified regular expression.")]
	[Groups("String")]
	public static string ReplaceRegex(string input, string pattern, string replacement, int? count, RegexOptionConstant options)
	{
		if (input == null || pattern == null || replacement == null || !count.HasValue)
		{
			return null;
		}
		Regex regex = new Regex(pattern, GetRegexOptions(options));
		return regex.Replace(input, replacement, count.Value);
	}

	[FunctionInfo("Replaces specified number of strings that match a specified regular expression with a specified replacement string.")]
	[Groups("String")]
	public static string ReplaceRegex(string input, string pattern, string replacement, int? count, int? start)
	{
		if (input == null || pattern == null || replacement == null || !count.HasValue || !start.HasValue)
		{
			return null;
		}
		Regex regex = new Regex(pattern);
		return regex.Replace(input, replacement, count.Value, start.Value);
	}

	[FunctionInfo("Replaces specified number of strings that match a specified regular expression with a specified replacement string.")]
	[Groups("String")]
	public static string ReplaceRegex(string input, string pattern, string replacement, int? count, int? start, RegexOptionConstant options)
	{
		if (input == null || pattern == null || replacement == null || !count.HasValue || !start.HasValue)
		{
			return null;
		}
		Regex regex = new Regex(pattern, GetRegexOptions(options));
		return regex.Replace(input, replacement, count.Value, start.Value);
	}

	[FunctionInfo("Returns the index of the specified instance of regex match.")]
	[Groups("String")]
	public static int? IndexOfRegex(string input, string regex, int? instance)
	{
		if (input == null || regex == null || !instance.HasValue)
		{
			return null;
		}
		Regex regex2 = new Regex(regex);
		MatchCollection matchCollection = regex2.Matches(input);
		if (!(instance <= matchCollection.Count))
		{
			return null;
		}
		return matchCollection[instance.Value - 1].Index;
	}

	[FunctionInfo("Given set of regex options, returns the index of the specified instance of regex match.")]
	[Groups("String")]
	public static int? IndexOfRegex(string input, string regex, int? instance, RegexOptionConstant options)
	{
		if (input == null || regex == null || !instance.HasValue)
		{
			return null;
		}
		Regex regex2 = new Regex(regex, GetRegexOptions(options));
		MatchCollection matchCollection = regex2.Matches(input);
		if (!(instance <= matchCollection.Count))
		{
			return null;
		}
		return matchCollection[instance.Value - 1].Index;
	}

	[FunctionInfo("Returns the index of the first instance of regex match.")]
	[Groups("String")]
	public static int? IndexOfRegex(string input, string regex)
	{
		if (input == null || regex == null)
		{
			return null;
		}
		return IndexOfRegex(input, regex, 1);
	}

	[FunctionInfo("Given a set of regex options, returns the index of the first instance of regex match.")]
	[Groups("String")]
	public static int? IndexOfRegex(string input, string regex, RegexOptionConstant options)
	{
		if (input == null || regex == null)
		{
			return null;
		}
		return IndexOfRegex(input, regex, 1, options);
	}

	[FunctionInfo("Normalize a string value representation of a guid")]
	[Groups("String")]
	public static string TryNormalizeGuidString(string input)
	{
		if (input == null)
		{
			return null;
		}
		if (Guid.TryParse(input, out var result))
		{
			return result.ToString("D");
		}
		return input;
	}
}
