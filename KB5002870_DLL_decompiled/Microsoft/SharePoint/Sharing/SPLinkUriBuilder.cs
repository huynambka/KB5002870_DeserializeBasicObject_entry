using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal static class SPLinkUriBuilder
{
	internal enum TargetPages
	{
		GuestAccessPage,
		WOPIFramePage,
		DownloadPage
	}

	internal static string PageName(this TargetPages targetPage)
	{
		return targetPage switch
		{
			TargetPages.GuestAccessPage => "guestaccess.aspx", 
			TargetPages.DownloadPage => "download.aspx", 
			TargetPages.WOPIFramePage => "WopiFrame.aspx", 
			_ => throw new ArgumentOutOfRangeException("targetPage"), 
		};
	}

	internal static Uri MakeAuthKeyLinkUri(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, DateTime? expiration, SPShareByLinkHelper.SharingType type, string authKey, TargetPages targetPage, SPWOPIAction? wopiAction = null)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(authKey))
		{
			throw new ArgumentNullException("authKey");
		}
		string uri = SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, includeLCID: false, doNotInitWeb: true) + targetPage.PageName();
		UriBuilder uriBuilder = new UriBuilder(uri);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
		AddResourceIdParameter(nameValueCollection, isReadWrite, isFolder, uniqueId, type);
		AddAuthKeyParameter(nameValueCollection, authKey);
		AddExpirationParameter(nameValueCollection, expiration);
		if (wopiAction.HasValue)
		{
			SPWOPIHost.AddWOPIActionQueryParameter(nameValueCollection, wopiAction.Value);
		}
		uriBuilder.Query = nameValueCollection.ToString();
		return uriBuilder.Uri;
	}

	internal static Uri MakeShareTokenLinkUri(SPShare share, TargetPages targetPage, SPWOPIAction? wopiAction = null)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		return MakeShareTokenLinkUri(share.Web, share.SharedObject, share.AuthKey, targetPage, wopiAction);
	}

	internal static Uri MakeShareTokenLinkUri(SPWeb web, ISPShareableByLinkObject shareableObject, string authKey, TargetPages targetPage, SPWOPIAction? wopiAction = null)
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
		string uri = SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, includeLCID: false, doNotInitWeb: true) + targetPage.PageName();
		UriBuilder uriBuilder = new UriBuilder(uri);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
		AddShareParameter(nameValueCollection, objectType, shareableObject.UniqueId, authKey);
		if (wopiAction.HasValue)
		{
			SPWOPIHost.AddWOPIActionQueryParameter(nameValueCollection, wopiAction.Value);
		}
		uriBuilder.Query = nameValueCollection.ToString();
		return uriBuilder.Uri;
	}

	private static void AddResourceIdParameter(NameValueCollection queryParameters, bool isReadWrite, bool isFolder, Guid uniqueId, SPShareByLinkHelper.SharingType type)
	{
		string text = (isReadWrite ? "1" : "0");
		switch (type)
		{
		case SPShareByLinkHelper.SharingType.Organization:
		{
			string text2 = text;
			int num = (int)type;
			text = text2 + num.ToString(CultureInfo.InvariantCulture) + "_";
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("type", "Only SharingType.Default and SharingType.Organization allowed.");
		case SPShareByLinkHelper.SharingType.Default:
			break;
		}
		text += uniqueId.ToString("N");
		string name = (isFolder ? "folderid" : "docid");
		queryParameters[name] = text;
	}

	private static void AddAuthKeyParameter(NameValueCollection queryParameters, string authKey)
	{
		queryParameters["authkey"] = authKey;
	}

	private static void AddExpirationParameter(NameValueCollection queryParameters, DateTime? expiration)
	{
		if (expiration.HasValue && expiration.Value < DateTime.MaxValue)
		{
			queryParameters["expiration"] = expiration.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
		}
	}

	private static void AddShareParameter(NameValueCollection queryParameters, SPSharedObjectType objectType, Guid objectUniqueId, string authKey)
	{
		string shareToken = SPShareTokenConverter.GetShareToken(objectType, objectUniqueId, authKey);
		string name = "share";
		queryParameters[name] = shareToken;
	}

	internal static Uri GetSharingLinkUri(SPShare share)
	{
		ISPShareableByLinkObject sharedObject = share.SharedObject;
		SharingLinkKind shareKind = share.ShareKind;
		DateTime? expirationDateTime = share.ExpirationDateTime;
		string authKey = share.AuthKey;
		int userId = ((share.GuestPrincipal != null) ? share.GuestPrincipal.ID : 0);
		int groupId = ((share.SharingGroup != null) ? share.SharingGroup.ID : 0);
		bool flag = !string.IsNullOrEmpty(authKey);
		bool hasLinkClaim = share.HasLinkClaim;
		bool allowAnonymous = share.AllowAnonymous;
		bool flag2 = authKey != null && (SPShareByLinkHelper.GenerateShareTokenURLsFlightEnabled() || shareKind == SharingLinkKind.Flexible);
		bool flag3 = authKey != null && UrlConvertHelper.IsLinksOpenRightEnabled();
		bool flag4 = flag && hasLinkClaim && allowAnonymous && shareKind != SharingLinkKind.Flexible && (SPShareByLinkHelper.IsFolder(sharedObject.Item) || SPShareByLinkHelper.AnonymousFileLinkUseLinkClaim());
		Uri uri;
		if (flag2 || flag3)
		{
			uri = MakeShareTokenLinkUri(sharedObject.Web, sharedObject, authKey, TargetPages.GuestAccessPage);
			if (flag3)
			{
				uri = UrlConvertHelper.ConvertSharingLinkUrlFormat(uri, sharedObject.Item);
			}
		}
		else
		{
			SPShareByLinkHelper.DetermineLinkType(shareKind, out var sharingType, out var isReadWrite);
			if (flag4)
			{
				uri = MakeAuthKeyLinkUri(sharedObject.Web, isReadWrite, sharedObject.IsContainer, sharedObject.UniqueId, expirationDateTime, sharingType, authKey, TargetPages.GuestAccessPage);
			}
			else
			{
				string uriString = SPShareByLinkHelper.FormSharingLink(sharedObject.Web, isReadWrite, sharedObject.IsContainer, sharedObject.UniqueId, userId, groupId, expirationDateTime, sharingType);
				uri = new Uri(uriString);
			}
		}
		return uri;
	}
}
