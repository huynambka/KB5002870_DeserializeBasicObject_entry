using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.Processing.Utilities.Sorting;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal class HeapDocSumMerger
{
	private sealed class DocSumsWrapper : IComparable<DocSumsWrapper>
	{
		private readonly IDocSums docSums;

		private int pointer;

		public IDocSums Wrapped => docSums;

		public int Pointer => pointer;

		public DocSumsWrapper(IDocSums docSums)
		{
			this.docSums = docSums;
		}

		public int CompareTo(DocSumsWrapper other)
		{
			return Current().CompareTo(other.Current());
		}

		public void Advance()
		{
			pointer++;
		}

		public long Current()
		{
			if (pointer >= docSums.MarsIds.Count)
			{
				return long.MaxValue;
			}
			return docSums.MarsIds[pointer];
		}

		public int Count()
		{
			return docSums.MarsIds.Count;
		}
	}

	private readonly Guid correlationId;

	private readonly IEnumerable<IDocSums> docSums;

	private readonly IEnumerable<byte[]> aggregationBlobs;

	private IDocSums mergedDocSums;

	private readonly IList<DocSumsWrapper> docsumResults = new List<DocSumsWrapper>();

	public IDocSums DocSums
	{
		get
		{
			if (mergedDocSums == null)
			{
				DoMerge();
			}
			return mergedDocSums;
		}
	}

	public HeapDocSumMerger(Guid correlationId, IEnumerable<IDocSums> docSums, IEnumerable<byte[]> aggregationBlobs)
	{
		this.correlationId = correlationId;
		this.docSums = docSums;
		this.aggregationBlobs = aggregationBlobs;
	}

	public IndexSystemDocSumResult Merge()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		foreach (IDocSums docSum in docSums)
		{
			AddResult(docSum);
		}
		IndexSystemDocSumResult val = new IndexSystemDocSumResult();
		val.DocSums = DocSums;
		val.AggregationBlobs = new List<byte[]>(aggregationBlobs);
		return val;
	}

	private void DoMerge()
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		int num = docsumResults.Sum((DocSumsWrapper docSumsWrapper2) => docSumsWrapper2.Count());
		List<long> list = new List<long>(num);
		DocSumsWrapper[] array = docsumResults.ToArray();
		HeapSorter<DocSumsWrapper> val = new HeapSorter<DocSumsWrapper>();
		((AbstractSortAlgorithm<DocSumsWrapper>)(object)val).Input = array;
		HeapSorter<DocSumsWrapper> val2 = val;
		((AbstractSortAlgorithm<DocSumsWrapper>)(object)val2).Sort();
		List<IDocSum> list2 = new List<IDocSum>();
		if (array.Length > 0)
		{
			IDocSums wrapped = array[0].Wrapped;
			list2.AddRange((IEnumerable<IDocSum>)wrapped.Entries.Select(delegate(IDocSum entry)
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				DocSum val3 = new DocSum(entry.Name);
				val3.Values = new List<IDocSumField>();
				return val3;
			}));
		}
		for (int num2 = 0; num2 < num; num2++)
		{
			DocSumsWrapper docSumsWrapper = array[0];
			list.Add(docSumsWrapper.Current());
			TransferCurrentDocSum(list2, docSumsWrapper);
			docSumsWrapper.Advance();
			((AbstractSortAlgorithm<DocSumsWrapper>)(object)val2).Insert();
		}
		mergedDocSums = (IDocSums)new DocSums(correlationId, (IList<long>)list, (IList<int>)new List<int>(), (IList<IDocSum>)list2);
	}

	private void TransferCurrentDocSum(List<IDocSum> mergedDocSum, DocSumsWrapper current)
	{
		for (int i = 0; i < current.Wrapped.Entries.Count; i++)
		{
			mergedDocSum[i].Values.Add(current.Wrapped.Entries[i].Values[current.Pointer]);
		}
	}

	private void AddResult(IDocSums result)
	{
		docsumResults.Add(new DocSumsWrapper(result));
	}
}
