using System;
using System.Collections.Specialized;
using System.IO;
using System.Web;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing.Internal;

internal class SPFormsLinkHandler : SPSharingLinkHandler
{
	private bool _isValidated;

	private SPFile _fileAsUser;

	private SPWeb _webAsUser;

	private bool disposedValue;

	private SPUser _guestUser;

	internal override DateTime Expiration => base.ParsedParameters.ExpirationTime;

	internal override object FileOrFolderObjectAsUser
	{
		get
		{
			if (_isValidated)
			{
				if (_fileAsUser == null && WebAsUser != null)
				{
					_fileAsUser = WebAsUser.GetFile(base.ParsedParameters.SharedObject.UniqueId);
				}
				if (_fileAsUser != null)
				{
					return _fileAsUser;
				}
			}
			ULS.SendTraceTag(23909342u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPFormsLinkHandler.FileOrFolderObjectAsUser: Not valid for use.");
			throw new InvalidOperationException();
		}
	}

	internal override bool IsAnonymousLink => true;

	internal override bool IsDownloadSupported => false;

	internal override bool IsReadWriteRequest => base.ParsedParameters.IsReadWrite;

	internal override bool IsReviewLink => false;

	internal override bool IsWOPISupported => true;

	internal override SharingLinkKind LinkKind => SharingLinkKind.Uninitialized;

	internal override SPShareByLinkHelper.SharingType NotValidatedSharingType => SPShareByLinkHelper.SharingType.Forms;

	internal override bool RequiresAdditionalInteraction => false;

	internal override bool RequiresPassword => false;

	internal override bool RestrictShareMembership => false;

	internal override bool HasExternalGuestInvitees => false;

	internal override Guid ShareId => Guid.Empty;

	internal override SPWeb WebAsUser
	{
		get
		{
			if (_isValidated)
			{
				if (_webAsUser == null)
				{
					SPSite sPSite = new SPSite(base.ContextWeb.Site.ID, GuestUser.UserToken);
					_webAsUser = sPSite.OpenWeb(base.ContextWeb.ID);
				}
				if (_webAsUser != null)
				{
					return _webAsUser;
				}
			}
			ULS.SendTraceTag(23909343u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPFormsLinkHandler.WebAsUser: Not valid for use.");
			throw new InvalidOperationException();
		}
	}

	private SPUser GuestUser => _guestUser;

	internal SPFormsLinkHandler(HttpContext context, SPSharingLinkParsedParameters parsedParameters)
		: base(context, parsedParameters)
	{
		if (!parsedParameters.IsFormsEnabledLink)
		{
			throw new InvalidOperationException("parsedParameters.IsFormsEnabledLink is false.");
		}
	}

	internal SPFormsLinkHandler(HttpContext context, SPWeb contextWeb, SPSharingLinkParsedParameters parsedParameters)
		: base(context, contextWeb, parsedParameters)
	{
		if (!parsedParameters.IsFormsEnabledLink)
		{
			throw new InvalidOperationException("parsedParameters.IsFormsEnabledLink is false.");
		}
	}

	internal override bool EnsureCurrentUserAccessToItem(out bool userAddedToLinkGroup)
	{
		ULS.SendTraceTag(23909344u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "EnsureCurrentUserAccessToItem: Cannot give permissions for Forms link.");
		userAddedToLinkGroup = false;
		Error = ErrorReason.EnsureUserAccessToItemDenied;
		return false;
	}

	internal override SPSharingLinkRedirectInfo PrepareRedirect()
	{
		if (!_isValidated)
		{
			throw new InvalidOperationException("Validate should be called before this.");
		}
		NameValueCollection wacDataList = WopiOM.ParseWacDataList(base.Context.Request.QueryString);
		Uri uri = SPShareByLinkHelper.FormWOPILink(base.ContextWeb, IsReadWriteRequest, isFolder: false, base.ParsedParameters.SharedObject.UniqueId, GuestUser.ID, Expiration, SPWOPIAction.FormSubmit, SPShareByLinkHelper.SharingType.Forms, wacDataList);
		SPSharingLinkRedirectInfo sPSharingLinkRedirectInfo = new SPSharingLinkRedirectInfo();
		sPSharingLinkRedirectInfo.Target = SPSharingLinkRedirectTarget.ResourcePage;
		sPSharingLinkRedirectInfo.RedirectFlags = SPRedirectFlags.Static | SPRedirectFlags.DoNotEncodeUrl | SPRedirectFlags.DoNotInitWeb;
		sPSharingLinkRedirectInfo.UrlWithoutQueryString = uri.GetLeftPart(UriPartial.Path);
		sPSharingLinkRedirectInfo.QueryString = uri.Query.TrimStart('?');
		return sPSharingLinkRedirectInfo;
	}

	internal override bool ValidateForOpen(bool bypassWopiCheck = false)
	{
		return Validate();
	}

	internal override bool ValidateForRedirect(SPShareByLinkHandlerExtendedParameters extendedParameters = null)
	{
		return Validate();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposedValue)
		{
			return;
		}
		if (disposing)
		{
			_isValidated = false;
			_fileAsUser = null;
			_guestUser = null;
			if (_webAsUser != null)
			{
				_webAsUser.Site.Close();
				_webAsUser = null;
			}
		}
		base.Dispose(disposing);
		disposedValue = true;
	}

	private bool Validate()
	{
		ULS.SendTraceTag(23909345u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPFormsLinkHandler.ValidateForRedirect: Redirect scenario validation.");
		if (!base.ParsedParameters.IsShareByLinkRequest)
		{
			ULS.SendTraceTag(23909346u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPFormsLinkHandler.ValidateForRedirect: Not a valid share by link request.");
			return false;
		}
		if (base.ContextWeb == null)
		{
			ULS.SendTraceTag(23909347u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPFormsLinkHandler.ValidateForRedirect: No context web.");
			Error = ErrorReason.NoContextWeb;
			return false;
		}
		SPSecurity.RunWithElevatedSiteAndWeb(base.ContextWeb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
		{
			string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(IsReadWriteRequest, base.ParsedParameters.SharedObject.UniqueId, SPShareByLinkHelper.SharingType.Forms);
			_guestUser = elevatedWeb.SiteUsers.GetByLoginNoThrow(guestUserLogin);
			_isValidated = ValidateToken(elevatedSite, elevatedWeb) && ValidateDocumentInternal(elevatedWeb);
		});
		return _isValidated;
	}

	private bool ValidateToken(SPSite elevatedSite, SPWeb elevatedWeb)
	{
		if (!elevatedSite.ShareByLinkEnabled)
		{
			string output = "SPFormsLinkHandler.ValidateToken: Sharing disabled at SPSite level - SPSite.ShareByLinkEnabled is false";
			ULS.SendTraceTag(23909376u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, output);
			Error = ErrorReason.SharingDisabled;
			return false;
		}
		if (GuestUser == null)
		{
			string output = "SPFormsLinkHandler.ValidateToken: Guest user not found, document was probably unshared or the admin deleted the user manually";
			ULS.SendTraceTag(23909377u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, output);
			Error = ErrorReason.NoGuestUser;
			return false;
		}
		if (!SPShareByLinkHelper.ValidateGuestAccessToken(elevatedWeb, base.ParsedParameters.GuestAccessToken, base.ParsedParameters.UniqueIdString, GuestUser.ID, 0, Expiration, isPreAuthUrl: false))
		{
			string output = "SPFormsLinkHandler.ValidateToken: Invalid guest access token, document was probably unshared or someone is trying invalid URLs";
			ULS.SendTraceTag(23909378u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, output);
			Error = ErrorReason.InvalidHash;
			return false;
		}
		return true;
	}

	private bool ValidateDocumentInternal(SPWeb elevatedWeb)
	{
		SPFile sPFile = null;
		bool flag = false;
		try
		{
			sPFile = elevatedWeb.GetFile(base.ParsedParameters.SharedObject.UniqueId);
			if (elevatedWeb.Site.WebApplication.UseClaimsAuthentication)
			{
				flag = SPWOPIHost.IsWOPIEnabled(Path.GetExtension(sPFile.Name), string.Empty, SPWOPIAction.Default, isShareByLinkRequest: true);
			}
			if (!flag)
			{
				ULS.SendTraceTag(23909379u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPFormsLinkHandler.ValidateDocumentInternal: WOPI is not enabled.");
				Error = ErrorReason.SharingDisabled;
				return false;
			}
			if (sPFile == null || !sPFile.Exists || sPFile.Item == null)
			{
				ULS.SendTraceTag(23909380u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPFormsLinkHandler.ValidateDocumentInternal: The shareable object is null.");
				Error = ErrorReason.ItemNotFound;
				return false;
			}
			SPBasePermissions sPBasePermissions = (SPBasePermissions)(IsReadWriteRequest ? 4 : 1);
			SPBasePermissions permissions = SPUtility.GetPermissions(GuestUser.UserToken, sPFile.Item);
			if ((permissions & sPBasePermissions) != sPBasePermissions)
			{
				ULS.SendTraceTag(23909381u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPFormsLinkHandler.ValidateDocumentInternal: Guest user doesn't have permissions, document was probably unshared or someone is trying invalid URLs. Asking: '{0}', Has: '{1}'.", sPBasePermissions, permissions);
				Error = ErrorReason.GuestUserInvalidPermissions;
				return false;
			}
			ULS.SendTraceTag(23909382u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPFormsLinkHandler.ValidateDocumentInternal: User has permissions. Asking: '{0}', Has: '{1}'.", sPBasePermissions, permissions);
			return true;
		}
		catch (Exception ex)
		{
			Error = ErrorReason.ItemNotFound;
			ULS.SendTraceTag(23909383u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPFormsLinkHandler.ValidateDocumentInternal: Exception encountered while validating object. Exception: '{0}'.", ex);
			return false;
		}
	}
}
