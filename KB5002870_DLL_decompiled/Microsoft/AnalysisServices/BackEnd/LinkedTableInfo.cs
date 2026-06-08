using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public sealed class LinkedTableInfo
{
	private List<LinkedColumnInfo> linkedColumns;

	public string ExcelTableName { get; set; }

	public string GeminiTableId { get; set; }

	public List<LinkedColumnInfo> LinkedColumnList
	{
		get
		{
			if (linkedColumns == null)
			{
				linkedColumns = new List<LinkedColumnInfo>();
			}
			return linkedColumns;
		}
	}

	public bool UpdateNeeded { get; set; }

	public int RowCount { get; set; }

	public bool AddColumn(LinkedColumnInfo columnInfo)
	{
		if (columnInfo != null)
		{
			LinkedColumnList.Add(columnInfo);
			return true;
		}
		return false;
	}

	public LinkedColumnInfo GetColumnByExcelName(string columnName)
	{
		foreach (LinkedColumnInfo linkedColumn in LinkedColumnList)
		{
			if (string.Compare(linkedColumn.ExcelColumnName, columnName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return linkedColumn;
			}
		}
		return null;
	}

	public LinkedColumnInfo GetColumnByGeminiId(string columnId)
	{
		foreach (LinkedColumnInfo linkedColumn in LinkedColumnList)
		{
			if (string.Compare(linkedColumn.GeminiColumnId, columnId, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return linkedColumn;
			}
		}
		return null;
	}
}
