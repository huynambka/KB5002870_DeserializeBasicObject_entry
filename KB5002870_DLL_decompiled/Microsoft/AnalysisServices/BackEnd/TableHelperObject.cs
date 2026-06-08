using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.AnalysisServices.BackEnd;

[DebuggerDisplay("Name={Name}, Cardinality={Cardinality}")]
internal class TableHelperObject : RelationshipDetectionHelperObject
{
	private string _tableId;

	private long _cardinality;

	private Dictionary<DataModelingColumn, ColumnHelperObject> _columnHelperLookup;

	private RelationshipDetector _detector;

	private DataModelingSandbox _sandbox;

	internal long Cardinality => _cardinality;

	internal IEnumerable<ColumnHelperObject> Columns => _columnHelperLookup.Values;

	internal string Name => DataModelingTable.Name;

	internal bool IsDateTable => DataModelingTable.Type == DataModelingTableType.Date;

	internal RelationshipDetector Detector => _detector;

	internal DataModelingTable DataModelingTable => _sandbox.Tables.GetTableByID(_tableId);

	internal TableHelperObject(DataModelingTable table, RelationshipDetector detector)
	{
		if (table == null)
		{
			throw new ArgumentNullException("table");
		}
		if (detector == null)
		{
			throw new ArgumentNullException("detector");
		}
		_tableId = table.Id;
		_detector = detector;
		_sandbox = table.Sandbox;
		Dictionary<DataModelingColumn, long> columnCardinalities = DataModelingTable.GetColumnCardinalities();
		DataModelingColumn rowNumberColumn = DataModelingTable.RowNumberColumn;
		if (rowNumberColumn != null)
		{
			if (columnCardinalities.TryGetValue(rowNumberColumn, out var value))
			{
				_cardinality = value;
			}
			else
			{
				_cardinality = -1L;
			}
		}
		_columnHelperLookup = new Dictionary<DataModelingColumn, ColumnHelperObject>();
		foreach (DataModelingColumn column in DataModelingTable.Columns)
		{
			if (!columnCardinalities.TryGetValue(column, out var value2))
			{
				value2 = -1L;
			}
			ColumnHelperObject columnHelperObject = new ColumnHelperObject(this, column.Id, value2);
			if (_cardinality < 0 || columnHelperObject.Cardinality < 0)
			{
				columnHelperObject.IsUnique = false;
			}
			else
			{
				columnHelperObject.IsUnique = Math.Abs(_cardinality - columnHelperObject.Cardinality) <= 1;
			}
			_columnHelperLookup.Add(column, columnHelperObject);
		}
	}

	internal ColumnHelperObject GetColumnHelperObject(DataModelingColumn column)
	{
		ColumnHelperObject value = null;
		if (_columnHelperLookup.TryGetValue(column, out value))
		{
			return value;
		}
		return null;
	}
}
