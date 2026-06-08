using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal class QLogStatsQueryListBuilder : QueryConditionVisitor
{
	private readonly string originalQuery;

	private readonly bool needSpace;

	private HashSet<string> addedQueries;

	public CultureInfo Culture { get; private set; }

	public bool SeenConditionThatNeedsQueryStatistics { get; private set; }

	public QLogStatsQueryListBuilder(string queryText, string language)
	{
		SeenConditionThatNeedsQueryStatistics = false;
		originalQuery = queryText;
		addedQueries = new HashSet<string>();
		Culture = CultureInfo.InvariantCulture;
		if (!string.IsNullOrEmpty(language))
		{
			try
			{
				Culture = new CultureInfo(language);
			}
			catch (CultureNotFoundException)
			{
			}
		}
		needSpace = !IsChineseJapanese();
	}

	private bool IsChineseJapanese()
	{
		if (Culture == CultureInfo.InvariantCulture)
		{
			return false;
		}
		int num = Culture.LCID & 0x3FF;
		if (num == 4 || num == 17)
		{
			return true;
		}
		return false;
	}

	public static bool NeedSpaceInAddedQueries(string language)
	{
		QLogStatsQueryListBuilder qLogStatsQueryListBuilder = new QLogStatsQueryListBuilder(string.Empty, language);
		return !qLogStatsQueryListBuilder.IsChineseJapanese();
	}

	public override void Visit(CommonQueryCondition condition)
	{
		SeenConditionThatNeedsQueryStatistics = true;
		if (condition.AdditionsCount <= 0)
		{
			return;
		}
		foreach (string addition in condition.Additions)
		{
			if (needSpace)
			{
				addedQueries.Add(addition + " " + originalQuery);
				addedQueries.Add(originalQuery + " " + addition);
			}
			else
			{
				addedQueries.Add(addition + originalQuery);
				addedQueries.Add(originalQuery + addition);
			}
		}
	}

	public override void Visit(CommonlyClickedPropertyCondition condition)
	{
		SeenConditionThatNeedsQueryStatistics = true;
	}

	public string[] GetQueries()
	{
		string[] array = new string[addedQueries.Count + 1];
		array[0] = originalQuery;
		addedQueries.CopyTo(array, 1);
		return array;
	}
}
