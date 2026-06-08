using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class CellProperty : ISubordinateObject
{
	private DataTable cellsTable;

	private DataRow cellRow;

	private int propOrdinal;

	private Cell cell;

	private int hashCode;

	private bool hashCodeCalculated;

	public string Name => cellsTable.Columns[propOrdinal].Caption;

	public string Namespace => cellsTable.Columns[propOrdinal].Namespace;

	public object Value
	{
		get
		{
			object obj = null;
			if (cellRow != null)
			{
				obj = cellRow[propOrdinal];
			}
			else if (Name == "CellOrdinal")
			{
				obj = cell.Ordinal;
			}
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

	object ISubordinateObject.Parent => cell;

	int ISubordinateObject.Ordinal => propOrdinal;

	Type ISubordinateObject.Type => typeof(CellProperty);

	internal CellProperty(DataTable cellsTable, DataRow cellRow, int propOrdinal, Cell cell)
	{
		this.cellsTable = cellsTable;
		this.cellRow = cellRow;
		this.propOrdinal = propOrdinal;
		this.cell = cell;
	}

	public override string ToString()
	{
		return Name;
	}

	public override int GetHashCode()
	{
		if (!hashCodeCalculated)
		{
			hashCode = AdomdUtils.GetHashCode(this);
			hashCodeCalculated = true;
		}
		return hashCode;
	}

	public override bool Equals(object obj)
	{
		return AdomdUtils.Equals(this, obj as ISubordinateObject);
	}

	public static bool operator ==(CellProperty o1, CellProperty o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(CellProperty o1, CellProperty o2)
	{
		return !(o1 == o2);
	}
}
