using System.Collections.Generic;
using System.Data.OleDb;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd.DataModel;

internal class XlTableUtilityTabular : XlTableUtility
{
	protected override void OnBeginChangingColumns(DataModelingTable table, bool needColumnTypeChange)
	{
		if (needColumnTypeChange)
		{
			((DataModelingTableTabular)table).Table.Refresh((RefreshType)2);
		}
	}

	protected override void ReorderColumns(DataModelingTable table, string[] columnNames, Dictionary<string, DataModelingColumn> colMap, out bool reorderedColumns)
	{
		reorderedColumns = false;
	}

	protected override DataModelingColumn CreateColumn(DataModelingTable baseTable, int columnIndex, string name, OleDbType type)
	{
		DataModelingTableTabular dataModelingTableTabular = (DataModelingTableTabular)baseTable;
		Column val = (Column)(object)PushedDataTableImplTabular.CreateColumn(name, type, null);
		((MetadataObjectCollection<Column, Table>)(object)dataModelingTableTabular.Table.Columns).Add(val);
		DataModelingColumn dataModelingColumn = new DataModelingColumnTabular(dataModelingTableTabular, val);
		dataModelingTableTabular.Columns.Add(dataModelingColumn);
		return dataModelingColumn;
	}
}
