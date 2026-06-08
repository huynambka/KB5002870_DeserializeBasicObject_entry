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
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x0200375E RID: 14174
	internal class DbAccessProviderObjectFactory
	{
		// Token: 0x1700A715 RID: 42773
		// (get) Token: 0x06020D2B RID: 134443 RVA: 0x00B5DF4B File Offset: 0x00B5C14B
		private static CodeAccessPermission _OleDbPermission
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				if (DbAccessProviderObjectFactory.oleDbPermission == null)
				{
					DbAccessProviderObjectFactory.oleDbPermission = new OleDbPermission(PermissionState.Unrestricted);
				}
				return DbAccessProviderObjectFactory.oleDbPermission;
			}
		}

		// Token: 0x1700A716 RID: 42774
		// (get) Token: 0x06020D2C RID: 134444 RVA: 0x00B5DF64 File Offset: 0x00B5C164
		private static CodeAccessPermission _OdbcPermission
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				if (DbAccessProviderObjectFactory.odbcPermission == null)
				{
					DbAccessProviderObjectFactory.odbcPermission = new OdbcPermission(PermissionState.Unrestricted);
				}
				return DbAccessProviderObjectFactory.odbcPermission;
			}
		}

		// Token: 0x1700A717 RID: 42775
		// (get) Token: 0x06020D2D RID: 134445 RVA: 0x00B5DF7D File Offset: 0x00B5C17D
		private static CodeAccessPermission _SqlPermission
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				if (DbAccessProviderObjectFactory.sqlPermission == null)
				{
					DbAccessProviderObjectFactory.sqlPermission = new SqlClientPermission(PermissionState.Unrestricted);
				}
				return DbAccessProviderObjectFactory.sqlPermission;
			}
		}

		// Token: 0x1700A718 RID: 42776
		// (get) Token: 0x06020D2E RID: 134446 RVA: 0x00B5DF96 File Offset: 0x00B5C196
		private static CodeAccessPermission _OraclePermission
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				if (DbAccessProviderObjectFactory.oraclePermission == null)
				{
					DbAccessProviderObjectFactory.oraclePermission = new OraclePermission(PermissionState.Unrestricted);
				}
				return DbAccessProviderObjectFactory.oraclePermission;
			}
		}

		// Token: 0x06020D2F RID: 134447 RVA: 0x00B5DFB0 File Offset: 0x00B5C1B0
		public static DbAccessProviderObjectFactory CreateDbAccessProviderObjectFactory(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			DbAccessProvider dbAccessProvider = DbAccessProvider.SqlServer;
			if (lobSystemInstanceProperties.ContainsKey("DatabaseAccessProvider"))
			{
				object obj = lobSystemInstanceProperties["DatabaseAccessProvider"];
				DbAccessProvider? dbAccessProvider2 = obj as DbAccessProvider?;
				string text = ((dbAccessProvider2 != null) ? null : (obj as string));
				if (dbAccessProvider2 != null)
				{
					dbAccessProvider = dbAccessProvider2.Value;
				}
				else
				{
					if (text == null)
					{
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[] { "DatabaseAccessProvider", obj }));
					}
					dbAccessProvider = (DbAccessProvider)Enum.Parse(typeof(DbAccessProvider), text.Trim());
				}
			}
			ULS.SendTraceTag(1701143345U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Chose {0} database access provider", new object[] { dbAccessProvider.ToString() });
			return new DbAccessProviderObjectFactory(dbAccessProvider);
		}

		// Token: 0x06020D30 RID: 134448 RVA: 0x00B5E099 File Offset: 0x00B5C299
		internal DbAccessProviderObjectFactory(DbAccessProvider dbAccessProvider)
		{
			this.dbAccessProvider = dbAccessProvider;
		}

		// Token: 0x06020D31 RID: 134449 RVA: 0x00B5E0A8 File Offset: 0x00B5C2A8
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static IDbConnection CreateSqlConnection(string connectionString)
		{
			IDbConnection dbConnection;
			try
			{
				dbConnection = new SqlConnection(connectionString);
			}
			catch (ArgumentException ex)
			{
				string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("InvalidConnectionString"), new object[] { DbAccessProviderObjectFactory.MaskConnectionString(connectionString) });
				throw new InvalidMetadataPropertyException(text, ex);
			}
			return dbConnection;
		}

		// Token: 0x06020D32 RID: 134450 RVA: 0x00B5E104 File Offset: 0x00B5C304
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static IDbConnection CreateOleDbConnection(string connectionString)
		{
			IDbConnection dbConnection;
			try
			{
				dbConnection = new OleDbConnection(connectionString);
			}
			catch (ArgumentException ex)
			{
				string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("InvalidConnectionString"), new object[] { DbAccessProviderObjectFactory.MaskConnectionString(connectionString) });
				throw new InvalidMetadataPropertyException(text, ex);
			}
			return dbConnection;
		}

		// Token: 0x06020D33 RID: 134451 RVA: 0x00B5E160 File Offset: 0x00B5C360
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static IDbConnection CreateOracleConnection(string connectionString)
		{
			IDbConnection dbConnection;
			try
			{
				dbConnection = new OracleConnection(connectionString);
			}
			catch (ArgumentException ex)
			{
				string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("InvalidConnectionString"), new object[] { DbAccessProviderObjectFactory.MaskConnectionString(connectionString) });
				throw new InvalidMetadataPropertyException(text, ex);
			}
			return dbConnection;
		}

		// Token: 0x06020D34 RID: 134452 RVA: 0x00B5E1BC File Offset: 0x00B5C3BC
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static IDbConnection CreateOdbcConnection(string connectionString)
		{
			IDbConnection dbConnection;
			try
			{
				dbConnection = new OdbcConnection(connectionString);
			}
			catch (ArgumentException ex)
			{
				string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("InvalidConnectionString"), new object[] { DbAccessProviderObjectFactory.MaskConnectionString(connectionString) });
				throw new InvalidMetadataPropertyException(text, ex);
			}
			return dbConnection;
		}

		// Token: 0x06020D35 RID: 134453 RVA: 0x00B5E218 File Offset: 0x00B5C418
		public IDbConnection CreateProviderConnection(string connectionString)
		{
			if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				return DbAccessProviderObjectFactory.CreateSqlConnection(connectionString);
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.OleDb))
			{
				return DbAccessProviderObjectFactory.CreateOleDbConnection(connectionString);
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.Oracle))
			{
				return DbAccessProviderObjectFactory.CreateOracleConnection(connectionString);
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.Odbc))
			{
				return DbAccessProviderObjectFactory.CreateOdbcConnection(connectionString);
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
		}

		// Token: 0x06020D36 RID: 134454 RVA: 0x00B5E2C5 File Offset: 0x00B5C4C5
		[MethodImpl(MethodImplOptions.NoInlining)]
		private IDbCommand CreateSqlCommand()
		{
			return new SqlCommand();
		}

		// Token: 0x06020D37 RID: 134455 RVA: 0x00B5E2CC File Offset: 0x00B5C4CC
		[MethodImpl(MethodImplOptions.NoInlining)]
		private IDbCommand CreateOleDbCommand()
		{
			return new OleDbCommand();
		}

		// Token: 0x06020D38 RID: 134456 RVA: 0x00B5E2D3 File Offset: 0x00B5C4D3
		[MethodImpl(MethodImplOptions.NoInlining)]
		private IDbCommand CreateOracleCommand()
		{
			return new OracleCommand();
		}

		// Token: 0x06020D39 RID: 134457 RVA: 0x00B5E2DA File Offset: 0x00B5C4DA
		[MethodImpl(MethodImplOptions.NoInlining)]
		private IDbCommand CreateOdbcCommand()
		{
			return new OdbcCommand();
		}

		// Token: 0x06020D3A RID: 134458 RVA: 0x00B5E2E4 File Offset: 0x00B5C4E4
		public IDbCommand CreateProviderCommand()
		{
			if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				return this.CreateSqlCommand();
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.OleDb))
			{
				return this.CreateOleDbCommand();
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.Oracle))
			{
				return this.CreateOracleCommand();
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.Odbc))
			{
				return this.CreateOdbcCommand();
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
		}

		// Token: 0x06020D3B RID: 134459 RVA: 0x00B5E391 File Offset: 0x00B5C591
		[MethodImpl(MethodImplOptions.NoInlining)]
		private IDbDataParameter CreateSqlParameter()
		{
			return new SqlParameter();
		}

		// Token: 0x06020D3C RID: 134460 RVA: 0x00B5E398 File Offset: 0x00B5C598
		[MethodImpl(MethodImplOptions.NoInlining)]
		private IDbDataParameter CreateOleDbParameter()
		{
			return new OleDbParameter();
		}

		// Token: 0x06020D3D RID: 134461 RVA: 0x00B5E39F File Offset: 0x00B5C59F
		[MethodImpl(MethodImplOptions.NoInlining)]
		private IDbDataParameter CreateOracleParameter()
		{
			return new OracleParameter();
		}

		// Token: 0x06020D3E RID: 134462 RVA: 0x00B5E3A6 File Offset: 0x00B5C5A6
		[MethodImpl(MethodImplOptions.NoInlining)]
		private IDbDataParameter CreateOdbcParameter()
		{
			return new OdbcParameter();
		}

		// Token: 0x06020D3F RID: 134463 RVA: 0x00B5E3B0 File Offset: 0x00B5C5B0
		public IDbDataParameter CreateProviderDataParameter()
		{
			if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				return this.CreateSqlParameter();
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.OleDb))
			{
				return this.CreateOleDbParameter();
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.Oracle))
			{
				return this.CreateOracleParameter();
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.Odbc))
			{
				return this.CreateOdbcParameter();
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
		}

		// Token: 0x06020D40 RID: 134464 RVA: 0x00B5E460 File Offset: 0x00B5C660
		public void SetProviderDataParameterType(IDbDataParameter parameter, DbType type)
		{
			parameter.DbType = type;
			if (type == DbType.Time && this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				SqlParameter sqlParameter = parameter as SqlParameter;
				if (sqlParameter != null)
				{
					sqlParameter.SqlDbType = SqlDbType.Time;
				}
			}
		}

		// Token: 0x06020D41 RID: 134465 RVA: 0x00B5E4A4 File Offset: 0x00B5C6A4
		public CodeAccessPermission GetProviderCasPermission()
		{
			if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				return DbAccessProviderObjectFactory._SqlPermission;
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.OleDb))
			{
				return DbAccessProviderObjectFactory._OleDbPermission;
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.Oracle))
			{
				return DbAccessProviderObjectFactory._OraclePermission;
			}
			if (this.dbAccessProvider.Equals(DbAccessProvider.Odbc))
			{
				return DbAccessProviderObjectFactory._OdbcPermission;
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
		}

		// Token: 0x06020D42 RID: 134466 RVA: 0x00B5E54D File Offset: 0x00B5C74D
		[MethodImpl(MethodImplOptions.NoInlining)]
		private Stream CreateSqlStream(Type expectedNativeStreamType, IDataReader dataReader)
		{
			if (typeof(SqlBytes).Equals(expectedNativeStreamType))
			{
				return new SqlBytesStreamWrapper(((SqlDataReader)dataReader).GetSqlBytes(0));
			}
			return null;
		}

		// Token: 0x06020D43 RID: 134467 RVA: 0x00B5E574 File Offset: 0x00B5C774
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

		// Token: 0x06020D44 RID: 134468 RVA: 0x00B5E5C0 File Offset: 0x00B5C7C0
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
				if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer) && typeof(SqlDataReader).IsAssignableFrom(dataReader.GetType()))
				{
					Stream stream = this.CreateSqlStream(expectedNativeStreamType, dataReader);
					if (stream != null)
					{
						return stream;
					}
				}
				else if (this.dbAccessProvider.Equals(DbAccessProvider.Oracle) && typeof(OracleDataReader).IsAssignableFrom(dataReader.GetType()))
				{
					Stream stream2 = this.CreateOracleStream(expectedNativeStreamType, dataReader);
					if (stream2 != null)
					{
						return stream2;
					}
				}
				else if ((!this.dbAccessProvider.Equals(DbAccessProvider.OleDb) || !typeof(OleDbDataReader).IsAssignableFrom(dataReader.GetType())) && !this.dbAccessProvider.Equals(DbAccessProvider.Odbc))
				{
					throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
				}
			}
			catch (InvalidCastException ex)
			{
				try
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnexpectedStreamType"), new object[]
					{
						this.dbAccessProvider.ToString(),
						expectedNativeStreamType.FullName,
						dataReader.GetType().FullName,
						dataReader.GetFieldType(0).Name
					}), ex);
				}
				finally
				{
					dataReader.Close();
				}
			}
			catch (Exception ex2)
			{
				try
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnexpectedStreamCreateException"), new object[]
					{
						this.dbAccessProvider.ToString(),
						expectedNativeStreamType.FullName,
						dataReader.GetType().FullName,
						ex2.Message,
						dataReader.GetFieldType(0).Name
					}));
				}
				finally
				{
					dataReader.Close();
				}
			}
			try
			{
				throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_ProviderDoesNotSupportStreams"), new object[]
				{
					this.dbAccessProvider.ToString(),
					expectedNativeStreamType.FullName,
					dataReader.GetType().FullName,
					dataReader.GetFieldType(0).Name
				}));
			}
			finally
			{
				dataReader.Close();
			}
			Stream stream3;
			return stream3;
		}

		// Token: 0x1700A719 RID: 42777
		// (get) Token: 0x06020D45 RID: 134469 RVA: 0x00B5E8F0 File Offset: 0x00B5CAF0
		public DbAccessProvider DbAccessProvider
		{
			get
			{
				return this.dbAccessProvider;
			}
		}

		// Token: 0x06020D46 RID: 134470 RVA: 0x00B5E8F8 File Offset: 0x00B5CAF8
		private static string MaskConnectionString(string connectionString)
		{
			string text = DbAccessProviderObjectFactory.MaskConnectionString(connectionString, "Password=", "Password=********");
			return DbAccessProviderObjectFactory.MaskConnectionString(text, "PWD=", "PWD=********");
		}

		// Token: 0x06020D47 RID: 134471 RVA: 0x00B5E928 File Offset: 0x00B5CB28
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

		// Token: 0x0401AAE9 RID: 109289
		public const string PasswordPropertyPrefix = "Password=";

		// Token: 0x0401AAEA RID: 109290
		public const string MaskedPasswordProperty = "Password=********";

		// Token: 0x0401AAEB RID: 109291
		public const string PwdPropertyPrefix = "PWD=";

		// Token: 0x0401AAEC RID: 109292
		public const string MaskedPwdProperty = "PWD=********";

		// Token: 0x0401AAED RID: 109293
		public const string DatabaseAccessProviderPropertyName = "DatabaseAccessProvider";

		// Token: 0x0401AAEE RID: 109294
		private static CodeAccessPermission oleDbPermission;

		// Token: 0x0401AAEF RID: 109295
		private static CodeAccessPermission odbcPermission;

		// Token: 0x0401AAF0 RID: 109296
		private static CodeAccessPermission sqlPermission;

		// Token: 0x0401AAF1 RID: 109297
		private static CodeAccessPermission oraclePermission;

		// Token: 0x0401AAF2 RID: 109298
		private DbAccessProvider dbAccessProvider;
	}
}
