using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPWnsSubscriptionManager : ISPWnsSubscriptionManager
{
	private static Guid s_IdExcludeWnsFromSubscribedCalculation = new Guid("52052BDB-3FEE-418F-ACD7-E74CDFA8221E");

	private static bool ShouldExcludeWnsFromSubscribedCalculation => !SPKillSwitch.IsActivated(s_IdExcludeWnsFromSubscribedCalculation, "12/11/2017", "ExcludeWnsFromSubscribedCalculation");

	public void DeleteSubscription(Guid databaseId, Guid siteId, Guid alertId, int userId)
	{
		SPContentDatabase sPContentDatabase = SPFarm.LocalOrThrow.GetObject(databaseId) as SPContentDatabase;
		if (sPContentDatabase == null)
		{
			throw new ArgumentException("Database does not exist", "databaseId");
		}
		int num = 0;
		if (ShouldExcludeWnsFromSubscribedCalculation)
		{
			num |= 1;
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteSubscription(siteId, alertId, userId, num);
		if (!sPContentDatabase.SupportsSubscriptionModificationFlags && sPSqlCommand.Parameters.Contains("@SubscriptionModificationFlags"))
		{
			sPSqlCommand.Parameters.RemoveAt("@SubscriptionModificationFlags");
		}
		sPContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			ULS.SendTraceTag(4478688u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "DeleteSubscription failed to delete notification. Return: {0} Site: {1} Alert: {2} UserId: {3}", sPSqlCommand.ReturnValue, siteId, alertId, userId);
		}
	}

	public void SetChannelTimeout(Guid siteId, Guid webId, Guid alertId, string channelTimeout)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)25033))
		{
			return;
		}
		using SPSite sPSite = new SPSite(siteId);
		using SPWeb sPWeb = sPSite.OpenWeb(webId);
		SPAlertCollection sPAlertCollection = null;
		SPAlert sPAlert = null;
		using (new SPMonitoredScope(false, 0u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "GetAlertForChannelTimoutUpdate", true, true, true, null))
		{
			sPAlertCollection = ((!SPFarm.CheckFlag((ServerDebugFlags)25032)) ? new SPAlertCollection(sPSite, sPWeb, alertId) : sPWeb.Alerts);
			try
			{
				sPAlert = sPAlertCollection[alertId];
			}
			catch (SPException)
			{
				ULS.SendTraceTag(7968393u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "SetChannelTimeout - alert could not be found - Site: {0} Alert: {1}", siteId, alertId);
				return;
			}
		}
		if (sPAlert != null)
		{
			sPAlert.Properties["wnsthrottleexpires"] = channelTimeout;
			sPAlert.Update();
		}
	}
}
