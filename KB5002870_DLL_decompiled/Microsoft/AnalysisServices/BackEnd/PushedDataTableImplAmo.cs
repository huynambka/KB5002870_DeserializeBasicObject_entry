using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class PushedDataTableImplAmo : PushedDataTableImpl
{
	private static class XmlaWriter
	{
		internal static void WriteXml(XmlWriter xmlWriter, Dimension dimension, string sessionId, string rows, bool last)
		{
			xmlWriter.WriteStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
			xmlWriter.WriteStartElement("Header");
			xmlWriter.WriteStartElement("Session", "urn:schemas-microsoft-com:xml-analysis");
			xmlWriter.WriteAttributeString("SessionId", sessionId);
			xmlWriter.WriteAttributeString("mustUnderstand", "1");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Body");
			xmlWriter.WriteStartElement("Execute", "urn:schemas-microsoft-com:xml-analysis");
			WriteProcessCommand(xmlWriter, dimension);
			xmlWriter.WriteElementString("Properties", null);
			WriteParameters(xmlWriter, dimension, rows, last);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}

		private static void WriteParameters(XmlWriter xmlWriter, Dimension dimension, string rows, bool last)
		{
			xmlWriter.WriteStartElement("Parameters");
			xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
			xmlWriter.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
			xmlWriter.WriteStartElement("Parameter");
			xmlWriter.WriteElementString("Name", "InputRowset");
			xmlWriter.WriteStartElement("Value");
			xmlWriter.WriteAttributeString("xmlns", "urn:schemas-microsoft-com:xml-analysis:rowset");
			xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
			xmlWriter.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
			xmlWriter.WriteStartElement("xsd", "schema", null);
			xmlWriter.WriteAttributeString("targetNamespace", "urn:schemas-microsoft-com:xml-analysis:rowset");
			xmlWriter.WriteAttributeString("xmlns", "sql", null, "urn:schemas-microsoft-com:xml-sql");
			xmlWriter.WriteAttributeString("elementFormDefault", "qualified");
			xmlWriter.WriteStartElement("xsd", "element", null);
			xmlWriter.WriteAttributeString("name", "root");
			xmlWriter.WriteStartElement("xsd", "complexType", null);
			xmlWriter.WriteStartElement("xsd", "sequence", null);
			xmlWriter.WriteAttributeString("minOccurs", "0");
			xmlWriter.WriteAttributeString("maxOccurs", "unbounded");
			xmlWriter.WriteStartElement("xsd", "element", null);
			xmlWriter.WriteAttributeString("name", "row");
			xmlWriter.WriteAttributeString("type", "row");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("xsd", "simpleType", null);
			xmlWriter.WriteAttributeString("name", "uuid");
			xmlWriter.WriteStartElement("xsd", "restriction", null);
			xmlWriter.WriteAttributeString("base", "xsd:string");
			xmlWriter.WriteStartElement("xsd", "pattern", null);
			xmlWriter.WriteAttributeString("value", "[0-9a-zA-Z]{8}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{12}");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("xsd", "complexType", null);
			xmlWriter.WriteAttributeString("name", "xmlDocument");
			xmlWriter.WriteStartElement("xsd", "sequence", null);
			xmlWriter.WriteElementString("xsd", "any", null, null);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("xsd", "complexType", null);
			xmlWriter.WriteAttributeString("name", "row");
			WriteXsdSequence(xmlWriter, dimension);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			if (!string.IsNullOrEmpty(rows))
			{
				WriteRows(xmlWriter, rows);
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Parameter");
			xmlWriter.WriteElementString("Name", "EndOfInputRowset");
			xmlWriter.WriteStartElement("Value");
			xmlWriter.WriteAttributeString("xsi", "type", null, "xsd:boolean");
			xmlWriter.WriteValue(last);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}

		private static void WriteRows(XmlWriter xmlWriter, string rows)
		{
			xmlWriter.WriteRaw(rows);
		}

		private static void WriteProcessCommand(XmlWriter xmlWriter, Dimension dimension)
		{
			xmlWriter.WriteStartElement("Command");
			xmlWriter.WriteStartElement("Process");
			xmlWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/analysisservices/2003/engine");
			xmlWriter.WriteAttributeString("xmlns", "ddl2", null, "http://schemas.microsoft.com/analysisservices/2003/engine/2");
			xmlWriter.WriteAttributeString("xmlns", "ddl2_2", null, "http://schemas.microsoft.com/analysisservices/2003/engine/2/2");
			xmlWriter.WriteAttributeString("xmlns", "ddl100", null, "http://schemas.microsoft.com/analysisservices/2008/engine/100");
			xmlWriter.WriteAttributeString("xmlns", "ddl100_100", null, "http://schemas.microsoft.com/analysisservices/2008/engine/100/100");
			xmlWriter.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
			xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
			xmlWriter.WriteElementString("Type", "ProcessData");
			xmlWriter.WriteStartElement("Object");
			xmlWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/analysisservices/2003/engine");
			xmlWriter.WriteElementString("DatabaseID", ((NamedComponent)dimension.Parent).ID);
			xmlWriter.WriteElementString("DimensionID", ((NamedComponent)dimension).ID);
			xmlWriter.WriteEndElement();
			WriteBindings(xmlWriter, dimension);
			xmlWriter.WriteStartElement("DataSource");
			xmlWriter.WriteAttributeString("xsi", "type", null, "PushedDataSource");
			xmlWriter.WriteStartElement("root");
			xmlWriter.WriteAttributeString("Parameter", "InputRowset");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("EndOfData");
			xmlWriter.WriteAttributeString("Parameter", "EndOfInputRowset");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}

		private static void WriteBindings(XmlWriter xmlWriter, Dimension dimension)
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected O, but got Unknown
			xmlWriter.WriteStartElement("Bindings");
			xmlWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/analysisservices/2003/engine");
			xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
			foreach (DimensionAttribute item in (ModelComponentCollection)dimension.Attributes)
			{
				DimensionAttribute val = item;
				if (!IsSpecialColumn(val))
				{
					xmlWriter.WriteStartElement("Binding");
					xmlWriter.WriteElementString("DatabaseID", ((NamedComponent)dimension.Parent).ID);
					xmlWriter.WriteElementString("DimensionID", ((NamedComponent)dimension).ID);
					xmlWriter.WriteElementString("AttributeID", ((NamedComponent)val).ID);
					xmlWriter.WriteStartElement("KeyColumns");
					xmlWriter.WriteStartElement("KeyColumn");
					xmlWriter.WriteStartElement("Source");
					xmlWriter.WriteAttributeString("xsi", "type", null, "ColumnBinding");
					xmlWriter.WriteElementString("TableID", null);
					xmlWriter.WriteElementString("ColumnID", GetShortColumnId(val));
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
			}
			xmlWriter.WriteEndElement();
		}

		private static void WriteXsdSequence(XmlWriter xmlWriter, Dimension dimension)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			xmlWriter.WriteStartElement("xsd", "sequence", null);
			int num = 0;
			foreach (DimensionAttribute item in (ModelComponentCollection)dimension.Attributes)
			{
				DimensionAttribute val = item;
				if (!IsSpecialColumn(val))
				{
					string value = PushedDataTable.CreateExcelColumnName(num++);
					xmlWriter.WriteStartElement("xsd", "element", null);
					xmlWriter.WriteAttributeString("sql", "field", null, value);
					xmlWriter.WriteAttributeString("name", value);
					xmlWriter.WriteAttributeString("type", PushedDataTable.GetExcelXmlTypeFromOleDbType(val.KeyColumns[0].DataType));
					xmlWriter.WriteAttributeString("minOccurs", "0");
					xmlWriter.WriteEndElement();
				}
			}
			xmlWriter.WriteEndElement();
		}
	}

	internal const string PushedDataSourceId = "PushedDataSource-F052E9FD-98DA-441C-A0C0-B84DA82E5F25";

	private DataModelingSandboxAmo SandboxImpl => (DataModelingSandboxAmo)base.Sandbox.Impl;

	internal PushedDataTableImplAmo(PushedDataTable parent)
		: base(parent)
	{
		SandboxImpl.EnsureCube();
	}

	internal override void ConvertPastedTablesToMetadataEmbedding(out List<DataModelingTable> truncatedTables)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		truncatedTables = new List<DataModelingTable>();
		if (base.Sandbox.Tables == null)
		{
			return;
		}
		foreach (DataModelingTableAmo table in base.Sandbox.Tables)
		{
			if (!table.IsPushedData || table.Dimension.Source is DsvTableBinding)
			{
				continue;
			}
			if (table.Dimension.ErrorConfiguration == null)
			{
				table.Dimension.ErrorConfiguration = new ErrorConfiguration();
				table.Dimension.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
				table.Dimension.ErrorConfiguration.NullKeyNotAllowed = (ErrorOption)2;
				table.Dimension.ErrorConfiguration.KeyDuplicate = (ErrorOption)2;
			}
			PrepareTableForDsvBinding(table.Dimension);
			DataTable dataTable = GetDataTable(table);
			if (dataTable != null)
			{
				PushedDataInfo pushedDataInfo = new PushedDataInfo(PushedDataInfo.PasteType.PasteReplace, CopyPasteActionType.Embedding);
				PushedDataSource pushedDataSource = new PushedDataSource(base.Sandbox, dataTable, recordColumnDataType: false);
				((PushedDataTableImpl)this).PushData((DataModelingTable)table, pushedDataSource, pushedDataInfo, (Dictionary<string, int>)null);
				if (!string.IsNullOrEmpty(pushedDataInfo.WarningMessage))
				{
					truncatedTables.Add(table);
				}
			}
		}
	}

	internal static void CopySourceTable(DataModelingSandboxAmo sandboxImplSrc, DataModelingTableAmo tableSrc, DataModelingSandboxAmo sandboxImplDest, DataModelingTableAmo tableDest)
	{
		Dimension dimension = tableDest.Dimension;
		object[][] data = null;
		List<int> list = new List<int>();
		sandboxImplSrc.GetSchemaTable(tableSrc);
		AdomdDataReader tableDataReader;
		AdomdDataReader val = (tableDataReader = DataModelingUtil.GetTableDataReader(tableSrc));
		try
		{
			int num = 0;
			int num2 = 0;
			int i = 0;
			for (int j = 0; j < tableDest.Columns.Count; j++)
			{
				if (!tableSrc.Columns[j].IsSpecialColumn)
				{
					for (; i < tableDest.Columns.Count && tableDest.Columns[i].IsSpecialColumn; i++)
					{
					}
					PushedDataTable.SetExcelSourceColumnIndex(tableDest.Columns[i], num);
					list.Add(num2);
					num++;
					i++;
				}
				if (!tableSrc.Columns[j].IsRowNumber)
				{
					num2++;
				}
			}
			while ((data = PushedDataTable.GetNextChunkOfRowsFromReader(tableDataReader, 200, list)) != null)
			{
				if (sandboxImplDest.CurrentTransaction.CancelRequested)
				{
					throw new Exception();
				}
				sandboxImplDest.Sandbox.ExecuteCustomBuiltXmla(DataModelingSandbox.OperationType.Paste, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate(XmlWriter xmlWriter)
				{
					WritePushDataXmla(xmlWriter, ((Server)sandboxImplDest.AMOServer).SessionID, dimension, data, decimalAsDouble: false, (ProcessType)5, sandboxImplDest, endOfInputRowset: false);
				});
			}
			if (sandboxImplDest.CurrentTransaction.CancelRequested)
			{
				throw new Exception();
			}
			sandboxImplDest.Sandbox.ExecuteCustomBuiltXmla(DataModelingSandbox.OperationType.Paste, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate(XmlWriter xmlWriter)
			{
				WritePushDataXmla(xmlWriter, ((Server)sandboxImplDest.AMOServer).SessionID, dimension, data, decimalAsDouble: false, (ProcessType)5, sandboxImplDest, endOfInputRowset: true);
			});
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static string GetDefaultTableName()
	{
		return StorageSR.DefaultTableName;
	}

	internal override void PushData(DataModelingTable table, PushedDataSource pushedDataSource, PushedDataInfo pushedDataInfo, Dictionary<string, int> newColumnOrderMap)
	{
		PushData(((DataModelingTableAmo)table).Dimension, pushedDataSource, pushedDataInfo, newColumnOrderMap);
	}

	internal void PushData(Dimension dimension, PushedDataSource pushedDataSource, PushedDataInfo pushedDataInfo, Dictionary<string, int> columnOrderMap)
	{
		try
		{
			object[][] array = pushedDataSource.GetNextChunkOfRows(200);
			DataTable dataTable = null;
			if (pushedDataInfo.CopyPasteActionType == CopyPasteActionType.Embedding)
			{
				Binding source = dimension.Source;
				DsvTableBinding val = (DsvTableBinding)(object)((source is DsvTableBinding) ? source : null);
				dataTable = dimension.DataSourceView.Schema.Tables[val.TableID];
				if (pushedDataInfo.PasteAction == PushedDataInfo.PasteType.PasteReplace)
				{
					dataTable.Clear();
				}
			}
			while (array != null && array.Length > 0)
			{
				bool flag = false;
				if (pushedDataInfo.CopyPasteActionType == CopyPasteActionType.Embedding && array.Length > 10000 - dataTable.Rows.Count)
				{
					flag = true;
					pushedDataInfo.WarningMessage = StorageSR.NumberOfRowsOverLimitWarning(10000);
					object[][] array2 = new object[10000 - dataTable.Rows.Count][];
					for (int i = 0; i < 10000 - dataTable.Rows.Count; i++)
					{
						array2[i] = array[i];
					}
					array = array2;
				}
				if (columnOrderMap != null)
				{
					List<int> noncalculatedColumnIndices = GetNoncalculatedColumnIndices(dimension);
					List<string> list = new List<string>();
					foreach (int item in noncalculatedColumnIndices)
					{
						list.Add(((NamedComponent)dimension.Attributes[item]).ID);
					}
					array = PushedDataTable.ReorderColumns(array, list, columnOrderMap);
				}
				if (pushedDataInfo.CopyPasteActionType == CopyPasteActionType.Embedding)
				{
					EmbedDataChunk(dimension, array);
					if (flag)
					{
						break;
					}
				}
				else
				{
					PushDataChunk(base.Sandbox.SessionID, dimension, array, pushedDataInfo);
				}
				array = pushedDataSource.GetNextChunkOfRows(200);
			}
			if (pushedDataSource.ProgressCallback != null)
			{
				pushedDataSource.ProgressCallback(0);
			}
		}
		finally
		{
			EndPushingData(base.Sandbox.SessionID, dimension, pushedDataInfo);
		}
		base.Sandbox.RequireSandboxRefresh();
	}

	internal override void CreateTable(CreateTableParameters parameters)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		Dimension val = CreateTableSchema(parameters);
		parameters.pushedDataInfo.TableID = ((NamedComponent)val).ID;
		parameters.pushedDataInfo.TableName = ((NamedComponent)val).Name;
		if (parameters.pushedDataInfo.ColumnInfoList == null)
		{
			parameters.pushedDataInfo.ColumnInfoList = new List<DataModelingColumnInfo>();
			foreach (DimensionAttribute item in (ModelComponentCollection)val.Attributes)
			{
				DimensionAttribute val2 = item;
				if (!IsSpecialColumn(val2))
				{
					DataModelingColumnInfo dataModelingColumnInfo = new DataModelingColumnInfo();
					dataModelingColumnInfo.Name = ((NamedComponent)val2).Name;
					dataModelingColumnInfo.DataTypeDetectionNeeded = true;
					parameters.pushedDataInfo.ColumnInfoList.Add(dataModelingColumnInfo);
				}
			}
		}
		try
		{
			PushData(val, parameters.pushedDataSource, parameters.pushedDataInfo, null);
			TryChangeColumnDataTypes(parameters.pushedDataInfo, parameters.pushedDataSource, val);
		}
		catch (StorageOperationCancelledException)
		{
			throw;
		}
		catch (Exception innerException)
		{
			throw new StorageException(StorageSR.PastingDataFailed, innerException);
		}
	}

	internal override void CreateLinkedTable(CreateTableParameters parameters, out string[] columnIDs)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		int num = parameters.columnNames.Length;
		Dimension val = CreateTableSchema(parameters);
		parameters.pushedDataInfo.TableID = ((NamedComponent)val).ID;
		parameters.pushedDataInfo.TableName = ((NamedComponent)val).Name;
		Util.DebugVerify(num == ((ModelComponentCollection)val.Attributes).Count - 1);
		columnIDs = new string[num];
		parameters.pushedDataInfo.ColumnInfoList = new List<DataModelingColumnInfo>();
		int num2 = 0;
		foreach (DimensionAttribute item in (ModelComponentCollection)val.Attributes)
		{
			DimensionAttribute val2 = item;
			if (!IsSpecialColumn(val2))
			{
				DataModelingColumnInfo dataModelingColumnInfo = new DataModelingColumnInfo();
				dataModelingColumnInfo.Name = ((NamedComponent)val2).Name;
				parameters.pushedDataInfo.ColumnInfoList.Add(dataModelingColumnInfo);
				columnIDs[num2] = ((NamedComponent)val2).ID;
				num2++;
			}
		}
	}

	private bool TryChangeColumnDataTypes(PushedDataInfo pushedDataInfo, PushedDataSource pushedDataSource, Dimension dimension)
	{
		if (pushedDataInfo.ColumnInfoList == null)
		{
			return true;
		}
		bool result = true;
		bool flag = false;
		OleDbType[] array = null;
		OleDbType[] array2 = null;
		for (int i = 0; i < pushedDataInfo.ColumnInfoList.Count; i++)
		{
			if (!pushedDataInfo.ColumnInfoList[i].DataTypeDetectionNeeded)
			{
				continue;
			}
			flag = true;
			if (array == null)
			{
				array = pushedDataSource.GetColumnDataTypes();
				array2 = pushedDataSource.GetSuggestedColumnDataTypes();
			}
			DimensionAttribute val = dimension.Attributes.FindByName(pushedDataInfo.ColumnInfoList[i].Name);
			if (val == null || array == null || array[i] == OleDbType.Empty)
			{
				continue;
			}
			val.KeyColumns[0].DataType = array[i];
			if (DataModelingUtil.IsStringType(val.KeyColumns[0].DataType))
			{
				if (ConfigurationUtility.TokenizeAllStringColumnsOnDataImport)
				{
					val.TokenizationBehavior = (TokenizationBehavior)1;
				}
			}
			else
			{
				val.TokenizationBehavior = (TokenizationBehavior)0;
			}
			ApplyCorrectFormattingToAttribute(val, pushedDataInfo.ColumnInfoList[i].FormatInformation);
			pushedDataInfo.ColumnInfoList[i].DataType = array[i];
			pushedDataInfo.ColumnInfoList[i].SuggestedDataType = array2[i];
		}
		if (flag)
		{
			try
			{
				base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
				{
					((MajorObject)dimension).Update((UpdateOptions)1);
					((MajorObject)SandboxImpl.Cube).Update((UpdateOptions)1);
				});
			}
			catch
			{
				((MajorObject)dimension).Refresh(true);
				for (int num = 0; num < pushedDataInfo.ColumnInfoList.Count; num++)
				{
					DimensionAttribute val2 = dimension.Attributes.FindByName(pushedDataInfo.ColumnInfoList[num].Name);
					if (val2 == null || array[num] == OleDbType.Empty || val2.KeyColumns[0].DataType == array[num])
					{
						continue;
					}
					val2.KeyColumns[0].DataType = array[num];
					ApplyCorrectFormattingToAttribute(val2, pushedDataInfo.ColumnInfoList[num].FormatInformation);
					try
					{
						base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
						{
							((MajorObject)dimension).Update((UpdateOptions)1);
							((MajorObject)SandboxImpl.Cube).Update((UpdateOptions)1);
						});
					}
					catch
					{
						((MajorObject)dimension).Refresh(true);
						result = false;
					}
				}
			}
		}
		return result;
	}

	private void ApplyCorrectFormattingToAttribute(DimensionAttribute attr, FormatInformation formatInfo)
	{
		BasicDataType basicDataType = DataModelingColumn.OleDbTypeToBasicDataType(attr.KeyColumns[0].DataType);
		if (!FormattingUtils.IsValidFormatting(basicDataType, formatInfo.Format, base.Sandbox.DatabaseCompatibilityLevel))
		{
			DataModelingColumnAmo.ApplyFormattingToAttribute(attr, FormattingUtils.GetDefaultFormatInformationByType(basicDataType));
		}
		else
		{
			DataModelingColumnAmo.ApplyFormattingToAttribute(attr, formatInfo);
		}
	}

	private Dimension CreateTableSchema(CreateTableParameters parameters)
	{
		_ = parameters.columnFormats;
		SandboxImpl.EnsureCube();
		Dimension val = CreateDimension(parameters.tableName, parameters.columnNames, parameters.columnTypes, parameters.columnFormats, parameters.pushedDataInfo.CopyPasteActionType);
		CreateMeasureGroup(val, parameters.pushedDataInfo.CopyPasteActionType, parameters.makeSystemTable);
		if (parameters.pushedDataInfo.CopyPasteActionType == CopyPasteActionType.Embedding)
		{
			PrepareTableForDsvBinding(val);
		}
		return val;
	}

	private void UpdateTableSchema(PushedDataInfo pushedDataInfo, ref Dimension dimension, LinkedTableInfo linkedTable, ref UpdateLinkedTableResult result, out bool structureChange)
	{
		structureChange = false;
		UpdateDimension(pushedDataInfo, ref dimension, linkedTable, ref result, out structureChange);
	}

	private void EmbedDataChunk(Dimension dimension, object[][] data)
	{
		Binding source = dimension.Source;
		DsvTableBinding val = (DsvTableBinding)(object)((source is DsvTableBinding) ? source : null);
		DataTable dataTable = SandboxImpl.Database.DataSourceViews[val.DataSourceViewID].Schema.Tables[val.TableID];
		for (int i = 0; i < data.Length; i++)
		{
			dataTable.Rows.Add(data[i]);
		}
	}

	private void PushDataChunk(string sessionId, Dimension dimension, object[][] data, PushedDataInfo pushedDataInfo)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		ProcessType processType;
		switch (pushedDataInfo.PasteAction)
		{
		case PushedDataInfo.PasteType.PasteAppend:
			processType = (ProcessType)1;
			break;
		case PushedDataInfo.PasteType.PasteCreate:
			processType = (ProcessType)5;
			break;
		case PushedDataInfo.PasteType.PasteReplace:
			processType = (ProcessType)0;
			break;
		default:
			throw new NotSupportedException();
		}
		base.Sandbox.ExecuteCustomBuiltXmla(DataModelingSandbox.OperationType.Paste, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate(XmlWriter xmlWriter)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			WritePushDataXmla(xmlWriter, sessionId, dimension, data, decimalAsDouble: true, processType, SandboxImpl, endOfInputRowset: false);
		});
	}

	private void EndPushingData(string sessionId, Dimension dimension, PushedDataInfo pushedDataInfo)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ProcessType processType;
		switch (pushedDataInfo.PasteAction)
		{
		case PushedDataInfo.PasteType.PasteAppend:
			processType = (ProcessType)1;
			break;
		case PushedDataInfo.PasteType.PasteCreate:
			processType = (ProcessType)5;
			break;
		case PushedDataInfo.PasteType.PasteReplace:
			processType = (ProcessType)0;
			break;
		default:
			throw new NotSupportedException();
		}
		if (pushedDataInfo.CopyPasteActionType == CopyPasteActionType.Processing)
		{
			base.Sandbox.ExecuteCustomBuiltXmla(DataModelingSandbox.OperationType.Paste, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate(XmlWriter xmlWriter)
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				WritePushDataXmla(xmlWriter, sessionId, dimension, null, decimalAsDouble: true, processType, SandboxImpl, endOfInputRowset: true);
			});
			return;
		}
		SandboxImpl.TryGetDataSourceView(out var dataSourceViewID);
		DataSourceView dataSourceView = SandboxImpl.Database.DataSourceViews[dataSourceViewID];
		base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
		{
			((MajorObject)dataSourceView).Update();
			((ProcessableMajorObject)dimension).Process((ProcessType)0);
		});
	}

	private static void WritePushDataXmla(XmlWriter xmlWriter, string sessionId, Dimension dimension, object[][] data, bool decimalAsDouble, ProcessType processType, DataModelingSandboxAmo sandbox, bool endOfInputRowset)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		xmlWriter.WriteStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
		xmlWriter.WriteStartElement("Header");
		xmlWriter.WriteStartElement("Session", "urn:schemas-microsoft-com:xml-analysis");
		xmlWriter.WriteAttributeString("SessionId", sessionId);
		xmlWriter.WriteAttributeString("mustUnderstand", "1");
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("Body");
		xmlWriter.WriteStartElement("Execute", "urn:schemas-microsoft-com:xml-analysis");
		WriteProcessCommand(xmlWriter, dimension, processType);
		xmlWriter.WriteElementString("Properties", null);
		WriteParameters(xmlWriter, dimension, data, decimalAsDouble, sandbox, endOfInputRowset);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
	}

	private static void WriteParameters(XmlWriter xmlWriter, Dimension dimension, object[][] data, bool decimalAsDouble, DataModelingSandboxAmo sandbox, bool endOfInputRowset)
	{
		xmlWriter.WriteStartElement("Parameters");
		xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
		xmlWriter.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
		xmlWriter.WriteStartElement("Parameter");
		xmlWriter.WriteElementString("Name", "InputRowset");
		xmlWriter.WriteStartElement("Value");
		xmlWriter.WriteAttributeString("xmlns", "urn:schemas-microsoft-com:xml-analysis:rowset");
		xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
		xmlWriter.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
		xmlWriter.WriteStartElement("xsd", "schema", null);
		xmlWriter.WriteAttributeString("targetNamespace", "urn:schemas-microsoft-com:xml-analysis:rowset");
		xmlWriter.WriteAttributeString("xmlns", "sql", null, "urn:schemas-microsoft-com:xml-sql");
		xmlWriter.WriteAttributeString("elementFormDefault", "qualified");
		xmlWriter.WriteStartElement("xsd", "element", null);
		xmlWriter.WriteAttributeString("name", "root");
		xmlWriter.WriteStartElement("xsd", "complexType", null);
		xmlWriter.WriteStartElement("xsd", "sequence", null);
		xmlWriter.WriteAttributeString("minOccurs", "0");
		xmlWriter.WriteAttributeString("maxOccurs", "unbounded");
		xmlWriter.WriteStartElement("xsd", "element", null);
		xmlWriter.WriteAttributeString("name", "row");
		xmlWriter.WriteAttributeString("type", "row");
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("xsd", "simpleType", null);
		xmlWriter.WriteAttributeString("name", "uuid");
		xmlWriter.WriteStartElement("xsd", "restriction", null);
		xmlWriter.WriteAttributeString("base", "xsd:string");
		xmlWriter.WriteStartElement("xsd", "pattern", null);
		xmlWriter.WriteAttributeString("value", "[0-9a-zA-Z]{8}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{12}");
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("xsd", "complexType", null);
		xmlWriter.WriteAttributeString("name", "xmlDocument");
		xmlWriter.WriteStartElement("xsd", "sequence", null);
		xmlWriter.WriteElementString("xsd", "any", null, null);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("xsd", "complexType", null);
		xmlWriter.WriteAttributeString("name", "row");
		WriteXsdSequence(xmlWriter, dimension);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		WriteRows(xmlWriter, dimension, data, decimalAsDouble, sandbox);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("Parameter");
		xmlWriter.WriteElementString("Name", "EndOfInputRowset");
		xmlWriter.WriteStartElement("Value");
		xmlWriter.WriteAttributeString("xsi", "type", null, "xsd:boolean");
		xmlWriter.WriteValue(endOfInputRowset);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
	}

	private static void WriteRows(XmlWriter xmlWriter, Dimension dimension, object[][] data, bool decimalAsDouble, DataModelingSandboxAmo sandbox)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (data == null || data.Length == 0)
		{
			return;
		}
		DimensionAttribute[] array = (DimensionAttribute[])(object)new DimensionAttribute[((ModelComponentCollection)dimension.Attributes).Count];
		int num = 0;
		foreach (DimensionAttribute item in (ModelComponentCollection)dimension.Attributes)
		{
			DimensionAttribute val = item;
			if (!IsSpecialColumn(val))
			{
				array[num++] = val;
			}
		}
		for (int i = 0; i < data.Length; i++)
		{
			xmlWriter.WriteStartElement("row");
			for (int j = 0; j < num; j++)
			{
				object obj = data[i][j];
				string text = ConvertValueToXmlString(obj, ((Database)sandbox.Database).Language, decimalAsDouble);
				if (obj is string || !string.IsNullOrEmpty(text))
				{
					xmlWriter.WriteStartElement(GetShortColumnId(array[j]));
					xmlWriter.WriteValue(UnicodeToUTF8(text));
					xmlWriter.WriteEndElement();
				}
			}
			xmlWriter.WriteEndElement();
		}
	}

	private static string UnicodeToUTF8(string unicodeString)
	{
		if (string.IsNullOrEmpty(unicodeString))
		{
			return string.Empty;
		}
		byte[] bytes = Encoding.Unicode.GetBytes(unicodeString);
		byte[] array = Encoding.Convert(Encoding.Unicode, Encoding.UTF8, bytes);
		char[] array2 = new char[Encoding.UTF8.GetCharCount(array, 0, array.Length)];
		Encoding.UTF8.GetChars(array, 0, array.Length, array2, 0);
		return new string(array2);
	}

	internal static bool IsSpecialColumn(DimensionAttribute dimAttr)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)dimAttr.Type == 237 || DataModelingColumnAmo.IsAttributeCalculated(dimAttr))
		{
			return true;
		}
		return false;
	}

	private static string GetXmlTypeForEngineOledbType(OleDbType type)
	{
		return type switch
		{
			OleDbType.Binary => "xsd:base64Binary", 
			OleDbType.Boolean => "xsd:boolean", 
			OleDbType.WChar => "xsd:string", 
			OleDbType.Date => "xsd:string", 
			OleDbType.Double => "xsd:double", 
			OleDbType.TinyInt => "xsd:byte", 
			OleDbType.SmallInt => "xsd:short", 
			OleDbType.Integer => "xsd:int", 
			OleDbType.BigInt => "xsd:long", 
			OleDbType.UnsignedTinyInt => "xsd:unsignedByte", 
			OleDbType.UnsignedSmallInt => "xsd:unsignedShort", 
			OleDbType.UnsignedInt => "xsd:unsignedInt", 
			OleDbType.UnsignedBigInt => "xsd:unsignedLong", 
			OleDbType.Single => "xsd:float", 
			OleDbType.Currency => "xsd:decimal", 
			_ => "xsd:string", 
		};
	}

	private static string ConvertValueToXmlString(object colData, int dbLanguage, bool decimalAsDouble)
	{
		if (colData == null)
		{
			return null;
		}
		if (colData is string)
		{
			return (string)colData;
		}
		if (colData is bool)
		{
			return XmlConvert.ToString((bool)colData);
		}
		if (colData is DateTime dateTime)
		{
			return dateTime.ToString(CultureInfo.GetCultureInfo(dbLanguage));
		}
		if (colData is double num)
		{
			return num.ToString(CultureInfo.GetCultureInfo(dbLanguage));
		}
		if (colData is float)
		{
			if (decimalAsDouble)
			{
				return ((double)(float)colData).ToString(CultureInfo.GetCultureInfo(dbLanguage));
			}
			return ((float)colData).ToString(CultureInfo.GetCultureInfo(dbLanguage));
		}
		if (colData is sbyte)
		{
			return XmlConvert.ToString((sbyte)colData);
		}
		if (colData is short)
		{
			return XmlConvert.ToString((short)colData);
		}
		if (colData is int)
		{
			return XmlConvert.ToString((int)colData);
		}
		if (colData is long)
		{
			return XmlConvert.ToString((long)colData);
		}
		if (colData is byte)
		{
			return XmlConvert.ToString((byte)colData);
		}
		if (colData is ushort)
		{
			return XmlConvert.ToString((ushort)colData);
		}
		if (colData is uint)
		{
			return XmlConvert.ToString((uint)colData);
		}
		if (colData is ulong)
		{
			return XmlConvert.ToString((ulong)colData);
		}
		if (colData is byte[])
		{
			return Convert.ToBase64String((byte[])colData);
		}
		if (colData is decimal)
		{
			if (decimalAsDouble)
			{
				return ((double)(decimal)colData).ToString(CultureInfo.GetCultureInfo(dbLanguage));
			}
			return ((decimal)colData).ToString(CultureInfo.GetCultureInfo(dbLanguage));
		}
		if (colData is Guid)
		{
			return XmlConvert.ToString((Guid)colData);
		}
		if (colData is DateTimeOffset)
		{
			return XmlConvert.ToString((DateTimeOffset)colData);
		}
		string text = Convert.ToString(colData, CultureInfo.GetCultureInfo(dbLanguage)).Trim();
		if (!string.IsNullOrEmpty(text))
		{
			text = UnicodeToUTF8(text);
		}
		return text;
	}

	private static void WriteXsdSequence(XmlWriter xmlWriter, Dimension dimension)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		xmlWriter.WriteStartElement("xsd", "sequence", null);
		foreach (DimensionAttribute item in (ModelComponentCollection)dimension.Attributes)
		{
			DimensionAttribute val = item;
			if (!IsSpecialColumn(val))
			{
				xmlWriter.WriteStartElement("xsd", "element", null);
				xmlWriter.WriteAttributeString("sql", "field", null, GetShortColumnId(val));
				xmlWriter.WriteAttributeString("name", GetShortColumnId(val));
				xmlWriter.WriteAttributeString("type", XmlaConstants.GetXmlType(typeof(string)));
				xmlWriter.WriteAttributeString("minOccurs", "0");
				xmlWriter.WriteEndElement();
			}
		}
		xmlWriter.WriteEndElement();
	}

	private static void WriteProcessCommand(XmlWriter xmlWriter, Dimension dimension, ProcessType processType)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		xmlWriter.WriteStartElement("Command");
		xmlWriter.WriteStartElement("Process");
		xmlWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/analysisservices/2003/engine");
		xmlWriter.WriteAttributeString("xmlns", "ddl2", null, "http://schemas.microsoft.com/analysisservices/2003/engine/2");
		xmlWriter.WriteAttributeString("xmlns", "ddl2_2", null, "http://schemas.microsoft.com/analysisservices/2003/engine/2/2");
		xmlWriter.WriteAttributeString("xmlns", "ddl100", null, "http://schemas.microsoft.com/analysisservices/2008/engine/100");
		xmlWriter.WriteAttributeString("xmlns", "ddl100_100", null, "http://schemas.microsoft.com/analysisservices/2008/engine/100/100");
		xmlWriter.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
		xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
		xmlWriter.WriteElementString("Type", Convert.ToString(processType, CultureInfo.InvariantCulture));
		xmlWriter.WriteStartElement("Object");
		xmlWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/analysisservices/2003/engine");
		xmlWriter.WriteElementString("DatabaseID", ((NamedComponent)dimension.Parent).ID);
		xmlWriter.WriteElementString("DimensionID", ((NamedComponent)dimension).ID);
		xmlWriter.WriteEndElement();
		WriteBindings(xmlWriter, dimension);
		xmlWriter.WriteStartElement("DataSource");
		xmlWriter.WriteAttributeString("xsi", "type", null, "PushedDataSource");
		xmlWriter.WriteStartElement("root");
		xmlWriter.WriteAttributeString("Parameter", "InputRowset");
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("EndOfData");
		xmlWriter.WriteAttributeString("Parameter", "EndOfInputRowset");
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
	}

	private static void WriteBindings(XmlWriter xmlWriter, Dimension dimension)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		xmlWriter.WriteStartElement("Bindings");
		xmlWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/analysisservices/2003/engine");
		xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
		foreach (DimensionAttribute item in (ModelComponentCollection)dimension.Attributes)
		{
			DimensionAttribute val = item;
			if (!IsSpecialColumn(val))
			{
				xmlWriter.WriteStartElement("Binding");
				xmlWriter.WriteElementString("DatabaseID", ((NamedComponent)dimension.Parent).ID);
				xmlWriter.WriteElementString("DimensionID", ((NamedComponent)dimension).ID);
				xmlWriter.WriteElementString("AttributeID", ((NamedComponent)val).ID);
				xmlWriter.WriteStartElement("KeyColumns");
				xmlWriter.WriteStartElement("KeyColumn");
				xmlWriter.WriteStartElement("Source");
				xmlWriter.WriteAttributeString("xsi", "type", null, "ColumnBinding");
				xmlWriter.WriteElementString("TableID", null);
				xmlWriter.WriteElementString("ColumnID", GetShortColumnId(val));
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
			}
		}
		xmlWriter.WriteEndElement();
	}

	internal static void SetShortColumnIdAnnotation(DimensionAttribute attr, string value)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		Annotation val = ((ModelComponent)attr).Annotations.Find("ShortColumnId");
		if (val != null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			val.Value = xmlDocument.CreateTextNode(value);
		}
		else
		{
			((ModelComponent)attr).Annotations.Add(new Annotation("ShortColumnId", value));
		}
	}

	internal static string GetShortColumnId(DimensionAttribute attr)
	{
		Annotation val = ((ModelComponent)attr).Annotations.Find("ShortColumnId");
		if (val != null && val.Value is XmlText xmlText)
		{
			return xmlText.Value;
		}
		string name = Regex.Replace(((NamedComponent)attr).Name, "(\\.|,|;|'|`|:|/|\\\\|\\*|\\||\\?|\\x22|\\x20|&|%|\\$|!|\\+|=|\\(|\\)|\\[|\\]|\\{|\\}|\\<|\\>)", string.Empty);
		return XmlConvert.EncodeLocalName(name);
	}

	internal override void PushDataForExcel(DataModelingTable table, string xml, bool lastChunk)
	{
		Dimension dimension = SandboxImpl.Database.Dimensions[table.Id];
		base.Sandbox.ExecuteCustomBuiltXmla(DataModelingSandbox.OperationType.Paste, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate(XmlWriter xmlWriter)
		{
			XmlaWriter.WriteXml(xmlWriter, dimension, ((Server)base.Sandbox.AMOServer).SessionID, xml, lastChunk);
		});
	}

	private static List<int> GetNoncalculatedColumnIndices(Dimension dimension)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < ((ModelComponentCollection)dimension.Attributes).Count; i++)
		{
			if (!IsSpecialColumn(dimension.Attributes[i]))
			{
				list.Add(i);
			}
		}
		return list;
	}

	private MeasureGroup CreateMeasureGroup(Dimension dimension, CreateTableParameters parameters)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		string newName = ((NamedComponentCollection)SandboxImpl.Cube.MeasureGroups).GetNewName(((NamedComponent)dimension).Name);
		string newID = ((NamedComponentCollection)SandboxImpl.Cube.MeasureGroups).GetNewID(parameters.IdentifierBase);
		MeasureGroup val = SandboxImpl.Cube.MeasureGroups.Add(newName, newID);
		val.StorageMode = (StorageMode)3;
		val.ErrorConfiguration = new ErrorConfiguration();
		val.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
		val.ErrorConfiguration.NullKeyNotAllowed = (ErrorOption)2;
		val.ErrorConfiguration.KeyDuplicate = (ErrorOption)2;
		Measure val2 = DataModelingCube.AddDefaultMeasure(val);
		val2.Source = DataModelingCube.GetBindableDataItem("TableID");
		DataModelingCube.AddDimensionToMeasureGroup(SandboxImpl.Cube, dimension, val, parameters.tableName, null);
		Partition val3 = val.Partitions.Add(((NamedComponent)dimension).Name);
		val3.StorageMode = (StorageMode)3;
		base.Sandbox.DeferredUpdates.RegisterCube();
		return val;
	}

	private MeasureGroup CreateMeasureGroup(Dimension dimension, CopyPasteActionType copyPasteType, bool makeSystemTable = false)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		string newName = ((NamedComponentCollection)SandboxImpl.Cube.MeasureGroups).GetNewName(((NamedComponent)dimension).Name);
		MeasureGroup val = SandboxImpl.Cube.MeasureGroups.Add(newName);
		val.StorageMode = (StorageMode)3;
		val.ErrorConfiguration = new ErrorConfiguration();
		val.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
		val.ErrorConfiguration.NullKeyNotAllowed = (ErrorOption)2;
		val.ErrorConfiguration.KeyDuplicate = (ErrorOption)2;
		if (makeSystemTable)
		{
			((ModelComponent)val).Annotations.Add(new Annotation("IsSystemTable"));
		}
		Measure val2 = DataModelingCube.AddDefaultMeasure(val);
		val2.Source = CreateRowBindingDataItem();
		val2.Visible = false;
		CubeDimension val3 = SandboxImpl.Cube.Dimensions.Add(((NamedComponent)dimension).ID);
		if (makeSystemTable)
		{
			val3.Visible = false;
		}
		DegenerateMeasureGroupDimension val4 = new DegenerateMeasureGroupDimension(((NamedComponent)val3).ID);
		val4.ShareDimensionStorage = (StorageSharingMode)1;
		val.Dimensions.Add((MeasureGroupDimension)(object)val4);
		DimensionAttribute keyAttribute = val3.Dimension.KeyAttribute;
		MeasureGroupAttribute val5 = ((RegularMeasureGroupDimension)val4).Attributes.Add(((NamedComponent)keyAttribute).ID);
		val5.Type = (MeasureGroupAttributeType)1;
		val5.KeyColumns.Add(new DataItem(((NamedComponent)val3).Name, ((NamedComponent)keyAttribute).Name, OleDbType.Integer));
		Partition val6 = val.Partitions.Add(((NamedComponent)dimension).Name);
		val6.StorageMode = (StorageMode)3;
		if (copyPasteType == CopyPasteActionType.Processing)
		{
			base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
			{
				((MajorObject)SandboxImpl.Cube).Update((UpdateOptions)1);
			});
		}
		return val;
	}

	private static DataItem CreateRowBindingDataItem()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		RowBinding val = new RowBinding();
		val.TableID = "TableID";
		DataItem val2 = new DataItem();
		val2.DataType = OleDbType.BigInt;
		val2.DataSize = 8;
		val2.Source = (Binding)(object)val;
		return val2;
	}

	private Dimension CreateDimension(CreateTableParameters parameters)
	{
		Dimension val = CreateDimensionWithoutDimensionUpdate(parameters.tableName, parameters.IdentifierBase, parameters.columnNames, parameters.columnTypes);
		base.Sandbox.DeferredUpdates.RegisterDimension(val);
		return val;
	}

	private Dimension CreateDimensionWithoutDimensionUpdate(string tableName, string dimensionIdBase, string[] columnNames, OleDbType[] columnTypes)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		Database database = SandboxImpl.Database;
		string newName = ((NamedComponentCollection)database.Dimensions).GetNewName(tableName);
		string newID = ((NamedComponentCollection)database.Dimensions).GetNewID(dimensionIdBase);
		Dimension val = database.Dimensions.Add(newName, newID);
		val.StorageMode = (DimensionStorageMode)2;
		val.UnknownMember = (UnknownMemberBehavior)3;
		val.UnknownMemberName = null;
		val.ErrorConfiguration = new ErrorConfiguration();
		val.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
		val.ErrorConfiguration.NullKeyNotAllowed = (ErrorOption)2;
		val.ErrorConfiguration.KeyDuplicate = (ErrorOption)2;
		int columnIndex = 1;
		for (int i = 0; i < columnTypes.Length; i++)
		{
			DimensionAttribute val2 = CreateDimensionAttribute(columnNames[i], columnTypes[i], ref columnIndex, val, base.Sandbox);
			SetShortColumnIdAnnotation(val2, PushedDataTable.CreateExcelColumnName(i));
			val.Attributes.Add(val2);
		}
		DimensionAttribute val3 = AddRowNumberAttribute(val);
		AttributeRelationshipCollection attributeRelationships = val3.AttributeRelationships;
		foreach (DimensionAttribute item in (ModelComponentCollection)val.Attributes)
		{
			DimensionAttribute val4 = item;
			if (((NamedComponent)val3).ID != ((NamedComponent)val4).ID)
			{
				AttributeRelationship val5 = new AttributeRelationship(((NamedComponent)val4).ID);
				val5.Name = attributeRelationships.GetNewName(((NamedComponent)val4).Name);
				val5.OverrideBehavior = (OverrideBehavior)0;
				attributeRelationships.Add(val5);
			}
		}
		return val;
	}

	private Dimension CreateDimension(string tableName, string[] columnNames, OleDbType[] columnTypes, FormatInformation[] columnFormats, CopyPasteActionType copyPasteType)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		Database database = SandboxImpl.Database;
		string newName = ((NamedComponentCollection)database.Dimensions).GetNewName(tableName);
		Dimension dim = database.Dimensions.Add(newName);
		dim.StorageMode = (DimensionStorageMode)2;
		dim.UnknownMember = (UnknownMemberBehavior)3;
		dim.UnknownMemberName = null;
		dim.ErrorConfiguration = new ErrorConfiguration();
		dim.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
		dim.ErrorConfiguration.NullKeyNotAllowed = (ErrorOption)2;
		dim.ErrorConfiguration.KeyDuplicate = (ErrorOption)2;
		int columnIndex = 1;
		for (int i = 0; i < columnTypes.Length; i++)
		{
			DimensionAttribute val = CreateDimensionAttribute(columnNames[i], columnTypes[i], ref columnIndex, dim, base.Sandbox);
			if (columnFormats != null && columnFormats.Length > 0)
			{
				ApplyCorrectFormattingToAttribute(val, columnFormats[i]);
			}
			SetShortColumnIdAnnotation(val, PushedDataTable.CreateExcelColumnName(i));
			dim.Attributes.Add(val);
		}
		DimensionAttribute val2 = AddRowNumberAttribute(dim);
		AttributeRelationshipCollection attributeRelationships = val2.AttributeRelationships;
		foreach (DimensionAttribute item in (ModelComponentCollection)dim.Attributes)
		{
			DimensionAttribute val3 = item;
			if (((NamedComponent)val2).ID != ((NamedComponent)val3).ID)
			{
				AttributeRelationship val4 = new AttributeRelationship(((NamedComponent)val3).ID);
				val4.Name = attributeRelationships.GetNewName(((NamedComponent)val3).Name);
				val4.OverrideBehavior = (OverrideBehavior)0;
				attributeRelationships.Add(val4);
			}
		}
		if (copyPasteType == CopyPasteActionType.Processing)
		{
			base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
			{
				((MajorObject)dim).Update((UpdateOptions)1);
			});
		}
		return dim;
	}

	private void PrepareTableForDsvBinding(Dimension dimension)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected O, but got Unknown
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected O, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected O, but got Unknown
		Database parent = dimension.Parent;
		DataSource dataSource = parent.DataSources.Find("PushedDataSource-F052E9FD-98DA-441C-A0C0-B84DA82E5F25");
		if (dataSource == null)
		{
			dataSource = (DataSource)new OlapDataSource("PushedDataSource-F052E9FD-98DA-441C-A0C0-B84DA82E5F25", "PushedDataSource-F052E9FD-98DA-441C-A0C0-B84DA82E5F25");
			ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder();
			connectionStringBuilder["Provider"] = "None";
			dataSource.ConnectionString = connectionStringBuilder.ToString();
			parent.DataSources.Add(dataSource);
			base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
			{
				((MajorObject)dataSource).Update();
			});
		}
		if (!SandboxImpl.TryGetDataSourceView(out var dataSourceViewID))
		{
			dataSourceViewID = SandboxImpl.CreateDataSourceView(((NamedComponent)dataSource).ID, updateMetaData: false);
		}
		DataSourceView dataSourceView = parent.DataSourceViews[dataSourceViewID];
		string text = ((NamedComponent)dimension).Name + "_" + Guid.NewGuid().ToString();
		DataTable dataTable = new DataTable(text);
		try
		{
			dataTable.Locale = CultureInfo.GetCultureInfo(((Database)SandboxImpl.Database).Language);
		}
		catch
		{
			dataTable.Locale = CultureInfo.CurrentCulture;
		}
		DataWarehouseUtilities.SetProperty(dataTable, DataWarehouseUtilities.ExtendedProperty.DataSourceID, "PushedDataSource-F052E9FD-98DA-441C-A0C0-B84DA82E5F25");
		foreach (DimensionAttribute item in (ModelComponentCollection)dimension.Attributes)
		{
			DimensionAttribute val = item;
			if (!IsSpecialColumn(val))
			{
				dataTable.Columns.Add(new DataColumn(((NamedComponent)val).ID, OleDbTypeConverter.Convert(val.KeyColumns[0].DataType)));
				val.KeyColumns[0].Source = (Binding)new ColumnBinding(text, ((NamedComponent)val).ID);
				val.KeyColumns[0].InvalidXmlCharacters = (InvalidXmlCharacters)1;
				val.NameColumn = new DataItem((Binding)new ColumnBinding(text, ((NamedComponent)val).ID));
				val.NameColumn.InvalidXmlCharacters = (InvalidXmlCharacters)1;
			}
		}
		dataSourceView.Schema.Tables.Add(dataTable);
		base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
		{
			((MajorObject)dataSourceView).Update();
		});
		DsvTableBinding val2 = new DsvTableBinding(dataSourceViewID, dataTable.TableName);
		val2.DataEmbeddingStyle = (DataEmbeddingStyle)1;
		dimension.Source = (Binding)(object)val2;
		base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
		{
			((MajorObject)dimension).Update((UpdateOptions)1);
		});
		MeasureGroup val3 = null;
		foreach (MeasureGroup item2 in (ModelComponentCollection)SandboxImpl.Cube.MeasureGroups)
		{
			MeasureGroup val4 = item2;
			if (val4.Dimensions.Contains(((NamedComponent)dimension).ID) && val4.Dimensions[((NamedComponent)dimension).ID] is DegenerateMeasureGroupDimension)
			{
				val3 = val4;
				break;
			}
		}
		if (val3 != null)
		{
			Partition val5 = val3.Partitions[0];
			_003F val6 = val5;
			Binding obj2 = ((Binding)val2).Clone();
			((Partition)val6).Source = (TabularBinding)(object)((obj2 is DsvTableBinding) ? obj2 : null);
			base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
			{
				((MajorObject)SandboxImpl.Cube).Update((UpdateOptions)1);
			});
		}
	}

	internal static DimensionAttribute CreateDimensionAttribute(string attrName, OleDbType attrType, ref int columnIndex, Dimension dimension, DataModelingSandbox sandbox)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		string syntacticallyValidName = Utils.GetSyntacticallyValidName((string)null, typeof(Hierarchy), (ModelType)1, sandbox.DatabaseCompatibilityLevel);
		string text = Utils.GetSyntacticallyValidName(attrName, typeof(DimensionAttribute), (ModelType)1, sandbox.DatabaseCompatibilityLevel);
		if (string.IsNullOrEmpty(attrName) || (text.IndexOf(syntacticallyValidName, StringComparison.OrdinalIgnoreCase) != -1 && attrName.IndexOf(syntacticallyValidName, StringComparison.OrdinalIgnoreCase) == -1))
		{
			text = PushedDataTable.CreateColumnName(columnIndex++);
		}
		DimensionAttribute val = new DimensionAttribute(((NamedComponentCollection)dimension.Attributes).GetNewName(text), ((NamedComponentCollection)dimension.Attributes).GetNewID(text));
		DataItem val2 = new DataItem((Binding)null, attrType);
		val2.NullProcessing = (NullProcessing)0;
		val.KeyColumns.Add(val2);
		val.OrderBy = (OrderBy)0;
		val.TokenizationBehavior = (TokenizationBehavior)((ConfigurationUtility.TokenizeAllStringColumnsOnDataImport && DataModelingUtil.IsStringType(attrType)) ? 1 : 0);
		return val;
	}

	internal static DimensionAttribute CreateDimensionAttribute(string attrName, OleDbType attrType, Dimension dimension)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		string newAttributeID = DataModelingCube.GetNewAttributeID(dimension.Attributes, attrName);
		string newAttributeName = DataModelingCube.GetNewAttributeName(dimension.Attributes, attrName);
		DimensionAttribute val = new DimensionAttribute(newAttributeName, newAttributeID);
		DataItem val2 = new DataItem((Binding)null, attrType);
		val2.NullProcessing = (NullProcessing)0;
		val.KeyColumns.Add(val2);
		val.OrderBy = (OrderBy)0;
		return val;
	}

	private void UpdateDimension(PushedDataInfo pushedDataInfo, ref Dimension dimension, LinkedTableInfo linkedTable, ref UpdateLinkedTableResult result, out bool structureChange)
	{
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected O, but got Unknown
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Expected O, but got Unknown
		structureChange = false;
		List<int> noncalculatedColumnIndices = GetNoncalculatedColumnIndices(dimension);
		if (noncalculatedColumnIndices.Count == linkedTable.LinkedColumnList.Count)
		{
			for (int i = 0; i < linkedTable.LinkedColumnList.Count; i++)
			{
				string geminiColumnId = linkedTable.LinkedColumnList[i].GeminiColumnId;
				if (string.IsNullOrEmpty(geminiColumnId) || string.Compare(((NamedComponent)dimension.Attributes[noncalculatedColumnIndices[i]]).ID, geminiColumnId, StringComparison.OrdinalIgnoreCase) != 0)
				{
					structureChange = true;
					break;
				}
			}
			if (!structureChange)
			{
				return;
			}
		}
		else
		{
			structureChange = true;
		}
		pushedDataInfo.ColumnInfoList = new List<DataModelingColumnInfo>();
		AttributeRelationshipCollection attributeRelationships = dimension.KeyAttribute.AttributeRelationships;
		List<Tuple<string, string>> list = new List<Tuple<string, string>>();
		DataModelingTable tableByID = base.Sandbox.Tables.GetTableByID(((NamedComponent)dimension).ID);
		int columnIndex = 1;
		for (int j = 0; j < linkedTable.LinkedColumnList.Count; j++)
		{
			DimensionAttribute val = null;
			if (!string.IsNullOrEmpty(linkedTable.LinkedColumnList[j].GeminiColumnId))
			{
				val = dimension.Attributes.Find(linkedTable.LinkedColumnList[j].GeminiColumnId);
			}
			bool dataTypeDetectionNeeded = false;
			if (val == null)
			{
				OleDbType restrictedOleDbType = OleDbTypeConverter.GetRestrictedOleDbType(typeof(string));
				val = CreateDimensionAttribute(linkedTable.LinkedColumnList[j].ExcelColumnName, restrictedOleDbType, ref columnIndex, dimension, base.Sandbox);
				ApplyCorrectFormattingToAttribute(val, FormatInformation.DefaultFormating);
				linkedTable.LinkedColumnList[j].GeminiColumnId = ((NamedComponent)val).ID;
				SetShortColumnIdAnnotation(val, PushedDataTable.CreateExcelColumnName(j));
				dimension.Attributes.Insert(j, val);
				list.Add(new Tuple<string, string>(tableByID.Name, ((NamedComponent)val).Name));
				base.Sandbox.RegisterImpactCreate(new ObjectPath(new string[4]
				{
					"Tables",
					tableByID.Name,
					"Columns",
					((NamedComponent)val).Name
				}));
				AttributeRelationship val2 = new AttributeRelationship(((NamedComponent)val).ID);
				val2.Name = attributeRelationships.GetNewName(((NamedComponent)val).Name);
				val2.OverrideBehavior = (OverrideBehavior)0;
				attributeRelationships.Add(val2);
				dataTypeDetectionNeeded = true;
			}
			else
			{
				SetShortColumnIdAnnotation(val, PushedDataTable.CreateExcelColumnName(j));
				dimension.Attributes.Move(val, j);
			}
			if (pushedDataInfo.AddedLinkedTableColumnsInfo == null)
			{
				pushedDataInfo.AddedLinkedTableColumnsInfo = new List<Tuple<string, string>>();
			}
			pushedDataInfo.AddedLinkedTableColumnsInfo = pushedDataInfo.AddedLinkedTableColumnsInfo.Union(list);
			DataModelingColumnInfo dataModelingColumnInfo = new DataModelingColumnInfo();
			dataModelingColumnInfo.Name = ((NamedComponent)val).Name;
			dataModelingColumnInfo.DataTypeDetectionNeeded = dataTypeDetectionNeeded;
			pushedDataInfo.ColumnInfoList.Add(dataModelingColumnInfo);
		}
		Dictionary<DataModelingColumn, int> dictionary = new Dictionary<DataModelingColumn, int>();
		for (int k = linkedTable.LinkedColumnList.Count; k < ((ModelComponentCollection)dimension.Attributes).Count; k++)
		{
			if (!IsSpecialColumn(dimension.Attributes[k]))
			{
				DataModelingColumn dataModelingColumn = tableByID.Columns[((NamedComponent)dimension.Attributes[k]).Name];
				dictionary.Add(dataModelingColumn, 0);
				result.AddDeletedColumn(dataModelingColumn.Name);
			}
		}
		List<Relationship> list2 = base.Sandbox.Relationships.DeleteRelationshipInvolving(dictionary.Keys);
		if (list2 != null && list2.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Relationship item in list2)
			{
				DataModelingColumn dataModelingColumn2 = null;
				if (dictionary.TryGetValue(item.FromColumn, out var value))
				{
					dataModelingColumn2 = item.FromColumn;
				}
				else if (dictionary.TryGetValue(item.ToColumn, out value))
				{
					dataModelingColumn2 = item.ToColumn;
				}
				stringBuilder.AppendLine(StorageSR.RelationshipLost(item.FromColumn.Table.Name, item.FromColumn.Name, item.ToColumn.Table.Name, item.ToColumn.Name, dataModelingColumn2.Name, dataModelingColumn2.Table.Name));
			}
			result.WarningMessage = stringBuilder.ToString();
		}
		int count = ((ModelComponentCollection)dimension.Attributes).Count;
		IEnumerable<ColumnRef> columnRefs = dictionary.Keys.Select((DataModelingColumn column) => new ColumnRef(column));
		List<DataModelingHierarchy> list3 = tableByID.Hierarchies.Where((DataModelingHierarchy h) => h.Levels.All((DataModelingHierarchyLevel l) => columnRefs.Contains(l.ColumnRef))).ToList();
		foreach (DataModelingHierarchy item2 in list3)
		{
			item2.RemoveAllLevels();
		}
		var list4 = (from hierarchy in tableByID.Hierarchies.Except(list3)
			from level in hierarchy.Levels
			where columnRefs.Contains(level.ColumnRef)
			select new
			{
				Level = level,
				Hierarchy = hierarchy
			}).ToList();
		foreach (var item3 in list4)
		{
			item3.Hierarchy.RemoveLevel(item3.Level);
		}
		IDataModelingObjectCollection<DataModelingImplicitMeasure> dataModelingObjectCollection = tableByID.Measures.Implicit();
		dataModelingObjectCollection.SuspendUpdate();
		dataModelingObjectCollection.RemoveImplicitMeasuresInvolving(dictionary.Keys);
		dataModelingObjectCollection.ResumeUpdate();
		foreach (DataModelingColumn key in dictionary.Keys)
		{
			base.Sandbox.RegisterImpactDelete(new ObjectPath(new string[4] { "Tables", tableByID.Name, "Columns", key.Name }));
			dimension.Attributes.Remove(key.Id);
		}
		if (((ModelComponentCollection)dimension.Attributes).Count + dictionary.Keys.Count != count)
		{
			throw new StorageException(StorageSR.Error_FailToModifyTableStructure);
		}
		base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
		{
			((MajorObject)SandboxImpl.Database).Update((UpdateOptions)1);
		});
	}

	internal static DimensionAttribute AddRowNumberAttribute(Dimension dim)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		string newName = ((NamedComponentCollection)dim.Attributes).GetNewName(DataModelingColumn.RowNumberColumn);
		DimensionAttribute val = dim.Attributes.Add(newName);
		RowNumberBinding source = new RowNumberBinding();
		DataItem val2 = new DataItem();
		val2.DataType = OleDbType.Integer;
		val2.DataSize = 4;
		val2.Source = (Binding)(object)source;
		val2.NullProcessing = (NullProcessing)1;
		val.KeyColumns.Add(val2);
		val.Type = (AttributeType)237;
		val.OrderBy = (OrderBy)0;
		val.AttributeHierarchyVisible = false;
		val.Usage = (AttributeUsage)1;
		return val;
	}

	private DataTable GetDataTable(DataModelingTable table)
	{
		StringBuilder stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "SELECT "));
		bool flag = false;
		foreach (DataModelingColumnAmo column in table.Columns)
		{
			if (!IsSpecialColumn(column.Attribute))
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "[{0}].[${1}].[{2}], ", ((NamedComponent)SandboxImpl.Cube).Name, table.Name, SandboxNameValidators.EscapeSpecialCharacters(((NamedComponent)column.Attribute).Name)));
				flag = true;
			}
		}
		if (flag)
		{
			stringBuilder.Remove(stringBuilder.Length - 2, 1);
		}
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "FROM [{0}].[${1}]", ((NamedComponent)SandboxImpl.Cube).Name, table.Name));
		string commandText = Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		try
		{
			base.Sandbox.AdomdConnectionManager.Fill(commandText, dataTable);
			return dataTable;
		}
		catch
		{
			DataTable dataTable2 = new DataTable();
			dataTable2.Locale = CultureInfo.InvariantCulture;
			return dataTable2;
		}
	}
}
