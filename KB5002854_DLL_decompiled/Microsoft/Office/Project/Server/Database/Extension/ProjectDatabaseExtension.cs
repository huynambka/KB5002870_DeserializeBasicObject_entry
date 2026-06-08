using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Database.Extension.Schema;
using Microsoft.Office.Project.Server.Database.Extension.Upgrade;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.Office.Project.Server.Database.Extension;

public sealed class ProjectDatabaseExtension : SPContentDatabaseExtension
{
	private static ConcurrentDictionary<Tuple<string, System.Version>, SqlSchema> staticSchemaStorage = new ConcurrentDictionary<Tuple<string, System.Version>, SqlSchema>();

	public override Type MainSequenceType => typeof(PDEUpgradeSequence);

	public override System.Version RestoredDatabaseVersion => PDEUpgradeSequence.GetRestoredDatabaseVersion();

	public override bool SupportLegacyDatabaseSplit => true;

	public override IEnumerable<SqlSchema> SchemasForVersion
	{
		get
		{
			ULS.SendTraceTag(4039128u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Calling SchemasForVersion for schema version '{0}'", ((SPContentDatabaseExtension)this).Version);
			IEnumerable<string> allSchemas = new DataStoreEnum[5]
			{
				DataStoreEnum.PublishedStore,
				DataStoreEnum.WorkingStore,
				DataStoreEnum.VersionsStore,
				DataStoreEnum.ReportingStore,
				DataStoreEnum.DiagnosticStore
			}.Select((DataStoreEnum s) => s.GetSchemaName(DatabaseType.Content));
			foreach (string contentSchemaName in allSchemas)
			{
				Tuple<string, System.Version> schemaKey = new Tuple<string, System.Version>(contentSchemaName, ((SPContentDatabaseExtension)this).Version);
				if (staticSchemaStorage.TryGetValue(schemaKey, out var schema))
				{
					ULS.SendTraceTag(4039129u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Found SqlSchema object for schema name '{0}' and version '{1}'", contentSchemaName, ((SPContentDatabaseExtension)this).Version);
				}
				else
				{
					ULS.SendTraceTag(4039130u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Building SqlSchema object for schema name '{0}' and version '{1}'", contentSchemaName, ((SPContentDatabaseExtension)this).Version);
					try
					{
						schema = PDESchema.GetInstance(contentSchemaName, ((SPContentDatabaseExtension)this).Version, DatabaseMetadata.GetInstance());
						staticSchemaStorage.TryAdd(schemaKey, schema);
					}
					catch (Exception ex)
					{
						if (ex is ArgumentException || ex is ArgumentNullException)
						{
							ULS.SendTraceTag(4039131u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Building SqlSchema object for schema name '{0}' and version '{1}' failed with error message: {2}", contentSchemaName, ((SPContentDatabaseExtension)this).Version, ex.Message);
						}
						else
						{
							ULS.SendExceptionTag(4039132u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex, "Building SqlSchema object for schema name '{0}' and version '{1}' failed with error message: {2}", contentSchemaName, ((SPContentDatabaseExtension)this).Version, ex.Message);
						}
						throw;
					}
				}
				yield return schema;
			}
		}
	}

	public override string SiteDeletionStoredProcedureName => PSDatabaseUtility.GetSiteDeletionStoredProcedureName();

	public override IEnumerable<SPContentDatabaseTestResult> ValidatePreMount(SPContentDatabase database, SPLog log)
	{
		if ((SPPersistedObject)(object)database == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("database");
		}
		IEnumerable<SPContentDatabaseTestResult> source = PsiServiceApplication.RunProjectDatabaseHealthChecks(database);
		return source.Where((SPContentDatabaseTestResult r) => r.Error);
	}

	public override void ProvisionLatestSchema(SPContentDatabase database)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "Provisioning project schema on database {0}, server {1}", new object[2]
		{
			((SPPersistedObject)database).DisplayName,
			database.Server
		});
		ULS.SendTraceTag(3774034u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, text);
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			Type typeFromHandle = typeof(PDEUpgradeSequence);
			TargetSchemaVersionAttribute val2 = typeFromHandle.GetCustomAttributes(typeof(TargetSchemaVersionAttribute), inherit: false).OfType<TargetSchemaVersionAttribute>().Single();
			ProvisionInternal(database, ProjectDatabaseSqlScript.GetProvisioningScript(), val2.TargetSchemaVersion);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ProvisionRestoredDatabaseCompatibleSchema(SPContentDatabase database)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "Provisioning backward compatible project schema on database {0}, server {1}", new object[2]
		{
			((SPPersistedObject)database).DisplayName,
			database.Server
		});
		ULS.SendTraceTag(3774035u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, text);
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			ProvisionInternal(database, ProjectDatabaseSqlScript.GetBackCompatProvisioningScript(DatabaseType.Content), PDEUpgradeSequence.GetRestoredDatabaseVersion());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void PreDatabaseDelete(SPContentDatabase database)
	{
	}

	public override void PostDatabaseMount(SPContentDatabase database)
	{
		if (PsiServiceApplication.TryGetProjectServiceApp(database.WebApplication, out var psiApp))
		{
			psiApp.GrantPermissionsToProjectSchemaInContentDatabase(database);
		}
	}

	public override void PostDatabaseCreate(SPContentDatabase database)
	{
		if (PsiServiceApplication.TryGetProjectServiceApp(database.WebApplication, out var psiApp))
		{
			psiApp.GrantPermissionsToProjectSchemaInContentDatabase(database);
		}
	}

	private static void ProvisionInternal(SPContentDatabase database, ProjectDatabaseSqlScript provScript, System.Version sequenceVersion)
	{
		IProjectServerSqlSession sessionWithoutSiteAffinity = SqlSessionManager.GetSessionWithoutSiteAffinity(((SPDatabase)database).DatabaseConnectionString);
		using IProjectServerTransactionedSqlSession projectServerTransactionedSqlSession = sessionWithoutSiteAffinity.GetTransactionedSqlSession("ProjectSchemaProvisioning");
		projectServerTransactionedSqlSession.MaxRecommendedCommandTextLength = 1048576;
		ProjectDatabaseConfiguration.ExecuteScript(projectServerTransactionedSqlSession, provScript);
		DatabaseVersionManager.CreateCachedDatabaseVersion(projectServerTransactionedSqlSession, sequenceVersion);
		DatabasePermissionsManager.EnsureDatabaseRoles(projectServerTransactionedSqlSession);
		projectServerTransactionedSqlSession.CommitTransaction();
	}

	public override void PostSiteRestore(SPSite site)
	{
		ULS.SendTraceTag(5309506u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Calling PostSiteRestore for site collection with ID '{0}'.", site.ID);
		if (PsiServiceApplication.TryGetProjectServiceApp(site.WebApplication, out var _))
		{
			ProjectInstance projectInstance = new ProjectInstance(site);
			projectInstance.OnPostSiteRestore();
		}
	}

	public override void PreSiteDelete(Guid siteId, Guid databaseId, Guid webAppId, bool gradualDelete, bool deleteForMigration)
	{
		ULS.SendTraceTag(5309507u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Calling PreSiteDelete for site collection with ID '{0}', gradualDelete = {1} and deleteForMigration = {2}.", siteId, gradualDelete, deleteForMigration);
		SPPersistedObject obj = SPFarm.Local.GetObject(webAppId);
		SPWebApplication webApp = (SPWebApplication)(object)((obj is SPWebApplication) ? obj : null);
		if (PsiServiceApplication.TryGetProjectServiceApp(webApp, out var _))
		{
			ProjectInstance.UpdateProjectInstanceDeletedState(siteId, databaseId, isDeleted: true);
			if (RDBUtils.IsRDBUserViewsEnabled())
			{
				ProjectInstance.DeleteRDBViews(siteId, databaseId);
			}
		}
	}

	public override void PostSiteCopy(Guid originalSiteId, Guid newSiteId, PostOperationResult result)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		ULS.SendTraceTag(5609675u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Entering PostSiteCopy for originalSiteId='{0}', newSiteId='{1}', about to resume project web instance after site copy.", originalSiteId, newSiteId);
		PauseOrResumeForSiteOperation(originalSiteId, pause: false);
		if ((int)result != 0)
		{
			return;
		}
		try
		{
			SPSite val = new SPSite(newSiteId);
			try
			{
				((SPContentDatabaseExtension)this).PostSiteRestore(val);
				PauseOrResumeForSiteOperation(newSiteId, pause: false);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(4317401u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Cannot find the SPSite object with ID '{0}'", newSiteId);
		}
	}

	public override void PostSiteMove(Guid originalSiteId, Guid newSiteId, PostOperationResult result)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(5609676u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Entering PostSiteMove for originalSiteId='{0}', newSiteId='{1}', about to resume project web instance after site move.", originalSiteId, newSiteId);
		PauseOrResumeForSiteOperation(originalSiteId, pause: false);
		if ((int)result == 0)
		{
			try
			{
				ProjectInstance projectInstance = new ProjectInstance(newSiteId);
				projectInstance.OnPostSiteMove();
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(4812944u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Cannot find the SPSite object with ID '{0}'", newSiteId);
			}
		}
	}

	public override void PreSiteCopy(Guid originalSiteId)
	{
		ULS.SendTraceTag(5609677u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Entering PreSiteCopy for originalSiteId='{0}', about to pause project web instance before site copy.", originalSiteId);
		PauseOrResumeForSiteOperation(originalSiteId, pause: true);
	}

	public override void PreSiteMove(Guid originalSiteId)
	{
		ULS.SendTraceTag(5609678u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Entering PreSiteMove for originalSiteId='{0}', about to pause project web instance before site move.", originalSiteId);
		PauseOrResumeForSiteOperation(originalSiteId, pause: true);
	}

	private void PauseOrResumeForSiteOperation(Guid sourceSiteID, bool pause)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		try
		{
			SPSite val = new SPSite(sourceSiteID);
			try
			{
				ULS.SendTraceTag(5609679u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Entering PauseOrResumeForSiteOperation for SiteId='{0}', Url='{1}', Pause='{1}'", val.ID, val.Url, pause);
				if (!PsiServiceApplication.TryGetProjectServiceApp(val.WebApplication, out var _))
				{
					return;
				}
				if (PsiServiceApplication.IsProjectInstanceDataInContentDatabase(val))
				{
					ProjectInstance projectInstance = new ProjectInstance(val);
					if (projectInstance.IsServiceDatabasePaused != pause)
					{
						projectInstance.IsServiceDatabasePaused = pause;
						projectInstance.Update();
					}
					if (!pause)
					{
						projectInstance.NotifyJobsAvailableToQueueService();
					}
				}
				else
				{
					ULS.SendTraceTag(5609680u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Project web instance with SiteId='{0}', Url='{1}' was not found, PauseOrResumeForSiteOperation will skip.", val.ID, val.Url);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(5849245u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Cannot find the SPSite object with ID '{0}'. This is expected only for unattached Content databases.", sourceSiteID);
		}
	}

	public override void PreDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId, SPDatabaseMigrationOptions migrationOptions)
	{
		ULS.SendTraceTag(5309510u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Calling PreDatabaseMigrate for source database '{0}', destination Content database '{1}' and site collection with ID '{2}'.", ((SPPersistedObject)sourceDatabase).DisplayName, ((SPPersistedObject)destinationDatabase).DisplayName, partitionId);
		throw new NotSupportedException("Project database migration is no longer supported.");
	}

	public override void PostDatabaseMigrate(SPDatabase sourceDatabase, SPContentDatabase destinationDatabase, Guid partitionId)
	{
		ULS.SendTraceTag(5309511u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Calling PostDatabaseMigrate for source database '{0}', destination Content database '{1}' and site collection with ID '{2}'.", ((SPPersistedObject)sourceDatabase).DisplayName, ((SPPersistedObject)destinationDatabase).DisplayName, partitionId);
		throw new NotSupportedException("Project database migration is no longer supported.");
	}
}
