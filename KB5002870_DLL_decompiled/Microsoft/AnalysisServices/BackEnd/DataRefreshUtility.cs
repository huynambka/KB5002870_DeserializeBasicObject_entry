using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using Microsoft.AnalysisServices.BackEnd.DataModel;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataRefreshUtility
{
	public delegate bool CallbackCanRefreshTable(string tableName);

	public class ChangedTypeColumnInfo
	{
		public DataModelingColumn ModelColumn { get; set; }

		public DataColumn DbColumn { get; set; }
	}

	private IDataRefreshUtilityImpl impl;

	private DataModelingSandbox sandbox;

	private CallbackCanRefreshTable canRefreshTableCallback;

	internal DataRefreshUtilityImplAmo AmoImpl
	{
		get
		{
			if (sandbox.IsTabularMetadata)
			{
				throw new TabularNotSupportedException();
			}
			return (DataRefreshUtilityImplAmo)impl;
		}
	}

	public DataRefreshUtility(DataModelingSandbox sandboxInput)
	{
		if (sandboxInput.IsTabularMetadata)
		{
			impl = new DataRefreshUtilityImplTabular((DataModelingSandboxTabular)sandboxInput.Impl);
		}
		else
		{
			impl = new DataRefreshUtilityImplAmo((DataModelingSandboxAmo)sandboxInput.Impl);
		}
		sandbox = sandboxInput;
	}

	public DataRefreshUtility(DataModelingSandbox sandboxInput, CallbackCanRefreshTable canRefreshTableCallbackInput)
		: this(sandboxInput)
	{
		canRefreshTableCallback = canRefreshTableCallbackInput;
	}

	public void RefreshGroup(DataRefreshGroup group)
	{
		if (group.Tables.Count > 0)
		{
			impl.RefreshGroup(group);
			sandbox.ValueCache.Clear();
			sandbox.RequireProcessRecalc();
		}
	}

	public ReadOnlyCollection<DataRefreshGroup> GetDataRefreshGroupForTableCollection(Collection<string> tableIDs, ProcessType processType)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		List<DataRefreshGroup> list = new List<DataRefreshGroup>();
		foreach (string tableID in tableIDs)
		{
			DataModelingTable tableByID = sandbox.Tables.GetTableByID(tableID);
			if ((canRefreshTableCallback == null || canRefreshTableCallback(tableByID.Name)) && (sandbox.IsExternalDataSource(tableID) || sandbox.IsInternalDataSource(tableID)) && !IsTableAlreadyInGroup(list, tableByID))
			{
				DataRefreshGroup dataRefreshGroup = new DataRefreshGroup(processType);
				dataRefreshGroup.AddModelingTable(tableByID);
				list.Add(dataRefreshGroup);
			}
		}
		return new ReadOnlyCollection<DataRefreshGroup>(list);
	}

	public ReadOnlyCollection<DataRefreshDatabaseGroup> GetDataRefreshGroupForDatabaseCollection(ProcessType processType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		List<DataRefreshDatabaseGroup> list = new List<DataRefreshDatabaseGroup>();
		DataRefreshDatabaseGroup item = new DataRefreshDatabaseGroup(sandbox, processType);
		list.Add(item);
		return new ReadOnlyCollection<DataRefreshDatabaseGroup>(list);
	}

	public ReadOnlyCollection<DataRefreshPartitionsGroup> GetDataRefreshGroupForPartitionCollection(string tableID, Collection<string> partitionIDs, ProcessType processType)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		DataModelingTable tableByID = sandbox.Tables.GetTableByID(tableID);
		List<DataRefreshPartitionsGroup> list = new List<DataRefreshPartitionsGroup>();
		DataRefreshPartitionsGroup dataRefreshPartitionsGroup = new DataRefreshPartitionsGroup(processType);
		foreach (string partitionID in partitionIDs)
		{
			dataRefreshPartitionsGroup.AddModelingPartition(tableByID.Partitions.GetPartitionByID(partitionID));
		}
		list.Add(dataRefreshPartitionsGroup);
		return new ReadOnlyCollection<DataRefreshPartitionsGroup>(list);
	}

	public ReadOnlyCollection<DataRefreshGroup> GetDataRefreshGroupForCurrentTable(string tableID)
	{
		List<DataRefreshGroup> list = new List<DataRefreshGroup>();
		DataRefreshGroup dataRefreshGroup = new DataRefreshGroup();
		DataModelingTable tableByID = sandbox.Tables.GetTableByID(tableID);
		dataRefreshGroup.AddModelingTable(tableByID);
		list.Add(dataRefreshGroup);
		return new ReadOnlyCollection<DataRefreshGroup>(list);
	}

	public ReadOnlyCollection<DataRefreshGroup> GetDataRefreshGroupForTables(DataModelingTable[] tables)
	{
		List<DataRefreshGroup> list = new List<DataRefreshGroup>();
		DataRefreshGroup dataRefreshGroup = new DataRefreshGroup();
		foreach (DataModelingTable table in tables)
		{
			dataRefreshGroup.AddModelingTable(table);
		}
		list.Add(dataRefreshGroup);
		return new ReadOnlyCollection<DataRefreshGroup>(list);
	}

	public ReadOnlyCollection<DataRefreshGroup> GetDataRefreshGroupForDataSource(string dataSourceID)
	{
		List<DataRefreshGroup> list = new List<DataRefreshGroup>();
		ReadOnlyCollection<DataModelingTable> tablesAssociatedWithDataSource = sandbox.GetTablesAssociatedWithDataSource(dataSourceID);
		foreach (DataModelingTable item in tablesAssociatedWithDataSource)
		{
			if (IsTableAlreadyInGroup(list, item))
			{
				continue;
			}
			ReadOnlyCollection<DataModelingTable> relatedTables = GetRelatedTables(item, list, dataSourceID);
			DataRefreshGroup dataRefreshGroup = new DataRefreshGroup();
			dataRefreshGroup.AddModelingTable(item);
			foreach (DataModelingTable item2 in relatedTables)
			{
				dataRefreshGroup.AddModelingTable(item2);
			}
			list.Add(dataRefreshGroup);
		}
		return new ReadOnlyCollection<DataRefreshGroup>(list);
	}

	public bool IsOutOfLineBindingNeeded(ReadOnlyCollection<DataRefreshGroup> groups)
	{
		foreach (DataRefreshGroup group in groups)
		{
			if (group.Tables.Count != 0)
			{
				string dataSourceID = sandbox.GetDataSourceID(group.Tables[0].Id);
				if (string.IsNullOrEmpty(dataSourceID))
				{
					return false;
				}
				if (sandbox.IsOutOfLineBindingNeeded(dataSourceID))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ClearDatabase()
	{
		impl.ClearDatabase();
	}

	public ReadOnlyCollection<DataRefreshGroup> GetDataRefreshGroupForAllTables()
	{
		List<DataRefreshGroup> list = new List<DataRefreshGroup>();
		foreach (DataModelingTable table in sandbox.Tables)
		{
			if (canRefreshTableCallback != null)
			{
				if (!canRefreshTableCallback(table.Name))
				{
					continue;
				}
			}
			else if (!sandbox.IsExternalDataSource(table.Id) && !sandbox.IsInternalDataSource(table.Id))
			{
				continue;
			}
			if (IsTableAlreadyInGroup(list, table))
			{
				continue;
			}
			ReadOnlyCollection<DataModelingTable> relatedTables = GetRelatedTables(table, list, string.Empty);
			DataRefreshGroup dataRefreshGroup = new DataRefreshGroup();
			dataRefreshGroup.AddModelingTable(table);
			foreach (DataModelingTable item in relatedTables)
			{
				dataRefreshGroup.AddModelingTable(item);
			}
			list.Add(dataRefreshGroup);
		}
		return new ReadOnlyCollection<DataRefreshGroup>(list);
	}

	public void RefreshGroup(DataRefreshDatabaseGroup group)
	{
		impl.RefreshGroup(group);
		sandbox.ValueCache.Clear();
	}

	public void RefreshGroup(DataRefreshGroup group, bool refreshAll)
	{
		if (group.Tables.Count > 0)
		{
			impl.RefreshGroup(group, refreshAll);
			sandbox.ValueCache.Clear();
			sandbox.RequireProcessRecalc();
		}
	}

	public void RefreshGroup(DataRefreshPartitionsGroup group)
	{
		impl.RefreshGroup(group);
		sandbox.ValueCache.Clear();
	}

	public static void UpdateTableColumns(DataModelingTable table, DataModelingDataSource dataSource, List<DataColumn> newColumns, List<ChangedTypeColumnInfo> changeTypeColumns, List<DataModelingColumn> deleteColumns, DataTable schema, Dictionary<DataColumn, DataModelingColumn> colMap)
	{
		XlTableUtility xlTableUtility = ((!table.Sandbox.IsTabularMetadata) ? ((XlTableUtility)new XlTableUtilityAmo()) : ((XlTableUtility)new XlTableUtilityTabular()));
		bool flag = newColumns.Count != 0 || changeTypeColumns.Count != 0 || deleteColumns.Count != 0;
		if (flag)
		{
			xlTableUtility.BeginChangingColumns(table, changeTypeColumns.Count > 0);
		}
		if (deleteColumns.Count > 0)
		{
			if (table.Sandbox.IsTabularMetadata)
			{
				DataRefreshUtilityImplTabular.DeleteTableColumns((DataModelingTableTabular)table, deleteColumns);
			}
			else
			{
				DataRefreshUtilityImplAmo.DeleteTableColumns((DataModelingTableAmo)table, deleteColumns);
			}
		}
		bool reorderedColumns;
		if (table.Sandbox.IsTabularMetadata)
		{
			DataRefreshUtilityImplTabular.UpdateTableColumns((DataModelingTableTabular)table, newColumns, changeTypeColumns, schema, colMap, out reorderedColumns);
		}
		else
		{
			DataRefreshUtilityImplAmo.UpdateTableColumns((DataModelingTableAmo)table, newColumns, changeTypeColumns, schema, colMap, out reorderedColumns);
		}
		if (dataSource.IsOData)
		{
			int num = 0;
			foreach (DataColumn column in schema.Columns)
			{
				if (colMap.TryGetValue(column, out var value))
				{
					PushedDataTable.SetExcelSourceColumnIndex(value, num++);
				}
			}
		}
		if (flag)
		{
			xlTableUtility.EndChangingColumns(table);
		}
		else if (reorderedColumns)
		{
			xlTableUtility.EndReorderingColumns(table);
		}
	}

	private bool IsTableAlreadyInGroup(List<DataRefreshGroup> groups, DataModelingTable table)
	{
		foreach (DataRefreshGroup group in groups)
		{
			if (group.Contains(table))
			{
				return true;
			}
		}
		return false;
	}

	private ReadOnlyCollection<DataModelingTable> GetRelatedTables(DataModelingTable table, List<DataRefreshGroup> groups, string restrictDataSourceID)
	{
		List<DataModelingTable> list = new List<DataModelingTable>();
		string dataSourceID = sandbox.GetDataSourceID(table.Id);
		foreach (DataModelingTable table2 in sandbox.Tables)
		{
			if (string.CompareOrdinal(table2.Id, table.Id) == 0)
			{
				continue;
			}
			string dataSourceID2 = sandbox.GetDataSourceID(table2.Id);
			if (table2 == null || string.CompareOrdinal(dataSourceID, dataSourceID2) != 0 || string.IsNullOrEmpty(dataSourceID) || IsTableAlreadyInGroup(groups, table2))
			{
				continue;
			}
			if (!string.IsNullOrEmpty(restrictDataSourceID))
			{
				if (string.CompareOrdinal(dataSourceID, restrictDataSourceID) == 0)
				{
					list.Add(table2);
				}
			}
			else
			{
				list.Add(table2);
			}
		}
		return new ReadOnlyCollection<DataModelingTable>(list);
	}

	private static DbCommand GetDataFeedDbCommand(DataModelingTable dataModelingTable, IDataStorage dataStorage)
	{
		DbCommand dbCommand = dataStorage.DataSourceConnection.CreateCommand();
		string sourceTableName = dataModelingTable.SourceTableName;
		Util.DebugVerify(!string.IsNullOrEmpty(sourceTableName));
		dbCommand.CommandText = sourceTableName;
		return dbCommand;
	}

	private void RefreshODataTableWithReader(DataModelingTable table, IDataStorage dataStorage, Action<int> progressAction)
	{
		Util.DebugVerify(table.Sandbox == sandbox);
		using DbCommand command = GetDataFeedDbCommand(table, dataStorage);
		impl.PushDataFromReader(table, command, progressAction);
	}

	public void RefreshODataTablesWithReader(DataRefreshGroup group, Action<string, long> progressAction)
	{
		if (group.Tables.Count == 0)
		{
			return;
		}
		IOfficeDataSource dataSource = group.DataSource;
		foreach (DataModelingTable table in group.Tables)
		{
			DataModelingTable table2 = table;
			IDataStorage dataStorage = dataSource.DataStorage;
			Action<int> progressAction2 = delegate(int rowCount)
			{
				progressAction(table.Name, rowCount);
			};
			RefreshODataTableWithReader(table2, dataStorage, progressAction2);
		}
	}
}
