using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Design;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class FileWithStatus
{
	private List<FileMessage> messages = new List<FileMessage>();

	protected bool editableListItemNeedsUpdate;

	private bool editableListItemIsStale;

	internal SPWeb Web { get; private set; }

	internal SPListItem EditableListItem { get; private set; }

	internal SPFile EditableSharePointFile
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return EditableListItem.File;
		}
	}

	internal virtual string EditablePathFromEditableListItem => CommonUtilities.ConcatUrls(Web.Url, EditableListItem.Url);

	public virtual string ServerRelativeEditablePath => CommonUtilities.ConcatUrls(Web.ServerRelativeUrl, EditableListItem.Url);

	internal bool EditableListItemIsStale
	{
		get
		{
			return editableListItemIsStale;
		}
		set
		{
			editableListItemIsStale = value;
		}
	}

	internal FileWithStatus(SPWeb web, SPListItem editableListItem)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		CommonUtilities.ConfirmNotNull(editableListItem, "editableListItem");
		Web = web;
		EditableListItem = editableListItem;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual List<FileMessage> Messages()
	{
		return messages;
	}

	internal virtual void AddMessage(FileMessage messageToAdd)
	{
		messages.Add(messageToAdd);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void OnItemAdding(SPItemEventProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void OnItemAdded(SPItemEventProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void OnItemUpdated(SPItemEventProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void OnItemFileMoving(SPItemEventProperties properties)
	{
		CheckIfItemIsLocked(properties);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void OnItemUncheckingOut(SPItemEventProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void OnItemUpdate(SPItemEventProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void OnItemCheckedIn(SPItemEventProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void OnItemCheckingOut(SPItemEventProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void OnItemDeleting(SPItemEventProperties properties)
	{
		CheckIfItemIsLocked(properties);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void OnItemUpdating(SPItemEventProperties properties)
	{
		if (!DesignUtilities.IsRemovingLockProperty(properties))
		{
			CheckIfItemIsLocked(properties);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal void CheckIfItemIsLocked(SPItemEventProperties properties)
	{
		if (properties.CurrentUserId != ((SPMember)properties.Site.SystemAccount).ID && !properties.Site.Upgrading && DesignUtilities.IsDesignLockerEnabled && DesignUtilities.IsFileLocked(properties.ListItem))
		{
			OnEditLockedItem(properties);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void OnEditLockedItem(SPItemEventProperties properties)
	{
		((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
		((SPEventPropertiesBase)properties).ErrorMessage = Resources.GetString("ErrorSampleFileLocked");
	}

	internal void RunOnlyIfFirstEvent(Action action)
	{
		string eventKey = DesignUtilities.GetEventKey(EditableListItem.Url);
		DesignUtilities.RunOnlyIfFirstEvent(eventKey, action);
	}

	internal void UpdateEditableListItemIfNeeded()
	{
		if (editableListItemNeedsUpdate)
		{
			EditableListItem.SystemUpdate();
			editableListItemNeedsUpdate = false;
		}
	}

	internal void RefetchEditableListItemIfStale()
	{
		EditableListItem = DesignUtilities.RefetchItemIfStale(ref editableListItemIsStale, EditableListItem, EditableSharePointFile);
	}

	internal void UpdateEditableListItemField(Guid fieldId, object newValue)
	{
		object currentValue = EditableListItem[fieldId];
		if (!DesignUtilities.IsSameValue(currentValue, newValue))
		{
			RefetchEditableListItemIfStale();
			EditableListItem[fieldId] = newValue;
			editableListItemNeedsUpdate = true;
		}
	}

	internal void UpdateEditableListItemProp(string propName, object newValue)
	{
		if (!string.IsNullOrEmpty(propName))
		{
			object currentValue = EditableListItem.Properties[propName];
			if (!DesignUtilities.IsSameValue(currentValue, newValue))
			{
				RefetchEditableListItemIfStale();
				EditableListItem.Properties[propName] = newValue;
				editableListItemNeedsUpdate = true;
			}
		}
	}
}
