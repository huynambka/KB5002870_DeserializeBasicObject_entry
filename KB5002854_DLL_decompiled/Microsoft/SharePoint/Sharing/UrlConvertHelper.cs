using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing.UrlUtility;

namespace Microsoft.SharePoint.Sharing;

internal static class UrlConvertHelper
{
	public enum UrlFormat
	{
		SharingLink,
		ShortDomainLink,
		ShortFriendlyLink
	}

	private static Guid RemoveShortDomainURLCodeKillswitch = new Guid("7CC50C10-A3BB-4350-AF89-6332BC5FC345");

	internal static Uri ConvertSharingLinkUrlFormat(Uri sharingLinkUrl, SPListItem listItem)
	{
		if (!IsLinksOpenRightEnabled())
		{
			return sharingLinkUrl;
		}
		if (sharingLinkUrl == null)
		{
			ULS.SendTraceTag(23445577u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ConvertSharingLinkToDefaultFormat : sharingLinkUrl is null");
			return sharingLinkUrl;
		}
		if (listItem == null)
		{
			ULS.SendTraceTag(23445578u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ConvertSharingLinkToDefaultFormat : listItem is null");
			return sharingLinkUrl;
		}
		return ConvertUrlFromSharingLink(sharingLinkUrl, listItem, UrlFormat.ShortFriendlyLink);
	}

	internal static Uri ConvertToSharingLinkUrlIfNecessary(Uri url)
	{
		if (url == null)
		{
			throw new ArgumentNullException("url");
		}
		if (IsShortFriendlyURL(url))
		{
			return ConvertUrlToSharingLink(url, UrlFormat.ShortFriendlyLink);
		}
		if (SPKillSwitch.IsActivated(RemoveShortDomainURLCodeKillswitch, "02/16/2018", "Remove old sharept.ms short URL which is only rolled out to eDog for a short time.") && IsShortDomainUrl(url))
		{
			return ConvertUrlToSharingLink(url, UrlFormat.ShortDomainLink);
		}
		return url;
	}

	private static bool IsShortDomainUrl(Uri shortDomainUrl)
	{
		ShortDomainLinkUrlResource shortDomainLinkUrlResource = new ShortDomainLinkUrlResource(shortDomainUrl);
		return shortDomainLinkUrlResource.IsValidUrl;
	}

	internal static bool IsLinksOpenRightEnabled()
	{
		if (!IsLinksOpenRightFlightEnabled())
		{
			return false;
		}
		if (SPContext.Current != null && SPContext.Current.SiteSubscription != null)
		{
			return SPContext.Current.SiteSubscription.SharingSettings.GenerateMobileFriendlyUrls;
		}
		return false;
	}

	private static bool IsLinksOpenRightFlightEnabled()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GenerateMobileFriendlyUrls))
		{
			return true;
		}
		return false;
	}

	private static Uri ConvertUrlToSharingLink(Uri url, UrlFormat urlFormat)
	{
		Uri result = url;
		try
		{
			switch (urlFormat)
			{
			case UrlFormat.ShortFriendlyLink:
			{
				ShortFriendlyUrlV1Resource shortFriendlyUrlV1Resource = new ShortFriendlyUrlV1Resource(url);
				result = shortFriendlyUrlV1Resource.ConvertToSharingLink();
				break;
			}
			case UrlFormat.ShortDomainLink:
			{
				ShortDomainLinkUrlResource shortDomainLinkUrlResource = new ShortDomainLinkUrlResource(url);
				result = shortDomainLinkUrlResource.ConvertToSharingLink();
				break;
			}
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(23445579u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlToSharingLink : Exception encountered: '{0}'.", ex.ToString());
		}
		catch (NotSupportedException ex2)
		{
			ULS.SendTraceTag(23445580u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlToSharingLink : Exception encountered: '{0}'.", ex2.ToString());
		}
		catch (InvalidOperationException ex3)
		{
			ULS.SendTraceTag(23445581u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlToSharingLink : Exception encountered: '{0}'.", ex3.ToString());
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(23725985u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlToSharingLink : Exception encountered: '{0}'.", ex4.ToString());
		}
		return result;
	}

	private static Uri ConvertUrlFromSharingLink(Uri sharingLinkUrl, SPListItem listItem, UrlFormat urlFormat)
	{
		Uri result = sharingLinkUrl;
		try
		{
			string fileOrFolderTypeHint = ShortUrlUtiity.GetFileOrFolderTypeHint(listItem);
			if (string.IsNullOrEmpty(fileOrFolderTypeHint))
			{
				return sharingLinkUrl;
			}
			if (urlFormat == UrlFormat.ShortFriendlyLink)
			{
				SharingLinkUrlResource sharingLinkUrlResource = new SharingLinkUrlResource(sharingLinkUrl);
				result = sharingLinkUrlResource.ConvertToShortFriendlyLinkV1(fileOrFolderTypeHint);
			}
			else
			{
				result = sharingLinkUrl;
			}
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(23445582u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ConvertUrlFromSharingLink : Exception encountered: '{0}'.", ex.ToString());
		}
		catch (FormatException ex2)
		{
			ULS.SendTraceTag(23445583u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlFromSharingLink : Exception encountered: '{0}'.", ex2.ToString());
		}
		catch (NotSupportedException ex3)
		{
			ULS.SendTraceTag(23445584u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlFromSharingLink : Exception encountered: '{0}'.", ex3.ToString());
		}
		catch (InvalidOperationException ex4)
		{
			ULS.SendTraceTag(23445585u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlFromSharingLink : Exception encountered: '{0}'.", ex4.ToString());
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(23725986u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlFromSharingLink : Exception encountered: '{0}'.", ex5.ToString());
		}
		return result;
	}

	private static bool IsShortFriendlyURL(Uri url)
	{
		ShortFriendlyUrlV1Resource shortFriendlyUrlV1Resource = new ShortFriendlyUrlV1Resource(url);
		return shortFriendlyUrlV1Resource.IsValidUrl;
	}
}
