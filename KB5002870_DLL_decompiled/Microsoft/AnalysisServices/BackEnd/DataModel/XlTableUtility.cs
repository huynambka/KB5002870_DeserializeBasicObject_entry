using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd.DataModel;

public abstract class XlTableUtility
{
	private class DataModelingColumnRename
	{
		public DataModelingColumn Column;

		public string Name;
	}

	private static string[] CreateUniqueColumnNames(string[] columnNames, string[] nonchangeableColumnNames)
	{
		List<string> list = new List<string>(nonchangeableColumnNames);
		foreach (string initialName in columnNames)
		{
			string item = ObjectComparingUtil.GenerateUniqueName(initialName, list, 2, typeof(DimensionAttribute));
			list.Add(item);
		}
		return list.GetRange(nonchangeableColumnNames.Length, list.Count - nonchangeableColumnNames.Length).ToArray();
	}

	private static void GrokTableColumnChange(DataModelingTable table, string[] columnNames, OleDbType[] columnTypes, out Dictionary<string, DataModelingColumn> colMap, out List<DataModelingColumnInfo> newColumns, out List<DataModelingColumnInfo> changeTypeColumns, out List<DataModelingColumn> deleteColumns, out List<DataModelingColumnRename> renameColumns)
	{
		colMap = new Dictionary<string, DataModelingColumn>(ObjectComparingUtil.NameComparer);
		newColumns = new List<DataModelingColumnInfo>();
		changeTypeColumns = new List<DataModelingColumnInfo>();
		deleteColumns = new List<DataModelingColumn>();
		renameColumns = new List<DataModelingColumnRename>();
		for (int i = 0; i < columnNames.Length; i++)
		{
			string text = columnNames[i];
			OleDbType oleDbType = columnTypes[i];
			DataModelingColumn dataModelingColumn = table.Columns[text];
			if (dataModelingColumn == null)
			{
				newColumns.Add(new DataModelingColumnInfo
				{
					Name = text,
					DataType = oleDbType
				});
			}
			else
			{
				if (dataModelingColumn.IsSpecialColumn)
				{
					throw new Exception();
				}
				if (dataModelingColumn.DataType != oleDbType)
				{
					changeTypeColumns.Add(new DataModelingColumnInfo
					{
						Name = text,
						DataType = oleDbType
					});
				}
			}
			if (dataModelingColumn != null)
			{
				colMap[text] = dataModelingColumn;
			}
		}
		foreach (DataModelingColumn column in table.Columns)
		{
			if (!column.IsSpecialColumn && !columnNames.Contains(column.Name, ObjectComparingUtil.NameComparer))
			{
				DataModelingColumnInfo dataModelingColumnInfo = newColumns.Find((DataModelingColumnInfo col) => col.DataType == column.DataType);
				if (dataModelingColumnInfo == null)
				{
					deleteColumns.Add(column);
					continue;
				}
				renameColumns.Add(new DataModelingColumnRename
				{
					Column = column,
					Name = dataModelingColumnInfo.Name
				});
				colMap[dataModelingColumnInfo.Name] = column;
				newColumns.Remove(dataModelingColumnInfo);
			}
		}
	}

	private string[] GetNewColumnNames(DataModelingTable table, string[] startColumnNames)
	{
		List<string> list = new List<string>();
		foreach (DataModelingColumn column in table.Columns)
		{
			if (column.IsSpecialColumn)
			{
				list.Add(column.Name);
			}
		}
		return CreateUniqueColumnNames(startColumnNames, list.ToArray());
	}

	protected abstract void OnBeginChangingColumns(DataModelingTable table, bool needColumnTypeChange);

	protected abstract DataModelingColumn CreateColumn(DataModelingTable table, int columnIndex, string name, OleDbType type);

	protected abstract void ReorderColumns(DataModelingTable table, string[] columnNames, Dictionary<string, DataModelingColumn> colMap, out bool reorderedColumns);

	internal void BeginChangingColumns(DataModelingTable table, bool needColumnTypeChange)
	{
		table.Hierarchies.SuspendUpdate();
		table.Sandbox.Measures.SuspendUpdate();
		OnBeginChangingColumns(table, needColumnTypeChange);
	}

	internal void EndChangingColumns(DataModelingTable table)
	{
		RemoveInvalidImplicitMeasures(table);
		table.Sandbox.RequireProcessRecalc();
		if (table.IsExternalDataSource)
		{
			table.Sandbox.ScheduleDatabaseUpdate();
		}
		else
		{
			table.ScheduleUpdate();
		}
		table.Sandbox.Measures.ResumeUpdate(SandboxUpdateOptions.DeferredUpdate);
		table.Hierarchies.ResumeUpdate(SandboxUpdateOptions.DeferredUpdate);
		table.Sandbox.Refresh();
	}

	internal void EndReorderingColumns(DataModelingTable table)
	{
		table.ScheduleUpdate();
		table.Sandbox.Refresh();
	}

	private static bool IsTypeValidForNumericAggegation(OleDbType type)
	{
		switch (type)
		{
		case OleDbType.SmallInt:
		case OleDbType.Integer:
		case OleDbType.Single:
		case OleDbType.Double:
		case OleDbType.Currency:
		case OleDbType.Decimal:
		case OleDbType.TinyInt:
		case OleDbType.UnsignedTinyInt:
		case OleDbType.UnsignedSmallInt:
		case OleDbType.UnsignedInt:
		case OleDbType.BigInt:
		case OleDbType.UnsignedBigInt:
		case OleDbType.Numeric:
		case OleDbType.VarNumeric:
			return true;
		default:
			return false;
		}
	}

	private static bool IsImplicitMeasureValid(DataModelingImplicitMeasure implicitMeasure, DataModelingSandbox sandbox)
	{
		if (!implicitMeasure.AggregatedColumn.IsValid(sandbox))
		{
			return false;
		}
		switch (implicitMeasure.Aggregation)
		{
		case DAXAggregation.Sum:
		case DAXAggregation.Average:
		case DAXAggregation.Max:
		case DAXAggregation.Min:
		case DAXAggregation.StdDev:
		case DAXAggregation.StdDevp:
		case DAXAggregation.Var:
		case DAXAggregation.Varp:
		{
			DataModelingColumn dataModelingColumn = implicitMeasure.AggregatedColumn.Resolve(sandbox);
			if (dataModelingColumn != null)
			{
				return IsTypeValidForNumericAggegation(dataModelingColumn.DataType);
			}
			break;
		}
		}
		return true;
	}

	private static void RemoveInvalidImplicitMeasures(DataModelingTable table)
	{
		List<DataModelingImplicitMeasure> list = new FilteredView<DataModelingImplicitMeasure, DataModelingMeasure>(table.Sandbox.Measures, (DataModelingImplicitMeasure implicitMeasure) => ObjectComparingUtil.NamesEqual(implicitMeasure.Table, table.Name) && !IsImplicitMeasureValid(implicitMeasure, table.Sandbox)).ToList();
		if (!list.Any())
		{
			return;
		}
		table.Sandbox.Measures.SuspendUpdate();
		foreach (DataModelingImplicitMeasure item in list)
		{
			table.Sandbox.Measures.Remove(item);
		}
		table.Sandbox.DeferredUpdates.RegisterMdxScript();
		table.Sandbox.Measures.ResumeUpdate(SandboxUpdateOptions.DeferredUpdate);
	}

	public static void UpdateTableColumns(DataModelingTable table, string[] startColumnNames, OleDbType[] columnTypes)
	{
		XlTableUtility xlTableUtility = ((!table.Sandbox.IsTabularMetadata) ? ((XlTableUtility)new XlTableUtilityAmo()) : ((XlTableUtility)new XlTableUtilityTabular()));
		xlTableUtility.UpdateTableColumnsImpl(table, startColumnNames, columnTypes);
	}

	private void UpdateTableColumnsImpl(DataModelingTable table, string[] startColumnNames, OleDbType[] columnTypes)
	{
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected O, but got Unknown
		DataModelingSandbox sandbox = table.Sandbox;
		string[] newColumnNames = GetNewColumnNames(table, startColumnNames);
		GrokTableColumnChange(table, newColumnNames, columnTypes, out var colMap, out var newColumns, out var changeTypeColumns, out var deleteColumns, out var renameColumns);
		bool flag = newColumns.Count != 0 || changeTypeColumns.Count != 0 || deleteColumns.Count != 0;
		if (flag)
		{
			BeginChangingColumns(table, changeTypeColumns.Count > 0);
		}
		foreach (DataModelingColumnInfo item in changeTypeColumns)
		{
			DataModelingColumn dataModelingColumn = table.Columns[item.Name];
			dataModelingColumn.DataType = item.DataType;
			sandbox.TransactionImpact.ColumnModified(table.Name, dataModelingColumn.Name);
		}
		foreach (DataModelingColumnInfo item2 in newColumns)
		{
			DataModelingColumn dataModelingColumn2 = CreateColumn(table, table.Columns.Count, item2.Name, item2.DataType);
			colMap[item2.Name] = dataModelingColumn2;
			sandbox.TransactionImpact.ColumnCreated(table.Name, dataModelingColumn2.Name);
		}
		if (deleteColumns.Count > 0)
		{
			foreach (DataModelingColumn item3 in deleteColumns)
			{
				sandbox.TransactionImpact.ColumnDeleted(table.Name, item3.Name);
			}
			table.Columns.Remove(deleteColumns);
		}
		bool reorderedColumns = false;
		if (!table.HasColumnsReorderedInPPAnnotation)
		{
			ReorderColumns(table, newColumnNames, colMap, out reorderedColumns);
		}
		if (flag || reorderedColumns)
		{
			for (int i = 0; i < newColumnNames.Length; i++)
			{
				DataModelingColumn column = colMap[newColumnNames[i]];
				PushedDataTable.SetExcelSourceColumnIndex(column, i);
			}
		}
		if (flag)
		{
			EndChangingColumns(table);
		}
		else if (reorderedColumns)
		{
			EndReorderingColumns(table);
		}
		if (renameColumns.Count <= 0)
		{
			return;
		}
		foreach (DataModelingColumnRename item4 in renameColumns)
		{
			string name = item4.Column.Name;
			item4.Column.Name = item4.Name;
			if (sandbox.Relationships.HasRelationshipInvolving(item4.Column))
			{
				sandbox.RegisterImpactUpdate(new ObjectPath(new string[1] { "Relationships" }));
			}
			sandbox.TransactionImpact.ColumnRenamed(table.Name, name, item4.Name);
		}
	}
}
