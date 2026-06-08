using System;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.Preservation;

internal class PreservationListEventReceiver : SPListEventReceiver
{
	internal const string ReceiverName = "PreservationListEventReceiver";

	public override void ListDeleting(SPListEventProperties properties)
	{
		((SPListEventReceiver)this).ListDeleting(properties);
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("PreservationListEventReceiver");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			if (!Utility.IsInContentDeploymentContext() && !CheckSiteIsProvisionedKillSwitch.IsInWebProvisioning(properties.Web))
			{
				HoldSettings holdSettings = new HoldSettings(properties.Web.Site);
				if (holdSettings.IsOnHold(CommonUtilities.GetServerRelativeUrlFromFullUrl(properties.WebUrl), DateTime.MaxValue, DateTime.MaxValue))
				{
					if (properties.List.ItemCount > 0)
					{
						((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
						((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.DeleteListOnHoldError);
						ULS.SendTraceTag(1644611u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Deletion of list [{0}] was prevented because it is not empty.", properties.ListTitle);
					}
					else
					{
						ULS.SendTraceTag(1644612u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Deletion of list [{0}] was allowed because it is empty.", properties.ListTitle);
					}
				}
			}
		});
	}
}
