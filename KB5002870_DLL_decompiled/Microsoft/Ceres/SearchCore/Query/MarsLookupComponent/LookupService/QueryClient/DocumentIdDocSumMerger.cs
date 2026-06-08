using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal class DocumentIdDocSumMerger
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

	private sealed class ResultSpy : FastservermessagesVisitorAdapter
	{
		public bool HasValues { get; private set; }

		public override void Visit(IStrings entity)
		{
			HasValues |= entity.Values != null && entity.Values.Count > 0;
		}

		public override void Visit(IInt64s entity)
		{
			HasValues |= entity.Values != null && entity.Values.Count > 0;
		}

		public override void Visit(IDoubles entity)
		{
			HasValues |= entity.Values != null && entity.Values.Count > 0;
		}

		public void Clear()
		{
			HasValues = false;
		}
	}

	private readonly Guid correlationId;

	private readonly IList<long> documentIds;

	private readonly IEnumerable<IDocSums> docSums;

	private readonly IEnumerable<byte[]> aggregationBlobs;

	private IDocSums mergedDocSums;

	private readonly IList<DocSumsWrapper> docsumResults = new List<DocSumsWrapper>();

	private readonly ResultSpy resultSpy = new ResultSpy();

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

	public DocumentIdDocSumMerger(Guid correlationId, IList<long> documentIds, IEnumerable<IDocSums> docSums, IEnumerable<byte[]> aggregationBlobs)
	{
		this.correlationId = correlationId;
		this.documentIds = documentIds ?? new List<long>();
		this.docSums = docSums ?? Enumerable.Empty<IDocSums>();
		this.aggregationBlobs = aggregationBlobs ?? Enumerable.Empty<byte[]>();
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
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		int count = documentIds.Count;
		List<IDocSum> list = new List<IDocSum>();
		DocSumsWrapper docSumsWrapper = docsumResults.FirstOrDefault();
		if (docSumsWrapper != null)
		{
			list.AddRange((IEnumerable<IDocSum>)docSumsWrapper.Wrapped.Entries.Select(delegate(IDocSum entry)
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				DocSum val = new DocSum(entry.Name);
				val.Values = new List<IDocSumField>();
				return val;
			}));
			for (int num = 0; num < count; num++)
			{
				bool first = true;
				foreach (DocSumsWrapper docsumResult in docsumResults)
				{
					if (docsumResult.Current() == documentIds[num])
					{
						TransferCurrentDocSum(list, docsumResult, first);
						first = false;
						docsumResult.Advance();
					}
				}
			}
		}
		mergedDocSums = (IDocSums)new DocSums(correlationId, (IList<long>)new List<long>(documentIds), (IList<int>)new List<int>(), (IList<IDocSum>)list);
	}

	private void TransferCurrentDocSum(List<IDocSum> mergedDocSum, DocSumsWrapper current, bool first)
	{
		if (!first)
		{
			resultSpy.Clear();
			foreach (IDocSum entry in current.Wrapped.Entries)
			{
				entry.Values[current.Pointer].Accept((IFastservermessagesVisitor)(object)resultSpy);
			}
			if (!resultSpy.HasValues)
			{
				return;
			}
		}
		for (int i = 0; i < current.Wrapped.Entries.Count; i++)
		{
			IDocSumField val = current.Wrapped.Entries[i].Values[current.Pointer];
			if (first)
			{
				mergedDocSum[i].Values.Add(val);
			}
			else
			{
				mergedDocSum[i].Values[mergedDocSum[i].Values.Count - 1] = val;
			}
		}
	}

	private void AddResult(IDocSums result)
	{
		docsumResults.Add(new DocSumsWrapper(result));
	}
}
