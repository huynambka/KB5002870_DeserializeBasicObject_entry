using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Discovery;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SourceEventReceiver : SPItemEventReceiver
{
	public override void ItemDeleting(SPItemEventProperties properties)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		((SPItemEventReceiver)this).ItemDeleting(properties);
		if (properties == null || properties.ListItem == null)
		{
			return;
		}
		try
		{
			Source source = new Source(properties.ListItem);
			if (source.BlockDelete)
			{
				ULS.SendTraceTag(631050u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Source deletion blocked due to preservation status {0}", source.PreservationStatus);
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = SPUtility.GetLocalizedString("$Resources:dlccore, EDiscoverySourceCannotBeDeleted;", (string)null, properties.ListItem.Web.Language);
			}
			else
			{
				source.ParentCase.CaseStatistics.DecrementSourceStatusCount(source.PreservationStatusTyped);
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(631051u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Source item deletion threw argument exception");
		}
	}
}
