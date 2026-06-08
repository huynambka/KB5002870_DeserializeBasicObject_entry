using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal static class SqlUtil
{
	internal const string DefaultUserSchema = "Access";

	internal const string AccessSchema = "AccessSystem";

	internal const string AccessRuntimeSchema = "AccessRunTime";

	internal const string SqlDbTypeMaxWidth = "Max";

	internal const string SqlTimeDefaultWidth = "3";

	internal const string SqlDateTimeDefaultWidth = "3";

	internal const string SqlNVarCharDefaultWidth = "4000";

	internal const string SqlDecimalDefaultPrecision = "28";

	internal const string SqlDecimalDefaultScale = "6";

	internal const string SharedSqlObjectTypeNumber = "100";

	internal const string SharedLinkObjectTypeNumber = "101";

	internal static SqlString ObjectDependencies = SqlString.QualifiedIdentifier("AccessSystem", "ObjectDependencies");

	internal static SqlString ObjectSelect = SqlString.QualifiedIdentifier("AccessSystem", "ObjectSelect");

	internal static SqlString Objects = SqlString.QualifiedIdentifier("AccessSystem", "Objects");

	internal static SqlString MultiValuesMappings = SqlString.QualifiedIdentifier("AccessSystem", "MultipleValueMappingRelationship");

	internal static object ToNullableSqlValue(object value)
	{
		if (value != null)
		{
			return value;
		}
		return DBNull.Value;
	}

	internal static T FromNullableSqlValue<T>(object value) where T : class
	{
		if (value == DBNull.Value)
		{
			return null;
		}
		return (T)value;
	}

	internal static T GetValueWithDefault<T>(SqlDataReader reader, int columnIndex, T defaultValue)
	{
		if (!reader.IsDBNull(columnIndex))
		{
			return (T)reader.GetValue(columnIndex);
		}
		return defaultValue;
	}

	internal static T GetValueWithDefault<T, U>(IDataReader reader, U column, T defaultValue) where U : struct, IConvertible
	{
		if (!typeof(U).IsEnum)
		{
			throw new ArgumentException("U must be an enum");
		}
		int i = Convert.ToInt32(column, CultureInfo.InvariantCulture);
		if (!reader.IsDBNull(i))
		{
			return (T)reader.GetValue(i);
		}
		return defaultValue;
	}

	internal static T GetValue<T, U>(SqlDataReader reader, U column) where U : struct, IConvertible
	{
		if (!typeof(U).IsEnum)
		{
			throw new ArgumentException("U must be an enum");
		}
		int ordinal = Convert.ToInt32(column, CultureInfo.InvariantCulture);
		return (T)reader.GetValue(ordinal);
	}

	internal static T GetValue<T>(SqlDataReader reader, int columnIndex)
	{
		return (T)reader.GetValue(columnIndex);
	}

	internal static string SanitizeSqlConnectionString(string connectionString)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		sqlConnectionStringBuilder["Password"] = null;
		return sqlConnectionStringBuilder.ToString();
	}

	internal static SqlSourceType GetSqlSourceType(string value)
	{
		switch (value)
		{
		case "U":
			return SqlSourceType.Table;
		case "V":
			return SqlSourceType.View;
		case "TF":
			return SqlSourceType.TVF;
		case "IF":
			return SqlSourceType.InlineTVF;
		case "P":
			return SqlSourceType.Procedure;
		case "TR":
			return SqlSourceType.Trigger;
		default:
			ULS.SendTraceTag(3006685u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlUtil.GetSqlSourceType: Unknown type: '{0}'", value);
			return SqlSourceType.Unknown;
		}
	}

	internal static SqlDbType GetSqlDbTypeFromString(string typeString)
	{
		string udt;
		bool isMax;
		return GetSqlDbTypeFromString(typeString, out udt, out isMax);
	}

	internal static SqlDbType GetSqlDbTypeFromString(string typeString, out string udt)
	{
		bool isMax;
		return GetSqlDbTypeFromString(typeString, out udt, out isMax);
	}

	internal static SqlDbType GetSqlDbTypeFromString(string typeString, out string udt, out bool isMax)
	{
		udt = null;
		isMax = false;
		string[] array = typeString.Split(new char[2] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
		string text = array[0].ToUpperInvariant();
		string typeStringAddition = ((array.Length == 2) ? array[1] : null);
		switch (text)
		{
		case "TIMESTAMP":
			return SqlDbType.Timestamp;
		case "INT":
			return SqlDbType.Int;
		case "BIGINT":
			return SqlDbType.BigInt;
		case "FLOAT":
			return SqlDbType.Float;
		case "DECIMAL":
		case "NUMERIC":
			return SqlDbType.Decimal;
		case "VARCHAR":
			isMax = IsTypeAdditionMax(typeStringAddition);
			return SqlDbType.VarChar;
		case "NVARCHAR":
			isMax = IsTypeAdditionMax(typeStringAddition);
			return SqlDbType.NVarChar;
		case "DATE":
			return SqlDbType.Date;
		case "TIME":
			return SqlDbType.Time;
		case "DATETIME2":
			return SqlDbType.DateTime2;
		case "BIT":
			return SqlDbType.Bit;
		case "IMAGE":
			return SqlDbType.Image;
		case "VARBINARY":
			isMax = IsTypeAdditionMax(typeStringAddition);
			return SqlDbType.VarBinary;
		case "DOCUMENT":
			udt = "[AccessExternal].[Document]";
			return SqlDbType.NVarChar;
		case "USER":
			udt = "[AccessExternal].[User]";
			return SqlDbType.NVarChar;
		default:
			throw new NotImplementedException();
		}
	}

	internal static string GetStringFromSqlDbType(SqlDbType sqlType)
	{
		return sqlType.ToString() + GetWidthStringForSqlDbType(sqlType);
	}

	internal static string GetWidthStringForSqlDbType(SqlDbType sqlType)
	{
		switch (sqlType)
		{
		case SqlDbType.BigInt:
		case SqlDbType.Bit:
		case SqlDbType.Float:
		case SqlDbType.Int:
		case SqlDbType.Date:
			return string.Empty;
		case SqlDbType.Decimal:
			return "(28,6)";
		case SqlDbType.NVarChar:
		case SqlDbType.VarBinary:
		case SqlDbType.VarChar:
			return "(Max)";
		case SqlDbType.Time:
			return "(3)";
		case SqlDbType.DateTime2:
			return "(3)";
		default:
			throw new NotImplementedException();
		}
	}

	internal static string ReadSqlScript(string resourceName)
	{
		using StreamReader streamReader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName));
		return streamReader.ReadToEnd();
	}

	internal static Type GetTypeFromSqlType(SqlDbType dbType)
	{
		switch (dbType)
		{
		case SqlDbType.BigInt:
			return typeof(long);
		case SqlDbType.Int:
			return typeof(int);
		case SqlDbType.SmallInt:
			return typeof(short);
		case SqlDbType.TinyInt:
			return typeof(byte);
		case SqlDbType.Bit:
			return typeof(bool);
		case SqlDbType.Decimal:
			return typeof(decimal);
		case SqlDbType.Float:
			return typeof(double);
		case SqlDbType.UniqueIdentifier:
			return typeof(Guid);
		case SqlDbType.Time:
			return typeof(TimeSpan);
		case SqlDbType.DateTime:
		case SqlDbType.Date:
		case SqlDbType.DateTime2:
			return typeof(DateTime);
		case SqlDbType.Binary:
		case SqlDbType.Timestamp:
		case SqlDbType.VarBinary:
			return typeof(byte[]);
		case SqlDbType.Variant:
			return typeof(object);
		case SqlDbType.NText:
		case SqlDbType.NVarChar:
		case SqlDbType.Text:
		case SqlDbType.VarChar:
		case SqlDbType.Udt:
			return typeof(string);
		case SqlDbType.Image:
			return typeof(long);
		default:
			throw new NotImplementedException();
		}
	}

	private static bool IsTypeAdditionMax(string typeStringAddition)
	{
		return typeStringAddition?.Equals("Max", StringComparison.OrdinalIgnoreCase) ?? false;
	}

	internal static SqlString SetTransactionLevel(IsolationLevel isolationLevel)
	{
		SqlString sqlString = isolationLevel switch
		{
			IsolationLevel.ReadCommitted => SqlString.Constant("READ COMMITTED"), 
			IsolationLevel.Serializable => SqlString.Constant("SERIALIZABLE"), 
			IsolationLevel.Snapshot => SqlString.Constant("SNAPSHOT"), 
			IsolationLevel.RepeatableRead => SqlString.Constant("REPEATABLE READ"), 
			IsolationLevel.ReadUncommitted => SqlString.Constant("READ UNCOMMITTED"), 
			_ => throw new NotImplementedException(), 
		};
		return SqlString.Format("SET TRANSACTION ISOLATION LEVEL {0}", sqlString);
	}

	internal static string GetServerShortName(string serverName)
	{
		int num = serverName.IndexOf('.');
		if (num >= 0)
		{
			return serverName.Substring(0, num);
		}
		return serverName;
	}

	internal static bool TryExecuteScalar<T>(SecureSqlConnection connection, SqlString commandText, out T result)
	{
		bool result2 = false;
		result = default(T);
		using (SecureSqlCommand secureSqlCommand = connection.CreateCommand())
		{
			secureSqlCommand.CommandText = commandText;
			object obj = secureSqlCommand.ExecuteScalarLogged();
			if (obj != null)
			{
				result = (T)obj;
				result2 = true;
			}
		}
		return result2;
	}

	internal static List<T> ExecuteVector<T>(SecureSqlConnection connection, SqlString commandText)
	{
		List<T> list = new List<T>();
		using SecureSqlCommand secureSqlCommand = connection.CreateCommand();
		secureSqlCommand.CommandText = commandText;
		using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReader();
		while (sqlDataReader.Read())
		{
			if (!sqlDataReader.IsDBNull(0))
			{
				list.Add((T)sqlDataReader.GetValue(0));
			}
		}
		return list;
	}
}
