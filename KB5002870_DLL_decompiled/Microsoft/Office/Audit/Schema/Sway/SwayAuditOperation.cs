namespace Microsoft.Office.Audit.Schema.Sway;

public enum SwayAuditOperation
{
	SwayLogin,
	SwayCreate,
	SwayDelete,
	SwayView,
	SwayEdit,
	SwayDuplicate,
	SwayChangeOwner,
	SwayShare,
	SwayChangeShareLevel,
	SwayRevokeShare,
	SwayEnableDuplication,
	SwayDisableDuplication,
	SwayServiceOn,
	SwayServiceOff,
	SwayExternalSharingOn,
	SwayExternalSharingOff
}
