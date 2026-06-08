using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E8B RID: 7819
	internal static class SPLinkUriBuilder
	{
		// Token: 0x0601354B RID: 79179 RVA: 0x00769CB8 File Offset: 0x00767EB8
		internal static string PageName(this SPLinkUriBuilder.TargetPages targetPage)
		{
			switch (targetPage)
			{
			case SPLinkUriBuilder.TargetPages.GuestAccessPage:
				return "guestaccess.aspx";
			case SPLinkUriBuilder.TargetPages.WOPIFramePage:
				return "WopiFrame.aspx";
			case SPLinkUriBuilder.TargetPages.DownloadPage:
				return "download.aspx";
			default:
				throw new ArgumentOutOfRangeException("targetPage");
			}
		}

		// Token: 0x0601354C RID: 79180 RVA: 0x00769CF8 File Offset: 0x00767EF8
		internal static Uri MakeAuthKeyLinkUri(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, DateTime? expiration, SPShareByLinkHelper.SharingType type, string authKey, SPLinkUriBuilder.TargetPages targetPage, SPWOPIAction? wopiAction = null)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (string.IsNullOrEmpty(authKey))
			{
				throw new ArgumentNullException("authKey");
			}
			string text = SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, false, true) + targetPage.PageName();
			UriBuilder uriBuilder = new UriBuilder(text);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
			SPLinkUriBuilder.AddResourceIdParameter(nameValueCollection, isReadWrite, isFolder, uniqueId, type);
			SPLinkUriBuilder.AddAuthKeyParameter(nameValueCollection, authKey);
			SPLinkUriBuilder.AddExpirationParameter(nameValueCollection, expiration);
			if (wopiAction != null)
			{
				SPWOPIHost.AddWOPIActionQueryParameter(nameValueCollection, wopiAction.Value);
			}
			uriBuilder.Query = nameValueCollection.ToString();
			return uriBuilder.Uri;
		}

		// Token: 0x0601354D RID: 79181 RVA: 0x00769D97 File Offset: 0x00767F97
		internal static Uri MakeShareTokenLinkUri(SPShare share, SPLinkUriBuilder.TargetPages targetPage, SPWOPIAction? wopiAction = null)
		{
			if (share == null)
			{
				throw new ArgumentNullException("share");
			}
			return SPLinkUriBuilder.MakeShareTokenLinkUri(share.Web, share.SharedObject, share.AuthKey, targetPage, wopiAction);
		}

		// Token: 0x0601354E RID: 79182 RVA: 0x00769DC0 File Offset: 0x00767FC0
		internal static Uri MakeShareTokenLinkUri(SPWeb web, ISPShareableByLinkObject shareableObject, string authKey, SPLinkUriBuilder.TargetPages targetPage, SPWOPIAction? wopiAction = null)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (shareableObject == null)
			{
				throw new ArgumentNullException("shareableObject");
			}
			if (string.IsNullOrWhiteSpace(authKey))
			{
				throw new ArgumentNullException("authKey");
			}
			SPSharedObjectType objectType = SPSharingManager.GetObjectType(shareableObject);
			string text = SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, false, true) + targetPage.PageName();
			UriBuilder uriBuilder = new UriBuilder(text);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
			SPLinkUriBuilder.AddShareParameter(nameValueCollection, objectType, shareableObject.UniqueId, authKey);
			if (wopiAction != null)
			{
				SPWOPIHost.AddWOPIActionQueryParameter(nameValueCollection, wopiAction.Value);
			}
			uriBuilder.Query = nameValueCollection.ToString();
			return uriBuilder.Uri;
		}

		// Token: 0x0601354F RID: 79183 RVA: 0x00769E68 File Offset: 0x00768068
		private static void AddResourceIdParameter(NameValueCollection queryParameters, bool isReadWrite, bool isFolder, Guid uniqueId, SPShareByLinkHelper.SharingType type)
		{
			string text = (isReadWrite ? "1" : "0");
			if (type != SPShareByLinkHelper.SharingType.Default)
			{
				if (type != SPShareByLinkHelper.SharingType.Organization)
				{
					throw new ArgumentOutOfRangeException("type", "Only SharingType.Default and SharingType.Organization allowed.");
				}
				string text2 = text;
				int num = (int)type;
				text = text2 + num.ToString(CultureInfo.InvariantCulture) + "_";
			}
			text += uniqueId.ToString("N");
			string text3 = (isFolder ? "folderid" : "docid");
			queryParameters[text3] = text;
		}

		// Token: 0x06013550 RID: 79184 RVA: 0x00769EE6 File Offset: 0x007680E6
		private static void AddAuthKeyParameter(NameValueCollection queryParameters, string authKey)
		{
			queryParameters["authkey"] = authKey;
		}

		// Token: 0x06013551 RID: 79185 RVA: 0x00769EF4 File Offset: 0x007680F4
		private static void AddExpirationParameter(NameValueCollection queryParameters, DateTime? expiration)
		{
			if (expiration != null && expiration.Value < DateTime.MaxValue)
			{
				queryParameters["expiration"] = expiration.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x06013552 RID: 79186 RVA: 0x00769F44 File Offset: 0x00768144
		private static void AddShareParameter(NameValueCollection queryParameters, SPSharedObjectType objectType, Guid objectUniqueId, string authKey)
		{
			string shareToken = SPShareTokenConverter.GetShareToken(objectType, objectUniqueId, authKey);
			string text = "share";
			queryParameters[text] = shareToken;
		}

		// Token: 0x06013553 RID: 79187 RVA: 0x00769F68 File Offset: 0x00768168
		internal static Uri GetSharingLinkUri(SPShare share)
		{
			ISPShareableByLinkObject sharedObject = share.SharedObject;
			SharingLinkKind shareKind = share.ShareKind;
			DateTime? expirationDateTime = share.ExpirationDateTime;
			string authKey = share.AuthKey;
			int num = ((share.GuestPrincipal != null) ? share.GuestPrincipal.ID : 0);
			int num2 = ((share.SharingGroup != null) ? share.SharingGroup.ID : 0);
			bool flag = !string.IsNullOrEmpty(authKey);
			bool hasLinkClaim = share.HasLinkClaim;
			bool allowAnonymous = share.AllowAnonymous;
			bool flag2 = authKey != null && (SPShareByLinkHelper.GenerateShareTokenURLsFlightEnabled() || shareKind == SharingLinkKind.Flexible);
			bool flag3 = authKey != null && UrlConvertHelper.IsLinksOpenRightEnabled();
			bool flag4 = flag && hasLinkClaim && allowAnonymous && shareKind != SharingLinkKind.Flexible && (SPShareByLinkHelper.IsFolder(sharedObject.Item) || SPShareByLinkHelper.AnonymousFileLinkUseLinkClaim());
			Uri uri;
			if (flag2 || flag3)
			{
				uri = SPLinkUriBuilder.MakeShareTokenLinkUri(sharedObject.Web, sharedObject, authKey, SPLinkUriBuilder.TargetPages.GuestAccessPage, null);
				if (flag3)
				{
					uri = UrlConvertHelper.ConvertSharingLinkUrlFormat(uri, sharedObject.Item);
				}
			}
			else
			{
				SPShareByLinkHelper.SharingType sharingType;
				bool flag5;
				SPShareByLinkHelper.DetermineLinkType(shareKind, out sharingType, out flag5);
				if (flag4)
				{
					uri = SPLinkUriBuilder.MakeAuthKeyLinkUri(sharedObject.Web, flag5, sharedObject.IsContainer, sharedObject.UniqueId, expirationDateTime, sharingType, authKey, SPLinkUriBuilder.TargetPages.GuestAccessPage, null);
				}
				else
				{
					string text = SPShareByLinkHelper.FormSharingLink(sharedObject.Web, flag5, sharedObject.IsContainer, sharedObject.UniqueId, num, num2, expirationDateTime, sharingType);
					uri = new Uri(text);
				}
			}
			return uri;
		}

		// Token: 0x02001E8C RID: 7820
		internal enum TargetPages
		{
			// Token: 0x0400C9DE RID: 51678
			GuestAccessPage,
			// Token: 0x0400C9DF RID: 51679
			WOPIFramePage,
			// Token: 0x0400C9E0 RID: 51680
			DownloadPage
		}
	}
}
