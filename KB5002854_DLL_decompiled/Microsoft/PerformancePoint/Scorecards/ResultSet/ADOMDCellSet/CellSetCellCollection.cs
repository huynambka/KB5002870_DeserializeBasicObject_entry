using System;
using System.Collections;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet.ADOMDCellSet;

public class CellSetCellCollection : ResultCellCollection
{
	private readonly CellCollection cells;

	public override int Count => cells.Count;

	public override ResultCell this[int index1, int index2] => new CellSetCell(cells[index1, index2]);

	public override ResultCell this[int index]
	{
		get
		{
			throw new BpmDevException();
		}
	}

	public override ResultCell this[ICollection indexes]
	{
		get
		{
			throw new BpmDevException();
		}
	}

	public override ResultCell this[int[] indexes]
	{
		get
		{
			throw new BpmDevException();
		}
	}

	public override bool IsSynchronized
	{
		get
		{
			throw new BpmDevException();
		}
	}

	public override object SyncRoot
	{
		get
		{
			throw new BpmDevException();
		}
	}

	public CellSetCellCollection(CellCollection cells)
	{
		this.cells = cells;
	}

	public override void CopyTo(ResultCell[] array, int index)
	{
		throw new BpmDevException();
	}

	public override void CopyTo(Array array, int index)
	{
		throw new BpmDevException();
	}

	public override IEnumerator GetEnumerator()
	{
		throw new BpmDevException();
	}
}
