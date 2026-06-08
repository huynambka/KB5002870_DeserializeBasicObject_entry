using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.Core;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingCube : IDatabaseModel, IDisposable
{
	public const string DEFAULT_MEASURE_PREFIX = "__XL_Count ";

	private DataModelingSandbox dataConnection;

	private DataModelingSandboxAmo dataConnectionImpl;

	private Cube cube;

	private DataSourceView dataSourceView;

	private bool disposed;

	private static string processTableXML = "<Batch xmlns=\"{0}\"> {1}<Process xmlns=\"{0}\"> <Type>ProcessFull</Type>  <Object>  <DatabaseID>{2}</DatabaseID>  <DimensionID>{3}</DimensionID>  </Object>  </Process> </Batch>";

	public string Name
	{
		get
		{
			if (cube != null)
			{
				return ((NamedComponent)cube).Name;
			}
			return null;
		}
	}

	public string Id
	{
		get
		{
			if (cube != null)
			{
				return ((NamedComponent)cube).ID;
			}
			return null;
		}
	}

	public string DataSourceConnectionString
	{
		get
		{
			if (cube != null)
			{
				return cube.DataSource.ConnectionString;
			}
			return null;
		}
	}

	public string DataSourceName
	{
		get
		{
			if (cube != null)
			{
				return ((NamedComponent)cube.DataSource).Name;
			}
			return null;
		}
	}

	internal DataModelingSandbox DataConnection => dataConnection;

	internal CubeDimensionCollection Dimensions
	{
		get
		{
			if (cube != null)
			{
				return cube.Dimensions;
			}
			return null;
		}
	}

	internal MeasureGroupCollection MeasureGroups
	{
		get
		{
			if (cube != null)
			{
				return cube.MeasureGroups;
			}
			return null;
		}
	}

	internal DataModelingCube(DataModelingSandboxAmo dataConnectionImpl)
	{
		this.dataConnectionImpl = dataConnectionImpl;
		dataConnection = dataConnectionImpl.Sandbox;
		Util.DebugVerify(dataConnection != null, "Sandbox Object cannot be empty or null");
		Util.DebugVerify(this.dataConnectionImpl.Database != null, "Database is not found in the data source");
		Util.DebugVerify(this.dataConnectionImpl.Database.Cubes != null, "Cubes are missing in the database");
		if (((ModelComponentCollection)this.dataConnectionImpl.Database.Cubes).Count > 0)
		{
			cube = this.dataConnectionImpl.Database.Cubes[0];
		}
		if (((ModelComponentCollection)this.dataConnectionImpl.Database.DataSourceViews).Count > 0)
		{
			dataSourceView = this.dataConnectionImpl.Database.DataSourceViews[0];
		}
	}

	public IEnumerable<XmlaWarning> ProcessTable(IDataTable relationalDataTable, string dataSourceID, OutOfLineBindingData oolData)
	{
		SqlSecureString outOfLineBinding = dataConnectionImpl.GetOutOfLineBinding(dataSourceID, relationalDataTable.FriendlyName, withPartition: true);
		StringBuilder errorMsg = new StringBuilder();
		int errorCode = 0;
		string tableIDFromName = dataConnection.GetTableIDFromName(relationalDataTable.FriendlyName);
		string text = string.Format(CultureInfo.InvariantCulture, processTableXML, "http://schemas.microsoft.com/analysisservices/2003/engine", Convert.ToString(outOfLineBinding, CultureInfo.InvariantCulture), dataConnection.GetDatabaseID(), tableIDFromName);
		XmlaResultCollection val = ((Server)cube.ParentServer).Execute(text);
		((MajorObject)dataConnectionImpl.Database.Dimensions[tableIDFromName]).Refresh(true);
		if (IsProcessCancelled(val, ref errorMsg, ref errorCode))
		{
			throw new StorageException(Convert.ToString(errorMsg, CultureInfo.InvariantCulture), errorCode);
		}
		Exception exception = null;
		IEnumerable<XmlaWarning> result = DataModelingSandbox.ParseXmlaResultCollection(val, out exception);
		if (exception != null)
		{
			throw exception;
		}
		return result;
	}

	internal void ImportTable(DataSource dataSource, IDataTable relationalDataTable)
	{
		ImportTable(dataSource, relationalDataTable, createOdataAnnotations: false);
	}

	public string ImportTable(DataModelingDataSource ds, IDataTable relationalDataTable, bool createOdataAnnotations)
	{
		Dimension val = ImportTable(((DataModelingDataSourceAmo)ds).AMODataSource, relationalDataTable, createOdataAnnotations);
		return ((NamedComponent)val).Name;
	}

	private Dimension ImportTable(DataSource dataSource, IDataTable relationalDataTable, bool createOdataAnnotations)
	{
		string text = "_" + Guid.NewGuid().ToString();
		int val = 100 - text.Length;
		string text2 = relationalDataTable.FriendlyName.Substring(0, Math.Min(val, relationalDataTable.FriendlyName.Length));
		string identifier = text2 + "_" + Guid.NewGuid().ToString();
		DataTable modelingDataTable = relationalDataTable.ModelingDataTable;
		AddTableToDSV(relationalDataTable, dataSourceView, modelingDataTable, identifier);
		PrepareTableExtendedProperties(dataSource, dataSourceView, modelingDataTable, relationalDataTable);
		Dimension val2 = CreateDimension(dataSourceView, modelingDataTable, relationalDataTable, identifier, createOdataAnnotations);
		CreateMeasureGroup(modelingDataTable, val2, relationalDataTable, ((NamedComponent)dataSource).ID, identifier);
		return val2;
	}

	private MeasureGroup CreateMeasureGroup(DataTable table, Dimension dim, IDataTable relationalDataTable, string dataSourceID, string identifier)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		if (table == null)
		{
			return null;
		}
		DataColumn keyColumn = GetKeyColumn(table);
		MeasureGroup val = AddMeasureGroup(relationalDataTable.FriendlyName, identifier);
		val.ErrorConfiguration = new ErrorConfiguration();
		val.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
		val.ErrorConfiguration.NullKeyNotAllowed = (ErrorOption)2;
		val.ErrorConfiguration.KeyDuplicate = (ErrorOption)2;
		Measure val2 = AddDefaultMeasure(val);
		val2.Source = GetBindableDataItem(table.TableName);
		val2.Visible = false;
		AddDimensionToMeasureGroup(cube, dim, val, relationalDataTable.FriendlyName, keyColumn);
		Partition val3 = val.Partitions.Add(relationalDataTable.FriendlyName, identifier);
		val3.StorageMode = (StorageMode)3;
		val3.DirectQueryUsage = (DirectQueryUsage)0;
		val3.ErrorConfiguration = new ErrorConfiguration();
		val3.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
		val3.ErrorConfiguration.NullKeyNotAllowed = (ErrorOption)2;
		val3.ErrorConfiguration.KeyDuplicate = (ErrorOption)2;
		if (string.IsNullOrEmpty(relationalDataTable.NamedQuery))
		{
			val3.Source = (TabularBinding)new TableBinding(dataSourceID, relationalDataTable.SchemaName, relationalDataTable.TableName);
		}
		else
		{
			val3.Source = (TabularBinding)new QueryBinding(dataSourceID, relationalDataTable.NamedQuery);
		}
		((ModelComponent)val3).Annotations.Add("IsQueryEditorUsed", Convert.ToString(relationalDataTable.IsQueryEditorUsed, CultureInfo.InvariantCulture));
		((ModelComponent)val3).Annotations.Add("QueryEditorSerialization", StorageUtility.PrepareAnnotationContent(relationalDataTable.QueryEditorSerialization, "QueryEditorSerialization"));
		((ModelComponent)val3).Annotations.Add("TableWidgetSerialization", StorageUtility.PrepareAnnotationContent(relationalDataTable.TableWidgetSerialization, "TableWidgetSerialization"));
		return val;
	}

	private MeasureGroup AddMeasureGroup(string measureGroupName, string identifier)
	{
		string newName = ((NamedComponentCollection)cube.MeasureGroups).GetNewName(measureGroupName);
		string newID = ((NamedComponentCollection)cube.MeasureGroups).GetNewID(identifier);
		MeasureGroup val = cube.MeasureGroups.Add(newName, newID);
		val.StorageMode = (StorageMode)3;
		return val;
	}

	internal static Measure AddDefaultMeasure(MeasureGroup mg)
	{
		CreateDefaultMeasureNameAndID(mg, ((NamedComponent)mg).Name, out var measureName, out var measureID);
		Measure val = mg.Measures.Add(measureName, measureID);
		val.AggregateFunction = (AggregationFunction)1;
		val.Visible = false;
		return val;
	}

	internal static void CreateDefaultMeasureNameAndID(MeasureGroup mg, string tableName, out string measureName, out string measureID)
	{
		string text = "__XL_Count " + tableName;
		measureName = ((NamedComponentCollection)mg.Measures).GetNewName(text);
		measureID = ((NamedComponent)mg).ID;
	}

	internal static DataItem GetBindableDataItem(string tableName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		RowBinding val = new RowBinding();
		val.TableID = tableName;
		DataItem val2 = new DataItem();
		val2.DataType = OleDbType.BigInt;
		val2.DataSize = 8;
		val2.Source = (Binding)(object)val;
		return val2;
	}

	internal static void AddDimensionToMeasureGroup(Cube cube, Dimension dim, MeasureGroup mg, string tableName, DataColumn keyColumn)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		CubeDimension val = cube.Dimensions.Add(((NamedComponent)dim).ID);
		DegenerateMeasureGroupDimension val2 = new DegenerateMeasureGroupDimension(((NamedComponent)val).ID);
		val2.ShareDimensionStorage = (StorageSharingMode)1;
		mg.Dimensions.Add((MeasureGroupDimension)(object)val2);
		DimensionAttribute keyAttribute = val.Dimension.KeyAttribute;
		MeasureGroupAttribute val3 = ((RegularMeasureGroupDimension)val2).Attributes.Add(((NamedComponent)keyAttribute).ID);
		val3.Type = (MeasureGroupAttributeType)1;
		OleDbType oleDbType = ((keyColumn != null && (int)keyAttribute.Type != 237) ? OleDbTypeConverter.GetRestrictedOleDbType(keyColumn.DataType) : OleDbType.Integer);
		val3.KeyColumns.Add(new DataItem(tableName, ((NamedComponent)keyAttribute).Name, oleDbType));
	}

	public void RollBackImport(string tableFriendlyName)
	{
		DataSourceView val = dataSourceView;
		if (val != null && cube != null)
		{
			string iD = ((NamedComponent)val.Parent.Dimensions.GetByName(tableFriendlyName)).ID;
			if (((ModelComponentCollection)cube.Dimensions).Count == 1)
			{
				((ModelComponentCollection)val.Parent.Cubes).RemoveAt(0);
			}
			else
			{
				cube.MeasureGroups.Remove(iD);
				cube.Dimensions.Remove(iD);
			}
			if (val.Parent != null && val.Parent.Dimensions != null && val.Parent.Dimensions.Contains(iD))
			{
				val.Parent.Dimensions.Remove(iD);
			}
			if (val.Schema != null && val.Schema.Tables != null && val.Schema.Tables.Contains(iD))
			{
				val.Schema.Tables.Remove(iD);
			}
		}
	}

	private Dimension CreateDimension(DataSourceView dsv, DataTable table, IDataTable dataTable, string identifier, bool createOdataAnnotations)
	{
		if (table == null)
		{
			return null;
		}
		Dimension val = AddDimension(dsv, dataTable.FriendlyName, dataTable, identifier);
		PrepareAttributes(val, table, dataTable, dataConnection.ClientCompatLevel, createOdataAnnotations);
		AddRelationshipsXl(val);
		return val;
	}

	private static DataColumn GetKeyColumn(DataTable table)
	{
		DataColumn[] primaryKey = table.PrimaryKey;
		if (primaryKey == null || primaryKey.Length == 0)
		{
			return null;
		}
		if (primaryKey.Length > 1)
		{
			return null;
		}
		return primaryKey[0];
	}

	private static Dimension AddDimension(DataSourceView dsv, string dimensionName, IDataTable dataTable, string identifier)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		string newName = ((NamedComponentCollection)dsv.Parent.Dimensions).GetNewName(dimensionName);
		string newID = ((NamedComponentCollection)dsv.Parent.Dimensions).GetNewID(identifier);
		Dimension val = dsv.Parent.Dimensions.Add(newName, newID);
		val.Source = (Binding)new DataSourceViewBinding(((NamedComponent)dsv).ID);
		val.StorageMode = (DimensionStorageMode)2;
		val.ErrorConfiguration = new ErrorConfiguration();
		((ModelComponent)val).Annotations.Add("IsQueryEditorUsed", Convert.ToString(dataTable.IsQueryEditorUsed, CultureInfo.InvariantCulture));
		((ModelComponent)val).Annotations.Add("QueryEditorSerialization", StorageUtility.PrepareAnnotationContent(dataTable.QueryEditorSerialization, "QueryEditorSerialization"));
		((ModelComponent)val).Annotations.Add("TableWidgetSerialization", StorageUtility.PrepareAnnotationContent(dataTable.TableWidgetSerialization, "TableWidgetSerialization"));
		val.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
		val.ErrorConfiguration.NullKeyNotAllowed = (ErrorOption)2;
		val.ErrorConfiguration.KeyDuplicate = (ErrorOption)2;
		val.UnknownMember = (UnknownMemberBehavior)3;
		val.UnknownMemberName = null;
		return val;
	}

	private static void PrepareAttributes(Dimension dim, DataTable table, IDataTable relationDataTable, int selectedClientCompatLevel, bool createOdataAnnotations)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		AddRowNumberAttribute(table, dim);
		Dictionary<string, IDataModelingColumn> dataColumns = GetDataColumns(relationDataTable);
		int num = 0;
		foreach (DataColumn column in table.Columns)
		{
			string newAttributeName = GetNewAttributeName(dim.Attributes, column.Caption);
			string newAttributeID = GetNewAttributeID(dim.Attributes, column.ColumnName);
			DataWarehouseUtilities.SetProperty(column, DataWarehouseUtilities.ExtendedProperty.FriendlyName, newAttributeID);
			DimensionAttribute val = dim.Attributes.Add(newAttributeName, newAttributeID);
			IDataModelingColumn dataModelingColumn = dataColumns[column.ColumnName];
			if (DataModelingSandbox.IsCalledFromExcel)
			{
				ColumnBinding val2 = new ColumnBinding();
				val2.TableID = column.Table.TableName;
				val2.ColumnID = column.ColumnName;
				bool currencyType = dataModelingColumn.DataType == OleDbType.Currency;
				val.KeyColumns.Add(DataModelingUtility.CreateBindingForExcel(column, val2, currencyType));
			}
			else
			{
				val.KeyColumns.Add(DataModelingUtility.CreateBinding(column, dataModelingColumn, selectedClientCompatLevel, isEdit: false));
			}
			val.OrderBy = (OrderBy)0;
			FormatInformation defaultFormatInformationByType = FormattingUtils.GetDefaultFormatInformationByType(DataModelingColumn.OleDbTypeToBasicDataType(dataModelingColumn.DataType));
			val.FormatString = defaultFormatInformationByType.FormatStringForCaptions;
			FormatInformation.WriteToAnnotation(((ModelComponent)val).Annotations, defaultFormatInformationByType);
			if (createOdataAnnotations)
			{
				PushedDataTableImplAmo.SetShortColumnIdAnnotation(val, PushedDataTable.CreateExcelColumnName(num++));
			}
		}
	}

	internal static Dictionary<string, IDataModelingColumn> GetDataColumns(IDataTable relationalDataTable)
	{
		Dictionary<string, IDataModelingColumn> dictionary = new Dictionary<string, IDataModelingColumn>();
		foreach (IDataModelingColumn column in relationalDataTable.Columns)
		{
			dictionary[column.Name] = column;
		}
		return dictionary;
	}

	internal static string RemoveInvalidCharacters(string originalName)
	{
		return Regex.Replace(originalName, "(\\.|,|;|'|`|:|/|\\\\|\\*|\\||\\?|\\x22|&|%|\\$|!|\\+|=|\\(|\\)|\\[|\\]|\\{|\\}|\\<|\\>)", string.Empty);
	}

	internal static string GetNewAttributeID(DimensionAttributeCollection attributes, string originalName)
	{
		return ((NamedComponentCollection)attributes).GetNewID(RemoveInvalidCharacters(originalName));
	}

	internal static string GetNewAttributeName(DimensionAttributeCollection attributes, string originalName)
	{
		return ((NamedComponentCollection)attributes).GetNewName(Utils.GetSyntacticallyValidName(originalName, typeof(DimensionAttribute), (ModelType)1, 1103));
	}

	internal static DimensionAttribute AddRowNumberAttribute(DataTable table, Dimension dim)
	{
		string text = "__XL_RowNumber";
		if (table.Columns.Contains(text))
		{
			int num = 0;
			do
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", "__XL_RowNumber", num++);
			}
			while (!table.Columns.Contains(text));
		}
		return AddRowNumberAttribute(text, dim);
	}

	internal static DimensionAttribute AddRowNumberAttribute(string rowNumberAttributeName, Dimension dim)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		DimensionAttribute val = dim.Attributes.Add(rowNumberAttributeName);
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

	internal void AddRelationships(Dimension dim)
	{
		DataModelingUtility.AddRelationships(dim, DataConnection.DatabaseCompatibilityLevel);
	}

	internal static void AddRelationshipsXl(Dimension dim)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		DimensionAttribute keyAttribute = dim.KeyAttribute;
		DimensionAttribute val = null;
		if ((int)keyAttribute.Type != 237)
		{
			foreach (DimensionAttribute item in (ModelComponentCollection)dim.Attributes)
			{
				DimensionAttribute val2 = item;
				if ((int)val2.Type == 237)
				{
					val = val2;
					AttributeRelationship val3 = new AttributeRelationship(((NamedComponent)val).ID);
					val3.Cardinality = (Cardinality)1;
					val3.Name = Utils.GetSyntacticallyValidName(keyAttribute.AttributeRelationships.GetNewName(((NamedComponent)val).Name), typeof(AttributeRelationship), (ModelType)1, 1103);
					val3.OverrideBehavior = (OverrideBehavior)0;
					keyAttribute.AttributeRelationships.Add(val3);
					break;
				}
			}
		}
		else
		{
			val = keyAttribute;
		}
		foreach (DimensionAttribute item2 in (ModelComponentCollection)dim.Attributes)
		{
			DimensionAttribute val4 = item2;
			if ((int)val4.Type != 237 && !string.Equals(((NamedComponent)val4).ID, ((NamedComponent)keyAttribute).ID, StringComparison.OrdinalIgnoreCase))
			{
				AttributeRelationship val5 = new AttributeRelationship(((NamedComponent)val4).ID);
				val5.Cardinality = (Cardinality)0;
				val5.Name = Utils.GetSyntacticallyValidName(keyAttribute.AttributeRelationships.GetNewName(((NamedComponent)val4).Name), typeof(AttributeRelationship), (ModelType)1, 1103);
				val5.OverrideBehavior = (OverrideBehavior)0;
				val.AttributeRelationships.Add(val5);
			}
		}
	}

	internal static DataItem CreateBinding(DataColumn column, ColumnBinding columnBinding, bool currencyType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		if (column == null)
		{
			return null;
		}
		DataItem val = new DataItem();
		if (currencyType)
		{
			val.DataType = OleDbType.Currency;
		}
		else
		{
			val.DataType = StorageUtility.GetModelDataType(column.DataType);
		}
		if ((column.MaxLength == -1 || column.MaxLength > 32766) && column.DataType == typeof(string))
		{
			column.MaxLength = 32766;
		}
		if (column.DataType == typeof(object) || column.DataType == typeof(byte[]))
		{
			val.DataSize = 67108864;
		}
		else
		{
			val.DataSize = column.MaxLength;
		}
		val.Source = (Binding)(object)columnBinding;
		val.NullProcessing = (NullProcessing)0;
		val.InvalidXmlCharacters = (InvalidXmlCharacters)1;
		return val;
	}

	internal static void AddTableToDSV(IDataTable table, DataSourceView dsv, DataTable dataTable, string identifier)
	{
		PrepareColumnExtendedProperties(dataTable);
		try
		{
			dataTable.TableName = identifier;
			if (string.IsNullOrEmpty(table.NamedQuery))
			{
				table.NamedQuery = table.SqlQuery;
			}
			dsv.Schema.Tables.Add(dataTable);
		}
		catch (DuplicateNameException innerException)
		{
			throw new StorageException(StorageSR.DuplicateNameInDSV, innerException);
		}
	}

	private static bool IsDataTableSame(DataTable dsvDataTable, DataTable inputDataTable)
	{
		if (dsvDataTable == null || inputDataTable == null)
		{
			return false;
		}
		if (inputDataTable.Columns.Count > dsvDataTable.Columns.Count)
		{
			return false;
		}
		foreach (DataColumn column in inputDataTable.Columns)
		{
			if (!dsvDataTable.Columns.Contains(column.ColumnName))
			{
				return false;
			}
			DataColumn dataColumn2 = dsvDataTable.Columns[column.ColumnName];
			if (!string.Equals(dataColumn2.Caption, column.Caption, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (dataColumn2.DataType != column.DataType)
			{
				return false;
			}
		}
		return true;
	}

	private static void PrepareColumnExtendedProperties(DataTable table)
	{
		if (table == null || table.Columns.Count == 0)
		{
			return;
		}
		foreach (DataColumn column in table.Columns)
		{
			DataWarehouseUtilities.SetProperty(column, DataWarehouseUtilities.ExtendedProperty.DbColumnName, column.ColumnName);
		}
	}

	internal static void PrepareTableExtendedProperties(DataSource ds, DataSourceView dsv, DataTable table, IDataTable dataTable)
	{
		if (dataTable.DataTableType == TableType.Table)
		{
			DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.TableType, "Table");
		}
		else
		{
			DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.TableType, "View");
		}
		if (!dataTable.IsFilterEnabled)
		{
			DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.DbSchemaName, dataTable.SchemaName);
			DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.DbTableName, dataTable.TableName);
			DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.FriendlyName, dataTable.FriendlyName);
		}
		else
		{
			if (string.IsNullOrEmpty(dataTable.NamedQuery))
			{
				DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.Description, table.TableName);
				DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.QueryDefinition, dataTable.SqlQuery);
				DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.DbTableName, dataTable.TableName);
			}
			else
			{
				DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.Description, dataTable.FriendlyName);
				DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.QueryDefinition, dataTable.NamedQuery);
				DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.DbTableName, dataTable.TableName);
				if (!string.IsNullOrEmpty(dataTable.SchemaName))
				{
					DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.DbSchemaName, dataTable.SchemaName);
				}
			}
			DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.IsLogical, "True");
			DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.FriendlyName, dataTable.FriendlyName);
		}
		if (StorageUtility.GetDataSourceType(DataModelingSandbox.GetAnnotationFromDataSource(ds)) == DataSourceType.AnalysisServices)
		{
			string value = (dataTable.ImportMeasuresAsText ? "True" : "False");
			DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.ImportMeasuresAsText, value);
		}
		if (!string.Equals(((NamedComponent)ds).ID, dsv.DataSourceID, StringComparison.OrdinalIgnoreCase))
		{
			DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.DataSourceID, ((NamedComponent)ds).ID);
		}
	}

	private static bool IsProcessCancelled(XmlaResultCollection results, ref StringBuilder errorMsg, ref int errorCode)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		string text = string.Empty;
		foreach (XmlaResult item in (IEnumerable)results)
		{
			XmlaResult val = item;
			foreach (XmlaMessage item2 in (IEnumerable)val.Messages)
			{
				XmlaMessage val2 = item2;
				if (val2 is XmlaError)
				{
					if (((XmlaError)((val2 is XmlaError) ? val2 : null)).ErrorCode != -1055784828)
					{
						return false;
					}
					if ((val2 is XmlaError || val2 is XmlaWarning) && string.IsNullOrEmpty(text))
					{
						text = val2.Description;
					}
					continue;
				}
				return false;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			errorMsg.Append(text + Environment.NewLine);
			errorCode = -1055784828;
			return true;
		}
		return false;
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
				cube = null;
				dataConnection = null;
			}
			disposed = true;
		}
	}
}
