using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public sealed class LinkedTables
{
	public const string SerializationName = "LinkedTables";

	private List<LinkedTableInfo> linkedTableList;

	public List<LinkedTableInfo> LinkedTableList
	{
		get
		{
			if (linkedTableList == null)
			{
				linkedTableList = new List<LinkedTableInfo>();
			}
			return linkedTableList;
		}
	}

	public bool IsAnyTableDirty
	{
		get
		{
			foreach (LinkedTableInfo linkedTable in LinkedTableList)
			{
				if (linkedTable.UpdateNeeded)
				{
					return true;
				}
			}
			return false;
		}
	}

	public LinkedTableInfo GetTableByExcelTableName(string tableName)
	{
		if (!string.IsNullOrEmpty(tableName))
		{
			foreach (LinkedTableInfo linkedTable in LinkedTableList)
			{
				if (string.Compare(linkedTable.ExcelTableName, tableName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return linkedTable;
				}
			}
			return null;
		}
		return null;
	}

	public LinkedTableInfo GetTableByGeminiTableId(string tableId)
	{
		if (!string.IsNullOrEmpty(tableId))
		{
			foreach (LinkedTableInfo linkedTable in LinkedTableList)
			{
				if (string.Compare(linkedTable.GeminiTableId, tableId, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return linkedTable;
				}
			}
			return null;
		}
		return null;
	}

	public bool Remove(LinkedTableInfo table)
	{
		return LinkedTableList.Remove(table);
	}

	public bool AddReplaceTable(LinkedTableInfo table)
	{
		if (table != null)
		{
			foreach (LinkedTableInfo linkedTable in LinkedTableList)
			{
				if (string.Compare(linkedTable.ExcelTableName, table.ExcelTableName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					LinkedTableList.Remove(linkedTable);
					break;
				}
			}
			LinkedTableList.Add(table);
			return true;
		}
		return false;
	}

	public void ClearUpdateNeededForAllTables()
	{
		foreach (LinkedTableInfo linkedTable in LinkedTableList)
		{
			linkedTable.UpdateNeeded = false;
		}
	}

	public void SetUpdateNeededForAllTables()
	{
		foreach (LinkedTableInfo linkedTable in LinkedTableList)
		{
			linkedTable.UpdateNeeded = true;
		}
	}

	public bool SetUpdateNeededForTable(string excelTableName, bool value)
	{
		LinkedTableInfo tableByExcelTableName = GetTableByExcelTableName(excelTableName);
		if (tableByExcelTableName == null)
		{
			return false;
		}
		tableByExcelTableName.UpdateNeeded = value;
		return true;
	}

	public bool IsExcelTableLinked(string excelTableName)
	{
		if (string.IsNullOrEmpty(excelTableName))
		{
			return false;
		}
		foreach (LinkedTableInfo linkedTable in LinkedTableList)
		{
			if (string.Compare(linkedTable.ExcelTableName, excelTableName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}
}
