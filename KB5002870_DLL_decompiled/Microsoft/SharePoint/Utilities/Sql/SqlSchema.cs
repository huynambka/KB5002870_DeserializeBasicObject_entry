using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
public abstract class SqlSchema
{
	internal enum SPRolePerms
	{
		SPReadOnly = 1,
		SPDataAccess
	}

	internal const string DboSchema = "dbo";

	internal const int SqlExtentSize = 64320;

	internal const int SqlMaxSize = -1;

	private SqlDbType? m_partColType;

	private string m_schemaName;

	private string m_sourceSchemaName;

	private bool m_foreignKeysEnforced;

	private Dictionary<string, Table> m_tables = new Dictionary<string, Table>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, Role> m_roles = new Dictionary<string, Role>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, Index> m_indicies = new Dictionary<string, Index>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, StoredProcedure> m_storedprocedures = new Dictionary<string, StoredProcedure>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, CustomType> m_types = new Dictionary<string, CustomType>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, TableValuedParameter> m_tvps = new Dictionary<string, TableValuedParameter>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, string> m_defaultconstraints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, ForeignKeyConstraint> m_ForeignKeyConstraints = new Dictionary<string, ForeignKeyConstraint>(StringComparer.OrdinalIgnoreCase);

	private List<ForeignKeyConstraint[]> m_multicons = new List<ForeignKeyConstraint[]>();

	private List<CheckConstraint> m_chkconstraint = new List<CheckConstraint>();

	private object m_copySyncObject = new object();

	internal static string strSPReadOnly = "\r\n\r\n--FixO15:3174405 create role SPReadOnly This line should not be changed or removed, otherwise upgrade would fail.\r\nIF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = N'SPReadOnly' AND type = 'R')\r\nCREATE ROLE [SPReadOnly]\r\n\r\nDECLARE @objname sysname, @objtype NVARCHAR(max), @datatype NVARCHAR(max), @query NVARCHAR(max)\r\n\r\n-- Grant SELECT on all SharePoint stored procedures and functions\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{1}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        -- Inline table-valued functions\r\n        IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE')\r\n            SET @query = 'GRANT SELECT ON [{0}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\n\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n\r\n-- Grant SELECT on all SharePoint tables\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT TABLE_NAME\r\n    FROM INFORMATION_SCHEMA.TABLES\r\n    WHERE TABLE_SCHEMA = '{1}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT SELECT ON [{0}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\n\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n\r\n-- Grant EXECUTE on User-defined type where schema is {0}\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT NAME\r\n    FROM SYS.TYPES\r\n    WHERE IS_USER_DEFINED = 1\r\n    AND SCHEMA_ID = schema_id(N'{0}')\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT EXECUTE ON TYPE::[{0}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";

	internal static string strSPDataAccess = "\r\n--FixO15:3174405 create role SPDataAccess This line should not be changed or removed, otherwise upgrade would fail.\r\nIF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = N'SPDataAccess' AND type = 'R')\r\nCREATE ROLE [SPDataAccess]\r\n\r\nDECLARE @objname sysname, @objtype NVARCHAR(max), @datatype NVARCHAR(max), @query NVARCHAR(max)\r\n\r\n-- Grant EXECUTE or SELECT on all SharePoint stored procedures and functions\r\nDECLARE @num int\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{1}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        -- Stored procedures\r\n        -- BUG: Cannot add a non-existing sproc name in comment \r\n        IF (@objtype = 'PROCEDURE' OR (@objtype = 'FUNCTION' AND @datatype <> 'TABLE'))\r\n            SET @query = 'GRANT EXECUTE ON [{0}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n\r\n        -- Give SELECT to every table-valued function\r\n        IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE')\r\n            SET @query = 'GRANT SELECT ON [{0}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n\r\n-- Grant SELECT on all SharePoint tables\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT TABLE_NAME\r\n    FROM INFORMATION_SCHEMA.TABLES\r\n    WHERE TABLE_SCHEMA = '{1}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT SELECT ON [{0}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n\r\n-- Grant EXECUTE on User-defined type where schema is {0}\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT NAME\r\n    FROM SYS.TYPES\r\n    WHERE IS_USER_DEFINED = 1\r\n    AND SCHEMA_ID = schema_id(N'{0}')\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT EXECUTE ON TYPE::[{0}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";

	internal virtual bool SynchronizeCopy => false;

	internal bool AreForeignKeysEnforced => m_foreignKeysEnforced;

	internal Dictionary<string, Table> Tables => m_tables;

	internal Dictionary<string, Role> Roles => m_roles;

	internal Dictionary<string, Index> Indicies => m_indicies;

	internal Dictionary<string, StoredProcedure> StoredProcedures => m_storedprocedures;

	internal Dictionary<string, CustomType> CustomTypes => m_types;

	internal Dictionary<string, TableValuedParameter> TVPs => m_tvps;

	internal string SchemaName => m_schemaName;

	internal string SourceSchemaName => m_sourceSchemaName;

	internal string UniqueSchemaName => GetType().FullName + "." + SchemaName.ToLowerInvariant();

	internal SqlDbType? PartitionColumnType => m_partColType;

	internal IEnumerable<ForeignKeyConstraint> ForeignKeys => new List<ForeignKeyConstraint>(m_ForeignKeyConstraints.Values);

	internal virtual bool UseSchemaNameInTypeAndTvpDropScript => false;

	internal object Copy()
	{
		try
		{
			if (SynchronizeCopy)
			{
				Monitor.Enter(m_copySyncObject);
			}
			using MemoryStream memoryStream = new MemoryStream();
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(memoryStream, this);
			memoryStream.Position = 0L;
			return binaryFormatter.Deserialize(memoryStream);
		}
		finally
		{
			if (SynchronizeCopy)
			{
				Monitor.Exit(m_copySyncObject);
			}
		}
	}

	internal bool IsEqualSqlSchema(SqlSchema other)
	{
		if (other == null)
		{
			return false;
		}
		using MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, this);
		byte[] first = memoryStream.ToArray();
		using MemoryStream memoryStream2 = new MemoryStream();
		BinaryFormatter binaryFormatter2 = new BinaryFormatter();
		binaryFormatter2.Serialize(memoryStream2, other);
		byte[] second = memoryStream2.ToArray();
		return first.SequenceEqual(second);
	}

	public abstract bool SupportsCopyType(SqlPartitionType copyType, string tableName);

	protected SqlSchema(string schemaName, bool foreignKeysEnforced)
		: this(SqlDbType.UniqueIdentifier, schemaName, schemaName, foreignKeysEnforced)
	{
		if (schemaName == null)
		{
			throw new ArgumentNullException("schemaName");
		}
	}

	protected SqlSchema(string schemaName, string sourceSchemaName, bool foreignKeysEnforced)
		: this(SqlDbType.UniqueIdentifier, schemaName, sourceSchemaName, foreignKeysEnforced)
	{
		if (schemaName == null)
		{
			throw new ArgumentNullException("schemaName");
		}
		if (sourceSchemaName == null)
		{
			throw new ArgumentNullException("sourceSchemaName");
		}
	}

	internal SqlSchema(SqlDbType? partitionColType)
		: this(partitionColType, "dbo", "dbo", foreignKeysEnforced: false)
	{
		m_partColType = partitionColType;
	}

	internal SqlSchema(SqlDbType? partitionColType, string schemaName, bool foreignKeysEnforced)
		: this(partitionColType, schemaName, schemaName, foreignKeysEnforced)
	{
	}

	internal SqlSchema(SqlDbType? partitionColType, string schemaName, string sourceSchemaName, bool foreignKeysEnforced)
	{
		m_partColType = partitionColType;
		m_schemaName = schemaName;
		m_sourceSchemaName = sourceSchemaName;
		m_foreignKeysEnforced = foreignKeysEnforced;
	}

	internal virtual void GenerateSchemaForClean(TextWriter tw)
	{
		GenerateServerOptions(tw);
		GenerateDatabaseOptions(tw);
	}

	internal virtual void GenerateSchemaForUpgrade(TextWriter tw)
	{
		GenerateServerOptions(tw);
		GenerateDatabaseOptions(tw);
	}

	internal static bool ColumnInCollection(Column c, IEnumerable<Column> cols)
	{
		foreach (Column col in cols)
		{
			if (c.Name == col.Name)
			{
				return true;
			}
		}
		return false;
	}

	internal IEnumerable<Column> GetSelfReferentialColumnsForTable(Table table)
	{
		IEnumerable<Column> primaryKeyColumns = table.GetPrimaryKeyColumns();
		List<Column> list = new List<Column>();
		foreach (ForeignKeyConstraint value in m_ForeignKeyConstraints.Values)
		{
			if (!(value.LeftTableName == value.RightTableName) || !(value.LeftTableName == table.Name))
			{
				continue;
			}
			IEnumerable<Column> leftCols = value.LeftCols;
			foreach (Column item in leftCols)
			{
				if (ColumnInCollection(item, primaryKeyColumns))
				{
					continue;
				}
				bool flag = false;
				foreach (Column item2 in list)
				{
					if (item.Name == item2.Name)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	internal static void ValidateSqlDbType(SqlDbType type, int size, byte precision, byte scale)
	{
		if (type == SqlDbType.Decimal)
		{
			if (precision == 0)
			{
				throw new InvalidOperationException("Bad precision value specified for decimal type, cannot be 0.");
			}
			if (scale > precision)
			{
				throw new InvalidOperationException("Bad scale value specified for decimal type, cannot be bigger than precision.");
			}
		}
		else
		{
			ValidateSqlDbType(type, size);
		}
	}

	internal static void ValidateSqlDbType(SqlDbType type, int size)
	{
		switch (type)
		{
		case SqlDbType.NChar:
		case SqlDbType.NVarChar:
			if (size < -1 || size > 4000 || size == 0)
			{
				throw new InvalidOperationException("Bad size specified for type");
			}
			break;
		case SqlDbType.Binary:
		case SqlDbType.Char:
		case SqlDbType.VarBinary:
		case SqlDbType.VarChar:
			if (size < -1 || size > 8000 || size == 0)
			{
				throw new InvalidOperationException("Bad size specified for type");
			}
			break;
		case SqlDbType.Image:
		case SqlDbType.NText:
		case SqlDbType.Text:
			throw new InvalidOperationException("Do not use obsoleted types");
		}
	}

	internal void StringToSqlDbType(string type, out string typeName, out SqlDbType dbType, out int size)
	{
		if (CustomTypes.ContainsKey(type))
		{
			CustomType customType = CustomTypes[type];
			typeName = customType.Name;
			dbType = customType.Type;
			size = customType.Size;
			return;
		}
		if (TVPs.ContainsKey(type))
		{
			TableValuedParameter tableValuedParameter = TVPs[type];
			typeName = tableValuedParameter.Name;
			dbType = SqlDbType.Structured;
			size = 0;
			return;
		}
		type = type.ToLowerInvariant();
		string text = type;
		size = 0;
		dbType = SqlDbType.Udt;
		int num = type.IndexOf('(');
		int num2 = type.IndexOf(')');
		if (num > 0 && num2 > 0 && num < num2)
		{
			string text2 = type.Substring(num + 1, num2 - num - 1);
			if (text2.Equals("max", StringComparison.OrdinalIgnoreCase))
			{
				size = -1;
			}
			else
			{
				size = int.Parse(text2, NumberFormatInfo.InvariantInfo);
			}
		}
		if (num > 0)
		{
			type = type.Substring(0, num);
		}
		switch (type)
		{
		case "timestamp":
			dbType = SqlDbType.Binary;
			break;
		case "uniqueidentifier":
			dbType = SqlDbType.UniqueIdentifier;
			break;
		case "bigint":
			dbType = SqlDbType.BigInt;
			break;
		case "bit":
			dbType = SqlDbType.Bit;
			break;
		case "datetime":
			dbType = SqlDbType.DateTime;
			break;
		case "float":
			dbType = SqlDbType.Float;
			break;
		case "int":
			dbType = SqlDbType.Int;
			break;
		case "nchar":
			dbType = SqlDbType.NChar;
			if (size > 4000 || size < -1 || size == 0)
			{
				throw new InvalidOperationException("Cannot parse " + text + " to nchar");
			}
			break;
		case "nvarchar":
			dbType = SqlDbType.NVarChar;
			if (size > 4000 || size < -1 || size == 0)
			{
				throw new InvalidOperationException("Cannot parse " + text + " to nvarchar");
			}
			break;
		case "smallint":
			dbType = SqlDbType.SmallInt;
			break;
		case "sql_variant":
			dbType = SqlDbType.Variant;
			break;
		case "tinyint":
			dbType = SqlDbType.TinyInt;
			break;
		case "variant":
			dbType = SqlDbType.Variant;
			break;
		case "binary":
			dbType = SqlDbType.Binary;
			if (size > 8000 || size < -1 || size == 0)
			{
				throw new InvalidOperationException("Cannot parse " + text + " to binary");
			}
			break;
		case "varbinary":
			dbType = SqlDbType.VarBinary;
			if (size > 8000 || size < -1 || size == 0)
			{
				throw new InvalidOperationException("Cannot parse " + text + " to varbinary");
			}
			break;
		case "char":
			dbType = SqlDbType.Char;
			if (size > 8000 || size < -1 || size == 0)
			{
				throw new InvalidOperationException("Cannot parse " + text + " to varchar");
			}
			break;
		case "varchar":
			dbType = SqlDbType.VarChar;
			if (size > 8000 || size < -1 || size == 0)
			{
				throw new InvalidOperationException("Cannot parse " + text + " to varchar");
			}
			break;
		case "rowversion":
			dbType = SqlDbType.BigInt;
			size = 8;
			break;
		case "xml":
			dbType = SqlDbType.Xml;
			break;
		case "cursor":
			dbType = SqlDbType.VarBinary;
			break;
		case "sysname":
			dbType = SqlDbType.NVarChar;
			size = 128;
			break;
		case "smalldatetime":
			dbType = SqlDbType.DateTime;
			break;
		default:
			throw new ArgumentException("Sql type " + text + " cannot be converted to SqlDbType");
		}
		typeName = Enum.GetName(typeof(SqlDbType), dbType);
	}

	internal static SqlDbType SystemTypeToSqlDbType(Type sysType)
	{
		if (sysType == typeof(byte[]))
		{
			return SqlDbType.VarBinary;
		}
		if (sysType == typeof(bool))
		{
			return SqlDbType.Bit;
		}
		if (sysType == typeof(string))
		{
			return SqlDbType.NVarChar;
		}
		if (sysType == typeof(DateTime))
		{
			return SqlDbType.DateTime;
		}
		if (sysType == typeof(double))
		{
			return SqlDbType.Float;
		}
		if (sysType == typeof(long))
		{
			return SqlDbType.BigInt;
		}
		if (sysType == typeof(int))
		{
			return SqlDbType.Int;
		}
		if (sysType == typeof(short))
		{
			return SqlDbType.SmallInt;
		}
		if (sysType == typeof(byte))
		{
			return SqlDbType.TinyInt;
		}
		if (sysType == typeof(Guid))
		{
			return SqlDbType.UniqueIdentifier;
		}
		if (sysType == typeof(decimal))
		{
			return SqlDbType.Decimal;
		}
		throw new InvalidOperationException("SystemType " + sysType.Name + " cannot be converted to SqlDbType");
	}

	internal static Type SqlDbTypeToSystemType(SqlDbType sqlType)
	{
		switch (sqlType)
		{
		case SqlDbType.BigInt:
			return typeof(long);
		case SqlDbType.Binary:
		case SqlDbType.VarBinary:
			return typeof(byte[]);
		case SqlDbType.Bit:
			return typeof(bool);
		case SqlDbType.DateTime:
			return typeof(DateTime);
		case SqlDbType.Int:
			return typeof(int);
		case SqlDbType.SmallInt:
			return typeof(short);
		case SqlDbType.NChar:
		case SqlDbType.NVarChar:
		case SqlDbType.VarChar:
			return typeof(string);
		case SqlDbType.UniqueIdentifier:
			return typeof(Guid);
		case SqlDbType.TinyInt:
			return typeof(byte);
		case SqlDbType.Float:
			return typeof(double);
		case SqlDbType.Variant:
			return typeof(object);
		case SqlDbType.Decimal:
			return typeof(decimal);
		default:
			throw new InvalidOperationException("SqlType " + sqlType.ToString() + " cannot be converted to system type");
		}
	}

	internal static string SqlDbTypeToString(SqlDbType type, int size, byte precision, byte scale)
	{
		if (type == SqlDbType.Decimal)
		{
			string text = type.ToString().ToLowerInvariant();
			string text2 = text;
			return text2 + "(" + precision.ToString(CultureInfo.InvariantCulture) + "," + scale.ToString(CultureInfo.InvariantCulture) + ")";
		}
		return SqlDbTypeToString(type, size);
	}

	internal static string SqlDbTypeToString(SqlDbType type, int size)
	{
		switch (type)
		{
		case SqlDbType.Variant:
			return "sql_variant";
		case SqlDbType.Binary:
		case SqlDbType.Char:
		case SqlDbType.NChar:
		case SqlDbType.NVarChar:
		case SqlDbType.VarBinary:
		case SqlDbType.VarChar:
		{
			string text = type.ToString().ToLowerInvariant();
			if (size == -1)
			{
				return text + "(max)";
			}
			return text + "(" + size.ToString(CultureInfo.InvariantCulture) + ")";
		}
		default:
			return type.ToString().ToLowerInvariant();
		}
	}

	internal static string ArrayToDelimitedString(IList<Restriction> array, string delimiter)
	{
		if (array.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(array.Count * 20);
		stringBuilder.Append(array[0].ParamName);
		for (int i = 1; i < array.Count; i++)
		{
			stringBuilder.Append(delimiter);
			stringBuilder.Append(array[i].ParamName);
		}
		return stringBuilder.ToString();
	}

	internal static string ArrayToDelimitedString(IList<Column> array, string delimiter)
	{
		if (array.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(array.Count * 20);
		stringBuilder.Append(array[0].Name);
		for (int i = 1; i < array.Count; i++)
		{
			stringBuilder.Append(delimiter);
			stringBuilder.Append(array[i].Name);
		}
		return stringBuilder.ToString();
	}

	internal static void ArrayToDelimitedString(Dictionary<string, string> ststrDict, string delimiter, out string keysStr, out string valsStr)
	{
		keysStr = (valsStr = "");
		foreach (string key in ststrDict.Keys)
		{
			if (keysStr.Length != 0)
			{
				keysStr += delimiter;
				valsStr += delimiter;
			}
			keysStr += key;
			valsStr += ststrDict[key];
		}
	}

	internal static string ArrayToDelimitedString(string[] array, string delimiter)
	{
		if (array.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(array.Length * 20);
		stringBuilder.Append(array[0]);
		for (int i = 1; i < array.Length; i++)
		{
			stringBuilder.Append(delimiter);
			stringBuilder.Append(array[i]);
		}
		return stringBuilder.ToString();
	}

	internal virtual void ValidateSchema(bool strictTVFCheck, bool strictIndexNameCheck = true, bool strictBlobCheck = false)
	{
		if (strictBlobCheck)
		{
			foreach (Table value in Tables.Values)
			{
				bool flag = false;
				foreach (Column physicalColumn in value.GetPhysicalColumns())
				{
					switch (physicalColumn.BaseType)
					{
					case SqlDbType.NVarChar:
					case SqlDbType.VarBinary:
					case SqlDbType.VarChar:
						if (physicalColumn.Size == -1)
						{
							flag = true;
						}
						break;
					}
					if (flag)
					{
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
				bool flag2 = false;
				foreach (Index value2 in value.Indicies.Values)
				{
					if (Index.IsIndexTypeUnique(value2.Type))
					{
						flag2 = true;
						break;
					}
					if (flag2)
					{
						break;
					}
				}
				if (!flag2)
				{
					throw new InvalidOperationException("Table " + value.Name + " has blob column but no unique index.");
				}
			}
		}
		foreach (Table value3 in Tables.Values)
		{
			int num = 0;
			foreach (Column physicalColumn2 in value3.GetPhysicalColumns())
			{
				if (physicalColumn2 is SparseColumnSet)
				{
					num++;
				}
				if (num > 1)
				{
					throw new InvalidOperationException("Table " + value3.Name + " has more than one SparseColumnSet");
				}
			}
		}
		foreach (Table value4 in Tables.Values)
		{
			if (value4.LargeValuesOffRow == LargeValueTypesOffRowOption.NotApplicable)
			{
				foreach (Column logicalColumn in value4.GetLogicalColumns())
				{
					switch (logicalColumn.BaseType)
					{
					case SqlDbType.NVarChar:
					case SqlDbType.VarBinary:
					case SqlDbType.VarChar:
						if (logicalColumn.Size == -1)
						{
							throw new InvalidOperationException("BlobsOffRow setting not specified but table " + value4.Name + " has blob column " + logicalColumn.Name);
						}
						break;
					}
				}
				continue;
			}
			bool flag3 = false;
			foreach (Column logicalColumn2 in value4.GetLogicalColumns())
			{
				if (flag3)
				{
					break;
				}
				switch (logicalColumn2.BaseType)
				{
				case SqlDbType.NVarChar:
				case SqlDbType.VarBinary:
				case SqlDbType.VarChar:
					if (logicalColumn2.Size == -1)
					{
						flag3 = true;
					}
					break;
				}
			}
			if (flag3)
			{
				continue;
			}
			throw new InvalidOperationException("BlobsOffRow is set but table " + value4.Name + " has no blob columns");
		}
		foreach (Table value5 in Tables.Values)
		{
			if (value5.PartitionColumn == null)
			{
				continue;
			}
			if (value5.PartitionColumn.BaseType != m_partColType)
			{
				throw new InvalidOperationException(string.Concat("Table ", value5.Name, " does not have valid partition column.  baseType: ", value5.PartitionColumn.BaseType, " m_partColType: ", m_partColType));
			}
			Column partitionColumn = value5.PartitionColumn;
			foreach (Index value6 in value5.Indicies.Values)
			{
				if (Index.IsIndexTypeClustered(value6.Type))
				{
					bool flag4 = false;
					foreach (Column column in value6.Columns)
					{
						if (string.Compare(column.Name, partitionColumn.Name, StringComparison.OrdinalIgnoreCase) == 0)
						{
							flag4 = true;
							break;
						}
					}
					if (!flag4)
					{
						throw new InvalidOperationException("Index " + value6.Name + " does not contain partition column " + partitionColumn.Name);
					}
				}
				else
				{
					if (!Index.IsIndexTypeUnique(value6.Type))
					{
						continue;
					}
					bool flag5 = false;
					foreach (Column column2 in value6.Columns)
					{
						if (string.Compare(column2.Name, partitionColumn.Name, StringComparison.OrdinalIgnoreCase) == 0)
						{
							flag5 = true;
							break;
						}
					}
					if (!flag5)
					{
						throw new InvalidOperationException("Index " + value6.Name + " does not contain partition column " + partitionColumn.Name);
					}
				}
			}
		}
		foreach (Table value7 in Tables.Values)
		{
			if (Table.NeedsPartitionColumn(value7.BackupSetting) && value7.PartitionColumn == null)
			{
				throw new InvalidOperationException("Table " + value7.Name + " cannot backup/restore/delete without a partition column");
			}
		}
		foreach (Table value8 in Tables.Values)
		{
			if (!Table.NeedsPartitionColumn(value8.BackupSetting))
			{
				continue;
			}
			if (value8.HasIdentity())
			{
				if ((value8.BackupSetting & PartitionOptions.PreserveIdentity) == 0 && (value8.BackupSetting & PartitionOptions.ReassignIdentity) == 0)
				{
					throw new InvalidOperationException("Table " + value8.Name + " should specify if Backup/Restore/Delete should be w/wo IDENTITY");
				}
				if ((value8.BackupSetting & PartitionOptions.PreserveIdentity) == 0)
				{
					continue;
				}
				foreach (Index value9 in value8.Indicies.Values)
				{
					if (value9.Columns.Count == 1 && value9.Columns[0] is IdentityColumn && Index.IsIndexTypeUnique(value9.Type))
					{
						throw new InvalidOperationException("Table " + value8.Name + " wants to preserve IDENTITY value but has unique index " + value9.Name + " on IDENTITY.");
					}
				}
			}
			else if ((value8.BackupSetting & PartitionOptions.PreserveIdentity) != PartitionOptions.None || (value8.BackupSetting & PartitionOptions.ReassignIdentity) != PartitionOptions.None)
			{
				throw new InvalidOperationException("Table " + value8.Name + " should not specify Backup/Restore/Delete setting for IDENTITY.");
			}
		}
		foreach (Table value10 in Tables.Values)
		{
			int num2 = 0;
			int num3 = 0;
			foreach (Index value11 in value10.Indicies.Values)
			{
				if (Index.IsIndexTypeClustered(value11.Type))
				{
					num2++;
				}
				if (Index.IsIndexTypePK(value11.Type))
				{
					num3++;
				}
			}
			if (num2 > 1)
			{
				throw new InvalidOperationException("Table " + value10.Name + " has more than one clustered index");
			}
			if (num2 != 1)
			{
				throw new InvalidOperationException("Table " + value10.Name + " does not have a clustered index");
			}
			if (num3 > 1)
			{
				throw new InvalidOperationException("Table " + value10.Name + " has more than one primary key");
			}
		}
		if (strictTVFCheck)
		{
			foreach (Table value12 in Tables.Values)
			{
				foreach (Index value13 in value12.Indicies.Values)
				{
					bool flag6 = false;
					foreach (TVF value14 in value12.TVFs.Values)
					{
						if (string.Compare(value14.Index.Name, value13.Name, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(ArrayToDelimitedString(value14.Restrictions, ","), ArrayToDelimitedString(value13.Columns, ","), StringComparison.OrdinalIgnoreCase) == 0)
						{
							flag6 = true;
							break;
						}
					}
					if (!flag6)
					{
						throw new InvalidOperationException("Index " + value13.Name + " does not have a TVF that uses all columns");
					}
				}
			}
		}
		foreach (Table value15 in Tables.Values)
		{
			foreach (Index value16 in value15.Indicies.Values)
			{
				foreach (Column column3 in value16.Columns)
				{
					if (column3.GetType() == typeof(ComputedColumn))
					{
						throw new InvalidOperationException("Index " + value16.Name + " uses computed column " + column3.Name);
					}
				}
			}
		}
		if (strictIndexNameCheck)
		{
			foreach (Table value17 in Tables.Values)
			{
				foreach (Index value18 in value17.Indicies.Values)
				{
					string text = ArrayToDelimitedString(value18.Columns, ",");
					foreach (Index value19 in value17.Indicies.Values)
					{
						string text2 = ArrayToDelimitedString(value19.Columns, ",") + ",";
						if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(value18.WhereClause) || string.IsNullOrEmpty(value19.WhereClause)))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Index {0} is a substring of {1}, Columns: [{2}], [{3}]", value18.Name, value19.Name, text, text2));
						}
					}
				}
			}
		}
		foreach (Table value20 in Tables.Values)
		{
			foreach (Index value21 in value20.Indicies.Values)
			{
				if (value21.FillFactorSetting == FillFactor.Default && (value21.Columns[0] is IdentityColumn || value21.Columns[0].BaseType == SqlDbType.DateTime || value21.Columns[0].BaseType == SqlDbType.DateTime2))
				{
					throw new InvalidOperationException("Index " + value21.Name + " starts with IDENTITY or datetime column but does not a specific FillFactor set. Suggested use is FillFactor.FULL");
				}
			}
		}
		foreach (StoredProcedure value22 in StoredProcedures.Values)
		{
			value22.Verify();
		}
	}

	internal void CheckTVFUsage(string pthSqlFile)
	{
		List<string> list = new List<string>();
		foreach (Table value in Tables.Values)
		{
			foreach (TVF value2 in value.TVFs.Values)
			{
				foreach (string allName in value2.GetAllNames())
				{
					list.Add(allName);
				}
			}
		}
		Regex regex = new Regex(TVF.s_TVFRegex, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);
		using TextReader textReader = File.OpenText(pthSqlFile);
		string text = null;
		while ((text = textReader.ReadLine()) != null)
		{
			MatchCollection matchCollection = regex.Matches(text);
			for (int i = 0; i < matchCollection.Count; i++)
			{
				string text2 = matchCollection[i].Value.Trim();
				bool flag = false;
				bool flag2 = false;
				foreach (string item in list)
				{
					if (string.Compare(text2, item, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = true;
						break;
					}
					if (text2.Contains("Chinese_Simplified_Pinyin_160"))
					{
						flag2 = true;
					}
				}
				if (!flag && !flag2)
				{
					throw new InvalidOperationException("TVFs : ERROR " + text2 + " referenced in file " + pthSqlFile + " is not defined.");
				}
			}
		}
	}

	internal void GenerateConstraintScript(TextWriter tw)
	{
		tw.WriteLine("DECLARE @rowc int");
		foreach (Table value in Tables.Values)
		{
			foreach (Index value2 in value.Indicies.Values)
			{
				if (Index.IsIndexTypeUnique(value2.Type))
				{
					string arg = ArrayToDelimitedString(value2.Columns, ",");
					tw.WriteLine("\r\nSELECT @rowc=COUNT(1) FROM {0} GROUP BY {1} HAVING COUNT(1) > 1\r\nIF @rowc <> 0 SELECT 'UNIQUE CONSTRAINT {2} FAILED'", value2.Table.Name, arg, value2.Name);
					tw.WriteLine();
				}
			}
		}
		for (int i = 0; i < m_chkconstraint.Count; i++)
		{
			CheckConstraint checkConstraint = m_chkconstraint[i];
			tw.WriteLine("\r\nSELECT @rowc=COUNT(1) FROM {0} WHERE {1}\r\nIF @rowc <> 0 SELECT 'CHECK CONSTRAINT {2} {3} FAILED'", checkConstraint.Table.Name, checkConstraint.Condition, checkConstraint.Name, i);
			tw.WriteLine();
		}
		for (int j = 0; j < m_multicons.Count; j++)
		{
			ForeignKeyConstraint[] array = m_multicons[j];
			ForeignKeyConstraint foreignKeyConstraint = array[0];
			string text = "";
			for (int k = 0; k < array.Length; k++)
			{
				ForeignKeyConstraint foreignKeyConstraint2 = array[k];
				if (text.Length != 0)
				{
					text += " UNION ";
				}
				text += string.Format(CultureInfo.InvariantCulture, "SELECT 1 FROM {0} AS RIGHTTABLE{1} WHERE {2}", new object[3]
				{
					foreignKeyConstraint2.RightTable.Name,
					k,
					foreignKeyConstraint2.GetRightPredAndLeftRightJoin("LEFTTABLE", "RIGHTTABLE" + k.ToString(CultureInfo.InvariantCulture))
				});
			}
			tw.WriteLine("\r\nSELECT @rowc=COUNT(1) FROM {0} AS LEFTTABLE WITH (NOLOCK) WHERE {1}\r\n    AND NOT EXISTS ({2})\r\nIF @rowc <> 0 SELECT 'MULTI FK CONSTRAINT {3} FAILED'", foreignKeyConstraint.LeftTable.Name, foreignKeyConstraint.GetLeftPredicate("LEFTTABLE"), text, "MULTI CONSTRAINT " + j);
			tw.WriteLine();
		}
		foreach (ForeignKeyConstraint value3 in m_ForeignKeyConstraints.Values)
		{
			tw.WriteLine("\r\nSELECT @rowc=COUNT(1) FROM {0} AS LEFTTABLE WITH (NOLOCK) WHERE {1}\r\n    AND NOT EXISTS (SELECT * FROM {2} AS RIGHTTABLE WITH (NOLOCK) WHERE {3})\r\nIF @rowc <> 0 SELECT 'FK CONSTRAINT {4} FAILED'", value3.LeftTable.Name, value3.GetLeftPredicate("LEFTTABLE"), value3.RightTable.Name, value3.GetRightPredAndLeftRightJoin("LEFTTABLE", "RIGHTTABLE"), value3.Name);
			tw.WriteLine();
		}
	}

	internal virtual string GetDropTypeOrTVPScript(bool leadingSpaceForDrop)
	{
		if (!UseSchemaNameInTypeAndTvpDropScript)
		{
			return "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.types WHERE name='{0}')\r\n{2}DROP TYPE [dbo].[{0}]\r\nGO";
		}
		return "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.types as t WHERE SCHEMA_NAME(t.schema_id) = '{1}' AND t.name = '{0}')\r\nDROP TYPE [{1}].[{0}]\r\nGO";
	}

	internal virtual void GenerateTVP(TableValuedParameter tvp, TextWriter tw, SPDatabaseObjectPermissionManager permMgr, bool dropExisting = true)
	{
		if (dropExisting)
		{
			tw.WriteLine(GetDropTypeOrTVPScript(leadingSpaceForDrop: false), tvp.Name, SchemaName, "");
		}
		tvp.GenerateCreateScript(tw, this);
		if (permMgr != null)
		{
			string grantPermissionScript = permMgr.GetGrantPermissionScript(tvp.Name, DatabaseObjectType.UserDefinedType, SchemaName);
			tw.WriteLine(grantPermissionScript);
		}
		tw.WriteLine("\r\nGO");
	}

	internal virtual void GenerateCustomTypes(TextWriter tw, bool dropExisting)
	{
		foreach (CustomType value in m_types.Values)
		{
			if (dropExisting)
			{
				tw.WriteLine(GetDropTypeOrTVPScript(leadingSpaceForDrop: true), value.Name, SchemaName, "    ");
			}
			tw.WriteLine("\r\nCREATE TYPE [{2}].[{0}] FROM {1}\r\nGO", value.Name, SqlDbTypeToString(value.Type, value.Size), SchemaName);
		}
		foreach (TableValuedParameter value2 in m_tvps.Values)
		{
			GenerateTVP(value2, tw, null);
		}
	}

	internal virtual void GenerateCustomSchema(TextWriter tw, bool dropExisting)
	{
		if (!string.Equals(SchemaName, "dbo", StringComparison.InvariantCultureIgnoreCase))
		{
			if (dropExisting)
			{
				tw.WriteLine("\r\nif exists(select * from sys.schemas where name = '{0}')\r\nbegin\r\n\tDROP SCHEMA {0}\r\nEND\r\nGO\r\n", SchemaName);
			}
			tw.WriteLine("\r\nif not exists(select * from sys.schemas where name = '{0}')\r\nbegin\r\n\texec('CREATE SCHEMA {0}')\r\nEND\r\nGO\r\n", SchemaName);
		}
	}

	internal virtual void GenerateNewTable(Table t, TextWriter tw, SPDatabaseObjectPermissionManager permMgr, bool upgrade = false)
	{
		GenerateTable(t, tw, !upgrade, upgrade, permMgr);
		GenerateTableOption(t, tw, emitGo: true);
		GenerateTableIndicies(t, tw, dropExisting: false, createIfNotExists: true);
		GenerateTableIndexOption(t, tw);
		GenerateTableTVF(t, tw, dropExisting: true, permMgr);
	}

	internal virtual void GenerateTable(Table t, TextWriter tw, bool dropExisting, bool createIfNotExists, SPDatabaseObjectPermissionManager permMgr)
	{
		StringBuilder stringBuilder = new StringBuilder(t.SchemaColumns.Count * 20);
		foreach (Column value in t.SchemaColumns.Values)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(",\r\n    ");
			}
			else
			{
				stringBuilder.Append("\r\n    ");
			}
			stringBuilder.Append(value.ToString());
		}
		if (dropExisting)
		{
			tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[{1}].[{0}]') AND TYPE_DESC=N'USER_TABLE')\r\nDROP TABLE [{1}].[{0}]\r\nGO", t.Name, SchemaName);
		}
		if (createIfNotExists)
		{
			tw.WriteLine("\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[{1}].[{0}]') AND TYPE_DESC=N'USER_TABLE')\r\nBEGIN", t.Name, SchemaName);
		}
		tw.WriteLine("\r\nCREATE TABLE [{2}].[{0}]\r\n(\r\n    {1}\r\n)", t.Name, stringBuilder, SchemaName);
		if (createIfNotExists)
		{
			tw.WriteLine("\r\nEND");
		}
		tw.WriteLine("GO");
		if (permMgr != null)
		{
			string grantPermissionScript = permMgr.GetGrantPermissionScript(t.Name, DatabaseObjectType.Table, SchemaName);
			tw.WriteLine(grantPermissionScript);
			tw.WriteLine("GO");
		}
	}

	internal virtual void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
	{
		tw.WriteLine("\r\n\r\n--------------------------------------------------\r\n--SqlSchema GenerateTables\r\n--------------------------------------------------\r\n");
		foreach (Table value in Tables.Values)
		{
			GenerateTable(value, tw, dropExisting, createIfNotExists, null);
		}
	}

	internal virtual void GenerateTableOption(Table t, TextWriter tw, bool emitGo)
	{
		tw.WriteLine("\r\nALTER TABLE [{0}].[{1}] SET(LOCK_ESCALATION = {2})\r\n{3}", SchemaName, t.Name, t.AllowLockEscalation ? "TABLE" : "DISABLE", emitGo ? "GO" : "");
		if (t.LargeValuesOffRow != LargeValueTypesOffRowOption.NotApplicable)
		{
			tw.WriteLine("\r\nEXEC sp_tableoption N'[{0}].[{1}]','large value types out of row','{2}'\r\n{3}", SchemaName, t.Name, (t.LargeValuesOffRow == LargeValueTypesOffRowOption.On) ? "ON" : "OFF", emitGo ? "GO" : "");
		}
	}

	internal virtual void GenerateTableOptions(TextWriter tw)
	{
		tw.WriteLine("\r\n\r\n--------------------------------------------------\r\n--SqlSchema GenerateTableOptions\r\n--------------------------------------------------\r\n");
		foreach (Table value in Tables.Values)
		{
			GenerateTableOption(value, tw, emitGo: true);
		}
	}

	internal void GenerateServerOptions(TextWriter tw)
	{
		tw.WriteLine("\r\n--DELETE_SQL_AZURE_START\r\nIF (SERVERPROPERTY('EngineEdition') != 5)\r\nBegin\r\nDeclare @nonAzureSupportedCommand nvarchar(max)\r\nSet @nonAzureSupportedCommand = 'IF (SELECT value FROM sys.configurations WHERE name = ''max degree of parallelism'') <> 1\r\nBEGIN\r\n    exec sp_configure ''show advanced options'', 1;\r\n    RECONFIGURE WITH OVERRIDE;\r\n    exec sp_configure ''max degree of parallelism'', 1;\r\n    RECONFIGURE WITH OVERRIDE;\r\nEND'\r\nexec (@nonAzureSupportedCommand)\r\nEnd\r\n--DELETE_SQL_AZURE_END\r\n");
	}

	internal virtual void GenerateDatabaseOptions(TextWriter tw)
	{
	}

	internal virtual void GenerateConstraints(TextWriter tw, bool dropExisting, bool createIfNotExists)
	{
		foreach (CheckConstraint item in m_chkconstraint)
		{
			if (dropExisting)
			{
				tw.WriteLine("\r\nIF EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{2}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\n    ALTER TABLE [{2}].[{1}] DROP CONSTRAINT [{0}]\r\nGO", item.Name, item.Table.Name, SchemaName);
			}
			if (createIfNotExists)
			{
				tw.WriteLine("\r\nIF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\nBEGIN", item.Name, SchemaName);
			}
			tw.WriteLine("\r\nALTER TABLE [{3}].[{0}] ADD CONSTRAINT [{1}] CHECK\r\n    ( {2} )", item.Table.Name, item.Name, item.Condition, SchemaName);
			if (createIfNotExists)
			{
				tw.WriteLine("END");
			}
			tw.WriteLine("GO");
		}
		foreach (Table value in Tables.Values)
		{
			foreach (Index value2 in value.Indicies.Values)
			{
				if (value2 is UniqueConstraint uniqueConstraint)
				{
					if (dropExisting)
					{
						tw.WriteLine("\r\nIF EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{2}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\n    ALTER TABLE [{2}].[{1}] DROP CONSTRAINT [{0}]\r\nGO", uniqueConstraint.Name, uniqueConstraint.Table.Name, SchemaName);
					}
					if (createIfNotExists)
					{
						tw.WriteLine("\r\nIF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\nBEGIN", uniqueConstraint.Name, SchemaName);
					}
					tw.WriteLine("\r\nALTER TABLE [{5}].[{0}] ADD CONSTRAINT [{1}] UNIQUE {2}\r\n    ( {3} )\r\n    WITH (FILLFACTOR = {4}) --DELETE_SQL_AZURE", uniqueConstraint.Table.Name, uniqueConstraint.Name, Index.IsIndexTypeClustered(uniqueConstraint.Type) ? "CLUSTERED" : "NONCLUSTERED", ArrayToDelimitedString(uniqueConstraint.Columns, ","), value2.FillFactorText, SchemaName);
					if (createIfNotExists)
					{
						tw.WriteLine("END");
					}
					tw.WriteLine("GO");
				}
			}
		}
		foreach (ForeignKeyConstraint value3 in m_ForeignKeyConstraints.Values)
		{
			if (dropExisting)
			{
				tw.WriteLine("\r\nIF EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{2}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\n    ALTER TABLE [{2}].[{1}] DROP CONSTRAINT [{0}]\r\nGO", value3.Name, value3.LeftTable.Name, SchemaName);
			}
			if (createIfNotExists)
			{
				tw.WriteLine("\r\nIF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\nBEGIN", value3.Name, SchemaName);
			}
			tw.WriteLine("\r\nALTER TABLE [{6}].[{0}] ADD CONSTRAINT [{1}] FOREIGN KEY\r\n    ( {2} )\r\nREFERENCES [{6}].[{3}]\r\n    ( {4} )\r\n{5}", value3.LeftTable.Name, value3.Name, ArrayToDelimitedString(value3.LeftCols, ","), value3.RightTable.Name, ArrayToDelimitedString(value3.RightCols, ","), ForeignKeyConstraint.GetFKOptionsAsString(value3.Options), SchemaName);
			if (createIfNotExists)
			{
				tw.WriteLine("END");
			}
			tw.WriteLine("GO");
		}
	}

	internal virtual void GenerateTableIndicies(Table t, TextWriter tw, bool dropExisting, bool createIfNotExists)
	{
		foreach (Index value in t.Indicies.Values)
		{
			if (value is UniqueConstraint)
			{
				continue;
			}
			string text = string.Empty;
			for (int i = 0; i < value.Columns.Count; i++)
			{
				if (text.Length != 0)
				{
					text += ", ";
				}
				text = text + "[" + value.Columns[i].Name + "]";
				if (value.SortColumnAsc != null && !value.SortColumnAsc[i])
				{
					text += " DESC";
				}
			}
			if (dropExisting)
			{
				throw new InvalidOperationException("TODO miteshp: nyi");
			}
			if (Index.IsIndexTypePK(value.Type))
			{
				if (createIfNotExists)
				{
					tw.WriteLine("\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[{1}].[{0}]'))\r\nBEGIN", value.Name, SchemaName);
				}
				tw.WriteLine("\r\n    ALTER TABLE [{4}].[{0}] ADD CONSTRAINT [{1}] PRIMARY KEY {2} ({3})", t.Name, value.Name, Index.IsIndexTypeClustered(value.Type) ? "CLUSTERED" : "NONCLUSTERED", text, SchemaName);
			}
			else
			{
				if (createIfNotExists)
				{
					tw.WriteLine("\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[{2}].[{0}]') AND name = '{1}')\r\nBEGIN", t.Name, value.Name, SchemaName);
				}
				tw.WriteLine("\r\n    CREATE {2}{3} INDEX [{1}] ON [{7}].[{0}] ({4}) {5}{6}", t.Name, value.Name, Index.IsIndexTypeUnique(value.Type) ? "UNIQUE " : "", Index.IsIndexTypeClustered(value.Type) ? "CLUSTERED" : "NONCLUSTERED", text, (value.IncludeColumns == null) ? "" : ("INCLUDE (" + ArrayToDelimitedString(value.IncludeColumns, ",") + ")"), value.WhereClause, SchemaName);
			}
			if (createIfNotExists)
			{
				tw.WriteLine("\r\nEND");
			}
			tw.WriteLine("GO");
		}
	}

	internal virtual void GenerateIndicies(TextWriter tw, bool dropExisting, bool createIfNotExists)
	{
		foreach (Table value in Tables.Values)
		{
			GenerateTableIndicies(value, tw, dropExisting, createIfNotExists);
		}
	}

	internal virtual void GenerateTableIndexOption(Table t, TextWriter tw)
	{
		foreach (Index value in t.Indicies.Values)
		{
			tw.WriteLine("\r\nIF (EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE fill_factor <> {0} AND name='{1}' AND object_id=object_id(N'[{3}].[{2}]'))\r\nOR EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE no_recompute = 0 AND name='{1}' AND object_id=object_id(N'[{3}].[{2}]')))\r\nBEGIN\r\nALTER INDEX [{1}] ON [{3}].[{2}] REBUILD WITH (ONLINE=OFF,STATISTICS_NORECOMPUTE=ON\r\n    ,FILLFACTOR={0} --DELETE_SQL_AZURE\r\n    )\r\nEND\r\nGO", value.FillFactorText, value.Name, t.Name, SchemaName);
		}
	}

	internal virtual void GenerateIndexOptions(TextWriter tw)
	{
		foreach (Table value in Tables.Values)
		{
			GenerateTableIndexOption(value, tw);
		}
	}

	internal virtual void GenerateTableTVF(Table t, TextWriter tw, bool dropExisting, SPDatabaseObjectPermissionManager permMgr)
	{
		foreach (TVF value in t.TVFs.Values)
		{
			value.GenerateTVF(tw, addForceSeek: true, dropExisting, permMgr, SchemaName);
		}
	}

	internal virtual void GenerateTVFs(TextWriter tw, bool dropExisting)
	{
		foreach (Table value in Tables.Values)
		{
			GenerateTableTVF(value, tw, dropExisting, null);
		}
	}

	internal virtual void GenerateDropStoredProceduresWithTVP(TextWriter tw)
	{
		foreach (StoredProcedure value in StoredProcedures.Values)
		{
			if (value.HasTVPParameter)
			{
				value.GenerateDropStoredProcedure(tw, SchemaName);
			}
		}
	}

	internal virtual void GenerateStoredProcedures(TextWriter tw, bool dropExisting)
	{
		GenerateStoredProcedures(tw, dropExisting, dropExisting);
	}

	internal virtual void GenerateStoredProcedures(TextWriter tw, bool dropExistingWithTVP, bool dropExistingWithoutTVP)
	{
		foreach (StoredProcedure value in StoredProcedures.Values)
		{
			value.GenerateStoredProcedure(tw, dropExistingWithTVP, dropExistingWithoutTVP, SchemaName);
		}
	}

	internal virtual void GenerateRoles(TextWriter tw)
	{
		foreach (Role value in Roles.Values)
		{
			value.GenerateSql(tw);
		}
	}

	internal UniqueConstraint AddUniqueConstraint(Table tbl, string[] uniqCols)
	{
		return AddUniqueConstraint("UNIQCONS_" + tbl.Name + "_" + ArrayToDelimitedString(uniqCols, "_"), tbl, uniqCols);
	}

	internal UniqueConstraint AddUniqueConstraint(string consName, Table tbl, params string[] uniqCols)
	{
		return AddUniqueConstraint(consName, tbl, clustered: false, uniqCols);
	}

	internal UniqueConstraint AddUniqueConstraint(string consName, Table tbl, bool clustered, params string[] uniqCols)
	{
		return AddUniqueConstraint(consName, tbl, clustered, FillFactor.Default, uniqCols);
	}

	internal UniqueConstraint AddUniqueConstraint(string consName, Table tbl, bool clustered, FillFactor fillFactor, params string[] uniqCols)
	{
		UniqueConstraint uniqueConstraint = new UniqueConstraint(consName, tbl, clustered, fillFactor, uniqCols);
		tbl.Indicies.Add(uniqueConstraint.Name, uniqueConstraint);
		return uniqueConstraint;
	}

	internal void AddMultiFKConstraint(params ForeignKeyConstraint[] cons)
	{
		string name = cons[0].LeftTable.Name;
		string text = ArrayToDelimitedString(cons[0].LeftCols, ",");
		foreach (ForeignKeyConstraint foreignKeyConstraint in cons)
		{
			if (foreignKeyConstraint.LeftTable.Name != name || ArrayToDelimitedString(foreignKeyConstraint.LeftCols, ",") != text)
			{
				throw new InvalidOperationException("Multi FK constraint must have the same left table for each constraint");
			}
		}
		m_multicons.Add(cons);
	}

	internal void AddFKConstraint(string fkConsName, Table tblA, string[] tblACols, string tblBName, string[] tblBCols, ForeignKeyConstraint.FKOptions opts)
	{
		AddFKConstraint(fkConsName, tblA, tblACols, null, tblBName, tblBCols, null, opts);
	}

	public void AddForeignKeyConstraint(ForeignKeyConstraint constraint)
	{
		if (constraint == null)
		{
			throw new ArgumentNullException("constraint");
		}
		m_ForeignKeyConstraints.Add(constraint.Name, constraint);
	}

	internal void AddFKConstraint(Table tblA, string[] tblACols, string tblBName, string[] tblBCols)
	{
		AddFKConstraint(tblA, tblACols, null, tblBName, tblBCols, null);
	}

	internal void AddFKConstraint(Table tblA, string[] tblACols, string[] tblAExps, string tblBName, string[] tblBCols, string[] tblBExps)
	{
		AddFKConstraint("FKCONS_" + tblA.Name + "_" + tblBName + "_" + ArrayToDelimitedString(tblACols, ","), tblA, tblACols, tblAExps, tblBName, tblBCols, tblBExps, ForeignKeyConstraint.FKOptions.None);
	}

	internal void AddFKConstraint(string fkConsName, Table tblA, string[] tblACols, string[] tblAExps, string tblBName, string[] tblBCols, string[] tblBExps, ForeignKeyConstraint.FKOptions opts)
	{
		m_ForeignKeyConstraints.Add(fkConsName, new ForeignKeyConstraint(this, fkConsName, tblA, tblACols, tblAExps, tblBName, tblBCols, tblBExps, opts));
	}

	internal void AddRangeConstraint(Table tbl, string colName, Type enumType)
	{
		if (!(enumType != null))
		{
			return;
		}
		Array values = Enum.GetValues(enumType);
		string[] array = new string[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			if (Enum.GetUnderlyingType(enumType) == typeof(byte))
			{
				array[i] = ((byte)values.GetValue(i)).ToString(CultureInfo.InvariantCulture);
				continue;
			}
			if (Enum.GetUnderlyingType(enumType) == typeof(int))
			{
				array[i] = ((int)values.GetValue(i)).ToString(CultureInfo.InvariantCulture);
				continue;
			}
			throw new InvalidOperationException("Invalid data type in AddRangeConstraint");
		}
		AddRangeConstraint(tbl, colName, array);
	}

	internal void AddRangeConstraint(Table tbl, string colName, string[] validValues)
	{
		m_chkconstraint.Add(new CheckSetConstraint(tbl, colName, validValues));
	}

	internal void AddRangeBoundedConstraint(string name, Table tbl, string colName, string lowerBound, string upperBound)
	{
		m_chkconstraint.Add(new CheckBoundedRangeConstraint(name, tbl, colName, lowerBound, upperBound));
	}

	internal void AddExactValueConstraint(string name, Table tbl, string colName, string value)
	{
		m_chkconstraint.Add(new CheckExactValueConstraint(name, tbl, colName, value));
	}

	internal void AddNotEqualConstraint(string name, Table tbl, string colName, string value)
	{
		m_chkconstraint.Add(new CheckNotEqualConstraint(name, tbl, colName, value));
	}

	internal void AddSizeConstraint(Table tblA, string[] tblAFKCols, string tblASizeCol, string tblBName, string[] tblBFKCols, string tblBDataCol)
	{
	}

	internal void AddTVF(string tableNamePrefix, string tvfNameSuffix, Index idx, params Restriction[] args)
	{
		AddTVF(tableNamePrefix, tvfNameSuffix, idx, TVF.LockHint.None, ColumnCollection.AllColumns, args);
	}

	internal virtual void AddTVF(string tvfName, Index idx, params Restriction[] args)
	{
		AddTVF(tvfName, idx, TVF.LockHint.None, ColumnCollection.AllColumns, args);
	}

	internal virtual void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, params Restriction[] args)
	{
		AddTVF(tvfName, idx, lockHints, ColumnCollection.AllColumns, args);
	}

	internal virtual void AddTVF(string tvfName, Index idx, ColumnCollection cols, params Restriction[] args)
	{
		AddTVF(tvfName, idx, TVF.LockHint.None, cols, args);
	}

	internal virtual void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, ColumnCollection cols, params Restriction[] args)
	{
		AddTVF(tvfName, idx, lockHints, ForceSeekOptions.IndexHint, cols, args);
	}

	internal void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, ForceSeekOptions fsOption, ColumnCollection cols, params Restriction[] args)
	{
		tvfName = tvfName.Substring(4);
		int num = tvfName.IndexOf('_');
		if (tvfName.StartsWith(idx.Table.Name, StringComparison.OrdinalIgnoreCase))
		{
			num = idx.Table.Name.Length;
		}
		string tableNamePrefix = tvfName.Substring(0, num);
		string tvfNameSuffix = tvfName.Substring(num + 1, tvfName.Length - (num + 1));
		AddTVF(tableNamePrefix, tvfNameSuffix, idx, lockHints, fsOption, cols, args);
	}

	internal void AddTVF(string tableNamePrefix, string tvfNameSuffix, Index idx, TVF.LockHint lockhints, ColumnCollection cols, params Restriction[] args)
	{
		AddTVF(tableNamePrefix, tvfNameSuffix, idx, lockhints, ForceSeekOptions.IndexHint, cols, args);
	}

	internal void AddTVF(string tableNamePrefix, string tvfNameSuffix, Index idx, TVF.LockHint lockhints, ForceSeekOptions fsOption, ColumnCollection cols, params Restriction[] args)
	{
		idx.Table.TVFs.Add("TVF_" + tableNamePrefix + "_" + tvfNameSuffix, new TVF(SchemaName, tableNamePrefix, tvfNameSuffix, idx, null, forPaging: false, lockhints, fsOption, cols, args));
	}

	internal void AddTVFWithColsFromTVF(string tvfName, string tvfFromName, Table tbl, ColumnCollection cols)
	{
		TVF tVF = tbl.TVFs[tvfFromName];
		Index index = tVF.Index;
		TVF.LockHint lockHints = tVF.LockHints;
		int count = tVF.Restrictions.Count;
		Restriction[] array = new Restriction[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = tVF.Restrictions[i];
		}
		AddTVF(tvfName, index, lockHints, cols, array);
	}

	internal void AddTVFWithUnionAllForLastParam(string tableNamePrefix, string tvfNameSuffix, Index idx, Index ciIndexForUnion, params Restriction[] args)
	{
		AddTVFWithUnionAllForLastParam(tableNamePrefix, tvfNameSuffix, idx, ciIndexForUnion, TVF.LockHint.None, args);
	}

	internal void AddTVFWithUnionAllForLastParam(string tableNamePrefix, string tvfNameSuffix, Index idx, Index ciIndexForUnion, TVF.LockHint lockhints, params Restriction[] args)
	{
		idx.Table.TVFs.Add("TVF_" + tableNamePrefix + "_" + tvfNameSuffix, new TVF(tableNamePrefix, tvfNameSuffix, idx, ciIndexForUnion, lockhints, ColumnCollection.AllColumns, args));
	}

	internal void AddPagedTVF(string tvfName, Index idx, TVF.LockHint lockhints, Restriction[] restrictions)
	{
		string text = tvfName.Substring(4);
		int num = text.IndexOf('_');
		if (text.StartsWith(idx.Table.Name, StringComparison.OrdinalIgnoreCase))
		{
			num = idx.Table.Name.Length;
		}
		string functionBase = text.Substring(0, num);
		string functionSuffix = text.Substring(num + 1, text.Length - (num + 1));
		idx.Table.TVFs.Add(tvfName, new TVF(functionBase, functionSuffix, idx, null, forPaging: true, lockhints, ColumnCollection.AllColumns, restrictions));
	}

	internal StoredProcedure AddStoredProcedure(string name, string body, params StoredProcedureParameter[] args)
	{
		StoredProcedure storedProcedure = new StoredProcedure(name, body, args);
		m_storedprocedures.Add(name, storedProcedure);
		return storedProcedure;
	}

	internal TableValuedParameter AddTableValuedType(string typeName, params Column[] columns)
	{
		TableValuedParameter tableValuedParameter = new TableValuedParameter(typeName, columns);
		m_tvps.Add(typeName, tableValuedParameter);
		return tableValuedParameter;
	}

	internal CustomType AddCustomType(string typeName, SqlDbType type)
	{
		return AddCustomType(typeName, type, 0);
	}

	internal CustomType AddCustomType(string typeName, SqlDbType type, int size)
	{
		CustomType customType = new CustomType(typeName, type, size);
		m_types.Add(customType.Name, customType);
		return customType;
	}

	internal Table AddTable(string name, PartitionOptions partOptions, LargeValueTypesOffRowOption blobValues, string partitionKeyCol, params Column[] columns)
	{
		return AddTable(name, partOptions, blobValues, allowLockEscalation: false, partitionKeyCol, columns);
	}

	internal Table AddTable(string name, PartitionOptions shouldBackupRestore, LargeValueTypesOffRowOption blobValues, bool allowLockEscalation, string partitionKeyCol, params Column[] columns)
	{
		Table table = new Table(name, shouldBackupRestore, blobValues, allowLockEscalation, partitionKeyCol, columns);
		Tables.Add(table.Name, table);
		foreach (Column column in columns)
		{
			if (column.DefaultConstraintName != null)
			{
				m_defaultconstraints.Add(column.DefaultConstraintName, column.DefaultConstraintName);
			}
		}
		return table;
	}

	public void AddTable(Table table)
	{
		if (table == null)
		{
			throw new ArgumentNullException("table");
		}
		Tables.Add(table.Name, table);
	}

	public void AddIndex(Index index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		Indicies.Add(index.Name, index);
		index.Table.Indicies.Add(index.Name, index);
	}

	internal Index AddIndex(string idxName, Table tbl, IndexType type, params string[] cols)
	{
		return AddFilteredIndex(idxName, tbl, type, FillFactor.Default, cols, null, null, null);
	}

	internal Index AddIndex(string idxName, Table tbl, IndexType type, FillFactor fillfactor, params string[] cols)
	{
		return AddFilteredIndex(idxName, tbl, type, fillfactor, cols, null, null, null);
	}

	internal Index AddIndex(string name, Table table, IndexType type, FillFactor fillfactor, string[] columns, bool[] sortAsc, string[] includeCols)
	{
		return AddFilteredIndex(name, table, type, fillfactor, columns, sortAsc, includeCols, null);
	}

	internal Index AddFilteredIndex(string name, Table table, IndexType type, FillFactor fillfactor, string[] columns, bool[] sortAsc, string[] includeCols, string whereClause)
	{
		Index index = new Index(name, table, type, fillfactor, columns, sortAsc, includeCols, whereClause);
		AddIndex(index);
		return index;
	}

	internal Role AddRole(string name, StringBuilder access)
	{
		Role role = new Role(name, access);
		Roles.Add(role.Name, role);
		return role;
	}

	internal Role AddRole(string name, SPRolePerms defaultRole)
	{
		return defaultRole switch
		{
			SPRolePerms.SPReadOnly => AddRole(name, new StringBuilder(string.Format(CultureInfo.InvariantCulture, strSPReadOnly, new object[2]
			{
				SchemaName,
				SchemaName.ToUpper(CultureInfo.InvariantCulture)
			}))), 
			SPRolePerms.SPDataAccess => AddRole(name, new StringBuilder(string.Format(CultureInfo.InvariantCulture, strSPDataAccess, new object[2]
			{
				SchemaName,
				SchemaName.ToUpper(CultureInfo.InvariantCulture)
			}))), 
			_ => null, 
		};
	}

	internal void AddDefaultRoles()
	{
		AddRole("SPReadOnly", SPRolePerms.SPReadOnly);
		Role role = AddRole("SPDataAccess", SPRolePerms.SPDataAccess);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Table value in Tables.Values)
		{
			foreach (TVF value2 in value.TVFs.Values)
			{
				List<string> allNames = value2.GetAllNames();
				foreach (string item in allNames)
				{
					stringBuilder.Clear();
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\nSELECT\r\n    @num = COUNT(1)\r\nFROM\r\n    INFORMATION_SCHEMA.ROUTINES\r\nWHERE\r\n    ROUTINE_SCHEMA = '{1}'\r\nAND ROUTINE_NAME = '", new object[2]
					{
						SchemaName,
						SchemaName.ToUpper(CultureInfo.InvariantCulture)
					}));
					stringBuilder.Append(item);
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "'\r\nIF @num = 1\r\nBEGIN\r\n    GRANT UPDATE, DELETE ON [{0}].[", new object[1] { SchemaName }));
					stringBuilder.Append(item);
					stringBuilder.Append("] TO [SPDataAccess]\r\nEND");
					role.AddPermission(stringBuilder);
				}
			}
		}
	}

	internal virtual string GetCopyTableSql(Table table, string qualifiedSourceTableName, string qualifiedDestinationTableName, string sqlWhere, string dstCols, string srcCols, bool useBatching)
	{
		return string.Empty;
	}
}
