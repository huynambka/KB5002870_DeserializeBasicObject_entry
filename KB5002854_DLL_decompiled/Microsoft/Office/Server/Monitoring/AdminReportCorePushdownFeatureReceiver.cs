using System;
using System.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Monitoring;

internal class AdminReportCorePushdownFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1714762034u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCorePushdownFeatureReceiver: Installed.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1714762035u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCorePushdownFeatureReceiver: Uninstalled.");
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1714762036u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCorePushdownFeatureReceiver: Activated.");
		InitAdminReportCoreFeature();
	}

	private static void InitAdminReportCoreFeature()
	{
		ULS.SendTraceTag(1714762037u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCorePushdownFeatureReceiver: Initializing AdminReportCore feature.");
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
				ActivateFeature(val, new Guid("B8F36433-367D-49f3-AE11-F7D76B51D251"));
				ULS.SendTraceTag(1714762038u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCorePushdownFeatureReceiver: AdminReportCore activated.");
			}
			else
			{
				ULS.SendTraceTag(1714762039u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCorePushdownFeatureReceiver: can't find central admin site.");
			}
		}
	}

	private static void ActivateFeature(SPSite site, Guid featureId)
	{
		try
		{
			if (site.Features[featureId] == null)
			{
				site.Features.Add(featureId);
			}
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendExceptionTag(1714762040u, ULSCat.msoulscat_OSRV_General, ex, "Failed to register AdminReportCore feature.");
		}
		catch (ArgumentException ex2)
		{
			ULS.SendExceptionTag(1714762041u, ULSCat.msoulscat_OSRV_General, ex2, "Failed to register AdminReportCore feature.");
		}
		catch (DuplicateNameException ex3)
		{
			ULS.SendExceptionTag(1714762081u, ULSCat.msoulscat_OSRV_General, ex3, "Failed to register AdminReportCore feature.");
		}
	}
}
