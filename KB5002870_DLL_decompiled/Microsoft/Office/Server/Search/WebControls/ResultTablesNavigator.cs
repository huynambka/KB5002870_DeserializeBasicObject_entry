using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

internal class ResultTablesNavigator : XPathNavigator
{
	private enum TablePropertyIndex
	{
		RowsIndex,
		ResultTypeIndex,
		MaxTableProperty
	}

	private Dictionary<ResultTableIndexer, ResultTable> resultTableLookup;

	private NameTable nameTable;

	private Dictionary<ResultTableIndexer, List<string>> attributeNameLookup;

	private List<ResultTableIndexer> tableIndexer;

	private int depth;

	private int tableIndex;

	private int rowIndex;

	private int colIndex;

	private int slotIndex;

	private int tablePropIndex;

	private List<string> targetResultTables;

	private int startingItemIndex;

	private List<string> allowedProperties;

	private Dictionary<string, List<int>> slotMappingsIndex;

	internal List<string> TargetResultTables
	{
		get
		{
			if (targetResultTables == null)
			{
				targetResultTables = new List<string>();
			}
			return targetResultTables;
		}
	}

	internal int StartingItemIndex
	{
		get
		{
			return startingItemIndex;
		}
		set
		{
			if (value < 1)
			{
				startingItemIndex = 1;
			}
			else
			{
				startingItemIndex = value;
			}
		}
	}

	internal List<string> AllowedProperties
	{
		get
		{
			if (allowedProperties == null)
			{
				allowedProperties = new List<string>();
			}
			return allowedProperties;
		}
	}

	public override string LocalName => Name;

	public override string Name
	{
		get
		{
			switch (depth)
			{
			case 0:
				return "ResultTables";
			case 1:
				return "ResultTable";
			case 2:
				if (tablePropIndex == 0)
				{
					return "Rows";
				}
				if (tablePropIndex == 1)
				{
					return "ResultType";
				}
				break;
			case 3:
				return "Row";
			case 4:
			{
				ResultTableIndexer key = tableIndexer[tableIndex];
				if (colIndex >= 0 && colIndex < attributeNameLookup[key].Count)
				{
					return attributeNameLookup[key][colIndex];
				}
				if (slotIndex >= 0 && slotIndex < slotMappingsIndex.Count)
				{
					return slotMappingsIndex.ElementAt(slotIndex).Key;
				}
				break;
			}
			default:
				return string.Empty;
			}
			return string.Empty;
		}
	}

	public override XmlNameTable NameTable
	{
		get
		{
			if (nameTable == null)
			{
				nameTable = new NameTable();
			}
			return nameTable;
		}
	}

	public override XPathNodeType NodeType
	{
		get
		{
			XPathNodeType result = XPathNodeType.All;
			switch (depth)
			{
			case 0:
				return XPathNodeType.Root;
			case 1:
			case 2:
			case 3:
			case 4:
				result = XPathNodeType.Element;
				break;
			}
			return result;
		}
	}

	public override string Prefix => string.Empty;

	public override string Value
	{
		get
		{
			ResultTableIndexer resultTableIndexer = null;
			switch (depth)
			{
			case 2:
				if (tablePropIndex == 1 && tableIndex >= 0 && tableIndex < tableIndexer.Count)
				{
					resultTableIndexer = tableIndexer[tableIndex];
					return resultTableIndexer.TableType;
				}
				break;
			case 4:
			{
				ResultTable currentResultTable = GetCurrentResultTable();
				if (currentResultTable == null || currentResultTable.ResultRows == null)
				{
					break;
				}
				if (currentResultTable.ResultRows.Count != currentResultTable.RowCount)
				{
					ULS.SendTraceTag(2470944u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx, "Search results RenderOnServer: Unexpected result count mismatch (resultTable.ResultRows.Count != resultTable.RowCount)");
				}
				bool flag = rowIndex < currentResultTable.ResultRows.Count && rowIndex >= 0;
				if (colIndex < currentResultTable.FieldCount && colIndex >= 0 && flag)
				{
					object obj = currentResultTable.ResultRows[rowIndex][colIndex];
					if (obj is byte[])
					{
						return Encoding.Unicode.GetString(obj as byte[]);
					}
					return obj.ToString();
				}
				if (colIndex < 0 || !flag || slotIndex < 0 || slotIndex >= slotMappingsIndex.Count)
				{
					break;
				}
				List<int> value = slotMappingsIndex.ElementAt(slotIndex).Value;
				ResultTablesNavigator resultTablesNavigator = new ResultTablesNavigator(this);
				foreach (int item in value)
				{
					resultTablesNavigator.colIndex = item;
					if (!string.IsNullOrEmpty(resultTablesNavigator.Value))
					{
						return SPHttpUtility.HtmlDecode(resultTablesNavigator.Value);
					}
				}
				break;
			}
			}
			return string.Empty;
		}
	}

	public override bool IsEmptyElement => false;

	public override string NamespaceURI => string.Empty;

	public override string BaseURI => string.Empty;

	public ResultTablesNavigator()
	{
		nameTable = new NameTable();
		nameTable.Add("ResultTables");
		nameTable.Add("ResultTable");
		nameTable.Add("Rows");
		nameTable.Add("Row");
		nameTable.Add("ResultType");
	}

	public ResultTablesNavigator(ResultTablesNavigator navigator)
	{
		if (navigator != null)
		{
			depth = navigator.depth;
			tableIndex = navigator.tableIndex;
			rowIndex = navigator.rowIndex;
			colIndex = navigator.colIndex;
			tablePropIndex = navigator.tablePropIndex;
			nameTable = navigator.nameTable;
			attributeNameLookup = navigator.attributeNameLookup;
			tableIndexer = navigator.tableIndexer;
			resultTableLookup = navigator.resultTableLookup;
			TargetResultTables.AddRange(navigator.TargetResultTables);
			StartingItemIndex = navigator.StartingItemIndex;
			AllowedProperties.AddRange(navigator.AllowedProperties);
			slotMappingsIndex = navigator.slotMappingsIndex;
			slotIndex = navigator.slotIndex;
		}
	}

	public override XPathNavigator Clone()
	{
		return new ResultTablesNavigator(this);
	}

	public override bool IsSamePosition(XPathNavigator other)
	{
		return false;
	}

	public override bool MoveTo(XPathNavigator other)
	{
		if (other != null)
		{
			ResultTablesNavigator resultTablesNavigator = (ResultTablesNavigator)other;
			tableIndex = resultTablesNavigator.tableIndex;
			rowIndex = resultTablesNavigator.rowIndex;
			colIndex = resultTablesNavigator.colIndex;
			tablePropIndex = resultTablesNavigator.tablePropIndex;
			return true;
		}
		return false;
	}

	public override bool MoveToFirstChild()
	{
		if (depth >= 4 || !IsTargetedResultTable() || tableIndexer == null || tableIndexer.Count == 0)
		{
			return false;
		}
		bool result = false;
		if (depth == 0)
		{
			tableIndex = 0;
			tablePropIndex = 0;
			ResultTable currentResultTable = GetCurrentResultTable();
			if (currentResultTable != null && currentResultTable.ResultRows != null && currentResultTable.ResultRows.Count > 0)
			{
				depth++;
				result = true;
			}
		}
		else if (depth == 2 || depth == 1)
		{
			depth++;
			rowIndex = StartingItemIndex - 1;
			result = true;
		}
		else if (depth == 3)
		{
			depth++;
			colIndex = 0;
			slotIndex = -1;
			ResultTable currentResultTable2 = GetCurrentResultTable();
			while (colIndex < currentResultTable2.FieldCount && !IsAllowedProperty())
			{
				colIndex++;
			}
			if (colIndex < currentResultTable2.FieldCount)
			{
				result = true;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	public override bool MoveToId(string id)
	{
		throw new NotImplementedException();
	}

	public override bool MoveToNext()
	{
		if (!IsTargetedResultTable())
		{
			return false;
		}
		bool result = false;
		ResultTable resultTable = null;
		switch (depth)
		{
		case 1:
			if (tableIndex < tableIndexer.Count - 1)
			{
				tableIndex++;
				result = true;
			}
			break;
		case 2:
			if (tablePropIndex < 1)
			{
				tablePropIndex++;
				result = true;
			}
			break;
		case 3:
			resultTable = GetCurrentResultTable();
			if (resultTable != null && resultTable.ResultRows != null && resultTable.ResultRows.Count != resultTable.RowCount)
			{
				ULS.SendTraceTag(2470945u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx, "Search results RenderOnServer: Unexpected result count mismatch (resultTable.ResultRows.Count != resultTable.RowCount)");
			}
			if (resultTable != null && rowIndex < resultTable.ResultRows.Count - 1)
			{
				rowIndex++;
				result = true;
			}
			break;
		case 4:
			resultTable = GetCurrentResultTable();
			if (resultTable == null)
			{
				break;
			}
			if (colIndex < resultTable.FieldCount - 1)
			{
				colIndex++;
				while (colIndex < resultTable.FieldCount && !IsAllowedProperty())
				{
					colIndex++;
				}
				if (colIndex < resultTable.FieldCount)
				{
					result = true;
					break;
				}
			}
			colIndex = resultTable.FieldCount + 1;
			if (slotMappingsIndex != null && slotIndex < slotMappingsIndex.Count - 1)
			{
				slotIndex++;
				result = true;
			}
			break;
		}
		return result;
	}

	public override bool MoveToFirstAttribute()
	{
		throw new NotImplementedException();
	}

	public override bool MoveToNextAttribute()
	{
		throw new NotImplementedException();
	}

	public override bool MoveToParent()
	{
		switch (depth)
		{
		case 1:
			MoveToRoot();
			return true;
		case 2:
		case 3:
			tablePropIndex = 0;
			rowIndex = -1;
			colIndex = -1;
			slotIndex = -1;
			return true;
		case 4:
			colIndex = -1;
			slotIndex = -1;
			return true;
		default:
			return false;
		}
	}

	public override bool MoveToPrevious()
	{
		throw new NotImplementedException();
	}

	public override void MoveToRoot()
	{
		depth = 0;
		tableIndex = -1;
		rowIndex = -1;
		colIndex = -1;
		slotIndex = -1;
		tablePropIndex = -1;
	}

	public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
	{
		return false;
	}

	public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
	{
		return false;
	}

	internal void ConnectToResultTableCollection(ResultTableCollection resultTables, Dictionary<string, List<string>> slotMappings)
	{
		if (resultTables == null)
		{
			return;
		}
		resultTableLookup = new Dictionary<ResultTableIndexer, ResultTable>();
		tableIndexer = new List<ResultTableIndexer>();
		attributeNameLookup = new Dictionary<ResultTableIndexer, List<string>>();
		foreach (ResultTable resultTable in resultTables)
		{
			ResultTableIndexer resultTableIndexer = new ResultTableIndexer(resultTable.TableType, resultTable.QueryId);
			resultTableLookup.Add(resultTableIndexer, resultTable);
			attributeNameLookup.Add(resultTableIndexer, new List<string>(resultTable.FieldCount));
			foreach (DataColumn column in resultTable.Table.Columns)
			{
				nameTable.Add(column.ColumnName);
				attributeNameLookup[resultTableIndexer].Add(column.ColumnName);
			}
			tableIndexer.Add(resultTableIndexer);
		}
		PopulateSlotMappingsIndex(slotMappings);
	}

	private ResultTable GetCurrentResultTable()
	{
		if (tableIndex >= 0 && tableIndex < tableIndexer.Count)
		{
			ResultTableIndexer key = tableIndexer[tableIndex];
			return resultTableLookup[key];
		}
		return null;
	}

	private bool IsTargetedResultTable()
	{
		if (TargetResultTables.Count == 0)
		{
			return true;
		}
		if (depth <= 1)
		{
			return true;
		}
		if (tableIndex >= 0 && tableIndex < tableIndexer.Count)
		{
			ResultTableIndexer resultTableIndexer = tableIndexer[tableIndex];
			string tableType = resultTableIndexer.TableType;
			if (TargetResultTables.Contains(tableType))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsAllowedProperty()
	{
		GetCurrentResultTable();
		ResultTableIndexer key = tableIndexer[tableIndex];
		if (colIndex >= 0 && colIndex < attributeNameLookup[key].Count)
		{
			string item = attributeNameLookup[key][colIndex];
			if (AllowedProperties.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	private void PopulateSlotMappingsIndex(Dictionary<string, List<string>> slotMappings)
	{
		if (slotMappings == null)
		{
			return;
		}
		slotMappingsIndex = new Dictionary<string, List<int>>(slotMappings.Count);
		foreach (string key in slotMappings.Keys)
		{
			slotMappingsIndex.Add(key, new List<int>());
			if (slotMappings[key] != null)
			{
				foreach (string item in slotMappings[key])
				{
					slotMappingsIndex[key].Add(FindPropertyIndex(item));
				}
			}
			nameTable.Add(key);
		}
	}

	private int FindPropertyIndex(string propertyName)
	{
		int result = -1;
		if (attributeNameLookup.Count > 0)
		{
			List<string> value = attributeNameLookup.ElementAt(0).Value;
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].Equals(propertyName))
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}
}
