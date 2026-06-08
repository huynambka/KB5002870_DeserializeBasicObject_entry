using System.Linq;

namespace Microsoft.OData;

internal class AnnotationFilter
{
	private sealed class IncludeAllFilter : AnnotationFilter
	{
		internal IncludeAllFilter()
			: base(new AnnotationFilterPattern[0])
		{
		}

		internal override bool Matches(string annotationName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(annotationName, "annotationName");
			return true;
		}
	}

	private sealed class ExcludeAllFilter : AnnotationFilter
	{
		internal ExcludeAllFilter()
			: base(new AnnotationFilterPattern[0])
		{
		}

		internal override bool Matches(string annotationName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(annotationName, "annotationName");
			return false;
		}
	}

	private static readonly AnnotationFilter IncludeAll = new IncludeAllFilter();

	private static readonly AnnotationFilter ExcludeAll = new ExcludeAllFilter();

	private static readonly char[] AnnotationFilterPatternSeparator = new char[1] { ',' };

	private readonly AnnotationFilterPattern[] prioritizedPatternsToMatch;

	private AnnotationFilter(AnnotationFilterPattern[] prioritizedPatternsToMatch)
	{
		this.prioritizedPatternsToMatch = prioritizedPatternsToMatch;
	}

	internal static AnnotationFilter Create(string filter)
	{
		if (string.IsNullOrEmpty(filter))
		{
			return ExcludeAll;
		}
		AnnotationFilterPattern[] array = (from pattern in filter.Split(AnnotationFilterPatternSeparator)
			select AnnotationFilterPattern.Create(pattern.Trim())).ToArray();
		AnnotationFilterPattern.Sort(array);
		if (array[0] == AnnotationFilterPattern.IncludeAllPattern)
		{
			return IncludeAll;
		}
		if (array[0] == AnnotationFilterPattern.ExcludeAllPattern)
		{
			return ExcludeAll;
		}
		return new AnnotationFilter(array);
	}

	internal static AnnotationFilter CreateInclueAllFilter()
	{
		return new IncludeAllFilter();
	}

	internal virtual bool Matches(string annotationName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(annotationName, "annotationName");
		AnnotationFilterPattern[] array = prioritizedPatternsToMatch;
		foreach (AnnotationFilterPattern annotationFilterPattern in array)
		{
			if (annotationFilterPattern.Matches(annotationName))
			{
				return !annotationFilterPattern.IsExclude;
			}
		}
		return false;
	}
}
