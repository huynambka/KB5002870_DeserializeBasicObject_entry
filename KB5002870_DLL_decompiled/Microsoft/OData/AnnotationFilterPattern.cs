using System;

namespace Microsoft.OData;

internal abstract class AnnotationFilterPattern : IComparable<AnnotationFilterPattern>
{
	private sealed class WildCardPattern : AnnotationFilterPattern
	{
		internal WildCardPattern(bool isExclude)
			: base("*", isExclude)
		{
		}

		internal override bool Matches(string annotationName)
		{
			return true;
		}
	}

	private sealed class StartsWithPattern : AnnotationFilterPattern
	{
		internal StartsWithPattern(string pattern, bool isExclude)
			: base(pattern, isExclude)
		{
		}

		internal override bool Matches(string annotationName)
		{
			return annotationName.StartsWith(Pattern, StringComparison.Ordinal);
		}
	}

	private sealed class ExactMatchPattern : AnnotationFilterPattern
	{
		internal ExactMatchPattern(string pattern, bool isExclude)
			: base(pattern, isExclude)
		{
		}

		internal override bool Matches(string annotationName)
		{
			return annotationName.Equals(Pattern, StringComparison.Ordinal);
		}
	}

	private const char NamespaceSeparator = '.';

	private const char ExcludeOperator = '-';

	private const string WildCard = "*";

	private const string DotStar = ".*";

	internal static readonly AnnotationFilterPattern IncludeAllPattern = new WildCardPattern(isExclude: false);

	internal static readonly AnnotationFilterPattern ExcludeAllPattern = new WildCardPattern(isExclude: true);

	protected readonly string Pattern;

	private readonly bool isExclude;

	internal virtual bool IsExclude => isExclude;

	private AnnotationFilterPattern(string pattern, bool isExclude)
	{
		this.isExclude = isExclude;
		Pattern = pattern;
	}

	public int CompareTo(AnnotationFilterPattern other)
	{
		ExceptionUtils.CheckArgumentNotNull(other, "other");
		int num = ComparePatternPriority(Pattern, other.Pattern);
		if (num == 0)
		{
			if (IsExclude != other.IsExclude)
			{
				if (!IsExclude)
				{
					return 1;
				}
				return -1;
			}
			return 0;
		}
		return num;
	}

	internal static AnnotationFilterPattern Create(string pattern)
	{
		ValidatePattern(pattern);
		bool flag = RemoveExcludeOperator(ref pattern);
		if (pattern == "*")
		{
			if (!flag)
			{
				return IncludeAllPattern;
			}
			return ExcludeAllPattern;
		}
		if (pattern.EndsWith(".*", StringComparison.Ordinal))
		{
			return new StartsWithPattern(pattern.Substring(0, pattern.Length - 1), flag);
		}
		return new ExactMatchPattern(pattern, flag);
	}

	internal static void Sort(AnnotationFilterPattern[] pattersToSort)
	{
		Array.Sort(pattersToSort);
	}

	internal abstract bool Matches(string annotationName);

	private static int ComparePatternPriority(string pattern1, string pattern2)
	{
		if (pattern1 == pattern2)
		{
			return 0;
		}
		if (pattern1 == "*")
		{
			return 1;
		}
		if (pattern2 == "*")
		{
			return -1;
		}
		if (pattern1.StartsWith(pattern2, StringComparison.Ordinal))
		{
			return -1;
		}
		if (pattern2.StartsWith(pattern1, StringComparison.Ordinal))
		{
			return 1;
		}
		return 0;
	}

	private static bool RemoveExcludeOperator(ref string pattern)
	{
		if (pattern[0] == '-')
		{
			pattern = pattern.Substring(1);
			return true;
		}
		return false;
	}

	private static void ValidatePattern(string pattern)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(pattern, "pattern");
		string pattern2 = pattern;
		RemoveExcludeOperator(ref pattern2);
		if (pattern2 == "*")
		{
			return;
		}
		string[] array = pattern2.Split('.');
		int num = array.Length;
		if (num == 1)
		{
			throw new ArgumentException(Strings.AnnotationFilterPattern_InvalidPatternMissingDot(pattern));
		}
		for (int i = 0; i < num; i++)
		{
			string text = array[i];
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(Strings.AnnotationFilterPattern_InvalidPatternEmptySegment(pattern));
			}
			if (text != "*" && text.Contains("*"))
			{
				throw new ArgumentException(Strings.AnnotationFilterPattern_InvalidPatternWildCardInSegment(pattern));
			}
			bool flag = i + 1 == num;
			if (text == "*" && !flag)
			{
				throw new ArgumentException(Strings.AnnotationFilterPattern_InvalidPatternWildCardMustBeInLastSegment(pattern));
			}
		}
	}
}
