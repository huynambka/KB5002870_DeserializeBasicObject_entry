using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class HoldListEventReceiver : SPItemEventReceiver
{
	public override void ItemDeleting(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentException();
		}
		SPWeb web = properties.Web;
		if (web != null)
		{
			SPListItem hold = Hold.GetHold(web, properties.ListItemId);
			if ((string)((SPItem)hold)[Hold.HoldsListColumn_HoldStatusInternal] != Utility.GetWebLangResourceString(web, PolicyResourceManager.Ids.HoldReadyForDelete))
			{
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.DeleteHoldError);
				return;
			}
			Utility.WriteAuditEvent(hold.Audit, PolicyResourceManager.Ids.AuditEvent_HoldDeleted, PolicyResourceManager.Ids.AuditSource_Hold, string.Format(CultureInfo.InvariantCulture, "<data HoldId='{0}'><HoldName>{1}</HoldName><UserComments>{2}</UserComments></data>", new object[3]
			{
				((SPItem)hold).ID,
				hold.Title,
				""
			}));
		}
	}

	public override void ItemAdded(SPItemEventProperties properties)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		if (properties == null)
		{
			throw new ArgumentException();
		}
		SPWeb web = properties.Web;
		if (web != null)
		{
			SPListItem hold = Hold.GetHold(web, properties.ListItemId);
			SPFieldUserValue val = new SPFieldUserValue(web, (string)((SPItem)hold)[Hold.HoldsListColumn_ManagedBy]);
			Utility.WriteAuditEvent(hold.Audit, PolicyResourceManager.Ids.AuditEvent_HoldAdded, PolicyResourceManager.Ids.AuditSource_Hold, string.Format(CultureInfo.InvariantCulture, "<data HoldId='{0}'><HoldName>{1}</HoldName><Description>{2}</Description><ManagedBy>{3}</ManagedBy></data>", ((SPItem)hold).ID, hold.Title, ((SPItem)hold)[Hold.HoldsListColumn_Description], (val.User == null) ? null : ((SPPrincipal)val.User).LoginName));
		}
	}
}
