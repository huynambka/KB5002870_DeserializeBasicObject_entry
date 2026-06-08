namespace Microsoft.SharePoint;

internal static class SPEventUtility
{
	internal static void RunItemEventReceiverInProc(SPItemEventReceiver receiver, SPItemEventProperties properties)
	{
		properties.Status = SPEventReceiverStatus.Continue;
		switch (properties.EventType)
		{
		case SPEventReceiverType.ItemAdding:
			receiver.ItemAdding(properties);
			break;
		case SPEventReceiverType.ItemUpdating:
			receiver.ItemUpdating(properties);
			break;
		case SPEventReceiverType.ItemDeleting:
			receiver.ItemDeleting(properties);
			break;
		case SPEventReceiverType.ItemCheckingIn:
			receiver.ItemCheckingIn(properties);
			break;
		case SPEventReceiverType.ItemCheckingOut:
			receiver.ItemCheckingOut(properties);
			break;
		case SPEventReceiverType.ItemUncheckingOut:
			receiver.ItemUncheckingOut(properties);
			break;
		case SPEventReceiverType.ItemAttachmentAdding:
			receiver.ItemAttachmentAdding(properties);
			break;
		case SPEventReceiverType.ItemAttachmentDeleting:
			receiver.ItemAttachmentDeleting(properties);
			break;
		case SPEventReceiverType.ItemFileMoving:
			receiver.ItemFileMoving(properties);
			break;
		case SPEventReceiverType.ItemVersionDeleting:
			receiver.ItemVersionDeleting(properties);
			break;
		case SPEventReceiverType.ItemAdded:
			receiver.ItemAdded(properties);
			break;
		case SPEventReceiverType.ItemUpdated:
			receiver.ItemUpdated(properties);
			break;
		case SPEventReceiverType.ItemDeleted:
			receiver.ItemDeleted(properties);
			break;
		case SPEventReceiverType.ItemCheckedIn:
			receiver.ItemCheckedIn(properties);
			break;
		case SPEventReceiverType.ItemCheckedOut:
			receiver.ItemCheckedOut(properties);
			break;
		case SPEventReceiverType.ItemUncheckedOut:
			receiver.ItemUncheckedOut(properties);
			break;
		case SPEventReceiverType.ItemAttachmentAdded:
			receiver.ItemAttachmentAdded(properties);
			break;
		case SPEventReceiverType.ItemAttachmentDeleted:
			receiver.ItemAttachmentDeleted(properties);
			break;
		case SPEventReceiverType.ItemFileMoved:
			receiver.ItemFileMoved(properties);
			break;
		case SPEventReceiverType.ItemFileConverted:
			receiver.ItemFileConverted(properties);
			break;
		case SPEventReceiverType.ItemVersionDeleted:
			receiver.ItemVersionDeleted(properties);
			break;
		case SPEventReceiverType.ContextEvent:
			receiver.ContextEvent(properties);
			break;
		}
	}

	internal static void RunListEventReceiverInProc(SPListEventReceiver receiver, SPListEventProperties properties)
	{
		properties.Status = SPEventReceiverStatus.Continue;
		switch (properties.EventType)
		{
		case SPEventReceiverType.FieldAdding:
			receiver.FieldAdding(properties);
			break;
		case SPEventReceiverType.FieldUpdating:
			receiver.FieldUpdating(properties);
			break;
		case SPEventReceiverType.FieldDeleting:
			receiver.FieldDeleting(properties);
			break;
		case SPEventReceiverType.ListAdding:
			receiver.ListAdding(properties);
			break;
		case SPEventReceiverType.ListDeleting:
			receiver.ListDeleting(properties);
			break;
		case SPEventReceiverType.FieldAdded:
			receiver.FieldAdded(properties);
			break;
		case SPEventReceiverType.FieldUpdated:
			receiver.FieldUpdated(properties);
			break;
		case SPEventReceiverType.FieldDeleted:
			receiver.FieldDeleted(properties);
			break;
		case SPEventReceiverType.ListAdded:
			receiver.ListAdded(properties);
			break;
		case SPEventReceiverType.ListDeleted:
			receiver.ListDeleted(properties);
			break;
		}
	}

	internal static void RunWebEventReceiverInProc(SPWebEventReceiver receiver, SPWebEventProperties properties)
	{
		properties.Status = SPEventReceiverStatus.Continue;
		switch (properties.EventType)
		{
		case SPEventReceiverType.SiteDeleting:
			receiver.SiteDeleting(properties);
			break;
		case SPEventReceiverType.WebDeleting:
			receiver.WebDeleting(properties);
			break;
		case SPEventReceiverType.SiteMovingFromGeoLocation:
			receiver.SiteMovingFromGeoLocation(properties);
			break;
		case SPEventReceiverType.WebMoving:
			receiver.WebMoving(properties);
			break;
		case SPEventReceiverType.WebAdding:
			receiver.WebAdding(properties);
			break;
		case SPEventReceiverType.SiteDeleted:
			receiver.SiteDeleted(properties);
			break;
		case SPEventReceiverType.WebDeleted:
			receiver.WebDeleted(properties);
			break;
		case SPEventReceiverType.WebRestored:
			receiver.WebRestored(properties);
			break;
		case SPEventReceiverType.WebMoved:
			receiver.WebMoved(properties);
			break;
		case SPEventReceiverType.WebProvisioned:
			receiver.WebProvisioned(properties);
			break;
		}
	}

	internal static void RunSecurityEventReceiverInProc(SPSecurityEventReceiver receiver, SPSecurityEventProperties properties)
	{
		properties.Status = SPEventReceiverStatus.Continue;
		switch (properties.EventType)
		{
		case SPEventReceiverType.GroupAdding:
			receiver.GroupAdding(properties);
			break;
		case SPEventReceiverType.GroupUpdating:
			receiver.GroupUpdating(properties);
			break;
		case SPEventReceiverType.GroupDeleting:
			receiver.GroupDeleting(properties);
			break;
		case SPEventReceiverType.GroupUserAdding:
			receiver.GroupUserAdding(properties);
			break;
		case SPEventReceiverType.GroupUserDeleting:
			receiver.GroupUserDeleting(properties);
			break;
		case SPEventReceiverType.RoleDefinitionAdding:
			receiver.RoleDefinitionAdding(properties);
			break;
		case SPEventReceiverType.RoleDefinitionUpdating:
			receiver.RoleDefinitionUpdating(properties);
			break;
		case SPEventReceiverType.RoleDefinitionDeleting:
			receiver.RoleDefinitionDeleting(properties);
			break;
		case SPEventReceiverType.RoleAssignmentAdding:
			receiver.RoleAssignmentAdding(properties);
			break;
		case SPEventReceiverType.RoleAssignmentDeleting:
			receiver.RoleAssignmentDeleting(properties);
			break;
		case SPEventReceiverType.InheritanceBreaking:
			receiver.InheritanceBreaking(properties);
			break;
		case SPEventReceiverType.InheritanceResetting:
			receiver.InheritanceResetting(properties);
			break;
		case SPEventReceiverType.GroupAdded:
			receiver.GroupAdded(properties);
			break;
		case SPEventReceiverType.GroupUpdated:
			receiver.GroupUpdated(properties);
			break;
		case SPEventReceiverType.GroupDeleted:
			receiver.GroupDeleted(properties);
			break;
		case SPEventReceiverType.GroupUserAdded:
			receiver.GroupUserAdded(properties);
			break;
		case SPEventReceiverType.GroupUserDeleted:
			receiver.GroupUserDeleted(properties);
			break;
		case SPEventReceiverType.RoleDefinitionAdded:
			receiver.RoleDefinitionAdded(properties);
			break;
		case SPEventReceiverType.RoleDefinitionUpdated:
			receiver.RoleDefinitionUpdated(properties);
			break;
		case SPEventReceiverType.RoleDefinitionDeleted:
			receiver.RoleDefinitionDeleted(properties);
			break;
		case SPEventReceiverType.RoleAssignmentAdded:
			receiver.RoleAssignmentAdded(properties);
			break;
		case SPEventReceiverType.RoleAssignmentDeleted:
			receiver.RoleAssignmentDeleted(properties);
			break;
		case SPEventReceiverType.InheritanceBroken:
			receiver.InheritanceBroken(properties);
			break;
		case SPEventReceiverType.InheritanceReset:
			receiver.InheritanceReset(properties);
			break;
		}
	}
}
