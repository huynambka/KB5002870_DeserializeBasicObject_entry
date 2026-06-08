using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Processing.Utilities.Sorting;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class MergedQueryResult
{
	private sealed class ResultListWrapper : IComparable<ResultListWrapper>
	{
		private readonly IComparer<IResult> comparer;

		private int index;

		private readonly IList<IResult> resultInMergedResult = new List<IResult>();

		private readonly IList<IResult> result;

		private readonly IIndexCell indexCell;

		private readonly IDocSums docSums;

		public bool IsRepresentedInResult => resultInMergedResult.Count > 0;

		public long QueriedGeneration { get; private set; }

		public IIndexCell IndexCell => indexCell;

		public IEnumerable<long> DocumentsInResult
		{
			get
			{
				foreach (IResult res in resultInMergedResult)
				{
					yield return res.MarsDocumentId;
				}
			}
		}

		public ResultListWrapper(IComparer<IResult> comparer, IIndexCell indexCell, IResultSet resultSet, IDocSums docSums)
		{
			this.comparer = comparer;
			this.indexCell = indexCell;
			QueriedGeneration = resultSet.QueriedGeneration;
			result = resultSet.Results;
			this.docSums = docSums;
		}

		public void CurrentResultUsedInResult()
		{
			resultInMergedResult.Add(GetCurrent());
		}

		public IResult GetCurrent()
		{
			if (index < result.Count)
			{
				return result[index];
			}
			return null;
		}

		public void PullCurrentDocSumValues(IDictionary<string, IList<IDocSumField>> mergedDocSums)
		{
			if (docSums == null)
			{
				return;
			}
			try
			{
				foreach (IDocSum entry in docSums.Entries)
				{
					IList<IDocSumField> list = mergedDocSums[entry.Name];
					list.Add(entry.Values[index]);
				}
			}
			catch (ArgumentOutOfRangeException ex)
			{
				ULS.SendTraceTag(19538912u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "MergedQueryResults.PullCurrentDocsumValues Exception: {0}, Index: {1}", new object[2]
				{
					ex.ToString(),
					index.ToString()
				});
			}
		}

		public void PullCurrentCollapseValues(IList<int> collapseCounts)
		{
			if (collapseCounts == null || docSums == null || docSums.CollapseCounts == null || docSums.CollapseCounts.Count <= index)
			{
				return;
			}
			try
			{
				collapseCounts.Add(docSums.CollapseCounts[index]);
			}
			catch (ArgumentOutOfRangeException ex)
			{
				ULS.SendTraceTag(20206083u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "MergedQueryResults.PullCurrentDocsumValues Exception: {0}, Index: {1}", new object[2]
				{
					ex.ToString(),
					index.ToString()
				});
			}
		}

		public void Advance()
		{
			index++;
		}

		public int CompareTo(ResultListWrapper other)
		{
			IResult current = GetCurrent();
			IResult current2 = other.GetCurrent();
			return comparer.Compare(current, current2);
		}
	}

	private sealed class SecondPassDescription : ISecondPassDescription
	{
		private Dictionary<IIndexCell, List<long>> cellToDocIdMap;

		private Dictionary<IIndexCell, long> cellToGenIdMap;

		public IList<Pair<IIndexCell, long>> TargetCells
		{
			get
			{
				if (CollapseValues != null || AggregationSpecification != null)
				{
					return cellToDocIdMap.Keys.Select((IIndexCell c) => Pair.Of<IIndexCell, long>(c, cellToGenIdMap[c])).ToList();
				}
				return (from c in cellToDocIdMap
					where c.Value.Count > 0
					select Pair.Of<IIndexCell, long>(c.Key, cellToGenIdMap[c.Key])).ToList();
			}
		}

		public string AggregationSpecification { get; set; }

		public IList<IList<DocSumCollapseValue>> CollapseValues { get; set; }

		public IEnumerable<IIndexCell> MergeSequence { get; set; }

		public int IndexCellCount { get; set; }

		public IList<long> GetResultDocumentIds(IIndexCell sourceCell)
		{
			if (!cellToDocIdMap.TryGetValue(sourceCell, out var value))
			{
				throw new KeyNotFoundException("Could not locate result for cell: " + sourceCell);
			}
			return value;
		}

		internal void SetCellToDocIdMap(Dictionary<IIndexCell, List<long>> map)
		{
			cellToDocIdMap = map;
		}

		internal void SetCellToGenIdMap(Dictionary<IIndexCell, long> map)
		{
			cellToGenIdMap = map;
		}
	}

	private readonly LogContext log = new LogContext(typeof(MergedQueryResult));

	private readonly IDictionary<IIndexCell, ResultListWrapper> indexCellResults = new Dictionary<IIndexCell, ResultListWrapper>();

	private readonly IDictionary<string, long> fragmentGenIds = new Dictionary<string, long>();

	private readonly IList<IIndexCell> mergeSequence = new List<IIndexCell>();

	private readonly IList<IList<DocSumCollapseValue>> resultCollapseValues = new List<IList<DocSumCollapseValue>>();

	private readonly IResultSet mergedResultHolder = (IResultSet)new ResultSet(Guid.Empty, 0, 0, 0, 0L, long.MaxValue);

	private DocSums mergedDocSumsHolder;

	private readonly List<byte[]> aggregationBlobs = new List<byte[]>();

	private readonly IList<IResultSet> resultSets = new List<IResultSet>();

	private int totalHits;

	private int totalRetrievedHits;

	public ExecuteQueryParameters Parameters { get; set; }

	public List<byte[]> AggregationBlobs => aggregationBlobs;

	public IResultSet MergedResults => mergedResultHolder;

	public IDocSums MergedDocSums => (IDocSums)(object)mergedDocSumsHolder;

	public void AddResult(IIndexCell sourceCell, IResultSet resultSet, IEnumerable<byte[]> aggregationBlob, IDocSums docSums)
	{
		indexCellResults.Add(sourceCell, new ResultListWrapper(SortingHelpers.SelectComparer(Parameters.SortSpecification), sourceCell, resultSet, docSums));
		resultSets.Add(resultSet);
		if (aggregationBlob != null)
		{
			aggregationBlobs.AddRange(aggregationBlob);
		}
		totalHits += resultSet.NumResults;
		totalRetrievedHits += resultSet.Results.Count;
		mergedResultHolder.CorrelationId = resultSet.CorrelationId;
		IResultSet obj = mergedResultHolder;
		obj.TotalIncludingDuplicates += resultSet.TotalIncludingDuplicates;
		if (!fragmentGenIds.ContainsKey(sourceCell.Fragment.Name))
		{
			fragmentGenIds.Add(sourceCell.Fragment.Name, resultSet.QueriedGeneration);
		}
	}

	public void PerformMerge()
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Expected O, but got Unknown
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Expected O, but got Unknown
		IDictionary<string, IList<IDocSumField>> dictionary = null;
		IList<int> list = null;
		if (Parameters.ForceEarlyDocSumsRetrieval)
		{
			list = new List<int>();
			dictionary = new Dictionary<string, IList<IDocSumField>>();
			foreach (FieldSpec requestField in ((AbstractQueryParameters)Parameters).RequestFields)
			{
				dictionary[requestField.PhysicalName] = new List<IDocSumField>();
			}
		}
		List<IResult> list2 = new List<IResult>();
		ResultListWrapper[] array = indexCellResults.Keys.Select((IIndexCell indexCell) => indexCellResults[indexCell]).ToArray();
		HeapSorter<ResultListWrapper> val = new HeapSorter<ResultListWrapper>();
		((AbstractSortAlgorithm<ResultListWrapper>)(object)val).Input = array;
		HeapSorter<ResultListWrapper> val2 = val;
		((AbstractSortAlgorithm<ResultListWrapper>)(object)val2).Sort();
		int num = 0;
		int num2 = 0;
		long num3 = Parameters.TrimOffset + Parameters.TrimHits;
		int num4 = resultSets.Max((IResultSet rs) => rs.NumResults);
		long num5 = ((num4 >= Parameters.TotalRowsExactMinimum) ? num3 : Parameters.TotalRowsExactMinimum);
		CollapseSpec val3 = new CollapseSpec(Parameters.CollapseSpecification);
		int numSubSpecs = val3.NumSubSpecs;
		CollapseHashMap[] array2 = (CollapseHashMap[])(object)new CollapseHashMap[numSubSpecs];
		int[] array3 = new int[numSubSpecs];
		for (int num6 = 0; num6 < numSubSpecs; num6++)
		{
			array2[num6] = new CollapseHashMap(val3.SubSpec(num6).DupsToKeep);
			array3[num6] = val3.SubSpec(num6).NumProps;
		}
		HashSet<long> hashSet = null;
		int num7 = 0;
		if (Parameters.CollapseOnDocumentId)
		{
			hashSet = new HashSet<long>();
		}
		List<IList<ICollapseValue>> list3 = new List<IList<ICollapseValue>>();
		while (num < totalRetrievedHits && num2 < num5)
		{
			ResultListWrapper resultListWrapper = array[0];
			IResult current2 = resultListWrapper.GetCurrent();
			IList<ICollapseValue> primaryValues = null;
			bool flag = false;
			if (hashSet != null && hashSet.Contains(current2.MarsDocumentId))
			{
				flag = true;
				num7++;
			}
			if (!flag && CollapseResult(current2, array2, array3, numSubSpecs, out primaryValues))
			{
				num2++;
				hashSet?.Add(current2.MarsDocumentId);
				if (num2 > Parameters.TrimOffset && num2 <= num3)
				{
					resultListWrapper.CurrentResultUsedInResult();
					mergeSequence.Add(resultListWrapper.IndexCell);
					list2.Add(current2);
					resultCollapseValues.Add(GetDocSumCollapseValues(primaryValues));
					list3.Add(primaryValues);
					if (Parameters.ForceEarlyDocSumsRetrieval)
					{
						resultListWrapper.PullCurrentDocSumValues(dictionary);
						resultListWrapper.PullCurrentCollapseValues(list);
					}
				}
			}
			num++;
			resultListWrapper.Advance();
			((AbstractSortAlgorithm<ResultListWrapper>)(object)val2).Insert();
		}
		if (array2.Length > 0)
		{
			UpdateDuplicateStatus(list2, list3, array2[0]);
		}
		if (num > 0)
		{
			double num8 = (double)totalHits * (double)num2 / (double)num;
			totalHits = (int)(num8 + 0.5);
			if (totalHits < num4)
			{
				totalHits = num4;
			}
		}
		if (num7 > 0)
		{
			double num9 = (double)MergedResults.TotalIncludingDuplicates * (double)(num - num7) / (double)num;
			MergedResults.TotalIncludingDuplicates = (int)(num9 + 0.5);
		}
		mergedResultHolder.NumResults = totalHits;
		mergedResultHolder.Results = list2;
		if (Parameters.ForceEarlyDocSumsRetrieval)
		{
			IList<long> list4 = new List<long>();
			foreach (IResult item in list2)
			{
				list4.Add(item.MarsDocumentId);
			}
			IList<IDocSum> list5 = new List<IDocSum>();
			foreach (KeyValuePair<string, IList<IDocSumField>> item2 in dictionary)
			{
				list5.Add((IDocSum)new DocSum(item2.Key, item2.Value));
			}
			mergedDocSumsHolder = new DocSums(mergedResultHolder.CorrelationId, list4, list, list5);
		}
		if (!log.IsVerboseExEnabled())
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder("The result of the merge includes the following ").Append(list2.Count).Append(" results out of total ").Append(totalHits)
			.Append(" or ")
			.Append(mergedResultHolder.TotalIncludingDuplicates)
			.Append(" including dups:");
		foreach (IResult item3 in list2)
		{
			stringBuilder.Append("(Doc: ").Append(item3.MarsDocumentId).Append(" with rank: ")
				.Append(item3.Rank)
				.Append(") ");
		}
		ULS.SendTraceTag(2401221u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format(stringBuilder.ToString(), new object[0]));
	}

	public ISecondPassDescription GenerateSecondPassDescription(int indexCellCount)
	{
		SecondPassDescription secondPassDescription = new SecondPassDescription();
		secondPassDescription.MergeSequence = mergeSequence;
		secondPassDescription.CollapseValues = (Parameters.NeedCollapseCounts ? resultCollapseValues : null);
		Dictionary<IIndexCell, List<long>> dictionary = new Dictionary<IIndexCell, List<long>>(indexCellResults.Count);
		Dictionary<IIndexCell, long> dictionary2 = new Dictionary<IIndexCell, long>(indexCellResults.Count);
		foreach (KeyValuePair<IIndexCell, ResultListWrapper> indexCellResult in indexCellResults)
		{
			List<long> value = indexCellResult.Value.DocumentsInResult.ToList();
			dictionary.Add(indexCellResult.Key, value);
			dictionary2.Add(indexCellResult.Key, indexCellResult.Value.QueriedGeneration);
		}
		secondPassDescription.SetCellToDocIdMap(dictionary);
		secondPassDescription.SetCellToGenIdMap(dictionary2);
		secondPassDescription.IndexCellCount = indexCellCount;
		return secondPassDescription;
	}

	private static IList<DocSumCollapseValue> GetDocSumCollapseValues(IList<ICollapseValue> values)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		List<DocSumCollapseValue> list = new List<DocSumCollapseValue>();
		if (values != null)
		{
			foreach (ICollapseValue value in values)
			{
				list.Add(new DocSumCollapseValue(value));
			}
		}
		return list;
	}

	private static void UpdateDuplicateStatus(IList<IResult> results, List<IList<ICollapseValue>> collapseValuesList, CollapseHashMap collapseHashMap)
	{
		for (int i = 0; i < results.Count; i++)
		{
			IResult obj = results[i];
			obj.HasDuplicates |= collapseHashMap.HasDuplicates(collapseValuesList[i]);
		}
	}

	private static bool CollapseResult(IResult currentResult, CollapseHashMap[] collapseHashMaps, int[] propCounts, int numSubSpec, out IList<ICollapseValue> primaryValues)
	{
		primaryValues = null;
		if (collapseHashMaps.Length > 0)
		{
			IList<ICollapseValue> values = currentResult.HitCollapseValues.Values;
			primaryValues = CollapseHashMap.ChopValue(values, 0, propCounts[0]);
			if (collapseHashMaps[0].Matches(primaryValues))
			{
				return false;
			}
			int num;
			for (num = 1; num < numSubSpec; num++)
			{
				if (collapseHashMaps[num].Matches(CollapseHashMap.ChopValue(values, num, propCounts[num])))
				{
					while (num-- > 0)
					{
						collapseHashMaps[num].RollBack();
					}
					return false;
				}
				num++;
			}
		}
		return true;
	}
}
