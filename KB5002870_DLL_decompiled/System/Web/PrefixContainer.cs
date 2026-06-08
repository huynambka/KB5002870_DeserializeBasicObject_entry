using System.Collections.Generic;

namespace System.Web;

internal class PrefixContainer
{
	private class PrefixComparer : IComparer<string>
	{
		private string _prefix;

		public PrefixComparer(string prefix)
		{
			_prefix = prefix;
		}

		public int Compare(string x, string y)
		{
			string testString = (object.ReferenceEquals(x, _prefix) ? y : x);
			if (IsPrefixMatch(_prefix, testString))
			{
				return 0;
			}
			return StringComparer.OrdinalIgnoreCase.Compare(x, y);
		}
	}

	private readonly ICollection<string> _originalValues;

	private readonly string[] _sortedValues;

	internal PrefixContainer(ICollection<string> values)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		_originalValues = values;
		_sortedValues = _originalValues.ToArrayWithoutNulls();
		Array.Sort(_sortedValues, StringComparer.OrdinalIgnoreCase);
	}

	internal bool ContainsPrefix(string prefix)
	{
		if (prefix == null)
		{
			throw new ArgumentNullException("prefix");
		}
		if (prefix.Length == 0)
		{
			return _sortedValues.Length > 0;
		}
		PrefixComparer comparer = new PrefixComparer(prefix);
		bool flag = Array.BinarySearch(_sortedValues, prefix, comparer) > -1;
		if (!flag)
		{
			flag = Array.BinarySearch(_sortedValues, prefix + "[", comparer) > -1;
		}
		return flag;
	}

	internal IDictionary<string, string> GetKeysFromPrefix(string prefix)
	{
		IDictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string originalValue in _originalValues)
		{
			if (originalValue != null && originalValue.Length != prefix.Length)
			{
				if (prefix.Length == 0)
				{
					GetKeyFromEmptyPrefix(originalValue, dictionary);
				}
				else if (originalValue.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
				{
					GetKeyFromNonEmptyPrefix(prefix, originalValue, dictionary);
				}
			}
		}
		return dictionary;
	}

	private static void GetKeyFromEmptyPrefix(string entry, IDictionary<string, string> results)
	{
		int num = entry.IndexOf('.');
		int num2 = entry.IndexOf('[');
		int num3 = -1;
		if (num != -1)
		{
			num3 = ((num2 != -1) ? Math.Min(num, num2) : num);
		}
		else if (num2 != -1)
		{
			num3 = num2;
		}
		string text = ((num3 == -1) ? entry : entry.Substring(0, num3));
		results[text] = text;
	}

	private static void GetKeyFromNonEmptyPrefix(string prefix, string entry, IDictionary<string, string> results)
	{
		string text = null;
		string text2 = null;
		int num = prefix.Length + 1;
		switch (entry[prefix.Length])
		{
		default:
			return;
		case '.':
		{
			int num3 = entry.IndexOf('.', num);
			if (num3 == -1)
			{
				num3 = entry.Length;
			}
			text = entry.Substring(num, num3 - num);
			text2 = entry.Substring(0, num3);
			break;
		}
		case '[':
		{
			int num2 = entry.IndexOf(']', num);
			if (num2 == -1)
			{
				return;
			}
			text = entry.Substring(num, num2 - num);
			text2 = entry.Substring(0, num2 + 1);
			break;
		}
		}
		if (!results.ContainsKey(text))
		{
			results.Add(text, text2);
		}
	}

	internal static bool IsPrefixMatch(string prefix, string testString)
	{
		if (testString == null)
		{
			return false;
		}
		if (prefix.Length == 0)
		{
			return true;
		}
		if (prefix.Length > testString.Length)
		{
			return false;
		}
		if (!testString.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (testString.Length == prefix.Length)
		{
			return true;
		}
		char c = testString[prefix.Length];
		if (c == '.' || c == '[')
		{
			return true;
		}
		return false;
	}
}
