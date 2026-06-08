using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class MergedDocSumResult
{
	private readonly IDictionary<IIndexFragment, IDocSums> results = new Dictionary<IIndexFragment, IDocSums>();

	private readonly IDictionary<IIndexFragment, int> positions = new Dictionary<IIndexFragment, int>();

	private IDocSums mergedDocSum = (IDocSums)new DocSums(Guid.Empty);

	private readonly List<byte[]> aggregationBlobs = new List<byte[]>(1);

	public IDocSums MergedResult => mergedDocSum;

	public List<byte[]> AggregationBlobs => aggregationBlobs;

	public void AddAggregationBlob(byte[] aggregationBlob)
	{
		if (aggregationBlob != null)
		{
			aggregationBlobs.Add(aggregationBlob);
		}
	}

	public void AddResult(IIndexCell sourceCell, IDocSums result)
	{
		results.Add(sourceCell.Fragment, result);
		positions.Add(sourceCell.Fragment, 0);
	}

	public void Merge(IEnumerable<IIndexCell> order, IEnumerable<FieldSpec> requestFields, bool calculateCollapseCounts)
	{
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected O, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected O, but got Unknown
		IDictionary<string, IList<IDocSumField>> dictionary = new Dictionary<string, IList<IDocSumField>>();
		ISet<string> set = new HashSet<string>();
		IList<long> list = new List<long>();
		IList<int> list2 = new List<int>();
		IList<IDocSum> list3 = new List<IDocSum>();
		foreach (FieldSpec requestField in requestFields)
		{
			dictionary[requestField.PhysicalName] = new List<IDocSumField>();
		}
		IndexFragment indexFragment = null;
		foreach (IndexFragment item in order.Select((IIndexCell c) => c.Fragment))
		{
			IDocSums val = results[item];
			int num = positions[item];
			list.Add(val.MarsIds[num]);
			set.Clear();
			foreach (IDocSum entry in val.Entries)
			{
				if (set.Add(entry.Name))
				{
					IList<IDocSumField> list4 = dictionary[entry.Name];
					list4.Add(entry.Values[num]);
				}
			}
			positions[item] = num + 1;
			indexFragment = item;
		}
		if (calculateCollapseCounts)
		{
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				int num3 = 0;
				foreach (IDocSums value in results.Values)
				{
					if (value.CollapseCounts.Count > num2)
					{
						num3 += value.CollapseCounts[num2];
					}
				}
				list2.Add(num3);
			}
		}
		foreach (KeyValuePair<string, IList<IDocSumField>> item2 in dictionary)
		{
			list3.Add((IDocSum)new DocSum(item2.Key, item2.Value));
		}
		Guid guid = Guid.Empty;
		if (indexFragment != null)
		{
			guid = results[indexFragment].CorrelationId;
		}
		mergedDocSum = (IDocSums)new DocSums(guid, list, list2, list3);
	}
}
