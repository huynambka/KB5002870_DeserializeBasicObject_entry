using System.Collections;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA;

public class ManagedModeListItemEventHandler : SPItemEventReceiver
{
	private static readonly string[] PropertiesAllowedToChange = new string[7]
	{
		SPTimelineWebPart.PropertyNameForSelectedView,
		"RelatedItems",
		"vti_listtitle",
		"vti_HasUpdatedTitle",
		"vti_dirlateststamp",
		"vti_indexedpropertykeys",
		"OVERRIDE_EDITLINK"
	};

	public override void ItemAdding(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemAdding(properties);
		PreventEdits(properties);
	}

	public override void ItemCheckingIn(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemCheckingIn(properties);
		PreventEdits(properties);
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemDeleting(properties);
		PreventEdits(properties);
	}

	public override void ItemUncheckingOut(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemUncheckingOut(properties);
		PreventEdits(properties);
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemUpdating(properties);
		PreventEdits(properties);
	}

	public override void ItemVersionDeleting(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemVersionDeleting(properties);
		PreventEdits(properties);
	}

	private static void PreventEdits(SPItemEventProperties properties)
	{
		if (!QueueConstants.CurrentlyRunningInQueue && !IsAllowedToChange(properties))
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = PJUtility.GetLocalizedString("PROJECT_SITE_MANAGED_MODE_TASK_LIST_READONLY_ERROR");
		}
	}

	private static bool IsAllowedToChange(SPItemEventProperties properties)
	{
		foreach (DictionaryEntry afterProperty in properties.AfterProperties)
		{
			if (!properties.AfterProperties[afterProperty.Key.ToString()].Equals(properties.BeforeProperties[afterProperty.Key.ToString()]) && !PropertiesAllowedToChange.Contains(afterProperty.Key))
			{
				ULS.SendTraceTag(2487442u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "The property '{0}' is not allowed to be changed by user.", afterProperty.Key);
				return false;
			}
		}
		return true;
	}
}
