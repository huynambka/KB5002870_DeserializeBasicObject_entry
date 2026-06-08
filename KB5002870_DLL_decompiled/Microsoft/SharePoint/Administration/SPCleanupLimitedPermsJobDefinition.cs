using System;
using System.Collections;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("3381C7DC-1549-498A-8FB4-012E0FFD2C00")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPCleanupLimitedPermsJobDefinition : SPSiteQuerySitesJobDefinition
{
	private enum CleanupLimitedPermsFields
	{
		Min = 0,
		ScopeId = 0,
		Type = 1,
		Max = 2
	}

	internal const string DefaultName = "job-cleanup-limited-perms";

	private const int c_refreshInternalInDays = 90;

	private const string c_EnableLimitedPermsCleanupJobDatabase = "EnableLimitedPermsCleanupJob";

	public override string DisplayName => SPResource.GetString("TimerJobTitleCleanupLimitedPerms");

	public override string Description => SPResource.GetString("TimerJobDescriptionCleanupLimitedPerms");

	public override string JobName => "CleanupLimitedPerms";

	public override bool UseHighAvailabilityLock => true;

	public override int RefreshInternalInDays
	{
		get
		{
			if (SPFarm.CheckFlag((ServerDebugFlags)1094))
			{
				return 0;
			}
			return 90;
		}
	}

	public override bool EnableBackup => true;

	public SPCleanupLimitedPermsJobDefinition()
	{
	}

	public SPCleanupLimitedPermsJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override bool ProcessSite(SPContentDatabase db, Guid siteId, SPJobState jobState)
	{
		if (!db.SupportsLimitedPermsCleanup3)
		{
			return false;
		}
		bool flag = false;
		int num = 1;
		Guid scopeIdStart = Guid.Empty;
		int num2 = 0;
		while (!flag)
		{
			ArrayList limitedPermissonCleanupBatch = GetLimitedPermissonCleanupBatch(db, siteId, scopeIdStart);
			LogCountStats(db, siteId, limitedPermissonCleanupBatch.Count, num);
			if (limitedPermissonCleanupBatch.Count >= base.FetchLimit)
			{
				ULS.SendTraceTag(21361827u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "CleanupLimitedPerms.ProcessSite: FetchLimit reached on content database {0} SiteId: {1} Scope Count: {2} Batch: {3}", db.Name, siteId.ToString(), limitedPermissonCleanupBatch.Count, num);
			}
			for (int i = 0; i < limitedPermissonCleanupBatch.Count; i++)
			{
				Guid scopeId = Guid.Empty;
				SPFileSystemObjectType sPFileSystemObjectType = SPFileSystemObjectType.Invalid;
				try
				{
					object[] array = (object[])limitedPermissonCleanupBatch[i];
					scopeId = (Guid)array[0];
					sPFileSystemObjectType = (SPFileSystemObjectType)(byte)array[1];
					ULS.SendTraceTag(21361857u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite. Attempting to remove limited role assignments from: SiteId: {0} Type: {1} ScopeId: {2}", siteId.ToString(), sPFileSystemObjectType.ToString(), scopeId.ToString());
					if (sPFileSystemObjectType == SPFileSystemObjectType.File || sPFileSystemObjectType == SPFileSystemObjectType.Folder || sPFileSystemObjectType == SPFileSystemObjectType.Web)
					{
						if (!EnsureNecessaryLimitedPermsOnScope(db, siteId, scopeId, sPFileSystemObjectType, out var cPermsRemoved))
						{
							ULS.SendTraceTag(21361866u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "CleanupLimitedPerms.ProcessSite. Failure to remove limited role assignments from: SiteId: {0} Type: {1} ScopeId: {2}", siteId.ToString(), sPFileSystemObjectType.ToString(), scopeId.ToString());
						}
						num2 += cPermsRemoved;
					}
					else
					{
						ULS.SendTraceTag(21361859u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CleanupLimitedPerms.ProcessSite. Unexpected Type: SiteId: {0} Type: {1} ScopeId: {2}", siteId.ToString(), sPFileSystemObjectType.ToString(), scopeId.ToString());
					}
					if (jobState.ShouldStop || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
					{
						ULS.SendTraceTag(21361867u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: System asks for stop on content database {0} SiteId: {1}", db.Name, siteId.ToString());
						return false;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21361868u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CleanupLimitedPerms.ProcessSite: Failure during perm cleanup. SiteId: {0} Type: {1} ScopeId: {2} Exception: {3}", siteId.ToString(), sPFileSystemObjectType.ToString(), scopeId.ToString(), ex);
				}
			}
			num++;
			if (limitedPermissonCleanupBatch.Count < base.FetchLimit)
			{
				flag = true;
				continue;
			}
			object[] array2 = (object[])limitedPermissonCleanupBatch[limitedPermissonCleanupBatch.Count - 1];
			scopeIdStart = (Guid)array2[0];
		}
		if (num2 == 0)
		{
			ULS.SendTraceTag(22163593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: Content database {0} SiteId: {1} Perms Removed: {2} Batches: {3}", db.Name, siteId.ToString(), num2, num - 1);
		}
		else
		{
			ULS.SendTraceTag(22163594u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: Content database {0} SiteId: {1} Perms Removed: {2} Batches: {3}", db.Name, siteId.ToString(), num2, num - 1);
		}
		return true;
	}

	private ArrayList GetLimitedPermissonCleanupBatch(SPContentDatabase db, Guid siteId, Guid scopeIdStart)
	{
		ArrayList arrayList = new ArrayList();
		ULS.SendTraceTag(21361869u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.GetBatch: Running detect query on content database {0} SiteId: {1} ScopeIdStart: {2}", db.Name, siteId.ToString(), scopeIdStart.ToString());
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetUnecessaryLimitedScopesV2(siteId, scopeIdStart, (int)base.FetchLimit);
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				object[] array = new object[sqlDataReader.FieldCount];
				sqlDataReader.GetValues(array);
				arrayList.Add(array);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21361871u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CleanupLimitedPerms.GetBatch: Failure on content database {0} SiteId: {1}; Exception: {2}", db.Name, siteId.ToString(), ex);
		}
		return arrayList;
	}

	private bool EnsureNecessaryLimitedPermsOnScope(SPContentDatabase db, Guid siteId, Guid scopeId, SPFileSystemObjectType type, out int cPermsRemoved)
	{
		cPermsRemoved = 0;
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecEnsureNecessaryLimitedPermsOnScopeV2(siteId, scopeId);
			db.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 0)
			{
				ULS.SendTraceTag(21361860u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.EnsureNecessaryLimitedPermsOnScope: {0} Perms removed from: SiteId: {1} ScopeId {2} Type: {3}", sPSqlCommand.ReturnValue, siteId.ToString(), scopeId.ToString(), type.ToString());
				return true;
			}
			ULS.SendTraceTag(21361856u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.EnsureNecessaryLimitedPermsOnScope: {0} Perms removed from: SiteId: {1} ScopeId {2} Type: {3}", sPSqlCommand.ReturnValue, siteId.ToString(), scopeId.ToString(), type.ToString());
			cPermsRemoved = sPSqlCommand.ReturnValue;
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21361858u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CleanupLimitedPerms.EnsureNecessaryLimitedPermsOnScope: Failure on content database {0} SiteId: {1}; Exception: {2}", db.Name, siteId.ToString(), ex);
		}
		return false;
	}

	private void LogCountStats(SPContentDatabase db, Guid siteId, int count, int cBatch)
	{
		if (count == 0)
		{
			ULS.SendTraceTag(21361873u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", db.Name, siteId.ToString(), count, cBatch);
		}
		else if (count <= 10)
		{
			ULS.SendTraceTag(21361874u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", db.Name, siteId.ToString(), count, cBatch);
		}
		else if (count <= 25)
		{
			ULS.SendTraceTag(21361875u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", db.Name, siteId.ToString(), count, cBatch);
		}
		else if (count <= 50)
		{
			ULS.SendTraceTag(21361876u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", db.Name, siteId.ToString(), count, cBatch);
		}
		else if (count <= 100)
		{
			ULS.SendTraceTag(21361877u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", db.Name, siteId.ToString(), count, cBatch);
		}
		else if (count <= 500)
		{
			ULS.SendTraceTag(21361878u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", db.Name, siteId.ToString(), count, cBatch);
		}
		else if (count <= 1000)
		{
			ULS.SendTraceTag(21361879u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", db.Name, siteId.ToString(), count, cBatch);
		}
		else if (count <= 2000)
		{
			ULS.SendTraceTag(21361880u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", db.Name, siteId.ToString(), count, cBatch);
		}
		else if (count <= 5000)
		{
			ULS.SendTraceTag(21361881u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", db.Name, siteId.ToString(), count, cBatch);
		}
		else if (count <= 10000)
		{
			ULS.SendTraceTag(21361882u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", db.Name, siteId.ToString(), count, cBatch);
		}
	}

	public override void ModifySiteQuery(SPSiteQuery query)
	{
	}

	public override bool FlightEnabled(SPContentDatabase db)
	{
		if (!db.SupportsLimitedPermsCleanup3)
		{
			return false;
		}
		return true;
	}
}
