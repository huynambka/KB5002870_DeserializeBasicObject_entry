using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Utils.Topology;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal static class IndexTopologyBuilder
{
	private static IEnumerable<IIndexComponent> GetIndexComponentsForModel(SearchIndexSystemInfo info, IEnumerable<IIndexComponent> indexComponents)
	{
		List<int> partitions = new List<int>();
		foreach (List<int> item in info.IndexPartitions.Select((SearchIndexPartitionInfo x) => x.ComponentOrdinals))
		{
			partitions.AddRange(item);
		}
		return indexComponents.ToList().FindAll((IIndexComponent x) => partitions.Contains((int)x.IndexPartitionOrdinal));
	}

	private static Dictionary<int, List<IIndexComponent>> BuildColumns(SearchIndexSystemInfo info, IEnumerable<IIndexComponent> indexComponents)
	{
		List<SearchIndexPartitionInfo> list = info.IndexPartitions.ToList();
		list.Sort((SearchIndexPartitionInfo x, SearchIndexPartitionInfo y) => x.Ordinal.CompareTo(y.Ordinal));
		Dictionary<int, List<IIndexComponent>> dictionary = new Dictionary<int, List<IIndexComponent>>();
		foreach (SearchIndexPartitionInfo item in list)
		{
			List<IIndexComponent> list2 = new List<IIndexComponent>();
			dictionary[item.Ordinal] = list2;
			foreach (int componentOrdinal in item.ComponentOrdinals)
			{
				Func<IIndexComponent, bool> predicate = (IIndexComponent component) => component.IndexPartitionOrdinal == componentOrdinal;
				list2.AddRange(indexComponents.Where(predicate));
			}
		}
		return dictionary;
	}

	internal static IndexSystemTopology BuildRowColumnTopology(SearchIndexSystemInfo info, IEnumerable<IIndexComponent> indexComponents)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		Dictionary<int, List<IIndexComponent>> dictionary = BuildColumns(info, indexComponents);
		int num = ((dictionary.Count > 0) ? dictionary.Values.Max((List<IIndexComponent> x) => x.Count) : 0);
		List<IIndexSystemRow> list = new List<IIndexSystemRow>();
		for (int num2 = 0; num2 < num; num2++)
		{
			int closureRow = num2;
			string[] columns = dictionary.Select((KeyValuePair<int, List<IIndexComponent>> column) => (column.Value.Count <= closureRow) ? null : column.Value[closureRow].Name).ToArray();
			IndexSystemRow val = new IndexSystemRow();
			val.Columns = columns;
			IndexSystemRow item = val;
			list.Add((IIndexSystemRow)(object)item);
		}
		IndexSystemTopology val2 = new IndexSystemTopology();
		IndexSystemRowColumnTopology val3 = new IndexSystemRowColumnTopology();
		val3.Rows = list.ToArray();
		val2.RowColumnTopology = (IIndexSystemRowColumnTopology)(object)val3;
		return val2;
	}

	internal static IIndexNodeOptions[] GetNodeOptions(SearchIndexSystemInfo info, IEnumerable<IIndexComponent> indexComponents)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		IEnumerable<IIndexComponent> indexComponentsForModel = GetIndexComponentsForModel(info, indexComponents);
		List<IndexNodeOptions> list = new List<IndexNodeOptions>();
		foreach (IIndexComponent item in indexComponentsForModel)
		{
			IndexNodeOptions val = new IndexNodeOptions();
			val.NodeName = item.Name;
			val.RootDirectory = item.RootDirectory;
			val.IndexPartitionOrdinal = (int)item.IndexPartitionOrdinal;
			list.Add(val);
		}
		return (IIndexNodeOptions[])(object)list.ToArray();
	}
}
