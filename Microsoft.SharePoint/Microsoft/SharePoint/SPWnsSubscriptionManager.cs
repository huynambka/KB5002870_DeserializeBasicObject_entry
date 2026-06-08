using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200173F RID: 5951
	internal class SPWnsSubscriptionManager : ISPWnsSubscriptionManager
	{
		// Token: 0x0600F64B RID: 63051 RVA: 0x006040E0 File Offset: 0x006022E0
		public void DeleteSubscription(Guid databaseId, Guid siteId, Guid alertId, int userId)
		{
			SPContentDatabase spcontentDatabase = SPFarm.LocalOrThrow.GetObject(databaseId) as SPContentDatabase;
			if (spcontentDatabase == null)
			{
				throw new ArgumentException("Database does not exist", "databaseId");
			}
			int num = 0;
			if (SPWnsSubscriptionManager.ShouldExcludeWnsFromSubscribedCalculation)
			{
				num |= 1;
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteSubscription(new Guid?(siteId), new Guid?(alertId), new int?(userId), new int?(num)))
			{
				if (!spcontentDatabase.SupportsSubscriptionModificationFlags && spsqlCommand.Parameters.Contains("@SubscriptionModificationFlags"))
				{
					spsqlCommand.Parameters.RemoveAt("@SubscriptionModificationFlags");
				}
				spcontentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					ULS.SendTraceTag(4478688U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "DeleteSubscription failed to delete notification. Return: {0} Site: {1} Alert: {2} UserId: {3}", new object[] { spsqlCommand.ReturnValue, siteId, alertId, userId });
				}
			}
		}

		// Token: 0x0600F64C RID: 63052 RVA: 0x006041F4 File Offset: 0x006023F4
		public void SetChannelTimeout(Guid siteId, Guid webId, Guid alertId, string channelTimeout)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableChannelThrottledUpdates))
			{
				return;
			}
			using (SPSite spsite = new SPSite(siteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(webId))
				{
					SPAlert spalert = null;
					using (new SPMonitoredScope(false, 0U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "GetAlertForChannelTimoutUpdate", true, true, true, null, new ISPScopedPerformanceMonitor[0]))
					{
						SPAlertCollection spalertCollection;
						if (SPFarm.CheckFlag(ServerDebugFlags.DisableSingleAlertIdQuerying))
						{
							spalertCollection = spweb.Alerts;
						}
						else
						{
							spalertCollection = new SPAlertCollection(spsite, spweb, alertId);
						}
						try
						{
							spalert = spalertCollection[alertId];
						}
						catch (SPException)
						{
							ULS.SendTraceTag(7968393U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "SetChannelTimeout - alert could not be found - Site: {0} Alert: {1}", new object[] { siteId, alertId });
							return;
						}
					}
					if (spalert != null)
					{
						spalert.Properties["wnsthrottleexpires"] = channelTimeout;
						spalert.Update();
					}
				}
			}
		}

		// Token: 0x17004C08 RID: 19464
		// (get) Token: 0x0600F64D RID: 63053 RVA: 0x00604314 File Offset: 0x00602514
		private static bool ShouldExcludeWnsFromSubscribedCalculation
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPWnsSubscriptionManager.s_IdExcludeWnsFromSubscribedCalculation, "12/11/2017", "ExcludeWnsFromSubscribedCalculation");
			}
		}

		// Token: 0x0400990F RID: 39183
		private static Guid s_IdExcludeWnsFromSubscribedCalculation = new Guid("52052BDB-3FEE-418F-ACD7-E74CDFA8221E");
	}
}
