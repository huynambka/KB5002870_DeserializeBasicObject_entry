using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing.Internal
{
	// Token: 0x02001EA3 RID: 7843
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPShareByLinkHandler : SPSharingLinkHandler
	{
		// Token: 0x17005E18 RID: 24088
		// (get) Token: 0x0601361A RID: 79386 RVA: 0x0077261E File Offset: 0x0077081E
		internal override SPWeb WebAsUser
		{
			get
			{
				if (!this.m_isValidated || this.m_guestUserTargetWeb == null)
				{
					ULS.SendTraceTag(21591255U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.WebAsUser: Not valid for use.");
					throw new InvalidOperationException();
				}
				return this.m_guestUserTargetWeb;
			}
		}

		// Token: 0x17005E19 RID: 24089
		// (get) Token: 0x0601361B RID: 79387 RVA: 0x00772652 File Offset: 0x00770852
		// (set) Token: 0x0601361C RID: 79388 RVA: 0x0077265F File Offset: 0x0077085F
		protected internal override SPSharingLinkHandler.ErrorReason Error
		{
			get
			{
				return this.m_shareHandler.Error;
			}
			protected set
			{
				this.m_shareHandler.Error = value;
			}
		}

		// Token: 0x17005E1A RID: 24090
		// (get) Token: 0x0601361D RID: 79389 RVA: 0x0077266D File Offset: 0x0077086D
		internal override bool IsWOPISupported
		{
			get
			{
				if (!this.m_isValidated)
				{
					ULS.SendTraceTag(21591256U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.IsWOPISupported: Not valid for use.");
					throw new InvalidOperationException();
				}
				return this.m_isWopiSupported;
			}
		}

		// Token: 0x17005E1B RID: 24091
		// (get) Token: 0x0601361E RID: 79390 RVA: 0x00772699 File Offset: 0x00770899
		internal override bool IsDownloadSupported
		{
			get
			{
				if (!this.m_isValidated)
				{
					ULS.SendTraceTag(21591257U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.IsDownloadSupported: Not valid for use.");
					throw new InvalidOperationException();
				}
				return true;
			}
		}

		// Token: 0x17005E1C RID: 24092
		// (get) Token: 0x0601361F RID: 79391 RVA: 0x007726C0 File Offset: 0x007708C0
		internal override object FileOrFolderObjectAsUser
		{
			get
			{
				if (!this.m_isValidated)
				{
					ULS.SendTraceTag(21591261U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.FileOrFolderObjectAsUser: Not valid for use.");
					throw new InvalidOperationException();
				}
				if (base.LinkTargetParam.IsFolder)
				{
					return this.LinkTarget as SPFolder;
				}
				return this.LinkTarget as SPFile;
			}
		}

		// Token: 0x17005E1D RID: 24093
		// (get) Token: 0x06013620 RID: 79392 RVA: 0x00772715 File Offset: 0x00770915
		internal string LinkTargetName
		{
			get
			{
				if (this.LinkTarget != null && this.LinkTarget.Item != null)
				{
					return this.LinkTarget.Item.Name;
				}
				return string.Empty;
			}
		}

		// Token: 0x17005E1E RID: 24094
		// (get) Token: 0x06013621 RID: 79393 RVA: 0x00772742 File Offset: 0x00770942
		internal string LinkTargetProgId
		{
			get
			{
				if (this.LinkTarget != null && this.LinkTarget.Item != null)
				{
					return this.LinkTarget.Item.ProgId;
				}
				return string.Empty;
			}
		}

		// Token: 0x17005E1F RID: 24095
		// (get) Token: 0x06013622 RID: 79394 RVA: 0x00772770 File Offset: 0x00770970
		internal bool IsMySiteDocumentLibrary
		{
			get
			{
				return this.LinkTarget != null && this.LinkTarget.Item != null && this.LinkTarget.Item.ParentList != null && this.LinkTarget.Item.ParentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary;
			}
		}

		// Token: 0x17005E20 RID: 24096
		// (get) Token: 0x06013623 RID: 79395 RVA: 0x007727C2 File Offset: 0x007709C2
		internal string AccountShouldSignInAs
		{
			get
			{
				return this.m_shareHandler.AccountShouldSignInAs;
			}
		}

		// Token: 0x17005E21 RID: 24097
		// (get) Token: 0x06013624 RID: 79396 RVA: 0x007727CF File Offset: 0x007709CF
		internal bool AuthenticateAsEmailAuth
		{
			get
			{
				return this.m_shareHandler.AuthenticateAsEmailAuth;
			}
		}

		// Token: 0x17005E22 RID: 24098
		// (get) Token: 0x06013625 RID: 79397 RVA: 0x007727DC File Offset: 0x007709DC
		internal override DateTime Expiration
		{
			get
			{
				return this.m_shareHandler.Expiration;
			}
		}

		// Token: 0x17005E23 RID: 24099
		// (get) Token: 0x06013626 RID: 79398 RVA: 0x007727E9 File Offset: 0x007709E9
		internal override bool IsAnonymousLink
		{
			get
			{
				return this.m_shareHandler.IsAnonymousLink;
			}
		}

		// Token: 0x17005E24 RID: 24100
		// (get) Token: 0x06013627 RID: 79399 RVA: 0x007727F6 File Offset: 0x007709F6
		internal override bool IsReadWriteRequest
		{
			get
			{
				return this.m_shareHandler.IsReadWriteRequest;
			}
		}

		// Token: 0x17005E25 RID: 24101
		// (get) Token: 0x06013628 RID: 79400 RVA: 0x00772803 File Offset: 0x00770A03
		internal override bool IsReviewLink
		{
			get
			{
				return this.m_shareHandler.IsReviewLink;
			}
		}

		// Token: 0x17005E26 RID: 24102
		// (get) Token: 0x06013629 RID: 79401 RVA: 0x00772810 File Offset: 0x00770A10
		internal override SharingLinkKind LinkKind
		{
			get
			{
				return this.m_shareHandler.LinkKind;
			}
		}

		// Token: 0x17005E27 RID: 24103
		// (get) Token: 0x0601362A RID: 79402 RVA: 0x0077281D File Offset: 0x00770A1D
		internal override SPShareByLinkHelper.SharingType NotValidatedSharingType
		{
			get
			{
				return this.m_shareHandler.NotValidatedSharingType;
			}
		}

		// Token: 0x17005E28 RID: 24104
		// (get) Token: 0x0601362B RID: 79403 RVA: 0x0077282A File Offset: 0x00770A2A
		internal override bool RequiresPassword
		{
			get
			{
				return this.m_shareHandler.RequiresPassword;
			}
		}

		// Token: 0x17005E29 RID: 24105
		// (get) Token: 0x0601362C RID: 79404 RVA: 0x00772837 File Offset: 0x00770A37
		internal override bool RequiresAdditionalInteraction
		{
			get
			{
				return this.m_shareHandler.RequiresAdditionalInteraction;
			}
		}

		// Token: 0x17005E2A RID: 24106
		// (get) Token: 0x0601362D RID: 79405 RVA: 0x00772844 File Offset: 0x00770A44
		internal override bool RestrictShareMembership
		{
			get
			{
				return this.m_shareHandler.RestrictShareMembership;
			}
		}

		// Token: 0x17005E2B RID: 24107
		// (get) Token: 0x0601362E RID: 79406 RVA: 0x00772851 File Offset: 0x00770A51
		internal override bool HasExternalGuestInvitees
		{
			get
			{
				return this.m_shareHandler.HasExternalGuestInvitees;
			}
		}

		// Token: 0x17005E2C RID: 24108
		// (get) Token: 0x0601362F RID: 79407 RVA: 0x0077285E File Offset: 0x00770A5E
		internal override Guid ShareId
		{
			get
			{
				return this.m_shareHandler.ShareId;
			}
		}

		// Token: 0x17005E2D RID: 24109
		// (get) Token: 0x06013630 RID: 79408 RVA: 0x0077286B File Offset: 0x00770A6B
		internal override string InvitationCheckedAddress
		{
			get
			{
				return this.m_shareHandler.InvitationCheckedAddress;
			}
		}

		// Token: 0x17005E2E RID: 24110
		// (get) Token: 0x06013631 RID: 79409 RVA: 0x00772878 File Offset: 0x00770A78
		private SPShare ActiveShare
		{
			get
			{
				return this.m_shareHandler.ActiveShare;
			}
		}

		// Token: 0x17005E2F RID: 24111
		// (get) Token: 0x06013632 RID: 79410 RVA: 0x00772885 File Offset: 0x00770A85
		private bool IsDeepLink
		{
			get
			{
				return SPShareByLinkHelper.SharingLinkSupportsDeepLinkFlightEnabled() && base.SharedObjectParam.IsFolder && !base.LinkTargetParam.Equals(base.SharedObjectParam) && !this.m_shareHandler.IsNonLinkClaimAnonymousLink;
			}
		}

		// Token: 0x17005E30 RID: 24112
		// (get) Token: 0x06013633 RID: 79411 RVA: 0x007728C0 File Offset: 0x00770AC0
		private bool IsPreviewerFlightEnabled
		{
			get
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext == null)
				{
					return false;
				}
				if (this.m_isWopiSupported)
				{
					return this.RedirectToPreviewerForWopiFiles();
				}
				bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.CSLsRedirectToPreviewer);
				bool flag2 = VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.NewLinksGoToPreviewer) && this.ActiveShare.RedirectToModernPreviewer;
				return flag || flag2;
			}
		}

		// Token: 0x17005E31 RID: 24113
		// (get) Token: 0x06013634 RID: 79412 RVA: 0x00772915 File Offset: 0x00770B15
		private bool IsVisioWebAccessSuported
		{
			get
			{
				return this.m_isVisioWebAccessSupported;
			}
		}

		// Token: 0x17005E32 RID: 24114
		// (get) Token: 0x06013635 RID: 79413 RVA: 0x0077291D File Offset: 0x00770B1D
		private Uri LinkingUri
		{
			get
			{
				return this.LinkTargetItem.File.LinkingUri;
			}
		}

		// Token: 0x17005E33 RID: 24115
		// (get) Token: 0x06013636 RID: 79414 RVA: 0x0077292F File Offset: 0x00770B2F
		private ISPShareableByLinkObject LinkTarget
		{
			get
			{
				return this.m_linkTarget;
			}
		}

		// Token: 0x17005E34 RID: 24116
		// (get) Token: 0x06013637 RID: 79415 RVA: 0x00772937 File Offset: 0x00770B37
		private SPListItem LinkTargetItem
		{
			get
			{
				if (this.LinkTarget != null)
				{
					return this.LinkTarget.Item;
				}
				ULS.SendTraceTag(25002591U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.LinkTargetItem: called when this.LinkTarget is null.");
				return null;
			}
		}

		// Token: 0x17005E35 RID: 24117
		// (get) Token: 0x06013638 RID: 79416 RVA: 0x00772964 File Offset: 0x00770B64
		private Uri PreviewerUrl
		{
			get
			{
				if (!this.m_isValidated)
				{
					ULS.SendTraceTag(21591266U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.PreviewerUrl: Not valid for use.");
					throw new InvalidOperationException();
				}
				if (this.m_previewerUrl == null)
				{
					this.m_previewerUrl = SPSharingUtility.PreviewerUrlForItem(this.LinkTarget.Item);
					this.m_previewerUrl = this.AppendWacDataList(this.m_previewerUrl);
				}
				return this.m_previewerUrl;
			}
		}

		// Token: 0x17005E36 RID: 24118
		// (get) Token: 0x06013639 RID: 79417 RVA: 0x007729D1 File Offset: 0x00770BD1
		private Uri RedirectUrl
		{
			get
			{
				if (!this.m_isValidated)
				{
					ULS.SendTraceTag(21591265U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.RedirectUrl: Not valid for use.");
					throw new InvalidOperationException();
				}
				return this.m_redirectLink;
			}
		}

		// Token: 0x17005E37 RID: 24119
		// (get) Token: 0x0601363A RID: 79418 RVA: 0x00772A00 File Offset: 0x00770C00
		private bool ShouldUsePreviewerUrl
		{
			get
			{
				if (!this.m_isValidated)
				{
					ULS.SendTraceTag(22053833U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.UsePreviewerUrl: Not valid for use.");
					throw new InvalidOperationException();
				}
				return !this.UseUnifiedAppUrl && this.IsPreviewerFlightEnabled && !base.ParsedParameters.IsForceDownloadUrl && !base.LinkTargetParam.IsFolder && this.m_hasFullGuestUserPermissions && this.PreviewerUrl != null;
			}
		}

		// Token: 0x17005E38 RID: 24120
		// (get) Token: 0x0601363B RID: 79419 RVA: 0x00772A74 File Offset: 0x00770C74
		private bool UseUnifiedAppUrl
		{
			get
			{
				string text = Path.GetExtension(this.LinkTargetItem.Url).TrimStart(new char[] { '.' });
				return SPWOPIHost.ToDocAspxKillSwitchCheck(null, text, this.LinkTargetItem.ProgId, true) || SPWOPIHost.UnifiedAppEnabled(text, this.LinkTargetItem.ProgId, SPWOPIHost.UnifiedAppAction(this.LinkTargetItem, (this.WopiAction == SPWOPIAction.Default) ? SPWOPIAction.Edit : this.WopiAction));
			}
		}

		// Token: 0x17005E39 RID: 24121
		// (get) Token: 0x0601363C RID: 79420 RVA: 0x00772AEC File Offset: 0x00770CEC
		private Uri UnifiedAppUrl
		{
			get
			{
				if (!this.m_isValidated)
				{
					ULS.SendTraceTag(25010585U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.UnifiedAppUrl: Not valid for use.");
					throw new InvalidOperationException();
				}
				if (this.m_unifiedAppUrl == null)
				{
					if (!SPWOPIHost.TryGetDocAspxUri(this.LinkTargetItem, SPWOPIHost.UnifiedAppAction(this.LinkTargetItem, this.WopiAction), out this.m_unifiedAppUrl))
					{
						ULS.SendTraceTag(25010586U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.UnifiedAppUrl: Failed to generate Unified App Url");
					}
					this.m_unifiedAppUrl = this.AppendWacDataList(this.m_unifiedAppUrl);
				}
				return this.m_unifiedAppUrl;
			}
		}

		// Token: 0x17005E3A RID: 24122
		// (get) Token: 0x0601363D RID: 79421 RVA: 0x00772B7D File Offset: 0x00770D7D
		private SPWOPIAction WopiAction
		{
			get
			{
				if (!this.m_isValidated)
				{
					ULS.SendTraceTag(21591260U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.WopiAction: Not valid for use.");
					throw new InvalidOperationException();
				}
				return this.m_wopiAction;
			}
		}

		// Token: 0x0601363E RID: 79422 RVA: 0x00772BA9 File Offset: 0x00770DA9
		internal SPShareByLinkHandler(HttpContext context, SPSharingLinkParsedParameters parsedParameters)
			: base(context, parsedParameters)
		{
			if (parsedParameters.IsFormsEnabledLink || parsedParameters.IsPreAuthUrl)
			{
				throw new InvalidOperationException("SPShareByLinkHandler does not support Forms link, nor PreAuthUrl.");
			}
			this.ResetFlags();
			this.Initialize();
		}

		// Token: 0x0601363F RID: 79423 RVA: 0x00772BDB File Offset: 0x00770DDB
		internal SPShareByLinkHandler(HttpContext context, SPWeb contextWeb, SPSharingLinkParsedParameters parsedParameters)
			: base(context, contextWeb, parsedParameters)
		{
			if (parsedParameters.IsFormsEnabledLink || parsedParameters.IsPreAuthUrl)
			{
				throw new InvalidOperationException("SPShareByLinkHandler does not support Forms link, nor PreAuthUrl.");
			}
			this.ResetFlags();
			this.Initialize();
		}

		// Token: 0x06013640 RID: 79424 RVA: 0x00772C10 File Offset: 0x00770E10
		private void ResetFlags()
		{
			this.m_isValidated = false;
			this.m_isWopiSupported = false;
			this.m_isVisioWebAccessSupported = false;
			this.m_redirectLink = null;
			this.m_previewerUrl = null;
			this.m_linkTarget = null;
			if (this.m_guestUserSite != null)
			{
				this.m_guestUserSite.Close();
				this.m_guestUserSite = null;
			}
			this.m_guestUserTargetWeb = null;
			if (this.m_adminSite != null)
			{
				this.m_adminSite.Close();
				this.m_adminSite = null;
			}
			this.m_adminWeb = null;
			this.m_hasFullGuestUserPermissions = false;
		}

		// Token: 0x06013641 RID: 79425 RVA: 0x00772C90 File Offset: 0x00770E90
		private bool Initialize()
		{
			this.m_shareHandler = new SPShareByLinkHandler.SPShareHandler(base.ContextWeb, base.ParsedParameters);
			return true;
		}

		// Token: 0x06013642 RID: 79426 RVA: 0x00772CAA File Offset: 0x00770EAA
		protected override void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				if (disposing)
				{
					this.ResetFlags();
				}
				this.disposedValue = true;
			}
		}

		// Token: 0x06013643 RID: 79427 RVA: 0x00772CC4 File Offset: 0x00770EC4
		internal override bool ValidateForRedirect(SPShareByLinkHandlerExtendedParameters extendedParameters = null)
		{
			ULS.SendTraceTag(21591298U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateForRedirect: Redirect scenario validation.");
			if (!base.ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(20256836U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForRedirect: Not a valid share by link request.");
				return false;
			}
			if (base.ContextWeb == null)
			{
				ULS.SendTraceTag(20256837U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateForRedirect: No context web.");
				this.Error = SPSharingLinkHandler.ErrorReason.NoContextWeb;
				return false;
			}
			string url = base.ContextWeb.Site.Url;
			Guid id = base.ContextWeb.ID;
			if (this.m_adminSite == null)
			{
				using (SPSecurity.CreateAppPrincipalSuppressionScope())
				{
					this.m_adminSite = new SPSite(url, SPUserToken.SystemAccount);
					this.m_adminWeb = this.m_adminSite.OpenWeb(id);
				}
			}
			return this.m_isValidated = this.ValidateForRedirect(this.m_adminWeb, extendedParameters);
		}

		// Token: 0x06013644 RID: 79428 RVA: 0x00772DBC File Offset: 0x00770FBC
		private bool ValidateForRedirect(SPWeb adminWeb, SPShareByLinkHandlerExtendedParameters extendedParameters)
		{
			bool allowUnsafeUpdates = adminWeb.AllowUnsafeUpdates;
			try
			{
				adminWeb.AllowUnsafeUpdates = true;
				ISPShareableByLinkObject ispshareableByLinkObject = null;
				if (!this.m_shareHandler.ValidateToken(adminWeb, out ispshareableByLinkObject))
				{
					ULS.SendTraceTag(20256838U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForRedirect: Invalid token.");
					return false;
				}
				if (this.IsDeepLink)
				{
					this.m_linkTarget = SPShareByLinkHandler.SPShareHandler.OpenLinkObject(adminWeb, base.LinkTargetParam, base.IsForceDownloadUrl, out this.m_isWopiSupported);
					if (this.m_linkTarget == null)
					{
						this.Error = SPSharingLinkHandler.ErrorReason.ItemNotFound;
						ULS.SendTraceTag(35673437U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateForRedirect: The link target object is null.");
						return false;
					}
					if (!this.IsLinkTargetDescendantOf(ispshareableByLinkObject))
					{
						this.Error = SPSharingLinkHandler.ErrorReason.ItemNotFound;
						ULS.SendTraceTag(35673438U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateForRedirect: The link target is not a descendant of the shared object.");
						return false;
					}
				}
				else
				{
					if (!this.m_shareHandler.ValidateShareableObject(adminWeb, out ispshareableByLinkObject))
					{
						return false;
					}
					this.m_linkTarget = ispshareableByLinkObject;
					this.m_isWopiSupported = this.m_shareHandler.IsWopiSupported;
				}
				if (!this.ValidateDocumentInternal(adminWeb))
				{
					ULS.SendTraceTag(20256839U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForRedirect: Unable to validate document - document deleted, sharing disabled, permissions changed, etc.");
					return false;
				}
				int num = (this.ActiveShare.AllowAnonymous ? this.m_shareHandler.GuestUserId : 0);
				int num2 = 0;
				if (this.ActiveShare.SharingGroup != null)
				{
					num2 = this.ActiveShare.SharingGroup.ID;
					if (this.ActiveShare.IsDirty)
					{
						this.ActiveShare.Update(null);
					}
				}
				this.m_hasFullGuestUserPermissions = this.UserHasPermissions(SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs);
				if (this.IsDeepLink)
				{
					string text = null;
					SPResourcePath spresourcePath = null;
					if (this.m_isWopiSupported && this.ActiveShare.AllowAnonymous)
					{
						this.m_wopiAction = SPWOPIHost.GetWOPIActionFromUrl(base.ParsedParameters.Url);
					}
					else
					{
						this.m_wopiAction = SPWOPIAction.Default;
					}
					if (this.IsDocumentSupportedForWOPI(out text, out spresourcePath))
					{
						this.m_redirectLink = new Uri(text);
					}
					else
					{
						if (this.m_isWopiSupported)
						{
							ULS.SendTraceTag(35673439U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForRedirect: Unsupported folder, folder's progid changed, WOPI registration removed, etc.");
							this.Error = SPSharingLinkHandler.ErrorReason.UnsupportedFolder;
							this.m_redirectLink = null;
							return false;
						}
						this.m_redirectLink = spresourcePath.ToUri(UriKind.Relative);
					}
				}
				else if (this.m_isWopiSupported)
				{
					if (this.ActiveShare.AllowAnonymous)
					{
						this.m_wopiAction = SPWOPIHost.GetWOPIActionFromUrl(base.ParsedParameters.Url);
					}
					else
					{
						this.m_wopiAction = SPWOPIAction.Default;
					}
					NameValueCollection nameValueCollection = WopiOM.ParseWacDataList(base.Context.Request.QueryString, true);
					if (this.ActiveShare != null && this.m_shareHandler.IsLinkClaimAnonymousLink)
					{
						if (SPShareByLinkHelper.GenerateShareTokenURLsFlightEnabled())
						{
							this.m_redirectLink = SPLinkUriBuilder.MakeShareTokenLinkUri(this.ActiveShare, SPLinkUriBuilder.TargetPages.WOPIFramePage, new SPWOPIAction?(this.m_wopiAction));
						}
						else
						{
							this.m_redirectLink = SPLinkUriBuilder.MakeAuthKeyLinkUri(adminWeb, this.m_shareHandler.IsReadWriteRequest, base.SharedObjectParam.IsFolder, base.SharedObjectParam.UniqueId, new DateTime?(this.Expiration), this.m_shareHandler.SharingType, this.ActiveShare.AuthKey, SPLinkUriBuilder.TargetPages.WOPIFramePage, new SPWOPIAction?(this.m_wopiAction));
						}
						this.m_redirectLink = this.AppendWacDataList(this.m_redirectLink);
					}
					else
					{
						this.m_redirectLink = SPShareByLinkHelper.FormWOPILink(adminWeb, this.m_shareHandler.IsReadWriteRequest, base.SharedObjectParam.IsFolder, base.SharedObjectParam.UniqueId, num, this.Expiration, this.m_wopiAction, this.m_shareHandler.SharingType, nameValueCollection);
					}
				}
				else if (!base.SharedObjectParam.IsFolder)
				{
					this.m_redirectLink = this.RedirectUrlForFile(adminWeb, num, num2);
				}
				else
				{
					if (!base.SharedObjectParam.IsFolder || this.m_isWopiSupported)
					{
						ULS.SendTraceTag(20256840U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForRedirect: Unsupported folder, folder's progid changed, WOPI registration removed, etc.");
						this.Error = SPSharingLinkHandler.ErrorReason.UnsupportedFolder;
						this.m_redirectLink = null;
						return false;
					}
					string fullUrl = SPUtility.GetFullUrl(adminWeb.Site, adminWeb.GetServerRelativeUrlFromUrl(this.LinkTarget.Item.Path, true, false).DecodedUrl);
					string text2 = SPHttpUtility.UrlPathEncode(fullUrl, false);
					this.m_redirectLink = new Uri(text2);
				}
			}
			finally
			{
				adminWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return true;
		}

		// Token: 0x06013645 RID: 79429 RVA: 0x007732BC File Offset: 0x007714BC
		internal override bool ValidateForOpen(bool bypassWopiCheck = false)
		{
			ULS.SendTraceTag(21591299U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateForOpen: Open scenario validation.");
			if (!base.ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(20256841U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForOpen: Not a valid share by link request.");
				return false;
			}
			if (base.ContextWeb == null)
			{
				ULS.SendTraceTag(20256842U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateForOpen: No context web.");
				return false;
			}
			if (!base.LinkTargetParam.Equals(base.SharedObjectParam))
			{
				ULS.SendTraceTag(35673440U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateForOpen: Do not support  context web.");
				return false;
			}
			Guid siteId = base.ContextWeb.Site.ID;
			Guid webId = base.ContextWeb.ID;
			bool success = false;
			ISPShareableByLinkObject sharedObject = null;
			if (SPUtilityInternal.IsUserAuthenticated)
			{
				SPUser currentUser = base.ContextWeb.CurrentUser;
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(siteId))
				{
					SPWeb spweb = spsite.OpenWeb(webId);
					bool allowUnsafeUpdates = spweb.AllowUnsafeUpdates;
					try
					{
						spweb.AllowUnsafeUpdates = true;
						if (!this.m_shareHandler.ValidateToken(spweb, out sharedObject))
						{
							ULS.SendTraceTag(20256843U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForOpen: Invalid token.");
							return;
						}
					}
					finally
					{
						spweb.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
				success = true;
			});
			if (!success)
			{
				return false;
			}
			try
			{
				this.m_guestUserSite = new SPSite(siteId, this.m_shareHandler.GuestUserToken);
				this.m_guestUserTargetWeb = this.m_guestUserSite.OpenWeb(webId);
				this.m_linkTarget = SPShareByLinkHandler.SPShareHandler.OpenLinkObject(this.m_guestUserTargetWeb, base.LinkTargetParam, base.IsForceDownloadUrl, out this.m_isWopiSupported);
				if (this.m_linkTarget == null)
				{
					this.Error = SPSharingLinkHandler.ErrorReason.ItemNotFound;
					ULS.SendTraceTag(35673441U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateForOpen: The link target object is null.");
					return false;
				}
				if (!this.ValidateDocumentInternal(this.m_guestUserTargetWeb))
				{
					ULS.SendTraceTag(20256844U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForOpen: Unable to open document as guest user - he probably doesn't have permissions.");
					return false;
				}
				if (!bypassWopiCheck && base.SharedObjectParam.IsFolder && !this.m_isWopiSupported)
				{
					ULS.SendTraceTag(20256845U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForOpen: Unsupported folder, folder's progid changed or WOPI registration removed.");
					return false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20256846U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForOpen: Unable to open document as guest user - he probably doesn't have permissions. Ex: {0}", new object[] { ex });
				return false;
			}
			this.m_isValidated = true;
			return true;
		}

		// Token: 0x06013646 RID: 79430 RVA: 0x007734E0 File Offset: 0x007716E0
		private bool IsDocumentSupportedForWOPI(out string wopiFrameUrl, out SPResourcePath serverRelativePath)
		{
			wopiFrameUrl = null;
			serverRelativePath = null;
			if (this.LinkTargetItem == null)
			{
				return false;
			}
			string text;
			string text2;
			if (base.LinkTargetParam.IsFolder)
			{
				SPFolder spfolder = this.LinkTarget as SPFolder;
				if (spfolder == null)
				{
					return false;
				}
				serverRelativePath = spfolder.ServerRelativePath;
				text = spfolder.Name;
				text2 = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(spfolder) ? "OneNote.Notebook" : spfolder.ProgID);
			}
			else
			{
				SPFile spfile = this.LinkTarget as SPFile;
				if (spfile == null)
				{
					return false;
				}
				serverRelativePath = spfile.ServerRelativePath;
				text = spfile.Name;
				text2 = spfile.ProgID;
			}
			if (this.m_isWopiSupported && SPWOPIHost.IsWOPIEnabled(Path.GetExtension(text), text2, this.m_wopiAction, false))
			{
				wopiFrameUrl = SPWOPIHost.GetFrameUrl(this.LinkTargetItem, this.m_wopiAction);
				wopiFrameUrl = this.AppendWacDataList(wopiFrameUrl);
				return true;
			}
			return false;
		}

		// Token: 0x06013647 RID: 79431 RVA: 0x007735AA File Offset: 0x007717AA
		private bool ShouldUseDownloadUrl(out Uri downloadUrl)
		{
			downloadUrl = null;
			if (SPSharingUtility.ShouldUseDownloadUrl(this.LinkTargetItem))
			{
				downloadUrl = this.LinkTargetItem.DownloadUrl;
				return true;
			}
			return false;
		}

		// Token: 0x06013648 RID: 79432 RVA: 0x007735CC File Offset: 0x007717CC
		private void WriteSharePointAuditRecord()
		{
			SharePointAuditOperation sharePointAuditOperation;
			if (this.LinkKind == SharingLinkKind.OrganizationEdit || this.LinkKind == SharingLinkKind.OrganizationView)
			{
				sharePointAuditOperation = SharePointAuditOperation.CompanyLinkUsed;
			}
			else if (this.LinkKind == SharingLinkKind.AnonymousEdit || this.LinkKind == SharingLinkKind.AnonymousView)
			{
				sharePointAuditOperation = SharePointAuditOperation.AnonymousLinkUsed;
			}
			else
			{
				if (this.LinkKind != SharingLinkKind.Flexible)
				{
					ULS.SendTraceTag(35005149U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Auditing doesn't support logging on the use of this type of link, {0}.", new object[] { this.LinkKind.ToString() });
					return;
				}
				sharePointAuditOperation = SharePointAuditOperation.SecureLinkUsed;
			}
			SPAuditContext spauditContext = new SPAuditContext();
			if (!SPUtilityInternal.IsUserAuthenticated || SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				spauditContext.SetCurrentUserAsAnonymous();
			}
			else
			{
				SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo(true);
				if (currentIdentityLoggingInfo != null)
				{
					spauditContext.CurrentUserName = currentIdentityLoggingInfo.Name;
					spauditContext.CurrentUserKey = currentIdentityLoggingInfo.UserKey;
				}
			}
			SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation, this.LinkTargetItem, null, spauditContext, false, default(Guid));
		}

		// Token: 0x06013649 RID: 79433 RVA: 0x007736A3 File Offset: 0x007718A3
		internal override bool EnsureCurrentUserAccessToItem(out bool userAddedToLinkGroup)
		{
			return this.m_shareHandler.EnsureCurrentUserAccessToItem(this.m_adminWeb, out userAddedToLinkGroup);
		}

		// Token: 0x0601364A RID: 79434 RVA: 0x007736B8 File Offset: 0x007718B8
		internal override SPSharingLinkRedirectInfo PrepareRedirect()
		{
			if (!this.m_isValidated)
			{
				throw new InvalidOperationException("Validate should be called before this.");
			}
			SPSharingLinkRedirectInfo spsharingLinkRedirectInfo = new SPSharingLinkRedirectInfo();
			spsharingLinkRedirectInfo.Target = SPSharingLinkRedirectTarget.ErrorPage;
			if (this.ShouldRedirectToLoginPage())
			{
				spsharingLinkRedirectInfo.Target = SPSharingLinkRedirectTarget.LoginPage;
				return spsharingLinkRedirectInfo;
			}
			try
			{
				bool flag = false;
				bool flag2 = this.m_shareHandler.ShouldGivePermissionsToCurrentUser();
				Uri uri = this.RedirectUrl;
				if (uri != null)
				{
					SPRedirectFlags spredirectFlags = SPRedirectFlags.Trusted | SPRedirectFlags.DoNotInitWeb;
					string text = null;
					string text2 = null;
					bool flag3;
					if (SPShareByLinkHelper.LinkClaimAnonymousLinkUseSessionFlightEnabled())
					{
						flag3 = flag2;
					}
					else
					{
						flag3 = (SPUtilityInternal.IsUserAuthenticated && SPContext.Current != null && flag2) || this.m_shareHandler.IsValidAnonymousFolderLink;
					}
					if (flag3)
					{
						string text3 = null;
						bool flag4 = false;
						SPResourcePath spresourcePath = null;
						this.IsDocumentSupportedForWOPI(out text3, out spresourcePath);
						string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(spresourcePath);
						bool flag5 = this.EnsureCurrentUserAccessToItem(out flag4);
						if (flag5)
						{
							spredirectFlags = SPRedirectFlags.Static | SPRedirectFlags.DoNotInitWeb;
							if (this.UseUnifiedAppUrl && !base.IsForceDownloadUrl && this.UnifiedAppUrl != null)
							{
								uri = this.UnifiedAppUrl;
							}
							else if (this.ShouldUsePreviewerUrl)
							{
								spredirectFlags |= SPRedirectFlags.DoNotEncodeUrl;
								uri = this.PreviewerUrl;
								text = uri.GetLeftPart(UriPartial.Path);
								text2 = uri.Query.TrimStart(new char[] { '?' });
							}
							else if (!string.IsNullOrEmpty(text3))
							{
								uri = new Uri(text3);
							}
							else if (this.IsVisioWebAccessSuported && !base.IsForceDownloadUrl)
							{
								uri = this.LinkingUri;
								text = SPHttpUtility.UrlPathDecode(uri.GetLeftPart(UriPartial.Path), true);
								text2 = uri.Query.TrimStart(new char[] { '?' });
							}
							else
							{
								if (this.ActiveShare.RedirectToModernPreviewer && !base.LinkTargetParam.IsFolder)
								{
									SPListTemplateType splistTemplateType = SPListTemplateType.InvalidType;
									if (this.LinkTargetItem != null && this.LinkTargetItem.ParentList != null)
									{
										splistTemplateType = this.LinkTargetItem.ParentList.BaseTemplate;
									}
									ULS.SendTraceTag(36741261U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler:PrepareRedirect: Share created after redirect to previewer flight enabled, but going to download experience.UserWillHavePermissions: {0}, ProgId: {1}, ParentList Template: {2}, WopiAction: {3}", new object[] { this.m_hasFullGuestUserPermissions, this.LinkTargetProgId, splistTemplateType, this.WopiAction });
								}
								Uri uri2;
								if (this.ShouldUseDownloadUrl(out uri2))
								{
									text = uri2.GetLeftPart(UriPartial.Path);
									text2 = uri2.Query.TrimStart(new char[] { '?' });
								}
								else
								{
									spredirectFlags |= SPRedirectFlags.DoNotEncodeUrl;
									text = SPHttpUtility.UrlPathEncode(decodedUrlOrDefault, false);
									text2 = null;
								}
							}
						}
						else if (this.LinkKind == SharingLinkKind.OrganizationEdit || this.LinkKind == SharingLinkKind.OrganizationView)
						{
							flag = true;
							ULS.SendTraceTag(23120079U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GuestAccess.aspx:OnLoad - [Company-Shareable-Links] Logged in user does not have '{0}' access, redirecting to the error page. Object URL: {1}", new object[]
							{
								this.IsReadWriteRequest ? "Edit" : "Read",
								decodedUrlOrDefault
							});
						}
					}
					if (!flag)
					{
						if (text == null)
						{
							spredirectFlags |= SPRedirectFlags.DoNotEncodeUrl;
							text = uri.GetLeftPart(UriPartial.Path);
							text2 = uri.Query.TrimStart(new char[] { '?' });
						}
						string text4 = "slrid=" + ULS.CorrelationGetVisibleID().ToString();
						if (text2 == null)
						{
							text2 = text4;
						}
						else
						{
							text2 = text2 + "&" + text4;
						}
						this.WriteSharePointAuditRecord();
						spsharingLinkRedirectInfo.Target = (flag ? SPSharingLinkRedirectTarget.ErrorPage : SPSharingLinkRedirectTarget.ResourcePage);
						spsharingLinkRedirectInfo.UrlWithoutQueryString = text;
						spsharingLinkRedirectInfo.QueryString = text2;
						spsharingLinkRedirectInfo.RedirectFlags = spredirectFlags;
						return spsharingLinkRedirectInfo;
					}
				}
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode != -2147023080)
				{
					throw;
				}
				spsharingLinkRedirectInfo.Target = SPSharingLinkRedirectTarget.ErrorPage;
				this.Error = SPSharingLinkHandler.ErrorReason.SessionsOverQuota;
			}
			return spsharingLinkRedirectInfo;
		}

		// Token: 0x0601364B RID: 79435 RVA: 0x00773A80 File Offset: 0x00771C80
		private bool ValidateDocumentInternal(SPWeb web)
		{
			if (!base.ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(21591307U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateDocumentInternal: Not share by link request.");
				throw new InvalidOperationException();
			}
			if (this.LinkTarget == null)
			{
				ULS.SendTraceTag(25002592U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateDocumentInternal: LinkTarget is null.");
				throw new InvalidOperationException("LinkTarget is null.");
			}
			if (this.IsAnonymousLink && base.LinkTargetParam.IsFolder && !this.m_isWopiSupported && !string.IsNullOrEmpty(base.ParsedParameters.AuthKey))
			{
				ULS.SendTraceTag(21591308U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateDocumentInternal: Anonymous link folder is enabled.");
				return true;
			}
			SPListItem splistItem = ((this.LinkTarget != null) ? this.LinkTarget.Item : null);
			if (splistItem == null)
			{
				ULS.SendTraceTag(20256919U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateDocumentInternal: this.LinkTarget.Item is null.");
				this.Error = SPSharingLinkHandler.ErrorReason.ItemIsNull;
				return false;
			}
			if (this.IsAnonymousLink)
			{
				SPBasePermissions spbasePermissions = (this.m_shareHandler.IsReadWriteRequest ? SPBasePermissions.EditListItems : SPBasePermissions.ViewListItems);
				if (this.m_shareHandler.GuestUserToken == null)
				{
					ULS.SendTraceTag(21591309U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateDocumentInternal: User token is missing.");
				}
				SPBasePermissions permissions;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
				{
					permissions = SPUtility.GetPermissions(this.m_shareHandler.GuestUserToken, splistItem);
				}
				if ((permissions & spbasePermissions) != spbasePermissions)
				{
					ULS.SendTraceTag(20256920U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateDocumentInternal: Guest user doesn't have permissions, document was probably unshared or someone is trying invalid URLs. Asking: '{0}', Has: '{1}'.", new object[] { spbasePermissions, permissions });
					this.Error = SPSharingLinkHandler.ErrorReason.GuestUserInvalidPermissions;
					return false;
				}
				ULS.SendTraceTag(21591310U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateDocumentInternal: User has permissions. Asking: '{0}', Has: '{1}'.", new object[] { spbasePermissions, permissions });
			}
			return true;
		}

		// Token: 0x0601364C RID: 79436 RVA: 0x00773C58 File Offset: 0x00771E58
		private Uri RedirectUrlForFile(SPWeb web, int userId, int groupId)
		{
			if (this.LinkTarget != null && this.LinkTarget.Item != null && this.LinkTarget.Item.File != null && web != null && Regex.IsMatch(Path.GetExtension(this.LinkTarget.Item.File.Name), "(vsdm|vsdx|vdw)$", RegexOptions.IgnoreCase))
			{
				this.m_isVisioWebAccessSupported = true;
			}
			if (this.ActiveShare == null || !this.m_shareHandler.IsLinkClaimAnonymousLink)
			{
				return SPShareByLinkHelper.FormDownloadLink(web, this.m_shareHandler.IsReadWriteRequest, base.SharedObjectParam.IsFolder, base.SharedObjectParam.UniqueId, userId, groupId, this.Expiration, this.m_shareHandler.SharingType);
			}
			if (SPShareByLinkHelper.GenerateShareTokenURLsFlightEnabled())
			{
				return SPLinkUriBuilder.MakeShareTokenLinkUri(this.ActiveShare, SPLinkUriBuilder.TargetPages.DownloadPage, null);
			}
			return SPLinkUriBuilder.MakeAuthKeyLinkUri(web, this.m_shareHandler.IsReadWriteRequest, base.SharedObjectParam.IsFolder, base.SharedObjectParam.UniqueId, new DateTime?(this.Expiration), this.m_shareHandler.SharingType, this.ActiveShare.AuthKey, SPLinkUriBuilder.TargetPages.DownloadPage, null);
		}

		// Token: 0x0601364D RID: 79437 RVA: 0x00773D7C File Offset: 0x00771F7C
		private bool RedirectToPreviewerForWopiFiles()
		{
			SPContext spcontext = SPContext.Current;
			if ((this.WopiAction == SPWOPIAction.View || this.WopiAction == SPWOPIAction.Default) && spcontext != null && this.LinkTarget != null && this.LinkTarget.Item != null && this.LinkTarget.Item.ParentList != null && (this.LinkTarget.Item.ParentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary || VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.EnableWrsPreviewOutsideODB)) && this.LinkTarget != null && this.LinkTarget.Web != null)
			{
				SPWeb web = this.LinkTarget.Web;
				string text = this.LinkTarget.ProgID;
				if (text == null)
				{
					text = string.Empty;
				}
				string text2;
				string text3;
				string text4;
				SPUtility.GetIconAndControl(web, this.LinkTarget.Item.Url, text, IconSize.Size16, out text2, out text3, out text4);
				string text5;
				switch (text5 = text4)
				{
				case "ms-word":
					return VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.EnableWordWrsPreview);
				case "ms-powerpoint":
					return VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.EnablePowerPointWrsPreview);
				case "ms-excel":
					return VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.EnableOneUpExcelPreview);
				case "ms-visio":
				case "onenote|UsePlain":
				case "ms-access":
				case "ms-project":
				case "ms-publisher":
				case "":
					return false;
				}
				ULS.SendTraceTag(22053834U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.UsePreviewerForWopiFiles: Encountered an unknown open app string: '{0}'.", new object[] { text4 });
				return false;
			}
			return false;
		}

		// Token: 0x0601364E RID: 79438 RVA: 0x00773F86 File Offset: 0x00772186
		private string AppendWacDataList(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return url;
			}
			return this.AppendWacDataList(new Uri(url)).AbsoluteUri;
		}

		// Token: 0x0601364F RID: 79439 RVA: 0x00773FA4 File Offset: 0x007721A4
		private Uri AppendWacDataList(Uri url)
		{
			NameValueCollection nameValueCollection = WopiOM.ParseWacDataList(base.Context.Request.QueryString, true);
			return this.AppendWacDataList(url, nameValueCollection);
		}

		// Token: 0x06013650 RID: 79440 RVA: 0x00773FD0 File Offset: 0x007721D0
		private Uri AppendWacDataList(Uri url, NameValueCollection wacDataList)
		{
			if (url == null || wacDataList == null || wacDataList.Count == 0)
			{
				return url;
			}
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			foreach (object obj in wacDataList.Keys)
			{
				string text2 = (string)obj;
				text = ((stringBuilder.Length == 0) ? "{0}={1}" : "&{0}={1}");
				stringBuilder.AppendFormat(text, SPHttpUtility.UrlKeyValueEncode(text2), SPHttpUtility.UrlKeyValueEncode(wacDataList[text2]));
			}
			UriBuilder uriBuilder = new UriBuilder(url);
			if (uriBuilder.Query.Length > 1)
			{
				uriBuilder.Query = uriBuilder.Query.Substring(1) + "&" + stringBuilder.ToString();
			}
			else
			{
				uriBuilder.Query = stringBuilder.ToString();
			}
			return uriBuilder.Uri;
		}

		// Token: 0x06013651 RID: 79441 RVA: 0x007740C8 File Offset: 0x007722C8
		private bool ShouldRedirectToLoginPage()
		{
			return this.ActiveShare != null && !this.ActiveShare.AllowAnonymous && (!SPUtilityInternal.IsUserAuthenticated || SPGuestSharingHandler.IsCurrentUserAnonymousGuest());
		}

		// Token: 0x06013652 RID: 79442 RVA: 0x007740F0 File Offset: 0x007722F0
		private bool UserHasPermissions(SPBasePermissions permissionMask)
		{
			if (SPUtilityInternal.IsUserAuthenticated && base.ContextWeb.DoesUserHavePermissions(permissionMask))
			{
				return true;
			}
			bool flag = false;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.Open | SPBasePermissions.EnumeratePermissions))
			{
				SPRoleDefinition byType = base.ContextWeb.RoleDefinitions.GetByType(SPRoleType.Guest);
				flag = (byType.BasePermissions & permissionMask) == permissionMask;
			}
			return flag;
		}

		// Token: 0x06013653 RID: 79443 RVA: 0x00774160 File Offset: 0x00772360
		private bool IsLinkTargetDescendantOf(ISPShareableByLinkObject sharedObject)
		{
			SPFolder spfolder = this.m_linkTarget as SPFolder;
			if (spfolder == null)
			{
				spfolder = ((SPFile)this.m_linkTarget).ParentFolder;
			}
			while (spfolder != null && spfolder.UniqueId != sharedObject.UniqueId && (spfolder.ParentFolder == null || !(spfolder.UniqueId == spfolder.ParentFolder.UniqueId)))
			{
				spfolder = spfolder.ParentFolder;
			}
			return spfolder != null && spfolder.UniqueId == sharedObject.UniqueId;
		}

		// Token: 0x0400CA40 RID: 51776
		internal const int SharingLinkSessionExpirationInDays = 7;

		// Token: 0x0400CA41 RID: 51777
		private bool m_isValidated;

		// Token: 0x0400CA42 RID: 51778
		private bool m_isWopiSupported;

		// Token: 0x0400CA43 RID: 51779
		private bool m_isVisioWebAccessSupported;

		// Token: 0x0400CA44 RID: 51780
		private SPWOPIAction m_wopiAction;

		// Token: 0x0400CA45 RID: 51781
		private Uri m_redirectLink;

		// Token: 0x0400CA46 RID: 51782
		private Uri m_previewerUrl;

		// Token: 0x0400CA47 RID: 51783
		private Uri m_unifiedAppUrl;

		// Token: 0x0400CA48 RID: 51784
		private SPSite m_guestUserSite;

		// Token: 0x0400CA49 RID: 51785
		private SPWeb m_guestUserTargetWeb;

		// Token: 0x0400CA4A RID: 51786
		private SPSite m_adminSite;

		// Token: 0x0400CA4B RID: 51787
		private SPWeb m_adminWeb;

		// Token: 0x0400CA4C RID: 51788
		private bool m_hasFullGuestUserPermissions;

		// Token: 0x0400CA4D RID: 51789
		private ISPShareableByLinkObject m_linkTarget;

		// Token: 0x0400CA4E RID: 51790
		private SPShareByLinkHandler.SPShareHandler m_shareHandler;

		// Token: 0x0400CA4F RID: 51791
		private bool disposedValue;

		// Token: 0x02001EA4 RID: 7844
		private class SPShareHandler
		{
			// Token: 0x06013654 RID: 79444 RVA: 0x007741E4 File Offset: 0x007723E4
			internal SPShareHandler(SPWeb contextWeb, SPSharingLinkParsedParameters parsedParameters)
			{
				if (contextWeb == null)
				{
					throw new ArgumentNullException("contextWeb");
				}
				if (parsedParameters == null)
				{
					throw new ArgumentNullException("parsedParameters");
				}
				this.m_contextWeb = contextWeb;
				this.m_parsedParameters = parsedParameters;
				this.Error = this.ParsedParameters.ParsingError;
				this.m_expirationTime = parsedParameters.ExpirationTime;
				this.m_isFolder = parsedParameters.SharedObject.IsFolder;
				this.m_isReadWrite = parsedParameters.IsReadWrite;
				this.m_linkKind = parsedParameters.LinkKind;
				this.m_type = parsedParameters.SharingType;
				this.m_signedInEmailAuthGuestReplacementForCurrentUser = null;
			}

			// Token: 0x17005E3B RID: 24123
			// (get) Token: 0x06013655 RID: 79445 RVA: 0x0077429B File Offset: 0x0077249B
			// (set) Token: 0x06013656 RID: 79446 RVA: 0x007742A3 File Offset: 0x007724A3
			internal SPSharingLinkHandler.ErrorReason Error { get; set; }

			// Token: 0x17005E3C RID: 24124
			// (get) Token: 0x06013657 RID: 79447 RVA: 0x007742AC File Offset: 0x007724AC
			internal SharingLinkKind LinkKind
			{
				get
				{
					if (this.m_linkKind == SharingLinkKind.Uninitialized)
					{
						if (this.ParsedParameters.IsShareTokenEnabledLink)
						{
							this.EnsureInitLinkKindTypeAndWriteState();
						}
						else
						{
							this.m_linkKind = SPShareByLinkHelper.DetermineLinkKind(this.m_type, this.m_isReadWrite);
						}
					}
					return this.m_linkKind;
				}
			}

			// Token: 0x17005E3D RID: 24125
			// (get) Token: 0x06013658 RID: 79448 RVA: 0x007742E8 File Offset: 0x007724E8
			internal bool RequiresPassword
			{
				get
				{
					return this.ParsedParameters.IsShareByLinkRequest && this.GetStoredShare() != null && this.m_activeShare.RequiresPassword;
				}
			}

			// Token: 0x17005E3E RID: 24126
			// (get) Token: 0x06013659 RID: 79449 RVA: 0x0077430E File Offset: 0x0077250E
			internal bool RequiresAdditionalInteraction
			{
				get
				{
					return this.m_requiresAdditionalInteraction;
				}
			}

			// Token: 0x17005E3F RID: 24127
			// (get) Token: 0x0601365A RID: 79450 RVA: 0x00774316 File Offset: 0x00772516
			internal bool RestrictShareMembership
			{
				get
				{
					return this.ParsedParameters.IsShareByLinkRequest && this.GetStoredShare() != null && this.m_activeShare.RestrictShareMembership;
				}
			}

			// Token: 0x17005E40 RID: 24128
			// (get) Token: 0x0601365B RID: 79451 RVA: 0x0077433C File Offset: 0x0077253C
			internal bool IsReviewLink
			{
				get
				{
					return this.ParsedParameters.IsShareByLinkRequest && this.GetStoredShare() != null && this.m_activeShare.ProvidesReviewAccess;
				}
			}

			// Token: 0x17005E41 RID: 24129
			// (get) Token: 0x0601365C RID: 79452 RVA: 0x00774362 File Offset: 0x00772562
			internal bool HasExternalGuestInvitees
			{
				get
				{
					return this.ParsedParameters.IsShareByLinkRequest && this.GetStoredShare() != null && this.m_activeShare.HasExternalGuestInvitees;
				}
			}

			// Token: 0x17005E42 RID: 24130
			// (get) Token: 0x0601365D RID: 79453 RVA: 0x00774388 File Offset: 0x00772588
			internal bool IsReadWriteRequest
			{
				get
				{
					if (this.ParsedParameters.IsShareTokenEnabledLink)
					{
						this.EnsureInitLinkKindTypeAndWriteState();
					}
					return this.m_isReadWrite;
				}
			}

			// Token: 0x17005E43 RID: 24131
			// (get) Token: 0x0601365E RID: 79454 RVA: 0x007743A4 File Offset: 0x007725A4
			internal Guid ShareId
			{
				get
				{
					if (!this.ParsedParameters.IsShareByLinkRequest)
					{
						ULS.SendTraceTag(24966792U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ShareId: Not share by link request.");
						throw new InvalidOperationException();
					}
					Guid guid = Guid.Empty;
					if (this.GetStoredShare() != null)
					{
						guid = this.m_activeShare.Id;
					}
					return guid;
				}
			}

			// Token: 0x17005E44 RID: 24132
			// (get) Token: 0x0601365F RID: 79455 RVA: 0x007743F8 File Offset: 0x007725F8
			internal bool IsAnonymousLink
			{
				get
				{
					if (this.ParsedParameters.IsShareByLinkRequest)
					{
						if (this.ParsedParameters.IsShareTokenEnabledLink)
						{
							if (this.GetStoredShare() != null)
							{
								this.m_isAnonymousLink = this.m_activeShare.AllowAnonymous;
							}
						}
						else
						{
							this.m_isAnonymousLink = this.m_type == SPShareByLinkHelper.SharingType.Default;
						}
					}
					return this.m_isAnonymousLink;
				}
			}

			// Token: 0x17005E45 RID: 24133
			// (get) Token: 0x06013660 RID: 79456 RVA: 0x00774450 File Offset: 0x00772650
			internal DateTime Expiration
			{
				get
				{
					if (this.ParsedParameters.IsShareByLinkRequest)
					{
						if (this.m_expirationTime == DateTime.MinValue)
						{
							if (this.ParsedParameters.IsShareTokenEnabledLink && this.GetStoredShare() != null)
							{
								this.m_expirationTime = this.m_activeShare.ExpirationDateTime ?? DateTime.MaxValue;
							}
							else
							{
								this.m_expirationTime = DateTime.MaxValue;
							}
						}
					}
					else
					{
						this.m_expirationTime = DateTime.MaxValue;
					}
					return this.m_expirationTime;
				}
			}

			// Token: 0x17005E46 RID: 24134
			// (get) Token: 0x06013661 RID: 79457 RVA: 0x007744DA File Offset: 0x007726DA
			internal string InvitationCheckedAddress
			{
				get
				{
					return this.m_invitationCheckedAddress;
				}
			}

			// Token: 0x17005E47 RID: 24135
			// (get) Token: 0x06013662 RID: 79458 RVA: 0x007744E2 File Offset: 0x007726E2
			internal bool AuthenticateAsEmailAuth
			{
				get
				{
					return this.m_authenticateAsEmailAuth;
				}
			}

			// Token: 0x17005E48 RID: 24136
			// (get) Token: 0x06013663 RID: 79459 RVA: 0x007744EA File Offset: 0x007726EA
			internal SPShareByLinkHelper.SharingType NotValidatedSharingType
			{
				get
				{
					if (this.ParsedParameters.IsShareTokenEnabledLink)
					{
						this.EnsureInitLinkKindTypeAndWriteState();
					}
					return this.m_type;
				}
			}

			// Token: 0x17005E49 RID: 24137
			// (get) Token: 0x06013664 RID: 79460 RVA: 0x00774505 File Offset: 0x00772705
			internal string AccountShouldSignInAs
			{
				get
				{
					return this.m_accountShouldSignInAs;
				}
			}

			// Token: 0x17005E4A RID: 24138
			// (get) Token: 0x06013665 RID: 79461 RVA: 0x0077450D File Offset: 0x0077270D
			internal int GuestUserId
			{
				get
				{
					return this.m_guestUserId;
				}
			}

			// Token: 0x17005E4B RID: 24139
			// (get) Token: 0x06013666 RID: 79462 RVA: 0x00774515 File Offset: 0x00772715
			internal SPUserToken GuestUserToken
			{
				get
				{
					return this.m_guestUserToken;
				}
			}

			// Token: 0x17005E4C RID: 24140
			// (get) Token: 0x06013667 RID: 79463 RVA: 0x0077451D File Offset: 0x0077271D
			internal SPShare ActiveShare
			{
				get
				{
					if (this.m_activeShare == null)
					{
						this.GetStoredShare();
					}
					return this.m_activeShare;
				}
			}

			// Token: 0x17005E4D RID: 24141
			// (get) Token: 0x06013668 RID: 79464 RVA: 0x00774534 File Offset: 0x00772734
			private SPWeb ContextWeb
			{
				get
				{
					return this.m_contextWeb;
				}
			}

			// Token: 0x17005E4E RID: 24142
			// (get) Token: 0x06013669 RID: 79465 RVA: 0x0077453C File Offset: 0x0077273C
			internal bool IsLinkClaimAnonymousLink
			{
				get
				{
					return this.m_activeShare.AllowAnonymous && this.m_activeShare.HasLinkClaim;
				}
			}

			// Token: 0x17005E4F RID: 24143
			// (get) Token: 0x0601366A RID: 79466 RVA: 0x00774558 File Offset: 0x00772758
			internal bool IsNonLinkClaimAnonymousLink
			{
				get
				{
					return this.ActiveShare != null && this.ActiveShare.AllowAnonymous && !this.ActiveShare.HasLinkClaim;
				}
			}

			// Token: 0x17005E50 RID: 24144
			// (get) Token: 0x0601366B RID: 79467 RVA: 0x00774580 File Offset: 0x00772780
			internal bool IsValidAnonymousFolderLink
			{
				get
				{
					if (!this.m_isValidated)
					{
						ULS.SendTraceTag(24966795U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.IsValidAnonymousFolderLink: Not valid for use.");
						throw new InvalidOperationException();
					}
					return this.IsAnonymousLink && this.m_isFolder && !this.m_isWopiSupported && !string.IsNullOrEmpty(this.ParsedParameters.AuthKey);
				}
			}

			// Token: 0x17005E51 RID: 24145
			// (get) Token: 0x0601366C RID: 79468 RVA: 0x007745DE File Offset: 0x007727DE
			internal SPListItem Item
			{
				get
				{
					return this.ShareableObject.Item;
				}
			}

			// Token: 0x17005E52 RID: 24146
			// (get) Token: 0x0601366D RID: 79469 RVA: 0x007745EB File Offset: 0x007727EB
			private SPSharingLinkParsedParameters ParsedParameters
			{
				get
				{
					return this.m_parsedParameters;
				}
			}

			// Token: 0x17005E53 RID: 24147
			// (get) Token: 0x0601366E RID: 79470 RVA: 0x007745F3 File Offset: 0x007727F3
			private ISPShareableByLinkObject ShareableObject
			{
				get
				{
					if (!this.m_isValidated)
					{
						ULS.SendTraceTag(24966796U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ShareableObject: Not validated yet.");
					}
					return this.m_shareableObject;
				}
			}

			// Token: 0x17005E54 RID: 24148
			// (get) Token: 0x0601366F RID: 79471 RVA: 0x00774619 File Offset: 0x00772819
			internal Guid SharedObjectUniqueId
			{
				get
				{
					return this.ParsedParameters.SharedObject.UniqueId;
				}
			}

			// Token: 0x17005E55 RID: 24149
			// (get) Token: 0x06013670 RID: 79472 RVA: 0x0077462B File Offset: 0x0077282B
			internal SPShareByLinkHelper.SharingType SharingType
			{
				get
				{
					return this.m_type;
				}
			}

			// Token: 0x17005E56 RID: 24150
			// (get) Token: 0x06013671 RID: 79473 RVA: 0x00774633 File Offset: 0x00772833
			internal bool IsWopiSupported
			{
				get
				{
					return this.m_isWopiSupported;
				}
			}

			// Token: 0x06013672 RID: 79474 RVA: 0x0077463B File Offset: 0x0077283B
			private bool CurrentUserHasExplicitAccessToShare(SPShare share)
			{
				return this.WebCurrentUserHasExplicitAccessToShare(this.ContextWeb, share);
			}

			// Token: 0x06013673 RID: 79475 RVA: 0x0077464C File Offset: 0x0077284C
			private bool WebCurrentUserHasExplicitAccessToShare(SPWeb web, SPShare share)
			{
				if (web == null || share == null)
				{
					ULS.SendTraceTag(36262466U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "WebCurrentUserHasExplicitAccessToShare: cannot perform check, web or share is null");
					return false;
				}
				bool flag = false;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						SPGroup byIDNoThrow = web.SiteGroups.GetByIDNoThrow(share.SharingGroupId);
						if (byIDNoThrow != null)
						{
							flag = byIDNoThrow.ExplicitlyContainsCurrentUser;
						}
					}
					catch (UnauthorizedAccessException)
					{
						flag = false;
					}
				}
				return flag;
			}

			// Token: 0x06013674 RID: 79476 RVA: 0x007746CC File Offset: 0x007728CC
			private bool CurrentUserHasEffectiveAccessToShare(SPShare share)
			{
				return this.WebCurrentUserHasEffectiveAccessToShare(this.ContextWeb, share);
			}

			// Token: 0x06013675 RID: 79477 RVA: 0x007746DC File Offset: 0x007728DC
			private bool WebCurrentUserHasEffectiveAccessToShare(SPWeb web, SPShare share)
			{
				if (web == null || share == null)
				{
					ULS.SendTraceTag(36262467U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "WebCurrentUserHasEffectiveAccessToShare: cannot perform check, web or share is null");
					return false;
				}
				bool flag = false;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						SPGroup byIDNoThrow = web.SiteGroups.GetByIDNoThrow(share.SharingGroupId);
						if (byIDNoThrow != null)
						{
							flag = byIDNoThrow.ContainsCurrentUser;
						}
					}
					catch (UnauthorizedAccessException)
					{
						flag = false;
					}
				}
				return flag;
			}

			// Token: 0x06013676 RID: 79478 RVA: 0x0077475C File Offset: 0x0077295C
			internal bool ShouldGivePermissionsToCurrentUser()
			{
				if (!SPShareByLinkHelper.LinkClaimAnonymousLinkUseSessionFlightEnabled())
				{
					return this.ShouldGivePermissionsToCurrentUser_Obselete();
				}
				if (!this.m_isValidated)
				{
					ULS.SendTraceTag(24966798U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShouldGivePermissionsToCurrentUser: IsValidated=false.");
					return false;
				}
				bool isUserAuthenticated = SPUtilityInternal.IsUserAuthenticated;
				bool flag = isUserAuthenticated && SPGuestSharingHandler.IsCurrentUserAnonymousGuest();
				if (!isUserAuthenticated)
				{
					if (!this.ActiveShare.AllowAnonymous)
					{
						SPUtility.EnsureAuthentication();
						return true;
					}
					if (this.IsNonLinkClaimAnonymousLink)
					{
						ULS.SendTraceTag(24966800U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShouldGivePermissionsToCurrentUser = false. Non-linkclaim (legacy) anonymous link. No user signed in.");
						return false;
					}
					return true;
				}
				else
				{
					if (!flag)
					{
						return true;
					}
					if (this.IsLinkClaimAnonymousLink)
					{
						return true;
					}
					ULS.SendTraceTag(24966801U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShouldGivePermissionsToCurrentUser = false. IsLinkClaimAnonymousLink is false. User is logged in as anonymous guest.");
					return false;
				}
			}

			// Token: 0x06013677 RID: 79479 RVA: 0x00774808 File Offset: 0x00772A08
			internal bool ShouldGivePermissionsToCurrentUser_Obselete()
			{
				bool flag = true;
				if (!this.m_isValidated)
				{
					ULS.SendTraceTag(24966802U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ShouldGivePermissionsToCurrentUser: IsValidated: '{0}'.", new object[] { this.m_isValidated });
					return false;
				}
				if (this.m_type != SPShareByLinkHelper.SharingType.Organization)
				{
					if (this.m_activeShare == null || this.m_activeShare.AllowAnonymous || this.m_authenticatedUsingEmailAuth)
					{
						goto IL_00B8;
					}
				}
				try
				{
					SPUtility.EnsureAuthentication();
				}
				catch (ThreadAbortException ex)
				{
					if (HttpContext.Current.Response.StatusCode == 401)
					{
						ULS.SendTraceTag(24966803U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ShouldGivePermissionsToCurrentUser: User not authenticated.");
						this.Error = SPSharingLinkHandler.ErrorReason.NotAuthenticated;
						ex.Data.Add(typeof(SPSharingLinkHandler.ErrorReason), SPSharingLinkHandler.ErrorReason.NotAuthenticated);
					}
					throw;
				}
				IL_00B8:
				if (SPUtilityInternal.IsUserAuthenticated && SPGuestSharingHandler.IsCurrentUserAnonymousGuest() && !this.IsValidAnonymousFolderLink)
				{
					flag = false;
				}
				return flag;
			}

			// Token: 0x06013678 RID: 79480 RVA: 0x007748F8 File Offset: 0x00772AF8
			internal bool EnsureCurrentUserAccessToItem(SPWeb adminWeb, out bool userAddedToLinkGroup)
			{
				userAddedToLinkGroup = false;
				if (SPShareByLinkHelper.LinkClaimAnonymousLinkUseSessionFlightEnabled())
				{
					if (!this.ShouldGivePermissionsToCurrentUser())
					{
						ULS.SendTraceTag(24966804U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Cannot give permissions to current user.");
						this.Error = SPSharingLinkHandler.ErrorReason.EnsureUserAccessToItemDenied;
						return false;
					}
				}
				else
				{
					if (!this.m_isValidated || (!SPUtilityInternal.IsUserAuthenticated && !this.IsValidAnonymousFolderLink) || SPContext.Current == null)
					{
						ULS.SendTraceTag(24966805U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Can't ensure access to item. IsValidated: '{0}', SharingType: '{1}', IsUserAuthenticated: '{2}', SPContext.Current '{3}'.", new object[]
						{
							this.m_isValidated,
							this.SharingType,
							SPUtilityInternal.IsUserAuthenticated,
							(SPContext.Current == null) ? "null" : "Initialized"
						});
						return false;
					}
					if (!this.ShouldGivePermissionsToCurrentUser())
					{
						ULS.SendTraceTag(24966806U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Cannot give permissions to current user.");
						this.Error = SPSharingLinkHandler.ErrorReason.EnsureUserAccessToItemDenied;
						return false;
					}
				}
				if (this.Item == null)
				{
					ULS.SendTraceTag(24966807U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: No item to ensure access for the user.");
					return false;
				}
				SPWeb spweb = ((this.Item.ParentList != null && this.Item.ParentList.ParentWeb != null) ? this.Item.ParentList.ParentWeb : null);
				if (spweb == null)
				{
					ULS.SendTraceTag(24966808U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: The SPWeb object for the file item is null.");
					return false;
				}
				if (!SPUtilityInternal.IsUserAuthenticated || SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
				{
					if (SPShareByLinkHelper.LinkClaimAnonymousLinkUseSessionFlightEnabled() && this.IsLinkClaimAnonymousLink)
					{
						return this.EnsureAnonymousGuestUserSessionAccessToItem(spweb);
					}
					if (this.IsValidAnonymousFolderLink)
					{
						return this.EnsureAnonymousGuestUserSessionAccessToItem(spweb);
					}
					ULS.SendTraceTag(24966809U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: IsValidAnonymousFolderLink=false, access will not be granted to anonymous guest user.");
					return false;
				}
				else
				{
					if (!SPKillSwitch.IsActivated(SPShareByLinkHandler.SPShareHandler.AllowSharingLinkCreatorToUsePSLTheyCreatedKillswitchId, "2/16/2018", "Sharing_AllowSharingLinkCreatorToUsePSLTheyCreated") && this.m_preventRedemption)
					{
						return true;
					}
					bool flag = false;
					bool flag2 = this.EnsureCurrentUserAccessToItemInternal(adminWeb, out flag);
					userAddedToLinkGroup = flag;
					return flag2;
				}
			}

			// Token: 0x06013679 RID: 79481 RVA: 0x00774ACC File Offset: 0x00772CCC
			private bool EnsureCurrentUserAccessToItemInternal(SPWeb adminWeb, out bool userAddedToGroup)
			{
				SPWeb contextWeb = this.ContextWeb;
				SPUser spuser = ((contextWeb != null) ? contextWeb.CurrentUser : null);
				if (this.m_signedInEmailAuthGuestReplacementForCurrentUser != null)
				{
					spuser = this.m_signedInEmailAuthGuestReplacementForCurrentUser;
				}
				string text;
				if (spuser != null)
				{
					text = spuser.LoginName;
				}
				else
				{
					text = SPUtility.GetLoginNameFromCurrentUserIdentity(SPContext.Current);
				}
				bool flag = false;
				bool isReadWriteRequest = this.IsReadWriteRequest;
				SPPrincipalInfo spprincipalInfo = null;
				bool flag2 = false;
				userAddedToGroup = false;
				bool allowUnsafeUpdates = adminWeb.AllowUnsafeUpdates;
				try
				{
					adminWeb.AllowUnsafeUpdates = true;
					ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(adminWeb, this.ShareableObject.UniqueId, this.m_isFolder);
					this.m_sharingGroup = this.EnsureSharingGroup(adminWeb, ispshareableByLinkObject);
					if (this.m_sharingGroup != null)
					{
						if (SPKillSwitch.IsActivated(SPShareByLinkHandler.SPShareHandler.PreventSelfHealingSharingPrincipalAccessKillswitchId, "3/2/2018", "Sharing_PreventSelfHealingSharingPrincipalAccess"))
						{
							flag2 = SPShareByLinkHelper.EnsureSharingPrincipalSecurableAccess(adminWeb, ispshareableByLinkObject.Item, this.m_sharingGroup, this.IsReadWriteRequest ? Role.Edit : Role.View, false);
						}
						else
						{
							flag2 = SPShareByLinkHelper.CheckSharingPrincipalSecurableAccess(adminWeb, ispshareableByLinkObject.Item, this.m_sharingGroup, this.IsReadWriteRequest ? Role.Edit : Role.View);
						}
					}
					if (SPKillSwitch.IsActivated(SPShareByLinkHandler.SPShareHandler.PreventAddingUserToSharingLinkGroupIfAlreadyHasAccessToGroupKillswitchId, "2/5/2018", "Sharing_PreventAddingUserToSharingLinkGroupIfAlreadyHasAccessToGroup"))
					{
						if (spuser == null)
						{
							spuser = adminWeb.SiteUsers.GetByLoginNoThrow(text);
						}
						if (spuser != null)
						{
							if (this.m_sharingGroup != null)
							{
								flag = this.m_sharingGroup.Users.GetByIDNoThrow(spuser.ID) != null;
								flag = flag && flag2;
							}
							else
							{
								flag = false;
							}
						}
					}
					else if (this.m_sharingGroup == null)
					{
						flag = false;
					}
					else if (!this.m_sharingGroup.ContainsCurrentUser)
					{
						if (spuser == null)
						{
							spuser = adminWeb.SiteUsers.GetByLoginNoThrow(text);
						}
						if (spuser != null)
						{
							flag = this.m_sharingGroup.Users.GetByIDNoThrow(spuser.ID) != null;
							flag = flag && flag2;
						}
					}
					else
					{
						flag = flag2;
					}
					if (!SPKillSwitch.IsActivated(SPShareByLinkHandler.SPShareHandler.PreventAddingUserToSharingLinkGroupIfGroupIsNotEffectiveKillswitchId, "2/5/2018", "Sharing_PreventAddingUserToSharingLinkGroupIfGroupIsNotEffective") && !flag2)
					{
						if (this.m_sharingGroup == null)
						{
							ULS.SendTraceTag(35733985U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Sharing group could not be ensured.");
						}
						else
						{
							ULS.SendTraceTag(35733986U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Sharing group '{0}' is not on the ACL.", new object[] { this.m_sharingGroup.Name });
						}
						this.Error = SPSharingLinkHandler.ErrorReason.EnsureUserAccessToItemFailed;
					}
					else if (!flag)
					{
						bool flag3;
						if (spuser != null)
						{
							flag3 = spuser.IsShareByEmailGuestUser;
						}
						else
						{
							spprincipalInfo = SPShareByLinkHandler.SPShareHandler.GetPrincipalInfo(adminWeb, text);
							flag3 = spprincipalInfo != null && spprincipalInfo.IsShareByEmailGuestUser;
						}
						bool flag4 = false;
						if (this.m_activeShare != null)
						{
							flag4 = this.m_activeShare.AllowExternalUsers;
							if (spprincipalInfo != null)
							{
								flag4 = false;
							}
						}
						if (flag3 && !flag4)
						{
							ULS.SendTraceTag(24966810U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Cannot give permissions to external users.");
							this.Error = SPSharingLinkHandler.ErrorReason.ExternalUserAccessingCSL;
						}
						else
						{
							flag = this.GrantPermissionsToUser(adminWeb, text, spuser, spprincipalInfo);
							userAddedToGroup = flag;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24966811U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Unexpected exception. Exception: '{0}'.", new object[] { ex });
					this.Error = SPSharingLinkHandler.ErrorReason.EnsureUserAccessToItemFailed;
				}
				finally
				{
					adminWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
				return flag;
			}

			// Token: 0x0601367A RID: 79482 RVA: 0x00774DDC File Offset: 0x00772FDC
			private bool ValidateAuthKey(SPWeb adminWeb, SharingLinkKind linkKind, SPReliabilityMonitor monitor)
			{
				if (string.IsNullOrEmpty(this.ParsedParameters.AuthKey))
				{
					ULS.SendTraceTag(24966812U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateAuthKey: Auth key emtpy.");
					return false;
				}
				if (!this.ValidateShareableObject(adminWeb))
				{
					ULS.SendTraceTag(24966813U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateAuthKey: Object is not shareable.");
					return false;
				}
				if (this.sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
				{
					this.sharingManager = new SPSharingManager(adminWeb);
				}
				if (this.m_activeShare == null)
				{
					SPShare spshare = ((this.sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(this.m_shareableObject, this.ParsedParameters.AuthKey, null) : this.sharingManager.GetSPShareByAuthKey(this.m_shareableObject, this.ParsedParameters.AuthKey));
					if (spshare != null && spshare.IsActive)
					{
						ULS.SendTraceTag(24966814U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateAuthKey: Found share.");
						this.m_activeShare = spshare;
					}
				}
				if (this.m_activeShare == null)
				{
					string text = "SPShareByLinkHandler.ValidateAuthKey: AuthKey is different from active share. It is probably an old deleted or disabled sharing link.";
					ULS.SendTraceTag(24966819U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
					monitor.ExpectedFailure(20256856U, text, null);
					this.Error = SPSharingLinkHandler.ErrorReason.AuthKeyDifferentFromActiveLink;
					ULS.SendTraceTag(24966848U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateAuthKey: Validation failed.");
					return false;
				}
				if (!this.IsLinkClaimAnonymousLink)
				{
					ULS.SendTraceTag(24966818U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateAuthKey: Not a link claim anonymous link.");
					return true;
				}
				ULS.SendTraceTag(24966815U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateAuthKey: Link claim based anonymous link. Getting the link guest user from AuthKey.");
				byte[] authKeyBytesFromString = SPShareTokenConverter.GetAuthKeyBytesFromString(this.m_activeShare.AuthKey);
				SPUser anonymousGuestUser = SPGuestSharingHandler.GetAnonymousGuestUser(adminWeb, authKeyBytesFromString);
				if (anonymousGuestUser == null)
				{
					string text2 = "SPShareByLinkHandler.ValidateAuthKey: Anonymous guest user not found.";
					ULS.SendTraceTag(24966816U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text2);
					monitor.ExpectedFailure(20547082U, text2, null);
					this.Error = SPSharingLinkHandler.ErrorReason.NoGuestUser;
					return false;
				}
				this.m_guestUserId = anonymousGuestUser.ID;
				this.m_guestUserToken = anonymousGuestUser.UserToken;
				ULS.SendTraceTag(24966817U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateAuthKey: Anonymous guest user found. UserId: '{0}'.", new object[] { this.m_guestUserId });
				return true;
			}

			// Token: 0x0601367B RID: 79483 RVA: 0x00774FDC File Offset: 0x007731DC
			private bool ValidateGuestAccessToken(SPWeb adminWeb, int groupId, SPReliabilityMonitor monitor)
			{
				if (string.IsNullOrEmpty(this.ParsedParameters.GuestAccessToken))
				{
					return false;
				}
				int num = 0;
				if (this.m_type != SPShareByLinkHelper.SharingType.Organization)
				{
					string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(this.m_isReadWrite, this.SharedObjectUniqueId, this.m_type);
					SPUser byLoginNoThrow = adminWeb.SiteUsers.GetByLoginNoThrow(guestUserLogin);
					if (byLoginNoThrow == null)
					{
						string text = "SPShareByLinkHandler.ValidateGuestAccessToken: Guest user not found, document was probably unshared or the admin deleted the user manually";
						ULS.SendTraceTag(24966849U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
						monitor.ExpectedFailure(20256860U, text, null);
						this.Error = SPSharingLinkHandler.ErrorReason.NoGuestUser;
						return false;
					}
					this.m_guestUserId = byLoginNoThrow.ID;
					this.m_guestUserToken = byLoginNoThrow.UserToken;
					num = byLoginNoThrow.ID;
				}
				if (this.ParsedParameters.TokenSchemaRevision > 0 && this.ValidateSharingGroup(adminWeb))
				{
					groupId = this.m_sharingGroup.ID;
				}
				if (!SPShareByLinkHelper.ValidateGuestAccessToken(adminWeb, this.ParsedParameters.GuestAccessToken, this.ParsedParameters.UniqueIdString, num, groupId, this.Expiration, false))
				{
					if (DateTime.UtcNow > this.Expiration)
					{
						string text = "SPShareByLinkHandler.ValidateGuestAccessToken: Invalid guest access token, link has expired";
						ULS.SendTraceTag(24966850U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
						monitor.ExpectedFailure(20256862U, text, null);
						this.Error = SPSharingLinkHandler.ErrorReason.LinkExpired;
					}
					else
					{
						string text = "SPShareByLinkHandler.ValidateGuestAccessToken: Invalid guest access token, document was probably unshared or someone is trying invalid URLs";
						ULS.SendTraceTag(24966851U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
						monitor.ExpectedFailure(20256864U, text, null);
						this.Error = SPSharingLinkHandler.ErrorReason.InvalidHash;
					}
					return false;
				}
				return true;
			}

			// Token: 0x0601367C RID: 79484 RVA: 0x0077513C File Offset: 0x0077333C
			internal bool ValidateToken(SPWeb adminWeb, out ISPShareableByLinkObject sharedObject)
			{
				bool flag;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPShareByLinkHandler.ValidateToken", 20256865U, 20256866U, 20256867U, SPLogType.Engagement, null))
				{
					sharedObject = this.m_shareableObject;
					if (!this.ParsedParameters.IsShareByLinkRequest)
					{
						ULS.SendTraceTag(24966852U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateToken: Not share by link request.");
						throw new InvalidOperationException();
					}
					if (this.sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
					{
						this.sharingManager = new SPSharingManager(adminWeb);
					}
					int num = 0;
					if (this.ParsedParameters.IsShareTokenEnabledLink)
					{
						if (this.GetStoredShareByAuthKey(adminWeb, this.SharedObjectUniqueId, this.m_isFolder, this.ParsedParameters.AuthKey) == null)
						{
							string text = "SPShareByLinkHandler.ValidateToken: Share specified by Share Token could not be found";
							ULS.SendTraceTag(24966854U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
							spreliabilityMonitor.ExpectedFailure(20509859U, text, null);
							this.Error = SPSharingLinkHandler.ErrorReason.NoValidLink;
							return false;
						}
						if (!this.ValidateShareableObject(adminWeb))
						{
							string text = "SPShareByLinkHandler.ValidateToken: Shared object not found";
							ULS.SendTraceTag(24966853U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
							spreliabilityMonitor.ExpectedFailure(20509857U, text, null);
							this.Error = SPSharingLinkHandler.ErrorReason.ItemNotFound;
							return false;
						}
						this.m_linkKind = this.m_activeShare.ShareKind;
						this.m_expirationTime = this.m_activeShare.ExpirationDateTime ?? DateTime.MaxValue;
						this.GetShareTypeAndAccessLevel(this.m_activeShare, out this.m_type, out this.m_isReadWrite);
						if (this.m_activeShare.AllowAnonymous && (!this.m_shareableObject.IsContainer || this.m_shareableObject.Item == null || this.m_shareableObject.Item.ServerRedirected) && !this.m_activeShare.HasLinkClaim)
						{
							string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(this.m_isReadWrite, this.SharedObjectUniqueId, this.m_type);
							SPUser byLoginNoThrow = adminWeb.SiteUsers.GetByLoginNoThrow(guestUserLogin);
							this.m_guestUserId = byLoginNoThrow.ID;
							this.m_guestUserToken = byLoginNoThrow.UserToken;
						}
					}
					if (this.m_activeShare != null && !SPKillSwitch.IsActivated(SPShareByLinkHandler.SPShareHandler.IsSharingLinksEnabledCheckKillswitchId, "8/14/2017", "IsSharingLinksEnabled Check"))
					{
						if (!this.IsSharingLinksEnabled(adminWeb, this.m_activeShare, spreliabilityMonitor))
						{
							return false;
						}
					}
					else if (this.m_type == SPShareByLinkHelper.SharingType.Organization)
					{
						if (!adminWeb.EnableCompanyWideSharingLinks)
						{
							string text = "SPShareByLinkHandler.ValidateToken: Requested Organization link while CompanyWideSharingLinks is DISABLED.";
							ULS.SendTraceTag(24966855U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
							spreliabilityMonitor.ExpectedFailure(20256897U, text, null);
							this.Error = SPSharingLinkHandler.ErrorReason.CSLDisabled;
							return false;
						}
					}
					else if (!adminWeb.Site.ShareByLinkEnabled)
					{
						string text = "SPShareByLinkHandler.ValidateToken: Sharing disabled at SPSite level - SPSite.ShareByLinkEnabled is false";
						ULS.SendTraceTag(24966856U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
						spreliabilityMonitor.ExpectedFailure(20256899U, text, null);
						this.Error = SPSharingLinkHandler.ErrorReason.SharingDisabled;
						return false;
					}
					if (!this.ValidateGuestAccessToken(adminWeb, num, spreliabilityMonitor) && !this.ValidateAuthKey(adminWeb, this.LinkKind, spreliabilityMonitor))
					{
						string text = "SPShareByLinkHandler.ValidateToken: Could not validate Token or AuthKey";
						spreliabilityMonitor.ExpectedFailure(20256900U, text, null);
						flag = false;
					}
					else
					{
						ULS.SendTraceTag(24966857U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler::ValidateToken - Validate sharing link token using sharing objects.");
						if (!this.ValidateShareableObject(adminWeb))
						{
							spreliabilityMonitor.ExpectedFailure(20256902U, "SPShareByLinkHandler.ValidateToken: Could not validate the shareable object.", null);
							flag = false;
						}
						else
						{
							if (string.IsNullOrEmpty(this.ParsedParameters.AuthKey))
							{
								if (this.LinkKind != SharingLinkKind.Uninitialized && this.LinkKind != SharingLinkKind.Flexible && this.LinkKind != SharingLinkKind.Direct && this.m_activeShare == null)
								{
									SPShareCollection spshareCollection = ((this.sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(this.m_shareableObject, new SharingLinkKind?(this.LinkKind), SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares, null) : this.sharingManager.GetSPShareCollection(this.m_shareableObject, new SharingLinkKind?(this.LinkKind), SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares));
									SPShare spshare = null;
									if (spshareCollection != null && spshareCollection.Any<SPShare>())
									{
										spshare = spshareCollection.FirstOrDefault<SPShare>();
									}
									if (spshare != null && spshare.IsActive)
									{
										this.m_activeShare = spshare;
									}
								}
							}
							else if (this.m_activeShare == null)
							{
								SPShare spshare2 = ((this.sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(this.m_shareableObject, this.ParsedParameters.AuthKey, null) : this.sharingManager.GetSPShareByAuthKey(this.m_shareableObject, this.ParsedParameters.AuthKey));
								if (spshare2 != null && spshare2.IsActive)
								{
									this.m_activeShare = spshare2;
								}
							}
							if (this.m_activeShare == null)
							{
								string text = string.Format(CultureInfo.InvariantCulture, "SPShareByLinkHandler.ValidateToken: No valid {0} {1} link found", new object[]
								{
									(this.m_type == SPShareByLinkHelper.SharingType.Default) ? "Anonymous" : "Organization",
									this.m_isReadWrite ? "edit" : "read"
								});
								ULS.SendTraceTag(24966858U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
								spreliabilityMonitor.ExpectedFailure(20256904U, text, null);
								this.Error = SPSharingLinkHandler.ErrorReason.NoValidLink;
								flag = false;
							}
							else if (!SPShareByLinkHelper.ValidateExpiration(adminWeb.Site.SiteSubscription, this.m_activeShare))
							{
								string text = "SPShareByLinkHandler.ValidateToken: failed expiration validation";
								ULS.SendTraceTag(24966859U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
								spreliabilityMonitor.ExpectedFailure(20256906U, text, null);
								this.Error = SPSharingLinkHandler.ErrorReason.FailedAdminRequiredExpiration;
								flag = false;
							}
							else
							{
								this.m_isValidated = true;
								Dictionary<string, object> dictionary = new Dictionary<string, object>
								{
									{
										"LinkKind",
										this.m_activeShare.ShareKind
									},
									{
										"ShareId",
										this.m_activeShare.Id
									}
								};
								spreliabilityMonitor.Success(dictionary);
								sharedObject = this.m_shareableObject;
								flag = true;
							}
						}
					}
				}
				return flag;
			}

			// Token: 0x0601367D RID: 79485 RVA: 0x007756D4 File Offset: 0x007738D4
			private bool IsSharingLinksEnabled(SPWeb adminWeb, SPShare activeShare, SPReliabilityMonitor monitor)
			{
				if (activeShare.ShareKind == SharingLinkKind.OrganizationView || activeShare.ShareKind == SharingLinkKind.OrganizationEdit)
				{
					if (adminWeb.EnableCompanyWideSharingLinks)
					{
						return true;
					}
					string text = "IsSharingLinksEnabledOnSite: Requested Organization link while CompanyWideSharingLinks is DISABLED.";
					ULS.SendTraceTag(24966860U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
					monitor.ExpectedFailure(24262529U, text, null);
					this.Error = SPSharingLinkHandler.ErrorReason.CSLDisabled;
					return false;
				}
				else if (activeShare.AllowAnonymous)
				{
					if (adminWeb.Site.ShareByLinkEnabled)
					{
						return true;
					}
					string text = "IsSharingLinksEnabledOnSite: Sharing disabled at SPSite level - SPSite.ShareByLinkEnabled is false";
					ULS.SendTraceTag(24966861U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
					monitor.ExpectedFailure(24262531U, text, null);
					this.Error = SPSharingLinkHandler.ErrorReason.SharingDisabled;
					return false;
				}
				else
				{
					if (!activeShare.AllowExternalUsers)
					{
						ULS.SendTraceTag(24966863U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "IsSharingLinksEnabledOnSite: Unexpected code path. SPShare.Id is [{0}]", new object[] { activeShare.Id });
						return true;
					}
					if (activeShare.HasOnlyExternalGuestInvitees)
					{
						ULS.SendTraceTag(24966862U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "IsSharingLinksEnabledOnSite: HasOnlyExternalGuestInvitees is true");
						return this.AreExternalGuestsAllowed(adminWeb, false, monitor);
					}
					return true;
				}
			}

			// Token: 0x0601367E RID: 79486 RVA: 0x007757D4 File Offset: 0x007739D4
			private bool AreExternalGuestsAllowed(SPWeb web, bool isEmailAuthGuest = false, SPReliabilityMonitor monitor = null)
			{
				SPCollaborationTypes siteEffectiveCollaborationType = SPSharingSettingsManager.GetSiteEffectiveCollaborationType(web.Site);
				if (siteEffectiveCollaborationType == SPCollaborationTypes.Extranet || siteEffectiveCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink || (!isEmailAuthGuest && siteEffectiveCollaborationType == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly))
				{
					return true;
				}
				string text = "IsSharingLinksEnabledOnSite: AllowExternalUsers disabled at SPSite level. siteEffectiveCollaborationType=" + siteEffectiveCollaborationType.ToString();
				ULS.SendTraceTag(24966864U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
				if (monitor != null)
				{
					monitor.ExpectedFailure(24262535U, text, null);
				}
				this.Error = SPSharingLinkHandler.ErrorReason.SharingDisabled;
				return false;
			}

			// Token: 0x0601367F RID: 79487 RVA: 0x00775844 File Offset: 0x00773A44
			internal bool ReInitAndValidateShareableObject(SPWeb web, out ISPShareableByLinkObject sharedObject)
			{
				this.m_shareableObject = null;
				bool flag = this.ValidateShareableObject(web);
				sharedObject = this.m_shareableObject;
				return flag;
			}

			// Token: 0x06013680 RID: 79488 RVA: 0x0077586C File Offset: 0x00773A6C
			internal bool ValidateShareableObject(SPWeb web, out ISPShareableByLinkObject sharedObject)
			{
				bool flag = this.ValidateShareableObject(web);
				sharedObject = this.m_shareableObject;
				return flag;
			}

			// Token: 0x06013681 RID: 79489 RVA: 0x0077588C File Offset: 0x00773A8C
			internal static ISPShareableByLinkObject OpenLinkObject(SPWeb web, SPSharingLinkObjectParam objectParam, bool isForceDownload, out bool isWopiSupported)
			{
				ISPShareableByLinkObject ispshareableByLinkObject = null;
				isWopiSupported = false;
				ULS.SendTraceTag(35673443U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.OpenLinkObject: Opening link object.");
				try
				{
					if (objectParam.IsFolder)
					{
						SPFolder folder = web.GetFolder(objectParam.UniqueId);
						ispshareableByLinkObject = folder;
						if (!isForceDownload && web.Site.WebApplication.UseClaimsAuthentication)
						{
							string text = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(folder) ? "OneNote.Notebook" : folder.ProgID);
							isWopiSupported = SPWOPIHost.IsWOPIEnabled(string.Empty, text, SPWOPIAction.Default, true);
						}
					}
					else
					{
						SPFile file = web.GetFile(objectParam.UniqueId);
						ispshareableByLinkObject = file;
						if (!isForceDownload && web.Site.WebApplication.UseClaimsAuthentication)
						{
							isWopiSupported = SPWOPIHost.IsWOPIEnabled(Path.GetExtension(file.Name), string.Empty, SPWOPIAction.Default, true);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35673472U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.OpenLinkObject: Exception encountered while validating object. Exception: '{0}'.", new object[] { ex });
					return null;
				}
				return ispshareableByLinkObject;
			}

			// Token: 0x06013682 RID: 79490 RVA: 0x00775988 File Offset: 0x00773B88
			private bool ValidateShareableObject(SPWeb web)
			{
				if (this.m_shareableObject == null)
				{
					this.m_shareableObject = SPShareByLinkHandler.SPShareHandler.OpenLinkObject(web, this.ParsedParameters.SharedObject, this.ParsedParameters.IsForceDownloadUrl, out this.m_isWopiSupported);
				}
				this.Error = ((this.m_shareableObject == null) ? SPSharingLinkHandler.ErrorReason.ItemNotFound : this.Error);
				if (this.m_shareableObject == null)
				{
					ULS.SendTraceTag(24966867U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateShareableObject: The shareable object is null.");
				}
				return this.m_shareableObject != null;
			}

			// Token: 0x06013683 RID: 79491 RVA: 0x00775A07 File Offset: 0x00773C07
			private void EnsureInitLinkKindTypeAndWriteState()
			{
				if (this.GetStoredShare() != null)
				{
					this.m_linkKind = this.m_activeShare.ShareKind;
					this.GetShareTypeAndAccessLevel(this.m_activeShare, out this.m_type, out this.m_isReadWrite);
				}
			}

			// Token: 0x06013684 RID: 79492 RVA: 0x00775A98 File Offset: 0x00773C98
			private SPShare GetStoredShare()
			{
				if (!this.ParsedParameters.IsShareByLinkRequest)
				{
					ULS.SendTraceTag(24966868U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShare: Not share by link request.");
					throw new InvalidOperationException("Not a share by link request");
				}
				if (this.m_activeShare == null)
				{
					SPSecurity.RunWithElevatedSiteAndWeb(this.ContextWeb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
					{
						if (string.IsNullOrEmpty(this.ParsedParameters.AuthKey))
						{
							this.GetStoredShareByLinkKind(elevatedWeb, this.SharedObjectUniqueId, this.m_isFolder, this.m_linkKind);
							return;
						}
						this.GetStoredShareByAuthKey(elevatedWeb, this.SharedObjectUniqueId, this.m_isFolder, this.ParsedParameters.AuthKey);
					});
				}
				return this.m_activeShare;
			}

			// Token: 0x06013685 RID: 79493 RVA: 0x00775B00 File Offset: 0x00773D00
			private SPShare GetStoredShareByLinkKind(SPWeb elevatedWeb, Guid objectUniqueId, bool objectIsFolder, SharingLinkKind linkKind)
			{
				if (!this.ParsedParameters.IsShareByLinkRequest)
				{
					ULS.SendTraceTag(24966869U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByLinkKind: Not share by link request.");
					throw new InvalidOperationException("Not a share by link request");
				}
				if (elevatedWeb == null)
				{
					ULS.SendTraceTag(24966870U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByLinkKind: The elevatedWeb is null.");
					throw new ArgumentNullException("elevatedWeb");
				}
				if (objectUniqueId == Guid.Empty)
				{
					ULS.SendTraceTag(24966871U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByLinkKind: The elevatedWeb is null or empty.");
					throw new ArgumentNullException("objectUniqueId");
				}
				if (linkKind == SharingLinkKind.Uninitialized)
				{
					ULS.SendTraceTag(24966872U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByLinkKind: The linkKind is not intialized.");
					throw new InvalidOperationException("linkKind cannot be Uninitialized");
				}
				if (this.sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
				{
					this.sharingManager = new SPSharingManager(elevatedWeb);
				}
				if (this.m_activeShare == null)
				{
					ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(elevatedWeb, objectUniqueId, objectIsFolder);
					SPShare spshare = null;
					SPShareCollection spshareCollection = ((this.sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(ispshareableByLinkObject, new SharingLinkKind?(linkKind), SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares, null) : this.sharingManager.GetSPShareCollection(ispshareableByLinkObject, new SharingLinkKind?(linkKind), SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares));
					if (spshareCollection != null && spshareCollection.Any<SPShare>())
					{
						spshare = spshareCollection.FirstOrDefault<SPShare>();
					}
					if (spshare != null && spshare.IsActive)
					{
						this.m_activeShare = spshare;
					}
				}
				return this.m_activeShare;
			}

			// Token: 0x06013686 RID: 79494 RVA: 0x00775C38 File Offset: 0x00773E38
			private SPShare GetStoredShareByAuthKey(SPWeb elevatedWeb, Guid objectUniqueId, bool objectIsFolder, string authKey)
			{
				if (!this.ParsedParameters.IsShareByLinkRequest)
				{
					ULS.SendTraceTag(24966873U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByAuthKey: Not share by link request.");
					throw new InvalidOperationException("Not a share by link request");
				}
				if (elevatedWeb == null)
				{
					ULS.SendTraceTag(24966874U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByAuthKey: The elevatedWeb is null.");
					throw new ArgumentNullException("elevatedWeb");
				}
				if (this.sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
				{
					this.sharingManager = new SPSharingManager(elevatedWeb);
				}
				if (objectUniqueId == Guid.Empty)
				{
					ULS.SendTraceTag(24966875U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByAuthKey: The elevatedWeb is null or empty.");
					throw new ArgumentNullException("objectUniqueId");
				}
				if (string.IsNullOrEmpty(this.ParsedParameters.AuthKey))
				{
					ULS.SendTraceTag(24966876U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByAuthKey: The auth is null or empty.");
					throw new ArgumentNullException("authKey");
				}
				if (this.m_activeShare == null)
				{
					ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(elevatedWeb, objectUniqueId, objectIsFolder);
					SPShare spshare = ((this.sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(ispshareableByLinkObject, authKey, null) : this.sharingManager.GetSPShareByAuthKey(ispshareableByLinkObject, authKey));
					if (spshare != null && spshare.IsActive)
					{
						this.m_activeShare = spshare;
					}
				}
				return this.m_activeShare;
			}

			// Token: 0x06013687 RID: 79495 RVA: 0x00775D60 File Offset: 0x00773F60
			private void GetShareTypeAndAccessLevel(SPShare share, out SPShareByLinkHelper.SharingType sharingType, out bool isWriteAccess)
			{
				SharingLinkKind shareKind = share.ShareKind;
				sharingType = SPShareByLinkHelper.SharingType.Default;
				isWriteAccess = false;
				switch (shareKind)
				{
				case SharingLinkKind.OrganizationView:
					sharingType = SPShareByLinkHelper.SharingType.Organization;
					isWriteAccess = false;
					return;
				case SharingLinkKind.OrganizationEdit:
					sharingType = SPShareByLinkHelper.SharingType.Organization;
					isWriteAccess = true;
					return;
				case SharingLinkKind.AnonymousView:
					sharingType = SPShareByLinkHelper.SharingType.Default;
					isWriteAccess = false;
					return;
				case SharingLinkKind.AnonymousEdit:
					sharingType = SPShareByLinkHelper.SharingType.Default;
					isWriteAccess = true;
					return;
				case SharingLinkKind.Flexible:
					if (share.AllowAnonymous)
					{
						sharingType = SPShareByLinkHelper.SharingType.Default;
					}
					else if (share.LinkGrantsShareMembership)
					{
						sharingType = SPShareByLinkHelper.SharingType.Organization;
					}
					isWriteAccess = SPSharingPermissionsHelper.RoleDefinitionIncludesEditAccess(share.SharingGroupRoleDefinition);
					return;
				default:
					return;
				}
			}

			// Token: 0x06013688 RID: 79496 RVA: 0x00775DDC File Offset: 0x00773FDC
			private SPGroup EnsureSharingGroup(SPWeb adminWeb, ISPShareableByLinkObject shareableObject)
			{
				if (!this.ParsedParameters.IsShareByLinkRequest)
				{
					ULS.SendTraceTag(24966939U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.EnsureSharingGroup: Not share by link request.");
					throw new InvalidOperationException();
				}
				if (this.m_sharingGroup != null)
				{
					return this.m_sharingGroup;
				}
				if (this.sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
				{
					this.sharingManager = new SPSharingManager(adminWeb);
				}
				if (this.m_activeShare == null)
				{
					if (string.IsNullOrEmpty(this.ParsedParameters.AuthKey))
					{
						SPShareCollection spshareCollection = ((this.sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(shareableObject, new SharingLinkKind?(this.LinkKind), SPShareCollectionQuerySettings.ActiveShares, null) : this.sharingManager.GetSPShareCollection(shareableObject, new SharingLinkKind?(this.LinkKind), SPShareCollectionQuerySettings.ActiveShares));
						if (spshareCollection != null && spshareCollection.Any<SPShare>())
						{
							this.m_activeShare = spshareCollection.FirstOrDefault<SPShare>();
						}
					}
					else
					{
						SPShare spshare = ((this.sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(shareableObject, this.ParsedParameters.AuthKey, null) : this.sharingManager.GetSPShareByAuthKey(shareableObject, this.ParsedParameters.AuthKey));
						if (spshare != null && spshare.IsActive)
						{
							this.m_activeShare = spshare;
						}
					}
				}
				if (this.m_activeShare != null)
				{
					this.m_sharingGroup = this.m_activeShare.SharingGroup;
				}
				return this.m_sharingGroup;
			}

			// Token: 0x06013689 RID: 79497 RVA: 0x00775F10 File Offset: 0x00774110
			private bool ValidateSharingGroup(SPWeb adminWeb)
			{
				if (!this.ParsedParameters.IsShareByLinkRequest)
				{
					ULS.SendTraceTag(24966940U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateSharingGroup: Not share by link request.");
					throw new InvalidOperationException();
				}
				if (this.sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
				{
					this.sharingManager = new SPSharingManager(adminWeb);
				}
				if (!this.ValidateShareableObject(adminWeb))
				{
					return false;
				}
				if (this.m_activeShare == null)
				{
					if (string.IsNullOrEmpty(this.ParsedParameters.AuthKey))
					{
						if (this.LinkKind != SharingLinkKind.Uninitialized && this.LinkKind != SharingLinkKind.Flexible && this.LinkKind != SharingLinkKind.Direct)
						{
							SPShareCollection spshareCollection = ((this.sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(this.m_shareableObject, new SharingLinkKind?(this.LinkKind), SPShareCollectionQuerySettings.ActiveShares, null) : this.sharingManager.GetSPShareCollection(this.m_shareableObject, new SharingLinkKind?(this.LinkKind), SPShareCollectionQuerySettings.ActiveShares));
							if (spshareCollection != null && spshareCollection.Any<SPShare>())
							{
								this.m_activeShare = spshareCollection.FirstOrDefault<SPShare>();
							}
						}
					}
					else
					{
						SPShare spshare = ((this.sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(this.m_shareableObject, this.ParsedParameters.AuthKey, null) : this.sharingManager.GetSPShareByAuthKey(this.m_shareableObject, this.ParsedParameters.AuthKey));
						if (spshare != null && spshare.IsActive)
						{
							this.m_activeShare = spshare;
						}
					}
				}
				if (this.m_activeShare != null && this.m_activeShare.SharingGroup != null)
				{
					this.m_sharingGroup = this.m_activeShare.SharingGroup;
					return true;
				}
				return false;
			}

			// Token: 0x0601368A RID: 79498 RVA: 0x00776080 File Offset: 0x00774280
			private bool GrantPermissionsToUser(SPWeb adminWeb, string userLoginName, SPUser user, SPPrincipalInfo principalInfo)
			{
				bool flag = false;
				Dictionary<string, object> dictionary = new Dictionary<string, object>
				{
					{ "SharingType", this.SharingType },
					{ "IsReadWrite", this.IsReadWriteRequest }
				};
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPShareByLinkHandler.GrantPermissionsToUser()", 20256923U, 20256924U, 20256925U, SPLogType.Engagement, dictionary))
				{
					try
					{
						bool flag2 = false;
						flag = this.AddUserToSharingLinkGroup(adminWeb, user, principalInfo, userLoginName, out flag2);
						if (flag)
						{
							ULS.SendTraceTag(24966941U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GrantPermissionsToUser: Item Reference entry point for sharing item with UniqueId [{0}].", new object[] { this.Item.UniqueId });
							if (this.Item.ParentList != null && this.Item.ParentList.ParentWeb != null && this.Item.ParentList.ParentWeb.RoleAssignments != null && this.Item.ParentList.ParentWeb.RoleAssignments.TryGetByPrincipalId(this.m_sharingGroup.ID) == null)
							{
								if (user != null)
								{
									SPUserUtility.AddToLimitedAccessSystemGroup(adminWeb, this.Item, user);
								}
								else
								{
									SPUserUtility.AddToLimitedAccessSystemGroup(adminWeb, this.Item, adminWeb.SiteUsers.GetByLoginNoThrow(principalInfo.LoginName));
								}
							}
							spreliabilityMonitor.Success(null);
						}
						else
						{
							string text = string.Format(CultureInfo.InvariantCulture, "SPShareByLinkHandler.GrantPermissionsToUser: Failed to grant user permissions to document. User: '{0}', Permission: '{1}', DocumentId: '{2}'.", new object[]
							{
								userLoginName,
								this.IsReadWriteRequest ? "Contributor" : "Reader",
								this.Item.UniqueId
							});
							this.Error = SPSharingLinkHandler.ErrorReason.GrantPermissionsToUserFailure;
							spreliabilityMonitor.UnexpectedFailure(20256926U, text, null);
						}
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(24966943U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GrantPermissionsToUser: Exception encountered while granting permissions. User: '{0}', Exception: '{1}'.", new object[] { userLoginName, ex });
						this.Error = SPSharingLinkHandler.ErrorReason.GrantPermissionsToUserFailure;
						spreliabilityMonitor.UnexpectedFailure(20256928U, ex, null);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(24966944U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GrantPermissionsToUser: Exception encountered while granting permissions. User: '{0}', Exception: '{1}'", new object[] { userLoginName, ex2 });
						this.Error = SPSharingLinkHandler.ErrorReason.GrantPermissionsToUserFailure;
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
					}
				}
				return flag;
			}

			// Token: 0x0601368B RID: 79499 RVA: 0x0077630C File Offset: 0x0077450C
			private bool EnsureAnonymousGuestUserSessionAccessToItem(SPWeb itemWeb)
			{
				if (!this.IsAnonymousLink)
				{
					throw new InvalidOperationException("Should not ensure anonymous user access against non-anonymous link.");
				}
				throw new NotImplementedException("Not supported in on-premise version.");
			}

			// Token: 0x0601368C RID: 79500 RVA: 0x0077632C File Offset: 0x0077452C
			private void SendSharedWithInformation(SPWeb adminWeb, SPUser user, SPPrincipalInfo principalInfo)
			{
				if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceEntryPointsKillSwitch, "1/16/2018", "CILItemReferenceEntryPointsKillSwitch"))
				{
					IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_EntryPoints, SPOperationId.ItemReference_EntryPoints_SPShareHandler);
					try
					{
						try
						{
							this.SendSharedWithInformationInternal(adminWeb, user, principalInfo);
							itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(24966947U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", new object[] { ex });
							itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
						}
						return;
					}
					finally
					{
						SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SendSharedWithInformation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Sharing\\SPShareHandler.cs", 2857);
					}
				}
				try
				{
					this.SendSharedWithInformationInternal(adminWeb, user, principalInfo);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(34997380U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", new object[] { ex2 });
				}
			}

			// Token: 0x0601368D RID: 79501 RVA: 0x00776434 File Offset: 0x00774634
			private void SendSharedWithInformationInternal(SPWeb adminWeb, SPUser user, SPPrincipalInfo principalInfo)
			{
				SPUser spuser = user;
				if (spuser == null)
				{
					ULS.SendTraceTag(24966976U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SendSharedWithInformationInternal: the user is null.");
					if (principalInfo != null)
					{
						spuser = adminWeb.Users.GetByLoginNoThrow(principalInfo.LoginName);
						if (spuser == null)
						{
							ULS.SendTraceTag(24966977U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Can not get user by login [{0}], fall back to email [{1}].", new object[] { principalInfo.LoginName, principalInfo.Email });
							spuser = adminWeb.Users.GetByEmail(principalInfo.Email);
						}
					}
				}
				if (spuser != null)
				{
					return;
				}
				ULS.SendTraceTag(24966978U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SendSharedWithInformationInternal: Can not get a SPUser, so skip sending message.");
			}

			// Token: 0x0601368E RID: 79502 RVA: 0x007764D0 File Offset: 0x007746D0
			private bool AddUserToSharingLinkGroup(SPWeb adminWeb, SPUser currentUser, SPPrincipalInfo principalInfo, string currentUserLoginName, out bool sharingLinksGroupReady)
			{
				sharingLinksGroupReady = false;
				bool flag = false;
				ULS.SendTraceTag(24966979U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Ensuring the hidden sharing links group and its role assignment.");
				bool allowUnsafeUpdates = adminWeb.AllowUnsafeUpdates;
				bool allowUnsafeUpdates2 = this.Item.Web.AllowUnsafeUpdates;
				try
				{
					if (this.sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
					{
						this.sharingManager = new SPSharingManager(adminWeb);
					}
					adminWeb.AllowUnsafeUpdates = true;
					this.Item.Web.AllowUnsafeUpdates = true;
					string text = string.Empty;
					if (this.m_sharingGroup == null)
					{
						if (this.m_shareableObject == null && !this.ValidateShareableObject(adminWeb))
						{
							return false;
						}
						if (this.m_activeShare == null)
						{
							if (string.IsNullOrEmpty(this.ParsedParameters.AuthKey))
							{
								SPShareCollection spshareCollection = ((this.sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(this.m_shareableObject, new SharingLinkKind?(this.LinkKind), SPShareCollectionQuerySettings.ActiveShares, null) : this.sharingManager.GetSPShareCollection(this.m_shareableObject, new SharingLinkKind?(this.LinkKind), SPShareCollectionQuerySettings.ActiveShares));
								if (spshareCollection != null && spshareCollection.Any<SPShare>())
								{
									this.m_activeShare = spshareCollection.FirstOrDefault<SPShare>();
								}
							}
							else
							{
								SPShare spshare = ((this.sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(this.m_shareableObject, this.ParsedParameters.AuthKey, null) : this.sharingManager.GetSPShareByAuthKey(this.m_shareableObject, this.ParsedParameters.AuthKey));
								if (spshare != null && spshare.IsActive)
								{
									this.m_activeShare = spshare;
								}
							}
						}
						if (this.m_activeShare != null && this.m_activeShare.SharingGroup != null)
						{
							this.m_sharingGroup = this.m_activeShare.SharingGroup;
						}
					}
					if (this.m_sharingGroup != null)
					{
						text = this.m_activeShare.SharingGroup.Name;
						bool allowUnsafeUpdates3 = this.m_sharingGroup.ParentWeb.AllowUnsafeUpdates;
						try
						{
							this.m_sharingGroup.ParentWeb.AllowUnsafeUpdates = true;
							if (SPKillSwitch.IsActivated(SPShareByLinkHandler.SPShareHandler.PreventSelfHealingSharingPrincipalAccessKillswitchId, "3/2/2018", "Sharing_PreventSelfHealingSharingPrincipalAccess"))
							{
								sharingLinksGroupReady = SPShareByLinkHelper.EnsureSharingPrincipalSecurableAccess(adminWeb, this.Item, this.m_sharingGroup, this.IsReadWriteRequest ? Role.Edit : Role.View, false);
							}
							else
							{
								sharingLinksGroupReady = SPShareByLinkHelper.CheckSharingPrincipalSecurableAccess(adminWeb, this.Item, this.m_sharingGroup, this.IsReadWriteRequest ? Role.Edit : Role.View);
							}
							if (sharingLinksGroupReady)
							{
								if (currentUser != null)
								{
									ULS.SendTraceTag(24966980U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Attempting to add user to sharing links group. User: '{0}', Group: '{1}'.", new object[] { currentUser.LoginName, text });
									if (currentUser.IsShareByLinkGuestUser || SPGuestSharingHelper.IsAnonymousGuestUsername(currentUser.LoginName))
									{
										ULS.SendTraceTag(25031177U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Cannot add anonymous user to sharing link group.", new object[] { currentUser.LoginName });
										throw new InvalidOperationException("Cannot add anonymous user to sharing link group.");
									}
									SPGroup byID = adminWeb.SiteGroups.GetByID(this.m_sharingGroup.ID);
									byID.Users.AddUser(currentUser);
									ULS.SendTraceTag(24966981U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.AddUserToSharingLinkGroup: User was added to sharing links group. User: '{0}', Group: '{1}'.", new object[] { currentUser.LoginName, text });
								}
								else
								{
									ULS.SendTraceTag(24966982U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Attempting to add user to sharing links group. User: '{0}', Group: '{1}'.", new object[] { principalInfo.LoginName, text });
									SPGroup byID2 = adminWeb.SiteGroups.GetByID(this.m_sharingGroup.ID);
									byID2.Users.Add(principalInfo.LoginName, principalInfo.Email, principalInfo.DisplayName, string.Empty);
									ULS.SendTraceTag(24966983U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.AddUserToSharingLinkGroup: User was added to sharing links group via PrincipalInfo. User: '{0}', Group: '{1}'.", new object[] { principalInfo.LoginName, text });
								}
								flag = true;
							}
							else
							{
								ULS.SendTraceTag(24966984U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Sharing links group was not ready on the ACL, user not added to group");
							}
							goto IL_03DD;
						}
						finally
						{
							this.m_sharingGroup.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates3;
						}
					}
					ULS.SendTraceTag(24966985U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Sharing links group was not found, user not added to group");
					IL_03DD:;
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(24966986U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Exception encountered while granting group permissions. User: '{0}', Message: '{1}'.", new object[] { currentUserLoginName, ex.Message });
				}
				finally
				{
					this.Item.Web.AllowUnsafeUpdates = allowUnsafeUpdates2;
					adminWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
				return flag;
			}

			// Token: 0x0601368F RID: 79503 RVA: 0x0077695C File Offset: 0x00774B5C
			private bool AssignRoleToUser(SPWeb adminWeb, string userLoginName)
			{
				bool flag = false;
				List<UserSharingResult> list = new List<UserSharingResult>();
				Role role = (this.IsReadWriteRequest ? Role.Edit : Role.View);
				List<UserRoleAssignment> list2 = new List<UserRoleAssignment>();
				list2.Add(new UserRoleAssignment(userLoginName, role));
				bool allowUnsafeUpdates = adminWeb.AllowUnsafeUpdates;
				bool allowUnsafeUpdates2 = this.Item.Web.AllowUnsafeUpdates;
				try
				{
					adminWeb.AllowUnsafeUpdates = true;
					this.Item.Web.AllowUnsafeUpdates = true;
					bool flag2 = SPDocumentSharingManager.ChangePermissions(adminWeb, this.Item, list2, true, null, true, false, list, false, null, false, false);
					if (flag2 && list.Count == 1 && list[0].Status)
					{
						flag = true;
						SPAudit.WriteAuditEvent(adminWeb, adminWeb.Url, SPAuditItemType.Document, SPAuditEventType.SecRoleBindUpdate, "GuestAccess", "GuestAccess.EnsureUserAccessToFileItem", string.Format(CultureInfo.InvariantCulture, "<Sharer>System Account</Sharer><Sharees>{0}</Sharees><Role>{1}</Role>", new object[]
						{
							userLoginName,
							this.IsReadWriteRequest ? Role.Edit : Role.View
						}));
					}
					else
					{
						ULS.SendTraceTag(24966987U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.AssignRoleToUser: Failed to grant permission to signed in user. Result: '{0}', UpdateResults.Count: '{1}', SharingStatus: '{2}'.", new object[]
						{
							flag2,
							list.Count,
							(list.Count > 0) ? list[0].Status.ToString() : "N/A"
						});
					}
				}
				finally
				{
					this.Item.Web.AllowUnsafeUpdates = allowUnsafeUpdates2;
					adminWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
				return flag;
			}

			// Token: 0x06013690 RID: 79504 RVA: 0x00776AE4 File Offset: 0x00774CE4
			private static SPPrincipalInfo GetPrincipalInfo(SPWeb web, string userLoginName)
			{
				SPPrincipalInfo spprincipalInfo = null;
				try
				{
					spprincipalInfo = SPUtility.ResolvePrincipal(web, userLoginName, SPPrincipalType.All, SPPrincipalSource.All, null, false);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24966988U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.GetPrincipalInfo: Exception encountered while resolving principal. UserName: '{0}', Message: '{1}'.", new object[] { userLoginName, ex.Message });
				}
				return spprincipalInfo;
			}

			// Token: 0x0400CA50 RID: 51792
			private const string MembershipProviderName = "membership";

			// Token: 0x0400CA51 RID: 51793
			private readonly SPSharingLinkParsedParameters m_parsedParameters;

			// Token: 0x0400CA52 RID: 51794
			private readonly SPWeb m_contextWeb;

			// Token: 0x0400CA53 RID: 51795
			private bool m_isValidated;

			// Token: 0x0400CA54 RID: 51796
			private bool m_isAnonymousLink;

			// Token: 0x0400CA55 RID: 51797
			private bool m_isFolder;

			// Token: 0x0400CA56 RID: 51798
			private bool m_isReadWrite;

			// Token: 0x0400CA57 RID: 51799
			private bool m_isWopiSupported;

			// Token: 0x0400CA58 RID: 51800
			private DateTime m_expirationTime = DateTime.MinValue;

			// Token: 0x0400CA59 RID: 51801
			private SPShareByLinkHelper.SharingType m_type;

			// Token: 0x0400CA5A RID: 51802
			private SharingLinkKind m_linkKind;

			// Token: 0x0400CA5B RID: 51803
			private bool m_requiresAdditionalInteraction;

			// Token: 0x0400CA5C RID: 51804
			private bool m_authenticateAsEmailAuth;

			// Token: 0x0400CA5D RID: 51805
			private bool m_authenticatedUsingEmailAuth;

			// Token: 0x0400CA5E RID: 51806
			private bool m_preventRedemption;

			// Token: 0x0400CA5F RID: 51807
			private ISPShareableByLinkObject m_shareableObject;

			// Token: 0x0400CA60 RID: 51808
			private SPShare m_activeShare;

			// Token: 0x0400CA61 RID: 51809
			private SPGroup m_sharingGroup;

			// Token: 0x0400CA62 RID: 51810
			private int m_guestUserId;

			// Token: 0x0400CA63 RID: 51811
			private SPUserToken m_guestUserToken;

			// Token: 0x0400CA64 RID: 51812
			private SPUser m_signedInEmailAuthGuestReplacementForCurrentUser;

			// Token: 0x0400CA65 RID: 51813
			private string m_invitationCheckedAddress = string.Empty;

			// Token: 0x0400CA66 RID: 51814
			private string m_accountShouldSignInAs = string.Empty;

			// Token: 0x0400CA67 RID: 51815
			private SPSharingManager sharingManager;

			// Token: 0x0400CA68 RID: 51816
			private static readonly Guid ItemReferenceDisableSendSharedWithInformationInSPShareByLinkHandler = new Guid("8C9CD394-C076-4C07-BDFA-FC990F128DF0");

			// Token: 0x0400CA69 RID: 51817
			private static readonly Guid IsSharingLinksEnabledCheckKillswitchId = new Guid("95BC05D0-AE93-42BE-8436-293A9A091FDF");

			// Token: 0x0400CA6A RID: 51818
			private static readonly Guid PeopleSharingLinkLookupTenantUserBeforeTOAACodeKillswitchId = new Guid("A8E1B0D2-BDBF-4279-B8F9-7BDA390DEFAA");

			// Token: 0x0400CA6B RID: 51819
			private static readonly Guid PreventAddingUserToSharingLinkGroupIfAlreadyHasAccessToGroupKillswitchId = new Guid("B37FB3B0-AD09-4A19-ABE8-982DDB181793");

			// Token: 0x0400CA6C RID: 51820
			private static readonly Guid PreventAddingUserToSharingLinkGroupIfGroupIsNotEffectiveKillswitchId = new Guid("DDE8EC41-8E75-4015-A3AE-823F448349AD");

			// Token: 0x0400CA6D RID: 51821
			private static readonly Guid AllowSharingLinkCreatorToUsePSLTheyCreatedKillswitchId = new Guid("BFAE97C3-7CE1-4842-A744-387AEB746FFC");

			// Token: 0x0400CA6E RID: 51822
			private static readonly Guid AllowPSLWithNoInviteesKillswitchId = new Guid("3A9D3E65-AE8B-4739-B586-C444AB1D34B3");

			// Token: 0x0400CA6F RID: 51823
			private static readonly Guid AllowSignInFallbackIfGroupIsInvitedKillswitchId = new Guid("B96B84D7-CBEA-43E0-8C14-4F429E8FB3F5");

			// Token: 0x0400CA70 RID: 51824
			private static readonly Guid UseOrdinalInviteeComparisonsKillswitchId = new Guid("04F39E6A-06B2-4F9C-AB5E-C099457D2FFE");

			// Token: 0x0400CA71 RID: 51825
			private static readonly Guid UseCorrectErrorsForTOAACodeFailuresKillswitchId = new Guid("B3999A8F-9FE8-498A-99F7-1FBDC8495310");

			// Token: 0x0400CA72 RID: 51826
			private static readonly Guid PreventSelfHealingSharingPrincipalAccessKillswitchId = new Guid("4625CF41-0F6E-46C2-88AF-85992E16A7A4");

			// Token: 0x0400CA73 RID: 51827
			private static readonly Guid SkipEmailCheckIfOnlyGroupsInvitedKillswitchId = new Guid("8AD15924-A7AE-48E4-B95B-FDB460D6E061");
		}
	}
}
