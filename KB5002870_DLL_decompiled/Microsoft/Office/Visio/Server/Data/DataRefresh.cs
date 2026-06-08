using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.GraphicsServer;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Data;

internal sealed class DataRefresh
{
	private const string SortDelimeter = ",";

	private const int maxNameLen = 255;

	private DataProviderManager dataManager;

	private Microsoft.Office.Visio.Server.Model.Page page;

	private DataBindingStates bindingStates;

	private bool overwriteUserChanges;

	internal DataProviderManager DataProviderManager
	{
		get
		{
			return dataManager;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			dataManager = value;
		}
	}

	internal DataBindingStates State => bindingStates;

	internal DataRefresh(DataProviderManager dataManager, Microsoft.Office.Visio.Server.Model.Page page)
	{
		this.dataManager = dataManager;
		this.page = page;
		Init();
	}

	private void Init()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between I4 and Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(263578u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataRefresh.Init");
		if (dataManager == null)
		{
			throw new InvalidOperationException();
		}
		RecordSqmData();
		foreach (DataProvider value in dataManager.DataProviders.Values)
		{
			foreach (Query value2 in value.Queries.Values)
			{
				if (!value2.IsRowOrder)
				{
					value2.SortCriteria = BuildSortCriteria(value2);
				}
				if (2 == (bindingStates & 2))
				{
					continue;
				}
				foreach (Column value3 in value2.Columns.Values)
				{
					if (ColumnState.Changed == value3.State)
					{
						bindingStates = (DataBindingStates)(bindingStates | 2);
						ULS.SendTraceTag(263579u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Conflict detected: DataBindingStates.ColumnTypeChanged. (column : {0})", new object[1] { value3.DisplayName }));
						break;
					}
				}
			}
		}
	}

	internal void UpdatePage()
	{
		ULS.SendTraceTag(263580u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataRefresh.UpdatePage");
		if (IsBindingStateValid())
		{
			foreach (DataProvider value in dataManager.DataProviders.Values)
			{
				foreach (Query value2 in value.Queries.Values)
				{
					UpdateFromQuery(value, value2);
				}
			}
			return;
		}
		ULS.SendTraceTag(263581u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "skip updating shape info since data binding state is invalid. Most likely the primary key was deleted.");
	}

	private void UpdateFromQuery(DataProvider provider, Query query)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		DataView data = provider.GetData(query.QueryId);
		if (!query.IsRowOrder)
		{
			try
			{
				ULS.SendTraceTag(4577481u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "DataRefresh:UpdateFromQuery: query sort criteria: {0}", query.SortCriteria);
				data.Sort = query.SortCriteria;
			}
			catch (IndexOutOfRangeException ex)
			{
				bindingStates = (DataBindingStates)(bindingStates | 0x10);
				ULSEvent.eventVsrvPrimaryKeyColumnDeleted.Send(ex.Message);
				return;
			}
		}
		Dictionary<string, Microsoft.Office.Visio.Server.Model.DataColumn> dictionary = new Dictionary<string, Microsoft.Office.Visio.Server.Model.DataColumn>();
		foreach (System.Data.DataColumn column in data.Table.Columns)
		{
			Microsoft.Office.Visio.Server.Model.DataColumn dataColumn2 = new Microsoft.Office.Visio.Server.Model.DataColumn(column.ColumnName);
			LoadColumn(column, dataColumn2);
			dictionary.Add(dataColumn2.NameID, dataColumn2);
		}
		if (!page.OwnerDocument.DataRecordsets.IdTable.TryGetItem(query.QueryId, out var item))
		{
			ULS.SendTraceTag(263582u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "DataRefresh:Update Page: Failed to get DataRecordset");
			return;
		}
		overwriteUserChanges = item.OverwriteUserChanges;
		UpdateRows(data, item, dictionary);
	}

	private void UpdateRows(DataView dataView, DataRecordset dataRecordset, Dictionary<string, Microsoft.Office.Visio.Server.Model.DataColumn> newModelDataColumns)
	{
		Dictionary<long, DataBindings>.Enumerator enumerator = dataRecordset.GetPageToDataBindingsMap().GetEnumerator();
		checked
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.Key.Equals(page.ID))
				{
					continue;
				}
				DataBindings value = enumerator.Current.Value;
				Dictionary<long, SortedSet<long>>.Enumerator enumerator2 = value.GetRowIDToShapesMap().GetEnumerator();
				while (enumerator2.MoveNext())
				{
					long key = enumerator2.Current.Key;
					SortedSet<long> value2 = enumerator2.Current.Value;
					DataRowView dataRow;
					if (dataRecordset.RefreshKeyType == RefreshKeyTypes.PrimaryKey)
					{
						int num = 0;
						string[] array = new string[dataRecordset.PrimaryKeyData.Count];
						foreach (PrimaryKeyEntry primaryKeyDatum in dataRecordset.PrimaryKeyData)
						{
							if (!dataRecordset.DataColumns.TryGetValue(primaryKeyDatum.ColumnNameID, out var value3))
							{
								ULS.SendTraceTag(2479745u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "DataRefresh:UpdateRows: Missing primary key column. {0}", primaryKeyDatum.ColumnNameID);
								return;
							}
							if (!primaryKeyDatum.TryGetColumnValueForRow(key, out var columnValue))
							{
								ULS.SendTraceTag(263583u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "DataRefresh:UpdateRows: Missing primary key values. Cannot refresh row.");
								return;
							}
							if (value3.Unit.UnitCode == UnitCode.Date)
							{
								if (!double.TryParse(columnValue, out var _))
								{
									try
									{
										DateTime dateTime = XmlConvert.ToDateTime(columnValue, XmlDateTimeSerializationMode.Utc);
										array[num++] = dateTime.ToOADate().ToString();
									}
									catch (FormatException ex)
									{
										ULS.SendTraceTag(2479746u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "DataRefresh:UpdateRows: Cannot convert the UTC datetime primary key value into the DateTime. {0}", ex.ToString());
										return;
									}
								}
								else
								{
									array[num++] = columnValue;
								}
							}
							else if (value3.DataType == DataItemType.Bool)
							{
								Result<bool> result2 = TBoolean.ValueFromString(columnValue, EntryContext.Empty);
								if (result2.ErrorCode != ErrorCode.NoError)
								{
									ULS.SendTraceTag(2479747u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "DataRefresh:UpdateRows: Cannot convert the Boolean primary key value into the Boolean type.");
									return;
								}
								array[num++] = result2.Value.ToString();
							}
							else
							{
								ULS.SendTraceTag(4577482u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "DataRefresh:UpdateRows: Added to primaryKeyValues. {0}", columnValue);
								array[num++] = columnValue;
							}
						}
						dataRow = GetDataRow(dataView, array);
					}
					else
					{
						dataRow = GetDataRow(dataView, (int)key);
					}
					UpdateShapes(dataRow, value2, dataRecordset.DataColumns, newModelDataColumns);
				}
			}
		}
	}

	private void UpdateShapes(DataRowView dataRowView, SortedSet<long> sheetIds, Dictionary<string, Microsoft.Office.Visio.Server.Model.DataColumn> oldDataColumns, Dictionary<string, Microsoft.Office.Visio.Server.Model.DataColumn> newDataColumns)
	{
		if (dataRowView == null)
		{
			return;
		}
		foreach (long sheetId in sheetIds)
		{
			UpdateShape(dataRowView, sheetId, oldDataColumns, newDataColumns);
		}
	}

	private void UpdateShape(DataRowView dataRowView, long sheetId, Dictionary<string, Microsoft.Office.Visio.Server.Model.DataColumn> oldDataColumns, Dictionary<string, Microsoft.Office.Visio.Server.Model.DataColumn> newDataColumns)
	{
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		if (!page.Shapes.IdTable.TryGetItem(sheetId, out var item))
		{
			ULS.SendTraceTag(263584u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "DataRefresh:UpdateShape: Linked shape not found in model.");
			return;
		}
		int count = item.Data.Count;
		NameValueCollection nameValueCollection = new NameValueCollection();
		checked
		{
			for (int i = 0; i < count; i++)
			{
				if (item.Data[i] != null)
				{
					nameValueCollection.Add(item.Data[i].Label, i.ToString(CultureInfo.InvariantCulture));
				}
			}
			foreach (Microsoft.Office.Visio.Server.Model.DataColumn value3 in oldDataColumns.Values)
			{
				if (!value3.MappedToDataRow)
				{
					continue;
				}
				if (newDataColumns.TryGetValue(value3.NameID, out var value))
				{
					object obj = string.Empty;
					if (!dataRowView.Row.IsNull(value.NameID))
					{
						obj = dataRowView[value.NameID];
						if (obj.GetType() == typeof(Guid))
						{
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.Append("{");
							stringBuilder.Append(obj.ToString());
							stringBuilder.Append("}");
							obj = stringBuilder.ToString();
						}
					}
					value.Unit = value3.Unit;
					if (value.Unit.IsUnitType() && value.DataType == DataItemType.Number)
					{
						double value2 = UnitUtility.ConvertToInternalUnits((double)obj, value.Unit);
						obj = Numeric.Create(value2, value.Unit);
					}
					string[] values = nameValueCollection.GetValues(value3.Label);
					if (values != null)
					{
						for (int j = 0; j < values.Length; j++)
						{
							if (int.TryParse(values[j], out var result))
							{
								DataItem dataItem = item.Data[result];
								UpdateShapeDataRow(dataItem, obj);
							}
						}
					}
					else
					{
						DataItem dataItem = (DataItem)item.Data.GetValue(value3.RowName);
						UpdateShapeDataRow(dataItem, obj);
					}
				}
				else
				{
					bindingStates = (DataBindingStates)(bindingStates | 1);
					ULS.SendTraceTag(263587u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Conflict detected: DataBindingStates.ColumnDeleted. (column : {0})", new object[1] { value3.NameID }));
				}
			}
		}
	}

	private void UpdateShapeDataRow(DataItem dataItem, object newValue)
	{
		if (dataItem != null && (overwriteUserChanges || dataItem.DataLinked))
		{
			dataItem.Value = newValue;
			if (overwriteUserChanges)
			{
				dataItem.DataLinked = true;
			}
		}
	}

	private DataRowView GetDataRow(DataView dataView, int rowId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		DataRowView result = null;
		if (rowId > dataView.Count || rowId <= 0)
		{
			bindingStates = (DataBindingStates)(bindingStates | 4);
			ULS.SendTraceTag(263586u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Conflict detected: DataBindingStates.RowDeleted (Row ID : {0})", new object[1] { rowId }));
		}
		else
		{
			result = dataView[checked(rowId - 1)];
		}
		return result;
	}

	private DataRowView GetDataRow(DataView dataView, string[] primaryKeyValues)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		DataRowView result = null;
		DataRowView[] array;
		try
		{
			array = dataView.FindRows(primaryKeyValues);
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(4577483u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "GetDataRow: FindRows failed. {0}", ex.ToString());
			throw;
		}
		if (array.Length == 0)
		{
			bindingStates = (DataBindingStates)(bindingStates | 4);
			ULS.SendTraceTag(1611722u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Conflict detected: DataBindingStates.RowDeleted");
		}
		else if (array.Length > 1)
		{
			bindingStates = (DataBindingStates)(bindingStates | 8);
			ULS.SendTraceTag(263616u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Conflict detected: DataBindingStates.RowDuplicated");
		}
		else
		{
			result = array[0];
		}
		return result;
	}

	private static void LoadColumn(System.Data.DataColumn column, Microsoft.Office.Visio.Server.Model.DataColumn modelDataColumn)
	{
		modelDataColumn.OriginalLabel = column.ColumnName;
		modelDataColumn.Label = column.ColumnName;
		modelDataColumn.RowName = string.Empty;
		if (Column.TryConvert(column.DataType, out var visioDataType))
		{
			modelDataColumn.DataType = (DataItemType)visioDataType;
		}
		else
		{
			modelDataColumn.DataType = DataItemType.String;
		}
	}

	internal bool IsBindingStateValid()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between I4 and Unknown
		return 16 != (bindingStates & 0x10);
	}

	private static string BuildSortCriteria(Query query)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Column value in query.Columns.Values)
		{
			if (value.IsPrimaryKey)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "[{0}]", new object[1] { value.Name }));
			}
		}
		return stringBuilder.ToString();
	}

	private void RecordSqmData()
	{
		if (dataManager == null)
		{
			throw new InvalidOperationException();
		}
		checked
		{
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_DATACONNECTED, (uint)((dataManager.DataProviders.Count > 0) ? 100 : 0));
			if (dataManager.DataProviders.Count <= 0)
			{
				return;
			}
			uint num = 0u;
			uint num2 = 0u;
			uint num3 = 0u;
			bool[] hasDataSource = new bool[5];
			uint columnDataTypes = 0u;
			foreach (DataProvider value in dataManager.DataProviders.Values)
			{
				foreach (Query value2 in value.Queries.Values)
				{
					DataView data = value.GetData(value2.QueryId);
					num += (uint)value.Queries.Count;
					num2 += (uint)data.Table.Columns.Count;
					num3 += (uint)data.Table.Rows.Count;
					DataBinding.SqmDataSources(value, ref hasDataSource);
					DataBinding.SqmColumnDataTypes(data.Table, ref columnDataTypes);
				}
			}
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_DATARECORDSETS, num);
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_DATACOLUMNS, num2);
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_DATAROWS, num3);
			DataBinding.SqmDataReport(hasDataSource, columnDataTypes);
		}
	}
}
