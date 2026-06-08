using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AuditHandler : SPItemEventReceiver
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
			MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("AuditHandler.ValidateItem", 1000u, 5, 0);
			EventReceiverUtility.RunAndHandleVersionConflictsEx(monitoredScopeWrapper, disableEventFiring: true, properties, delegate(SPListItem item)
			{
				if (item != null)
				{
					Policy policy = Policy.GetPolicy(item.ContentType);
					if (policy != null)
					{
						PolicyItem policyItem = policy.Items[PolicyAudit.PolicyId];
						if (policyItem != null)
						{
							PolicyAudit.SetAuditMaskOnListItem(policyItem, item);
						}
					}
				}
			});
		}
		catch
		{
		}
	}
}
