namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal static class SPStorefrontAppInstanceStatus
{
	internal const int InvalidStatus = 0;

	internal const int Installing = 1;

	internal const int Canceling = 7;

	internal const int Uninstalling = 4;

	internal const int Installed = 5;

	internal const int Upgrading = 8;

	internal const int Initialized = 9;

	internal const int UpgradeCanceling = 10;

	internal const int SecretRolling = 13;
}
