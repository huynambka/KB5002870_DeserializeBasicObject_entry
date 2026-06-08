namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public enum LockFailureType
{
	Unspecified,
	ExistingExclusiveLock,
	OfflineCheckout,
	RequiresCheckout,
	ExistingCheckout,
	ExistingO14Lock
}
