using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Monitoring;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class HealthReportsPushdownFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1714762082u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "HealthReportsPushdownFeatureReceiver: Installed.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1714762083u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "HealthReportsPushdownFeatureReceiver: Uninstalled.");
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1714762084u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "HealthReportsPushdownFeatureReceiver: Activated.");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(1705369u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ENTER HealthReportsPushdownFeatureReceiver.FeatureUpgrading()");
		if (!string.Equals(upgradeActionName, "RemoveHealthFeatures", StringComparison.Ordinal))
		{
			return;
		}
		SPFarm local = SPFarm.Local;
		if (!((SPPersistedObject)(object)local != (SPPersistedObject)null))
		{
			return;
		}
		SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(local);
		if ((SPPersistedObject)(object)instanceLocalToFarm != (SPPersistedObject)null)
		{
			SPSite val = ((SPWebApplication)instanceLocalToFarm).Sites["/"];
			if (val != null)
			{
				RemoveHealthFeatures(val, new Guid("E792E296-5D7F-47c7-9DFA-52EAE2104C3B"));
			}
		}
	}

	private void RemoveHealthFeatures(SPSite site, Guid featureId)
	{
		SPFeature val = site.Features[featureId];
		if (val != null)
		{
			ULS.SendTraceTag(1705370u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "RemoveHealthFeatures: Deleting OSearchHealthReports feature from site");
			try
			{
				site.Features.Remove(featureId, true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1705371u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "RemoveHealthFeatures: Error while attempting to remove osearchhealthreports feature. '{0}'", ex.ToString());
			}
		}
	}
}
