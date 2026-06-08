using System;
using System.Data;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

internal class DbAccessProviderObjectFactory
{
	public const string PasswordPropertyPrefix = "Password=";

	public const string MaskedPasswordProperty = "Password=********";

	public const string PwdPropertyPrefix = "PWD=";

	public const string MaskedPwdProperty = "PWD=********";

	public const string DatabaseAccessProviderPropertyName = "DatabaseAccessProvider";

	private static CodeAccessPermission oleDbPermission;

	private static CodeAccessPermission odbcPermission;

	private static CodeAccessPermission sqlPermission;

	private static CodeAccessPermission oraclePermission;

	private DbAccessProvider dbAccessProvider;

	private static CodeAccessPermission _OleDbPermission
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (oleDbPermission == null)
			{
				oleDbPermission = new OleDbPermission(PermissionState.Unrestricted);
			}
			return oleDbPermission;
		}
	}

	private static CodeAccessPermission _OdbcPermission
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (odbcPermission == null)
			{
				odbcPermission = new OdbcPermission(PermissionState.Unrestricted);
			}
			return odbcPermission;
		}
	}

	private static CodeAccessPermission _SqlPermission
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (sqlPermission == null)
			{
				sqlPermission = new SqlClientPermission(PermissionState.Unrestricted);
			}
			return sqlPermission;
		}
	}

	private static CodeAccessPermission _OraclePermission
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (oraclePermission == null)
			{
				oraclePermission = new OraclePermission(PermissionState.Unrestricted);
			}
			return oraclePermission;
		}
	}

	public DbAccessProvider DbAccessProvider => dbAccessProvider;

	public static DbAccessProviderObjectFactory CreateDbAccessProviderObjectFactory(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		DbAccessProvider dbAccessProvider = DbAccessProvider.SqlServer;
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("DatabaseAccessProvider"))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties)["DatabaseAccessProvider"];
			DbAccessProvider? dbAccessProvider2 = obj as DbAccessProvider?;
			string text = (dbAccessProvider2.HasValue ? null : (obj as string));
			if (dbAccessProvider2.HasValue)
			{
				dbAccessProvider = dbAccessProvider2.Value;
			}
			else
			{
				if (text == null)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[2] { "DatabaseAccessProvider", obj }));
				}
				dbAccessProvider = (DbAccessProvider)Enum.Parse(typeof(DbAccessProvider), text.Trim());
			}
		}
		ULS.SendTraceTag(1701143345u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Chose {0} database access provider", dbAccessProvider.ToString());
		return new DbAccessProviderObjectFactory(dbAccessProvider);
	}

	internal DbAccessProviderObjectFactory(DbAccessProvider dbAccessProvider)
	{
		this.dbAccessProvider = dbAccessProvider;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IDbConnection CreateSqlConnection(string connectionString)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return new SqlConnection(connectionString);
		}
		catch (ArgumentException ex)
		{
			string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("InvalidConnectionString"), new object[1] { MaskConnectionString(connectionString) });
			throw new InvalidMetadataPropertyException(text, (Exception)ex);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IDbConnection CreateOleDbConnection(string connectionString)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return new OleDbConnection(connectionString);
		}
		catch (ArgumentException ex)
		{
			string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("InvalidConnectionString"), new object[1] { MaskConnectionString(connectionString) });
			throw new InvalidMetadataPropertyException(text, (Exception)ex);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IDbConnection CreateOracleConnection(string connectionString)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return new OracleConnection(connectionString);
		}
		catch (ArgumentException ex)
		{
			string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("InvalidConnectionString"), new object[1] { MaskConnectionString(connectionString) });
			throw new InvalidMetadataPropertyException(text, (Exception)ex);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IDbConnection CreateOdbcConnection(string connectionString)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return new OdbcConnection(connectionString);
		}
		catch (ArgumentException ex)
		{
			string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("InvalidConnectionString"), new object[1] { MaskConnectionString(connectionString) });
			throw new InvalidMetadataPropertyException(text, (Exception)ex);
		}
	}

	public IDbConnection CreateProviderConnection(string connectionString)
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			return CreateSqlConnection(connectionString);
		}
		if (dbAccessProvider.Equals(DbAccessProvider.OleDb))
		{
			return CreateOleDbConnection(connectionString);
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Oracle))
		{
			return CreateOracleConnection(connectionString);
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Odbc))
		{
			return CreateOdbcConnection(connectionString);
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IDbCommand CreateSqlCommand()
	{
		return new SqlCommand();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IDbCommand CreateOleDbCommand()
	{
		return new OleDbCommand();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IDbCommand CreateOracleCommand()
	{
		return new OracleCommand();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IDbCommand CreateOdbcCommand()
	{
		return new OdbcCommand();
	}

	public IDbCommand CreateProviderCommand()
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			return CreateSqlCommand();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.OleDb))
		{
			return CreateOleDbCommand();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Oracle))
		{
			return CreateOracleCommand();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Odbc))
		{
			return CreateOdbcCommand();
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IDbDataParameter CreateSqlParameter()
	{
		return new SqlParameter();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IDbDataParameter CreateOleDbParameter()
	{
		return new OleDbParameter();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IDbDataParameter CreateOracleParameter()
	{
		return new OracleParameter();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IDbDataParameter CreateOdbcParameter()
	{
		return new OdbcParameter();
	}

	public IDbDataParameter CreateProviderDataParameter()
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			return CreateSqlParameter();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.OleDb))
		{
			return CreateOleDbParameter();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Oracle))
		{
			return CreateOracleParameter();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Odbc))
		{
			return CreateOdbcParameter();
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
	}

	public void SetProviderDataParameterType(IDbDataParameter parameter, DbType type)
	{
		parameter.DbType = type;
		if (type == DbType.Time && dbAccessProvider.Equals(DbAccessProvider.SqlServer) && parameter is SqlParameter sqlParameter)
		{
			sqlParameter.SqlDbType = SqlDbType.Time;
		}
	}

	public CodeAccessPermission GetProviderCasPermission()
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			return _SqlPermission;
		}
		if (dbAccessProvider.Equals(DbAccessProvider.OleDb))
		{
			return _OleDbPermission;
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Oracle))
		{
			return _OraclePermission;
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Odbc))
		{
			return _OdbcPermission;
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Stream CreateSqlStream(Type expectedNativeStreamType, IDataReader dataReader)
	{
		if (typeof(SqlBytes).Equals(expectedNativeStreamType))
		{
			return new SqlBytesStreamWrapper(((SqlDataReader)dataReader).GetSqlBytes(0));
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Stream CreateOracleStream(Type expectedNativeStreamType, IDataReader dataReader)
	{
		OracleDataReader oracleDataReader = dataReader as OracleDataReader;
		if (typeof(OracleBFile).Equals(expectedNativeStreamType))
		{
			return oracleDataReader.GetOracleBFile(0);
		}
		if (typeof(OracleLob).Equals(expectedNativeStreamType))
		{
			return oracleDataReader.GetOracleLob(0);
		}
		return null;
	}

	public Stream GetProviderStream(Type expectedNativeStreamType, IDataReader dataReader)
	{
		try
		{
			if (typeof(IDataRecord).IsAssignableFrom(dataReader.GetType()))
			{
				if (typeof(char[]).IsAssignableFrom(expectedNativeStreamType))
				{
					return new DbLobStream(dataReader, DbLobStream.StreamType.Character);
				}
				if (typeof(byte[]).IsAssignableFrom(expectedNativeStreamType))
				{
					return new DbLobStream(dataReader, DbLobStream.StreamType.Byte);
				}
			}
			if (dbAccessProvider.Equals(DbAccessProvider.SqlServer) && typeof(SqlDataReader).IsAssignableFrom(dataReader.GetType()))
			{
				Stream stream = CreateSqlStream(expectedNativeStreamType, dataReader);
				if (stream != null)
				{
					return stream;
				}
			}
			else if (dbAccessProvider.Equals(DbAccessProvider.Oracle) && typeof(OracleDataReader).IsAssignableFrom(dataReader.GetType()))
			{
				Stream stream2 = CreateOracleStream(expectedNativeStreamType, dataReader);
				if (stream2 != null)
				{
					return stream2;
				}
			}
			else if ((!dbAccessProvider.Equals(DbAccessProvider.OleDb) || !typeof(OleDbDataReader).IsAssignableFrom(dataReader.GetType())) && !dbAccessProvider.Equals(DbAccessProvider.Odbc))
			{
				throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
			}
		}
		catch (InvalidCastException innerException)
		{
			try
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnexpectedStreamType"), dbAccessProvider.ToString(), expectedNativeStreamType.FullName, dataReader.GetType().FullName, dataReader.GetFieldType(0).Name), innerException);
			}
			finally
			{
				dataReader.Close();
			}
		}
		catch (Exception ex)
		{
			try
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnexpectedStreamCreateException"), dbAccessProvider.ToString(), expectedNativeStreamType.FullName, dataReader.GetType().FullName, ex.Message, dataReader.GetFieldType(0).Name));
			}
			finally
			{
				dataReader.Close();
			}
		}
		try
		{
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_ProviderDoesNotSupportStreams"), dbAccessProvider.ToString(), expectedNativeStreamType.FullName, dataReader.GetType().FullName, dataReader.GetFieldType(0).Name));
		}
		finally
		{
			dataReader.Close();
		}
	}

	private static string MaskConnectionString(string connectionString)
	{
		string connectionString2 = MaskConnectionString(connectionString, "Password=", "Password=********");
		return MaskConnectionString(connectionString2, "PWD=", "PWD=********");
	}

	private static string MaskConnectionString(string connectionString, string passwordPropertyPrefix, string maskedPasswordProperty)
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			return connectionString;
		}
		int num = connectionString.IndexOf(passwordPropertyPrefix, StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			return connectionString;
		}
		StringBuilder stringBuilder = new StringBuilder(connectionString.Length);
		stringBuilder.Append(connectionString.Substring(0, num));
		stringBuilder.Append(maskedPasswordProperty);
		return stringBuilder.ToString();
	}
}
