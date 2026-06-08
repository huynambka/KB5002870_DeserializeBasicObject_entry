using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class PushedDataInfo
{
	public enum PasteType
	{
		PasteCreate,
		PasteAppend,
		PasteReplace
	}

	public enum LinkTableType
	{
		None,
		Create,
		UpdateAll,
		UpdateCurrent
	}

	private List<DataModelingColumnInfo> columnInfoList;

	private PasteType pasteType;

	private string tableID;

	private string tableName;

	private bool isCanceled;

	private LinkTableType linkTableType;

	private Dictionary<LinkedTableInfo, object> linkedTableList;

	public List<DataModelingColumnInfo> ColumnInfoList
	{
		get
		{
			return columnInfoList;
		}
		set
		{
			columnInfoList = value;
		}
	}

	internal PasteType PasteAction
	{
		get
		{
			return pasteType;
		}
		set
		{
			pasteType = value;
		}
	}

	internal LinkTableType LinkTableAction
	{
		get
		{
			return linkTableType;
		}
		set
		{
			linkTableType = value;
		}
	}

	public string TableID
	{
		get
		{
			return tableID;
		}
		set
		{
			tableID = value;
		}
	}

	public string TableName
	{
		get
		{
			return tableName;
		}
		set
		{
			tableName = value;
		}
	}

	public bool IsCanceled
	{
		get
		{
			return isCanceled;
		}
		set
		{
			isCanceled = value;
		}
	}

	public bool StructureChanged { get; set; }

	internal IEnumerable<Tuple<string, string>> AddedLinkedTableColumnsInfo { get; set; }

	public string WarningMessage { get; set; }

	public CopyPasteActionType CopyPasteActionType { get; private set; }

	public PushedDataInfo(PasteType pasteType)
	{
		this.pasteType = pasteType;
		linkTableType = LinkTableType.None;
		linkedTableList = new Dictionary<LinkedTableInfo, object>();
		StructureChanged = false;
		isCanceled = false;
	}

	public PushedDataInfo(PasteType pasteType, CopyPasteActionType actionType)
	{
		this.pasteType = pasteType;
		CopyPasteActionType = actionType;
		linkTableType = LinkTableType.None;
		linkedTableList = new Dictionary<LinkedTableInfo, object>();
		StructureChanged = false;
		isCanceled = false;
	}

	public bool AddLinkedTable(LinkedTableInfo linkedTable)
	{
		if (linkedTable != null && !linkedTableList.ContainsKey(linkedTable))
		{
			linkedTableList.Add(linkedTable, null);
			return true;
		}
		return false;
	}

	public bool GetLinkedTableData(LinkedTableInfo linkedTable, out object data)
	{
		data = null;
		if (linkedTableList.ContainsKey(linkedTable))
		{
			data = linkedTableList[linkedTable];
			return true;
		}
		return false;
	}

	public bool SetLinkedTableData(LinkedTableInfo linkedTable, object data)
	{
		if (linkedTableList.ContainsKey(linkedTable))
		{
			linkedTableList[linkedTable] = data;
			return true;
		}
		return false;
	}

	public LinkedTableInfo GetLinkedTableByExcelName(string tableName)
	{
		foreach (LinkedTableInfo key in linkedTableList.Keys)
		{
			if (string.Compare(key.ExcelTableName, tableName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return key;
			}
		}
		return null;
	}

	public ReadOnlyCollection<LinkedTableInfo> GetLinkedTables()
	{
		return new ReadOnlyCollection<LinkedTableInfo>(new List<LinkedTableInfo>(linkedTableList.Keys));
	}
}
