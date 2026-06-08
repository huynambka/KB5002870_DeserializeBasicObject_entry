using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001394 RID: 5012
	internal static class SPEventUtility
	{
		// Token: 0x0600C8ED RID: 51437 RVA: 0x00506690 File Offset: 0x00504890
		internal static void RunItemEventReceiverInProc(SPItemEventReceiver receiver, SPItemEventProperties properties)
		{
			properties.Status = SPEventReceiverStatus.Continue;
			SPEventReceiverType eventType = properties.EventType;
			switch (eventType)
			{
			case SPEventReceiverType.ItemAdding:
				receiver.ItemAdding(properties);
				return;
			case SPEventReceiverType.ItemUpdating:
				receiver.ItemUpdating(properties);
				return;
			case SPEventReceiverType.ItemDeleting:
				receiver.ItemDeleting(properties);
				return;
			case SPEventReceiverType.ItemCheckingIn:
				receiver.ItemCheckingIn(properties);
				return;
			case SPEventReceiverType.ItemCheckingOut:
				receiver.ItemCheckingOut(properties);
				return;
			case SPEventReceiverType.ItemUncheckingOut:
				receiver.ItemUncheckingOut(properties);
				return;
			case SPEventReceiverType.ItemAttachmentAdding:
				receiver.ItemAttachmentAdding(properties);
				return;
			case SPEventReceiverType.ItemAttachmentDeleting:
				receiver.ItemAttachmentDeleting(properties);
				return;
			case SPEventReceiverType.ItemFileMoving:
				receiver.ItemFileMoving(properties);
				return;
			case (SPEventReceiverType)10:
				break;
			case SPEventReceiverType.ItemVersionDeleting:
				receiver.ItemVersionDeleting(properties);
				return;
			default:
				switch (eventType)
				{
				case SPEventReceiverType.ItemAdded:
					receiver.ItemAdded(properties);
					return;
				case SPEventReceiverType.ItemUpdated:
					receiver.ItemUpdated(properties);
					return;
				case SPEventReceiverType.ItemDeleted:
					receiver.ItemDeleted(properties);
					return;
				case SPEventReceiverType.ItemCheckedIn:
					receiver.ItemCheckedIn(properties);
					return;
				case SPEventReceiverType.ItemCheckedOut:
					receiver.ItemCheckedOut(properties);
					return;
				case SPEventReceiverType.ItemUncheckedOut:
					receiver.ItemUncheckedOut(properties);
					return;
				case SPEventReceiverType.ItemAttachmentAdded:
					receiver.ItemAttachmentAdded(properties);
					return;
				case SPEventReceiverType.ItemAttachmentDeleted:
					receiver.ItemAttachmentDeleted(properties);
					return;
				case SPEventReceiverType.ItemFileMoved:
					receiver.ItemFileMoved(properties);
					return;
				case SPEventReceiverType.ItemFileConverted:
					receiver.ItemFileConverted(properties);
					return;
				case SPEventReceiverType.ItemVersionDeleted:
					receiver.ItemVersionDeleted(properties);
					return;
				default:
					if (eventType != SPEventReceiverType.ContextEvent)
					{
						return;
					}
					receiver.ContextEvent(properties);
					break;
				}
				break;
			}
		}

		// Token: 0x0600C8EE RID: 51438 RVA: 0x005067D4 File Offset: 0x005049D4
		internal static void RunListEventReceiverInProc(SPListEventReceiver receiver, SPListEventProperties properties)
		{
			properties.Status = SPEventReceiverStatus.Continue;
			SPEventReceiverType eventType = properties.EventType;
			switch (eventType)
			{
			case SPEventReceiverType.FieldAdding:
				receiver.FieldAdding(properties);
				return;
			case SPEventReceiverType.FieldUpdating:
				receiver.FieldUpdating(properties);
				return;
			case SPEventReceiverType.FieldDeleting:
				receiver.FieldDeleting(properties);
				return;
			case SPEventReceiverType.ListAdding:
				receiver.ListAdding(properties);
				return;
			case SPEventReceiverType.ListDeleting:
				receiver.ListDeleting(properties);
				return;
			default:
				switch (eventType)
				{
				case SPEventReceiverType.FieldAdded:
					receiver.FieldAdded(properties);
					return;
				case SPEventReceiverType.FieldUpdated:
					receiver.FieldUpdated(properties);
					return;
				case SPEventReceiverType.FieldDeleted:
					receiver.FieldDeleted(properties);
					return;
				case SPEventReceiverType.ListAdded:
					receiver.ListAdded(properties);
					return;
				case SPEventReceiverType.ListDeleted:
					receiver.ListDeleted(properties);
					return;
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x0600C8EF RID: 51439 RVA: 0x0050687C File Offset: 0x00504A7C
		internal static void RunWebEventReceiverInProc(SPWebEventReceiver receiver, SPWebEventProperties properties)
		{
			properties.Status = SPEventReceiverStatus.Continue;
			SPEventReceiverType eventType = properties.EventType;
			switch (eventType)
			{
			case SPEventReceiverType.SiteDeleting:
				receiver.SiteDeleting(properties);
				return;
			case SPEventReceiverType.WebDeleting:
				receiver.WebDeleting(properties);
				return;
			case SPEventReceiverType.WebMoving:
				receiver.WebMoving(properties);
				return;
			case SPEventReceiverType.WebAdding:
				receiver.WebAdding(properties);
				return;
			case (SPEventReceiverType)205:
				break;
			case SPEventReceiverType.SiteMovingFromGeoLocation:
				receiver.SiteMovingFromGeoLocation(properties);
				return;
			default:
				switch (eventType)
				{
				case SPEventReceiverType.SiteDeleted:
					receiver.SiteDeleted(properties);
					return;
				case SPEventReceiverType.WebDeleted:
					receiver.WebDeleted(properties);
					return;
				case SPEventReceiverType.WebMoved:
					receiver.WebMoved(properties);
					return;
				case SPEventReceiverType.WebProvisioned:
					receiver.WebProvisioned(properties);
					break;
				case SPEventReceiverType.WebRestored:
					receiver.WebRestored(properties);
					return;
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x0600C8F0 RID: 51440 RVA: 0x0050692C File Offset: 0x00504B2C
		internal static void RunSecurityEventReceiverInProc(SPSecurityEventReceiver receiver, SPSecurityEventProperties properties)
		{
			properties.Status = SPEventReceiverStatus.Continue;
			SPEventReceiverType eventType = properties.EventType;
			switch (eventType)
			{
			case SPEventReceiverType.GroupAdding:
				receiver.GroupAdding(properties);
				return;
			case SPEventReceiverType.GroupUpdating:
				receiver.GroupUpdating(properties);
				return;
			case SPEventReceiverType.GroupDeleting:
				receiver.GroupDeleting(properties);
				return;
			case SPEventReceiverType.GroupUserAdding:
				receiver.GroupUserAdding(properties);
				return;
			case SPEventReceiverType.GroupUserDeleting:
				receiver.GroupUserDeleting(properties);
				return;
			case SPEventReceiverType.RoleDefinitionAdding:
				receiver.RoleDefinitionAdding(properties);
				return;
			case SPEventReceiverType.RoleDefinitionUpdating:
				receiver.RoleDefinitionUpdating(properties);
				return;
			case SPEventReceiverType.RoleDefinitionDeleting:
				receiver.RoleDefinitionDeleting(properties);
				return;
			case SPEventReceiverType.RoleAssignmentAdding:
				receiver.RoleAssignmentAdding(properties);
				return;
			case SPEventReceiverType.RoleAssignmentDeleting:
				receiver.RoleAssignmentDeleting(properties);
				return;
			case SPEventReceiverType.InheritanceBreaking:
				receiver.InheritanceBreaking(properties);
				return;
			case SPEventReceiverType.InheritanceResetting:
				receiver.InheritanceResetting(properties);
				return;
			default:
				switch (eventType)
				{
				case SPEventReceiverType.GroupAdded:
					receiver.GroupAdded(properties);
					return;
				case SPEventReceiverType.GroupUpdated:
					receiver.GroupUpdated(properties);
					return;
				case SPEventReceiverType.GroupDeleted:
					receiver.GroupDeleted(properties);
					return;
				case SPEventReceiverType.GroupUserAdded:
					receiver.GroupUserAdded(properties);
					return;
				case SPEventReceiverType.GroupUserDeleted:
					receiver.GroupUserDeleted(properties);
					return;
				case SPEventReceiverType.RoleDefinitionAdded:
					receiver.RoleDefinitionAdded(properties);
					return;
				case SPEventReceiverType.RoleDefinitionUpdated:
					receiver.RoleDefinitionUpdated(properties);
					return;
				case SPEventReceiverType.RoleDefinitionDeleted:
					receiver.RoleDefinitionDeleted(properties);
					return;
				case SPEventReceiverType.RoleAssignmentAdded:
					receiver.RoleAssignmentAdded(properties);
					return;
				case SPEventReceiverType.RoleAssignmentDeleted:
					receiver.RoleAssignmentDeleted(properties);
					return;
				case SPEventReceiverType.InheritanceBroken:
					receiver.InheritanceBroken(properties);
					return;
				case SPEventReceiverType.InheritanceReset:
					receiver.InheritanceReset(properties);
					return;
				default:
					return;
				}
				break;
			}
		}
	}
}
