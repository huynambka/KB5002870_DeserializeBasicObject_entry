using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E7B RID: 7803
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal abstract class SPSharingLinkHandler : IDisposable
	{
		// Token: 0x0601340E RID: 78862 RVA: 0x0076525C File Offset: 0x0076345C
		protected SPSharingLinkHandler(HttpContext context, SPSharingLinkParsedParameters parsedParameters)
		{
			this._context = context;
			this._parsedParameters = parsedParameters;
		}

		// Token: 0x0601340F RID: 78863 RVA: 0x00765272 File Offset: 0x00763472
		protected SPSharingLinkHandler(HttpContext context, SPWeb contextWeb, SPSharingLinkParsedParameters parsedParameters)
			: this(context, parsedParameters)
		{
			this._contextWeb = contextWeb;
		}

		// Token: 0x06013410 RID: 78864 RVA: 0x00765284 File Offset: 0x00763484
		internal static SPSharingLinkHandler Create(HttpContext context)
		{
			SPSharingLinkParsedParameters spsharingLinkParsedParameters = new SPSharingLinkParsedParameters();
			spsharingLinkParsedParameters.ParseFrom(context);
			SPSharingLinkHandler.ThrowOnPreAuthUrl(spsharingLinkParsedParameters);
			if (!spsharingLinkParsedParameters.IsShareByLinkRequest || spsharingLinkParsedParameters.ParsingError != SPSharingLinkHandler.ErrorReason.Success)
			{
				return new SPSharingLinkHandler.MalformedLinkHandler(context, spsharingLinkParsedParameters);
			}
			if (spsharingLinkParsedParameters.IsFormsEnabledLink)
			{
				return new SPFormsLinkHandler(context, spsharingLinkParsedParameters);
			}
			return new SPShareByLinkHandler(context, spsharingLinkParsedParameters);
		}

		// Token: 0x06013411 RID: 78865 RVA: 0x007652D8 File Offset: 0x007634D8
		internal static SPSharingLinkHandler Create(Uri url, SPWeb contextWeb)
		{
			SPSharingLinkParsedParameters spsharingLinkParsedParameters = new SPSharingLinkParsedParameters();
			spsharingLinkParsedParameters.ParseFrom(url);
			SPSharingLinkHandler.ThrowOnPreAuthUrl(spsharingLinkParsedParameters);
			HttpContext httpContext = ((SPContext.Current != null) ? SPContext.Current.HttpRequestContext : null);
			if (!spsharingLinkParsedParameters.IsShareByLinkRequest)
			{
				return new SPSharingLinkHandler.MalformedLinkHandler(httpContext, contextWeb, spsharingLinkParsedParameters);
			}
			if (spsharingLinkParsedParameters.IsFormsEnabledLink)
			{
				return new SPFormsLinkHandler(httpContext, contextWeb, spsharingLinkParsedParameters);
			}
			return new SPShareByLinkHandler(httpContext, contextWeb, spsharingLinkParsedParameters);
		}

		// Token: 0x06013412 RID: 78866 RVA: 0x00765338 File Offset: 0x00763538
		private static void ThrowOnPreAuthUrl(SPSharingLinkParsedParameters parsedParameters)
		{
			if (parsedParameters.IsPreAuthUrl)
			{
				ULS.SendTraceTag(23876304U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PreAuthUrl is not supported.");
				throw new NotImplementedException("PreAuthorized urls not implemented.");
			}
		}

		// Token: 0x17005D38 RID: 23864
		// (get) Token: 0x06013413 RID: 78867 RVA: 0x00765363 File Offset: 0x00763563
		internal HttpContext Context
		{
			get
			{
				return this._context;
			}
		}

		// Token: 0x17005D39 RID: 23865
		// (get) Token: 0x06013414 RID: 78868 RVA: 0x0076536B File Offset: 0x0076356B
		protected SPWeb ContextWeb
		{
			get
			{
				if (this._contextWeb == null && this._context != null)
				{
					this._contextWeb = SPControl.GetContextWeb(this._context);
				}
				return this._contextWeb;
			}
		}

		// Token: 0x17005D3A RID: 23866
		// (get) Token: 0x06013415 RID: 78869 RVA: 0x00765394 File Offset: 0x00763594
		protected SPSharingLinkParsedParameters ParsedParameters
		{
			get
			{
				return this._parsedParameters;
			}
		}

		// Token: 0x17005D3B RID: 23867
		// (get) Token: 0x06013416 RID: 78870 RVA: 0x0076539C File Offset: 0x0076359C
		// (set) Token: 0x06013417 RID: 78871 RVA: 0x007653A4 File Offset: 0x007635A4
		protected internal virtual SPSharingLinkHandler.ErrorReason Error { get; protected set; }

		// Token: 0x17005D3C RID: 23868
		// (get) Token: 0x06013418 RID: 78872 RVA: 0x007653AD File Offset: 0x007635AD
		internal string EmailAddress
		{
			get
			{
				return this.ParsedParameters.EmailAddress;
			}
		}

		// Token: 0x17005D3D RID: 23869
		// (get) Token: 0x06013419 RID: 78873 RVA: 0x007653BA File Offset: 0x007635BA
		internal bool IsShareByLinkRequest
		{
			get
			{
				return this.ParsedParameters.IsShareByLinkRequest;
			}
		}

		// Token: 0x17005D3E RID: 23870
		// (get) Token: 0x0601341A RID: 78874 RVA: 0x007653C7 File Offset: 0x007635C7
		internal bool IsPreAuthUrl
		{
			get
			{
				return this.ParsedParameters.IsPreAuthUrl;
			}
		}

		// Token: 0x17005D3F RID: 23871
		// (get) Token: 0x0601341B RID: 78875 RVA: 0x007653D4 File Offset: 0x007635D4
		internal bool IsForceDownloadUrl
		{
			get
			{
				return this.ParsedParameters.IsForceDownloadUrl;
			}
		}

		// Token: 0x17005D40 RID: 23872
		// (get) Token: 0x0601341C RID: 78876 RVA: 0x007653E1 File Offset: 0x007635E1
		internal SPSharingLinkObjectParam LinkTargetParam
		{
			get
			{
				if (!this.ParsedParameters.IsShareByLinkRequest)
				{
					ULS.SendTraceTag(23696513U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.UniqueId: Not share by link request.");
					throw new InvalidOperationException();
				}
				return this.ParsedParameters.LinkTarget;
			}
		}

		// Token: 0x17005D41 RID: 23873
		// (get) Token: 0x0601341D RID: 78877 RVA: 0x00765417 File Offset: 0x00763617
		internal SPSharingLinkObjectParam SharedObjectParam
		{
			get
			{
				if (!this.ParsedParameters.IsShareByLinkRequest)
				{
					ULS.SendTraceTag(35673473U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.UniqueId: Not share by link request.");
					throw new InvalidOperationException();
				}
				return this.ParsedParameters.SharedObject;
			}
		}

		// Token: 0x17005D42 RID: 23874
		// (get) Token: 0x0601341E RID: 78878 RVA: 0x0076544D File Offset: 0x0076364D
		internal bool HasParameterParsingError
		{
			get
			{
				return this.ParsedParameters.ParsingError != SPSharingLinkHandler.ErrorReason.Success;
			}
		}

		// Token: 0x17005D43 RID: 23875
		// (get) Token: 0x0601341F RID: 78879 RVA: 0x00765460 File Offset: 0x00763660
		internal bool IsFormsEnabledLink
		{
			get
			{
				return this.ParsedParameters.IsFormsEnabledLink;
			}
		}

		// Token: 0x17005D44 RID: 23876
		// (get) Token: 0x06013420 RID: 78880 RVA: 0x0076546D File Offset: 0x0076366D
		internal bool IsShareTokenEnabledLink
		{
			get
			{
				return this.ParsedParameters.IsShareTokenEnabledLink;
			}
		}

		// Token: 0x17005D45 RID: 23877
		// (get) Token: 0x06013421 RID: 78881
		internal abstract DateTime Expiration { get; }

		// Token: 0x17005D46 RID: 23878
		// (get) Token: 0x06013422 RID: 78882
		internal abstract object FileOrFolderObjectAsUser { get; }

		// Token: 0x17005D47 RID: 23879
		// (get) Token: 0x06013423 RID: 78883
		internal abstract bool IsAnonymousLink { get; }

		// Token: 0x17005D48 RID: 23880
		// (get) Token: 0x06013424 RID: 78884
		internal abstract bool IsDownloadSupported { get; }

		// Token: 0x17005D49 RID: 23881
		// (get) Token: 0x06013425 RID: 78885
		internal abstract bool IsReadWriteRequest { get; }

		// Token: 0x17005D4A RID: 23882
		// (get) Token: 0x06013426 RID: 78886
		internal abstract bool IsReviewLink { get; }

		// Token: 0x17005D4B RID: 23883
		// (get) Token: 0x06013427 RID: 78887
		internal abstract bool IsWOPISupported { get; }

		// Token: 0x17005D4C RID: 23884
		// (get) Token: 0x06013428 RID: 78888
		internal abstract SharingLinkKind LinkKind { get; }

		// Token: 0x17005D4D RID: 23885
		// (get) Token: 0x06013429 RID: 78889
		internal abstract SPShareByLinkHelper.SharingType NotValidatedSharingType { get; }

		// Token: 0x17005D4E RID: 23886
		// (get) Token: 0x0601342A RID: 78890
		internal abstract bool RequiresPassword { get; }

		// Token: 0x17005D4F RID: 23887
		// (get) Token: 0x0601342B RID: 78891
		internal abstract bool RequiresAdditionalInteraction { get; }

		// Token: 0x17005D50 RID: 23888
		// (get) Token: 0x0601342C RID: 78892
		internal abstract bool RestrictShareMembership { get; }

		// Token: 0x17005D51 RID: 23889
		// (get) Token: 0x0601342D RID: 78893
		internal abstract bool HasExternalGuestInvitees { get; }

		// Token: 0x17005D52 RID: 23890
		// (get) Token: 0x0601342E RID: 78894
		internal abstract Guid ShareId { get; }

		// Token: 0x17005D53 RID: 23891
		// (get) Token: 0x0601342F RID: 78895
		internal abstract SPWeb WebAsUser { get; }

		// Token: 0x17005D54 RID: 23892
		// (get) Token: 0x06013430 RID: 78896 RVA: 0x0076547A File Offset: 0x0076367A
		internal virtual string InvitationCheckedAddress
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17005D55 RID: 23893
		// (get) Token: 0x06013431 RID: 78897 RVA: 0x00765481 File Offset: 0x00763681
		internal bool HasExpiration
		{
			get
			{
				return this.Expiration != DateTime.MaxValue;
			}
		}

		// Token: 0x06013432 RID: 78898
		internal abstract bool EnsureCurrentUserAccessToItem(out bool userAddedToLinkGroup);

		// Token: 0x06013433 RID: 78899
		internal abstract bool ValidateForRedirect(SPShareByLinkHandlerExtendedParameters extendedParameters = null);

		// Token: 0x06013434 RID: 78900
		internal abstract bool ValidateForOpen(bool bypassWopiCheck = false);

		// Token: 0x06013435 RID: 78901
		internal abstract SPSharingLinkRedirectInfo PrepareRedirect();

		// Token: 0x06013436 RID: 78902 RVA: 0x00765493 File Offset: 0x00763693
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06013437 RID: 78903 RVA: 0x00765495 File Offset: 0x00763695
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x17005D56 RID: 23894
		// (get) Token: 0x06013438 RID: 78904 RVA: 0x007654A0 File Offset: 0x007636A0
		internal string ErrorMessage
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPSharingLinkHandler.ChangeSharingErrorMessagesKillswitchId, "2/2/2018", "Sharing_ChangeSharingErrorMessages"))
				{
					switch (this.Error)
					{
					case SPSharingLinkHandler.ErrorReason.NoGuestAccessToken:
					case SPSharingLinkHandler.ErrorReason.NoUniqueID:
					case SPSharingLinkHandler.ErrorReason.ExpirationParseError:
					case SPSharingLinkHandler.ErrorReason.PreauthParseError:
					case SPSharingLinkHandler.ErrorReason.NoValidTypeInUniqueID:
					case SPSharingLinkHandler.ErrorReason.UniqueIDTooSmall:
					case SPSharingLinkHandler.ErrorReason.NoReadWriteBit:
					case SPSharingLinkHandler.ErrorReason.NoValidGUID:
					case SPSharingLinkHandler.ErrorReason.SchemaRevisionParseError:
						return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ParseError", new object[0]);
					case SPSharingLinkHandler.ErrorReason.CSLDisabled:
					case SPSharingLinkHandler.ErrorReason.SharingDisabled:
					case SPSharingLinkHandler.ErrorReason.NoGuestUser:
					case SPSharingLinkHandler.ErrorReason.GuestUserInvalidPermissions:
					case SPSharingLinkHandler.ErrorReason.InvalidHash:
					case SPSharingLinkHandler.ErrorReason.AuthKeyDifferentFromActiveLink:
					case SPSharingLinkHandler.ErrorReason.NoValidLink:
					case SPSharingLinkHandler.ErrorReason.AnonymousLinkDoesNotHaveExpectedKind:
					case SPSharingLinkHandler.ErrorReason.InvalidShareToken:
						return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidToken", new object[0]);
					case SPSharingLinkHandler.ErrorReason.LinkExpired:
					case SPSharingLinkHandler.ErrorReason.FailedAdminRequiredExpiration:
						return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExpiredLinkWithTitle", new object[0]);
					case SPSharingLinkHandler.ErrorReason.ExternalUserAccessingCSL:
						return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExternalUserTitle", new object[0]);
					case SPSharingLinkHandler.ErrorReason.InvalidPassword:
						return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidPassword", new object[0]);
					case SPSharingLinkHandler.ErrorReason.SignedInUserInvitationValidationFailed:
						return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_AccountNotInvited", new object[] { this.InvitationCheckedAddress });
					case SPSharingLinkHandler.ErrorReason.SessionsOverQuota:
						return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_SessionsOverQuota", new object[0]);
					}
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_MissingFile", new object[0]);
				}
				switch (this.Error)
				{
				case SPSharingLinkHandler.ErrorReason.NoGuestAccessToken:
				case SPSharingLinkHandler.ErrorReason.NoUniqueID:
				case SPSharingLinkHandler.ErrorReason.ExpirationParseError:
				case SPSharingLinkHandler.ErrorReason.PreauthParseError:
				case SPSharingLinkHandler.ErrorReason.NoValidTypeInUniqueID:
				case SPSharingLinkHandler.ErrorReason.UniqueIDTooSmall:
				case SPSharingLinkHandler.ErrorReason.NoReadWriteBit:
				case SPSharingLinkHandler.ErrorReason.NoValidGUID:
				case SPSharingLinkHandler.ErrorReason.SchemaRevisionParseError:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ParseError", new object[0]);
				case SPSharingLinkHandler.ErrorReason.CSLDisabled:
				case SPSharingLinkHandler.ErrorReason.SharingDisabled:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_DisabledLink", new object[0]);
				case SPSharingLinkHandler.ErrorReason.NoGuestUser:
				case SPSharingLinkHandler.ErrorReason.GuestUserInvalidPermissions:
				case SPSharingLinkHandler.ErrorReason.InvalidHash:
				case SPSharingLinkHandler.ErrorReason.AuthKeyDifferentFromActiveLink:
				case SPSharingLinkHandler.ErrorReason.NoValidLink:
				case SPSharingLinkHandler.ErrorReason.AnonymousLinkDoesNotHaveExpectedKind:
				case SPSharingLinkHandler.ErrorReason.InvalidShareToken:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidToken", new object[0]);
				case SPSharingLinkHandler.ErrorReason.LinkExpired:
				case SPSharingLinkHandler.ErrorReason.FailedAdminRequiredExpiration:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExpiredLinkWithTitle", new object[0]);
				case SPSharingLinkHandler.ErrorReason.ExternalUserAccessingCSL:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExternalUserTitle", new object[0]);
				case SPSharingLinkHandler.ErrorReason.InvalidPassword:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidPassword", new object[0]);
				case SPSharingLinkHandler.ErrorReason.SignedInUserInvitationValidationFailed:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_AccountNotInvited", new object[] { this.InvitationCheckedAddress });
				case SPSharingLinkHandler.ErrorReason.SessionsOverQuota:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_SessionsOverQuota", new object[0]);
				}
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_MissingFile", new object[0]);
			}
		}

		// Token: 0x17005D57 RID: 23895
		// (get) Token: 0x06013439 RID: 78905 RVA: 0x007657B4 File Offset: 0x007639B4
		internal string ErrorTitle
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPSharingLinkHandler.ChangeSharingErrorMessagesKillswitchId, "2/2/2018", "Sharing_ChangeSharingErrorMessages"))
				{
					SPSharingLinkHandler.ErrorReason error = this.Error;
					switch (error)
					{
					case SPSharingLinkHandler.ErrorReason.CSLDisabled:
					case SPSharingLinkHandler.ErrorReason.SharingDisabled:
					case SPSharingLinkHandler.ErrorReason.NoGuestUser:
					case SPSharingLinkHandler.ErrorReason.GuestUserInvalidPermissions:
					case SPSharingLinkHandler.ErrorReason.InvalidHash:
					case SPSharingLinkHandler.ErrorReason.AuthKeyDifferentFromActiveLink:
					case SPSharingLinkHandler.ErrorReason.NoValidLink:
					case SPSharingLinkHandler.ErrorReason.AnonymousLinkDoesNotHaveExpectedKind:
					case SPSharingLinkHandler.ErrorReason.InvalidShareToken:
						return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_DeletedLinkTitle", new object[0]);
					case SPSharingLinkHandler.ErrorReason.LinkExpired:
					case SPSharingLinkHandler.ErrorReason.FailedAdminRequiredExpiration:
						return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExpiredLinkTitle", new object[0]);
					case SPSharingLinkHandler.ErrorReason.ItemIsNull:
					case SPSharingLinkHandler.ErrorReason.UnsupportedFolder:
					case SPSharingLinkHandler.ErrorReason.ItemNotFound:
						break;
					case SPSharingLinkHandler.ErrorReason.ExternalUserAccessingCSL:
						return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExternalUser", new object[0]);
					default:
						if (error == SPSharingLinkHandler.ErrorReason.SignedInUserInvitationValidationFailed)
						{
							return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_AccountNotInvitedTitle", new object[0]);
						}
						break;
					}
					return null;
				}
				SPSharingLinkHandler.ErrorReason error2 = this.Error;
				switch (error2)
				{
				case SPSharingLinkHandler.ErrorReason.CSLDisabled:
				case SPSharingLinkHandler.ErrorReason.SharingDisabled:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_DisabledLinkTitle", new object[0]);
				case SPSharingLinkHandler.ErrorReason.NoGuestUser:
				case SPSharingLinkHandler.ErrorReason.GuestUserInvalidPermissions:
				case SPSharingLinkHandler.ErrorReason.InvalidHash:
				case SPSharingLinkHandler.ErrorReason.AuthKeyDifferentFromActiveLink:
				case SPSharingLinkHandler.ErrorReason.NoValidLink:
				case SPSharingLinkHandler.ErrorReason.AnonymousLinkDoesNotHaveExpectedKind:
				case SPSharingLinkHandler.ErrorReason.InvalidShareToken:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_DeletedLinkTitle", new object[0]);
				case SPSharingLinkHandler.ErrorReason.LinkExpired:
				case SPSharingLinkHandler.ErrorReason.FailedAdminRequiredExpiration:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExpiredLinkTitle", new object[0]);
				case SPSharingLinkHandler.ErrorReason.ItemIsNull:
				case SPSharingLinkHandler.ErrorReason.UnsupportedFolder:
				case SPSharingLinkHandler.ErrorReason.ItemNotFound:
					break;
				case SPSharingLinkHandler.ErrorReason.ExternalUserAccessingCSL:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExternalUser", new object[0]);
				default:
					if (error2 == SPSharingLinkHandler.ErrorReason.SignedInUserInvitationValidationFailed)
					{
						return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_AccountNotInvitedTitle", new object[0]);
					}
					break;
				}
				return null;
			}
		}

		// Token: 0x17005D58 RID: 23896
		// (get) Token: 0x0601343A RID: 78906 RVA: 0x0076594C File Offset: 0x00763B4C
		internal Exception ErrorException
		{
			get
			{
				switch (this.Error)
				{
				case SPSharingLinkHandler.ErrorReason.Success:
					return null;
				case SPSharingLinkHandler.ErrorReason.NoGuestAccessToken:
				case SPSharingLinkHandler.ErrorReason.NoUniqueID:
				case SPSharingLinkHandler.ErrorReason.ExpirationParseError:
				case SPSharingLinkHandler.ErrorReason.PreauthParseError:
				case SPSharingLinkHandler.ErrorReason.NoValidTypeInUniqueID:
				case SPSharingLinkHandler.ErrorReason.UniqueIDTooSmall:
				case SPSharingLinkHandler.ErrorReason.NoReadWriteBit:
				case SPSharingLinkHandler.ErrorReason.NoValidGUID:
				case SPSharingLinkHandler.ErrorReason.SchemaRevisionParseError:
					return new FormatException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ParseError", new object[0]));
				case SPSharingLinkHandler.ErrorReason.CSLDisabled:
				case SPSharingLinkHandler.ErrorReason.SharingDisabled:
					return new FormatException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_DisabledLink", new object[0]));
				case SPSharingLinkHandler.ErrorReason.NoGuestUser:
				case SPSharingLinkHandler.ErrorReason.GuestUserInvalidPermissions:
				case SPSharingLinkHandler.ErrorReason.InvalidHash:
				case SPSharingLinkHandler.ErrorReason.AuthKeyDifferentFromActiveLink:
				case SPSharingLinkHandler.ErrorReason.NoValidLink:
				case SPSharingLinkHandler.ErrorReason.AnonymousLinkDoesNotHaveExpectedKind:
				case SPSharingLinkHandler.ErrorReason.InvalidShareToken:
					return new FormatException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidToken", new object[0]));
				case SPSharingLinkHandler.ErrorReason.LinkExpired:
				case SPSharingLinkHandler.ErrorReason.FailedAdminRequiredExpiration:
					return new FormatException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExpiredLinkWithTitle", new object[0]));
				case SPSharingLinkHandler.ErrorReason.ExternalUserAccessingCSL:
					return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExternalAccessDenied", new object[0]), -2130575119);
				case SPSharingLinkHandler.ErrorReason.InvalidPassword:
					return new SPException(SPResource.GetString("ShareByLink_InvalidPassword", new object[0]), -2130575130);
				case SPSharingLinkHandler.ErrorReason.InvalidValidationCode:
				case SPSharingLinkHandler.ErrorReason.TooManyCodeValidationAttempts:
				case SPSharingLinkHandler.ErrorReason.ExpiredValidationCode:
				case SPSharingLinkHandler.ErrorReason.RequiresValidationCode:
					return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidValidationCode", new object[0]), -2130575120);
				case SPSharingLinkHandler.ErrorReason.EmailInvitationValidationRequired:
					return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_EmailValidationRequired", new object[0]), -2130575122);
				case SPSharingLinkHandler.ErrorReason.EmailInvitationValidationFailed:
				case SPSharingLinkHandler.ErrorReason.SignedInUserInvitationValidationFailed:
					return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_NotInvited", new object[0]), -2130575123);
				case SPSharingLinkHandler.ErrorReason.SignInRequired:
				case SPSharingLinkHandler.ErrorReason.ExplicitEmailInvitationValidationFailed:
					return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_RequiresSignIn", new object[0]), -2130575121);
				case SPSharingLinkHandler.ErrorReason.SessionsOverQuota:
					return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_SessionsOverQuota", new object[0]));
				}
				return new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_MissingFile", new object[0]));
			}
		}

		// Token: 0x0400C926 RID: 51494
		private static readonly Guid ChangeSharingErrorMessagesKillswitchId = new Guid("B77C3AEB-216C-4BDC-A197-D6EAB29ADACC");

		// Token: 0x0400C927 RID: 51495
		private readonly HttpContext _context;

		// Token: 0x0400C928 RID: 51496
		private readonly SPSharingLinkParsedParameters _parsedParameters;

		// Token: 0x0400C929 RID: 51497
		private SPWeb _contextWeb;

		// Token: 0x02001E7C RID: 7804
		internal enum ErrorReason
		{
			// Token: 0x0400C92C RID: 51500
			Unknown,
			// Token: 0x0400C92D RID: 51501
			Success,
			// Token: 0x0400C92E RID: 51502
			NoGuestAccessToken,
			// Token: 0x0400C92F RID: 51503
			NoUniqueID,
			// Token: 0x0400C930 RID: 51504
			ExpirationParseError,
			// Token: 0x0400C931 RID: 51505
			PreauthParseError,
			// Token: 0x0400C932 RID: 51506
			NoValidTypeInUniqueID,
			// Token: 0x0400C933 RID: 51507
			UniqueIDTooSmall,
			// Token: 0x0400C934 RID: 51508
			NoReadWriteBit,
			// Token: 0x0400C935 RID: 51509
			NoValidGUID,
			// Token: 0x0400C936 RID: 51510
			NoContextWeb,
			// Token: 0x0400C937 RID: 51511
			CSLDisabled,
			// Token: 0x0400C938 RID: 51512
			SharingDisabled,
			// Token: 0x0400C939 RID: 51513
			NoGuestUser,
			// Token: 0x0400C93A RID: 51514
			GuestUserInvalidPermissions,
			// Token: 0x0400C93B RID: 51515
			LinkExpired,
			// Token: 0x0400C93C RID: 51516
			InvalidHash,
			// Token: 0x0400C93D RID: 51517
			AuthKeyDifferentFromActiveLink,
			// Token: 0x0400C93E RID: 51518
			NoValidLink,
			// Token: 0x0400C93F RID: 51519
			FailedAdminRequiredExpiration,
			// Token: 0x0400C940 RID: 51520
			AnonymousLinkDoesNotHaveExpectedKind,
			// Token: 0x0400C941 RID: 51521
			ItemIsNull,
			// Token: 0x0400C942 RID: 51522
			UnsupportedFolder,
			// Token: 0x0400C943 RID: 51523
			ExternalUserAccessingCSL,
			// Token: 0x0400C944 RID: 51524
			ItemNotFound,
			// Token: 0x0400C945 RID: 51525
			InvalidShareToken,
			// Token: 0x0400C946 RID: 51526
			EnsureUserAccessToItemFailed,
			// Token: 0x0400C947 RID: 51527
			EnsureUserAccessToItemDenied,
			// Token: 0x0400C948 RID: 51528
			SchemaRevisionParseError,
			// Token: 0x0400C949 RID: 51529
			GrantPermissionsToUserFailure,
			// Token: 0x0400C94A RID: 51530
			NotAuthenticated,
			// Token: 0x0400C94B RID: 51531
			InvalidPassword,
			// Token: 0x0400C94C RID: 51532
			InvalidValidationCode,
			// Token: 0x0400C94D RID: 51533
			TooManyCodeValidationAttempts,
			// Token: 0x0400C94E RID: 51534
			ExpiredValidationCode,
			// Token: 0x0400C94F RID: 51535
			EmailInvitationValidationRequired,
			// Token: 0x0400C950 RID: 51536
			EmailInvitationValidationFailed,
			// Token: 0x0400C951 RID: 51537
			SignedInUserInvitationValidationFailed,
			// Token: 0x0400C952 RID: 51538
			SignInRequired,
			// Token: 0x0400C953 RID: 51539
			EmailAuthGuestsDisabled,
			// Token: 0x0400C954 RID: 51540
			SessionsOverQuota,
			// Token: 0x0400C955 RID: 51541
			RequiresValidationCode,
			// Token: 0x0400C956 RID: 51542
			ExplicitEmailInvitationValidationFailed
		}

		// Token: 0x02001E7D RID: 7805
		private class MalformedLinkHandler : SPSharingLinkHandler
		{
			// Token: 0x0601343C RID: 78908 RVA: 0x00765B86 File Offset: 0x00763D86
			internal MalformedLinkHandler(HttpContext context, SPSharingLinkParsedParameters parsedParameters)
				: base(context, parsedParameters)
			{
				this.Error = parsedParameters.ParsingError;
			}

			// Token: 0x0601343D RID: 78909 RVA: 0x00765B9C File Offset: 0x00763D9C
			internal MalformedLinkHandler(HttpContext context, SPWeb contextWeb, SPSharingLinkParsedParameters parsedParameters)
				: base(context, contextWeb, parsedParameters)
			{
				this.Error = parsedParameters.ParsingError;
			}

			// Token: 0x17005D59 RID: 23897
			// (get) Token: 0x0601343E RID: 78910 RVA: 0x00765BB3 File Offset: 0x00763DB3
			internal override DateTime Expiration
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D5A RID: 23898
			// (get) Token: 0x0601343F RID: 78911 RVA: 0x00765BBB File Offset: 0x00763DBB
			internal override object FileOrFolderObjectAsUser
			{
				get
				{
					throw new InvalidOperationException("IsShareByLinkRequest is false");
				}
			}

			// Token: 0x17005D5B RID: 23899
			// (get) Token: 0x06013440 RID: 78912 RVA: 0x00765BC7 File Offset: 0x00763DC7
			internal override bool IsAnonymousLink
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D5C RID: 23900
			// (get) Token: 0x06013441 RID: 78913 RVA: 0x00765BCF File Offset: 0x00763DCF
			internal override bool IsDownloadSupported
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D5D RID: 23901
			// (get) Token: 0x06013442 RID: 78914 RVA: 0x00765BD7 File Offset: 0x00763DD7
			internal override bool IsReadWriteRequest
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D5E RID: 23902
			// (get) Token: 0x06013443 RID: 78915 RVA: 0x00765BDF File Offset: 0x00763DDF
			internal override bool IsReviewLink
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D5F RID: 23903
			// (get) Token: 0x06013444 RID: 78916 RVA: 0x00765BE7 File Offset: 0x00763DE7
			internal override bool IsWOPISupported
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D60 RID: 23904
			// (get) Token: 0x06013445 RID: 78917 RVA: 0x00765BEF File Offset: 0x00763DEF
			internal override SharingLinkKind LinkKind
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D61 RID: 23905
			// (get) Token: 0x06013446 RID: 78918 RVA: 0x00765BF7 File Offset: 0x00763DF7
			internal override SPShareByLinkHelper.SharingType NotValidatedSharingType
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D62 RID: 23906
			// (get) Token: 0x06013447 RID: 78919 RVA: 0x00765BFF File Offset: 0x00763DFF
			internal override bool RequiresAdditionalInteraction
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D63 RID: 23907
			// (get) Token: 0x06013448 RID: 78920 RVA: 0x00765C07 File Offset: 0x00763E07
			internal override bool RequiresPassword
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D64 RID: 23908
			// (get) Token: 0x06013449 RID: 78921 RVA: 0x00765C0F File Offset: 0x00763E0F
			internal override bool RestrictShareMembership
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D65 RID: 23909
			// (get) Token: 0x0601344A RID: 78922 RVA: 0x00765C17 File Offset: 0x00763E17
			internal override bool HasExternalGuestInvitees
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D66 RID: 23910
			// (get) Token: 0x0601344B RID: 78923 RVA: 0x00765C1F File Offset: 0x00763E1F
			internal override Guid ShareId
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D67 RID: 23911
			// (get) Token: 0x0601344C RID: 78924 RVA: 0x00765C27 File Offset: 0x00763E27
			internal override SPWeb WebAsUser
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x17005D68 RID: 23912
			// (get) Token: 0x0601344D RID: 78925 RVA: 0x00765C2F File Offset: 0x00763E2F
			internal override string InvitationCheckedAddress
			{
				get
				{
					throw this.InvalidOperationException;
				}
			}

			// Token: 0x0601344E RID: 78926 RVA: 0x00765C37 File Offset: 0x00763E37
			internal override bool EnsureCurrentUserAccessToItem(out bool userAddedToLinkGroup)
			{
				throw this.InvalidOperationException;
			}

			// Token: 0x0601344F RID: 78927 RVA: 0x00765C3F File Offset: 0x00763E3F
			internal override SPSharingLinkRedirectInfo PrepareRedirect()
			{
				throw this.InvalidOperationException;
			}

			// Token: 0x06013450 RID: 78928 RVA: 0x00765C47 File Offset: 0x00763E47
			internal override bool ValidateForOpen(bool bypassWopiCheck = false)
			{
				throw this.InvalidOperationException;
			}

			// Token: 0x06013451 RID: 78929 RVA: 0x00765C4F File Offset: 0x00763E4F
			internal override bool ValidateForRedirect(SPShareByLinkHandlerExtendedParameters extendedParameters = null)
			{
				throw this.InvalidOperationException;
			}

			// Token: 0x17005D69 RID: 23913
			// (get) Token: 0x06013452 RID: 78930 RVA: 0x00765C57 File Offset: 0x00763E57
			private InvalidOperationException InvalidOperationException
			{
				get
				{
					ULS.SendTraceTag(23909384U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "NonSharingLinkHandler: Not share by link request.");
					return new InvalidOperationException("IsShareByLinkRequest is false");
				}
			}
		}
	}
}
