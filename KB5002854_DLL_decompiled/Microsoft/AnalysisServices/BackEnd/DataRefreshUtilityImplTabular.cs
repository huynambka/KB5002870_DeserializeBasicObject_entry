using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.AnalysisServices.Tabular;
using Microsoft.AnalysisServices.Tabular.DataRefresh;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataRefreshUtilityImplTabular : IDataRefreshUtilityImpl
{
	private readonly DataModelingSandbox sandbox;

	private readonly DataModelingSandboxTabular sandboxImpl;

	public DataRefreshUtilityImplTabular(DataModelingSandboxTabular sandboxImpl)
	{
		this.sandboxImpl = sandboxImpl;
		sandbox = sandboxImpl.Sandbox;
	}

	internal static void DeleteTableColumns(DataModelingTableTabular table, IEnumerable<DataModelingColumn> columns)
	{
		table.Columns.Remove(columns);
	}

	internal static void UpdateTableColumns(DataModelingTableTabular table, List<DataColumn> newColumns, List<DataRefreshUtility.ChangedTypeColumnInfo> changeTypeColumns, DataTable schema, Dictionary<DataColumn, DataModelingColumn> colMap, out bool reorderedColumns)
	{
		foreach (DataColumn newColumn in newColumns)
		{
			colMap[newColumn] = AddColumnToTable(table, newColumn);
		}
		reorderedColumns = false;
		foreach (DataRefreshUtility.ChangedTypeColumnInfo changeTypeColumn in changeTypeColumns)
		{
			ChangeColumnType(table, (DataModelingColumnTabular)changeTypeColumn.ModelColumn, changeTypeColumn.DbColumn);
		}
	}

	private static DataModelingColumn AddColumnToTable(DataModelingTableTabular table, DataColumn column)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		Table table2 = table.Table;
		DataColumn val = new DataColumn();
		((NamedMetadataObject)val).Name = ObjectComparingUtil.GenerateUniqueName(column.ColumnName, ((IEnumerable<Column>)table2.Columns).Select((Column c) => ((NamedMetadataObject)c).Name), 2);
		val.SourceColumn = column.ColumnName;
		Column val2 = (Column)(object)val;
		DataModelingUtility.SetColumnBindingForExcel(val2, column);
		((MetadataObjectCollection<Column, Table>)(object)table2.Columns).Add(val2);
		DataModelingColumnTabular dataModelingColumnTabular = new DataModelingColumnTabular(table, val2);
		table.Columns.Add(dataModelingColumnTabular);
		table.Sandbox.TransactionImpact.ColumnCreated(table.Name, dataModelingColumnTabular.Name);
		return dataModelingColumnTabular;
	}

	private static void ChangeColumnType(DataModelingTableTabular table, DataModelingColumnTabular modelColumn, DataColumn newDbColumn)
	{
		modelColumn.DataType = StorageUtility.GetModelDataType(newDbColumn.DataType);
		table.Sandbox.TransactionImpact.ColumnModified(table.Name, modelColumn.Name);
	}

	public void RefreshGroup(DataRefreshGroup group)
	{
		//IL_0125: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		if (sandbox.IsForTestConnection)
		{
			throw new TabularNotImplementedException("TestConnection");
		}
		if (!DataModelingSandbox.IsCalledFromExcel)
		{
			throw new TabularNotImplementedException("RefreshGroup(DataRefreshGroup group), !DataModelingSandbox.IsCalledFromExcel");
		}
		OverrideCollection[] array = (OverrideCollection[])(object)new OverrideCollection[1];
		OverrideCollection val = new OverrideCollection();
		val.Scope = (MetadataObject)(object)sandboxImpl.Database.Model;
		array[0] = val;
		OverrideCollection[] array2 = array;
		DataModelingDataSource dataModelingDataSource = null;
		foreach (DataModelingTableTabular table in group.Tables)
		{
			if (dataModelingDataSource == null)
			{
				dataModelingDataSource = sandbox.GetDataSource(table);
				if (sandbox.IsOutOfLineBindingNeeded(dataModelingDataSource.ID))
				{
					ICollection<DataSourceOverride> dataSources = array2[0].DataSources;
					ProviderDataSourceOverride val2 = new ProviderDataSourceOverride();
					_003F val3 = val2;
					DataSource tabularDataSource = (dataModelingDataSource as DataModelingDataSourceTabular).TabularDataSource;
					((ProviderDataSourceOverride)val3).OriginalObject = (ProviderDataSource)(object)((tabularDataSource is ProviderDataSource) ? tabularDataSource : null);
					val2.ConnectionString = ((object)sandbox.GenerateSecureConnectionString(dataModelingDataSource)).ToString();
					dataSources.Add((DataSourceOverride)(object)val2);
				}
			}
			table.Table.Refresh((RefreshType)4, (ICollection<OverrideCollection>)array2);
		}
		if (dataModelingDataSource == null)
		{
			throw new TabularNotSupportedException();
		}
		try
		{
			sandboxImpl.Database.Model.SaveChanges();
		}
		catch (AmoException ex)
		{
			AmoException ex2 = ex;
			sandboxImpl.Database.Model.UndoLocalChanges();
			throw ex2;
		}
	}

	public void RefreshGroup(DataRefreshGroup group, bool refreshAll)
	{
		//IL_020d: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		DataModelingSandboxTabular dataModelingSandboxTabular = (DataModelingSandboxTabular)sandbox.Impl;
		Dictionary<string, ProviderDataSourceOverride> dictionary = new Dictionary<string, ProviderDataSourceOverride>();
		foreach (DataModelingTable table in group.Tables)
		{
			if (sandbox.GetDataSource(table) is DataModelingDataSourceTabular dataModelingDataSourceTabular && sandbox.IsOutOfLineBindingNeeded(dataModelingDataSourceTabular.ID) && !dictionary.ContainsKey(dataModelingDataSourceTabular.ID))
			{
				string iD = dataModelingDataSourceTabular.ID;
				ProviderDataSourceOverride val = new ProviderDataSourceOverride();
				_003F val2 = val;
				DataSource tabularDataSource = dataModelingDataSourceTabular.TabularDataSource;
				((ProviderDataSourceOverride)val2).OriginalObject = (ProviderDataSource)(object)((tabularDataSource is ProviderDataSource) ? tabularDataSource : null);
				val.ConnectionString = ((object)sandbox.GenerateSecureConnectionString(dataModelingDataSourceTabular)).ToString();
				dictionary.Add(iD, val);
			}
		}
		OverrideCollection[] array = (OverrideCollection[])(object)new OverrideCollection[1];
		OverrideCollection val3 = new OverrideCollection();
		val3.Scope = (MetadataObject)(object)dataModelingSandboxTabular.Database.Model;
		array[0] = val3;
		OverrideCollection[] array2 = array;
		foreach (ProviderDataSourceOverride value in dictionary.Values)
		{
			array2[0].DataSources.Add((DataSourceOverride)(object)value);
		}
		if (refreshAll)
		{
			dataModelingSandboxTabular.Database.Model.Refresh((RefreshType)1, (ICollection<OverrideCollection>)array2);
		}
		else
		{
			foreach (DataModelingTable table2 in group.Tables)
			{
				RefreshType val4 = (group.ProcessType.HasValue ? DatabaseModelUtil.ConvertToRefreshType(group.ProcessType.Value) : ((RefreshType)1));
				if (Utils.CanRefreshWithOverrides(val4))
				{
					((NamedMetadataObjectCollection<Table, Model>)(object)dataModelingSandboxTabular.Database.Model.Tables)[table2.Name].Refresh(val4, (ICollection<OverrideCollection>)array2);
				}
				else
				{
					((NamedMetadataObjectCollection<Table, Model>)(object)dataModelingSandboxTabular.Database.Model.Tables)[table2.Name].Refresh(val4);
				}
			}
		}
		try
		{
			dataModelingSandboxTabular.Database.Model.SaveChanges();
		}
		catch (AmoException ex)
		{
			AmoException ex2 = ex;
			dataModelingSandboxTabular.Database.Model.UndoLocalChanges();
			throw ex2;
		}
	}

	public void RefreshGroup(DataRefreshDatabaseGroup group)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		DataModelingSandboxTabular dataModelingSandboxTabular = (DataModelingSandboxTabular)sandbox.Impl;
		dataModelingSandboxTabular.Database.Model.Refresh(DatabaseModelUtil.ConvertToRefreshType(group.ProcessType));
		try
		{
			dataModelingSandboxTabular.Database.Model.SaveChanges();
		}
		catch (AmoException ex)
		{
			AmoException ex2 = ex;
			dataModelingSandboxTabular.Database.Model.UndoLocalChanges();
			throw ex2;
		}
	}

	public void RefreshGroup(DataRefreshPartitionsGroup group)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		RefreshType val = DatabaseModelUtil.ConvertToRefreshType(group.ProcessType);
		DataModelingSandboxTabular dataModelingSandboxTabular = (DataModelingSandboxTabular)sandbox.Impl;
		foreach (DataModelingPartition partition in group.Partitions)
		{
			string name = partition.Table.Name;
			Table val2 = ((NamedMetadataObjectCollection<Table, Model>)(object)dataModelingSandboxTabular.Database.Model.Tables)[name];
			Partition val3 = ((NamedMetadataObjectCollection<Partition, Table>)(object)val2.Partitions)[partition.Name];
			val3.Refresh(val);
		}
		try
		{
			dataModelingSandboxTabular.Database.Model.SaveChanges();
		}
		catch (AmoException ex)
		{
			AmoException ex2 = ex;
			dataModelingSandboxTabular.Database.Model.UndoLocalChanges();
			throw ex2;
		}
	}

	public void ClearDatabase()
	{
		DataModelingSandboxTabular dataModelingSandboxTabular = (DataModelingSandboxTabular)sandbox.Impl;
		dataModelingSandboxTabular.Database.Model.Refresh((RefreshType)2);
		dataModelingSandboxTabular.Database.Model.SaveChanges();
	}

	public void PushDataFromReader(DataModelingTable table, IDbCommand command, Action<int> progressAction)
	{
		PushedDataTabular pushedDataTabular = new PushedDataTabular(((MetadataObjectCollection<Partition, Table>)(object)((DataModelingTableTabular)table).Table.Partitions)[0]);
		pushedDataTabular.SendCommandResult(command, progressAction, (RefreshType)4);
	}
}
