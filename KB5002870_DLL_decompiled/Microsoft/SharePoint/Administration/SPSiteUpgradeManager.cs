using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPSiteUpgradeManager
{
	internal const byte HighPriority = 10;

	internal const byte NormalPriority = 127;

	internal const byte AllPriority = byte.MaxValue;

	internal static void QueueSiteCollectionForUpgrade(SPSite site, SPSiteUpgradeType upgradeType, bool sendEmail, byte priority = 127)
	{
		byte[] subscriptionId = ((site.SiteSubscription == null) ? null : site.SiteSubscription.Id.Id.ToByteArray());
		int num = ((site.RootWeb.CurrentUser == null) ? 1073741823 : site.RootWeb.CurrentUser.ID);
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.UpgradeSite, site.RootWeb))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddToSiteUpgradeQueue(site.ID, subscriptionId, (int)upgradeType, sendEmail, priority, num);
			if (!site.ContentDatabase.SupportsUserIdInSiteUpgradeSessions)
			{
				sPSqlCommand.Parameters.RemoveAt("@UserId");
			}
			site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		if (!site.QueuedForUpgrade)
		{
			site.QueuedForUpgrade = true;
			site.QueuedForUpgradeBuildVersion = site.BuildVersion;
		}
		ULS.SendTraceTag(3674575u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: Queued site collection [{1}] for {2} by {4}, email requested={3}.", site.ContentDatabase, site.ID, upgradeType, sendEmail, num);
	}

	internal static SPUpgradeSiteRequest NextUpgradeSiteRequest(SPContentDatabase db, byte priority)
	{
		SPUpgradeSiteRequest sPUpgradeSiteRequest = null;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_FetchNextSiteForUpgrade(priority, db.WebApplication.UseLatestDatabaseSchema))
		{
			if (db.StoredProceduresSchemaVersion < new Version("16.0.66.0"))
			{
				sPSqlCommand.Parameters.RemoveAt("@IncludeB2BUpgrade");
			}
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					sPUpgradeSiteRequest = new SPUpgradeSiteRequest();
					sPUpgradeSiteRequest.SiteId = sqlDataReader.GetGuid(0);
					sPUpgradeSiteRequest.UpgradeType = (SPSiteUpgradeType)sqlDataReader.GetInt32(1);
					sPUpgradeSiteRequest.SendEmail = sqlDataReader.GetBoolean(2);
				}
			}
		}
		if (sPUpgradeSiteRequest != null)
		{
			ULS.SendTraceTag(3674576u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: Found site collection [{1}] queued for {2}, email requested={3}.", db, sPUpgradeSiteRequest.SiteId, sPUpgradeSiteRequest.UpgradeType, sPUpgradeSiteRequest.SendEmail);
		}
		else
		{
			ULS.SendTraceTag(3674577u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: Queue is empty.", db);
		}
		return sPUpgradeSiteRequest;
	}

	internal static SPUpgradeSiteRequest NextUpgradeRetrySiteRequest(SPContentDatabase db)
	{
		SPUpgradeSiteRequest sPUpgradeSiteRequest = null;
		if (db.SupportsSiteUpgradeRetry)
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_FetchNextSiteForUpgradeRetry(3, 24))
			{
				using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					if (!sqlDataReader.IsDBNull(0))
					{
						sPUpgradeSiteRequest = new SPUpgradeSiteRequest();
						sPUpgradeSiteRequest.SiteId = sqlDataReader.GetGuid(0);
						sPUpgradeSiteRequest.UpgradeType = (SPSiteUpgradeType)sqlDataReader.GetInt32(1);
						sPUpgradeSiteRequest.SendEmail = sqlDataReader.GetBoolean(2);
					}
				}
			}
			if (sPUpgradeSiteRequest != null)
			{
				ULS.SendTraceTag(4514184u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: Found site collection [{1}] queued for retry {2}, email requested={3}.", db, sPUpgradeSiteRequest.SiteId, sPUpgradeSiteRequest.UpgradeType, sPUpgradeSiteRequest.SendEmail);
			}
			else
			{
				ULS.SendTraceTag(4514185u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: retry Queue is empty.", db);
			}
		}
		return sPUpgradeSiteRequest;
	}

	internal static IEnumerable<SPSiteUpgradeSessionInfo> GetSiteUpgradeSession(SPContentDatabase db, SPSiteSubscription sitesubscription, bool hideWaiting, bool showInProgress, bool showCompleted, bool showFailed)
	{
		byte[] subscriptionId = sitesubscription?.Id.Id.ToByteArray();
		SPChunkedArrayList<SPSiteUpgradeSessionInfo> sPChunkedArrayList = new SPChunkedArrayList<SPSiteUpgradeSessionInfo>(100);
		using SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_GetSiteUpgradeSession(subscriptionId, hideWaiting, showInProgress, showCompleted, showFailed);
		using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sPChunkedArrayList.Append(new SPSiteUpgradeSessionInfo(sqlDataReader));
		}
		return sPChunkedArrayList;
	}

	internal static void RemoveSiteFromUpgradeQueue(SPContentDatabase db, Guid siteId)
	{
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RemoveFromSiteUpgradeQueue(siteId))
		{
			db.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 0)
			{
				throw new SPUpgradeException(SPResource.GetString("SiteUpgradeSessionCannotBeRemoved"));
			}
		}
		ULS.SendTraceTag(3674578u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: Removed site collection [{1}] from queue.", db, siteId);
	}

	internal static void ResetStaleUpgradeSession(SPContentDatabase db, byte Priority)
	{
		if (db.SupportsSiteUpgradeRetry)
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ResetStaleSiteUpgradeSession(Priority))
			{
				db.SqlSession.ExecuteNonQuery(sPSqlCommand);
			}
			ULS.SendTraceTag(4514186u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: ResetStaleUpgradeSession.", db);
		}
	}

	internal static void UpgradeSite(SPContentDatabase contentDatabase, Guid siteId, SPSiteUpgradeType upgradeType, bool sendEmail)
	{
		ULS.SendTraceTag(1597977u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade site: Upgrade has been requested for site collection with Id {0}", siteId);
		SPSite sPSite = null;
		try
		{
			sPSite = new SPSite(siteId);
			if (sPSite.ContentDatabase.Id != contentDatabase.Id)
			{
				throw new FileNotFoundException("site collection doesn't exist in this database");
			}
			if (sPSite.ReadLocked && sPSite.WriteLocked)
			{
				throw new SPException(SPResource.GetString("SiteLockedOrOverquota"));
			}
			SPUpgradeOperationFlags sPUpgradeOperationFlags = SPUpgradeOperationFlags.Recursive;
			if (upgradeType == SPSiteUpgradeType.VersionUpgrade)
			{
				sPUpgradeOperationFlags |= SPUpgradeOperationFlags.V2VSiteUpgrade;
			}
			SPManager.Instance.RunUpgradeSiteSession(sPSite, sPUpgradeOperationFlags, sendEmail);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1597978u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Upgrade site: site collection doesn't exist {0}: {1}.", siteId, ex.Message);
			RemoveSiteFromUpgradeQueue(contentDatabase, siteId);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1360673u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Upgrade site: Upgrade threw an exception for site collection {0}: {1}.", sPSite.Url, ex2);
			SPUpgradeSiteSession.ReleaseSiteUpgradeLock(siteId, Guid.Empty, 2);
		}
		finally
		{
			sPSite?.Invalidate();
		}
	}

	internal static void QueueSiteForUpgrade(SPSite site)
	{
		if (!site.QueuedForUpgrade)
		{
			ThreadPool.QueueUserWorkItem(QueueSiteForUpgradeWorker, site.ID);
		}
	}

	private static void QueueSiteForUpgradeWorker(object data)
	{
		try
		{
			Guid siteId = (Guid)data;
			ULS.SendTraceTag(4313611u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Queue site collection for upgrade. Id=[{0}].", siteId);
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(siteId);
				sPSite.StartUpgradeBypassAllowUpgradeCheck(new SPSiteUpgradeParameters
				{
					UpgradeType = SPSiteUpgradeType.BuildUpgrade,
					QueueOnly = true,
					ConsoleOutput = false,
					ThrowIfUpgradeNotNeeded = false,
					SendEmail = false,
					CheckConcurrentSiteUpgradeSession = true,
					Priority = 127,
					SkipPreChecks = true
				});
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4313612u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Queue site collection for upgrade failed. Exception=[{0}].", ex.Message);
		}
		finally
		{
			SPRequestManager.ForceDisposal();
		}
	}
}
