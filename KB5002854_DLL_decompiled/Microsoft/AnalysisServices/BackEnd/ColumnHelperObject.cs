using System;
using System.Diagnostics;

namespace Microsoft.AnalysisServices.BackEnd;

[DebuggerDisplay("Name={Name}, Cardinality={Cardinality}, Table={Table.Name}, IsUnique={IsUnique}, DataType={Column.DataType}")]
internal class ColumnHelperObject : RelationshipDetectionHelperObject
{
	private static string[] KeyColumnNames = new string[1] { "ID" };

	private static string[] KeyColumnNameSuffixes = new string[2] { "ID", "KEY" };

	private TableHelperObject _table;

	private string _columnId;

	private long _cardinality;

	private bool _isUnique;

	private DataTypeClass _dataTypeClass;

	private bool _doesNameLookLikeKey;

	private long? _minLongValue;

	internal TableHelperObject Table => _table;

	internal DataModelingColumn Column => _table.DataModelingTable.Columns.GetByID(_columnId);

	internal long Cardinality => _cardinality;

	internal bool IsUnique
	{
		get
		{
			return _isUnique;
		}
		set
		{
			_isUnique = value;
		}
	}

	internal bool IsRowNumber => Column.IsRowNumber;

	internal string Name => Column.Name;

	internal DataTypeClass DataTypeClass => _dataTypeClass;

	internal RelationshipDetector Detector => _table.Detector;

	internal bool DoesNameLookLikeKey => _doesNameLookLikeKey;

	internal long? MinLongValue
	{
		get
		{
			return _minLongValue;
		}
		set
		{
			_minLongValue = value;
		}
	}

	internal bool IsDateTablePrimaryKey
	{
		get
		{
			if (Table.IsDateTable)
			{
				return Column == Table.DataModelingTable.PrimaryKeyColumn;
			}
			return false;
		}
	}

	internal ColumnHelperObject(TableHelperObject table, string columnId, long columnCardinality)
	{
		_table = table;
		_columnId = columnId;
		DataModelingColumn column = Column;
		_dataTypeClass = DataModelingUtil.ClassifyDataType(column.DataType);
		_doesNameLookLikeKey = DoesNameMatchKeyColumnNamePattern(column);
		_cardinality = columnCardinality;
	}

	private static bool DoesNameMatchKeyColumnNamePattern(DataModelingColumn dataModelingCol)
	{
		string name = dataModelingCol.Name;
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		for (int i = 0; i < KeyColumnNames.Length; i++)
		{
			if (name.Equals(KeyColumnNames[i], StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		string name2 = dataModelingCol.Table.Name;
		if (string.IsNullOrEmpty(name2))
		{
			return false;
		}
		int length = name2.Length;
		int length2 = name.Length;
		if (length2 > length)
		{
			for (int j = 0; j < KeyColumnNameSuffixes.Length; j++)
			{
				string text = KeyColumnNameSuffixes[j];
				int length3 = text.Length;
				if (length2 == length + length3 && name.StartsWith(name2, StringComparison.OrdinalIgnoreCase) && name.EndsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}
}
