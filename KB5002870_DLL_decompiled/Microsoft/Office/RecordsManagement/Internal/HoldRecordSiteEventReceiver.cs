using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class HoldRecordSiteEventReceiver : SPItemEventReceiver
{
	internal const string ReceiverName = "ECM_HoldRecordPropertyPurgeEventReceiver";

	internal const string ReceiverClassName = "Microsoft.Office.RecordsManagement.Internal.HoldEventReceiver";

	public override void ItemAdding(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemAdding(properties);
		if (!HoldEventReceiver.IsInContentDeploymentContext())
		{
			PurgeHoldRecordProperties(properties);
		}
	}

	private static void PurgeHoldRecordProperties(SPItemEventProperties properties)
	{
		object obj = null;
		foreach (string holdRecordProperty in Hold.HoldRecordProperties)
		{
			obj = properties.AfterProperties[holdRecordProperty];
			if (obj != null)
			{
				properties.AfterProperties[holdRecordProperty] = string.Empty;
				ULS.SendTraceTag(1698195066u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Purged the hold / record property : {0}", holdRecordProperty);
			}
		}
	}
}
