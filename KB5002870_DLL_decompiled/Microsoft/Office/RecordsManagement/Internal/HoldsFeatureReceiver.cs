using System;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class HoldsFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		if (properties != null && properties.Feature != null && properties.Feature.Parent != null)
		{
			ULS.SendTraceTag(880441448u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Hold Feature activation event handled.");
			SPWeb web = (SPWeb)properties.Feature.Parent;
			Hold.ProvisionWeb(web);
			return;
		}
		throw new ArgumentException("properties");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
