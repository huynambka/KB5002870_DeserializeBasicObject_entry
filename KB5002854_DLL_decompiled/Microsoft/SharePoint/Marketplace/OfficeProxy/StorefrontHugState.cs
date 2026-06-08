namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal enum StorefrontHugState
{
	None = -1,
	Success,
	Wait,
	Retry,
	Failed,
	ShowConfirm
}
