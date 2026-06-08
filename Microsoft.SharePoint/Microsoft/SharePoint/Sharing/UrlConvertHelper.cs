using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing.UrlUtility;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EE6 RID: 7910
	internal static class UrlConvertHelper
	{
		// Token: 0x060139FC RID: 80380 RVA: 0x0079B778 File Offset: 0x00799978
		internal static Uri ConvertSharingLinkUrlFormat(Uri sharingLinkUrl, SPListItem listItem)
		{
			if (!UrlConvertHelper.IsLinksOpenRightEnabled())
			{
				return sharingLinkUrl;
			}
			if (sharingLinkUrl == null)
			{
				ULS.SendTraceTag(23445577U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ConvertSharingLinkToDefaultFormat : sharingLinkUrl is null");
				return sharingLinkUrl;
			}
			if (listItem == null)
			{
				ULS.SendTraceTag(23445578U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ConvertSharingLinkToDefaultFormat : listItem is null");
				return sharingLinkUrl;
			}
			return UrlConvertHelper.ConvertUrlFromSharingLink(sharingLinkUrl, listItem, UrlConvertHelper.UrlFormat.ShortFriendlyLink);
		}

		// Token: 0x060139FD RID: 80381 RVA: 0x0079B7D4 File Offset: 0x007999D4
		internal static Uri ConvertToSharingLinkUrlIfNecessary(Uri url)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			if (UrlConvertHelper.IsShortFriendlyURL(url))
			{
				return UrlConvertHelper.ConvertUrlToSharingLink(url, UrlConvertHelper.UrlFormat.ShortFriendlyLink);
			}
			if (SPKillSwitch.IsActivated(UrlConvertHelper.RemoveShortDomainURLCodeKillswitch, "02/16/2018", "Remove old sharept.ms short URL which is only rolled out to eDog for a short time.") && UrlConvertHelper.IsShortDomainUrl(url))
			{
				return UrlConvertHelper.ConvertUrlToSharingLink(url, UrlConvertHelper.UrlFormat.ShortDomainLink);
			}
			return url;
		}

		// Token: 0x060139FE RID: 80382 RVA: 0x0079B82C File Offset: 0x00799A2C
		private static bool IsShortDomainUrl(Uri shortDomainUrl)
		{
			ShortDomainLinkUrlResource shortDomainLinkUrlResource = new ShortDomainLinkUrlResource(shortDomainUrl);
			return shortDomainLinkUrlResource.IsValidUrl;
		}

		// Token: 0x060139FF RID: 80383 RVA: 0x0079B846 File Offset: 0x00799A46
		internal static bool IsLinksOpenRightEnabled()
		{
			return UrlConvertHelper.IsLinksOpenRightFlightEnabled() && (SPContext.Current != null && SPContext.Current.SiteSubscription != null) && SPContext.Current.SiteSubscription.SharingSettings.GenerateMobileFriendlyUrls;
		}

		// Token: 0x06013A00 RID: 80384 RVA: 0x0079B87A File Offset: 0x00799A7A
		private static bool IsLinksOpenRightFlightEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GenerateMobileFriendlyUrls);
		}

		// Token: 0x06013A01 RID: 80385 RVA: 0x0079B898 File Offset: 0x00799A98
		private static Uri ConvertUrlToSharingLink(Uri url, UrlConvertHelper.UrlFormat urlFormat)
		{
			Uri uri = url;
			try
			{
				switch (urlFormat)
				{
				case UrlConvertHelper.UrlFormat.ShortDomainLink:
				{
					ShortDomainLinkUrlResource shortDomainLinkUrlResource = new ShortDomainLinkUrlResource(url);
					uri = shortDomainLinkUrlResource.ConvertToSharingLink();
					break;
				}
				case UrlConvertHelper.UrlFormat.ShortFriendlyLink:
				{
					ShortFriendlyUrlV1Resource shortFriendlyUrlV1Resource = new ShortFriendlyUrlV1Resource(url);
					uri = shortFriendlyUrlV1Resource.ConvertToSharingLink();
					break;
				}
				}
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(23445579U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlToSharingLink : Exception encountered: '{0}'.", new object[] { ex.ToString() });
			}
			catch (NotSupportedException ex2)
			{
				ULS.SendTraceTag(23445580U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlToSharingLink : Exception encountered: '{0}'.", new object[] { ex2.ToString() });
			}
			catch (InvalidOperationException ex3)
			{
				ULS.SendTraceTag(23445581U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlToSharingLink : Exception encountered: '{0}'.", new object[] { ex3.ToString() });
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(23725985U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlToSharingLink : Exception encountered: '{0}'.", new object[] { ex4.ToString() });
			}
			return uri;
		}

		// Token: 0x06013A02 RID: 80386 RVA: 0x0079B9D4 File Offset: 0x00799BD4
		private static Uri ConvertUrlFromSharingLink(Uri sharingLinkUrl, SPListItem listItem, UrlConvertHelper.UrlFormat urlFormat)
		{
			Uri uri = sharingLinkUrl;
			try
			{
				string fileOrFolderTypeHint = ShortUrlUtiity.GetFileOrFolderTypeHint(listItem);
				if (string.IsNullOrEmpty(fileOrFolderTypeHint))
				{
					return sharingLinkUrl;
				}
				if (urlFormat == UrlConvertHelper.UrlFormat.ShortFriendlyLink)
				{
					SharingLinkUrlResource sharingLinkUrlResource = new SharingLinkUrlResource(sharingLinkUrl);
					uri = sharingLinkUrlResource.ConvertToShortFriendlyLinkV1(fileOrFolderTypeHint);
				}
				else
				{
					uri = sharingLinkUrl;
				}
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(23445582U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ConvertUrlFromSharingLink : Exception encountered: '{0}'.", new object[] { ex.ToString() });
			}
			catch (FormatException ex2)
			{
				ULS.SendTraceTag(23445583U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlFromSharingLink : Exception encountered: '{0}'.", new object[] { ex2.ToString() });
			}
			catch (NotSupportedException ex3)
			{
				ULS.SendTraceTag(23445584U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlFromSharingLink : Exception encountered: '{0}'.", new object[] { ex3.ToString() });
			}
			catch (InvalidOperationException ex4)
			{
				ULS.SendTraceTag(23445585U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlFromSharingLink : Exception encountered: '{0}'.", new object[] { ex4.ToString() });
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(23725986U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertUrlFromSharingLink : Exception encountered: '{0}'.", new object[] { ex5.ToString() });
			}
			return uri;
		}

		// Token: 0x06013A03 RID: 80387 RVA: 0x0079BB50 File Offset: 0x00799D50
		private static bool IsShortFriendlyURL(Uri url)
		{
			ShortFriendlyUrlV1Resource shortFriendlyUrlV1Resource = new ShortFriendlyUrlV1Resource(url);
			return shortFriendlyUrlV1Resource.IsValidUrl;
		}

		// Token: 0x0400CC93 RID: 52371
		private static Guid RemoveShortDomainURLCodeKillswitch = new Guid("7CC50C10-A3BB-4350-AF89-6332BC5FC345");

		// Token: 0x02001EE7 RID: 7911
		public enum UrlFormat
		{
			// Token: 0x0400CC95 RID: 52373
			SharingLink,
			// Token: 0x0400CC96 RID: 52374
			ShortDomainLink,
			// Token: 0x0400CC97 RID: 52375
			ShortFriendlyLink
		}
	}
}
