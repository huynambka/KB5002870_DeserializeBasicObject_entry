using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DefaultCandidateGenerationSimpleTests : ICandidateGenerationSimpleTests
{
	private const int EmptyColumnCardinality = 1;

	private bool _allowBooleanColumn;

	private bool _DataTypeMustBeTheSame;

	private List<string> _columnNameBlacklist;

	internal bool DataTypeMustBeTheSame
	{
		get
		{
			return _DataTypeMustBeTheSame;
		}
		set
		{
			_DataTypeMustBeTheSame = value;
		}
	}

	internal bool AllowBooleanColumn
	{
		get
		{
			return _allowBooleanColumn;
		}
		set
		{
			_allowBooleanColumn = value;
		}
	}

	internal DefaultCandidateGenerationSimpleTests()
	{
	}

	internal void AddColumnNameToBlacklist(string columnName)
	{
		if (_columnNameBlacklist == null)
		{
			_columnNameBlacklist = new List<string>();
		}
		_columnNameBlacklist.Add(columnName);
	}

	private bool IsColumnInBlacklist(string columnName)
	{
		if (_columnNameBlacklist == null)
		{
			return false;
		}
		for (int i = 0; i < _columnNameBlacklist.Count; i++)
		{
			if (string.Equals(_columnNameBlacklist[i], columnName, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsDataTypeClassAllowed(DataTypeClass cls)
	{
		if (cls == DataTypeClass.Integer || cls == DataTypeClass.String || cls == DataTypeClass.DateTime)
		{
			return true;
		}
		if (_allowBooleanColumn && cls == DataTypeClass.Boolean)
		{
			return true;
		}
		return false;
	}

	public bool TestTablePair(TableHelperObject fromTable, TableHelperObject toTable)
	{
		if (fromTable == toTable)
		{
			return false;
		}
		return true;
	}

	public bool TestToColumn(ColumnHelperObject toColumn)
	{
		if (toColumn.Cardinality <= 1 || !toColumn.IsUnique)
		{
			return false;
		}
		if (!IsDataTypeClassAllowed(toColumn.DataTypeClass))
		{
			return false;
		}
		if (toColumn.IsRowNumber)
		{
			return false;
		}
		if (IsColumnInBlacklist(toColumn.Name))
		{
			return false;
		}
		return true;
	}

	public bool TestColumnPair(ColumnHelperObject fromColumn, ColumnHelperObject toColumn)
	{
		if (fromColumn.Cardinality <= 1)
		{
			return false;
		}
		if (fromColumn.Cardinality > toColumn.Cardinality + 1)
		{
			return false;
		}
		if (_DataTypeMustBeTheSame)
		{
			if (fromColumn.Column.DataType != toColumn.Column.DataType)
			{
				return false;
			}
		}
		else if (fromColumn.DataTypeClass != toColumn.DataTypeClass)
		{
			return false;
		}
		if (fromColumn.IsRowNumber)
		{
			return false;
		}
		if (fromColumn.DataTypeClass == DataTypeClass.DateTime && (fromColumn.Table.IsDateTable || !toColumn.IsDateTablePrimaryKey))
		{
			return false;
		}
		if (IsColumnInBlacklist(fromColumn.Name))
		{
			return false;
		}
		return true;
	}
}
