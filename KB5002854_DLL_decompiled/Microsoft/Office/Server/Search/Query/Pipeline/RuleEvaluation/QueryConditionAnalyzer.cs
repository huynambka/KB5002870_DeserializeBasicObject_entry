using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal class QueryConditionAnalyzer : QueryConditionVisitor
{
	private const string AnnotationAttributeNameForTaxonomyDictionaryId = "D";

	private const string AnnotationAttributeNameForTaxonomyTermId = "T";

	private static string componentName = typeof(QueryConditionAnalyzer).FullName;

	private Guid tenantId;

	private ClassifierInput input;

	private IList<KeywordLookup> keywordLookups;

	private QLogQueryStatistics queryStatistics;

	private IList<QuerySegment> querySegments;

	private SortedSet<long> properSuffixStarts;

	private SortedSet<long> properPrefixEnds;

	private Dictionary<Guid, PositionInQuery> keywordCandidates;

	private List<IAnnotation> entityAnnotations;

	public QueryConditionEvaluationRecord CurrentEvaluationResult { get; private set; }

	public QueryConditionAnalyzer(Guid tenantId, ClassifierInput classifierInput, IList<KeywordLookup> keywordLookups, QLogQueryStatistics queryStatistics)
	{
		DataVerification.ThrowIfNull((object)classifierInput, "classifierInput");
		input = classifierInput;
		this.keywordLookups = keywordLookups;
		this.queryStatistics = queryStatistics;
		this.tenantId = tenantId;
	}

	private void GenerateQuerySegments()
	{
		StringNormalizer normalizer = new StringNormalizer(input.Language);
		QuerySegmentGenerator querySegmentGenerator = new QuerySegmentGenerator(normalizer);
		querySegments = querySegmentGenerator.Generate(input.QueryTextField, input.TokenAnnotationName);
		properSuffixStarts = new SortedSet<long>(from s in querySegments
			where (int)s.Position.Where == 4
			select s.Position.Start);
		properPrefixEnds = new SortedSet<long>(from s in querySegments
			where (int)s.Position.Where == 2
			select s.Position.End);
	}

	private void GenerateKeywordCandidates()
	{
		keywordCandidates = new Dictionary<Guid, PositionInQuery>();
		if (keywordLookups == null || keywordLookups.Count == 0)
		{
			return;
		}
		if (querySegments == null)
		{
			GenerateQuerySegments();
		}
		foreach (KeywordLookup keywordLookup in keywordLookups)
		{
			keywordLookup.LookupCandidates(querySegments, keywordCandidates);
		}
	}

	public override void Visit(KeywordCondition condition)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected I4, but got Unknown
		CurrentEvaluationResult = null;
		if (keywordCandidates == null)
		{
			GenerateKeywordCandidates();
		}
		if (!keywordCandidates.TryGetValue(((QueryCondition)condition).Id, out var value))
		{
			return;
		}
		List<BoundVariable> list = new List<BoundVariable>();
		foreach (BoundVariableDefinition boundVariable in ((QueryCondition)condition).BoundVariables)
		{
			BoundVariableOrigin origin = boundVariable.Origin;
			switch (origin - 1)
			{
			case 0:
				list.Add(new BoundVariable
				{
					Definition = boundVariable,
					StringValue = input.QueryTextString()
				});
				break;
			case 1:
				list.Add(new BoundVariable
				{
					Definition = boundVariable,
					StringValue = input.QueryTextString(value.Start, value.End)
				});
				break;
			case 2:
				list.Add(new BoundVariable
				{
					Definition = boundVariable,
					StringValue = input.QueryTextString(value.RemainderStart, value.RemainderEnd)
				});
				break;
			}
		}
		CurrentEvaluationResult = new QueryConditionEvaluationRecord
		{
			QueryCondition = (QueryCondition)(object)condition,
			Confidence = (QueryConditionConfidence)1,
			BoundVariables = list
		};
	}

	public override void Visit(PeopleNameCondition condition)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected I4, but got Unknown
		CurrentEvaluationResult = null;
		IAnnotationStoreReader val = ((IAnnotatableField)input.QueryTextField).AnnotationStore.OpenReader();
		try
		{
			IAnnotation val2 = AnnotationStoreReaderConvenience.Query(val, (Func<IAnnotation, bool>)delegate(IAnnotation x)
			{
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				if (x.Name == input.EntityAnnotationName)
				{
					Range range = x.Range;
					if (((Range)(ref range)).Start == input.QueryTextStart)
					{
						Range range2 = x.Range;
						if (((Range)(ref range2)).End == input.QueryTextEnd)
						{
							return x.Attributes.Any((KeyValuePair<string, string> a) => a.Key == "DID" && a.Value == "b8fd3c4e-7360-4db1-85a7-02f774dc1e58");
						}
					}
				}
				return false;
			}, false).FirstOrDefault();
			if (val2 == null)
			{
				return;
			}
			List<BoundVariable> list = new List<BoundVariable>();
			KeyValuePair<string, string> keyValuePair = val2.Attributes.FirstOrDefault((KeyValuePair<string, string> a) => a.Key == "altname");
			if (keyValuePair.Value == null)
			{
				return;
			}
			foreach (BoundVariableDefinition boundVariable in ((QueryCondition)condition).BoundVariables)
			{
				BoundVariableOrigin origin = boundVariable.Origin;
				switch (origin - 1)
				{
				case 0:
					list.Add(new BoundVariable
					{
						Definition = boundVariable,
						StringValue = keyValuePair.Value
					});
					break;
				case 1:
					list.Add(new BoundVariable
					{
						Definition = boundVariable,
						StringValue = keyValuePair.Value
					});
					break;
				case 2:
					list.Add(new BoundVariable
					{
						Definition = boundVariable,
						StringValue = string.Empty
					});
					break;
				}
			}
			CurrentEvaluationResult = new QueryConditionEvaluationRecord
			{
				QueryCondition = (QueryCondition)(object)condition,
				Confidence = (QueryConditionConfidence)1,
				BoundVariables = list
			};
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void Visit(CommonQueryCondition condition)
	{
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Invalid comparison between Unknown and I4
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Invalid comparison between Unknown and I4
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Invalid comparison between Unknown and I4
		CurrentEvaluationResult = null;
		if (queryStatistics == null || queryStatistics.IsUnpromising)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2200259u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Condition {0}: No query log statistics is available.", new object[1] { ((QueryCondition)condition).Id });
			}
			return;
		}
		int queryCountBySourceAtLevel = queryStatistics.GetQueryCountBySourceAtLevel(input.CurrentSourceId, input.CurrentSiteId, input.CurrentWebId, (SearchObjectLevel)0);
		int num = 0;
		string text = input.QueryTextString();
		string bestAddition = string.Empty;
		string bestFullQuery = text;
		int bestQueryCount = 0;
		if (condition.AdditionsCount > 0)
		{
			bool flag = QLogStatsQueryListBuilder.NeedSpaceInAddedQueries(input.Language);
			foreach (string addition in condition.Additions)
			{
				if (flag)
				{
					num += queryStatistics.GetQueryCountBySourceAtLevel(addition + " " + text, condition.SourceId, input.CurrentSiteId, input.CurrentWebId, ((QueryCondition)condition).Parent.Owner.Level, addition, ref bestAddition, ref bestFullQuery, ref bestQueryCount);
					num += queryStatistics.GetQueryCountBySourceAtLevel(text + " " + addition, condition.SourceId, input.CurrentSiteId, input.CurrentWebId, ((QueryCondition)condition).Parent.Owner.Level, addition, ref bestAddition, ref bestFullQuery, ref bestQueryCount);
				}
				else
				{
					num += queryStatistics.GetQueryCountBySourceAtLevel(addition + text, condition.SourceId, input.CurrentSiteId, input.CurrentWebId, ((QueryCondition)condition).Parent.Owner.Level, addition, ref bestAddition, ref bestFullQuery, ref bestQueryCount);
					num += queryStatistics.GetQueryCountBySourceAtLevel(text + addition, condition.SourceId, input.CurrentSiteId, input.CurrentWebId, ((QueryCondition)condition).Parent.Owner.Level, addition, ref bestAddition, ref bestFullQuery, ref bestQueryCount);
				}
			}
		}
		else
		{
			num = queryStatistics.GetQueryCountBySourceAtLevel(condition.SourceId, input.CurrentSiteId, input.CurrentWebId, ((QueryCondition)condition).Parent.Owner.Level);
		}
		int queryVolumeBySource = queryStatistics.GetQueryVolumeBySource(input.CurrentSourceId);
		int queryVolumeBySource2 = queryStatistics.GetQueryVolumeBySource(condition.SourceId);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2200260u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Condition {0}: currentSourceQueryCount={1}, conditionSourceQueryCount={2}, currentSourceQueryVolume={3}, conditionSourceQueryVolume={4}, bestAddition=[{5}], bestQueryCount={6}", new object[7]
			{
				((QueryCondition)condition).Id,
				queryCountBySourceAtLevel,
				num,
				queryVolumeBySource,
				queryVolumeBySource2,
				bestAddition,
				bestQueryCount
			});
		}
		if (queryVolumeBySource2 < 1 || num < 1)
		{
			return;
		}
		if (queryVolumeBySource > 0 && queryCountBySourceAtLevel > 0)
		{
			double num2 = 1.0 * (double)num * (double)queryVolumeBySource / (double)queryVolumeBySource2 / (double)queryCountBySourceAtLevel;
			if (num2 <= condition.Threshold)
			{
				return;
			}
		}
		List<BoundVariable> list = new List<BoundVariable>();
		foreach (BoundVariableDefinition boundVariable in ((QueryCondition)condition).BoundVariables)
		{
			if ((int)boundVariable.Origin == 1)
			{
				list.Add(new BoundVariable
				{
					Definition = boundVariable,
					StringValue = bestFullQuery
				});
			}
			else if ((int)boundVariable.Origin == 2)
			{
				list.Add(new BoundVariable
				{
					Definition = boundVariable,
					StringValue = bestAddition
				});
			}
			else if ((int)boundVariable.Origin == 3)
			{
				list.Add(new BoundVariable
				{
					Definition = boundVariable,
					StringValue = input.QueryTextString()
				});
			}
		}
		CurrentEvaluationResult = new QueryConditionEvaluationRecord
		{
			QueryCondition = (QueryCondition)(object)condition,
			Confidence = (QueryConditionConfidence)2,
			BoundVariables = list
		};
	}

	public override void Visit(RegularExpressionCondition condition)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Invalid comparison between Unknown and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		CurrentEvaluationResult = null;
		if (!((QueryCondition)condition).Parent.IsSystem && SPSearchUtility.IsNonDefaultTenant(tenantId))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2888346u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "Ignoring regular expression condition {0} as unsafe in spo.", new object[1] { ((QueryCondition)condition).Id });
			}
		}
		else
		{
			if (condition.Regex == null)
			{
				return;
			}
			Match match = condition.Regex.Match(input.QueryTextString());
			if (!match.Success)
			{
				return;
			}
			List<BoundVariable> list = new List<BoundVariable>();
			foreach (BoundVariableDefinition boundVariable in ((QueryCondition)condition).BoundVariables)
			{
				BoundVariableOrigin origin = boundVariable.Origin;
				if ((int)origin != 1)
				{
					if ((int)origin == 4)
					{
						Group obj = match.Groups[boundVariable.Name];
						if (obj.Success)
						{
							list.Add(new BoundVariable
							{
								Definition = boundVariable,
								StringValue = obj.Value
							});
						}
					}
				}
				else
				{
					list.Add(new BoundVariable
					{
						Definition = boundVariable,
						StringValue = input.QueryTextString()
					});
				}
			}
			CurrentEvaluationResult = new QueryConditionEvaluationRecord
			{
				QueryCondition = (QueryCondition)(object)condition,
				Confidence = (QueryConditionConfidence)1,
				BoundVariables = list
			};
		}
	}

	private static int PropertyNameToPropertyId(string propertyName)
	{
		return propertyName.ToUpperInvariant() switch
		{
			"CONTENTCLASS" => 261, 
			"GENRE" => 647, 
			_ => 0, 
		};
	}

	public override void Visit(CommonlyClickedPropertyCondition condition)
	{
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Invalid comparison between Unknown and I4
		CurrentEvaluationResult = null;
		if (queryStatistics == null || queryStatistics.IsUnpromising)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2200261u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Condition {0}: No query log statistics is available.", new object[1] { ((QueryCondition)condition).Id });
			}
			return;
		}
		PropertyNameToPropertyId(condition.PropertyName);
		float smoothedClickCount = queryStatistics.GetSmoothedClickCount(condition.ResultItemTypeIds);
		if (smoothedClickCount < 1f)
		{
			return;
		}
		int totalClickCount = queryStatistics.GetTotalClickCount(input.CurrentSourceId, input.CurrentSiteId, input.CurrentWebId);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2200262u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Condition {0}: conditionValueClicks={1}, totalClicks={2}", new object[3]
			{
				((QueryCondition)condition).Id,
				smoothedClickCount,
				totalClickCount
			});
		}
		if (smoothedClickCount < (float)totalClickCount && 1.0 * (double)smoothedClickCount / (double)((float)totalClickCount - smoothedClickCount) <= condition.Threshold)
		{
			return;
		}
		List<BoundVariable> list = new List<BoundVariable>();
		foreach (BoundVariableDefinition boundVariable in ((QueryCondition)condition).BoundVariables)
		{
			if ((int)boundVariable.Origin == 1)
			{
				list.Add(new BoundVariable
				{
					Definition = boundVariable,
					StringValue = input.QueryTextString()
				});
			}
		}
		CurrentEvaluationResult = new QueryConditionEvaluationRecord
		{
			QueryCondition = (QueryCondition)(object)condition,
			Confidence = (QueryConditionConfidence)2,
			BoundVariables = list
		};
	}

	private void PopulateEntityAnnotations()
	{
		IAnnotationStoreReader val = ((IAnnotatableField)input.QueryTextField).AnnotationStore.OpenReader();
		try
		{
			IEnumerable<IAnnotation> collection = AnnotationStoreReaderConvenience.Query(val, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == input.EntityAnnotationName && x.Attributes.Any((KeyValuePair<string, string> a) => a.Key == "D") && x.Attributes.Any((KeyValuePair<string, string> a) => a.Key == "T")), false);
			entityAnnotations = new List<IAnnotation>(collection);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void Visit(TaxonomyDictionaryCondition condition)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected I4, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		CurrentEvaluationResult = null;
		if (entityAnnotations == null)
		{
			PopulateEntityAnnotations();
		}
		if (entityAnnotations.Count < 1)
		{
			return;
		}
		if (querySegments == null)
		{
			GenerateQuerySegments();
		}
		string text = condition.DictionaryId.ToString(CultureInfo.InvariantCulture);
		PositionInQuery positionInQuery = new PositionInQuery
		{
			Start = 0L,
			End = 0L
		};
		List<Guid> list = new List<Guid>();
		foreach (IAnnotation entityAnnotation in entityAnnotations)
		{
			if (((IAnnotationAttributes)entityAnnotation).GetAttribute("D") != text)
			{
				continue;
			}
			Range range = entityAnnotation.Range;
			long start = ((Range)(ref range)).Start;
			Range range2 = entityAnnotation.Range;
			long end = ((Range)(ref range2)).End;
			if (end - start < positionInQuery.Length)
			{
				continue;
			}
			if ((byte)(((QueryCondition)condition).MatchingOptions & 1) == 1 && input.QueryTextStart == start && input.QueryTextEnd == end)
			{
				if (end - start > positionInQuery.Length)
				{
					positionInQuery = new PositionInQuery
					{
						Start = start,
						End = end,
						RemainderStart = 0L,
						RemainderEnd = 0L,
						Where = (MatchingOptions)1
					};
					list.Clear();
				}
			}
			else if ((byte)(((QueryCondition)condition).MatchingOptions & 2) == 2 && input.QueryTextStart == start && properPrefixEnds.Count > 0 && end <= properPrefixEnds.Max)
			{
				if (end - start > positionInQuery.Length)
				{
					SortedSet<long> viewBetween = properSuffixStarts.GetViewBetween(end, properSuffixStarts.Max);
					positionInQuery = new PositionInQuery
					{
						Start = start,
						End = end,
						RemainderStart = ((viewBetween.Count > 0) ? viewBetween.Min : end),
						RemainderEnd = input.QueryTextEnd,
						Where = (MatchingOptions)2
					};
					list.Clear();
				}
			}
			else if ((byte)(((QueryCondition)condition).MatchingOptions & 4) == 4 && properSuffixStarts.Count > 0 && start >= properSuffixStarts.Min && input.QueryTextEnd == end && end - start > positionInQuery.Length)
			{
				SortedSet<long> viewBetween2 = properPrefixEnds.GetViewBetween(properPrefixEnds.Min, start);
				positionInQuery = new PositionInQuery
				{
					Start = start,
					End = end,
					RemainderStart = 0L,
					RemainderEnd = ((viewBetween2.Count > 0) ? viewBetween2.Max : start),
					Where = (MatchingOptions)4
				};
				list.Clear();
			}
			if (end == positionInQuery.End && start == positionInQuery.Start)
			{
				list.Add(Guid.Parse(((IAnnotationAttributes)entityAnnotation).GetAttribute("T")));
			}
		}
		if (positionInQuery.Length < 1)
		{
			return;
		}
		List<BoundVariable> list2 = new List<BoundVariable>();
		foreach (BoundVariableDefinition boundVariable in ((QueryCondition)condition).BoundVariables)
		{
			BoundVariableOrigin origin = boundVariable.Origin;
			switch (origin - 1)
			{
			case 0:
				list2.Add(new BoundVariable
				{
					Definition = boundVariable,
					StringValue = input.QueryTextString()
				});
				break;
			case 1:
				list2.Add(new BoundVariable
				{
					Definition = boundVariable,
					StringValue = input.QueryTextString(positionInQuery.Start, positionInQuery.End),
					TermIdValues = list
				});
				break;
			case 2:
				list2.Add(new BoundVariable
				{
					Definition = boundVariable,
					StringValue = input.QueryTextString(positionInQuery.RemainderStart, positionInQuery.RemainderEnd)
				});
				break;
			}
		}
		CurrentEvaluationResult = new QueryConditionEvaluationRecord
		{
			QueryCondition = (QueryCondition)(object)condition,
			Confidence = (QueryConditionConfidence)1,
			BoundVariables = list2
		};
	}
}
