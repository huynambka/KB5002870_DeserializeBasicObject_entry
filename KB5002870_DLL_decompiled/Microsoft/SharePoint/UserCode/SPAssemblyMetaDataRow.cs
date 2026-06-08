using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.UserCode;

internal class SPAssemblyMetaDataRow
{
	private object[] data;

	private int rowIndex = -1;

	private SPAssemblyMetaDataTable table;

	public int Index
	{
		get
		{
			return rowIndex;
		}
		set
		{
			rowIndex = value;
		}
	}

	public SPAssemblyMetaDataTable Table => table;

	public SPAssemblyMetaDataRow(SPAssemblyMetaDataTable table)
	{
		this.table = table;
		data = new object[this.table.Columns.Count];
	}

	internal void SetData(int columnIndex, object dataValue)
	{
		data[columnIndex] = dataValue;
	}

	public SPAssemblyMetaDataTable GetLookupTable(string columnName)
	{
		SPAssemblyMetaDataColumn column = table.GetColumn(columnName);
		if (column == null)
		{
			return null;
		}
		SPAssemblyMetaDataTableLookup sPAssemblyMetaDataTableLookup = (SPAssemblyMetaDataTableLookup)data[column.Index];
		if (sPAssemblyMetaDataTableLookup.Index > int.MaxValue)
		{
			throw new NotImplementedException("LargeTablesNotSupported");
		}
		return table.Parser.Tables[(int)sPAssemblyMetaDataTableLookup.TableId];
	}

	public int GetLookupIndex(string columnName)
	{
		SPAssemblyMetaDataColumn column = table.GetColumn(columnName);
		if (column == null)
		{
			return 0;
		}
		SPAssemblyMetaDataTableLookup sPAssemblyMetaDataTableLookup = (SPAssemblyMetaDataTableLookup)data[column.Index];
		if (sPAssemblyMetaDataTableLookup.Index > int.MaxValue)
		{
			throw new NotImplementedException("LargeTablesNotSupported");
		}
		return (int)sPAssemblyMetaDataTableLookup.Index;
	}

	public ICollection<SPAssemblyMetaDataRow> GetLookupRowList(string columnName)
	{
		SPAssemblyMetaDataColumn column = table.GetColumn(columnName);
		if (column == null)
		{
			return null;
		}
		SPAssemblyMetaDataTableLookup sPAssemblyMetaDataTableLookup = (SPAssemblyMetaDataTableLookup)data[column.Index];
		if (sPAssemblyMetaDataTableLookup.Index > int.MaxValue)
		{
			throw new NotImplementedException("LargeTablesNotSupported");
		}
		SPAssemblyMetaDataTable sPAssemblyMetaDataTable = table.Parser.Tables[(int)sPAssemblyMetaDataTableLookup.TableId];
		int lookupIndex = GetLookupIndex(columnName);
		if (lookupIndex == 0)
		{
			return null;
		}
		List<SPAssemblyMetaDataRow> list = new List<SPAssemblyMetaDataRow>();
		int num = -1;
		num = ((rowIndex >= Table.Rows.Count - 1) ? ((int)sPAssemblyMetaDataTable.RowCount - 1) : Table.Rows[rowIndex + 1].GetLookupIndex(columnName));
		if (num >= sPAssemblyMetaDataTable.RowCount)
		{
			num--;
		}
		if (lookupIndex < sPAssemblyMetaDataTable.RowCount)
		{
			for (int i = lookupIndex; i < num; i++)
			{
				SPAssemblyMetaDataRow item = sPAssemblyMetaDataTable.Rows[i];
				list.Add(item);
			}
		}
		return list;
	}

	public SPAssemblyMetaDataRow GetLookupRow(string columnName)
	{
		SPAssemblyMetaDataColumn column = table.GetColumn(columnName);
		if (column == null)
		{
			return null;
		}
		SPAssemblyMetaDataTableLookup sPAssemblyMetaDataTableLookup = (SPAssemblyMetaDataTableLookup)data[column.Index];
		if (sPAssemblyMetaDataTableLookup.Index > int.MaxValue)
		{
			throw new NotImplementedException("LargeTablesNotSupported");
		}
		SPAssemblyMetaDataTable sPAssemblyMetaDataTable = table.Parser.Tables[(int)sPAssemblyMetaDataTableLookup.TableId];
		int num = (int)sPAssemblyMetaDataTableLookup.Index;
		if (num == 0)
		{
			return null;
		}
		return sPAssemblyMetaDataTable.Rows[num - 1];
	}

	public int GetIntData(string columnName)
	{
		SPAssemblyMetaDataColumn column = table.GetColumn(columnName);
		if (column == null)
		{
			throw new InvalidOperationException("InvalidColumnName");
		}
		object obj = data[column.Index];
		if (obj is int)
		{
			return (int)obj;
		}
		if (obj is byte[] array)
		{
			int num = array[0] + array[1] * 256;
			if (array.Length == 4)
			{
				num += array[2] * 65536 + array[3] * 16777216;
			}
			return num;
		}
		if (obj is SPAssemblyMetaDataTableLookup sPAssemblyMetaDataTableLookup)
		{
			return (int)sPAssemblyMetaDataTableLookup.Index;
		}
		throw new InvalidOperationException("DataNotFound");
	}

	public short GetInt16Data(string columnName)
	{
		SPAssemblyMetaDataColumn column = table.GetColumn(columnName);
		if (column == null)
		{
			throw new InvalidOperationException("InvalidColumnName");
		}
		object obj = data[column.Index];
		if (obj is int)
		{
			return (short)obj;
		}
		if (obj is byte[] array)
		{
			return (short)(array[0] + array[1] * 256);
		}
		throw new InvalidOperationException("DataNotFound");
	}

	public string GetStringData(string columnName)
	{
		SPAssemblyMetaDataColumn column = table.GetColumn(columnName);
		if (column == null)
		{
			return null;
		}
		object obj = data[column.Index];
		long key = -1L;
		if (obj is int)
		{
			key = (int)obj;
		}
		else if (obj is long)
		{
			key = (long)obj;
		}
		if (table.Parser.StringsHeap.ContainsKey(key))
		{
			return table.Parser.StringsHeap[key];
		}
		throw new InvalidOperationException("StringNotFound");
	}
}
