using System;
using System.Collections;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class CellCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private CellCollection cells;

		private int currentCellOrdinal;

		private int currentRowOrdinal;

		private int currentRowIndex;

		private DataRow currentRow;

		private Cell currentCell;

		public Cell Current
		{
			get
			{
				if (currentCell == null)
				{
					throw new InvalidOperationException();
				}
				return currentCell;
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(CellCollection cells)
		{
			this.cells = cells;
			currentCellOrdinal = -1;
			currentRowIndex = -1;
			currentRowOrdinal = -1;
			currentRow = null;
			currentCell = null;
		}

		public bool MoveNext()
		{
			if (currentCellOrdinal >= cells.Count - 1)
			{
				currentCell = null;
				return false;
			}
			currentCellOrdinal++;
			DataRow cellRow = null;
			if (currentCellOrdinal >= cells.firstCellOrdinal && currentCellOrdinal <= cells.lastCellOrdinal)
			{
				if (currentRowOrdinal < currentCellOrdinal)
				{
					currentRowIndex++;
					currentRow = null;
					DataRowCollection rows = cells.cellset.Formatter.CellTable.Rows;
					if (currentRowIndex < rows.Count)
					{
						currentRow = rows[currentRowIndex];
					}
					currentRowOrdinal = (int)currentRow[cells.ordinalColumnIndex];
				}
				if (currentRowOrdinal == currentCellOrdinal)
				{
					cellRow = currentRow;
				}
			}
			currentCell = new Cell(cells.cellset.Formatter.CellTable, currentCellOrdinal, cellRow, cells.cellset);
			return true;
		}

		public void Reset()
		{
			currentCellOrdinal = -1;
			currentRowIndex = -1;
			currentRow = null;
			currentRowOrdinal = -1;
			currentRow = null;
			currentCell = null;
		}
	}

	private DataRowCollection internalCollection;

	private CellSet cellset;

	private int count = 1;

	private int valueColumnIndex = -1;

	private int fmtValueColumnIndex = -1;

	private int ordinalColumnIndex = -1;

	private int firstCellOrdinal = -1;

	private int lastCellOrdinal = -1;

	private int previouslyIndexedCellOrdinal = -1;

	private int previouslyIndexedCellRowIndex = -1;

	public Cell this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return new Cell(cellset.Formatter.CellTable, index, GetRowByOrdinal(index), cellset);
		}
	}

	public Cell this[int index1, int index2]
	{
		get
		{
			if (2 != cellset.Axes.Count)
			{
				throw new ArgumentException(SR.CellIndexer_InvalidNumberOfAxesIndexers(cellset.Axes.Count, 2));
			}
			int num = cellset.Formatter.AxesList[0][0].Rows.Count;
			int num2 = cellset.Formatter.AxesList[1][0].Rows.Count;
			if (index1 < 0 || index1 >= num)
			{
				throw new ArgumentOutOfRangeException("index1", index1, SR.CellIndexer_IndexOutOfRange(0, num));
			}
			if (index2 < 0 || index2 >= num2)
			{
				throw new ArgumentOutOfRangeException("index2", index2, SR.CellIndexer_IndexOutOfRange(1, num2));
			}
			int index3 = index1 + num * index2;
			return this[index3];
		}
	}

	public Cell this[params int[] indexes] => this[(ICollection)indexes];

	public Cell this[ICollection indexes]
	{
		get
		{
			if (indexes.Count != cellset.Axes.Count)
			{
				throw new ArgumentException(SR.CellIndexer_InvalidNumberOfAxesIndexers(cellset.Axes.Count, indexes.Count), "indexes");
			}
			int num = 0;
			int num2 = 1;
			int num3 = 0;
			IDSFDataSet iDSFDataSet = null;
			int num4 = 0;
			IEnumerator enumerator = indexes.GetEnumerator();
			for (int i = 0; i < indexes.Count; i++)
			{
				enumerator.MoveNext();
				iDSFDataSet = cellset.Formatter.AxesList[i];
				num3 = iDSFDataSet[0].Rows.Count;
				if (!(enumerator.Current is int))
				{
					throw new ArgumentException(SR.CellIndexer_InvalidIndexType(i), "indexes");
				}
				num4 = (int)enumerator.Current;
				if (num4 < 0 || num4 >= num3)
				{
					throw new ArgumentOutOfRangeException("index #" + i.ToString(CultureInfo.CurrentCulture), num4, SR.CellIndexer_IndexOutOfRange(i, num3));
				}
				num += num2 * num4;
				num2 *= num3;
			}
			return new Cell(cellset.Formatter.CellTable, num, GetRowByOrdinal(num), cellset);
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot => internalCollection.SyncRoot;

	public int Count => count;

	internal CellCollection(CellSet cellset)
	{
		this.cellset = cellset;
		internalCollection = cellset.Formatter.CellTable.Rows;
		AxisCollection.Enumerator enumerator = cellset.Axes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Axis current = enumerator.Current;
			count *= current.Set.Tuples.Count;
		}
		valueColumnIndex = cellset.Formatter.CellTable.Columns.IndexOf("Value");
		fmtValueColumnIndex = cellset.Formatter.CellTable.Columns.IndexOf("FmtValue");
		ordinalColumnIndex = cellset.Formatter.CellTable.Columns.IndexOf("CellOrdinal");
		firstCellOrdinal = -1;
		lastCellOrdinal = -1;
		if (cellset.Formatter.CellTable.Rows.Count > 0)
		{
			firstCellOrdinal = (int)cellset.Formatter.CellTable.Rows[0][ordinalColumnIndex];
			lastCellOrdinal = (int)cellset.Formatter.CellTable.Rows[cellset.Formatter.CellTable.Rows.Count - 1][ordinalColumnIndex];
		}
	}

	private DataRow GetRowByOrdinal(int index)
	{
		if (index < firstCellOrdinal || index > lastCellOrdinal)
		{
			return null;
		}
		int num = cellset.Formatter.CellTable.Rows.Count;
		int num2 = index - firstCellOrdinal;
		num2 = ((num - 1 < index) ? (num - 1) : index);
		int num3 = 0;
		if (previouslyIndexedCellOrdinal != -1 && previouslyIndexedCellRowIndex != -1)
		{
			if (index == previouslyIndexedCellOrdinal)
			{
				return cellset.Formatter.CellTable.Rows[previouslyIndexedCellRowIndex];
			}
			if (index > previouslyIndexedCellOrdinal)
			{
				num3 = previouslyIndexedCellRowIndex + 1;
			}
			else
			{
				num2 = Math.Min(num2, previouslyIndexedCellOrdinal - 1);
			}
		}
		DataRow dataRow = null;
		int num4 = -1;
		int num5 = -1;
		dataRow = cellset.Formatter.CellTable.Rows[num3];
		num4 = (int)dataRow[ordinalColumnIndex];
		if (num4 == index)
		{
			previouslyIndexedCellOrdinal = index;
			previouslyIndexedCellRowIndex = num3;
			return dataRow;
		}
		dataRow = cellset.Formatter.CellTable.Rows[num2];
		num4 = (int)dataRow[ordinalColumnIndex];
		if (num4 == index)
		{
			previouslyIndexedCellOrdinal = index;
			previouslyIndexedCellRowIndex = num2;
			return dataRow;
		}
		int num6 = num3 + 1;
		int num7 = num2 - 1;
		while (num6 <= num7)
		{
			num5 = num6 + (num7 - num6) / 2;
			dataRow = cellset.Formatter.CellTable.Rows[num5];
			num4 = (int)dataRow[ordinalColumnIndex];
			if (num4 == index)
			{
				previouslyIndexedCellOrdinal = index;
				previouslyIndexedCellRowIndex = num5;
				return dataRow;
			}
			if (num4 < index)
			{
				num6 = num5 + 1;
			}
			else
			{
				num7 = num5 - 1;
			}
		}
		return null;
	}

	public void CopyTo(Cell[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		AdomdUtils.CheckCopyToParameters(array, index, Count);
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	internal object GetCellValue(DataRow row)
	{
		return GetProperty(row, valueColumnIndex);
	}

	internal string GetCellFmtValue(DataRow row)
	{
		object property = GetProperty(row, fmtValueColumnIndex);
		if (property == null)
		{
			return string.Empty;
		}
		return property.ToString();
	}

	private object GetProperty(DataRow row, int index)
	{
		if (index < 0 || row == null)
		{
			return null;
		}
		object obj = row[index];
		if (obj is XmlaError)
		{
			throw new AdomdErrorResponseException((XmlaError)obj);
		}
		if (obj is DBNull)
		{
			return null;
		}
		return obj;
	}
}
