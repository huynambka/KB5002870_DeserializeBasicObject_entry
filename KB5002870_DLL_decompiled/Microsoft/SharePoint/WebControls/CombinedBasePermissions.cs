using System;

namespace Microsoft.SharePoint.WebControls;

internal class CombinedBasePermissions
{
	private SPBasePermissions currentSitePermissions;

	private SPBasePermissions currentListPermissions;

	private SPBasePermissions currentListItemPermissions;

	internal SPBasePermissions ListItemPermissions => currentListItemPermissions;

	internal SPBasePermissions ListPermissions => currentListPermissions;

	internal SPBasePermissions SitePermissions => currentSitePermissions;

	internal CombinedBasePermissions()
	{
		SPContext current = SPContext.Current;
		if (current.Web != null)
		{
			currentSitePermissions = current.Web.EffectiveBasePermissions;
		}
		else
		{
			currentSitePermissions = SPBasePermissions.EmptyMask;
		}
		if (current.List != null)
		{
			if (!current.List.HasUniqueRoleAssignments)
			{
				currentListPermissions = currentSitePermissions;
			}
			else
			{
				currentListPermissions = current.List.EffectiveBasePermissionsForUI;
			}
		}
		else
		{
			currentListPermissions = SPBasePermissions.EmptyMask;
		}
		if (current.ListItem != null)
		{
			try
			{
				if (current.ListItem.ID > 0)
				{
					currentListItemPermissions = current.ListItem.EffectiveBasePermissionsForUI;
				}
				else if (current.ListItem.File != null)
				{
					currentListItemPermissions = current.ListItem.File.ParentFolder.Item.EffectiveBasePermissionsForUI;
				}
				else
				{
					currentListItemPermissions = currentListPermissions;
				}
				return;
			}
			catch (NullReferenceException)
			{
				currentListItemPermissions = currentListPermissions;
				return;
			}
		}
		currentListItemPermissions = SPBasePermissions.EmptyMask;
	}
}
