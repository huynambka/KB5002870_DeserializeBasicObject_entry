using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Upgrade;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("386E0E6A-88D8-42c5-BC80-BD095797CD01")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class MetadataWebServiceDatabase : SPDatabase
{
	internal const string Suffix = "_Metadata";

	private DatabaseStatus preProvisionStatus;

	internal int cacheCheckInterval = PartitionSettings.DefaultCacheCheckInterval;

	internal int maxChannelCache = PartitionSettings.DefaultCacheChannelSize;

	internal DatabaseStatus PreProvisionStatus => preProvisionStatus;

	internal Version DatabaseSprocsVersion => ((SPDatabase)this).GetVersionForId(typeof(TaxonomyDatabaseSprocsSequence).GUID, new Version(1, 0, 0, 0));

	internal static string SqlScriptFolder => SPUtility.GetCurrentGenericSetupPath("Template\\SQL\\OSRV");

	internal static string SqlScriptFilePath => Path.Combine(SqlScriptFolder, "Taxonomy.sql");

	public MetadataWebServiceDatabase()
	{
	}

	internal MetadataWebServiceDatabase(string name, SPDatabaseServiceInstance serviceInstance)
		: base(name, serviceInstance)
	{
	}

	public override void Provision()
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)4;
		Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
		dictionary.Add((DatabaseOptions)2, value: false);
		preProvisionStatus = GetDatabaseStatus();
		if (preProvisionStatus == DatabaseStatus.NotExisting || preProvisionStatus == DatabaseStatus.Empty)
		{
			ULS.SendTraceTag(947531882u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Provisioning the MetadataServiceDatabase");
			SPDatabase.Provision(((SPDatabase)this).DatabaseConnectionString, SqlScriptFilePath, dictionary);
			((SPPersistedUpgradableObject)this).NeedsUpgrade = false;
			TaxonomyDatabaseAdapter adapterForServiceDatabase = TaxonomyDatabaseMapperBase.GetAdapterForServiceDatabase(this);
			using SqlCommand sqlCommand = new SqlCommand();
			TaxonomySqlSession taxonomySqlSession = adapterForServiceDatabase.CreateSqlSession(TaxonomyDatabaseConnectionType.ReadCommitted);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "proc_ECM_SetServiceSettings";
			sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier);
			sqlCommand.Parameters["@PartitionId"].Value = Guid.Empty;
			sqlCommand.Parameters.AddWithValue("@Settings", HttpUtility.HtmlEncode(PartitionSettings.GenerateServiceSettingsXml(Guid.NewGuid(), "", isSyndicationErrorReportEnabled: false, cacheCheckInterval, maxChannelCache, isSearchNotified: false, null)));
			taxonomySqlSession.ExecuteNonQuery(sqlCommand);
		}
		else
		{
			if (preProvisionStatus != DatabaseStatus.ContainingValidSchema)
			{
				ULS.SendTraceTag(1664443759u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "MetadataWebServiceDatabase does not contain valid scheme");
				throw new InvalidOperationException("MetadataWebServiceDatabase does not contain valid scheme");
			}
			ULS.SendTraceTag(1664443756u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceDatabase contains valid schema");
			if (((SPPersistedUpgradableObject)this).NeedsUpgrade && !((SPPersistedUpgradableObject)this).ShouldDeferUpgradeActions && !((SPDatabase)this).ShouldSkipUpgradeForHigherSchemaVersion)
			{
				try
				{
					((SPPersistedUpgradableObject)this).NeedsUpgrade = true;
					if (!SPManager.PeekIsUpgradeRunning())
					{
						SPManager.Instance.RunUpgradeSession((IUpgradable)(object)this, false);
					}
					else
					{
						((SPPersistedUpgradableObject)this).Upgrade();
					}
					ULS.SendTraceTag(1664443757u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Finish upgrading MetadataWebServiceDatabase to current schema");
				}
				catch (SPUpgradeException)
				{
					ULS.SendTraceTag(1664443758u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "MetadataWebServiceDatabase {0} upgrade failed during database attach", ((SPPersistedObject)this).Name);
				}
			}
		}
		((SPDatabase)this).GrantOwnerAccessToDatabaseAccount();
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
	}

	internal static MetadataWebServiceDatabase Create(SPDatabaseParameters databaseParameters)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDatabaseValid(databaseParameters.Database, databaseParameters.Server, out var errorMessage))
		{
			throw new SPException(errorMessage);
		}
		MetadataWebServiceDatabase metadataWebServiceDatabase = CreateOrAttachDatabase(databaseParameters);
		metadataWebServiceDatabase.preProvisionStatus = metadataWebServiceDatabase.GetDatabaseStatus();
		_ = metadataWebServiceDatabase.preProvisionStatus;
		return metadataWebServiceDatabase;
	}

	internal static SPDatabaseParameters CreateDatabaseParameters(string databaseName, string databaseServer, string sharedAppName)
	{
		return CreateDatabaseParameters(databaseName, databaseServer, sharedAppName, null, null);
	}

	internal static SPDatabaseParameters CreateDatabaseParameters(string databaseName, string databaseServer, string sharedAppName, string sqlAuthUserName, string sqlAuthPassword)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SPDatabaseParameters val = null;
		string text = (string.IsNullOrEmpty(databaseName) ? (sharedAppName + "_Metadata") : databaseName);
		string text2 = (string.IsNullOrEmpty(databaseServer) ? null : databaseServer);
		SPDatabaseParameterOptions val2 = (SPDatabaseParameterOptions)(string.IsNullOrEmpty(databaseName) ? 1 : 0);
		return SPDatabaseParameters.CreateParameters(text, text2, sqlAuthUserName, sqlAuthPassword, (string)null, val2);
	}

	internal void EnsureApplicationAccess(string userName)
	{
		SqlDatabaseManager sqlDatabaseManager = SqlDatabaseManager.FromConnectionString(((SPDatabase)this).DatabaseConnectionString);
		try
		{
			if (!sqlDatabaseManager.HasAccess(userName))
			{
				sqlDatabaseManager.GrantAccess(userName);
			}
			if (!((SPDatabase)this).IsRoleMember(userName, "db_owner"))
			{
				sqlDatabaseManager.AddRoleMember("db_owner", userName);
			}
		}
		catch
		{
			ULS.SendTraceTag(315670u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Failed to grant access to application pool account. Ignore this message if using SQL authentication.");
			if (string.IsNullOrEmpty(((SPDatabase)this).Username))
			{
				throw;
			}
		}
	}

	internal static bool IsDatabaseValid(string databaseName, string databaseServer, out string errorMessage)
	{
		bool result = true;
		errorMessage = string.Empty;
		List<MetadataWebServiceApplication> applications = MetadataWebServiceApplication.GetApplications();
		foreach (MetadataWebServiceApplication item in applications)
		{
			if (!string.IsNullOrEmpty(item.DatabaseName) && !string.IsNullOrEmpty(item.DatabaseServer) && item.DatabaseName.Equals(databaseName, StringComparison.OrdinalIgnoreCase) && item.DatabaseServer.Equals(databaseServer, StringComparison.OrdinalIgnoreCase))
			{
				result = false;
				errorMessage = Resources.GetFormattedString("ErrorDatabaseCannotBeShared", ((SPPersistedObject)item).Name);
				break;
			}
		}
		return result;
	}

	internal void SetAuthenticationMode(string sqlAuthUserName, string sqlAuthPassword)
	{
		if (string.IsNullOrEmpty(sqlAuthUserName))
		{
			sqlAuthUserName = null;
		}
		if (string.IsNullOrEmpty(sqlAuthPassword))
		{
			sqlAuthPassword = null;
		}
		((SPDatabase)this).Username = sqlAuthUserName;
		((SPDatabase)this).Password = sqlAuthPassword;
	}

	internal DatabaseStatus GetDatabaseStatus()
	{
		DatabaseStatus result = DatabaseStatus.Invalid;
		if (!((SPDatabase)this).Exists)
		{
			result = DatabaseStatus.NotExisting;
		}
		else if (((SPDatabase)this).IsEmpty())
		{
			result = DatabaseStatus.Empty;
		}
		else if (ContainsValidSchema())
		{
			result = DatabaseStatus.ContainingValidSchema;
		}
		return result;
	}

	internal bool ContainsValidSchema()
	{
		TaxonomyDatabaseAdapter adapterForServiceDatabase = TaxonomyDatabaseMapperBase.GetAdapterForServiceDatabase(this);
		return adapterForServiceDatabase.ContainsValidSchema();
	}

	private static MetadataWebServiceDatabase CreateOrAttachDatabase(SPDatabaseParameters databaseParameters)
	{
		SPDatabaseServiceInstance serviceInstance = databaseParameters.EnsureServiceInstance();
		MetadataWebServiceDatabase metadataWebServiceDatabase = new MetadataWebServiceDatabase(databaseParameters.Database, serviceInstance);
		((SPDatabase)metadataWebServiceDatabase).Username = databaseParameters.Username;
		((SPDatabase)metadataWebServiceDatabase).Password = databaseParameters.Password;
		((SPPersistedUpgradableObject)metadataWebServiceDatabase).NeedsUpgrade = true;
		if (((SPDatabase)metadataWebServiceDatabase).Exists)
		{
			((SPPersistedObject)metadataWebServiceDatabase).Update(true);
		}
		else
		{
			((SPPersistedObject)metadataWebServiceDatabase).Update();
		}
		return metadataWebServiceDatabase;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		CommonUtilities.ConfirmNotNull(parent, "parent");
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)Resources.GetString("ServiceApplicationDatabaseName"));
		val.Information.SetParameter("SPDescription", (object)Resources.GetString("ServiceApplicationDatabaseDescription"));
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override bool OnRestore(object sender, SPRestoreInformation info)
	{
		CommonUtilities.ConfirmNotNull(info, "info");
		if (((SPDatabase)this).OnRestore(sender, info))
		{
			((SPBackupRestoreInformation)info).Parent.Information.SetParameter("DatabaseId", (object)((SPPersistedObject)this).Id.ToString());
			((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, Resources.GetFormattedString("BRGetDatabaseId", ((SPPersistedObject)this).Id.ToString()));
			return true;
		}
		return false;
	}
}
