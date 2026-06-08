using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MemberQueryGenerator
{
	internal const int InternallyAddedDimensionPropertyCount = 2;

	private const string mdxListSeperator = ", ";

	private const string mdxStringOpenQuote = "\"";

	private const string mdxStringCloseQuote = "\"";

	private const string mdxIdentifyOpenQuote = "[";

	private const string mdxIdentifyCloseQuote = "]";

	private const string mdxSpace = " ";

	private MemberQueryGenerator()
	{
	}

	public static string GetMemberQuery(string memberSet, string dimensionPropertiesClause, CubeDef cube)
	{
		string text = AdomdUtils.Enquote(cube.Name, "[", "]");
		return string.Format(CultureInfo.InvariantCulture, "SELECT {0} {1} ON 0, {{}} ON 1 FROM {2}", memberSet, dimensionPropertiesClause, text);
	}

	public static string GetDimensionPropertiesClause(string[] userSuppliedProperties)
	{
		string text = "DIMENSION PROPERTIES MEMBER_NAME, MEMBER_TYPE";
		if (userSuppliedProperties.Length > 0)
		{
			text = text + ",  " + string.Join(", ", userSuppliedProperties);
		}
		return text;
	}

	public static string GetBaseSetMemberChilden(Member parentMember)
	{
		return string.Format(CultureInfo.InvariantCulture, "ADDCALCULATEDMEMBERS( {0}.CHILDREN )", parentMember.UniqueName);
	}

	public static string GetBaseSetLevelMembers(Level level)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}.ALLMEMBERS", level.UniqueName);
	}

	public static string GetFilteredAndRangedMemberSet(string baseSet, string hierarchyUniqueName, long start, long count, MemberFilter[] filters)
	{
		string text;
		if (filters.Length > 0)
		{
			string filterExpression = GetFilterExpression(hierarchyUniqueName, filters);
			text = GetSetWithFilter(baseSet, filterExpression);
		}
		else
		{
			text = baseSet;
		}
		if (count > -1)
		{
			return GetSetWithRange(text, start, count);
		}
		return text;
	}

	private static string GetSetWithRange(string filteredSet, long start, long count)
	{
		return string.Format(CultureInfo.InvariantCulture, "SUBSET( {0}, {1}, {2} )", filteredSet, start, count);
	}

	private static string GetSetWithFilter(string baseSet, string filterExpression)
	{
		return string.Format(CultureInfo.InvariantCulture, "FILTER( {0}, {1} )", baseSet, filterExpression);
	}

	private static string GetFilterExpression(string hierarchyUniqueName, MemberFilter[] filters)
	{
		string[] array = new string[filters.Length];
		for (int i = 0; i < filters.Length; i++)
		{
			array[i] = "( " + GetIndividualFilter(hierarchyUniqueName, filters[i]) + " )";
		}
		return string.Join(" AND ", array);
	}

	private static string GetIndividualFilter(string hierarchyUniqueName, MemberFilter filter)
	{
		string propertyReference = GetPropertyReference(hierarchyUniqueName, filter.PropertyName);
		return filter.FilterType switch
		{
			MemberFilterType.Equals => GetEqualFilter(propertyReference, filter.PropertyValue), 
			MemberFilterType.BeginsWith => GetBeginsWithFilter(propertyReference, filter.PropertyValue), 
			MemberFilterType.EndsWith => GetEndsWithFilter(propertyReference, filter.PropertyValue), 
			MemberFilterType.Contains => GetContainsFilter(propertyReference, filter.PropertyValue), 
			_ => GetEqualFilter(propertyReference, filter.PropertyValue), 
		};
	}

	private static string GetPropertyReference(string hierarchyUniqueName, string propertyName)
	{
		string text;
		if (propertyName == "Name" || propertyName == "UniqueName")
		{
			text = propertyName;
		}
		else
		{
			propertyName = EnquoteMdxString(propertyName);
			text = string.Format(CultureInfo.InvariantCulture, "Properties({0})", propertyName);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}.CurrentMember.{1}", hierarchyUniqueName, text);
	}

	private static string GetEqualFilter(string propertyReference, string propertyValue)
	{
		propertyValue = EnquoteMdxString(propertyValue);
		return string.Format(CultureInfo.InvariantCulture, "{0} = {1}", propertyReference, propertyValue);
	}

	private static string GetBeginsWithFilter(string propertyReference, string propertyValue)
	{
		int length = propertyValue.Length;
		propertyValue = EnquoteMdxString(propertyValue);
		return string.Format(CultureInfo.InvariantCulture, "LEFT( {0}, {1} ) = {2}", propertyReference, length, propertyValue);
	}

	private static string GetEndsWithFilter(string propertyReference, string propertyValue)
	{
		int length = propertyValue.Length;
		propertyValue = EnquoteMdxString(propertyValue);
		return string.Format(CultureInfo.InvariantCulture, "RIGHT( {0}, {1} ) = {2}", propertyReference, length, propertyValue);
	}

	private static string GetContainsFilter(string propertyReference, string propertyValue)
	{
		propertyValue = EnquoteMdxString(propertyValue);
		return string.Format(CultureInfo.InvariantCulture, "INSTR( {0}, {1} ) > 0", propertyReference, propertyValue);
	}

	private static string EnquoteMdxString(string stringValue)
	{
		return AdomdUtils.Enquote(stringValue, "\"", "\"");
	}
}
