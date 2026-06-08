using System;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class LabelHandler : SPItemEventReceiver
{
	public override void ItemAdded(SPItemEventProperties properties)
	{
		ValidateItem(properties);
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		ValidateItem(properties);
	}

	public override void ItemCheckedIn(SPItemEventProperties properties)
	{
		ValidateItem(properties);
	}

	public override void ItemUncheckedOut(SPItemEventProperties properties)
	{
		ValidateItem(properties);
	}

	private static void ValidateItem(SPItemEventProperties properties)
	{
		try
		{
			MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("LabelHandler.ValidateItem", 1000u, 10, 1);
			EventReceiverUtility.RunAndHandleVersionConflictsEx(monitoredScopeWrapper, disableEventFiring: true, properties, delegate(SPListItem item)
			{
				Policy policy = Policy.GetPolicy(item.ContentType);
				if (policy != null)
				{
					PolicyItem policyItem = policy.Items[PolicyLabel.PolicyId];
					if (policyItem != null)
					{
						PolicyLabel.ValidateItemInternal(policyItem, item);
					}
				}
			});
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcLblPolicyLabelUpdateFailed_s.Send(ex.ToString());
		}
	}
}
