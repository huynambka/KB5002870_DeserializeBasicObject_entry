using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class TaxonomyDatabaseAdapterBase
{
	internal const string TaxonomySqlSchema = "tax";

	internal const string LegacySqlSchema = "dbo";

	private readonly ITaxonomyDatabaseConnectionInfo connectionInfo;

	private readonly string sqlSchema;

	public Guid ContentDatabaseId => connectionInfo.ContentDatabaseId;

	public TaxonomyDatabaseKind DatabaseKind => connectionInfo.DatabaseKind;

	protected string SqlSchema => sqlSchema;

	public Version DatabaseSprocsVersion => connectionInfo.DatabaseSprocsVersion;

	internal TaxonomyDatabaseAdapterBase(ITaxonomyDatabaseConnectionInfo connectionInfo)
	{
		this.connectionInfo = connectionInfo;
		if (this.connectionInfo.DatabaseKind == TaxonomyDatabaseKind.ContentDatabase)
		{
			sqlSchema = "tax";
		}
		else
		{
			sqlSchema = "dbo";
		}
	}

	internal string GetConnectionString(TaxonomyDatabaseConnectionType connectionType)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionInfo.ConnectionString);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomySqlSnapshotIsolation) && !SPFarm.Local.ServerDebugFlags.Contains(50002))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}[{1}][{2}][{3}]", GetApplicationNamePrefix(connectionType), Process.GetCurrentProcess().ProcessName, AppDomain.CurrentDomain.Id, sqlConnectionStringBuilder.InitialCatalog);
			if (text.Length > 128)
			{
				text = text.Substring(0, 128);
			}
			sqlConnectionStringBuilder.ApplicationName = text;
			return sqlConnectionStringBuilder.ToString();
		}
		return sqlConnectionStringBuilder.ToString();
	}

	private static string GetApplicationNamePrefix(TaxonomyDatabaseConnectionType connectionType)
	{
		return connectionType switch
		{
			TaxonomyDatabaseConnectionType.ReadCommitted => "Taxonomy", 
			TaxonomyDatabaseConnectionType.SnapshotIsolation => "TaxonomySI", 
			_ => throw new InvalidOperationException(Resources.GetString("TaxonomyUnexpectedState")), 
		};
	}

	public string GetScopedProcedureName(string procedureName)
	{
		if (procedureName.IndexOf(' ') >= 0 || procedureName.IndexOf('[') >= 0)
		{
			ULS.SendTraceTag(6821519u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "GetScopedProcedureName() encountered an unexpected procedureName: \"{0}\"", procedureName);
			throw new InvalidOperationException(Resources.GetString("TaxonomyUnexpectedState"));
		}
		return string.Format(CultureInfo.InvariantCulture, "[{0}].[{1}]", new object[2] { SqlSchema, procedureName });
	}

	public TaxonomySqlSession CreateSqlSession(TaxonomyDatabaseConnectionType connectionType)
	{
		return new TaxonomySqlSession(this, connectionType);
	}

	public TaxonomyTransactionalSqlSession CreateTransactionalSqlSession(TaxonomyDatabaseConnectionType connectionType)
	{
		return new TaxonomyTransactionalSqlSession(this, connectionType);
	}

	internal SqlConnection CreateRawSqlConnection(TaxonomyDatabaseConnectionType connectionType)
	{
		string connectionString = GetConnectionString(connectionType);
		return new SqlConnection(connectionString);
	}
}
