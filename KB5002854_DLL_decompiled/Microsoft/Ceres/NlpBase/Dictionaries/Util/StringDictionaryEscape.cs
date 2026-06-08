using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Microsoft.Ceres.NlpBase.Dictionaries.Util;

public static class StringDictionaryEscape
{
	public static char AttributeSeparator { get; private set; }

	public static char ValueSeparator { get; private set; }

	public static char EscapeCharacter { get; private set; }

	static StringDictionaryEscape()
	{
		AttributeSeparator = '/';
		ValueSeparator = '|';
		EscapeCharacter = '\\';
	}

	public static string Escape(string input)
	{
		StringBuilder stringBuilder = null;
		int num = 0;
		int length = input.Length;
		for (int i = 0; i < length; i++)
		{
			char c = input[i];
			if (c == ValueSeparator || c == AttributeSeparator || c == EscapeCharacter)
			{
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder();
				}
				stringBuilder.Append(input, num, i - num);
				stringBuilder.Append(EscapeCharacter);
				stringBuilder.Append(c);
				num = i + 1;
			}
		}
		if (stringBuilder == null)
		{
			return input;
		}
		stringBuilder.Append(input.Substring(num, length - num));
		return stringBuilder.ToString();
	}

	public static IEnumerable<string> SplitValues(string input)
	{
		if (input == null)
		{
			yield break;
		}
		int inputLength = input.Length;
		int position = 0;
		for (int i = 0; i < inputLength; i++)
		{
			char c = input[i];
			if (c == EscapeCharacter)
			{
				i++;
			}
			else if (c == ValueSeparator)
			{
				yield return input.Substring(position, i - position);
				position = i + 1;
			}
		}
		if (position == 0)
		{
			yield return input;
		}
		else
		{
			yield return input.Substring(position, inputLength - position);
		}
	}

	public static int RetrieveDictionaryWeight(string value)
	{
		return RetrieveDictionaryWeightFromAttributes(RetrieveSingleAttributes(value));
	}

	public static IEnumerable<KeyValuePair<string, string>> RetrieveSingleAttributes(string value)
	{
		using (IEnumerator<string> enumerator = SplitValues(value).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				return SplitAttributes(current);
			}
		}
		return Enumerable.Empty<KeyValuePair<string, string>>();
	}

	public static int RetrieveDictionaryWeightFromAttributes(IEnumerable<KeyValuePair<string, string>> attributes)
	{
		foreach (KeyValuePair<string, string> attribute in attributes)
		{
			if (attribute.Key.ToUpper(CultureInfo.InvariantCulture).Equals("VALUE") && int.TryParse(attribute.Value, out var result))
			{
				return result;
			}
		}
		return -1;
	}

	public static IEnumerable<KeyValuePair<string, string>> SplitAttributes(string input)
	{
		using IEnumerator<string> enumerator = Split(input).GetEnumerator();
		while (enumerator.MoveNext())
		{
			string key = enumerator.Current;
			if (!enumerator.MoveNext())
			{
				break;
			}
			yield return new KeyValuePair<string, string>(key, enumerator.Current);
		}
	}

	internal static IEnumerable<string> Split(string input)
	{
		int inputLength = input.Length;
		int position = 0;
		StringBuilder sb = null;
		for (int i = 0; i < inputLength; i++)
		{
			char c = input[i];
			if (c == EscapeCharacter)
			{
				if (sb == null)
				{
					sb = new StringBuilder();
				}
				sb.Append(input.Substring(position, i - position));
				position = i + 1;
				i++;
				if (i < inputLength)
				{
					c = input[i];
					sb.Append(c);
					position++;
				}
			}
			else if (c == AttributeSeparator)
			{
				if (sb == null)
				{
					yield return input.Substring(position, i - position);
				}
				else
				{
					sb.Append(input.Substring(position, i - position));
					yield return sb.ToString();
				}
				sb = null;
				position = i + 1;
			}
		}
		if (position == 0)
		{
			yield return input;
			yield break;
		}
		if (sb == null)
		{
			yield return input.Substring(position, inputLength - position);
			yield break;
		}
		sb.Append(input, position, inputLength - position);
		yield return sb.ToString();
	}
}
