using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

internal sealed class IndexFragment : IIndexFragment
{
	private readonly string name;

	private readonly List<IIndexCell> cells;

	private readonly int cellCount;

	private int relativeSize = 1;

	public string Name => name;

	public int Count => cellCount;

	public int RelativeSize
	{
		get
		{
			return relativeSize;
		}
		internal set
		{
			relativeSize = value;
		}
	}

	public IndexFragment(string name, List<IIndexCell> cells)
	{
		this.name = name;
		this.cells = cells;
		cellCount = cells.Count;
		int num = 0;
		foreach (IIndexCell cell in cells)
		{
			IndexCell indexCell = cell as IndexCell;
			indexCell.Fragment = this;
			indexCell.Index = num;
			num++;
		}
	}

	public IList<IIndexCell> GetCells()
	{
		return cells;
	}

	public List<IIndexCell> GetIndexCells()
	{
		if (ActiveCount() != Count)
		{
			return new List<IIndexCell>(cells.Where((IIndexCell c) => c.IsAvailable));
		}
		return cells;
	}

	public int ActiveCount()
	{
		int num = 0;
		for (int i = 0; i < Count; i++)
		{
			if (cells[i].IsAvailable)
			{
				num++;
			}
		}
		return num;
	}

	public string GetNoAvailableCellsString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Index fragment '");
		stringBuilder.Append(name);
		stringBuilder.Append("' has no available cells. ");
		stringBuilder.Append("Cell statuses: ");
		foreach (IndexCell item in cells.OrderBy((IIndexCell cell) => cell.Name))
		{
			item.CellUnavailableString(stringBuilder);
		}
		return stringBuilder.ToString();
	}

	public override string ToString()
	{
		return name;
	}
}
