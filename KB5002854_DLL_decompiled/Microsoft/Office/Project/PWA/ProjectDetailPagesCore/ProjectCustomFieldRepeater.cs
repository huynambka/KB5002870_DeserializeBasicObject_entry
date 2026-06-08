using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class ProjectCustomFieldRepeater
{
	private Repeater cfRepeater;

	private Dictionary<Guid, string> repeatedCustomFieldClientIds = new Dictionary<Guid, string>();

	internal static ProjectCustomFieldRepeater GetInstance(Repeater repeaterControl)
	{
		return new ProjectCustomFieldRepeater(repeaterControl);
	}

	protected ProjectCustomFieldRepeater(Repeater repeaterControl)
	{
		cfRepeater = repeaterControl;
		if (cfRepeater != null)
		{
			cfRepeater.ItemDataBound += RepeaterItemBoundHandler;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void RepeaterItemBoundHandler(object source, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
		{
			return;
		}
		Guid guid = (Guid)e.Item.DataItem;
		repeatedCustomFieldClientIds.Add(guid, e.Item.ClientID);
		List<Control> allControlsWithIdsInHierarchy = PJUtility.GetAllControlsWithIdsInHierarchy(e.Item.Controls);
		foreach (Control item in allControlsWithIdsInHierarchy)
		{
			if (ProjectCustomFieldControl.IsProjectFieldPartControl(item))
			{
				item.ID = ProjectCustomFieldControl.BuildFullId(item, guid);
			}
		}
	}

	public void SetCustomFields(List<Guid> customFieldList)
	{
		if (cfRepeater != null)
		{
			cfRepeater.DataSource = customFieldList.ToArray();
		}
	}

	public string ClientIdForCustomField(Guid customFieldUid, string defaultClientId)
	{
		if (repeatedCustomFieldClientIds.TryGetValue(customFieldUid, out var value))
		{
			return value;
		}
		return defaultClientId;
	}
}
