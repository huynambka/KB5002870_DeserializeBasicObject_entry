using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009F9 RID: 2553
	internal static class SPSiteUpgradeManager
	{
		// Token: 0x06006A83 RID: 27267 RVA: 0x0032234C File Offset: 0x0032054C
		internal static void QueueSiteCollectionForUpgrade(SPSite site, SPSiteUpgradeType upgradeType, bool sendEmail, byte priority = 127)
		{
			byte[] array = ((site.SiteSubscription == null) ? null : site.SiteSubscription.Id.Id.ToByteArray());
			int num = ((site.RootWeb.CurrentUser == null) ? 1073741823 : site.RootWeb.CurrentUser.ID);
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.UpgradeSite, site.RootWeb))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddToSiteUpgradeQueue(new Guid?(site.ID), array, new int?((int)upgradeType), new bool?(sendEmail), new byte?(priority), new int?(num)))
				{
					if (!site.ContentDatabase.SupportsUserIdInSiteUpgradeSessions)
					{
						spsqlCommand.Parameters.RemoveAt("@UserId");
					}
					site.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			if (!site.QueuedForUpgrade)
			{
				site.QueuedForUpgrade = true;
				site.QueuedForUpgradeBuildVersion = site.BuildVersion;
			}
			ULS.SendTraceTag(3674575U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: Queued site collection [{1}] for {2} by {4}, email requested={3}.", new object[] { site.ContentDatabase, site.ID, upgradeType, sendEmail, num });
		}

		// Token: 0x06006A84 RID: 27268 RVA: 0x003224B4 File Offset: 0x003206B4
		internal static SPUpgradeSiteRequest NextUpgradeSiteRequest(SPContentDatabase db, byte priority)
		{
			SPUpgradeSiteRequest spupgradeSiteRequest = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_FetchNextSiteForUpgrade(new byte?(priority), new bool?(db.WebApplication.UseLatestDatabaseSchema)))
			{
				if (db.StoredProceduresSchemaVersion < new Version("16.0.66.0"))
				{
					spsqlCommand.Parameters.RemoveAt("@IncludeB2BUpgrade");
				}
				using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						if (!sqlDataReader.IsDBNull(0))
						{
							spupgradeSiteRequest = new SPUpgradeSiteRequest();
							spupgradeSiteRequest.SiteId = sqlDataReader.GetGuid(0);
							spupgradeSiteRequest.UpgradeType = (SPSiteUpgradeType)sqlDataReader.GetInt32(1);
							spupgradeSiteRequest.SendEmail = sqlDataReader.GetBoolean(2);
						}
					}
				}
			}
			if (spupgradeSiteRequest != null)
			{
				ULS.SendTraceTag(3674576U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: Found site collection [{1}] queued for {2}, email requested={3}.", new object[] { db, spupgradeSiteRequest.SiteId, spupgradeSiteRequest.UpgradeType, spupgradeSiteRequest.SendEmail });
			}
			else
			{
				ULS.SendTraceTag(3674577U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: Queue is empty.", new object[] { db });
			}
			return spupgradeSiteRequest;
		}

		// Token: 0x06006A85 RID: 27269 RVA: 0x00322604 File Offset: 0x00320804
		internal static SPUpgradeSiteRequest NextUpgradeRetrySiteRequest(SPContentDatabase db)
		{
			SPUpgradeSiteRequest spupgradeSiteRequest = null;
			if (db.SupportsSiteUpgradeRetry)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_FetchNextSiteForUpgradeRetry(new int?(3), new int?(24)))
				{
					using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							if (!sqlDataReader.IsDBNull(0))
							{
								spupgradeSiteRequest = new SPUpgradeSiteRequest();
								spupgradeSiteRequest.SiteId = sqlDataReader.GetGuid(0);
								spupgradeSiteRequest.UpgradeType = (SPSiteUpgradeType)sqlDataReader.GetInt32(1);
								spupgradeSiteRequest.SendEmail = sqlDataReader.GetBoolean(2);
							}
						}
					}
				}
				if (spupgradeSiteRequest != null)
				{
					ULS.SendTraceTag(4514184U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: Found site collection [{1}] queued for retry {2}, email requested={3}.", new object[] { db, spupgradeSiteRequest.SiteId, spupgradeSiteRequest.UpgradeType, spupgradeSiteRequest.SendEmail });
				}
				else
				{
					ULS.SendTraceTag(4514185U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: retry Queue is empty.", new object[] { db });
				}
			}
			return spupgradeSiteRequest;
		}

		// Token: 0x06006A86 RID: 27270 RVA: 0x00322730 File Offset: 0x00320930
		internal static IEnumerable<SPSiteUpgradeSessionInfo> GetSiteUpgradeSession(SPContentDatabase db, SPSiteSubscription sitesubscription, bool hideWaiting, bool showInProgress, bool showCompleted, bool showFailed)
		{
			byte[] array = ((sitesubscription == null) ? null : sitesubscription.Id.Id.ToByteArray());
			SPChunkedArrayList<SPSiteUpgradeSessionInfo> spchunkedArrayList = new SPChunkedArrayList<SPSiteUpgradeSessionInfo>(100);
			using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_GetSiteUpgradeSession(array, new bool?(hideWaiting), new bool?(showInProgress), new bool?(showCompleted), new bool?(showFailed)))
			{
				using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						spchunkedArrayList.Append(new SPSiteUpgradeSessionInfo(sqlDataReader));
					}
				}
			}
			return spchunkedArrayList;
		}

		// Token: 0x06006A87 RID: 27271 RVA: 0x003227E0 File Offset: 0x003209E0
		internal static void RemoveSiteFromUpgradeQueue(SPContentDatabase db, Guid siteId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RemoveFromSiteUpgradeQueue(new Guid?(siteId)))
			{
				db.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue == 0)
				{
					throw new SPUpgradeException(SPResource.GetString("SiteUpgradeSessionCannotBeRemoved", new object[0]));
				}
			}
			ULS.SendTraceTag(3674578U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: Removed site collection [{1}] from queue.", new object[] { db, siteId });
		}

		// Token: 0x06006A88 RID: 27272 RVA: 0x00322870 File Offset: 0x00320A70
		internal static void ResetStaleUpgradeSession(SPContentDatabase db, byte Priority)
		{
			if (db.SupportsSiteUpgradeRetry)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ResetStaleSiteUpgradeSession(new byte?(Priority)))
				{
					db.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				ULS.SendTraceTag(4514186U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade queue for [{0}]: ResetStaleUpgradeSession.", new object[] { db });
			}
		}

		// Token: 0x06006A89 RID: 27273 RVA: 0x003228E4 File Offset: 0x00320AE4
		internal static void UpgradeSite(SPContentDatabase contentDatabase, Guid siteId, SPSiteUpgradeType upgradeType, bool sendEmail)
		{
			ULS.SendTraceTag(1597977U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Upgrade site: Upgrade has been requested for site collection with Id {0}", new object[] { siteId });
			SPSite spsite = null;
			try
			{
				spsite = new SPSite(siteId);
				if (spsite.ContentDatabase.Id != contentDatabase.Id)
				{
					throw new FileNotFoundException("site collection doesn't exist in this database");
				}
				if (spsite.ReadLocked && spsite.WriteLocked)
				{
					throw new SPException(SPResource.GetString("SiteLockedOrOverquota", new object[0]));
				}
				SPUpgradeOperationFlags spupgradeOperationFlags = SPUpgradeOperationFlags.Recursive;
				if (upgradeType == SPSiteUpgradeType.VersionUpgrade)
				{
					spupgradeOperationFlags |= SPUpgradeOperationFlags.V2VSiteUpgrade;
				}
				SPManager.Instance.RunUpgradeSiteSession(spsite, spupgradeOperationFlags, sendEmail, true);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(1597978U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Upgrade site: site collection doesn't exist {0}: {1}.", new object[] { siteId, ex.Message });
				SPSiteUpgradeManager.RemoveSiteFromUpgradeQueue(contentDatabase, siteId);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1360673U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Upgrade site: Upgrade threw an exception for site collection {0}: {1}.", new object[] { spsite.Url, ex2 });
				SPUpgradeSiteSession.ReleaseSiteUpgradeLock(siteId, Guid.Empty, 2);
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Invalidate();
				}
			}
		}

		// Token: 0x06006A8A RID: 27274 RVA: 0x00322A3C File Offset: 0x00320C3C
		internal static void QueueSiteForUpgrade(SPSite site)
		{
			if (site.QueuedForUpgrade)
			{
				return;
			}
			ThreadPool.QueueUserWorkItem(new WaitCallback(SPSiteUpgradeManager.QueueSiteForUpgradeWorker), site.ID);
		}

		// Token: 0x06006A8B RID: 27275 RVA: 0x00322AE8 File Offset: 0x00320CE8
		private static void QueueSiteForUpgradeWorker(object data)
		{
			try
			{
				Guid siteId = (Guid)data;
				ULS.SendTraceTag(4313611U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Queue site collection for upgrade. Id=[{0}].", new object[] { siteId });
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(siteId))
					{
						spsite.StartUpgradeBypassAllowUpgradeCheck(new SPSiteUpgradeParameters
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
					}
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4313612U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Queue site collection for upgrade failed. Exception=[{0}].", new object[] { ex.Message });
			}
			finally
			{
				SPRequestManager.ForceDisposal();
			}
		}

		// Token: 0x04003F17 RID: 16151
		internal const byte HighPriority = 10;

		// Token: 0x04003F18 RID: 16152
		internal const byte NormalPriority = 127;

		// Token: 0x04003F19 RID: 16153
		internal const byte AllPriority = 255;
	}
}
