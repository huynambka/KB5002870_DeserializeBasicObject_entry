using System.Collections.Generic;

namespace Microsoft.SharePoint.UserCode;

internal class SPAssemblyMetaDataTable
{
	private List<SPAssemblyMetaDataColumn> columns;

	private List<SPAssemblyMetaDataRow> rows;

	private string m_name;

	private SPAssemblyParser parser;

	private bool isValid = true;

	private bool isSorted = true;

	private long rowCount;

	private SPAssemblyMetaDataTableId id;

	private Dictionary<string, SPAssemblyMetaDataColumn> columnsByName;

	public SPAssemblyMetaDataTableId Id => id;

	public IList<SPAssemblyMetaDataColumn> Columns => columns;

	public IList<SPAssemblyMetaDataRow> Rows => rows;

	public SPAssemblyParser Parser => parser;

	public long RowCount
	{
		get
		{
			return rowCount;
		}
		set
		{
			rowCount = value;
		}
	}

	public bool IsValid
	{
		get
		{
			return isValid;
		}
		set
		{
			isValid = value;
		}
	}

	public bool IsSorted
	{
		get
		{
			return isSorted;
		}
		set
		{
			isSorted = value;
		}
	}

	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	public SPAssemblyMetaDataTable(SPAssemblyParser parser, SPAssemblyMetaDataTableId id)
	{
		this.id = id;
		this.parser = parser;
		columns = new List<SPAssemblyMetaDataColumn>();
		rows = new List<SPAssemblyMetaDataRow>();
	}

	public SPAssemblyMetaDataColumn AddColumn(string name, SPAssemblyMetaDataColumnType type)
	{
		SPAssemblyMetaDataColumn sPAssemblyMetaDataColumn = new SPAssemblyMetaDataColumn(this);
		sPAssemblyMetaDataColumn.Name = name;
		sPAssemblyMetaDataColumn.Type = type;
		sPAssemblyMetaDataColumn.Index = columns.Count;
		sPAssemblyMetaDataColumn.SetTargetTableIndexes(null);
		columns.Add(sPAssemblyMetaDataColumn);
		return sPAssemblyMetaDataColumn;
	}

	public SPAssemblyMetaDataColumn AddColumn(string name, SPAssemblyMetaDataColumnType type, SPCodedIndexType codedIndexType)
	{
		SPAssemblyMetaDataColumn sPAssemblyMetaDataColumn = new SPAssemblyMetaDataColumn(this);
		sPAssemblyMetaDataColumn.Name = name;
		sPAssemblyMetaDataColumn.Type = type;
		sPAssemblyMetaDataColumn.Index = columns.Count;
		sPAssemblyMetaDataColumn.CodedIndexType = codedIndexType;
		columns.Add(sPAssemblyMetaDataColumn);
		return sPAssemblyMetaDataColumn;
	}

	public SPAssemblyMetaDataColumn AddColumn(string name, SPAssemblyMetaDataColumnType type, SPAssemblyMetaDataTableId tableIndex)
	{
		SPAssemblyMetaDataColumn sPAssemblyMetaDataColumn = new SPAssemblyMetaDataColumn(this);
		sPAssemblyMetaDataColumn.Name = name;
		sPAssemblyMetaDataColumn.Type = type;
		sPAssemblyMetaDataColumn.Index = columns.Count;
		sPAssemblyMetaDataColumn.SetTargetTableIndexes(new SPAssemblyMetaDataTableId[1] { tableIndex });
		columns.Add(sPAssemblyMetaDataColumn);
		return sPAssemblyMetaDataColumn;
	}

	public SPAssemblyMetaDataColumn GetColumn(string name)
	{
		if (columnsByName == null)
		{
			columnsByName = new Dictionary<string, SPAssemblyMetaDataColumn>();
			foreach (SPAssemblyMetaDataColumn column in columns)
			{
				columnsByName.Add(column.Name, column);
			}
		}
		if (columnsByName.ContainsKey(name))
		{
			return columnsByName[name];
		}
		return null;
	}

	public SPAssemblyMetaDataRow AddRow()
	{
		SPAssemblyMetaDataRow sPAssemblyMetaDataRow = new SPAssemblyMetaDataRow(this);
		sPAssemblyMetaDataRow.Index = Rows.Count;
		Rows.Add(sPAssemblyMetaDataRow);
		return sPAssemblyMetaDataRow;
	}
}
