using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library.Slapi;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DatabaseMaintenanceTimerJob : IProjectFarmLevelTimerJob, IProjectServerTimerJob
{
	public string Name => "DatabaseMaintenanceJob";

	public string DisplayName => PSResourceManager.PSI.GetString("DATABASEMAINTENANCE_TIMERJOB_TITLE");

	public string Description => PSResourceManager.PSI.GetString("DATABASEMAINTENANCE_TIMERJOB_DESCRIPTION");

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	public void Execute(PsiServiceApplication psi)
	{
		LogAllDatabaseVersions();
		ComputeQuotaUsageCheck(psi);
	}

	private void ComputeQuotaUsageCheck(PsiServiceApplication psi)
	{
		List<object> results = null;
		ProjectInstanceManager.RunForAllDatabasesInParallelPerDatabaseServer(psi, delegate(SPContentDatabase contentDatabase, out object result)
		{
			result = null;
			PerformQuotaUsageCheckForContentDatabaseServer(psi, contentDatabase);
		}, out results);
	}

	private void LogAllDatabaseVersions()
	{
		SPContentDatabase[] allContentDatabases = GetAllContentDatabases();
		if (allContentDatabases == null)
		{
			return;
		}
		IEnumerable<IGrouping<string, SPContentDatabase>> source = from db in allContentDatabases
			group db by ((SPDatabase)db).NormalizedDataSource;
		source.AsParallel().WithDegreeOfParallelism(source.Count()).ForAll(delegate(IGrouping<string, SPContentDatabase> databases)
		{
			foreach (SPContentDatabase database in databases)
			{
				LogDatabaseVersion(database);
			}
		});
	}

	private void LogDatabaseVersion(SPContentDatabase contentDatabase)
	{
		try
		{
			IProjectServerSqlSession sessionWithoutSiteAffinity = SqlSessionManager.GetSessionWithoutSiteAffinity(((SPDatabase)contentDatabase).DatabaseConnectionString);
			Version databaseVersion = DatabaseVersionManager.GetDatabaseVersion(sessionWithoutSiteAffinity);
			PJContentDatabaseVersionLog.WriteLog(((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPDatabase)contentDatabase).NormalizedDataSource, ((SPDatabase)contentDatabase).BuildVersion.ToString(), databaseVersion.ToString());
		}
		catch
		{
			ULS.SendTraceTag(6898272u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Failed to read Content Database version number for database: '{0}'/'{1}'", contentDatabase.Server, ((SPPersistedObject)contentDatabase).DisplayName);
		}
	}

	private SPContentDatabase[] GetAllContentDatabases()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		SPFarm val = null;
		try
		{
			val = SPFarm.Local;
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(6939746u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Failed to determine the local farm.");
				return null;
			}
			SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)val.Services).GetValue<SPWebService>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				return null;
			}
			SPWebApplicationCollection source = new SPWebApplicationCollection(value);
			return ((IEnumerable<SPWebApplication>)source).SelectMany((SPWebApplication webApp) => (IEnumerable<SPContentDatabase>)(((SPPersistedObject)(object)webApp != (SPPersistedObject)null) ? ((IEnumerable)((IEnumerable)webApp.ContentDatabases).OfType<SPContentDatabase>()) : ((IEnumerable)new SPContentDatabase[0]))).ToArray();
		}
		catch (Exception ex)
		{
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(6939747u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Failed to get full list of Content Databases. Farm Id unknown. Exception: {0}", ex);
			}
			else
			{
				ULS.SendTraceTag(6939776u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Failed to get full list of Content Databases. Farm Id {0}. Exception: {1}", ((SPPersistedObject)val).Id, ex);
			}
			return null;
		}
	}

	private void PerformQuotaUsageCheckForContentDatabaseServer(PsiServiceApplication psi, SPContentDatabase contentDatabase)
	{
		ULS.SendTraceTag(4482445u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Performing quota usage check for Database '{0}'/'{1}'.", contentDatabase.Server, ((SPPersistedObject)contentDatabase).DisplayName);
		HashSet<Guid> hashSet = psi.ReadProjectSiteIdsFromDatabase(contentDatabase, null, onlineOnly: true);
		if (!hashSet.Any())
		{
			ULS.SendTraceTag(6640984u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Skipping DB '{0}'/'{1}' because it does not have any project instance in it.", contentDatabase.Server, ((SPPersistedObject)contentDatabase).DisplayName);
			return;
		}
		List<Exception> list = new List<Exception>();
		ULS.SendTraceTag(4482446u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Computing quota usage estimates for Database '{0}'/'{1}'.", contentDatabase.Server, ((SPPersistedObject)contentDatabase).DisplayName);
		ProjectInstance firstValidInstanceFromSiteIds = ProjectInstanceManager.GetFirstValidInstanceFromSiteIds(hashSet);
		if (firstValidInstanceFromSiteIds == null)
		{
			ULS.SendTraceTag(6640985u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Skipping DB '{0}'/'{1}' because it does not have any valid project instance in it.", contentDatabase.Server, ((SPPersistedObject)contentDatabase).DisplayName);
			return;
		}
		DBContentQuota.UpdateContentDbUsageEstimates((SPDatabase)(object)contentDatabase, firstValidInstanceFromSiteIds.SiteId, list);
		foreach (Guid item in hashSet)
		{
			ULS.SendTraceTag(4482447u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Checking and enforcing quota usage for Project Site '{0}' in Database '{1}'/'{2}'", item, contentDatabase.Server, ((SPPersistedObject)contentDatabase).DisplayName);
			CheckAndEnforcePWAUsage(item);
		}
		if (list.Any())
		{
			AggregateException ex = new AggregateException(list);
			ULS.SendTraceTag(6640986u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Quota usage check for DB server '{0}'/'{1}' is complete. But there were exception while running it : {2}.", contentDatabase.Server, ((SPPersistedObject)contentDatabase).DisplayName, ex.ToString());
			throw ex;
		}
		ULS.SendTraceTag(4482448u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Quota usage check for DB server '{0}'/'{1}' is complete.", contentDatabase.Server, ((SPPersistedObject)contentDatabase).DisplayName);
	}

	private void CheckAndEnforcePWAUsage(Guid siteId)
	{
		using IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(siteId, (SPUrlZone)0);
		DBQuota instance = DBQuota.GetInstance(context);
		instance.CheckAndEnforceDatabaseQuota();
	}
}
