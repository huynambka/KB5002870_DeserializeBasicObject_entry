using System;
using System.Collections.Generic;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal class QuerySegmentGenerator
{
	private static string componentName = typeof(QuerySegmentGenerator).FullName;

	private StringNormalizer normalizer;

	public QuerySegmentGenerator(StringNormalizer normalizer)
	{
		DataVerification.ThrowIfNull((object)normalizer, "normalizer");
		this.normalizer = normalizer;
	}

	public IList<QuerySegment> Generate(ITextualField queryTextField, string tokenAnnotationName)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		DataVerification.ThrowIfNull((object)queryTextField, "queryTextField");
		DataVerification.ThrowIfNull((object)tokenAnnotationName, "tokenAnnotationName");
		List<QuerySegment> list = new List<QuerySegment>();
		if (queryTextField == null || ((IField)queryTextField).IsNull() || ((IAnnotatableField)queryTextField).AnnotationStore == null)
		{
			return list;
		}
		long contentSize = queryTextField.ContentSize;
		if (contentSize <= 0)
		{
			return list;
		}
		string text = ((IAnnotatableField)queryTextField).Read(0L, contentSize);
		IAnnotationStoreReader val = ((IAnnotatableField)queryTextField).AnnotationStore.OpenReader();
		try
		{
			List<IAnnotation> list2 = new List<IAnnotation>(val.Query((Func<IAnnotation, bool>)((IAnnotation x) => x.Name == tokenAnnotationName), (SortOrder)0, true));
			if (list2.Count > 1)
			{
				Range range = list2[0].Range;
				long num = ((Range)(ref range)).End;
				long num2 = long.MinValue;
				for (int num3 = 1; num3 < list2.Count; num3++)
				{
					Range range2 = list2[num3].Range;
					num2 = ((Range)(ref range2)).Start;
					if (num2 < num)
					{
						long val2 = num;
						Range range3 = list2[num3].Range;
						num = Math.Max(val2, ((Range)(ref range3)).End);
					}
					else
					{
						GeneratePrefixSuffixSegments(text, num, num2, list);
						Range range4 = list2[num3].Range;
						num = ((Range)(ref range4)).End;
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		list.Add(new QuerySegment
		{
			Segment = normalizer.Normalize(text),
			Position = new PositionInQuery
			{
				Start = 0L,
				End = text.Length,
				Where = (MatchingOptions)1,
				RemainderStart = 0L,
				RemainderEnd = 0L
			}
		});
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2200263u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Generated query segments from query text.");
			foreach (QuerySegment item in list)
			{
				ULS.SendTraceTag(2200264u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : {0} Range [{1},{2}) Remainder [{3},{4})", new object[5]
				{
					item.Position.Where,
					item.Position.Start,
					item.Position.End,
					item.Position.RemainderStart,
					item.Position.RemainderEnd
				});
			}
		}
		return list;
	}

	private void GeneratePrefixSuffixSegments(string queryText, long currentEnd, long nextStart, List<QuerySegment> segments)
	{
		long prefixEnd = currentEnd;
		for (long num = currentEnd; num < nextStart; num++)
		{
			if (!char.IsWhiteSpace(queryText[(int)num]))
			{
				long suffixStart = num;
				AddPrefixSuffixSegments(queryText, prefixEnd, suffixStart, segments);
				prefixEnd = num + 1;
			}
		}
		AddPrefixSuffixSegments(queryText, prefixEnd, nextStart, segments);
	}

	private void AddPrefixSuffixSegments(string queryText, long prefixEnd, long suffixStart, List<QuerySegment> segments)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		segments.Add(new QuerySegment
		{
			Segment = normalizer.Normalize(queryText.Substring(0, (int)prefixEnd)),
			Position = new PositionInQuery
			{
				Start = 0L,
				End = prefixEnd,
				Where = (MatchingOptions)2,
				RemainderStart = suffixStart,
				RemainderEnd = queryText.Length
			}
		});
		segments.Add(new QuerySegment
		{
			Segment = normalizer.Normalize(queryText.Substring((int)suffixStart)),
			Position = new PositionInQuery
			{
				Start = suffixStart,
				End = queryText.Length,
				Where = (MatchingOptions)4,
				RemainderStart = 0L,
				RemainderEnd = prefixEnd
			}
		});
	}
}
