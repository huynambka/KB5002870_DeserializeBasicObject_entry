using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.Core;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataRefreshUtilityImplAmo : IDataRefreshUtilityImpl
{
	private const string PROCESS_PARTITION_SCRIPT = "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID><CubeID>{7}</CubeID><MeasureGroupID>{8}</MeasureGroupID><PartitionID>{9}</PartitionID></Object><Type>{10}</Type></Process>";

	private const string PROCESS_MEASURE_GROUP_SCRIPT = "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID><CubeID>{7}</CubeID><MeasureGroupID>{8}</MeasureGroupID></Object><Type>{9}</Type></Process>";

	private const string PROCESS_DATABASE_GROUP_SCRIPT = "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID></Object><Type>{7}</Type></Process>";

	private const string PROCESS_DIMENSION_DATA_SCRIPT = "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID><DimensionID>{7}</DimensionID></Object><Type>ProcessData</Type><WriteBackTableCreation>UseExisting</WriteBackTableCreation></Process>";

	private const string PROCESS_DIMENSION_GROUP_SCRIPT = "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID><DimensionID>{7}</DimensionID></Object><Type>{8}</Type></Process>";

	private const string PROCESS_RECALC = "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID></Object><Type>ProcessRecalc</Type></Process>";

	private const string PROCESS_DATABASE_FULL = "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID></Object><Type>ProcessFull</Type></Process>";

	private const string TEST_CONNECTION_SCRIPT = "<TestConnection xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID></Object></TestConnection>";

	private const string PROCESS_BATCH_SCRIPT_PREFIX = "<Batch xmlns=\"{0}\">";

	private const string PARALLEL_PREFIX = "<Parallel>";

	private const string BINDINGS_PREFIX = "<Bindings xmlns:xsi=\"{0}\" xmlns=\"{1}\">";

	private const string BINDINGS_SUFFIX = "</Bindings>";

	private const string PARALLEL_SUFFIX = "</Parallel>";

	private const string PROCESS_BATCH_SCRIPT_SUFFIX = "</Batch>";

	private const int XMLA_ERROR_COLUMN_MISSING = -1055784784;

	private const int XMLA_ERROR_OTHER_ISSUES = -1056571392;

	private readonly DataModelingSandboxAmo sandboxImpl;

	private readonly DataModelingSandbox sandbox;

	public DataRefreshUtilityImplAmo(DataModelingSandboxAmo impl)
	{
		sandboxImpl = impl;
		sandbox = impl.Sandbox;
	}

	public void RefreshGroup(DataRefreshGroup group)
	{
		string processScript = (DataModelingSandbox.IsCalledFromExcel ? GetProcessScriptXl(group, processRecalc: false) : GetProcessScript(group, refreshAll: false));
		ExecuteProcessScript(processScript);
	}

	public void ProcessCapturedLog(SqlSecureString outOfLineBinding)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			((Server)sandbox.AMOServer).CaptureXml = false;
			if (outOfLineBinding != SqlSecureString.Empty)
			{
				((Server)sandbox.AMOServer).CaptureLog.Add(Convert.ToString(outOfLineBinding, CultureInfo.InvariantCulture));
			}
			XmlaResultCollection val = ((Server)sandbox.AMOServer).ExecuteCaptureLog(true, false);
			if (val != null)
			{
				foreach (XmlaResult item in (IEnumerable)val)
				{
					XmlaResult val2 = item;
					foreach (XmlaMessage item2 in (IEnumerable)val2.Messages)
					{
						XmlaMessage val3 = item2;
						XmlaError val4 = (XmlaError)(object)((val3 is XmlaError) ? val3 : null);
						if (val4 != null)
						{
							if (val4.ErrorCode == -1055784784)
							{
								stringBuilder.Append(StorageSR.DataRefresh_ColumnMissing);
								stringBuilder.Append(Environment.NewLine);
								stringBuilder.Append(Environment.NewLine);
								stringBuilder.Append(StorageSR.DataRefresh_MoreDetails);
								stringBuilder.Append(Environment.NewLine);
							}
							else if (val4.ErrorCode == -1056571392)
							{
								stringBuilder.Append(StorageSR.DataRefresh_OtherIssues);
								stringBuilder.Append(Environment.NewLine);
								stringBuilder.Append(Environment.NewLine);
								stringBuilder.Append(StorageSR.DataRefresh_MoreDetails);
								stringBuilder.Append(Environment.NewLine);
							}
						}
						if (val3 is XmlaError)
						{
							flag = true;
						}
						stringBuilder.Append(val3.Description);
						stringBuilder.Append(Environment.NewLine);
					}
				}
			}
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
		finally
		{
			((Server)sandbox.AMOServer).CaptureLog.Clear();
		}
		if (flag)
		{
			try
			{
				((MajorObject)sandbox.AMOServer.Databases.GetByName(sandbox.CatalogName)).Refresh(true);
				sandbox.Refresh(refreshMeasures: false);
			}
			catch (Exception)
			{
			}
			throw new StorageException(Convert.ToString(stringBuilder, CultureInfo.InvariantCulture));
		}
	}

	public void ClearDatabase()
	{
		string databaseProcessScript = GetDatabaseProcessScript((ProcessType)6);
		ExecuteProcessScript(databaseProcessScript);
	}

	public void RefreshGroup(DataRefreshDatabaseGroup group)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		string databaseProcessScript = GetDatabaseProcessScript(group.ProcessType);
		ExecuteProcessScript(databaseProcessScript);
		sandbox.ValueCache.Clear();
	}

	public void RefreshGroup(DataRefreshGroup group, bool refreshAll)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		string empty = string.Empty;
		empty = ((!group.ProcessType.HasValue) ? (DataModelingSandbox.IsCalledFromExcel ? GetProcessScriptXl(group, refreshAll) : GetProcessScript(group, refreshAll)) : (((int?)group.ProcessType != 10) ? GetTableProcessScript(group) : GetDatabaseProcessScript((ProcessType)10)));
		ExecuteProcessScript(empty);
	}

	public void RefreshGroup(DataRefreshPartitionsGroup group)
	{
		if (group.Partitions.Count != 0)
		{
			string partitionProcessScript = GetPartitionProcessScript(group);
			ExecuteProcessScript(partitionProcessScript);
			sandbox.ValueCache.Clear();
		}
	}

	public static string GetTableProcessScript(DataModelingSandboxAmo sandbox, DataRefreshGroup group)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Batch xmlns=\"{0}\">", "http://schemas.microsoft.com/analysisservices/2003/engine"));
		string iD = ((NamedComponent)sandbox.Database).ID;
		_ = ((NamedComponent)sandbox.Cube).ID;
		ProcessType value = group.ProcessType.Value;
		foreach (DataModelingTable table in group.Tables)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID><DimensionID>{7}</DimensionID></Object><Type>{8}</Type></Process>", "http://www.w3.org/2001/XMLSchema", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/analysisservices/2003/engine/2", "http://schemas.microsoft.com/analysisservices/2003/engine/2/2", "http://schemas.microsoft.com/analysisservices/2008/engine/100/100", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200", iD, table.Id, value));
		}
		stringBuilder.Append("</Batch>");
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	public string GetTableProcessScript(DataRefreshGroup group)
	{
		return GetTableProcessScript(sandboxImpl, group);
	}

	public string GetPartitionProcessScript(DataRefreshPartitionsGroup group)
	{
		return GetPartitionProcessScript(sandboxImpl, group);
	}

	public static string GetPartitionProcessScript(DataModelingSandboxAmo impl, DataRefreshPartitionsGroup group)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Invalid comparison between Unknown and I4
		DataModelingSandbox dataModelingSandbox = impl.Sandbox;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Batch xmlns=\"{0}\">", "http://schemas.microsoft.com/analysisservices/2003/engine"));
		string iD = ((NamedComponent)impl.Database).ID;
		string iD2 = ((NamedComponent)impl.Cube).ID;
		ProcessType processType = group.ProcessType;
		string empty = string.Empty;
		SqlSecureString empty2 = SqlSecureString.Empty;
		string text = string.Empty;
		bool addCubeBinding = true;
		List<string> list = new List<string>();
		DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)group.Partitions[0].Table;
		if (!dataModelingSandbox.DisableOutOfLineBinding && dataModelingSandbox.IsOutOfLineBindingNeeded(dataModelingSandbox.GetDataSourceID(dataModelingTableAmo.Id)))
		{
			if (dataModelingTableAmo.Dimension.Source is DataSourceViewBinding)
			{
				list.Add(dataModelingTableAmo.Id);
			}
			else if (dataModelingTableAmo.Dimension.Source is DsvTableBinding)
			{
				Binding source = dataModelingTableAmo.Dimension.Source;
				list.Add(((DsvTableBinding)((source is DsvTableBinding) ? source : null)).TableID);
			}
			else
			{
				_ = dataModelingTableAmo.Dimension.Source;
			}
			empty = dataModelingSandbox.GetDataSourceID(dataModelingTableAmo.Id);
			empty2 = impl.GetOutOfLineBinding(empty, dataModelingTableAmo.Name, withPartition: false);
			stringBuilder.Append(Convert.ToString(empty2, CultureInfo.InvariantCulture));
			stringBuilder.Append(impl.GetDataSourceViewBinding(empty, list));
			if (empty2 != SqlSecureString.Empty)
			{
				text += impl.GetPartitionBinding(dataModelingTableAmo.Id, empty, group.Partitions.Select((DataModelingPartition r) => r.ID), ignoreBindings: true, addCubeBinding);
				addCubeBinding = false;
			}
		}
		foreach (DataModelingPartition partition in group.Partitions)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID><CubeID>{7}</CubeID><MeasureGroupID>{8}</MeasureGroupID><PartitionID>{9}</PartitionID></Object><Type>{10}</Type></Process>", "http://www.w3.org/2001/XMLSchema", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/analysisservices/2003/engine/2", "http://schemas.microsoft.com/analysisservices/2003/engine/2/2", "http://schemas.microsoft.com/analysisservices/2008/engine/100/100", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200", iD, iD2, partition.Table.Id, partition.ID, processType));
		}
		if (!string.IsNullOrEmpty(text))
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Bindings xmlns:xsi=\"{0}\" xmlns=\"{1}\">", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/analysisservices/2003/engine") + Environment.NewLine);
			stringBuilder.Append(text);
			stringBuilder.Append("</Bindings>" + Environment.NewLine);
		}
		if (group.RecalculateAfterProcessClear && (int)processType == 6)
		{
			stringBuilder.Append(GetDatabaseProcessRecalcScript(iD));
		}
		stringBuilder.Append("</Batch>");
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	private string GetProcessScriptXl(DataRefreshGroup group, bool processRecalc)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Batch xmlns=\"{0}\">", "http://schemas.microsoft.com/analysisservices/2003/engine"));
		string iD = ((NamedComponent)sandboxImpl.Database).ID;
		string text = string.Empty;
		string newDatasourceID = string.Empty;
		SqlSecureString empty = SqlSecureString.Empty;
		_ = string.Empty;
		List<string> list = new List<string>();
		bool isForTestConnection = sandbox.IsForTestConnection;
		foreach (DataModelingTableAmo table in group.Tables)
		{
			if (table.Dimension.Source is DataSourceViewBinding)
			{
				list.Add(table.Id);
				continue;
			}
			if (!(table.Dimension.Source is DsvTableBinding))
			{
				if (table.Dimension.Source == null)
				{
					throw new InvalidOperationException("Pasted tables(in Processing mode) cannot be processed");
				}
				throw new InvalidOperationException("Unknown type of table binding");
			}
			Binding source = table.Dimension.Source;
			list.Add(((DsvTableBinding)((source is DsvTableBinding) ? source : null)).TableID);
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (DataModelingTableAmo table2 in group.Tables)
		{
			if (string.IsNullOrEmpty(text))
			{
				text = sandbox.GetDataSourceID(table2.Id);
				empty = sandboxImpl.GetOutOfLineBinding(text, table2.Name, isForTestConnection, withPartition: false, generateNewDataSourceID: false, out newDatasourceID);
				stringBuilder.Append(Convert.ToString(empty, CultureInfo.InvariantCulture));
			}
			if (!isForTestConnection)
			{
				stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID><DimensionID>{7}</DimensionID></Object><Type>ProcessData</Type><WriteBackTableCreation>UseExisting</WriteBackTableCreation></Process>", "http://www.w3.org/2001/XMLSchema", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/analysisservices/2003/engine/2", "http://schemas.microsoft.com/analysisservices/2003/engine/2/2", "http://schemas.microsoft.com/analysisservices/2008/engine/100/100", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200", iD, ((NamedComponent)table2.Dimension).ID));
			}
		}
		if (!isForTestConnection)
		{
			stringBuilder.Append("<Parallel>");
			stringBuilder.Append(stringBuilder2);
			stringBuilder.Append("</Parallel>");
			if (processRecalc)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID></Object><Type>ProcessRecalc</Type></Process>", "http://www.w3.org/2001/XMLSchema", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/analysisservices/2003/engine/2", "http://schemas.microsoft.com/analysisservices/2003/engine/2/2", "http://schemas.microsoft.com/analysisservices/2008/engine/100/100", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200", iD));
			}
		}
		else
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<TestConnection xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID></Object></TestConnection>", "http://www.w3.org/2001/XMLSchema", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/analysisservices/2003/engine/2", "http://schemas.microsoft.com/analysisservices/2003/engine/2/2", "http://schemas.microsoft.com/analysisservices/2008/engine/100/100", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200", iD));
		}
		stringBuilder.Append("</Batch>");
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	public string GetProcessScript(DataRefreshGroup group, bool refreshAll)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Batch xmlns=\"{0}\">", "http://schemas.microsoft.com/analysisservices/2003/engine"));
		string iD = ((NamedComponent)sandboxImpl.Database).ID;
		string text = string.Empty;
		SqlSecureString val = SqlSecureString.Empty;
		string text2 = string.Empty;
		bool addCubeBinding = true;
		List<string> list = new List<string>();
		foreach (DataModelingTableAmo table in group.Tables)
		{
			if (table.Dimension.Source is DataSourceViewBinding)
			{
				list.Add(table.Id);
			}
			else if (table.Dimension.Source is DsvTableBinding)
			{
				Binding source = table.Dimension.Source;
				list.Add(((DsvTableBinding)((source is DsvTableBinding) ? source : null)).TableID);
			}
			else
			{
				_ = table.Dimension.Source;
			}
		}
		foreach (DataModelingTableAmo table2 in group.Tables)
		{
			string dataSourceID = sandbox.GetDataSourceID(table2.Id);
			if (string.CompareOrdinal(dataSourceID, text) != 0)
			{
				text = dataSourceID;
				if (!sandbox.DisableOutOfLineBinding && sandbox.IsOutOfLineBindingNeeded(text))
				{
					val = sandboxImpl.GetOutOfLineBinding(text, table2.Name, withPartition: false);
					stringBuilder.Append(Convert.ToString(val, CultureInfo.InvariantCulture));
					stringBuilder.Append(sandboxImpl.GetDataSourceViewBinding(text, list));
				}
			}
			if (val != SqlSecureString.Empty)
			{
				text2 += sandboxImpl.GetPartitionBinding(table2.Id, text, table2.Partitions.Select((DataModelingPartition r) => r.ID), ignoreBindings: true, addCubeBinding);
				addCubeBinding = false;
			}
			if (!refreshAll)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID><DimensionID>{7}</DimensionID></Object><Type>ProcessData</Type><WriteBackTableCreation>UseExisting</WriteBackTableCreation></Process>", "http://www.w3.org/2001/XMLSchema", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/analysisservices/2003/engine/2", "http://schemas.microsoft.com/analysisservices/2003/engine/2/2", "http://schemas.microsoft.com/analysisservices/2008/engine/100/100", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200", iD, ((NamedComponent)table2.Dimension).ID));
			}
		}
		if (!string.IsNullOrEmpty(text2))
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Bindings xmlns:xsi=\"{0}\" xmlns=\"{1}\">", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/analysisservices/2003/engine") + Environment.NewLine);
			stringBuilder.Append(text2);
			stringBuilder.Append("</Bindings>" + Environment.NewLine);
		}
		if (refreshAll)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID></Object><Type>ProcessFull</Type></Process>", "http://www.w3.org/2001/XMLSchema", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/analysisservices/2003/engine/2", "http://schemas.microsoft.com/analysisservices/2003/engine/2/2", "http://schemas.microsoft.com/analysisservices/2008/engine/100/100", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200", ((NamedComponent)sandboxImpl.Database).ID));
		}
		else
		{
			stringBuilder.Append(GetDatabaseProcessRecalcScript(iD));
		}
		stringBuilder.Append("</Batch>");
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	public static string GetDatabaseProcessScript(string databaseID, ProcessType processType)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Batch xmlns=\"{0}\">", "http://schemas.microsoft.com/analysisservices/2003/engine"));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID></Object><Type>{7}</Type></Process>", "http://www.w3.org/2001/XMLSchema", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/analysisservices/2003/engine/2", "http://schemas.microsoft.com/analysisservices/2003/engine/2/2", "http://schemas.microsoft.com/analysisservices/2008/engine/100/100", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200", databaseID, processType));
		stringBuilder.Append("</Batch>");
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	public string GetDatabaseProcessScript(ProcessType processType)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return GetDatabaseProcessScript(((NamedComponent)sandboxImpl.Database).ID, processType);
	}

	internal static void DeleteTableColumns(DataModelingTableAmo table, IEnumerable<DataModelingColumn> columns)
	{
		DataTable dataTable = table.SandboxImpl.Database.DataSourceViews[0].Schema.Tables[table.Id];
		foreach (DataModelingColumn column in columns)
		{
			dataTable.Columns.Remove(column.DBColumnName);
		}
		table.Columns.Remove(columns);
	}

	internal static void UpdateTableColumns(DataModelingTableAmo table, List<DataColumn> newColumns, List<DataRefreshUtility.ChangedTypeColumnInfo> changeTypeColumns, DataTable schema, Dictionary<DataColumn, DataModelingColumn> colMap, out bool reorderedColumns)
	{
		foreach (DataColumn newColumn in newColumns)
		{
			colMap[newColumn] = AddColumnToTable(table, newColumn);
		}
		reorderedColumns = false;
		ReorderColumns(table, schema, colMap, out reorderedColumns);
		foreach (DataRefreshUtility.ChangedTypeColumnInfo changeTypeColumn in changeTypeColumns)
		{
			ChangeColumnType(table, changeTypeColumn.ModelColumn, changeTypeColumn.DbColumn);
		}
	}

	private static void ReorderColumns(DataModelingTableAmo table, DataTable schema, Dictionary<DataColumn, DataModelingColumn> colMap, out bool reorderedColumns)
	{
		reorderedColumns = false;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (DataModelingColumn column in table.Columns)
		{
			if (column.Name != null)
			{
				hashSet.Add(column.Name);
			}
		}
		int i = 0;
		foreach (DataColumn column2 in schema.Columns)
		{
			if (colMap.TryGetValue(column2, out var value))
			{
				for (; i < ((ModelComponentCollection)table.Dimension.Attributes).Count && !hashSet.Contains(((NamedComponent)table.Dimension.Attributes[i]).Name); i++)
				{
				}
				DimensionAttribute attribute = ((DataModelingColumnAmo)value).Attribute;
				if (table.Dimension.Attributes[i] != attribute)
				{
					table.Dimension.Attributes.Move(attribute, i);
					reorderedColumns = true;
				}
				i++;
			}
		}
	}

	private static void ChangeColumnType(DataModelingTableAmo table, DataModelingColumn modelColumn, DataColumn newDbColumn)
	{
		DataTable dataTable = table.SandboxImpl.Database.DataSourceViews[0].Schema.Tables[table.Id];
		DataColumn dataColumn = dataTable.Columns[modelColumn.DBColumnName];
		dataColumn.MaxLength = -1;
		dataColumn.DataType = newDbColumn.DataType;
		dataColumn.MaxLength = newDbColumn.MaxLength;
		modelColumn.DataType = StorageUtility.GetModelDataType(newDbColumn.DataType);
		table.Sandbox.TransactionImpact.ColumnModified(table.Name, modelColumn.Name);
	}

	private static void AddDataTableColumn(DataTable dataTable, DataColumn srcColumn)
	{
		DataColumn column = new DataColumn(srcColumn.ColumnName, srcColumn.DataType);
		DataWarehouseUtilities.SetProperty(column, DataWarehouseUtilities.ExtendedProperty.DbColumnName, srcColumn.ColumnName);
		if (!dataTable.Columns.Contains(srcColumn.ColumnName))
		{
			dataTable.Columns.Add(column);
		}
	}

	private static DataModelingColumn AddColumnToTable(DataModelingTableAmo table, DataColumn column)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		Dimension dimension = table.Dimension;
		AttributeRelationshipCollection attributeRelationships = dimension.KeyAttribute.AttributeRelationships;
		DataTable dataTable = table.SandboxImpl.Database.DataSourceViews[0].Schema.Tables[table.Id];
		AddDataTableColumn(dataTable, column);
		string newAttributeName = DataModelingCube.GetNewAttributeName(dimension.Attributes, column.ColumnName);
		string newAttributeID = DataModelingCube.GetNewAttributeID(dimension.Attributes, newAttributeName);
		ColumnBinding val = new ColumnBinding();
		val.TableID = table.Id;
		val.ColumnID = column.ColumnName;
		ColumnBinding columnBinding = val;
		DataItem val2 = DataModelingUtility.CreateBindingForExcel(column, columnBinding);
		DimensionAttribute val3 = new DimensionAttribute(newAttributeName, newAttributeID);
		val3.OrderBy = (OrderBy)0;
		DimensionAttribute val4 = val3;
		val4.KeyColumns.Clear();
		val4.KeyColumns.Add(val2);
		dimension.Attributes.Add(val4);
		AttributeRelationship val5 = new AttributeRelationship(((NamedComponent)val4).ID);
		val5.Name = attributeRelationships.GetNewName(((NamedComponent)val4).Name);
		val5.OverrideBehavior = (OverrideBehavior)0;
		attributeRelationships.Add(val5);
		DataModelingColumn dataModelingColumn = DataModelingColumnCollectionAmo.CreateColumn(val4, table);
		table.Columns.Add(dataModelingColumn);
		table.Sandbox.TransactionImpact.ColumnCreated(table.Name, dataModelingColumn.Name);
		return dataModelingColumn;
	}

	private void GetColumnNamesAndTypes(DataModelingTable table, out string[] columnNames, out OleDbType[] columnTypes)
	{
		DataTable schemaTable = sandboxImpl.GetSchemaTable(table);
		columnNames = new string[schemaTable.Columns.Count];
		columnTypes = new OleDbType[schemaTable.Columns.Count];
		for (int i = 0; i < schemaTable.Columns.Count; i++)
		{
			columnNames[i] = schemaTable.Columns[i].ColumnName;
			columnTypes[i] = OleDbTypeConverter.GetRestrictedOleDbType(schemaTable.Columns[i].DataType);
		}
	}

	public void PushDataFromReader(DataModelingTable table, IDbCommand command, Action<int> progressAction)
	{
		GetColumnNamesAndTypes(table, out var columnNames, out var _);
		PushedDataTable pushedDataTable = new PushedDataTable(sandbox);
		using PushedDataSource pushedDataSource = new PushedDataSource(sandbox, command, columnNames, progressAction);
		PushedDataInfo pushedDataInfo = new PushedDataInfo(PushedDataInfo.PasteType.PasteReplace);
		pushedDataTable.PushData(table, pushedDataSource, pushedDataInfo, null);
	}

	private void ExecuteProcessScript(string processScript)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			XmlaResultCollection val = null;
			val = ((Server)sandbox.AMOServer).Execute(processScript);
			if (val != null)
			{
				foreach (XmlaResult item in (IEnumerable)val)
				{
					XmlaResult val2 = item;
					foreach (XmlaMessage item2 in (IEnumerable)val2.Messages)
					{
						XmlaMessage val3 = item2;
						XmlaError val4 = (XmlaError)(object)((val3 is XmlaError) ? val3 : null);
						if (val4 != null)
						{
							if (val4.ErrorCode == -1055784784)
							{
								stringBuilder.Append(StorageSR.DataRefresh_ColumnMissing);
								stringBuilder.Append(Environment.NewLine);
								stringBuilder.Append(Environment.NewLine);
								stringBuilder.Append(StorageSR.DataRefresh_MoreDetails);
								stringBuilder.Append(Environment.NewLine);
							}
							else if (val4.ErrorCode == -1056571392)
							{
								stringBuilder.Append(StorageSR.DataRefresh_OtherIssues);
								stringBuilder.Append(Environment.NewLine);
								stringBuilder.Append(Environment.NewLine);
								stringBuilder.Append(StorageSR.DataRefresh_MoreDetails);
								stringBuilder.Append(Environment.NewLine);
							}
						}
						if (val3 is XmlaError)
						{
							flag = true;
						}
						stringBuilder.Append(val3.Description);
						stringBuilder.Append(Environment.NewLine);
					}
				}
			}
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
		if (flag)
		{
			throw new StorageException(Convert.ToString(stringBuilder, CultureInfo.InvariantCulture));
		}
	}

	private static string GetDatabaseProcessRecalcScript(string databaseID)
	{
		return string.Format(CultureInfo.InvariantCulture, "<Process xmlns:xsd=\"{0}\" xmlns:xsi=\"{1}\" xmlns:ddl2=\"{2}\" xmlns:ddl2_2=\"{3}\" xmlns:ddl100_100=\"{4}\" xmlns:ddl200_200=\"{5}\"><Object><DatabaseID>{6}</DatabaseID></Object><Type>ProcessRecalc</Type></Process>", "http://www.w3.org/2001/XMLSchema", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/analysisservices/2003/engine/2", "http://schemas.microsoft.com/analysisservices/2003/engine/2/2", "http://schemas.microsoft.com/analysisservices/2008/engine/100/100", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200", databaseID);
	}
}
