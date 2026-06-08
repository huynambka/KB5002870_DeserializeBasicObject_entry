using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DataBindings
{
	private Dictionary<long, SortedSet<long>> rowIDToShapesMap;

	internal DataBindings()
	{
		rowIDToShapesMap = new Dictionary<long, SortedSet<long>>();
	}

	internal void AddBinding(long rowID, long shapeID)
	{
		if (rowIDToShapesMap.TryGetValue(rowID, out var value))
		{
			value.Add(shapeID);
			return;
		}
		value = new SortedSet<long>();
		value.Add(shapeID);
		rowIDToShapesMap.Add(rowID, value);
	}

	internal bool TryGetShapesIDsForRow(int rowID, out SortedSet<long> sheetSet)
	{
		sheetSet = null;
		return rowIDToShapesMap.TryGetValue(rowID, out sheetSet);
	}

	internal Dictionary<long, SortedSet<long>> GetRowIDToShapesMap()
	{
		return rowIDToShapesMap;
	}
}
