using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class SearchFarmFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824884u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Installed SearchFarm feature.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824885u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Uninstalled SearchFarm feature.");
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824886u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activating SearchFarm feature.");
		AddSearchAlertTemplate();
		ULS.SendTraceTag(1684824887u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Done activating SearchFarm feature.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824888u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Done deactivating SearchFarm feature.");
	}

	private static void AddSearchAlertTemplate()
	{
		try
		{
			SearchAlertHandler.InsertAlertTemplate();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684824889u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Failed to Insert Search Alert Template with exception {0}.", ex.GetType());
		}
	}
}
