using System;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Discovery;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class CaseCloseEventReceiver : SPItemEventReceiver
{
	public override void ItemUpdated(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemUpdated(properties);
		if (properties == null || properties.ListItem == null || !ProjectPolicyItemListUtility.GetProjectIsClosedProperty(properties.ListItem))
		{
			return;
		}
		Guid projectWebGuidProperty = ProjectPolicyItemListUtility.GetProjectWebGuidProperty(properties.ListItem);
		Case obj = new Case(properties.Site.OpenWeb(projectWebGuidProperty));
		foreach (SourceGroup sourceGroup in obj.SourceGroups)
		{
			if (sourceGroup.Preserve)
			{
				sourceGroup.Preserve = false;
				sourceGroup.Update();
			}
		}
	}
}
