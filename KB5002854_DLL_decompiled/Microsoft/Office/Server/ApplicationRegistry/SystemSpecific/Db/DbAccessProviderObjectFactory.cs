using System;
using System.Data;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class DbAccessProviderObjectFactory
{
	public const string DatabaseAccessProviderPropertyName = "DatabaseAccessProvider";

	private static OleDbPermission oleDbPermission = new OleDbPermission(PermissionState.Unrestricted);

	private static OdbcPermission odbcPermission = new OdbcPermission(PermissionState.Unrestricted);

	private static SqlClientPermission sqlPermission = new SqlClientPermission(PermissionState.Unrestricted);

	private static OraclePermission oraclePermission = new OraclePermission(PermissionState.Unrestricted);

	private DbAccessProvider dbAccessProvider;

	public DbAccessProvider DbAccessProvider => dbAccessProvider;

	public static DbAccessProviderObjectFactory CreateDbAccessProviderObjectFactory(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		DbAccessProvider dbAccessProvider = DbAccessProvider.SqlServer;
		if (lobSystemInstanceProperties.ContainsKey("DatabaseAccessProvider"))
		{
			object obj = lobSystemInstanceProperties["DatabaseAccessProvider"];
			if (obj == null || !(obj is DbAccessProvider))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8619), new object[2] { "DatabaseAccessProvider", obj }));
			}
			dbAccessProvider = (DbAccessProvider)obj;
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(926507892u, ULSCat.msoulscat_SPS_BusinessData, "Chose " + dbAccessProvider.ToString() + " database access provider");
		}
		return new DbAccessProviderObjectFactory(dbAccessProvider);
	}

	internal DbAccessProviderObjectFactory(DbAccessProvider dbAccessProvider)
	{
		this.dbAccessProvider = dbAccessProvider;
	}

	public IDbConnection CreateProviderConnection(string connectionString)
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			return new SqlConnection(connectionString);
		}
		if (dbAccessProvider.Equals(DbAccessProvider.OleDb))
		{
			return new OleDbConnection(connectionString);
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Oracle))
		{
			return new OracleConnection(connectionString);
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Odbc))
		{
			return new OdbcConnection(connectionString);
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8619)));
	}

	public IDbCommand CreateProviderCommand()
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			return new SqlCommand();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.OleDb))
		{
			return new OleDbCommand();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Oracle))
		{
			return new OracleCommand();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Odbc))
		{
			return new OdbcCommand();
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8619)));
	}

	public IDbDataParameter CreateProviderDataParameter()
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			return new SqlParameter();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.OleDb))
		{
			return new OleDbParameter();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Oracle))
		{
			return new OracleParameter();
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Odbc))
		{
			return new OdbcParameter();
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8619)));
	}

	public CodeAccessPermission GetProviderCasPermission()
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			return sqlPermission;
		}
		if (dbAccessProvider.Equals(DbAccessProvider.OleDb))
		{
			return oleDbPermission;
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Oracle))
		{
			return oraclePermission;
		}
		if (dbAccessProvider.Equals(DbAccessProvider.Odbc))
		{
			return odbcPermission;
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8619)));
	}
}
