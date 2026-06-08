using System;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingUtility
{
	private const string SQL_QUERY_MODE = "SQLQueryMode";

	internal static bool IsConnectionFound(string catalogName, string connStr)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		string text = connStr + string.Format(CultureInfo.InvariantCulture, ";{0}={1};Protocol Format=XML;ResponseEncoding=UTF-16;", "Initial Catalog", catalogName);
		try
		{
			AdomdConnection val = new AdomdConnection(text);
			try
			{
				val.Open();
				AdomdRestrictionCollection val2 = new AdomdRestrictionCollection();
				val2.Add("SESSION_USER_NAME", (object)GetUserName());
				val2.Add("SESSION_CURRENT_DATABASE", (object)catalogName);
				DataSet schemaDataSet = val.GetSchemaDataSet("DISCOVER_SESSIONS", val2);
				if (schemaDataSet == null || schemaDataSet.Tables == null || schemaDataSet.Tables.Count == 0)
				{
					return false;
				}
				DataTable dataTable = schemaDataSet.Tables[0];
				foreach (DataRow row in dataTable.Rows)
				{
					string text2 = Convert.ToString(row["SESSION_CONNECTION_ID"], CultureInfo.InvariantCulture);
					val2 = new AdomdRestrictionCollection();
					val2.Add("CONNECTION_ID", (object)text2);
					schemaDataSet = val.GetSchemaDataSet("DISCOVER_CONNECTIONS", val2);
					if (schemaDataSet == null || schemaDataSet.Tables.Count == 0)
					{
						continue;
					}
					foreach (DataRow row2 in schemaDataSet.Tables[0].Rows)
					{
						string a = Convert.ToString(row2["CONNECTION_HOST_APPLICATION"], CultureInfo.InvariantCulture);
						if (string.Equals(a, "PowerPivot Modeler", StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
					}
				}
				return false;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (AdomdConnectionException)
		{
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static string GetUserName()
	{
		if (!string.IsNullOrEmpty(Environment.UserDomainName))
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", Environment.UserDomainName, Environment.UserName);
		}
		return Environment.UserName;
	}

	public static string GetServerLevelConnectionString(string serverName, CultureInfo currentUICulture, bool skipQueryMode)
	{
		OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder();
		oleDbConnectionStringBuilder.Provider = "MSOLAP";
		if (!skipQueryMode)
		{
			oleDbConnectionStringBuilder.Add("SQLQueryMode", "DataKeys");
		}
		oleDbConnectionStringBuilder.Add("Locale Identifier", currentUICulture.LCID);
		oleDbConnectionStringBuilder.DataSource = serverName;
		return oleDbConnectionStringBuilder.ToString();
	}

	public static string GetConnectionStringWithCatalogInfo(string connectionString, string databaseName)
	{
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(connectionString);
		AppendCatalogInfo(connectionStringBuilder, databaseName);
		return connectionStringBuilder.ToString();
	}

	internal static void AppendCatalogInfo(ConnectionStringBuilder connectionStringBuilder, string databaseName)
	{
		connectionStringBuilder.AddParameter("Initial Catalog", databaseName);
	}

	internal static string GetConnectionStringWithoutQueryMode(string connectionString)
	{
		OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(connectionString);
		if (oleDbConnectionStringBuilder.ContainsKey("SQLQueryMode"))
		{
			oleDbConnectionStringBuilder.Remove("SQLQueryMode");
			return oleDbConnectionStringBuilder.ToString();
		}
		return connectionString;
	}

	public static DataItem CreateBinding(DataColumn column, IDataModelingColumn dataModelingColumn, int selectedClientCompatLevel, bool isEdit)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		if (column == null)
		{
			return null;
		}
		DataItem val = new DataItem();
		ColumnBinding val2 = new ColumnBinding();
		val2.TableID = column.Table.TableName;
		val2.ColumnID = column.ColumnName;
		if (isEdit && (dataModelingColumn as RelationalDataColumn).IsBinaryType)
		{
			column.DataType = typeof(byte[]);
			dataModelingColumn.DataType = OleDbType.VarBinary;
		}
		if (dataModelingColumn.DataType == OleDbType.Currency)
		{
			val.DataType = OleDbType.Currency;
		}
		else
		{
			val.DataType = OleDbTypeConverter.GetRestrictedOleDbType(column.DataType);
		}
		if ((column.MaxLength == -1 || column.MaxLength > 32766) && (val.DataType == OleDbType.VarChar || val.DataType == OleDbType.WChar || val.DataType == OleDbType.VarWChar))
		{
			column.MaxLength = 32766;
		}
		if (column.DataType == typeof(byte[]))
		{
			if (selectedClientCompatLevel <= 200)
			{
				val.DataSize = 67108864;
			}
			else
			{
				val.DataSize = 0;
			}
		}
		else
		{
			val.DataSize = column.MaxLength;
		}
		val.Source = (Binding)(object)val2;
		val.NullProcessing = (NullProcessing)0;
		val.InvalidXmlCharacters = (InvalidXmlCharacters)1;
		return val;
	}

	public static void SetColumnBinding(Column tomColumn, DataColumn column, IDataModelingColumn dataModelingColumn, int selectedClientCompatLevel, bool isEdit)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		if (isEdit && (dataModelingColumn as RelationalDataColumn).IsBinaryType)
		{
			column.DataType = typeof(byte[]);
			dataModelingColumn.DataType = OleDbType.VarBinary;
		}
		if (dataModelingColumn.DataType == OleDbType.Currency)
		{
			tomColumn.DataType = (DataType)10;
		}
		else
		{
			tomColumn.DataType = DatabaseModelUtil.ConvertToDataType(OleDbTypeConverter.GetRestrictedOleDbType(column.DataType));
		}
		if ((column.MaxLength == -1 || column.MaxLength > 32766) && (int)tomColumn.DataType == 2)
		{
			column.MaxLength = 32766;
		}
	}

	internal static DataItem CreateBindingForExcel(DataColumn column, ColumnBinding columnBinding, bool currencyType)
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
		if (IsStringColumn(column))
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

	internal static DataItem CreateBindingForExcel(DataColumn column, ColumnBinding columnBinding)
	{
		return CreateBindingForExcel(column, columnBinding, currencyType: false);
	}

	internal static void SetColumnBindingForExcel(Column tomColumn, DataColumn column)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		tomColumn.DataType = DatabaseModelUtil.ConvertToDataType(StorageUtility.GetModelDataType(column.DataType));
		if (IsStringColumn(column))
		{
			column.MaxLength = 32766;
		}
	}

	private static bool IsStringColumn(DataColumn column)
	{
		if (column.MaxLength == -1 || column.MaxLength > 32766)
		{
			return column.DataType == typeof(string);
		}
		return false;
	}

	internal static DataItem CopyBindingForExcel(DataItem srcItem, DataTable dataTable)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		DataItem val = srcItem.Clone();
		ColumnBinding val2 = (ColumnBinding)srcItem.Source;
		DataColumn dataColumn = dataTable.Columns[val2.ColumnID];
		ColumnBinding val3 = new ColumnBinding();
		val3.TableID = dataTable.TableName;
		val3.ColumnID = dataColumn.ColumnName;
		val.Source = (Binding)(object)val3;
		return val;
	}

	internal static void AddRelationships(Dimension dim, int compatLevel)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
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
					val3.Name = Utils.GetSyntacticallyValidName(keyAttribute.AttributeRelationships.GetNewName(((NamedComponent)val).Name), typeof(AttributeRelationship), (ModelType)1, compatLevel);
					val3.OverrideBehavior = (OverrideBehavior)0;
					if (!keyAttribute.AttributeRelationships.ContainsName(((NamedComponent)val).ID))
					{
						keyAttribute.AttributeRelationships.Add(val3);
					}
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
				val5.Name = Utils.GetSyntacticallyValidName(keyAttribute.AttributeRelationships.GetNewName(((NamedComponent)val4).Name), typeof(AttributeRelationship), (ModelType)1, compatLevel);
				val5.OverrideBehavior = (OverrideBehavior)0;
				val.AttributeRelationships.Add(val5);
			}
		}
	}
}
