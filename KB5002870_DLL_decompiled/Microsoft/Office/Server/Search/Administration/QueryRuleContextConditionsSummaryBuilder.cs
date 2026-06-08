using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class QueryRuleContextConditionsSummaryBuilder
{
	private const string Seperator = ";";

	public string SourceConditionSummary { get; set; }

	public static string SourceConditionHeading => StringResourceManager.GetString(LocStringId.QueryRules_SourceConditionHeading_Text);

	public string UserSegmentConditionSummary { get; set; }

	public static string UserSegmentConditionHeading => StringResourceManager.GetString(LocStringId.QueryRules_UserSegmentConditionHeading_Text);

	public string CategoryConditionSummary { get; set; }

	public static string CategoryConditionHeading => StringResourceManager.GetString(LocStringId.QueryRules_CategoryConditionHeading_Text);

	public ContextConditionCollection Conditions { get; set; }

	public IEnumerable<Source> Sources { get; set; }

	public UserSegmentCollection UserSegments { get; set; }

	public QueryRuleContextConditionsSummaryBuilder(ContextConditionCollection conditions, IEnumerable<Source> activeSources, UserSegmentCollection userSegments)
	{
		DataVerification.ThrowIfNull(conditions, "ContextConditions");
		Conditions = conditions;
		Sources = activeSources;
		UserSegments = userSegments;
		Initialize();
	}

	private void Initialize()
	{
		InitializeSourceConditionsSummary(Conditions.Where((ContextCondition cond) => cond.Type == ContextConditionType.Source));
		InitializeUserSegmentConditionsSummary(Conditions.Where((ContextCondition cond) => cond.Type == ContextConditionType.UserSegment));
		InitializeCategoryConditionsSummary(Conditions.Where((ContextCondition cond) => cond.Type == ContextConditionType.Category));
	}

	private void InitializeCategoryConditionsSummary(IEnumerable<ContextCondition> categoryConditions)
	{
		if (categoryConditions == null || categoryConditions.Count() <= 0)
		{
			return;
		}
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
		if (taxonomySession == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (ContextCondition categoryCondition in categoryConditions)
		{
			if (!(categoryCondition is CategoryContextCondition categoryContextCondition))
			{
				continue;
			}
			Microsoft.SharePoint.Taxonomy.TermStore termStore = null;
			try
			{
				termStore = taxonomySession.TermStores[categoryContextCondition.TermStoreId];
			}
			catch (ArgumentOutOfRangeException ex)
			{
				ULS.SendTraceTag(2450630u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "TaxonomyService access failed with exception: {0}", Logs.ExceptionInfo((Exception)ex));
			}
			if (termStore == null)
			{
				continue;
			}
			TermSet termSet = termStore.GetTermSet(categoryContextCondition.TermSetId);
			if (termSet == null)
			{
				continue;
			}
			if (categoryContextCondition.TermId != Guid.Empty)
			{
				Term term = termSet.GetTerm(categoryContextCondition.TermId);
				if (term == null)
				{
					continue;
				}
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
				{
					(num == 0) ? string.Empty : ";",
					term.Name
				}));
			}
			else
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
				{
					(num == 0) ? string.Empty : ";",
					termSet.Name
				}));
			}
			num++;
		}
		CategoryConditionSummary = stringBuilder.ToString();
	}

	private void InitializeUserSegmentConditionsSummary(IEnumerable<ContextCondition> userSegmentCondtions)
	{
		if (userSegmentCondtions == null || userSegmentCondtions.Count() <= 0 || UserSegments == null || UserSegments.Count() <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (ContextCondition userSegmentCondtion in userSegmentCondtions)
		{
			UserSegmentContextCondition userSegmentCondition = userSegmentCondtion as UserSegmentContextCondition;
			if (userSegmentCondition != null)
			{
				UserSegment userSegment = UserSegments.FirstOrDefault((UserSegment userSegment2) => userSegment2.Id == userSegmentCondition.Id);
				if (userSegment != null)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
					{
						(num == 0) ? string.Empty : ";",
						userSegment.DisplayName
					}));
					num++;
				}
			}
		}
		UserSegmentConditionSummary = stringBuilder.ToString();
	}

	private void InitializeSourceConditionsSummary(IEnumerable<ContextCondition> sourceCondtions)
	{
		if (sourceCondtions == null || sourceCondtions.Count() <= 0 || Sources == null || Sources.Count() <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (ContextCondition sourceCondtion in sourceCondtions)
		{
			SourceContextCondition sourceCondition = sourceCondtion as SourceContextCondition;
			if (sourceCondition != null)
			{
				Source source = Sources.FirstOrDefault((Source source2) => source2.Id == sourceCondition.SourceId);
				if (source == null)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
					{
						(num == 0) ? string.Empty : ";",
						StringResourceManager.GetString(LocStringId.EditQueryRule_ResultSourceMissingError)
					}));
				}
				else
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
					{
						(num == 0) ? string.Empty : ";",
						source.Name
					}));
				}
				num++;
			}
		}
		SourceConditionSummary = stringBuilder.ToString();
	}
}
