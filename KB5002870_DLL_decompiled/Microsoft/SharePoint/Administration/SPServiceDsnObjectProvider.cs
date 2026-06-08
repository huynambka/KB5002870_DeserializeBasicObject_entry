using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("139bdf8c-da0b-4e2e-9e75-c930d2dcd000")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPServiceDsnObjectProvider : SPPersistedObject
{
	[Persisted]
	private SqlConnectionStringBuilder m_connectionString;

	private SPConfigurationDatabase m_cdb;

	private static SPServiceDsnObjectProvider g_AlternativeObjectProvider;

	private SqlConnectionStringBuilder ConnectionString
	{
		get
		{
			return m_connectionString;
		}
		set
		{
			m_connectionString = value;
		}
	}

	private SPConfigurationDatabase AlternativeConfigurationDatabase
	{
		get
		{
			if (m_cdb == null)
			{
				SPConfigurationDatabase sPConfigurationDatabase = new SPConfigurationDatabase();
				sPConfigurationDatabase.Initialize(ConnectionString, enableCaching: false, checkCompatibility: false, bindRequestGuid: false);
				m_cdb = sPConfigurationDatabase;
			}
			return m_cdb;
		}
	}

	private static SPServiceDsnObjectProvider AlternativeObjectProvider
	{
		get
		{
			if (g_AlternativeObjectProvider == null)
			{
				SPFarm local = SPFarm.Local;
				SPServiceDsnObjectProviderCollection sPServiceDsnObjectProviderCollection = new SPServiceDsnObjectProviderCollection(local);
				int num = 0;
				if (sPServiceDsnObjectProviderCollection != null)
				{
					foreach (SPServiceDsnObjectProvider item in sPServiceDsnObjectProviderCollection)
					{
						if (num == 0)
						{
							g_AlternativeObjectProvider = item;
						}
						num++;
					}
				}
				ULS.SendTraceTag(5838916u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Initializing AlternativeObjectProvider. Found [{0}] instances in local Farm.", num);
			}
			return g_AlternativeObjectProvider;
		}
	}

	public SPServiceDsnObjectProvider()
	{
	}

	public SPServiceDsnObjectProvider(string name, SPFarm farm)
		: base(name.ToLower(CultureInfo.CurrentCulture), farm, Guid.NewGuid())
	{
	}

	public static void SetAlternativeServiceDsnObjectProvider(SPFarm farm, string connectionString)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		SPServiceDsnObjectProvider sPServiceDsnObjectProvider = new SPServiceDsnObjectProvider(sqlConnectionStringBuilder.DataSource, farm);
		sPServiceDsnObjectProvider.ConnectionString = sqlConnectionStringBuilder;
		sPServiceDsnObjectProvider.Update();
	}

	public object GetObject(Guid id)
	{
		SPPersistedObject sPPersistedObject = null;
		if (AlternativeConfigurationDatabase != null)
		{
			sPPersistedObject = AlternativeConfigurationDatabase.GetObject(id);
			if (sPPersistedObject != null && sPPersistedObject is SPContentDatabase)
			{
				SPContentDatabase sPContentDatabase = (SPContentDatabase)sPPersistedObject;
				if (sPContentDatabase.IsSqlAzure)
				{
					if (SPFarm.Local != null && SPFarm.Local.HasFarmLevelAzureCredentials)
					{
						ULS.SendTraceTag(7637059u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Try to obtain connection string for Azure database ['{0}'] from local farm instead of the alternate object provider.", sPContentDatabase.Name);
						SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
						sqlConnectionStringBuilder.DataSource = SPSqlConnectionString.GetNormalizedDataSource(sPContentDatabase.Server, sPContentDatabase.ServiceInstance.Name);
						sqlConnectionStringBuilder.InitialCatalog = sPContentDatabase.Name;
						sqlConnectionStringBuilder.Enlist = false;
						SPDatabaseService sPDatabaseService = sPContentDatabase.ServiceInstance.Service as SPDatabaseService;
						sqlConnectionStringBuilder.ConnectTimeout = sPDatabaseService.ConnectionTimeout;
						sqlConnectionStringBuilder.Pooling = sPDatabaseService.UsePooling;
						sqlConnectionStringBuilder.MaxPoolSize = sPDatabaseService.MaximumPoolSize;
						sqlConnectionStringBuilder.MinPoolSize = sPDatabaseService.MinimumPoolSize;
						sqlConnectionStringBuilder.PacketSize = sPDatabaseService.PacketSize;
						sqlConnectionStringBuilder.NetworkLibrary = "dbmssocn";
						if (sPContentDatabase.ShouldUseDboAccount)
						{
							sqlConnectionStringBuilder.UserID = SPFarm.Local.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username;
							sqlConnectionStringBuilder.Password = SPFarm.Local.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Password;
						}
						else
						{
							sqlConnectionStringBuilder.UserID = SPFarm.Local.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username;
							sqlConnectionStringBuilder.Password = SPFarm.Local.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password;
						}
						string text = string.Format(CultureInfo.InvariantCulture, "SharePoint[{0}][{1}][{2}]", new object[3]
						{
							Process.GetCurrentProcess().ProcessName,
							AppDomain.CurrentDomain.Id,
							sqlConnectionStringBuilder.InitialCatalog
						});
						if (text.Length > 128)
						{
							text = text.Substring(0, 128);
						}
						sqlConnectionStringBuilder.ApplicationName = text;
						sPContentDatabase.ConnectionString = new SafeSqlConnectionStringBuilder(sqlConnectionStringBuilder, copy: false);
						ULS.SendTraceTag(7637060u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "['{0}'] has been updated with new connection string.", sPContentDatabase.Name);
					}
					else
					{
						ULS.SendTraceTag(7637061u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "No AzureDBCredSettings found on the local farm. ['{0}'] cannot be fixed.", sPContentDatabase.Name);
					}
				}
			}
		}
		return sPPersistedObject;
	}

	public static SPContentDatabase GetContentDatabase(Guid id)
	{
		SPFarm local = SPFarm.Local;
		SPContentDatabase sPContentDatabase = (SPContentDatabase)local.GetObject(id);
		if (sPContentDatabase == null && AlternativeObjectProvider != null)
		{
			sPContentDatabase = (SPContentDatabase)AlternativeObjectProvider.GetObject(id);
		}
		return sPContentDatabase;
	}
}
