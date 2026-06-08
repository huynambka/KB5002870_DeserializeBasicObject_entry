using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.BackEnd.Helpers;
using Microsoft.AnalysisServices.Tabular;
using Microsoft.AnalysisServices.Tabular.DataRefresh;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingTabularModel : IDatabaseModel, IDisposable
{
	private DataModelingSandboxTabular dataConnection;

	private Model model;

	private DataModelingTableCollectionTabular tableCollection;

	private bool disposed;

	public string Name
	{
		get
		{
			if (model != null)
			{
				return ((NamedMetadataObject)model).Name;
			}
			return null;
		}
	}

	public string Id
	{
		get
		{
			if (model != null)
			{
				return ((NamedMetadataObject)model).Name;
			}
			return null;
		}
	}

	internal DataModelingSandbox DataConnection => dataConnection.Sandbox;

	public IDataModelingTableCollection Tables => tableCollection;

	internal DataModelingTabularModel(DataModelingSandboxTabular dataConnection)
	{
		this.dataConnection = dataConnection;
		if (this.dataConnection.Database.Model == null)
		{
			throw new NotSupportedException();
		}
		model = this.dataConnection.Database.Model;
		tableCollection = new DataModelingTableCollectionTabular(dataConnection);
	}

	public IEnumerable<XmlaWarning> ProcessTable(IDataTable relationalDataTable, string dataSourceID, OutOfLineBindingData oolData)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if (oolData != null)
		{
			OverrideCollection[] array = (OverrideCollection[])(object)new OverrideCollection[1];
			OverrideCollection val = new OverrideCollection();
			val.Scope = (MetadataObject)(object)model;
			ICollection<DataSourceOverride> dataSources = val.DataSources;
			ProviderDataSourceOverride val2 = new ProviderDataSourceOverride();
			_003F val3 = val2;
			DataSource obj = ((NamedMetadataObjectCollection<DataSource, Model>)(object)model.DataSources)[dataSourceID];
			((ProviderDataSourceOverride)val3).OriginalObject = (ProviderDataSource)(object)((obj is ProviderDataSource) ? obj : null);
			val2.ConnectionString = ((object)oolData.SecureConnectionString).ToString();
			dataSources.Add((DataSourceOverride)(object)val2);
			array[0] = val;
			OverrideCollection[] array2 = array;
			((NamedMetadataObjectCollection<Table, Model>)(object)model.Tables)[relationalDataTable.FriendlyName].Refresh((RefreshType)1, (ICollection<OverrideCollection>)array2);
		}
		else
		{
			((NamedMetadataObjectCollection<Table, Model>)(object)model.Tables)[relationalDataTable.FriendlyName].Refresh((RefreshType)1);
		}
		try
		{
			model.SaveChanges();
		}
		catch
		{
			model.UndoLocalChanges();
			throw;
		}
		return null;
	}

	public string ImportTable(DataModelingDataSource ds, IDataTable relationalDataTable, bool createOdataAnnotations)
	{
		DataTable modelingDataTable = relationalDataTable.ModelingDataTable;
		if (ds is DataModelingDataSourceTabular { TabularDataSource: var tabularDataSource })
		{
			Table val = CreateTable(tabularDataSource, modelingDataTable, relationalDataTable, createOdataAnnotations);
			PrepareAnnotations(ds, val, modelingDataTable, relationalDataTable);
			try
			{
				((MetadataObject)val).Model.SaveChanges();
			}
			catch
			{
				if (val != null && ((MetadataObject)val).Model != null)
				{
					((MetadataObject)val).Model.UndoLocalChanges();
				}
				throw;
			}
			return ((NamedMetadataObject)val).Name;
		}
		throw new InvalidOperationException("Cannot perform tabular functions on non-tabular model.");
	}

	public void RollBackImport(string tableName)
	{
		((NamedMetadataObjectCollection<Table, Model>)(object)model.Tables).Remove(tableName);
	}

	private Table CreateTable(DataSource dataSource, DataTable table, IDataTable dataTable, bool createOdataAnnotations)
	{
		string friendlyName = dataTable.FriendlyName;
		if (table == null)
		{
			return null;
		}
		Table val = AddTable(dataSource, friendlyName, dataTable);
		((MetadataObjectCollection<Table, Model>)(object)model.Tables).Add(val);
		DataModelingTableTabular modelingTable = tableCollection.Add(val);
		CreateColumns(modelingTable, table, dataTable, dataConnection.Sandbox.ClientCompatLevel, createOdataAnnotations);
		return val;
	}

	private Table AddTable(DataSource dataSource, string tableName, IDataTable dataTable)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		Table val = new Table();
		((NamedMetadataObject)val).Name = tableName;
		Partition val2 = new Partition();
		QueryPartitionSource val3 = new QueryPartitionSource();
		val3.DataSource = dataSource;
		val3.Query = (string.IsNullOrEmpty(dataTable.NamedQuery) ? dataTable.SqlQuery : dataTable.NamedQuery);
		val2.Source = (PartitionSource)(object)val3;
		((NamedMetadataObject)val2).Name = tableName;
		val2.Mode = (ModeType)2;
		val2.DataView = (DataViewType)0;
		Partition val4 = val2;
		((MetadataObjectCollection<Partition, Table>)(object)val.Partitions).Add(val4);
		return val;
	}

	private static void CreateColumns(DataModelingTableTabular modelingTable, DataTable schemaTable, IDataTable relationDataTable, int selectedClientCompatLevel, bool createOdataAnnotations)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		Dictionary<string, IDataModelingColumn> dataColumns = GetDataColumns(relationDataTable);
		int num = 0;
		foreach (DataColumn column in schemaTable.Columns)
		{
			string newName = modelingTable.Columns.GetNewName(column.Caption);
			IDataModelingColumn dataModelingColumn = dataColumns[column.ColumnName];
			DataColumn val = new DataColumn();
			((NamedMetadataObject)val).Name = newName;
			val.SourceColumn = column.ColumnName;
			((Column)val).SourceProviderType = ((RelationalDataColumn)dataModelingColumn).SourceDataType;
			Column val2 = (Column)(object)val;
			if (DataModelingSandbox.IsCalledFromExcel)
			{
				DataModelingUtility.SetColumnBindingForExcel(val2, column);
			}
			else
			{
				DataModelingUtility.SetColumnBinding(val2, column, dataModelingColumn, selectedClientCompatLevel, isEdit: false);
			}
			FormatInformation defaultFormatInformationByType = FormattingUtils.GetDefaultFormatInformationByType(DataModelingColumn.OleDbTypeToBasicDataType(dataModelingColumn.DataType));
			val2.FormatString = defaultFormatInformationByType.FormatStringForCaptions;
			FormatInformation.WriteToAnnotation<Column>((NamedMetadataObjectCollection<Annotation, Column>)(object)val2.Annotations, defaultFormatInformationByType);
			if (createOdataAnnotations)
			{
				PushedDataTableImplTabular.SetShortColumnIdAnnotation(val2, PushedDataTable.CreateExcelColumnName(num++));
			}
			((MetadataObjectCollection<Column, Table>)(object)modelingTable.Table.Columns).Add(val2);
			modelingTable.Columns.Add(new DataModelingColumnTabular(modelingTable, val2));
		}
	}

	private static Dictionary<string, IDataModelingColumn> GetDataColumns(IDataTable relationalDataTable)
	{
		Dictionary<string, IDataModelingColumn> dictionary = new Dictionary<string, IDataModelingColumn>();
		foreach (IDataModelingColumn column in relationalDataTable.Columns)
		{
			dictionary[column.Name] = column;
		}
		return dictionary;
	}

	private static string RemoveInvalidCharacters(string originalName)
	{
		return Regex.Replace(originalName, "(\\.|,|;|'|`|:|/|\\\\|\\*|\\||\\?|\\x22|&|%|\\$|!|\\+|=|\\(|\\)|\\[|\\]|\\{|\\}|\\<|\\>)", string.Empty);
	}

	private static void PrepareAnnotations(DataModelingDataSource ds, Table table, DataTable dataTable, IDataTable relationalDataTable)
	{
		if (string.IsNullOrEmpty(relationalDataTable.NamedQuery))
		{
			relationalDataTable.NamedQuery = relationalDataTable.SqlQuery;
		}
		if (!relationalDataTable.IsFilterEnabled)
		{
			DataModelingTableTabular.SetExtendedProperty(table, DataWarehouseUtilities.ExtendedProperty.DbSchemaName, relationalDataTable.SchemaName);
			DataModelingTableTabular.SetExtendedProperty(table, DataWarehouseUtilities.ExtendedProperty.DbTableName, relationalDataTable.TableName);
		}
		else if (string.IsNullOrEmpty(relationalDataTable.NamedQuery))
		{
			DataModelingTableTabular.SetExtendedProperty(table, DataWarehouseUtilities.ExtendedProperty.QueryDefinition, relationalDataTable.SqlQuery);
			DataModelingTableTabular.SetExtendedProperty(table, DataWarehouseUtilities.ExtendedProperty.DbTableName, relationalDataTable.TableName);
		}
		else
		{
			DataModelingTableTabular.SetExtendedProperty(table, DataWarehouseUtilities.ExtendedProperty.QueryDefinition, relationalDataTable.NamedQuery);
			DataModelingTableTabular.SetExtendedProperty(table, DataWarehouseUtilities.ExtendedProperty.DbTableName, relationalDataTable.TableName);
			if (!string.IsNullOrEmpty(relationalDataTable.SchemaName))
			{
				DataModelingTableTabular.SetExtendedProperty(table, DataWarehouseUtilities.ExtendedProperty.DbSchemaName, relationalDataTable.SchemaName);
			}
		}
		if (StorageUtility.GetDataSourceType(DataModelingSandbox.GetAnnotationFromDataSource(ds)) == DataSourceType.AnalysisServices)
		{
			string value = (relationalDataTable.ImportMeasuresAsText ? "True" : "False");
			DataModelingTableTabular.SetExtendedProperty(table, DataWarehouseUtilities.ExtendedProperty.ImportMeasuresAsText, value);
		}
		if (!string.IsNullOrEmpty(relationalDataTable.QueryEditorSerialization))
		{
			((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Annotations).SetAnnotationValue<Table>("QueryEditorSerialization", StorageUtility.PrepareAnnotationContent(relationalDataTable.QueryEditorSerialization, "QueryEditorSerialization"));
		}
		if (!string.IsNullOrEmpty(relationalDataTable.TableWidgetSerialization))
		{
			((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Annotations).SetAnnotationValue<Table>("TableWidgetSerialization", StorageUtility.PrepareAnnotationContent(relationalDataTable.TableWidgetSerialization, "TableWidgetSerialization"));
		}
		Partition val = ((MetadataObjectCollection<Partition, Table>)(object)table.Partitions)[0];
		if (!string.IsNullOrEmpty(relationalDataTable.QueryEditorSerialization))
		{
			((NamedMetadataObjectCollection<Annotation, Partition>)(object)val.Annotations).SetAnnotationValue<Partition>("QueryEditorSerialization", StorageUtility.PrepareAnnotationContent(relationalDataTable.QueryEditorSerialization, "QueryEditorSerialization"));
		}
		if (!string.IsNullOrEmpty(relationalDataTable.TableWidgetSerialization))
		{
			((NamedMetadataObjectCollection<Annotation, Partition>)(object)val.Annotations).SetAnnotationValue<Partition>("TableWidgetSerialization", StorageUtility.PrepareAnnotationContent(relationalDataTable.TableWidgetSerialization, "TableWidgetSerialization"));
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				model = null;
				dataConnection = null;
				tableCollection = null;
			}
			disposed = true;
		}
	}
}
