using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.Common;
using Microsoft.SqlServer.Common;
using Microsoft.Win32;

namespace Microsoft.AnalysisServices.BackEnd;

public static class StorageUtility
{
	internal const int MAX_COL_LENGTH = 32766;

	internal const int MAX_BINARY_COL_LENGTH = 67108864;

	private const string RESTRICTION_FILE_NAME = "DbMetaCollectionRestriction.xml";

	public const string HOST_APP_NAME = "PowerPivot Modeler";

	public const string PERSPECTIVE_EMTPY_HIERARCHIES = "PerspectiveEmptyHierarchies";

	public const string ERROR_DATA_SOURCE_INVALID = "DataSourceInvalid";

	public const string ERROR_COPY_PASTE_NOT_SUPPORTED = "CopyPasteTableNotSupported";

	public const string ERROR_CALCULATED_COLUMN_NOT_SUPPORTED = "CalculatedColumnNotSupported";

	public const string ERROR_MULTIPLE_SOURCE_NOT_SUPPORTED = "MultipleSourcesNotSupported";

	public const string ERROR_MULTIPLE_PARTITIONS_NOT_SUPPORTED = "MultiplePartitionsNotSupported";

	public const string ERROR_SAMPLE_PARTITIONS_NOT_SUPPORTED_INMEMORY = "SamplePartitionsNotSupportedInMemory";

	public const string ERROR_INVALID_SQL_SOURCE = "InvalidSQLSourceVersion";

	public const char ERROR_KEY_STRING_SEPARATOR = ':';

	public const string ROLE_SEMANTIC_ERROR_KEY_PREFIX = "RoleKey_";

	public const string KPI_SEMANTIC_ERROR_KEY_PREFIX = "KPIKey_";

	public const string addInCodebase = "CLSID\\{A2DBA3BE-42CC-4D0E-95FD-BCAA051BA798}\\InprocServer32";

	private const string Net4RegistryKey = "SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\v4\\Full";

	public const bool IsBinaryTypeSupported = false;

	private const string AceProviderClassPath = "CLSID\\{3BE786A0-0366-4F5C-9434-25CF162E475E}";

	private static bool? is64BitOS = null;

	private static bool? is64BitProcess = null;

	internal static Type ConvertNullableColumnType(OleDbType dataType)
	{
		switch (dataType)
		{
		case OleDbType.BigInt:
			return typeof(long?);
		case OleDbType.Boolean:
			return typeof(bool?);
		case OleDbType.Currency:
			return typeof(decimal?);
		case OleDbType.Date:
			return typeof(DateTime?);
		case OleDbType.DBDate:
			return typeof(DateTime?);
		case OleDbType.DBTime:
			return typeof(TimeSpan?);
		case OleDbType.DBTimeStamp:
			return typeof(DateTime?);
		case OleDbType.Decimal:
			return typeof(decimal?);
		case OleDbType.Double:
			return typeof(double?);
		case OleDbType.Filetime:
			return typeof(DateTime?);
		case OleDbType.Integer:
			return typeof(int?);
		case OleDbType.Numeric:
			return typeof(decimal?);
		case OleDbType.Single:
			return typeof(float?);
		case OleDbType.SmallInt:
			return typeof(short?);
		case OleDbType.TinyInt:
			return typeof(sbyte?);
		case OleDbType.UnsignedBigInt:
			return typeof(ulong?);
		case OleDbType.UnsignedInt:
			return typeof(uint?);
		case OleDbType.UnsignedSmallInt:
			return typeof(ushort?);
		case OleDbType.UnsignedTinyInt:
			return typeof(byte?);
		case OleDbType.VarNumeric:
			return typeof(decimal?);
		case OleDbType.IDispatch:
		case OleDbType.Variant:
		case OleDbType.IUnknown:
		case OleDbType.PropVariant:
			return null;
		default:
			return typeof(string);
		}
	}

	internal static Type ConvertColumnType(OleDbType dataType)
	{
		switch (dataType)
		{
		case OleDbType.BigInt:
			return typeof(long);
		case OleDbType.Boolean:
			return typeof(bool);
		case OleDbType.Currency:
			return typeof(decimal);
		case OleDbType.Date:
			return typeof(DateTime);
		case OleDbType.DBDate:
			return typeof(DateTime);
		case OleDbType.DBTime:
			return typeof(TimeSpan);
		case OleDbType.DBTimeStamp:
			return typeof(DateTime);
		case OleDbType.Decimal:
			return typeof(decimal);
		case OleDbType.Double:
			return typeof(double);
		case OleDbType.Filetime:
			return typeof(DateTime);
		case OleDbType.Integer:
			return typeof(int);
		case OleDbType.Numeric:
			return typeof(decimal);
		case OleDbType.Single:
			return typeof(float);
		case OleDbType.SmallInt:
			return typeof(short);
		case OleDbType.TinyInt:
			return typeof(sbyte);
		case OleDbType.UnsignedBigInt:
			return typeof(ulong);
		case OleDbType.UnsignedInt:
			return typeof(uint);
		case OleDbType.UnsignedSmallInt:
			return typeof(ushort);
		case OleDbType.UnsignedTinyInt:
			return typeof(byte);
		case OleDbType.VarNumeric:
			return typeof(decimal);
		case OleDbType.Binary:
		case OleDbType.VarBinary:
		case OleDbType.LongVarBinary:
			return typeof(byte[]);
		case OleDbType.IDispatch:
		case OleDbType.Variant:
		case OleDbType.IUnknown:
		case OleDbType.PropVariant:
			return null;
		default:
			return typeof(string);
		}
	}

	internal static OleDbType GetOleDbType(Type type)
	{
		if (type == typeof(long))
		{
			return OleDbType.BigInt;
		}
		if (type == typeof(bool))
		{
			return OleDbType.Boolean;
		}
		if (type == typeof(decimal))
		{
			return OleDbType.Decimal;
		}
		if (type == typeof(DateTime))
		{
			return OleDbType.Date;
		}
		if (type == typeof(DateTimeOffset))
		{
			return OleDbType.Date;
		}
		if (type == typeof(TimeSpan))
		{
			return OleDbType.Date;
		}
		if (type == typeof(double))
		{
			return OleDbType.Double;
		}
		if (type == typeof(int))
		{
			return OleDbType.Integer;
		}
		if (type == typeof(float))
		{
			return OleDbType.Single;
		}
		if (type == typeof(short))
		{
			return OleDbType.SmallInt;
		}
		if (type == typeof(sbyte))
		{
			return OleDbType.TinyInt;
		}
		if (type == typeof(ulong))
		{
			return OleDbType.UnsignedBigInt;
		}
		if (type == typeof(uint))
		{
			return OleDbType.UnsignedInt;
		}
		if (type == typeof(ushort))
		{
			return OleDbType.UnsignedSmallInt;
		}
		if (type == typeof(byte))
		{
			return OleDbType.UnsignedTinyInt;
		}
		if (type == typeof(string) || type == typeof(string))
		{
			return OleDbType.VarChar;
		}
		if (type == typeof(Guid))
		{
			return OleDbType.VarChar;
		}
		if (type == typeof(byte[]))
		{
			return OleDbType.LongVarBinary;
		}
		if (type == typeof(object) || type == typeof(object))
		{
			return OleDbType.VarChar;
		}
		if (type == typeof(Currency))
		{
			return OleDbType.Currency;
		}
		return OleDbType.VarChar;
	}

	public static bool IsDataTypeSupported(Type type)
	{
		return IsDataTypeSupported(type, isPowerQueryConnection: false);
	}

	public static bool IsDataTypeSupported(Type type, bool isPowerQueryConnection)
	{
		if (type == typeof(string))
		{
			return true;
		}
		if (type == typeof(short) || type == typeof(int) || type == typeof(long))
		{
			return true;
		}
		if (type == typeof(bool))
		{
			return true;
		}
		if (type == typeof(DateTime))
		{
			return true;
		}
		if (type == typeof(char))
		{
			return true;
		}
		if (type == typeof(decimal))
		{
			return true;
		}
		if (type == typeof(double))
		{
			return true;
		}
		if (type == typeof(float))
		{
			return true;
		}
		if (type == typeof(byte) || type == typeof(sbyte))
		{
			return true;
		}
		if (type == typeof(Guid) || type == typeof(object))
		{
			return true;
		}
		if (type == typeof(Currency))
		{
			return true;
		}
		if (type == typeof(byte[]))
		{
			return isPowerQueryConnection;
		}
		return false;
	}

	internal static string GetEmbeddedResourceContent(string resourceFileName)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		try
		{
			string text = null;
			string text2 = typeof(DataModelingSandbox).ToString();
			int num = text2.LastIndexOf('.');
			if (num > 0)
			{
				text = text2.Substring(0, num);
			}
			string name = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", text, resourceFileName);
			using StreamReader streamReader = new StreamReader(executingAssembly.GetManifestResourceStream(name));
			return streamReader.ReadToEnd();
		}
		catch (ArgumentNullException)
		{
			string name2 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", executingAssembly.GetName().Name, resourceFileName);
			using StreamReader streamReader2 = new StreamReader(executingAssembly.GetManifestResourceStream(name2));
			return streamReader2.ReadToEnd();
		}
	}

	internal static string GetAttributeValue(XmlNode node, string attributeName)
	{
		if (node.Attributes[attributeName] == null || node.Attributes[attributeName].Value == null)
		{
			return string.Empty;
		}
		return node.Attributes[attributeName].Value;
	}

	internal static string GetChildElementValue(XmlNode node, string childElementName)
	{
		if (node == null || node[childElementName] == null)
		{
			return string.Empty;
		}
		return node[childElementName].InnerText;
	}

	internal static string GetCartridgePath()
	{
		string location = Assembly.GetExecutingAssembly().Location;
		int num = location.LastIndexOf('\\');
		return ((num != -1) ? location.Substring(0, num) : location) + "\\Cartridges";
	}

	internal static string GetAddInDirectoryInternal()
	{
		try
		{
			RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey("CLSID\\{A2DBA3BE-42CC-4D0E-95FD-BCAA051BA798}\\InprocServer32");
			string text = string.Empty;
			if (registryKey != null)
			{
				text = Convert.ToString(registryKey.GetValue(string.Empty), CultureInfo.InvariantCulture);
			}
			Uri result = null;
			if (Uri.TryCreate(text, UriKind.Absolute, out result))
			{
				text = result.LocalPath;
			}
			return Path.GetDirectoryName(text);
		}
		catch
		{
			return string.Empty;
		}
	}

	public static bool IsNet4Installed()
	{
		return Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\v4\\Full") != null;
	}

	internal static void AddForeignKey(Dictionary<string, IForeignKey> originalDict, string fkTableSchema, string fkTableName, string fkColumnName, string pkTableSchema, string pkTableName, string pkColumnName)
	{
		if (fkTableSchema == null)
		{
			fkTableSchema = string.Empty;
		}
		if (pkTableSchema == null)
		{
			pkTableSchema = string.Empty;
		}
		string key = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}->{3}.{4}.{5}", fkTableSchema, fkTableName, fkColumnName, pkTableSchema, pkTableName, pkColumnName);
		if (!originalDict.ContainsKey(key))
		{
			RelationalForeignKey relationalForeignKey = new RelationalForeignKey();
			relationalForeignKey.FKTableSchema = fkTableSchema;
			relationalForeignKey.FKTableName = fkTableName;
			relationalForeignKey.FKColumnName = fkColumnName;
			relationalForeignKey.PKTableSchema = pkTableSchema;
			relationalForeignKey.PKTableName = pkTableName;
			relationalForeignKey.PKColumnName = pkColumnName;
			originalDict.Add(key, relationalForeignKey);
		}
	}

	internal static DataTable SortDataTable(DataTable input, string schemaName, string columnName)
	{
		try
		{
			DataView dataView = new DataView(input);
			dataView.Sort = string.Format(CultureInfo.InvariantCulture, "[{0}],[{1}] asc", schemaName, columnName);
			return dataView.ToTable();
		}
		catch (Exception)
		{
			return input;
		}
	}

	internal static DataTable SortDataTable(DataTable input, string columnName)
	{
		try
		{
			DataView dataView = new DataView(input);
			dataView.Sort = string.Format(CultureInfo.InvariantCulture, "[{0}] asc", columnName);
			return dataView.ToTable();
		}
		catch (Exception)
		{
			return input;
		}
	}

	internal static Type GetSystemDataType(string typeName)
	{
		typeName = typeName.ToUpperInvariant();
		return typeName switch
		{
			"LONG" => typeof(long), 
			"DOUBLE" => typeof(double), 
			"DECIMAL" => typeof(decimal), 
			"CURRENCY" => typeof(Currency), 
			"DATETIME" => typeof(DateTime), 
			"BOOLEAN" => typeof(bool), 
			"TIMESPAN" => typeof(TimeSpan), 
			"BINARY" => typeof(byte[]), 
			"OBJECT" => typeof(object), 
			"STRING" => typeof(string), 
			_ => typeof(string), 
		};
	}

	internal static Type GetTypeFromMapping(XmlNode node, string typeValue)
	{
		if (node == null)
		{
			throw new ArgumentException("node cannot null");
		}
		typeValue = typeValue.ToLowerInvariant();
		XmlNode xmlNode = node.SelectSingleNode("DataTypeMapping/DataType[@value='" + typeValue + "']");
		if (xmlNode == null)
		{
			return typeof(string);
		}
		return GetSystemDataType(xmlNode.InnerText);
	}

	public static OleDbType GetModelDataType(Type columnType)
	{
		if (columnType == typeof(byte) || columnType == typeof(sbyte) || columnType == typeof(short) || columnType == typeof(ushort) || columnType == typeof(int) || columnType == typeof(uint) || columnType == typeof(long) || columnType == typeof(ulong))
		{
			return OleDbType.BigInt;
		}
		if (columnType == typeof(float) || columnType == typeof(double))
		{
			return OleDbType.Double;
		}
		if (columnType == typeof(decimal))
		{
			return OleDbType.Double;
		}
		if (columnType == typeof(Currency))
		{
			return OleDbType.Double;
		}
		if (columnType == typeof(DateTime) || columnType == typeof(TimeSpan))
		{
			return OleDbType.Date;
		}
		if (columnType == typeof(bool))
		{
			return OleDbType.Boolean;
		}
		if (columnType == typeof(string) || columnType == typeof(Guid) || columnType == typeof(object))
		{
			return OleDbType.WChar;
		}
		if (columnType == typeof(byte[]))
		{
			return OleDbType.Binary;
		}
		throw new Exception("Unsupported type " + columnType.ToString());
	}

	internal static XmlNode GetRestrictionInfo(string providerName)
	{
		try
		{
			string embeddedResourceContent = GetEmbeddedResourceContent("DbMetaCollectionRestriction.xml");
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(embeddedResourceContent);
			string xpath = string.Format(CultureInfo.InvariantCulture, "//Providers/Provider[@Name='{0}']", providerName);
			XmlNode xmlNode = xmlDocument.SelectSingleNode(xpath);
			if (xmlNode == null)
			{
				throw new StorageException(StorageSR.ProviderNotFound);
			}
			return xmlNode;
		}
		catch (XmlException)
		{
			return null;
		}
	}

	public static DbDataReader GetDbDataReader(DbCommand command)
	{
		return GetDbDataReader(command, null);
	}

	public static DbDataReader GetDbDataReader(DbCommand command, DataModelingSandbox sandbox)
	{
		if (sandbox != null && sandbox.CurrentTransaction != null)
		{
			sandbox.CurrentCancellable = new DbCommandCancellable(command);
		}
		try
		{
			return command.ExecuteReader(CommandBehavior.SchemaOnly);
		}
		catch
		{
			return command.ExecuteReader();
		}
		finally
		{
			if (sandbox != null && sandbox.CurrentTransaction != null)
			{
				sandbox.CurrentCancellable = null;
			}
		}
	}

	internal static string RemoveInvalidCharacters(string originalName)
	{
		return Regex.Replace(originalName, "(\\.|,|;|'|`|:|/|\\\\|\\*|\\||\\?|\\x22|&|%|\\$|!|\\+|=|\\(|\\)|\\[|\\]|\\{|\\}|\\<|\\>)", string.Empty);
	}

	internal static string GetAnnotationContent(string xmlContent)
	{
		if (string.IsNullOrEmpty(xmlContent))
		{
			return string.Empty;
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(xmlContent);
		}
		catch (XmlException)
		{
			return string.Empty;
		}
		if (xmlDocument.DocumentElement.ChildNodes.Count == 0)
		{
			return string.Empty;
		}
		return xmlDocument.DocumentElement.ChildNodes[0].FirstChild.Value;
	}

	internal static string PrepareAnnotationContent(string xmlPartContent, string partName)
	{
		if (string.IsNullOrEmpty(xmlPartContent))
		{
			return string.Empty;
		}
		return "<?xml version=\"1.0\" encoding=\"UTF-16\"?><Gemini xmlns=\"" + partName + "\"><AnnotationContent><![CDATA[" + xmlPartContent + "]]></AnnotationContent></Gemini>";
	}

	public static DataSourceType GetDataSourceType(string dataSourceValue)
	{
		if (string.IsNullOrEmpty(dataSourceValue))
		{
			return DataSourceType.Unspecified;
		}
		try
		{
			foreach (DataSourceType value in Enum.GetValues(typeof(DataSourceType)))
			{
				if (value == DataSourceType.Text)
				{
					if (dataSourceValue.StartsWith(value.ToString(), StringComparison.OrdinalIgnoreCase))
					{
						return value;
					}
				}
				else if (string.Equals(value.ToString(), dataSourceValue, StringComparison.OrdinalIgnoreCase))
				{
					return value;
				}
			}
		}
		catch (Exception)
		{
		}
		return DataSourceType.Unspecified;
	}

	public static Stream ConvertStringToStream(string str)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(str);
		return new MemoryStream(bytes);
	}

	public static string ConvertStreamToString(Stream stream)
	{
		string empty = string.Empty;
		long position = stream.Position;
		stream.Position = 0L;
		StreamReader streamReader = new StreamReader(stream);
		empty = streamReader.ReadToEnd();
		stream.Position = position;
		return empty;
	}

	internal static void SetNullProcessingFlag(DimensionAttribute dimAttr, bool isUnique)
	{
		dimAttr.KeyColumns[0].NullProcessing = (NullProcessing)(isUnique ? 1 : 4);
	}

	internal static bool TypeChangeIsMetadataChange(OleDbType oldDataType, OleDbType newDataType)
	{
		if (oldDataType == newDataType)
		{
			return false;
		}
		OleDbType[] source = new OleDbType[10]
		{
			OleDbType.Boolean,
			OleDbType.BSTR,
			OleDbType.Empty,
			OleDbType.Char,
			OleDbType.Guid,
			OleDbType.LongVarChar,
			OleDbType.LongVarWChar,
			OleDbType.VarChar,
			OleDbType.VarWChar,
			OleDbType.WChar
		};
		if (!source.Contains(oldDataType))
		{
			return source.Contains(newDataType);
		}
		return true;
	}

	internal static string RebuildConnectionString(SqlSecureString connectionString)
	{
		if (connectionString == (SqlSecureString)null)
		{
			return string.Empty;
		}
		string value = Convert.ToString(connectionString, CultureInfo.InvariantCulture).Trim();
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(Convert.ToString(connectionString, CultureInfo.InvariantCulture));
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder();
		foreach (Tuple<string, string> parameter in connectionStringBuilder.GetParameters())
		{
			string item = parameter.Item1;
			string item2 = parameter.Item2;
			dbConnectionStringBuilder.Add(item, item2);
		}
		return dbConnectionStringBuilder.ToString();
	}

	internal static bool IsPowerQueryConnection(SqlSecureString connectionString)
	{
		return IsPowerQueryConnection(Convert.ToString(connectionString, CultureInfo.InvariantCulture));
	}

	internal static bool IsPowerQueryConnection(string connectionString)
	{
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(connectionString);
		if (connectionStringBuilder.ContainsParameter("Provider") && (string.Equals(connectionStringBuilder["Provider"], "Microsoft.Mashup.OleDb.1", StringComparison.OrdinalIgnoreCase) || string.Equals(connectionStringBuilder["Provider"], "Montego.OleDb.1", StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		return false;
	}

	internal static bool DoesConnectionUseAceProvider(SqlSecureString connectionString)
	{
		return DoesConnectionUseAceProvider(Convert.ToString(connectionString, CultureInfo.InvariantCulture));
	}

	public static bool DoesConnectionUseAceProvider(string connectionString)
	{
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(Convert.ToString(connectionString, CultureInfo.InvariantCulture));
		if (connectionStringBuilder.ContainsParameter("Provider") && string.Equals(connectionStringBuilder["Provider"], "Microsoft.ACE.OLEDB.12.0", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	internal static bool UseRemoteServerForAceProvider()
	{
		if (!Is64BitOs())
		{
			return false;
		}
		if (Is64BitProcess())
		{
			return false;
		}
		UIntPtr zero = UIntPtr.Zero;
		bool result = false;
		UIntPtr uIntPtr = new UIntPtr(2147483648u);
		if (NativeMethods.RegOpenKeyEx(uIntPtr, "CLSID\\{3BE786A0-0366-4F5C-9434-25CF162E475E}", 0u, 131353u, ref zero) == 0)
		{
			result = true;
			NativeMethods.RegCloseKey(zero);
			zero = UIntPtr.Zero;
		}
		if (NativeMethods.RegOpenKeyEx(uIntPtr, "CLSID\\{3BE786A0-0366-4F5C-9434-25CF162E475E}", 0u, 131609u, ref zero) == 0)
		{
			result = false;
			NativeMethods.RegCloseKey(zero);
			zero = UIntPtr.Zero;
		}
		return result;
	}

	public static bool Is64BitOs()
	{
		if (!is64BitOS.HasValue)
		{
			StringBuilder stringBuilder = new StringBuilder(4096);
			int systemWow64Directory = NativeMethods.GetSystemWow64Directory(stringBuilder, (uint)stringBuilder.Length);
			is64BitOS = systemWow64Directory != 0;
		}
		return is64BitOS.Value;
	}

	public static bool Is64BitProcess()
	{
		if (!is64BitProcess.HasValue)
		{
			bool flag = default(bool);
			if (!NativeMethods.IsWow64Process(Process.GetCurrentProcess().Handle, ref flag))
			{
				return false;
			}
			is64BitProcess = !flag;
		}
		return is64BitProcess.Value;
	}

	public static bool IsODataFeedConnection(IDataStorage dataStorage)
	{
		if (dataStorage == null || dataStorage.DataSourceConnection == null)
		{
			return false;
		}
		if (dataStorage != null && dataStorage.DataSourceConnection != null)
		{
			return IsODataDataSourceType(dataStorage.DataSourceConnection.SourceType);
		}
		return false;
	}

	public static bool IsODataDataSourceType(DataSourceType type)
	{
		if (type != DataSourceType.DataFeed)
		{
			return type == DataSourceType.Report;
		}
		return true;
	}

	public static bool DoesDataSourceSupportQueries(DataSourceType type)
	{
		if (type != DataSourceType.Text && type != DataSourceType.Excel)
		{
			return !IsODataDataSourceType(type);
		}
		return false;
	}

	public static string GetAddInDirectory()
	{
		return GetAddInDirectoryInternal();
	}
}
