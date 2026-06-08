namespace Microsoft.SharePoint.TrackedItem;

internal enum TrackedItemStorageProvisionStatus
{
	Ready,
	Provisioning,
	TemporarilyFailed,
	PermanentlyFailed,
	Disabled
}
