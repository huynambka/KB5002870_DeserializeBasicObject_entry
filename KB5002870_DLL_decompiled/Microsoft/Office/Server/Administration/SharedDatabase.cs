using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Guid("FB6E9959-5209-44FB-83A4-0A51C31F7A02")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
[Obsolete("O12 deprecated object. Do not use except for upgrade scenarios.", false)]
internal class SharedDatabase : SPDatabase
{
	private static readonly Version MinimumSupportedSqlServerVersion = new Version("8.0.760");

	private SqlSession m_SqlSession;

	[Persisted]
	private bool m_NeedsRestore;

	[Persisted]
	private int m_DatabaseType;

	[Persisted]
	private string m_PairDatabaseConnectionString;

	internal string PairDatabaseConnectionString
	{
		get
		{
			return m_PairDatabaseConnectionString;
		}
		set
		{
			m_PairDatabaseConnectionString = value;
		}
	}

	public string FullName
	{
		get
		{
			string text = ((SPPersistedObject)this).Name;
			try
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(((SPDatabase)this).DatabaseConnectionString);
				text = sqlConnectionStringBuilder.DataSource + ":" + text;
			}
			catch
			{
			}
			return text;
		}
	}

	public override string TypeName => StringResourceManager.GetString("SharedDatabaseTypeName");

	internal SqlSession SqlSession
	{
		get
		{
			if (m_SqlSession == null)
			{
				m_SqlSession = SqlSession.GetSession(((SPDatabase)this).DatabaseConnectionString, SPFeatureId.SPDatabase_Shared);
			}
			return m_SqlSession;
		}
	}

	internal SharedDatabaseType DatabaseType
	{
		get
		{
			return (SharedDatabaseType)m_DatabaseType;
		}
		set
		{
			m_DatabaseType = (int)value;
		}
	}

	private SqlDatabaseManager GetSqlDatabaseManager()
	{
		return SqlDatabaseManager.FromConnectionString(((SPDatabase)this).DatabaseConnectionString);
	}

	private static string NormalizeConnectionStringParameter(string parameter)
	{
		if (parameter == null)
		{
			return string.Empty;
		}
		return parameter.Trim();
	}

	internal static bool IsEquivalentDatabaseName(string connectionStringA, string connectionStringB)
	{
		if (string.IsNullOrEmpty(connectionStringA))
		{
			if (string.IsNullOrEmpty(connectionStringB))
			{
				return true;
			}
			return false;
		}
		if (string.IsNullOrEmpty(connectionStringB))
		{
			return false;
		}
		bool result = false;
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionStringA);
		SqlConnectionStringBuilder sqlConnectionStringBuilder2 = new SqlConnectionStringBuilder(connectionStringB);
		string strA = NormalizeConnectionStringParameter(sqlConnectionStringBuilder.DataSource);
		string strB = NormalizeConnectionStringParameter(sqlConnectionStringBuilder2.DataSource);
		string strA2 = NormalizeConnectionStringParameter(sqlConnectionStringBuilder.InitialCatalog);
		string strB2 = NormalizeConnectionStringParameter(sqlConnectionStringBuilder2.InitialCatalog);
		if (string.Compare(strA, strB, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(strA2, strB2, StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = true;
		}
		return result;
	}

	internal static void Validate(SPFarm farm, string connectionString, DatabaseValidationOptions options, SharedDatabaseType sharedDatabaseType)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)null == (SPPersistedObject)(object)farm)
		{
			throw new ArgumentNullException("farm");
		}
		if (connectionString == null)
		{
			throw new ArgumentNullException("connectionString");
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		string dataSource = sqlConnectionStringBuilder.DataSource;
		if (dataSource == null || dataSource.Length == 0)
		{
			throw new ArgumentException(StringResourceManager.GetString("DataSourceMissingOrInvalidError"), "connectionString");
		}
		string initialCatalog = sqlConnectionStringBuilder.InitialCatalog;
		if (initialCatalog == null || initialCatalog.Length == 0)
		{
			throw new ArgumentException(StringResourceManager.GetString("InitialCatalogMissingOrInvalidError"), connectionString);
		}
		if (options == DatabaseValidationOptions.None)
		{
			return;
		}
		bool flag = false;
		string[] array = dataSource.Split('\\');
		string text = array[0];
		string text2 = string.Empty;
		if (array.Length > 1)
		{
			text2 = array[1];
		}
		SPServer val = ((SPPersistedObjectCollection<SPServer>)(object)farm.Servers)[text];
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			SPDatabaseService value = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SPDatabaseService>();
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				SPDatabaseServiceInstanceCollection val2 = new SPDatabaseServiceInstanceCollection(val);
				SPDatabaseServiceInstance val3 = ((SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)val2)[text2];
				if ((SPPersistedObject)(object)val3 != (SPPersistedObject)null)
				{
					SPDatabase value2 = ((SPPersistedObjectCollection<SPDatabase>)(object)val3.Databases).GetValue<SPDatabase>(initialCatalog);
					if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
					{
						flag = true;
					}
					else
					{
						new SPDatabase(initialCatalog, val3);
					}
				}
			}
		}
		if (flag)
		{
			throw new ArgumentException(StringResourceManager.GetString("DatabaseAlreadyRegisteredError"), "connectionString");
		}
		try
		{
			SqlDatabaseManager sqlDatabaseManager = SqlDatabaseManager.FromConnectionString(connectionString);
			SqlServerManager serverManager = sqlDatabaseManager.ServerManager;
			if (serverManager.GetVersion() < MinimumSupportedSqlServerVersion)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("DatabaseServerVersionNotSupportedError"), new object[2]
				{
					dataSource,
					MinimumSupportedSqlServerVersion.ToString()
				}));
			}
			bool exists = sqlDatabaseManager.Exists;
			bool flag2 = false;
			if (exists)
			{
				flag2 = sqlDatabaseManager.IsEmpty;
			}
			if (DatabaseValidationOptions.Create == options || DatabaseValidationOptions.CreateOrRestore == options)
			{
				if (!exists)
				{
					if (!serverManager.IsRoleMember(SqlServerRole.DatabaseCreator))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("DatabaseCreatorAccessDeniedError"), new object[1] { dataSource }));
					}
					if (!serverManager.IsRoleMember(SqlServerRole.SecurityAdministrator))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("SecurityAdministratorAccessDeniedError"), new object[1] { dataSource }));
					}
				}
				else if (!flag2)
				{
					if (DatabaseValidationOptions.Create == options)
					{
						throw new InvalidOperationException(StringResourceManager.GetString("DatabaseIsNotEmptyError"));
					}
					ValidateContent(sqlDatabaseManager, sharedDatabaseType);
				}
			}
			else if (DatabaseValidationOptions.Restore == options)
			{
				if (!exists)
				{
					throw new InvalidOperationException(StringResourceManager.GetString("DatabaseDoesNotExistError"));
				}
				if (flag2)
				{
					throw new InvalidOperationException(StringResourceManager.GetString("DatabaseIsEmptyError"));
				}
				ValidateContent(sqlDatabaseManager, sharedDatabaseType);
			}
		}
		catch (SqlException ex)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("SqlExceptionError"), initialCatalog, dataSource, ex.Number, ex.Message), ex);
		}
	}

	private static void ValidateContent(SqlDatabaseManager databaseManager, SharedDatabaseType type)
	{
		if (type != SharedDatabaseType.None && SharedDatabaseType.ServiceDatabase != type && type != SharedDatabaseType.SearchDatabase && type != SharedDatabaseType.SearchGathererDatabase && type != SharedDatabaseType.SearchAdminDatabase && type != SharedDatabaseType.SearchAnalyticsReportingDatabase && type != SharedDatabaseType.SearchLinksDatabase)
		{
			_ = 7;
		}
	}
}
