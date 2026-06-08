using System;
using System.Collections.Specialized;
using System.IO;
using System.Web;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing.Internal
{
	// Token: 0x02001E7E RID: 7806
	internal class SPFormsLinkHandler : SPSharingLinkHandler
	{
		// Token: 0x06013453 RID: 78931 RVA: 0x00765C79 File Offset: 0x00763E79
		internal SPFormsLinkHandler(HttpContext context, SPSharingLinkParsedParameters parsedParameters)
			: base(context, parsedParameters)
		{
			if (!parsedParameters.IsFormsEnabledLink)
			{
				throw new InvalidOperationException("parsedParameters.IsFormsEnabledLink is false.");
			}
		}

		// Token: 0x06013454 RID: 78932 RVA: 0x00765C96 File Offset: 0x00763E96
		internal SPFormsLinkHandler(HttpContext context, SPWeb contextWeb, SPSharingLinkParsedParameters parsedParameters)
			: base(context, contextWeb, parsedParameters)
		{
			if (!parsedParameters.IsFormsEnabledLink)
			{
				throw new InvalidOperationException("parsedParameters.IsFormsEnabledLink is false.");
			}
		}

		// Token: 0x17005D6A RID: 23914
		// (get) Token: 0x06013455 RID: 78933 RVA: 0x00765CB4 File Offset: 0x00763EB4
		internal override DateTime Expiration
		{
			get
			{
				return base.ParsedParameters.ExpirationTime;
			}
		}

		// Token: 0x17005D6B RID: 23915
		// (get) Token: 0x06013456 RID: 78934 RVA: 0x00765CC4 File Offset: 0x00763EC4
		internal override object FileOrFolderObjectAsUser
		{
			get
			{
				if (this._isValidated)
				{
					if (this._fileAsUser == null && this.WebAsUser != null)
					{
						this._fileAsUser = this.WebAsUser.GetFile(base.ParsedParameters.SharedObject.UniqueId);
					}
					if (this._fileAsUser != null)
					{
						return this._fileAsUser;
					}
				}
				ULS.SendTraceTag(23909342U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPFormsLinkHandler.FileOrFolderObjectAsUser: Not valid for use.");
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17005D6C RID: 23916
		// (get) Token: 0x06013457 RID: 78935 RVA: 0x00765D34 File Offset: 0x00763F34
		internal override bool IsAnonymousLink
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17005D6D RID: 23917
		// (get) Token: 0x06013458 RID: 78936 RVA: 0x00765D37 File Offset: 0x00763F37
		internal override bool IsDownloadSupported
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005D6E RID: 23918
		// (get) Token: 0x06013459 RID: 78937 RVA: 0x00765D3A File Offset: 0x00763F3A
		internal override bool IsReadWriteRequest
		{
			get
			{
				return base.ParsedParameters.IsReadWrite;
			}
		}

		// Token: 0x17005D6F RID: 23919
		// (get) Token: 0x0601345A RID: 78938 RVA: 0x00765D47 File Offset: 0x00763F47
		internal override bool IsReviewLink
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005D70 RID: 23920
		// (get) Token: 0x0601345B RID: 78939 RVA: 0x00765D4A File Offset: 0x00763F4A
		internal override bool IsWOPISupported
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17005D71 RID: 23921
		// (get) Token: 0x0601345C RID: 78940 RVA: 0x00765D4D File Offset: 0x00763F4D
		internal override SharingLinkKind LinkKind
		{
			get
			{
				return SharingLinkKind.Uninitialized;
			}
		}

		// Token: 0x17005D72 RID: 23922
		// (get) Token: 0x0601345D RID: 78941 RVA: 0x00765D50 File Offset: 0x00763F50
		internal override SPShareByLinkHelper.SharingType NotValidatedSharingType
		{
			get
			{
				return SPShareByLinkHelper.SharingType.Forms;
			}
		}

		// Token: 0x17005D73 RID: 23923
		// (get) Token: 0x0601345E RID: 78942 RVA: 0x00765D53 File Offset: 0x00763F53
		internal override bool RequiresAdditionalInteraction
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005D74 RID: 23924
		// (get) Token: 0x0601345F RID: 78943 RVA: 0x00765D56 File Offset: 0x00763F56
		internal override bool RequiresPassword
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005D75 RID: 23925
		// (get) Token: 0x06013460 RID: 78944 RVA: 0x00765D59 File Offset: 0x00763F59
		internal override bool RestrictShareMembership
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005D76 RID: 23926
		// (get) Token: 0x06013461 RID: 78945 RVA: 0x00765D5C File Offset: 0x00763F5C
		internal override bool HasExternalGuestInvitees
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005D77 RID: 23927
		// (get) Token: 0x06013462 RID: 78946 RVA: 0x00765D5F File Offset: 0x00763F5F
		internal override Guid ShareId
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x17005D78 RID: 23928
		// (get) Token: 0x06013463 RID: 78947 RVA: 0x00765D68 File Offset: 0x00763F68
		internal override SPWeb WebAsUser
		{
			get
			{
				if (this._isValidated)
				{
					if (this._webAsUser == null)
					{
						SPSite spsite = new SPSite(base.ContextWeb.Site.ID, this.GuestUser.UserToken);
						this._webAsUser = spsite.OpenWeb(base.ContextWeb.ID);
					}
					if (this._webAsUser != null)
					{
						return this._webAsUser;
					}
				}
				ULS.SendTraceTag(23909343U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPFormsLinkHandler.WebAsUser: Not valid for use.");
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06013464 RID: 78948 RVA: 0x00765DE7 File Offset: 0x00763FE7
		internal override bool EnsureCurrentUserAccessToItem(out bool userAddedToLinkGroup)
		{
			ULS.SendTraceTag(23909344U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "EnsureCurrentUserAccessToItem: Cannot give permissions for Forms link.");
			userAddedToLinkGroup = false;
			this.Error = SPSharingLinkHandler.ErrorReason.EnsureUserAccessToItemDenied;
			return false;
		}

		// Token: 0x06013465 RID: 78949 RVA: 0x00765E0C File Offset: 0x0076400C
		internal override SPSharingLinkRedirectInfo PrepareRedirect()
		{
			if (!this._isValidated)
			{
				throw new InvalidOperationException("Validate should be called before this.");
			}
			NameValueCollection nameValueCollection = WopiOM.ParseWacDataList(base.Context.Request.QueryString, false);
			Uri uri = SPShareByLinkHelper.FormWOPILink(base.ContextWeb, this.IsReadWriteRequest, false, base.ParsedParameters.SharedObject.UniqueId, this.GuestUser.ID, this.Expiration, SPWOPIAction.FormSubmit, SPShareByLinkHelper.SharingType.Forms, nameValueCollection);
			return new SPSharingLinkRedirectInfo
			{
				Target = SPSharingLinkRedirectTarget.ResourcePage,
				RedirectFlags = (SPRedirectFlags.Static | SPRedirectFlags.DoNotEncodeUrl | SPRedirectFlags.DoNotInitWeb),
				UrlWithoutQueryString = uri.GetLeftPart(UriPartial.Path),
				QueryString = uri.Query.TrimStart(new char[] { '?' })
			};
		}

		// Token: 0x06013466 RID: 78950 RVA: 0x00765EBE File Offset: 0x007640BE
		internal override bool ValidateForOpen(bool bypassWopiCheck = false)
		{
			return this.Validate();
		}

		// Token: 0x06013467 RID: 78951 RVA: 0x00765EC6 File Offset: 0x007640C6
		internal override bool ValidateForRedirect(SPShareByLinkHandlerExtendedParameters extendedParameters = null)
		{
			return this.Validate();
		}

		// Token: 0x06013468 RID: 78952 RVA: 0x00765ED0 File Offset: 0x007640D0
		protected override void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				if (disposing)
				{
					this._isValidated = false;
					this._fileAsUser = null;
					this._guestUser = null;
					if (this._webAsUser != null)
					{
						this._webAsUser.Site.Close();
						this._webAsUser = null;
					}
				}
				base.Dispose(disposing);
				this.disposedValue = true;
			}
		}

		// Token: 0x17005D79 RID: 23929
		// (get) Token: 0x06013469 RID: 78953 RVA: 0x00765F2A File Offset: 0x0076412A
		private SPUser GuestUser
		{
			get
			{
				return this._guestUser;
			}
		}

		// Token: 0x0601346A RID: 78954 RVA: 0x00765F8C File Offset: 0x0076418C
		private bool Validate()
		{
			ULS.SendTraceTag(23909345U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPFormsLinkHandler.ValidateForRedirect: Redirect scenario validation.");
			if (!base.ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(23909346U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPFormsLinkHandler.ValidateForRedirect: Not a valid share by link request.");
				return false;
			}
			if (base.ContextWeb == null)
			{
				ULS.SendTraceTag(23909347U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPFormsLinkHandler.ValidateForRedirect: No context web.");
				this.Error = SPSharingLinkHandler.ErrorReason.NoContextWeb;
				return false;
			}
			SPSecurity.RunWithElevatedSiteAndWeb(base.ContextWeb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(this.IsReadWriteRequest, base.ParsedParameters.SharedObject.UniqueId, SPShareByLinkHelper.SharingType.Forms);
				this._guestUser = elevatedWeb.SiteUsers.GetByLoginNoThrow(guestUserLogin);
				this._isValidated = this.ValidateToken(elevatedSite, elevatedWeb) && this.ValidateDocumentInternal(elevatedWeb);
			});
			return this._isValidated;
		}

		// Token: 0x0601346B RID: 78955 RVA: 0x0076601C File Offset: 0x0076421C
		private bool ValidateToken(SPSite elevatedSite, SPWeb elevatedWeb)
		{
			if (!elevatedSite.ShareByLinkEnabled)
			{
				string text = "SPFormsLinkHandler.ValidateToken: Sharing disabled at SPSite level - SPSite.ShareByLinkEnabled is false";
				ULS.SendTraceTag(23909376U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
				this.Error = SPSharingLinkHandler.ErrorReason.SharingDisabled;
				return false;
			}
			if (this.GuestUser == null)
			{
				string text = "SPFormsLinkHandler.ValidateToken: Guest user not found, document was probably unshared or the admin deleted the user manually";
				ULS.SendTraceTag(23909377U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
				this.Error = SPSharingLinkHandler.ErrorReason.NoGuestUser;
				return false;
			}
			if (!SPShareByLinkHelper.ValidateGuestAccessToken(elevatedWeb, base.ParsedParameters.GuestAccessToken, base.ParsedParameters.UniqueIdString, this.GuestUser.ID, 0, this.Expiration, false))
			{
				string text = "SPFormsLinkHandler.ValidateToken: Invalid guest access token, document was probably unshared or someone is trying invalid URLs";
				ULS.SendTraceTag(23909378U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
				this.Error = SPSharingLinkHandler.ErrorReason.InvalidHash;
				return false;
			}
			return true;
		}

		// Token: 0x0601346C RID: 78956 RVA: 0x007660D4 File Offset: 0x007642D4
		private bool ValidateDocumentInternal(SPWeb elevatedWeb)
		{
			bool flag = false;
			bool flag2;
			try
			{
				SPFile file = elevatedWeb.GetFile(base.ParsedParameters.SharedObject.UniqueId);
				if (elevatedWeb.Site.WebApplication.UseClaimsAuthentication)
				{
					flag = SPWOPIHost.IsWOPIEnabled(Path.GetExtension(file.Name), string.Empty, SPWOPIAction.Default, true);
				}
				if (!flag)
				{
					ULS.SendTraceTag(23909379U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPFormsLinkHandler.ValidateDocumentInternal: WOPI is not enabled.");
					this.Error = SPSharingLinkHandler.ErrorReason.SharingDisabled;
					flag2 = false;
				}
				else if (file == null || !file.Exists || file.Item == null)
				{
					ULS.SendTraceTag(23909380U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPFormsLinkHandler.ValidateDocumentInternal: The shareable object is null.");
					this.Error = SPSharingLinkHandler.ErrorReason.ItemNotFound;
					flag2 = false;
				}
				else
				{
					SPBasePermissions spbasePermissions = (this.IsReadWriteRequest ? SPBasePermissions.EditListItems : SPBasePermissions.ViewListItems);
					SPBasePermissions permissions = SPUtility.GetPermissions(this.GuestUser.UserToken, file.Item);
					if ((permissions & spbasePermissions) != spbasePermissions)
					{
						ULS.SendTraceTag(23909381U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPFormsLinkHandler.ValidateDocumentInternal: Guest user doesn't have permissions, document was probably unshared or someone is trying invalid URLs. Asking: '{0}', Has: '{1}'.", new object[] { spbasePermissions, permissions });
						this.Error = SPSharingLinkHandler.ErrorReason.GuestUserInvalidPermissions;
						flag2 = false;
					}
					else
					{
						ULS.SendTraceTag(23909382U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPFormsLinkHandler.ValidateDocumentInternal: User has permissions. Asking: '{0}', Has: '{1}'.", new object[] { spbasePermissions, permissions });
						flag2 = true;
					}
				}
			}
			catch (Exception ex)
			{
				this.Error = SPSharingLinkHandler.ErrorReason.ItemNotFound;
				ULS.SendTraceTag(23909383U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPFormsLinkHandler.ValidateDocumentInternal: Exception encountered while validating object. Exception: '{0}'.", new object[] { ex });
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0400C957 RID: 51543
		private bool _isValidated;

		// Token: 0x0400C958 RID: 51544
		private SPFile _fileAsUser;

		// Token: 0x0400C959 RID: 51545
		private SPWeb _webAsUser;

		// Token: 0x0400C95A RID: 51546
		private bool disposedValue;

		// Token: 0x0400C95B RID: 51547
		private SPUser _guestUser;
	}
}
