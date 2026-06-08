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

namespace Microsoft.SharePoint.Sharing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class SPSharingLinkHandler : IDisposable
{
	internal enum ErrorReason
	{
		Unknown,
		Success,
		NoGuestAccessToken,
		NoUniqueID,
		ExpirationParseError,
		PreauthParseError,
		NoValidTypeInUniqueID,
		UniqueIDTooSmall,
		NoReadWriteBit,
		NoValidGUID,
		NoContextWeb,
		CSLDisabled,
		SharingDisabled,
		NoGuestUser,
		GuestUserInvalidPermissions,
		LinkExpired,
		InvalidHash,
		AuthKeyDifferentFromActiveLink,
		NoValidLink,
		FailedAdminRequiredExpiration,
		AnonymousLinkDoesNotHaveExpectedKind,
		ItemIsNull,
		UnsupportedFolder,
		ExternalUserAccessingCSL,
		ItemNotFound,
		InvalidShareToken,
		EnsureUserAccessToItemFailed,
		EnsureUserAccessToItemDenied,
		SchemaRevisionParseError,
		GrantPermissionsToUserFailure,
		NotAuthenticated,
		InvalidPassword,
		InvalidValidationCode,
		TooManyCodeValidationAttempts,
		ExpiredValidationCode,
		EmailInvitationValidationRequired,
		EmailInvitationValidationFailed,
		SignedInUserInvitationValidationFailed,
		SignInRequired,
		EmailAuthGuestsDisabled,
		SessionsOverQuota,
		RequiresValidationCode,
		ExplicitEmailInvitationValidationFailed
	}

	private class MalformedLinkHandler : SPSharingLinkHandler
	{
		internal override DateTime Expiration
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override object FileOrFolderObjectAsUser
		{
			get
			{
				throw new InvalidOperationException("IsShareByLinkRequest is false");
			}
		}

		internal override bool IsAnonymousLink
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override bool IsDownloadSupported
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override bool IsReadWriteRequest
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override bool IsReviewLink
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override bool IsWOPISupported
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override SharingLinkKind LinkKind
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override SPShareByLinkHelper.SharingType NotValidatedSharingType
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override bool RequiresAdditionalInteraction
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override bool RequiresPassword
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override bool RestrictShareMembership
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override bool HasExternalGuestInvitees
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override Guid ShareId
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override SPWeb WebAsUser
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		internal override string InvitationCheckedAddress
		{
			get
			{
				throw InvalidOperationException;
			}
		}

		private InvalidOperationException InvalidOperationException
		{
			get
			{
				ULS.SendTraceTag(23909384u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "NonSharingLinkHandler: Not share by link request.");
				return new InvalidOperationException("IsShareByLinkRequest is false");
			}
		}

		internal MalformedLinkHandler(HttpContext context, SPSharingLinkParsedParameters parsedParameters)
			: base(context, parsedParameters)
		{
			Error = parsedParameters.ParsingError;
		}

		internal MalformedLinkHandler(HttpContext context, SPWeb contextWeb, SPSharingLinkParsedParameters parsedParameters)
			: base(context, contextWeb, parsedParameters)
		{
			Error = parsedParameters.ParsingError;
		}

		internal override bool EnsureCurrentUserAccessToItem(out bool userAddedToLinkGroup)
		{
			throw InvalidOperationException;
		}

		internal override SPSharingLinkRedirectInfo PrepareRedirect()
		{
			throw InvalidOperationException;
		}

		internal override bool ValidateForOpen(bool bypassWopiCheck = false)
		{
			throw InvalidOperationException;
		}

		internal override bool ValidateForRedirect(SPShareByLinkHandlerExtendedParameters extendedParameters = null)
		{
			throw InvalidOperationException;
		}
	}

	private static readonly Guid ChangeSharingErrorMessagesKillswitchId = new Guid("B77C3AEB-216C-4BDC-A197-D6EAB29ADACC");

	private readonly HttpContext _context;

	private readonly SPSharingLinkParsedParameters _parsedParameters;

	private SPWeb _contextWeb;

	internal HttpContext Context => _context;

	protected SPWeb ContextWeb
	{
		get
		{
			if (_contextWeb == null && _context != null)
			{
				_contextWeb = SPControl.GetContextWeb(_context);
			}
			return _contextWeb;
		}
	}

	protected SPSharingLinkParsedParameters ParsedParameters => _parsedParameters;

	protected internal virtual ErrorReason Error { get; protected set; }

	internal string EmailAddress => ParsedParameters.EmailAddress;

	internal bool IsShareByLinkRequest => ParsedParameters.IsShareByLinkRequest;

	internal bool IsPreAuthUrl => ParsedParameters.IsPreAuthUrl;

	internal bool IsForceDownloadUrl => ParsedParameters.IsForceDownloadUrl;

	internal SPSharingLinkObjectParam LinkTargetParam
	{
		get
		{
			if (!ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(23696513u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.UniqueId: Not share by link request.");
				throw new InvalidOperationException();
			}
			return ParsedParameters.LinkTarget;
		}
	}

	internal SPSharingLinkObjectParam SharedObjectParam
	{
		get
		{
			if (!ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(35673473u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.UniqueId: Not share by link request.");
				throw new InvalidOperationException();
			}
			return ParsedParameters.SharedObject;
		}
	}

	internal bool HasParameterParsingError => ParsedParameters.ParsingError != ErrorReason.Success;

	internal bool IsFormsEnabledLink => ParsedParameters.IsFormsEnabledLink;

	internal bool IsShareTokenEnabledLink => ParsedParameters.IsShareTokenEnabledLink;

	internal abstract DateTime Expiration { get; }

	internal abstract object FileOrFolderObjectAsUser { get; }

	internal abstract bool IsAnonymousLink { get; }

	internal abstract bool IsDownloadSupported { get; }

	internal abstract bool IsReadWriteRequest { get; }

	internal abstract bool IsReviewLink { get; }

	internal abstract bool IsWOPISupported { get; }

	internal abstract SharingLinkKind LinkKind { get; }

	internal abstract SPShareByLinkHelper.SharingType NotValidatedSharingType { get; }

	internal abstract bool RequiresPassword { get; }

	internal abstract bool RequiresAdditionalInteraction { get; }

	internal abstract bool RestrictShareMembership { get; }

	internal abstract bool HasExternalGuestInvitees { get; }

	internal abstract Guid ShareId { get; }

	internal abstract SPWeb WebAsUser { get; }

	internal virtual string InvitationCheckedAddress => string.Empty;

	internal bool HasExpiration => Expiration != DateTime.MaxValue;

	internal string ErrorMessage
	{
		get
		{
			if (SPKillSwitch.IsActivated(ChangeSharingErrorMessagesKillswitchId, "2/2/2018", "Sharing_ChangeSharingErrorMessages"))
			{
				switch (Error)
				{
				case ErrorReason.NoGuestAccessToken:
				case ErrorReason.NoUniqueID:
				case ErrorReason.ExpirationParseError:
				case ErrorReason.PreauthParseError:
				case ErrorReason.NoValidTypeInUniqueID:
				case ErrorReason.UniqueIDTooSmall:
				case ErrorReason.NoReadWriteBit:
				case ErrorReason.NoValidGUID:
				case ErrorReason.SchemaRevisionParseError:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ParseError");
				case ErrorReason.CSLDisabled:
				case ErrorReason.SharingDisabled:
				case ErrorReason.NoGuestUser:
				case ErrorReason.GuestUserInvalidPermissions:
				case ErrorReason.InvalidHash:
				case ErrorReason.AuthKeyDifferentFromActiveLink:
				case ErrorReason.NoValidLink:
				case ErrorReason.AnonymousLinkDoesNotHaveExpectedKind:
				case ErrorReason.InvalidShareToken:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidToken");
				case ErrorReason.LinkExpired:
				case ErrorReason.FailedAdminRequiredExpiration:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExpiredLinkWithTitle");
				case ErrorReason.ExternalUserAccessingCSL:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExternalUserTitle");
				case ErrorReason.InvalidPassword:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidPassword");
				case ErrorReason.SignedInUserInvitationValidationFailed:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_AccountNotInvited", InvitationCheckedAddress);
				case ErrorReason.SessionsOverQuota:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_SessionsOverQuota");
				default:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_MissingFile");
				}
			}
			switch (Error)
			{
			case ErrorReason.NoGuestAccessToken:
			case ErrorReason.NoUniqueID:
			case ErrorReason.ExpirationParseError:
			case ErrorReason.PreauthParseError:
			case ErrorReason.NoValidTypeInUniqueID:
			case ErrorReason.UniqueIDTooSmall:
			case ErrorReason.NoReadWriteBit:
			case ErrorReason.NoValidGUID:
			case ErrorReason.SchemaRevisionParseError:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ParseError");
			case ErrorReason.NoGuestUser:
			case ErrorReason.GuestUserInvalidPermissions:
			case ErrorReason.InvalidHash:
			case ErrorReason.AuthKeyDifferentFromActiveLink:
			case ErrorReason.NoValidLink:
			case ErrorReason.AnonymousLinkDoesNotHaveExpectedKind:
			case ErrorReason.InvalidShareToken:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidToken");
			case ErrorReason.CSLDisabled:
			case ErrorReason.SharingDisabled:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_DisabledLink");
			case ErrorReason.LinkExpired:
			case ErrorReason.FailedAdminRequiredExpiration:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExpiredLinkWithTitle");
			case ErrorReason.ExternalUserAccessingCSL:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExternalUserTitle");
			case ErrorReason.InvalidPassword:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidPassword");
			case ErrorReason.SignedInUserInvitationValidationFailed:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_AccountNotInvited", InvitationCheckedAddress);
			case ErrorReason.SessionsOverQuota:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_SessionsOverQuota");
			default:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_MissingFile");
			}
		}
	}

	internal string ErrorTitle
	{
		get
		{
			if (SPKillSwitch.IsActivated(ChangeSharingErrorMessagesKillswitchId, "2/2/2018", "Sharing_ChangeSharingErrorMessages"))
			{
				switch (Error)
				{
				case ErrorReason.CSLDisabled:
				case ErrorReason.SharingDisabled:
				case ErrorReason.NoGuestUser:
				case ErrorReason.GuestUserInvalidPermissions:
				case ErrorReason.InvalidHash:
				case ErrorReason.AuthKeyDifferentFromActiveLink:
				case ErrorReason.NoValidLink:
				case ErrorReason.AnonymousLinkDoesNotHaveExpectedKind:
				case ErrorReason.InvalidShareToken:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_DeletedLinkTitle");
				case ErrorReason.LinkExpired:
				case ErrorReason.FailedAdminRequiredExpiration:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExpiredLinkTitle");
				case ErrorReason.SignedInUserInvitationValidationFailed:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_AccountNotInvitedTitle");
				case ErrorReason.ExternalUserAccessingCSL:
					return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExternalUser");
				default:
					return null;
				}
			}
			switch (Error)
			{
			case ErrorReason.NoGuestUser:
			case ErrorReason.GuestUserInvalidPermissions:
			case ErrorReason.InvalidHash:
			case ErrorReason.AuthKeyDifferentFromActiveLink:
			case ErrorReason.NoValidLink:
			case ErrorReason.AnonymousLinkDoesNotHaveExpectedKind:
			case ErrorReason.InvalidShareToken:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_DeletedLinkTitle");
			case ErrorReason.CSLDisabled:
			case ErrorReason.SharingDisabled:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_DisabledLinkTitle");
			case ErrorReason.LinkExpired:
			case ErrorReason.FailedAdminRequiredExpiration:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExpiredLinkTitle");
			case ErrorReason.SignedInUserInvitationValidationFailed:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_AccountNotInvitedTitle");
			case ErrorReason.ExternalUserAccessingCSL:
				return SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExternalUser");
			default:
				return null;
			}
		}
	}

	internal Exception ErrorException
	{
		get
		{
			switch (Error)
			{
			case ErrorReason.Success:
				return null;
			case ErrorReason.NoGuestAccessToken:
			case ErrorReason.NoUniqueID:
			case ErrorReason.ExpirationParseError:
			case ErrorReason.PreauthParseError:
			case ErrorReason.NoValidTypeInUniqueID:
			case ErrorReason.UniqueIDTooSmall:
			case ErrorReason.NoReadWriteBit:
			case ErrorReason.NoValidGUID:
			case ErrorReason.SchemaRevisionParseError:
				return new FormatException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ParseError"));
			case ErrorReason.NoGuestUser:
			case ErrorReason.GuestUserInvalidPermissions:
			case ErrorReason.InvalidHash:
			case ErrorReason.AuthKeyDifferentFromActiveLink:
			case ErrorReason.NoValidLink:
			case ErrorReason.AnonymousLinkDoesNotHaveExpectedKind:
			case ErrorReason.InvalidShareToken:
				return new FormatException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidToken"));
			case ErrorReason.CSLDisabled:
			case ErrorReason.SharingDisabled:
				return new FormatException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_DisabledLink"));
			case ErrorReason.LinkExpired:
			case ErrorReason.FailedAdminRequiredExpiration:
				return new FormatException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExpiredLinkWithTitle"));
			case ErrorReason.InvalidPassword:
				return new SPException(SPResource.GetString("ShareByLink_InvalidPassword"), -2130575130);
			case ErrorReason.EmailInvitationValidationRequired:
				return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_EmailValidationRequired"), -2130575122);
			case ErrorReason.EmailInvitationValidationFailed:
			case ErrorReason.SignedInUserInvitationValidationFailed:
				return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_NotInvited"), -2130575123);
			case ErrorReason.SignInRequired:
			case ErrorReason.ExplicitEmailInvitationValidationFailed:
				return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_RequiresSignIn"), -2130575121);
			case ErrorReason.InvalidValidationCode:
			case ErrorReason.TooManyCodeValidationAttempts:
			case ErrorReason.ExpiredValidationCode:
			case ErrorReason.RequiresValidationCode:
				return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_InvalidValidationCode"), -2130575120);
			case ErrorReason.ExternalUserAccessingCSL:
				return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ExternalAccessDenied"), -2130575119);
			case ErrorReason.SessionsOverQuota:
				return new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_SessionsOverQuota"));
			default:
				return new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_MissingFile"));
			}
		}
	}

	protected SPSharingLinkHandler(HttpContext context, SPSharingLinkParsedParameters parsedParameters)
	{
		_context = context;
		_parsedParameters = parsedParameters;
	}

	protected SPSharingLinkHandler(HttpContext context, SPWeb contextWeb, SPSharingLinkParsedParameters parsedParameters)
		: this(context, parsedParameters)
	{
		_contextWeb = contextWeb;
	}

	internal static SPSharingLinkHandler Create(HttpContext context)
	{
		SPSharingLinkParsedParameters sPSharingLinkParsedParameters = new SPSharingLinkParsedParameters();
		sPSharingLinkParsedParameters.ParseFrom(context);
		ThrowOnPreAuthUrl(sPSharingLinkParsedParameters);
		if (!sPSharingLinkParsedParameters.IsShareByLinkRequest || sPSharingLinkParsedParameters.ParsingError != ErrorReason.Success)
		{
			return new MalformedLinkHandler(context, sPSharingLinkParsedParameters);
		}
		if (sPSharingLinkParsedParameters.IsFormsEnabledLink)
		{
			return new SPFormsLinkHandler(context, sPSharingLinkParsedParameters);
		}
		return new SPShareByLinkHandler(context, sPSharingLinkParsedParameters);
	}

	internal static SPSharingLinkHandler Create(Uri url, SPWeb contextWeb)
	{
		SPSharingLinkParsedParameters sPSharingLinkParsedParameters = new SPSharingLinkParsedParameters();
		sPSharingLinkParsedParameters.ParseFrom(url);
		ThrowOnPreAuthUrl(sPSharingLinkParsedParameters);
		HttpContext context = ((SPContext.Current != null) ? SPContext.Current.HttpRequestContext : null);
		if (!sPSharingLinkParsedParameters.IsShareByLinkRequest)
		{
			return new MalformedLinkHandler(context, contextWeb, sPSharingLinkParsedParameters);
		}
		if (sPSharingLinkParsedParameters.IsFormsEnabledLink)
		{
			return new SPFormsLinkHandler(context, contextWeb, sPSharingLinkParsedParameters);
		}
		return new SPShareByLinkHandler(context, contextWeb, sPSharingLinkParsedParameters);
	}

	private static void ThrowOnPreAuthUrl(SPSharingLinkParsedParameters parsedParameters)
	{
		if (parsedParameters.IsPreAuthUrl)
		{
			ULS.SendTraceTag(23876304u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PreAuthUrl is not supported.");
			throw new NotImplementedException("PreAuthorized urls not implemented.");
		}
	}

	internal abstract bool EnsureCurrentUserAccessToItem(out bool userAddedToLinkGroup);

	internal abstract bool ValidateForRedirect(SPShareByLinkHandlerExtendedParameters extendedParameters = null);

	internal abstract bool ValidateForOpen(bool bypassWopiCheck = false);

	internal abstract SPSharingLinkRedirectInfo PrepareRedirect();

	protected virtual void Dispose(bool disposing)
	{
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}
}
