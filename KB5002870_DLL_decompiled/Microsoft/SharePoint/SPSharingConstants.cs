namespace Microsoft.SharePoint;

internal class SPSharingConstants
{
	internal const SPShareRights ExternalShareRights = SPShareRights.GuestView | SPShareRights.GuestEdit | SPShareRights.AnonymousView | SPShareRights.AnonymousEdit;

	internal const SPShareRights GuestShareRights = SPShareRights.GuestView | SPShareRights.GuestEdit;

	internal const string SharePointBannerPath = "/images/SharePointBanner.png";

	internal const string OneDriveBannerPath = "/images/OneDriveBanner.png";
}
