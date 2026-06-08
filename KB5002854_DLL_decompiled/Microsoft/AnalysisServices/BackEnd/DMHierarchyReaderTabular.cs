using System.Collections.Generic;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DMHierarchyReaderTabular : IReader<DataModelingHierarchyCollection, DataModelingHierarchy>
{
	private class LevelSorter : IComparer<Level>
	{
		public static LevelSorter Instance { get; private set; }

		static LevelSorter()
		{
			Instance = new LevelSorter();
		}

		public int Compare(Level x, Level y)
		{
			return x.Ordinal.CompareTo(y.Ordinal);
		}
	}

	public IEnumerable<DataModelingHierarchy> ReadFromServer(DataModelingHierarchyCollection collection, DataModelingSandbox sandbox)
	{
		DataModelingTableTabular table = (DataModelingTableTabular)collection.Table;
		foreach (Hierarchy tomHier in (MetadataObjectCollection<Hierarchy, Table>)(object)table.Table.Hierarchies)
		{
			yield return ReadHierarchy(tomHier, collection);
		}
	}

	private DataModelingHierarchy ReadHierarchy(Hierarchy tomHier, DataModelingHierarchyCollection collection)
	{
		DataModelingHierarchy dataModelingHierarchy = new DataModelingHierarchy(collection, tomHier);
		List<Level> list = new List<Level>((IEnumerable<Level>)tomHier.Levels);
		list.Sort(LevelSorter.Instance);
		foreach (Level item in list)
		{
			DataModelingHierarchyLevel newLevel = new DataModelingHierarchyLevel(dataModelingHierarchy, item);
			dataModelingHierarchy.AddLevel(newLevel);
		}
		return dataModelingHierarchy;
	}
}
