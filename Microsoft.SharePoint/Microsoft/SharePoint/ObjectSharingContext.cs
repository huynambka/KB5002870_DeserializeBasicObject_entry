using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Sharing.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E23 RID: 7715
	internal class ObjectSharingContext : SharingBase
	{
		// Token: 0x06013039 RID: 77881 RVA: 0x0075351B File Offset: 0x0075171B
		internal ObjectSharingContext(SharingInput sharingInput)
			: this(sharingInput, true)
		{
		}

		// Token: 0x0601303A RID: 77882 RVA: 0x00753525 File Offset: 0x00751725
		internal ObjectSharingContext(SharingInput sharingInput, bool retrieveSharingInformation)
		{
			this.m_firstAssociatedGroupId = -1;
			this.m_defaultRoleDefinitionId = -1;
			base..ctor(sharingInput);
			this.RetrieveSharingInformation = retrieveSharingInformation;
		}

		// Token: 0x0601303B RID: 77883 RVA: 0x00753543 File Offset: 0x00751743
		internal ObjectSharingContext(SPSecurableObject securableObject, bool retrieveSharingInformation, bool useSimplifiedRoles = true)
		{
			this.m_firstAssociatedGroupId = -1;
			this.m_defaultRoleDefinitionId = -1;
			base..ctor(securableObject, useSimplifiedRoles);
			this.RetrieveSharingInformation = retrieveSharingInformation;
			this.SetupExternalSharingMembers();
			this.InitPage();
			this.Initialize();
		}

		// Token: 0x17005BA0 RID: 23456
		// (get) Token: 0x0601303C RID: 77884 RVA: 0x00753574 File Offset: 0x00751774
		internal SPSiteSubscriptionSharingSettings SiteSubscriptionSharingSettings
		{
			get
			{
				if (this.m_siteSubscriptionSharingSettings == null && base.Web.Site.SiteSubscription != null)
				{
					this.m_siteSubscriptionSharingSettings = base.Web.Site.SiteSubscription.SharingSettings;
				}
				return this.m_siteSubscriptionSharingSettings;
			}
		}

		// Token: 0x0601303D RID: 77885 RVA: 0x007535B1 File Offset: 0x007517B1
		internal bool AclPageAccessRequestMode()
		{
			return this.Settings.AccessRequestMode;
		}

		// Token: 0x0601303E RID: 77886 RVA: 0x007535BE File Offset: 0x007517BE
		internal string AclPageAddToGroupModeName()
		{
			return this.Settings.SharePointSettings.AddToGroupModeName;
		}

		// Token: 0x0601303F RID: 77887 RVA: 0x007535D0 File Offset: 0x007517D0
		internal string AclPageInheritingWebLink()
		{
			return this.Settings.InheritingWebLink;
		}

		// Token: 0x06013040 RID: 77888 RVA: 0x007535DD File Offset: 0x007517DD
		internal bool AclPagePermissionsOnlyMode()
		{
			return this.Settings.PermissionsOnlyMode;
		}

		// Token: 0x17005BA1 RID: 23457
		// (get) Token: 0x06013041 RID: 77889 RVA: 0x007535EA File Offset: 0x007517EA
		private bool FullySupportsAclPropagation
		{
			get
			{
				return base.SupportAclPropagation && !this.AccessRequestMode;
			}
		}

		// Token: 0x17005BA2 RID: 23458
		// (get) Token: 0x06013042 RID: 77890 RVA: 0x007535FF File Offset: 0x007517FF
		// (set) Token: 0x06013043 RID: 77891 RVA: 0x00753607 File Offset: 0x00751807
		private bool RetrieveSharingInformation { get; set; }

		// Token: 0x06013044 RID: 77892 RVA: 0x00753610 File Offset: 0x00751810
		internal string GetPageTitle()
		{
			string text;
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				if (this.Settings.SharePointSettings.ShouldShowLockdownSharingPage)
				{
					text = SPHttpUtility.HtmlEncode(base.GetResourceString("aclinv_LockdownMode_PageTitle", new object[0]));
				}
				else
				{
					string strName = this.m_cba.StrName;
					if (this.FullySupportsAclPropagation)
					{
						text = SPHttpUtility.HtmlEncode(base.GetResourceString("aclinv_PageTitleFormat_withAclPropagation", new object[] { strName }));
					}
					else
					{
						text = SPHttpUtility.HtmlEncode(base.GetResourceString("aclinv_PageTitleFormat", new object[] { strName }));
					}
				}
			}
			else
			{
				text = SPHttpUtility.HtmlEncode(base.GetResourceString("aclinv_pagetitle", new object[0]));
			}
			return text;
		}

		// Token: 0x06013045 RID: 77893 RVA: 0x007536B9 File Offset: 0x007518B9
		internal string AclPageWebLink()
		{
			return SPHttpUtility.NoEncode(this.m_cba.StrWebUrl);
		}

		// Token: 0x06013046 RID: 77894 RVA: 0x007536CB File Offset: 0x007518CB
		internal string AclPageItemName()
		{
			return SPHttpUtility.NoEncode(this.m_cba.StrName);
		}

		// Token: 0x06013047 RID: 77895 RVA: 0x007536E0 File Offset: 0x007518E0
		internal string AclPageItemID()
		{
			if (base.UIMode == AclUIMode.DOCUMENT || base.UIMode == AclUIMode.DOCLIBFOLDER || base.UIMode == AclUIMode.LISTITEM || base.UIMode == AclUIMode.FOLDER)
			{
				return SPHttpUtility.UrlPathEncode(((ItemAcl)this.m_cba).StrItemID, false);
			}
			return string.Empty;
		}

		// Token: 0x06013048 RID: 77896 RVA: 0x00753730 File Offset: 0x00751930
		internal string AclPageListID()
		{
			string text = "";
			if (this.m_list != null)
			{
				ListAcl listAcl = this.m_cba as ListAcl;
				if (listAcl != null)
				{
					text = SPHttpUtility.UrlPathEncode(listAcl.StrListID, false);
				}
				else
				{
					ItemAcl itemAcl = this.m_cba as ItemAcl;
					if (itemAcl != null)
					{
						text = SPHttpUtility.UrlPathEncode(itemAcl.StrListID, false);
					}
				}
			}
			return text;
		}

		// Token: 0x06013049 RID: 77897 RVA: 0x00753799 File Offset: 0x00751999
		internal bool AclPageCanManageLink()
		{
			return SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<bool>(this.MembersCanShareMode, () => this.TargetSecurable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions));
		}

		// Token: 0x0601304A RID: 77898 RVA: 0x007537B2 File Offset: 0x007519B2
		internal string AclPageSharingInformation()
		{
			if (this.IntendedForSharing)
			{
				return this.SerializeSharingInfoToJson(this.GetSharingInformation());
			}
			return string.Empty;
		}

		// Token: 0x0601304B RID: 77899 RVA: 0x007537CE File Offset: 0x007519CE
		internal bool IsMobileView()
		{
			return !string.IsNullOrWhiteSpace(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "objURL"));
		}

		// Token: 0x0601304C RID: 77900 RVA: 0x00753802 File Offset: 0x00751A02
		private SPObjectSharingInformation GetSharingInformation()
		{
			return SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<SPObjectSharingInformation>(this.MembersCanShareMode, () => SPObjectSharingInformation.GetObjectSharingInformation(this.TargetSecurable, true, false, true, true, true, true, true));
		}

		// Token: 0x17005BA3 RID: 23459
		// (get) Token: 0x0601304D RID: 77901 RVA: 0x0075381B File Offset: 0x00751A1B
		internal override SPSecurableObject Securable
		{
			get
			{
				return base.Securable;
			}
		}

		// Token: 0x17005BA4 RID: 23460
		// (get) Token: 0x0601304E RID: 77902 RVA: 0x00753823 File Offset: 0x00751A23
		protected internal override SPBasePermissions RightsRequired
		{
			get
			{
				return LayoutsPageBase.DefaultLayoutsRights;
			}
		}

		// Token: 0x0601304F RID: 77903 RVA: 0x0075382C File Offset: 0x00751A2C
		protected internal override void SetupExternalSharingMembers()
		{
			if (this.m_list != null)
			{
				if (base.UIMode == AclUIMode.DOCUMENT || (base.UIMode == AclUIMode.DOCLIB && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot)) || base.UIMode == AclUIMode.DOCLIBFOLDER || this.IsSharingListItem)
				{
					SPSite site = this.m_list.ParentWeb.Site;
					this.m_shareByLinkEnabled = base.UIMode == AclUIMode.DOCUMENT || base.UIMode == AclUIMode.DOCLIBFOLDER;
					this.m_shareByLinkEnabled = this.m_shareByLinkEnabled && SPSharingSettingsManager.IsShareByLinkAllowed(this.Securable as SPListItem, false);
					this.m_shareByLinkUIEnabled = this.m_shareByLinkEnabled && this.TabbedDialogEnabled && SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site);
					this.m_shareByEmailEnabled = SPSharingSettingsManager.IsShareByEmailAllowed(this.Securable);
					return;
				}
			}
			else if (base.UIMode == AclUIMode.WEB)
			{
				this.m_shareByLinkEnabled = false;
				this.m_shareByEmailEnabled = SPSharingSettingsManager.IsShareByEmailAllowed(this.Securable);
			}
		}

		// Token: 0x06013050 RID: 77904 RVA: 0x00753920 File Offset: 0x00751B20
		internal void Initialize()
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in this.ReferencedGroups)
				{
					SPGroup spgroup = (SPGroup)obj;
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append("\"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ACLAddGroupSubject", new object[]
					{
						spgroup.Name,
						base.Web.Title
					})));
					stringBuilder.Append("\"");
				}
				this.Settings.SharePointSettings.AddToGroupEmailSubjectLines = stringBuilder.ToString();
				stringBuilder.Clear();
				stringBuilder.AppendFormat("\"{0}\"", SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_cba.StrMailSubject));
				this.Settings.SharePointSettings.AddToRoleEmailSubjectLines = stringBuilder.ToString();
			}
		}

		// Token: 0x06013051 RID: 77905 RVA: 0x00753AB8 File Offset: 0x00751CB8
		protected internal override void InitPage()
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				base.PickerSettings.SelectionSet = (this.AddToGroupMode ? "User,SecGroup" : "User,SecGroup,SPGroup");
				base.PickerSettings.AcceptAnyEmailAddresses = this.CanPickerAcceptAnyEmail;
			}
			else
			{
				if (this.MembersCanShareMode)
				{
					ULS.SendTraceTag(7115166U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Aclinv::InitPage(): Sharing dialog - MembersCanShare mode detected.");
					if (base.UIMode == AclUIMode.WEB)
					{
						this.AuditEventType = SPAuditItemType.Web;
					}
					else
					{
						this.AuditEventType = SPAuditItemType.Document;
					}
				}
				base.PickerSettings.PrincipalAccountType = (this.AddToGroupMode ? "User,SecGroup" : "User,SecGroup,SPGroup");
				base.PickerSettings.AllowEmailAddresses = this.CanPickerAcceptAnyEmail;
				base.PickerSettings.AllowOnlyEmailAddresses = SPUtility.IsDutyOfCarePeoplePicker();
			}
			bool isEmailServerSet = SPUtility.IsEmailServerSet(this.TargetWeb);
			this.Settings.CanSendEmail = isEmailServerSet;
			if (SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<bool>(this.MembersCanShareMode, () => (this.UIMode == AclUIMode.DOCUMENT || this.UIMode == AclUIMode.DOCLIBFOLDER || (this.UIMode == AclUIMode.DOCLIB && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot)) || this.IsSharingListItem) && !this.CanGrantPermission && !isEmailServerSet))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ACLAccessRequestOff", new object[0]), -2130575137);
			}
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				this.InitRoleArea();
			}
			this.InitDdlGroup();
			if (isEmailServerSet)
			{
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					this.Settings.SharePointSettings.txtEmailSubjectText = SPResource.GetString(CultureInfo.CurrentCulture, "ACLInviteDefaultSubject", new object[]
					{
						base.Web.CurrentUser.Name,
						this.TargetObjectTitle
					});
					if (SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<bool>(this.MembersCanShareMode, () => this.CanSendLink))
					{
						this.Settings.CanSendLink = this.CanSendLink;
						this.InitRequireSignInLabel();
					}
					base.PickerSettings.VisibleSuggestions = 5;
				}
				else
				{
					this.Settings.SharePointSettings.ifsSendEmailVisible = true;
				}
			}
			if (base.UIMode == AclUIMode.DOCLIB && this.m_list.BaseTemplate == SPListTemplateType.PictureLibrary)
			{
				this.Settings.IsPictureLibrary = true;
			}
			this.InitGivePermissionsSection(isEmailServerSet);
			try
			{
				if (base.Web.CurrentUser.IsShareByEmailGuestUser)
				{
					this.Settings.IsGuestUser = true;
					base.PickerSettings.PrincipalSource = SPPrincipalSource.UserInfoList;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7115167U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.Message);
			}
			this.Settings.AccessRequestMode = this.AccessRequestMode;
			if (!this.MembersCanShareMode && !this.CanGrantPermission && !this.Settings.AccessRequestMode && !this.AddToGroupMode)
			{
				base.PickerSettings.PrincipalSource = SPPrincipalSource.UserInfoList;
			}
			this.Settings.WebUrl = this.AclPageWebLink();
			if (this.m_list != null)
			{
				this.Settings.ListId = this.m_list.ID;
			}
			this.Settings.ItemId = this.AclPageItemID();
			this.Settings.ItemName = this.TargetObjectTitle;
			Uri uri;
			string text;
			ObjectSharingContext.ComputeUniqueSecurableUriAndTitle(this.Securable, out uri, out text);
			if (uri != null)
			{
				this.Settings.ItemUrl = base.Web.GetServerRelativeUrlFromUrl(SPHttpUtility.UrlPathDecode(uri.AbsoluteUri, true), true, false);
			}
			else
			{
				this.Settings.ItemUrl = null;
			}
			this.Settings.SharePointSettings.SharedWithEnabled = this.TabbedDialogEnabled && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharedWithSharingDialogTab);
			if (this.HasStandardRoles)
			{
				this.Settings.HasEditRole = this.StandardRoles.Editor != null;
				this.Settings.HasReadRole = this.StandardRoles.Reader != null;
			}
			this.Settings.SupportsAclPropagation = this.FullySupportsAclPropagation;
			this.Settings.ShowExternalSharingWarning = SPCollaborationTypesHelper.GetShowExternalSharingWarningOnFarm();
			if (base.UIMode == AclUIMode.DOCUMENT || base.UIMode == AclUIMode.DOCLIBFOLDER)
			{
				SPListItem splistItem = this.Securable as SPListItem;
				if (splistItem != null)
				{
					UserSharingCapabilities userSharingCapabilities;
					if (base.SharingInputs != null && base.SharingInputs.PathInfo != null)
					{
						userSharingCapabilities = SPObjectSharingInformation.CanCurrentUserShareDocument(base.SharingInputs.PathInfo);
					}
					else
					{
						userSharingCapabilities = SPObjectSharingInformation.CanCurrentUserShareDocument(splistItem);
					}
					this.Settings.CanCurrentUserShareInternally = (userSharingCapabilities & UserSharingCapabilities.CanShareInternally) == UserSharingCapabilities.CanShareInternally;
					this.Settings.CanCurrentUserShareExternally = (userSharingCapabilities & UserSharingCapabilities.CanShareExternally) == UserSharingCapabilities.CanShareExternally;
					this.Settings.CanCurrentUserRetrieveReadonlyLink = (userSharingCapabilities & UserSharingCapabilities.CanUseReadonlyLink) == UserSharingCapabilities.CanUseReadonlyLink;
					this.Settings.CanCurrentUserManageReadonlyLink = (userSharingCapabilities & UserSharingCapabilities.CanManageReadonlyLink) == UserSharingCapabilities.CanManageReadonlyLink;
					this.Settings.CanCurrentUserRetrieveReadWriteLink = (userSharingCapabilities & UserSharingCapabilities.CanUseReadWriteLink) == UserSharingCapabilities.CanUseReadWriteLink;
					this.Settings.CanCurrentUserManageReadWriteLink = (userSharingCapabilities & UserSharingCapabilities.CanManageReadWriteLink) == UserSharingCapabilities.CanManageReadWriteLink;
					this.Settings.CanCurrentUserRetrieveOrganizationReadonlyLink = (userSharingCapabilities & UserSharingCapabilities.CanUseOrganizationReadonlyLink) == UserSharingCapabilities.CanUseOrganizationReadonlyLink;
					this.Settings.CanCurrentUserManageOrganizationReadonlyLink = (userSharingCapabilities & UserSharingCapabilities.CanManageOrganizationReadonlyLink) == UserSharingCapabilities.CanManageOrganizationReadonlyLink;
					this.Settings.CanCurrentUserRetrieveOrganizationReadWriteLink = (userSharingCapabilities & UserSharingCapabilities.CanUseOrganizationReadWriteLink) == UserSharingCapabilities.CanUseOrganizationReadWriteLink;
					this.Settings.CanCurrentUserManageOrganizationReadWriteLink = (userSharingCapabilities & UserSharingCapabilities.CanManageOrganizationReadWriteLink) == UserSharingCapabilities.CanManageOrganizationReadWriteLink;
				}
			}
			else if (!this.AddToGroupMode)
			{
				this.Settings.CanCurrentUserShareInternally = this.CanGrantPermission || this.MembersCanShareMode;
				this.Settings.CanCurrentUserShareExternally = this.ShareByEmailEnabled;
			}
			if (this.RetrieveSharingInformation)
			{
				this.Settings.ObjectSharingInformation = this.GetSharingInformation();
				this.Settings.CanShareFolder = this.Settings.ObjectSharingInformation.CanBeShared;
			}
			this.Settings.CanSendLink = this.CanSendLink;
			this.Settings.DefaultShareLinkType = this.DefaultShareLinkType;
			this.Settings.DefaultShareLinkPermission = this.DefaultShareLinkPermission;
			this.Settings.PermissionsOnlyMode = this.AddToGroup || this.ShouldHideGroups;
			string text2 = null;
			if (this.FirstUniqueSecurableIfDistinctFromSecurable != null)
			{
				string text3;
				ObjectSharingContext.ComputeUniqueSecurableUriAndTitle(this.FirstUniqueSecurableIfDistinctFromSecurable, out uri, out text3);
				string text4 = ((uri != null) ? SPHttpUtility.UrlPathDecode(uri.AbsoluteUri, true) : null);
				text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\" target=\"_blank\" title=\"{1}\" id=\"inheritingSiteLink\">{1}</a>", new object[]
				{
					SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text4, false)),
					SPHttpUtility.HtmlEncode(text3)
				});
			}
			this.Settings.InheritingWebLink = SPHttpUtility.NoEncode(text2);
			this.Settings.IsUserSiteAdmin = base.Web.CurrentUser.IsSiteAdmin;
			this.Settings.SharePointSettings.IsMobileView = this.IsMobileView();
			this.Settings.SharePointSettings.UserDisplayUrl = base.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Web) + "/userdisp.aspx");
			this.Settings.SharePointSettings.IntendedForSharing = this.IntendedForSharing;
			this.Settings.SharePointSettings.SharingCssLink = SPUtility.MakeBrowserCacheSafeLayoutsUrl("styles/aclinv.css", true);
			List<string> list = new List<string>();
			list.Add(ScriptLink.GetScriptUrl("SP.js", false));
			list.Add(ScriptLink.GetScriptUrl("SP.Runtime.js", false));
			list.Add(ScriptLink.GetScriptUrl("clientforms.js", false));
			list.Add(ScriptLink.GetScriptUrl("clienttemplates.js", false));
			list.Add(ScriptLink.GetScriptUrl("clientpeoplepicker.js", false));
			list.Add(ScriptLink.GetScriptUrl("autofill.js", false));
			list.Add(ScriptLink.GetScriptUrl("SP.Init.js", false));
			this.Settings.SharePointSettings.RequiredScriptFileLinks = list;
			this.Settings.SharePointSettings.AddToGroupModeName = string.Empty;
			if (this.AddToGroupMode)
			{
				this.Settings.SharePointSettings.AddToGroupModeName = SPHttpUtility.HtmlEncode(this.GetAddToGroupModeName());
			}
			if (this.m_list != null)
			{
				SPSiteSubscription siteSubscription = this.m_list.ParentWeb.Site.SiteSubscription;
				this.Settings.RequiredAnonymousLinkExpirationInDays = ((this.SiteSubscriptionSharingSettings != null) ? this.SiteSubscriptionSharingSettings.AnonymousLinkExpirationInDays : SPCollaborationTypesHelper.GetRequireAnonymousLinksExpireInDays(siteSubscription));
			}
			this.Settings.SharePointSettings.PickerProperties.QuerySettings = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.PeoplePickerQuerySettings
			{
				IsSharing = true
			};
			bool stringSubscriptionSettingAsBool = SPCollaborationTypesHelper.GetStringSubscriptionSettingAsBool(SPContext.Current.SiteSubscription, SPCollaborationTypesHelper.PropertyName.EveryoneExceptExternalClaim, true);
			if (!stringSubscriptionSettingAsBool)
			{
				this.Settings.SharePointSettings.PickerProperties.QuerySettings.ExcludeAllUsersOnTenantClaim = !stringSubscriptionSettingAsBool;
			}
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn())
			{
				this.Settings.BlockPeoplePickerAndSharing = !SPPreventExternalUsersFromResharingUtility.CanUserShareSecurable(this.Securable);
			}
		}

		// Token: 0x17005BA5 RID: 23461
		// (get) Token: 0x06013052 RID: 77906 RVA: 0x00754328 File Offset: 0x00752528
		internal ObjectSharingSettings Settings
		{
			get
			{
				return base.SharingSettings;
			}
		}

		// Token: 0x17005BA6 RID: 23462
		// (get) Token: 0x06013053 RID: 77907 RVA: 0x00754330 File Offset: 0x00752530
		internal bool TabbedDialogEnabled
		{
			get
			{
				return SPUtility.IsCompatibilityLevel15Up;
			}
		}

		// Token: 0x17005BA7 RID: 23463
		// (get) Token: 0x06013054 RID: 77908 RVA: 0x00754337 File Offset: 0x00752537
		internal bool SharedWithEnabled
		{
			get
			{
				return this.Settings.SharePointSettings.SharedWithEnabled;
			}
		}

		// Token: 0x17005BA8 RID: 23464
		// (get) Token: 0x06013055 RID: 77909 RVA: 0x0075434C File Offset: 0x0075254C
		internal string PageToRedirectOnCancel
		{
			get
			{
				string text = (this.AccessRequestMode ? this.GetMyPermissionsPageUrl() : base.GetUsersPage("user.aspx"));
				return SPHttpUtility.UrlPathDecode(text, true);
			}
		}

		// Token: 0x06013056 RID: 77910 RVA: 0x00754380 File Offset: 0x00752580
		internal override SPRoleDefinitionBindingCollection GetRoleBindingsFromSelection()
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				SPRoleDefinitionBindingCollection sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
				SPRoleDefinition roleDefinitionFromSelection = this.GetRoleDefinitionFromSelection();
				if (roleDefinitionFromSelection != null)
				{
					sproleDefinitionBindingCollection.Add(roleDefinitionFromSelection);
				}
				return sproleDefinitionBindingCollection;
			}
			return base.GetRoleBindingsFromSelection();
		}

		// Token: 0x06013057 RID: 77911 RVA: 0x007543B3 File Offset: 0x007525B3
		internal void ProcessOnLoad()
		{
			base.LoadAndInit();
			base.PageTarget = this.Securable;
		}

		// Token: 0x06013058 RID: 77912 RVA: 0x007543C8 File Offset: 0x007525C8
		internal string CreateOrDestroyLink(bool bCreate, bool readWrite)
		{
			return this.CreateOrDestroyLink(bCreate, readWrite, SPShareByLinkHelper.SharingType.Default, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, null);
		}

		// Token: 0x06013059 RID: 77913 RVA: 0x007543E8 File Offset: 0x007525E8
		internal string CreateOrDestroyLink(bool bCreate, bool readWrite, SPShareByLinkHelper.SharingType type)
		{
			return this.CreateOrDestroyLink(bCreate, readWrite, type, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, null);
		}

		// Token: 0x0601305A RID: 77914 RVA: 0x00754408 File Offset: 0x00752608
		internal string CreateOrDestroyLink(bool bCreate, bool readWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options, DateTime? expiration)
		{
			SharingLinkInfo sharingLinkInfo = null;
			return this.CreateOrDestroyLink(bCreate, readWrite, type, options, expiration, out sharingLinkInfo);
		}

		// Token: 0x0601305B RID: 77915 RVA: 0x007544F0 File Offset: 0x007526F0
		internal string CreateOrDestroyLink(bool bCreate, bool readWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options, DateTime? expiration, out SharingLinkInfo sharingLinkInfo)
		{
			string link = null;
			sharingLinkInfo = null;
			SharingLinkInfo localSharingLinkInfo = null;
			try
			{
				SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(this.MembersCanShareMode, delegate
				{
					if (bCreate)
					{
						ULS.SendTraceTag(7115168U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Aclinv Create link start.");
						link = SPSharingByLinkHelper.EnsureSharingLink(this.Securable, readWrite, type, expiration, out localSharingLinkInfo);
						ULS.SendTraceTag(7115169U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Aclinv Create Link Success.");
						return;
					}
					ULS.SendTraceTag(7115170U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Aclinv destroy link start.");
					SPSharingByLinkHelper.DestroySharingLink(this.Securable, readWrite, type, options);
					ULS.SendTraceTag(7115171U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Aclinv destroy link success.");
				});
				sharingLinkInfo = localSharingLinkInfo;
			}
			catch (Exception ex)
			{
				Guid guid = Guid.Empty;
				SPListItem splistItem = this.Securable as SPListItem;
				if (splistItem != null)
				{
					guid = splistItem.UniqueId;
				}
				if (bCreate)
				{
					ULS.SendTraceTag(8201741U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext::CreateOrDestroyLink - Failed to {0} a sharing link. DocId: {1}, LinkKind: {2}. {3}", new object[]
					{
						"create",
						guid.ToString(),
						SPShareByLinkHelper.DetermineLinkKind(type, readWrite).ToString(),
						ex
					});
				}
				else
				{
					ULS.SendTraceTag(19772183U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext::CreateOrDestroyLink - Failed to {0} a sharing link. DocId: {1}, LinkKind: {2}. {3}", new object[]
					{
						"destroy",
						guid.ToString(),
						SPShareByLinkHelper.DetermineLinkKind(type, readWrite).ToString(),
						ex
					});
				}
				if (bCreate)
				{
					base.SharingInputs.Context.Response.Headers.Add("SharePoint-CreateSharingLink-Error", ex.Message);
				}
				else
				{
					base.SharingInputs.Context.Response.Headers.Add("SharePoint-DestroySharingLink-Error", ex.Message);
				}
				ULS.SendTraceTag(7115200U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, ex.Message);
				base.SharingInputs.Context.Response.StatusCode = 500;
				throw;
			}
			return link;
		}

		// Token: 0x0601305C RID: 77916 RVA: 0x007548DC File Offset: 0x00752ADC
		internal void EnsureLink(SPShareSettings settings, out SharingLinkInfo sharingLinkInfo)
		{
			string link = null;
			sharingLinkInfo = null;
			SharingLinkInfo localSharingLinkInfo = null;
			try
			{
				SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(this.MembersCanShareMode, delegate
				{
					ULS.SendTraceTag(21096540U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Create link start.");
					SPListItem splistItem2 = this.Securable as SPListItem;
					if (splistItem2 == null)
					{
						throw new InvalidOperationException
						{
							Data = { 
							{
								"ShareByLinkFailureReason",
								ShareByLinkFailureReason.ListItemNotFound.ToString()
							} }
						};
					}
					ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem2);
					bool flag = false;
					if (ispshareableByLinkObject == null)
					{
						throw new InvalidOperationException
						{
							Data = { 
							{
								"ShareByLinkFailureReason",
								ShareByLinkFailureReason.ListItemNotShareableByLink.ToString()
							} }
						};
					}
					SPSite site = splistItem2.Web.Site;
					if ((settings.ShareKind == SharingLinkKind.Flexible && settings.RestrictShareMembership) || ((settings.ShareKind == SharingLinkKind.OrganizationEdit || settings.ShareKind == SharingLinkKind.OrganizationView || (settings.ShareKind == SharingLinkKind.Flexible && !settings.AllowAnonymousAccess)) && splistItem2.Web.EnableCompanyWideSharingLinks) || SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site))
					{
						localSharingLinkInfo = ispshareableByLinkObject.ShareByLink(settings);
						link = ((localSharingLinkInfo != null) ? localSharingLinkInfo.Url : null);
					}
					else
					{
						flag = true;
					}
					if (link != null)
					{
						ULS.SendTraceTag(21096542U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Create Link Success.");
						return;
					}
					ULS.SendTraceTag(21096541U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingByLinkHelper.EnsureSharingLink : Share by link failed.");
					if (flag)
					{
						throw new SPException(SPResource.GetString(splistItem2.Web.LanguageCulture, "ShareByLink_Disabled", new object[0]), -2130575132);
					}
					throw new SPException(SPResource.GetString(splistItem2.Web.LanguageCulture, "ShareByLink_EnsureLinkFailed", new object[0]), -2130575131);
				});
				sharingLinkInfo = localSharingLinkInfo;
			}
			catch (Exception ex)
			{
				Guid guid = Guid.Empty;
				SPListItem splistItem = this.Securable as SPListItem;
				if (splistItem != null)
				{
					guid = splistItem.UniqueId;
				}
				ULS.SendTraceTag(21096543U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext::CreateOrDestroyLink - Failed to create a sharing link. DocId: {0}, LinkKind: {1}. {2}", new object[]
				{
					guid.ToString(),
					settings.ShareKind.ToString(),
					ex
				});
				base.SharingInputs.Context.Response.Headers.Add("SharePoint-CreateSharingLink-Error", ex.Message);
				ULS.SendTraceTag(21096544U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, ex.Message);
				base.SharingInputs.Context.Response.StatusCode = 500;
				throw;
			}
		}

		// Token: 0x0601305D RID: 77917 RVA: 0x00754AD8 File Offset: 0x00752CD8
		internal void DestroyLink(SharingLinkKind shareKind, Guid? shareId, SPShareByLinkHelper.ShareByLinkOptions options)
		{
			try
			{
				SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(this.MembersCanShareMode, delegate
				{
					ULS.SendTraceTag(21096545U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Destroy link start.");
					SPListItem splistItem2 = this.Securable as SPListItem;
					if (splistItem2 == null)
					{
						throw new InvalidOperationException
						{
							Data = { 
							{
								"ShareByLinkFailureReason",
								ShareByLinkFailureReason.ListItemNotFound.ToString()
							} }
						};
					}
					ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem2);
					if (ispshareableByLinkObject != null)
					{
						ispshareableByLinkObject.UnshareLink(shareKind, shareId, options);
						ULS.SendTraceTag(21096546U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Destroy link success.");
						return;
					}
					throw new InvalidOperationException
					{
						Data = { 
						{
							"ShareByLinkFailureReason",
							ShareByLinkFailureReason.ListItemNotShareableByLink.ToString()
						} }
					};
				});
			}
			catch (Exception ex)
			{
				Guid guid = Guid.Empty;
				SPListItem splistItem = this.Securable as SPListItem;
				if (splistItem != null)
				{
					guid = splistItem.UniqueId;
				}
				ULS.SendTraceTag(21096547U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext::DestroyLink - Failed to destroy a sharing link. DocId: {0}, LinkKind: {1}. {2}", new object[]
				{
					guid.ToString(),
					shareKind.ToString(),
					ex
				});
				base.SharingInputs.Context.Response.Headers.Add("SharePoint-DestroySharingLink-Error", ex.Message);
				ULS.SendTraceTag(21096576U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, ex.Message);
				base.SharingInputs.Context.Response.StatusCode = 500;
				throw;
			}
		}

		// Token: 0x17005BA9 RID: 23465
		// (get) Token: 0x0601305E RID: 77918 RVA: 0x00754C00 File Offset: 0x00752E00
		// (set) Token: 0x0601305F RID: 77919 RVA: 0x00754C0D File Offset: 0x00752E0D
		private SPAuditItemType AuditEventType
		{
			get
			{
				return this.SPSharingHelper.AuditEventType;
			}
			set
			{
				this.SPSharingHelper.AuditEventType = value;
			}
		}

		// Token: 0x17005BAA RID: 23466
		// (get) Token: 0x06013060 RID: 77920 RVA: 0x00754C1B File Offset: 0x00752E1B
		private int GroupId
		{
			get
			{
				return base.SharingInputs.GroupId;
			}
		}

		// Token: 0x17005BAB RID: 23467
		// (get) Token: 0x06013061 RID: 77921 RVA: 0x00754C28 File Offset: 0x00752E28
		internal bool HasStandardRoles
		{
			get
			{
				bool flag = false;
				if (this.IntendedForSharing && !this.AccessRequestMode && (base.UIMode == AclUIMode.DOCUMENT || base.UIMode == AclUIMode.DOCLIBFOLDER || (base.UIMode == AclUIMode.DOCLIB && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot)) || this.IsSharingListItem) && SPUtility.IsCompatibilityLevel15Up)
				{
					flag = this.StandardRoles.HasStandardRoles;
				}
				else if (!SPKillSwitch.IsActivated(ObjectSharingContext.AdditionalLoggingKillSwitchId, "2/23/2018", "Add additional logging killswitch"))
				{
					ULS.SendTraceTag(36300802U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "HasStandardRoles: IntendedForSharing: {0}, AccessRequestMode: {1}, UIMode: {2}, IsSharingListItem: {3}", new object[] { this.IntendedForSharing, this.AccessRequestMode, base.UIMode, this.IsSharingListItem });
				}
				return flag;
			}
		}

		// Token: 0x17005BAC RID: 23468
		// (get) Token: 0x06013062 RID: 77922 RVA: 0x00754D00 File Offset: 0x00752F00
		internal bool IsSimpleSiteSharing
		{
			get
			{
				return SPUtility.IsSimplifiedSiteSharingEnabled() && this.IntendedForSharing && base.UIMode == AclUIMode.WEB && this.TargetSecurable.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions) && this.ReferencedGroups.Count != 0 && SPUtility.IsCompatibilityLevel15Up && this.SPSharingHelper.HasDefaultGroups;
			}
		}

		// Token: 0x17005BAD RID: 23469
		// (get) Token: 0x06013063 RID: 77923 RVA: 0x00754D5B File Offset: 0x00752F5B
		// (set) Token: 0x06013064 RID: 77924 RVA: 0x00754D63 File Offset: 0x00752F63
		internal bool GroupsAvailable { get; set; }

		// Token: 0x17005BAE RID: 23470
		// (get) Token: 0x06013065 RID: 77925 RVA: 0x00754D6C File Offset: 0x00752F6C
		internal bool AddToGroup
		{
			get
			{
				return this.GroupsAvailable && base.UIMode == AclUIMode.WEB;
			}
		}

		// Token: 0x06013066 RID: 77926 RVA: 0x00754D84 File Offset: 0x00752F84
		internal void InitDdlGroup()
		{
			bool flag = false;
			if (this.HasStandardRoles)
			{
				this.Settings.SimplifiedRoles.Clear();
				if (this.StandardRoles.Editor != null)
				{
					this.Settings.SimplifiedRoles.Add(SPResource.GetString("ACLCanEditSimplifiedRole", new object[0]), this.GetItemValue(this.StandardRoles.Editor.Id, false));
				}
				if (this.StandardRoles.Reader != null)
				{
					this.Settings.SimplifiedRoles.Add(SPResource.GetString("ACLCanViewSimplifiedRole", new object[0]), this.GetItemValue(this.StandardRoles.Reader.Id, false));
				}
			}
			else if (this.IsSimpleSiteSharing)
			{
				this.Settings.SimplifiedRoles.Clear();
				if (this.SPSharingHelper.OwnerGroup != null)
				{
					this.Settings.SimplifiedRoles.Add(SPResource.GetString("ACLCanAdminDefaultOwnerGroup", new object[0]), this.GetItemValue(this.SPSharingHelper.OwnerGroup.ID, true));
				}
				if (this.SPSharingHelper.MemberGroup != null)
				{
					this.Settings.SimplifiedRoles.Add(SPResource.GetString("ACLCanEditDefaultMemberGroup", new object[0]), this.GetItemValue(this.SPSharingHelper.MemberGroup.ID, true));
				}
				if (this.SPSharingHelper.VisitorGroup != null)
				{
					this.Settings.SimplifiedRoles.Add(SPResource.GetString("ACLCanViewDefaultVisitorGroup", new object[0]), this.GetItemValue(this.SPSharingHelper.VisitorGroup.ID, true));
				}
				this.AddGroupsToSharingPermissions();
			}
			else
			{
				flag = true;
				this.AddGroupsToSharingPermissions();
				if (this.Settings.PermissionInformationCollection.Count == 0)
				{
					flag = false;
					if (!SPUtility.IsCompatibilityLevel15Up)
					{
						this.Settings.SharePointSettings.PanelViewGroupPermVisible = false;
					}
				}
				if (SPUtility.IsCompatibilityLevel15Up && (!flag || base.UIMode != AclUIMode.WEB || !this.IntendedForSharing))
				{
					this.AddRolesToDdlGroup(flag);
				}
			}
			this.GroupsAvailable = flag;
		}

		// Token: 0x06013067 RID: 77927 RVA: 0x00754F8C File Offset: 0x0075318C
		private void AddRolesToDdlGroup(bool groupsAvailable)
		{
			IEnumerable<SPRoleDefinition> referencedRoleDefinitions = this.ReferencedRoleDefinitions;
			int defaultRoleDefinitionId = this.DefaultRoleDefinitionId;
			foreach (SPRoleDefinition sproleDefinition in referencedRoleDefinitions)
			{
				string text = SPEncode.HtmlEncode(sproleDefinition.Name);
				string itemValue = this.GetItemValue(sproleDefinition.Id, false);
				string text2 = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[]
				{
					SPHttpUtility.HtmlEncode(sproleDefinition.Description),
					SPHttpUtility.HtmlEncode(sproleDefinition.Name)
				});
				this.Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Role, text, itemValue, text2, sproleDefinition.Type));
				if (!groupsAvailable && sproleDefinition.Id == defaultRoleDefinitionId)
				{
					this.Settings.SharePointSettings.SelectedGroup = itemValue;
				}
			}
		}

		// Token: 0x06013068 RID: 77928 RVA: 0x0075507C File Offset: 0x0075327C
		private string GetItemValue(int itemId, bool isGroup)
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				return itemId.ToString(CultureInfo.InvariantCulture);
			}
			if (!isGroup)
			{
				return "role:" + itemId.ToString(CultureInfo.InvariantCulture);
			}
			return "group:" + itemId.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06013069 RID: 77929 RVA: 0x007550D0 File Offset: 0x007532D0
		private void InitGivePermissionsSection(bool isEmailServerSet)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				if (this.MembersCanShareMode || this.AccessRequestMode || (!this.AccessRequestMode && !this.CanGrantPermission) || this.AddToGroupMode || this.HasStandardRoles)
				{
					this.Settings.SharePointSettings.PanelGivePermissionsVisible = false;
					if (!isEmailServerSet)
					{
						this.Settings.SharePointSettings.PanelShowHideMoreOptionsVisible = false;
					}
				}
				if (this.AddToGroupMode)
				{
					string addToGroupModeName = this.GetAddToGroupModeName();
					this.Settings.SharePointSettings.Label_Aclinv_PageDescText = SPHttpUtility.HtmlEncode(base.GetResourceString("people_addusertogroup_pagetitle", new object[] { addToGroupModeName }));
				}
				if (this.HasStandardRoles || this.IsSimpleSiteSharing)
				{
					this.Settings.SharePointSettings.PanelSimplifiedRoleSelectorVisible = true;
					this.Settings.SharePointSettings.PanelGivePermissionsVisible = false;
					return;
				}
			}
			else if (this.GroupId != 0)
			{
				this.Settings.SharePointSettings.IfsGivePermissionsVisible = false;
				SPGroup byID = this.ReferencedGroups.GetByID(this.GroupId);
				string text = string.Empty;
				if (byID != null)
				{
					text = byID.Name;
				}
				this.Settings.SharePointSettings.Label_Aclinv_PageDescText = SPHttpUtility.HtmlEncode(base.GetResourceString("people_addusertogroup_pagetitle", new object[] { text }));
				this.Settings.SharePointSettings.txtEmailSubjectText = SPHttpUtility.HtmlEncode(base.GetResourceString("ACLAddGroupSubject", new object[]
				{
					byID.Name,
					base.Web.Title
				}));
			}
		}

		// Token: 0x0601306A RID: 77930 RVA: 0x00755260 File Offset: 0x00753460
		private void InitRequireSignInLabel()
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				string resourceString = base.GetResourceString("aclinv_RequireSignIn_Checkbox", new object[0]);
				string resourceString2 = base.GetResourceString("aclinv_RequireSignIn_TooltipDescription", new object[0]);
				string text = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[]
				{
					SPHttpUtility.HtmlEncode(resourceString2),
					SPHttpUtility.HtmlEncode(resourceString)
				});
				this.Settings.SharePointSettings.chkRequireSignInText = text;
			}
		}

		// Token: 0x0601306B RID: 77931 RVA: 0x007552D4 File Offset: 0x007534D4
		private void InitRoleArea()
		{
			if (this.CanGrantPermission)
			{
				foreach (object obj in base.Web.RoleDefinitions)
				{
					SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
					if (sproleDefinition.Type != SPRoleType.Guest)
					{
						string text = SPEncode.HtmlEncode(sproleDefinition.Name);
						string text2 = SPUtility.AutoHyperLinking(base.Web, sproleDefinition.Description);
						if (!string.IsNullOrEmpty(text2))
						{
							string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SharingPermissionNameFormat", new object[0]), new object[] { text, text2 });
						}
						text2 = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[]
						{
							SPHttpUtility.HtmlEncode(sproleDefinition.Description),
							SPHttpUtility.HtmlEncode(sproleDefinition.Name)
						});
						this.Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Role, text, sproleDefinition.Id.ToString(CultureInfo.InvariantCulture), text2, sproleDefinition.Type));
					}
				}
			}
		}

		// Token: 0x0601306C RID: 77932 RVA: 0x0075540C File Offset: 0x0075360C
		private bool IsDefaultGroup(SPGroup group)
		{
			if (group == null)
			{
				ULS.SendTraceTag(7927368U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ObjectSharingContext::InitDdlGroup(): IsDefaultGroup - group is null.");
				return false;
			}
			return (this.SPSharingHelper.OwnerGroup != null && group.ID == this.SPSharingHelper.OwnerGroup.ID) || (this.SPSharingHelper.MemberGroup != null && group.ID == this.SPSharingHelper.MemberGroup.ID) || (this.SPSharingHelper.VisitorGroup != null && group.ID == this.SPSharingHelper.VisitorGroup.ID);
		}

		// Token: 0x0601306D RID: 77933 RVA: 0x007554A8 File Offset: 0x007536A8
		private void AddSimplifiedPermissons(SPRoleAssignmentCollection roleAssignments)
		{
			if (this.ReferencedGroups.Count == 0)
			{
				return;
			}
			if (this.SPSharingHelper.OwnerGroup != null && !this.SPSharingHelper.OwnerGroup.Hidden && this.ReferencedGroups.GetByID(this.SPSharingHelper.OwnerGroup.ID) != null)
			{
				this.Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Group, SPResource.GetString("ACLCanAdminDefaultOwnerGroup", new object[0]), this.GetItemValue(this.SPSharingHelper.OwnerGroup.ID, true), AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(this.SPSharingHelper.OwnerGroup, roleAssignments, SPUtility.IsCompatibilityLevel15Up), true));
			}
			if (this.SPSharingHelper.MemberGroup != null && !this.SPSharingHelper.MemberGroup.Hidden && this.ReferencedGroups.GetByID(this.SPSharingHelper.MemberGroup.ID) != null)
			{
				this.Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Group, SPResource.GetString("ACLCanEditDefaultMemberGroup", new object[0]), this.GetItemValue(this.SPSharingHelper.MemberGroup.ID, true), AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(this.SPSharingHelper.MemberGroup, roleAssignments, SPUtility.IsCompatibilityLevel15Up), true));
			}
			if (this.SPSharingHelper.VisitorGroup != null && !this.SPSharingHelper.VisitorGroup.Hidden && this.ReferencedGroups.GetByID(this.SPSharingHelper.VisitorGroup.ID) != null)
			{
				this.Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Group, SPResource.GetString("ACLCanViewDefaultVisitorGroup", new object[0]), this.GetItemValue(this.SPSharingHelper.VisitorGroup.ID, true), AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(this.SPSharingHelper.VisitorGroup, roleAssignments, SPUtility.IsCompatibilityLevel15Up), true));
			}
		}

		// Token: 0x0601306E RID: 77934 RVA: 0x0075567C File Offset: 0x0075387C
		private void AddGroupsToSharingPermissions()
		{
			SPRoleAssignmentCollection sproleAssignmentCollection = null;
			if (this.TargetSecurable.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
			{
				sproleAssignmentCollection = this.TargetSecurable.RoleAssignments;
			}
			if (SPUtility.IsSimplifiedSiteSharingEnabled())
			{
				this.AddSimplifiedPermissons(sproleAssignmentCollection);
			}
			foreach (object obj in this.ReferencedGroups)
			{
				SPGroup spgroup = (SPGroup)obj;
				if (!spgroup.Hidden)
				{
					string itemValue = this.GetItemValue(spgroup.ID, true);
					if ((this.GroupId > 0) ? (spgroup.ID == this.GroupId) : (spgroup.ID == this.m_firstAssociatedGroupId))
					{
						this.Settings.SharePointSettings.SelectedGroup = itemValue;
					}
					if (!SPUtility.IsSimplifiedSiteSharingEnabled() || !this.IsDefaultGroup(spgroup))
					{
						string groupNameWithRoleDefinitionNames = AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(spgroup, sproleAssignmentCollection, SPUtility.IsCompatibilityLevel15Up);
						string groupRoleDefinitionNames = AccessRequestsHelper.GetGroupRoleDefinitionNames(spgroup, sproleAssignmentCollection, SPUtility.IsCompatibilityLevel15Up, true);
						this.Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Group, groupNameWithRoleDefinitionNames, itemValue, groupRoleDefinitionNames));
					}
				}
			}
		}

		// Token: 0x0601306F RID: 77935 RVA: 0x007557A8 File Offset: 0x007539A8
		private string SerializeSharingInfoToJson(SPObjectSharingInformation sharingInfo)
		{
			if (sharingInfo == null)
			{
				return string.Empty;
			}
			List<SPObjectSharingInformationUser> sharedWithUsers = sharingInfo.GetSharedWithUsers();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			stringBuilder.Append("\"HasEditRole\":");
			stringBuilder.Append((this.StandardRoles.Editor != null) ? "true" : "false");
			stringBuilder.Append(",");
			stringBuilder.Append("\"HasViewRole\":");
			stringBuilder.Append((this.StandardRoles.Reader != null) ? "true" : "false");
			stringBuilder.Append(",");
			stringBuilder.Append("\"IsSharedWithMany\":");
			stringBuilder.Append(sharingInfo.IsSharedWithMany ? "true" : "false");
			stringBuilder.Append(",");
			stringBuilder.Append("\"IsSharedWithSecurityGroup\":");
			stringBuilder.Append(sharingInfo.IsSharedWithSecurityGroup ? "true" : "false");
			stringBuilder.Append(",");
			stringBuilder.Append("\"IsSharedWithGuest\":");
			stringBuilder.Append(sharingInfo.IsSharedWithGuest ? "true" : "false");
			stringBuilder.Append(",");
			if (sharingInfo.IsSharedWithGuest)
			{
				stringBuilder.Append("\"AnonymousViewLink\":\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(sharingInfo.AnonymousViewLink));
				stringBuilder.Append("\",");
				stringBuilder.Append("\"AnonymousEditLink\":\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(sharingInfo.AnonymousEditLink));
				stringBuilder.Append("\",");
			}
			stringBuilder.Append("\"CanShareTargetSecurable\":");
			stringBuilder.Append(sharingInfo.CanBeShared ? "true" : "false");
			stringBuilder.Append(",");
			stringBuilder.Append("\"SharedUsers\":[");
			for (int i = 0; i < sharedWithUsers.Count; i++)
			{
				SPObjectSharingInformationUser spobjectSharingInformationUser = sharedWithUsers[i];
				stringBuilder.Append("{");
				stringBuilder.Append("\"id\":\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(spobjectSharingInformationUser.ID.ToString(CultureInfo.InvariantCulture)));
				stringBuilder.Append("\",");
				stringBuilder.Append("\"title\":\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(spobjectSharingInformationUser.Name));
				stringBuilder.Append("\",");
				stringBuilder.Append("\"email\":\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(spobjectSharingInformationUser.Email));
				stringBuilder.Append("\"}");
				if (i < sharedWithUsers.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("]");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x17005BAF RID: 23471
		// (get) Token: 0x06013070 RID: 77936 RVA: 0x00755A67 File Offset: 0x00753C67
		private SPSharingHelper SPSharingHelper
		{
			get
			{
				if (this.m_sharingHelper == null)
				{
					this.m_sharingHelper = new SPSharingHelper(base.UIMode, this.Securable, base.Web, true, this.GroupId);
				}
				return this.m_sharingHelper;
			}
		}

		// Token: 0x17005BB0 RID: 23472
		// (get) Token: 0x06013071 RID: 77937 RVA: 0x00755A9B File Offset: 0x00753C9B
		private bool MembersCanShareMode
		{
			get
			{
				return this.SPSharingHelper.MembersCanShareMode;
			}
		}

		// Token: 0x17005BB1 RID: 23473
		// (get) Token: 0x06013072 RID: 77938 RVA: 0x00755AA8 File Offset: 0x00753CA8
		internal bool AccessRequestMode
		{
			get
			{
				SPListItem splistItem = this.Securable as SPListItem;
				SPList splist = this.Securable as SPList;
				return SPUtility.IsCompatibilityLevel15Up && !this.MembersCanShareMode && this.TargetWeb.Site.WebApplication.RequestAccessEnabled && this.TargetWeb.RequestAccessEnabled && !this.AddToGroupMode && !this.CanGrantPermission && (base.UIMode == AclUIMode.WEB || ((base.UIMode == AclUIMode.LISTITEM || base.UIMode == AclUIMode.DOCUMENT || base.UIMode == AclUIMode.FOLDER || base.UIMode == AclUIMode.DOCLIBFOLDER) && splistItem != null && splistItem.ParentList.RequestAccessEnabled) || ((base.UIMode == AclUIMode.LIST || base.UIMode == AclUIMode.DOCLIB) && splist != null && splist.RequestAccessEnabled));
			}
		}

		// Token: 0x17005BB2 RID: 23474
		// (get) Token: 0x06013073 RID: 77939 RVA: 0x00755B73 File Offset: 0x00753D73
		private bool AddToGroupMode
		{
			get
			{
				return base.SharingInputs.AddToGroupMode;
			}
		}

		// Token: 0x17005BB3 RID: 23475
		// (get) Token: 0x06013074 RID: 77940 RVA: 0x00755B80 File Offset: 0x00753D80
		private bool ShouldHideGroups
		{
			get
			{
				return this.MembersCanShareMode || this.AccessRequestMode || (this.CanAssignUniquePermissions && base.UIMode != AclUIMode.WEB);
			}
		}

		// Token: 0x17005BB4 RID: 23476
		// (get) Token: 0x06013075 RID: 77941 RVA: 0x00755BAA File Offset: 0x00753DAA
		private bool CanAssignUniquePermissions
		{
			get
			{
				return this.SPSharingHelper.CanAssignUniquePermissions;
			}
		}

		// Token: 0x17005BB5 RID: 23477
		// (get) Token: 0x06013076 RID: 77942 RVA: 0x00755BB8 File Offset: 0x00753DB8
		private bool UseStandardRoles
		{
			get
			{
				if (!this.m_useStandardRolesSet)
				{
					if (SPUtility.IsCompatibilityLevel15Up)
					{
						SPList splist = null;
						SPListItem splistItem = null;
						this.InitListAndItemInListOrDocLib(out splist, out splistItem);
						this.m_useStandardRoles = splist != null && this.IntendedForSharing && (this.HasStandardRoles || (SPDocumentSharingManager.IsDocumentSharingEnabled(splist) && this.StandardRoles.Editor != null && this.StandardRoles.Reader != null));
					}
					this.m_useStandardRolesSet = true;
				}
				return this.m_useStandardRoles;
			}
		}

		// Token: 0x17005BB6 RID: 23478
		// (get) Token: 0x06013077 RID: 77943 RVA: 0x00755C3C File Offset: 0x00753E3C
		internal bool IntendedForSharing
		{
			get
			{
				if (this.intendedForSharing == null)
				{
					if (base.SharingInputs.UseSimplifiedRoles)
					{
						if (this.AddToGroupMode)
						{
							ULS.SendTraceTag(7115201U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Should not send GroupId and forSharing in the same request.  ForSharing will be ignored.");
							this.intendedForSharing = new bool?(false);
						}
						else
						{
							this.intendedForSharing = new bool?(true);
						}
					}
					else
					{
						this.intendedForSharing = new bool?(false);
					}
				}
				return this.intendedForSharing.Value;
			}
		}

		// Token: 0x17005BB7 RID: 23479
		// (get) Token: 0x06013078 RID: 77944 RVA: 0x00755CB4 File Offset: 0x00753EB4
		private SPStandardRoleInformation StandardRoles
		{
			get
			{
				return this.SPSharingHelper.StandardRoles;
			}
		}

		// Token: 0x17005BB8 RID: 23480
		// (get) Token: 0x06013079 RID: 77945 RVA: 0x00755CC1 File Offset: 0x00753EC1
		private bool ShareByEmailEnabled
		{
			get
			{
				return this.m_shareByEmailEnabled;
			}
		}

		// Token: 0x17005BB9 RID: 23481
		// (get) Token: 0x0601307A RID: 77946 RVA: 0x00755CC9 File Offset: 0x00753EC9
		private bool ShareByEmailToExistingGuestEnabled
		{
			get
			{
				if (this.m_shareByEmailToExistingGuestEnabled == null)
				{
					this.m_shareByEmailToExistingGuestEnabled = new bool?(SPSharingSettingsManager.IsShareByEmailToExistingGuestAllowed(this.Securable));
				}
				return this.m_shareByEmailToExistingGuestEnabled.Value;
			}
		}

		// Token: 0x17005BBA RID: 23482
		// (get) Token: 0x0601307B RID: 77947 RVA: 0x00755CF9 File Offset: 0x00753EF9
		private bool ShareByLinkEnabled
		{
			get
			{
				return this.m_shareByLinkEnabled;
			}
		}

		// Token: 0x17005BBB RID: 23483
		// (get) Token: 0x0601307C RID: 77948 RVA: 0x00755D01 File Offset: 0x00753F01
		internal bool ShareByLinkUIEnabled
		{
			get
			{
				return this.m_shareByLinkUIEnabled;
			}
		}

		// Token: 0x17005BBC RID: 23484
		// (get) Token: 0x0601307D RID: 77949 RVA: 0x00755D09 File Offset: 0x00753F09
		private SPSecurableObject TargetSecurable
		{
			get
			{
				return this.SPSharingHelper.TargetSecurable;
			}
		}

		// Token: 0x17005BBD RID: 23485
		// (get) Token: 0x0601307E RID: 77950 RVA: 0x00755D16 File Offset: 0x00753F16
		internal string TargetObjectTitle
		{
			get
			{
				if (this.m_TargetObjectTitle == null)
				{
					if (this.AddToGroupMode)
					{
						this.m_TargetObjectTitle = base.Web.Title;
					}
					else
					{
						this.m_TargetObjectTitle = this.m_cba.StrName;
					}
				}
				return this.m_TargetObjectTitle;
			}
		}

		// Token: 0x17005BBE RID: 23486
		// (get) Token: 0x0601307F RID: 77951 RVA: 0x00755D52 File Offset: 0x00753F52
		private SPWeb TargetWeb
		{
			get
			{
				return this.SPSharingHelper.TargetWeb;
			}
		}

		// Token: 0x17005BBF RID: 23487
		// (get) Token: 0x06013080 RID: 77952 RVA: 0x00755D5F File Offset: 0x00753F5F
		private SPSecurableObject FirstUniqueSecurableIfDistinctFromSecurable
		{
			get
			{
				return this.SPSharingHelper.FirstUniqueSecurableIfDistinctFromSecurable;
			}
		}

		// Token: 0x17005BC0 RID: 23488
		// (get) Token: 0x06013081 RID: 77953 RVA: 0x00755D6C File Offset: 0x00753F6C
		private SPGroupCollection ReferencedGroups
		{
			get
			{
				if (this.m_referencedGroups == null)
				{
					if (this.ShouldHideGroups)
					{
						this.m_referencedGroups = this.TargetWeb.SiteGroups.GetCollection(new int[0]);
					}
					else
					{
						List<int> associatedGroups = AccessRequestsHelper.GetAssociatedGroups(this.TargetWeb);
						if (this.GroupId != 0)
						{
							List<int> list = associatedGroups;
							list.Add(this.GroupId);
							this.m_referencedGroups = this.TargetWeb.SiteGroups.GetCollection(list.ToArray());
						}
						else
						{
							this.m_referencedGroups = this.TargetWeb.RoleAssignments.Groups;
						}
						Dictionary<int, bool> referencedGroupsDictionary = SPMembersCanShareUtility.GetReferencedGroupsDictionary(this.ReferencedGroups);
						bool flag = false;
						if (SPUtility.IsCompatibilityLevel15Up)
						{
							flag = this.TryGetFirstAssociatedGroupId(referencedGroupsDictionary, out this.m_firstAssociatedGroupId);
						}
						if (!flag)
						{
							foreach (int num in associatedGroups)
							{
								if (referencedGroupsDictionary.ContainsKey(num))
								{
									this.m_firstAssociatedGroupId = num;
									break;
								}
							}
						}
					}
				}
				return this.m_referencedGroups;
			}
		}

		// Token: 0x06013082 RID: 77954 RVA: 0x00755E80 File Offset: 0x00754080
		private bool TryGetFirstAssociatedGroupId(Dictionary<int, bool> referencedGroupDict, out int firstAssociatedGroupId)
		{
			return this.SPSharingHelper.TryGetFirstAssociatedGroupId(referencedGroupDict, out firstAssociatedGroupId);
		}

		// Token: 0x06013083 RID: 77955 RVA: 0x00755E90 File Offset: 0x00754090
		private string GetAddToGroupModeName()
		{
			SPGroup byID = this.ReferencedGroups.GetByID(this.GroupId);
			string text = string.Empty;
			if (byID != null)
			{
				text = byID.Name;
			}
			return text;
		}

		// Token: 0x06013084 RID: 77956 RVA: 0x00755EC0 File Offset: 0x007540C0
		private void EnsureReferencedRoleDefinitions()
		{
			if (this.m_referencedRoleDefinitions == null)
			{
				if (this.CanGrantPermission)
				{
					this.m_referencedRoleDefinitions = SPSharingPermissionsHelper.GetAssociatedRoleDefinitions(this.TargetWeb, this.UseStandardRoles, out this.m_defaultRoleDefinitionId);
					return;
				}
				this.m_referencedRoleDefinitions = new List<SPRoleDefinition>();
			}
		}

		// Token: 0x17005BC1 RID: 23489
		// (get) Token: 0x06013085 RID: 77957 RVA: 0x00755EFB File Offset: 0x007540FB
		private IEnumerable<SPRoleDefinition> ReferencedRoleDefinitions
		{
			get
			{
				this.EnsureReferencedRoleDefinitions();
				return this.m_referencedRoleDefinitions;
			}
		}

		// Token: 0x17005BC2 RID: 23490
		// (get) Token: 0x06013086 RID: 77958 RVA: 0x00755F09 File Offset: 0x00754109
		private int DefaultRoleDefinitionId
		{
			get
			{
				this.EnsureReferencedRoleDefinitions();
				return this.m_defaultRoleDefinitionId;
			}
		}

		// Token: 0x06013087 RID: 77959 RVA: 0x00755F18 File Offset: 0x00754118
		private static void ComputeUniqueSecurableUriAndTitle(SPSecurableObject securableObject, out Uri directUrl, out string title)
		{
			directUrl = null;
			title = null;
			SPListItem splistItem = securableObject as SPListItem;
			if (splistItem != null)
			{
				title = splistItem.DisplayName;
				if (splistItem.File != null || (splistItem.Folder != null && splistItem.ServerRedirected))
				{
					SPResourcePath serverRelativePathFromPath = splistItem.Web.GetServerRelativePathFromPath(splistItem.Path);
					directUrl = SPResourcePath.ToUri(splistItem.Web.Site.MakeFullUrl(serverRelativePathFromPath));
					return;
				}
				directUrl = SPSharingEmailHelper.GetListItemUri(splistItem.Web, splistItem);
				return;
			}
			else
			{
				SPList splist = securableObject as SPList;
				if (splist != null)
				{
					directUrl = SPResourcePath.ToUri(splist.ParentWeb.Site.MakeFullUrl(splist.DefaultViewPath));
					title = splist.Title;
					return;
				}
				SPWeb spweb = securableObject as SPWeb;
				if (spweb != null)
				{
					directUrl = SPResourcePath.ToUri(spweb.Site.MakeFullUrl(spweb.ServerRelativePath));
					title = spweb.Title;
				}
				return;
			}
		}

		// Token: 0x17005BC3 RID: 23491
		// (get) Token: 0x06013088 RID: 77960 RVA: 0x00755FE9 File Offset: 0x007541E9
		private bool IsSharingListItem
		{
			get
			{
				return ObjectSharingContext.IsSharingListItemHelper(base.UIMode);
			}
		}

		// Token: 0x06013089 RID: 77961 RVA: 0x00755FF6 File Offset: 0x007541F6
		internal static bool IsSharingListItemHelper(AclUIMode mode)
		{
			return mode == AclUIMode.LISTITEM || mode == AclUIMode.FOLDER;
		}

		// Token: 0x17005BC4 RID: 23492
		// (get) Token: 0x0601308A RID: 77962 RVA: 0x00756002 File Offset: 0x00754202
		internal bool IsPersonalSiteDocLib
		{
			get
			{
				return base.UIMode == AclUIMode.DOCLIB && base.Web != null && base.Web.WebTemplateId == 21;
			}
		}

		// Token: 0x17005BC5 RID: 23493
		// (get) Token: 0x0601308B RID: 77963 RVA: 0x00756026 File Offset: 0x00754226
		internal bool IsPersonalSiteWeb
		{
			get
			{
				return base.UIMode == AclUIMode.WEB && base.Web != null && base.Web.WebTemplateId == 21;
			}
		}

		// Token: 0x0601308C RID: 77964 RVA: 0x00756049 File Offset: 0x00754249
		private bool IsGroupSelected(string itemValue)
		{
			return !string.IsNullOrEmpty(itemValue) && itemValue.StartsWith("group:", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x17005BC6 RID: 23494
		// (get) Token: 0x0601308D RID: 77965 RVA: 0x00756061 File Offset: 0x00754261
		// (set) Token: 0x0601308E RID: 77966 RVA: 0x00756069 File Offset: 0x00754269
		private string SelectedItemValue
		{
			get
			{
				return this.m_listitemValue;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.m_listitemValue = this.Settings.SharePointSettings.SelectedGroup;
					return;
				}
				this.m_listitemValue = value;
			}
		}

		// Token: 0x0601308F RID: 77967 RVA: 0x00756094 File Offset: 0x00754294
		private bool TryGetSelectedGroup(bool addToGroup, out SPGroup selectedGroup)
		{
			bool flag = false;
			selectedGroup = null;
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				string selectedItemValue = this.SelectedItemValue;
				if (this.IsGroupSelected(selectedItemValue))
				{
					flag = true;
					string text = selectedItemValue.Substring("group:".Length);
					int num;
					if (ObjectSharingContext.IsValidateRoleValueKSActive())
					{
						num = int.Parse(text, CultureInfo.InvariantCulture);
					}
					else if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
					{
						this.ThrowInvalidPermissionLevelException();
					}
					selectedGroup = this.ReferencedGroups.GetByID(num);
				}
			}
			else if (addToGroup)
			{
				flag = true;
				int num2;
				if (ObjectSharingContext.IsValidateRoleValueKSActive())
				{
					num2 = int.Parse(this.SelectedItemValue, CultureInfo.InvariantCulture);
				}
				else if (!int.TryParse(this.SelectedItemValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2))
				{
					this.ThrowInvalidPermissionLevelException();
				}
				selectedGroup = this.ReferencedGroups.GetByID(num2);
			}
			return flag;
		}

		// Token: 0x06013090 RID: 77968 RVA: 0x0075615C File Offset: 0x0075435C
		private SPRoleDefinition GetRoleDefinitionFromSelection()
		{
			SPRoleDefinition sproleDefinition = null;
			SPRoleDefinitionCollection roleDefinitions = this.TargetWeb.RoleDefinitions;
			string selectedItemValue = this.SelectedItemValue;
			string text = null;
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ReviewPermission) && this.IsRoleTypeLookup(selectedItemValue, out text))
			{
				sproleDefinition = this.GetRoleDefFromType(text);
			}
			else if (!this.IsGroupSelected(selectedItemValue))
			{
				if (ObjectSharingContext.IsValidateRoleValueKSActive())
				{
					string text2 = selectedItemValue.Substring("role:".Length);
					sproleDefinition = roleDefinitions.GetById(int.Parse(text2, CultureInfo.InvariantCulture));
				}
				else
				{
					int num;
					if (!ObjectSharingContext.TryGetRoleId(selectedItemValue, out num))
					{
						this.ThrowInvalidPermissionLevelException();
					}
					sproleDefinition = roleDefinitions.GetByIdNoThrow(num);
					if (sproleDefinition == null)
					{
						ULS.SendTraceTag(36508174U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Role was not found. RoleValue = {0}", new object[] { selectedItemValue });
						this.ThrowInvalidPermissionLevelException();
					}
				}
			}
			return sproleDefinition;
		}

		// Token: 0x06013091 RID: 77969 RVA: 0x0075622C File Offset: 0x0075442C
		private bool HasGroupInResolvedEntities(ArrayList resolvedEntities)
		{
			return SPSharingPermissionsHelper.ResolvedEntitiesContainGroup(resolvedEntities);
		}

		// Token: 0x06013092 RID: 77970 RVA: 0x00756234 File Offset: 0x00754434
		private void InitListAndItemInListOrDocLib(out SPList list, out SPListItem item)
		{
			this.SPSharingHelper.InitListAndItemInListOrDocLib(out list, out item);
		}

		// Token: 0x06013093 RID: 77971 RVA: 0x00756243 File Offset: 0x00754443
		private void InitListAndItem(out SPList list, out SPListItem item)
		{
			list = this.Securable as SPList;
			if (list == null)
			{
				item = this.Securable as SPListItem;
				if (item != null)
				{
					list = item.ParentList;
					return;
				}
			}
			else
			{
				item = null;
			}
		}

		// Token: 0x06013094 RID: 77972 RVA: 0x00756354 File Offset: 0x00754554
		private void AddRequestOrInvitation(ObjectSharingContext.AddRequestOrInviteCallback callback)
		{
			SPUser reqBy = base.Web.CurrentUser;
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(base.GetResourceString("PageSecurityValidationFailed", new object[0]));
			}
			SPList list = null;
			SPListItem item = null;
			this.InitListAndItem(out list, out item);
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(SPFarm.Local, new Uri(this.TargetWeb.Site.Url), true, SPSecurity.GetDefaultUserToken()))
				{
					using (SPWeb spweb = spsite.OpenWeb(this.TargetWeb.ServerRelativeUrl))
					{
						spweb.AllowUnsafeUpdates = true;
						bool flag = SPContext.Current != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FixAccessRequestList);
						SPAccessRequestList spaccessRequestList = new SPAccessRequestList(spweb.FirstUniqueAncestorWeb, true, flag);
						callback(spaccessRequestList, reqBy, list, item);
					}
				}
			});
		}

		// Token: 0x06013095 RID: 77973 RVA: 0x00756A1C File Offset: 0x00754C1C
		private void PrepareStrategyForAccessRequests(SharingStrategy strategy, SPUserCollection resolvedUsers, List<SPUserInfo> userInfoList, bool sendWelcomeEmail, string emailSubject, string emailBody, List<int> accReqUserIds)
		{
			strategy.PerformSharing = delegate
			{
				this.EnforceNoAdditionalManagePermissionsInScope();
				Dictionary<int, SPUser> combinedUsers = new Dictionary<int, SPUser>();
				List<string> list2 = new List<string>();
				if (resolvedUsers.Count != 0)
				{
					foreach (object obj in resolvedUsers)
					{
						SPUser spuser = (SPUser)obj;
						combinedUsers[spuser.ID] = spuser;
					}
				}
				if (userInfoList.Count != 0)
				{
					foreach (SPUserInfo spuserInfo in userInfoList)
					{
						if (resolvedUsers.GetByLoginNoThrow(spuserInfo.LoginName) == null)
						{
							SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(this.Web, spuserInfo.LoginName, SPPrincipalType.All, SPPrincipalSource.All, null, false);
							if (spprincipalInfo != null)
							{
								if (spprincipalInfo.PrincipalId < 0)
								{
									this.Web.SiteUsers.Add(spprincipalInfo.LoginName, spprincipalInfo.Email, spprincipalInfo.DisplayName, string.Empty, spprincipalInfo.OtherMails);
								}
								else
								{
									ULS.SendTraceTag(7115202U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Concat(new string[]
									{
										"User '",
										spuserInfo.LoginName,
										"' for web '",
										this.Web.Url,
										"' resolved from the user info list on the second attempt."
									}));
								}
								list2.Add(spprincipalInfo.LoginName);
							}
							else
							{
								ULS.SendTraceTag(7115203U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Concat(new string[]
								{
									"Could not resolve user '",
									spuserInfo.LoginName,
									"' for web '",
									this.Web.Url,
									"'."
								}));
							}
						}
					}
					if (list2.Count > 0)
					{
						SPUserCollection collection = this.Web.SiteUsers.GetCollection(list2.ToArray());
						int num = 0;
						bool flag = SPSharingEmailHelper.AccessRequestEmailImprovementsEnabled();
						if (flag && collection.Count != list2.Count)
						{
							ULS.SendTraceTag(7115204U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SiteUsers.GetCollection did not return the same number of results ({0}) as requested: {1}", new object[] { collection.Count, list2.Count });
						}
						foreach (object obj2 in collection)
						{
							SPUser spuser2 = (SPUser)obj2;
							combinedUsers[spuser2.ID] = spuser2;
							if (num < list2.Count && !spuser2.LoginName.Equals(list2[num], StringComparison.OrdinalIgnoreCase))
							{
								ULS.SendTraceTag(7115205U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "newly added user LoginName '{0}' does not match the passed in user.LoginName '{1}'", new object[]
								{
									list2[num],
									spuser2.LoginName
								});
								num++;
							}
						}
					}
				}
				if (combinedUsers.Count > 0)
				{
					this.AddRequestOrInvitation(delegate(SPAccessRequestList targetAccessRequestList, SPUser reqBy, SPList list, SPListItem item)
					{
						AccessInformation.ReobtainSecurableObjectAfterElevation(this.Securable, delegate(SPSecurableObject elevatedSecurable)
						{
							ULS.SendTraceTag(7115206U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ObjectSharingContext::PrepareStrategyForAccessRequests - Add Access Request(s) on behalf start.");
							string text = "";
							if (item != null)
							{
								text = item.Name;
							}
							else if (list != null)
							{
								text = list.Title;
							}
							else if (this.Web != null)
							{
								text = this.Web.Title;
							}
							string resourceString = this.GetResourceString("aclinv_JustificationText", new object[] { text, "{0}" });
							bool flag2 = targetAccessRequestList.AddPendingRequestBulk(elevatedSecurable, this.Web, list, item, reqBy, combinedUsers.Values, resourceString, sendWelcomeEmail, emailSubject, emailBody, accReqUserIds);
							if (flag2)
							{
								ULS.SendTraceTag(7115207U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ObjectSharingContext::PrepareStrategyForAccessRequests - Add Access Request(s) on behalf success.");
							}
						});
					});
					strategy.State[SharingStrategy.AccessRequestKey] = combinedUsers.Values;
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("PrepareStrategyForAccessRequests", TaggingUtilities.ReserveTag(9303004U), TaggingUtilities.ReserveTag(9303005U), TaggingUtilities.ReserveTag(9303006U), SPLogType.Engagement, null))
					{
						SPFieldUserValueCollection spfieldUserValueCollection = SPSharedWithHelper.AddPrincipalsToSharedWithField(this.Web, this.TargetSecurable, combinedUsers.Values, false);
						if (spfieldUserValueCollection != null)
						{
							spreliabilityMonitor.Success(null);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9303007U), "Did not add users to SharedWithMe column", null);
						}
					}
				}
			};
		}

		// Token: 0x06013096 RID: 77974 RVA: 0x00756A84 File Offset: 0x00754C84
		private void GetInvitationInfo(bool includeAnonymousEmail, bool addToGroup, out SPGroup group, out SPRoleDefinition roleDef, out bool includeAnonymousLink, out string anonymousLink, out SharingLinkInfo sharingLinkInfo)
		{
			group = null;
			roleDef = null;
			includeAnonymousLink = false;
			anonymousLink = null;
			sharingLinkInfo = null;
			bool flag = false;
			bool flag2 = false;
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			if (this.TryGetSelectedGroup(addToGroup, out group) || (this.MembersCanShareMode && base.UIMode == AclUIMode.WEB && SPMembersCanShareUtility.TryGetDefaultMemberGroup(this.TargetWeb, out group)))
			{
				if (includeAnonymousEmail)
				{
					spbasePermissions |= SPSharingPermissionsHelper.GetCombinedPermissionsForPrincipal(this.Securable, group);
				}
			}
			else
			{
				roleDef = this.GetRoleDefinitionFromSelection();
				if (includeAnonymousEmail)
				{
					spbasePermissions = roleDef.BasePermissions;
				}
			}
			if (includeAnonymousEmail)
			{
				if (this.HasStandardRoles)
				{
					flag = true;
					flag2 = this.StandardRoles.Editor != null && roleDef.Id == this.StandardRoles.Editor.Id;
				}
				else if (spbasePermissions != SPBasePermissions.EmptyMask)
				{
					flag = true;
					flag2 = SPSharingPermissionsHelper.PermissionsAreAtLeastContributorLevel(spbasePermissions);
				}
			}
			if (flag)
			{
				if (this.CanSendLink)
				{
					if (!SPKillSwitch.IsActivated(ObjectSharingContext.GetInvitationInfoReturnSharingLinkInfoKillSwitchId, "03/21/2018", "Return ShaingLinkInfo"))
					{
						anonymousLink = SPSharingByLinkHelper.EnsureSharingLink(this.Securable, flag2, SPShareByLinkHelper.SharingType.Default, null, out sharingLinkInfo);
					}
					else
					{
						anonymousLink = SPSharingByLinkHelper.EnsureSharingLink(this.Securable, flag2);
					}
				}
				if (!string.IsNullOrEmpty(anonymousLink))
				{
					includeAnonymousLink = true;
				}
			}
		}

		// Token: 0x06013097 RID: 77975 RVA: 0x00756F30 File Offset: 0x00755130
		private void PrepareStrategyForInvitations(SharingStrategy strategy, List<string> externalUserEmailAddressList, ArrayList resolvedEntities, SPUserCollection resolvedUsers, bool includeAnonymousEmail, string emailSubject, string emailBody, bool addToGroup, bool sendEmail, bool propagateAcl)
		{
			SPGroup group = null;
			SPRoleDefinition roleDef = null;
			bool includeAnonymousLink = false;
			string anonymousLink = null;
			SPGroup spgroup;
			if (SPMembersCanShareUtility.CanMembersShareWebs(this.TargetWeb) && SPMembersCanShareUtility.TryGetDefaultMemberGroup(this.TargetWeb, out spgroup))
			{
				strategy.State[SharingStrategy.GroupKey] = spgroup;
			}
			SharingLinkInfo sharingLinkInfo = null;
			this.GetInvitationInfo(includeAnonymousEmail, addToGroup, out group, out roleDef, out includeAnonymousLink, out anonymousLink, out sharingLinkInfo);
			if (!string.IsNullOrEmpty(anonymousLink) && includeAnonymousLink)
			{
				strategy.State[SharingStrategy.AnonymousLinkKey] = anonymousLink;
			}
			strategy.PerformSharing = delegate
			{
				if (strategy is DocumentSharingStrategy && strategy.State.ContainsKey(SharingStrategy.AnonymousLinkKey) && strategy.State[SharingStrategy.AnonymousLinkKey] != null)
				{
					SPListItem splistItem = this.Securable as SPListItem;
					SPCachedItemEventProperties spcachedItemEventProperties = new SPCachedItemEventProperties(splistItem);
					spcachedItemEventProperties.List = this.m_list;
					spcachedItemEventProperties.Web = this.TargetWeb;
					spcachedItemEventProperties.AnonymousLink = strategy.State[SharingStrategy.AnonymousLinkKey].ToString();
					spcachedItemEventProperties.RequestedBy = this.Web.CurrentUser;
					spcachedItemEventProperties.SharingLinkInfo = sharingLinkInfo;
					spcachedItemEventProperties.CanSendReminderIfEnabled = externalUserEmailAddressList.Count == 1;
					List<SPInvitationCreationResult> list2 = new List<SPInvitationCreationResult>();
					foreach (string text in externalUserEmailAddressList)
					{
						SPInvitationCreationResult spinvitationCreationResult = new SPInvitationCreationResult(true, text);
						spcachedItemEventProperties.RequestedForEmail = text;
						SPAccessRequestsOperationHandler.HandleInvitationCore(spcachedItemEventProperties, true);
						spinvitationCreationResult.Succeeded = true;
						spinvitationCreationResult.InvitationLink = ((!string.IsNullOrEmpty(spcachedItemEventProperties.AnonymousLink)) ? new Uri(spcachedItemEventProperties.AnonymousLink) : new Uri(string.Empty));
						list2.Add(spinvitationCreationResult);
					}
					strategy.State[SharingStrategy.InvitationResultKey] = list2;
					return;
				}
				this.GetInvitationInfo(includeAnonymousEmail, addToGroup, out group, out roleDef, out includeAnonymousLink, out anonymousLink, out sharingLinkInfo);
				this.AddRequestOrInvitation(delegate(SPAccessRequestList targetAccessRequestList, SPUser reqBy, SPList list, SPListItem item)
				{
					IEnumerable<SPInvitationCreationResult> enumerable = targetAccessRequestList.AddPendingInvitation(this.TargetWeb, list, item, reqBy, externalUserEmailAddressList, group, roleDef, includeAnonymousLink, this.HasStandardRoles, emailSubject, emailBody, propagateAcl, null, sendEmail);
					strategy.State[SharingStrategy.InvitationResultKey] = enumerable;
					if (sendEmail && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PushOwnerNotification) && this.TargetWeb.WebTemplate == "SPSPERS" && reqBy.LoginName != null && !reqBy.LoginName.Equals(this.TargetWeb.Site.OwnerLoginName, StringComparison.OrdinalIgnoreCase))
					{
						List<SPInvitationCreationResult> list3 = enumerable.Where<SPInvitationCreationResult>((SPInvitationCreationResult c) => c.Succeeded && !string.IsNullOrEmpty(c.Email)).ToList<SPInvitationCreationResult>();
						if (list3 != null && list3.Count > 0)
						{
							ULS.SendTraceTag(23618135U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext::PrepareStrategyForInvitation: starting the PushOwnerNotification.");
							SPSharingEmailHelper.ExternalPushEmailNotification(this.TargetWeb, item, list3.Select<SPInvitationCreationResult, string>((SPInvitationCreationResult c) => c.Email).ToList<string>(), SPSharingEmailHelper.NotificationType.ExternalPush, reqBy, null, null, null, false);
						}
					}
				});
			};
		}

		// Token: 0x06013098 RID: 77976 RVA: 0x00757054 File Offset: 0x00755254
		private static Uri GetUriWithAppendedEmail(Uri sourceUri, string emailAddress)
		{
			return SPUtility.AddQueryParameter(sourceUri, "email", emailAddress);
		}

		// Token: 0x06013099 RID: 77977 RVA: 0x0075706F File Offset: 0x0075526F
		private void PrepareStrategyForGroupSharing(SharingStrategy strategy, SPGroup group, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUserCollection)
		{
			this.SPSharingHelper.PrepareStrategyForGroupSharing(strategy, group, userInfoList, groupList, resolvedUserCollection);
		}

		// Token: 0x0601309A RID: 77978 RVA: 0x00757083 File Offset: 0x00755283
		private void EnforceNoAdditionalManagePermissionsInScope()
		{
			this.SPSharingHelper.EnforceNoAdditionalManagePermissionsInScope();
		}

		// Token: 0x0601309B RID: 77979 RVA: 0x00757090 File Offset: 0x00755290
		private SPUserCollection InitResolvedUserCollection(List<string> userLoginsList, List<SPUserInfo> userInfoList)
		{
			ULS.SendTraceTag(24962900U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "InitResolvedUserCollection: Resolving users from site collection");
			SPUserCollection collectionCore = base.Web.SiteUsers.GetCollectionCore(userLoginsList.ToArray(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken);
			if (userInfoList != null)
			{
				foreach (object obj in collectionCore)
				{
					SPUser spuser = (SPUser)obj;
					for (int i = 0; i < userInfoList.Count; i++)
					{
						if (userInfoList[i].LoginName.Equals(spuser.LoginName, StringComparison.OrdinalIgnoreCase))
						{
							userInfoList.RemoveAt(i);
							break;
						}
					}
				}
			}
			return collectionCore;
		}

		// Token: 0x0601309C RID: 77980 RVA: 0x0075715C File Offset: 0x0075535C
		private SPUserCollection EnsureNewSiteUsersAndReInitResolvedUserCollection(SPWeb sharedObjectWeb, List<string> userLoginsList, List<SPUserInfo> userInfosToAdd, bool allowExternalUsers)
		{
			List<SPUserInfo> list;
			if (allowExternalUsers)
			{
				list = userInfosToAdd;
			}
			else
			{
				List<SPUserInfo> list2 = null;
				if (userInfosToAdd != null && userInfosToAdd.Count > 0)
				{
					list2 = userInfosToAdd.Where<SPUserInfo>((SPUserInfo userinfo) => !userinfo.IsExternalUser).ToList<SPUserInfo>();
				}
				list = list2;
			}
			if (list != null && list.Count > 0)
			{
				ULS.SendTraceTag(24962901U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "EnsureNewSiteUsersAndReInitResolvedUserCollection: Adding users to site collection");
				sharedObjectWeb.SiteUsers.AddCollection(list.ToArray());
			}
			ULS.SendTraceTag(24962902U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "EnsureNewSiteUsersAndReInitResolvedUserCollection: Resolving users from site collection");
			SPUserCollection collectionCore = sharedObjectWeb.SiteUsers.GetCollectionCore(userLoginsList.ToArray(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken);
			if (userInfosToAdd != null)
			{
				foreach (object obj in collectionCore)
				{
					SPUser spuser = (SPUser)obj;
					for (int i = 0; i < userInfosToAdd.Count; i++)
					{
						if (userInfosToAdd[i].LoginName.Equals(spuser.LoginName, StringComparison.OrdinalIgnoreCase))
						{
							userInfosToAdd.RemoveAt(i);
							break;
						}
					}
				}
			}
			return collectionCore;
		}

		// Token: 0x0601309D RID: 77981 RVA: 0x00757508 File Offset: 0x00755708
		private SPUserCollection PreRedeemUsersOnShare(SharingLinkInfo sharingLinkInfo, List<string> userLoginsList, List<SPUserInfo> userInfoList, SPUserCollection resolvedUsers, bool allowExternalUsers, bool allowSiteUserAdditions)
		{
			bool allowUnsafeUpdates = base.Web.AllowUnsafeUpdates;
			try
			{
				base.Web.AllowUnsafeUpdates = true;
				SPSecurity.RunWithSystemSiteAndWeb(base.Web, delegate(SPSite systemSite, SPWeb systemWeb)
				{
					List<SPUserInfo> list;
					if (allowExternalUsers)
					{
						list = userInfoList.ToList<SPUserInfo>();
					}
					else
					{
						List<SPUserInfo> list2 = null;
						if (userInfoList != null && userInfoList.Count > 0)
						{
							list2 = userInfoList.Where<SPUserInfo>((SPUserInfo userinfo) => !userinfo.IsExternalUser).ToList<SPUserInfo>();
						}
						list = list2;
					}
					if (list != null && list.Count > 0 && allowSiteUserAdditions)
					{
						ULS.SendTraceTag(24962903U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "PreRedeemUsersOnShare: Adding new users to site collection");
						resolvedUsers = this.EnsureNewSiteUsersAndReInitResolvedUserCollection(systemWeb, userLoginsList, list, allowExternalUsers);
					}
					SPUser[] array = null;
					if (resolvedUsers != null && resolvedUsers.Count != 0)
					{
						array = new SPUser[resolvedUsers.Count];
						((ICollection)resolvedUsers).CopyTo(array, 0);
					}
					if (array != null)
					{
						if (allowExternalUsers)
						{
							array = array.Where<SPUser>((SPUser u) => !u.IsShareByLinkGuestUser).ToArray<SPUser>();
						}
						else
						{
							array = array.Where<SPUser>((SPUser u) => !u.IsShareByEmailGuestUser && !u.IsShareByLinkGuestUser).ToArray<SPUser>();
						}
					}
					if (array != null && array.Length != 0)
					{
						try
						{
							if (sharingLinkInfo != null)
							{
								int sharingGroupId = sharingLinkInfo.SharingGroupId;
								if (sharingGroupId == 0)
								{
									string text = "PreRedeemUsersOnShare: Share has no group configured and will not function. Share must be deleted and re-created.";
									ULS.SendTraceTag(20754506U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text);
									throw new InvalidOperationException(text);
								}
								ULS.SendTraceTag(24962904U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "PreRedeemUsersOnShare: Adding new users to sharing group");
								SPGroup byID = systemWeb.SiteGroups.GetByID(sharingGroupId);
								SPUserInfo[] array2 = new SPUserInfo[0];
								byID.Users.AddCollection(array2, array);
								ULS.SendTraceTag(24962905U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "PreRedeemUsersOnShare: Adding new users to limited access system group");
								SPListItem splistItem = this.Securable as SPListItem;
								if (splistItem != null)
								{
									SPUserUtility.AddToLimitedAccessSystemGroup(systemWeb, splistItem, array);
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(20754507U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PreRedeemUsersOnShare: Could not add users to sharing group. Exception: {0}", new object[] { ex });
						}
					}
				});
			}
			finally
			{
				base.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return resolvedUsers;
		}

		// Token: 0x0601309E RID: 77982 RVA: 0x007575C4 File Offset: 0x007557C4
		private void AddUsersToSharedWithData(SPListItem item, SPUserCollection resolvedUsers, bool allowExternalUserAccess)
		{
			if (item != null)
			{
				try
				{
					SPUser[] array = null;
					if (resolvedUsers != null && resolvedUsers.Count != 0)
					{
						array = new SPUser[resolvedUsers.Count];
						((ICollection)resolvedUsers).CopyTo(array, 0);
					}
					if (array != null)
					{
						array = array.Where<SPUser>((SPUser u) => !u.IsShareByEmailGuestUser && !u.IsShareByLinkGuestUser).ToArray<SPUser>();
					}
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPSharingAsyncWork))
					{
						new SPSharingAsyncWork(item)
						{
							SharedWithTask = new SPSharedWithTask(array)
						}.QueueBackgroundWork();
					}
					else
					{
						SPPrincipal[] array2 = array;
						List<string> list = null;
						SPFieldUserValueCollection spfieldUserValueCollection = SPSharedWithHelper.AddPrincipalsToSharedWithField(base.Web, item, array2, true, out list);
						if (list != null && list.Count > 0)
						{
							SPSharedWithUserCacheHelper.AddToSharedWithUserCache(base.Web, item, spfieldUserValueCollection, list);
						}
					}
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20754508U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "AddUsersToSharedWithData: Could not add users to shared with data. Exception: {0}", new object[] { ex });
					return;
				}
			}
			ULS.SendTraceTag(20754509U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "AddUsersToSharedWithData: Could not add users to shared with data due to null list item.");
		}

		// Token: 0x0601309F RID: 77983 RVA: 0x007576DC File Offset: 0x007558DC
		private static void SendSharedWithInformation(SPListItem item, SPUserCollection resolvedUsers, bool allowExternalUserAccess)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceEntryPointsKillSwitch, "1/16/2018", "CILItemReferenceEntryPointsKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_EntryPoints, SPOperationId.ItemReference_EntryPoints_ObjectSharingContext);
				try
				{
					try
					{
						ObjectSharingContext.SendSharedWithInformationInternal(item, resolvedUsers, allowExternalUserAccess);
						itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23475934U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", new object[] { ex });
						itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
					}
					return;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SendSharedWithInformation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Sharing\\ObjectSharingContext.cs", 3082);
				}
			}
			try
			{
				ObjectSharingContext.SendSharedWithInformationInternal(item, resolvedUsers, allowExternalUserAccess);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(34997379U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", new object[] { ex2 });
			}
		}

		// Token: 0x060130A0 RID: 77984 RVA: 0x007577E4 File Offset: 0x007559E4
		private static void SendSharedWithInformationInternal(SPListItem item, SPUserCollection resolvedUsers, bool allowExternalUserAccess)
		{
		}

		// Token: 0x060130A1 RID: 77985 RVA: 0x00757830 File Offset: 0x00755A30
		private void PrepareStrategyForCreatingSharingLink(SharingStrategy strategy, SPGroup group, SPRoleDefinition roleDef)
		{
			AnonymousLinkType anonymousLinkType = SPSharingByLinkHelper.GetAnonymousLinkTypeFromPermissionsRequested(this.TargetSecurable, group, roleDef, this.HasStandardRoles);
			if (anonymousLinkType != AnonymousLinkType.None)
			{
				strategy.EnableAnonymousLink = delegate
				{
					bool flag = anonymousLinkType == AnonymousLinkType.Edit;
					strategy.State[SharingStrategy.AnonymousLinkKey] = SPSharingByLinkHelper.EnsureSharingLink(this.TargetSecurable, flag);
				};
			}
		}

		// Token: 0x060130A2 RID: 77986 RVA: 0x00757C74 File Offset: 0x00755E74
		private void PrepareArbitraryRolesStrategyForDocumentSharing(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUsers, bool includeAnonymousLink, bool propagateAcl)
		{
			this.EnforceNoAdditionalManagePermissionsInScope();
			SPRoleDefinitionBindingCollection roleBindings = this.GetRoleBindingsFromSelection();
			bool flag = false;
			if (this.IntendedForSharing && !includeAnonymousLink)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
				{
					flag = !SPSharingPermissionsHelper.NeedsExtraPermissions(this.Securable, base.Web, userInfoList, userList, groupList, roleBindings);
				}
			}
			strategy.AlreadyHasSufficientPermissions = flag;
			if (flag)
			{
				strategy.PerformSharing = null;
				return;
			}
			strategy.PerformSharing = delegate
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Grant permissions on any securable object", TaggingUtilities.ReserveTag(7115212U), TaggingUtilities.ReserveTag(7115213U), TaggingUtilities.ReserveTag(7115214U), SPLogType.Engagement, null))
				{
					try
					{
						if (roleBindings != null && roleBindings.Count > 0)
						{
							List<UserSharingResult> list = new List<UserSharingResult>();
							List<DocumentSharingKnownPrincipal> list2 = new List<DocumentSharingKnownPrincipal>();
							SPRoleDefinition sproleDefinition2 = roleBindings[0];
							if (userInfoList.Count != 0)
							{
								foreach (SPUserInfo spuserInfo in userInfoList)
								{
									UserSharingResult userSharingResult = new UserSharingResult();
									SPRoleAssignment sproleAssignment = new SPRoleAssignment(spuserInfo.LoginName, spuserInfo.Email, spuserInfo.Name, spuserInfo.Notes);
									userSharingResult.DisplayName = spuserInfo.Name;
									userSharingResult.Email = spuserInfo.Email;
									userSharingResult.User = spuserInfo.LoginName;
									userSharingResult.IsUserKnown = true;
									list.Add(userSharingResult);
									list2.Add(new DocumentSharingKnownPrincipal(spuserInfo.LoginName, false, this.IntendedForSharing, sproleDefinition2, sproleAssignment));
								}
							}
							if (userList.Count != 0)
							{
								SPUserCollection spuserCollection;
								if (resolvedUsers != null)
								{
									spuserCollection = resolvedUsers;
								}
								else
								{
									spuserCollection = this.Web.SiteUsers.GetCollection(userList.ToArray());
								}
								foreach (object obj in spuserCollection)
								{
									SPUser spuser = (SPUser)obj;
									SPRoleAssignment sproleAssignment2 = new SPRoleAssignment(spuser);
									UserSharingResult userSharingResult2 = new UserSharingResult();
									list2.Add(new DocumentSharingKnownPrincipal(spuser.LoginName, false, this.IntendedForSharing, sproleDefinition2, sproleAssignment2));
									userSharingResult2.DisplayName = spuser.Name;
									userSharingResult2.Email = spuser.Email;
									userSharingResult2.User = spuser.LoginName;
									userSharingResult2.IsUserKnown = true;
									list.Add(userSharingResult2);
								}
							}
							if (groupList.Count != 0)
							{
								SPGroupCollection collection = this.Web.SiteGroups.GetCollection(groupList.ToArray());
								foreach (object obj2 in collection)
								{
									SPGroup spgroup = (SPGroup)obj2;
									SPRoleAssignment sproleAssignment3 = new SPRoleAssignment(spgroup);
									UserSharingResult userSharingResult3 = new UserSharingResult();
									list2.Add(new DocumentSharingKnownPrincipal(spgroup.LoginName, true, this.IntendedForSharing, sproleDefinition2, sproleAssignment3));
									userSharingResult3.DisplayName = spgroup.Name;
									userSharingResult3.Email = spgroup.DistributionGroupEmail;
									userSharingResult3.User = spgroup.LoginName;
									userSharingResult3.IsUserKnown = true;
									list.Add(userSharingResult3);
								}
							}
							strategy.State[SharingStrategy.ShareResultKey] = list;
							SPSharingPermissionsHelper.GrantPermissionsBulk(this.Web, this.TargetSecurable, list2, resolvedUsers, true, propagateAcl);
						}
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						SharingMonitoringHelper.LogMonitoringFailure(spreliabilityMonitor, ex);
						throw;
					}
				}
			};
			if (includeAnonymousLink && roleBindings != null && roleBindings.Count > 0)
			{
				SPRoleDefinition sproleDefinition = roleBindings[0];
				this.PrepareStrategyForCreatingSharingLink(strategy, null, sproleDefinition);
			}
		}

		// Token: 0x060130A3 RID: 77987 RVA: 0x00757DA8 File Offset: 0x00755FA8
		private ObjectSharingContext.SqmShareFileType GetShareFileType(string name)
		{
			string text = Path.GetExtension(name);
			text = text.TrimStart(new char[] { '.' }).ToUpperInvariant();
			string text2;
			switch (text2 = text)
			{
			case "XLSX":
				return ObjectSharingContext.SqmShareFileType.XLSX;
			case "DOCX":
				return ObjectSharingContext.SqmShareFileType.DOCX;
			case "PPTX":
				return ObjectSharingContext.SqmShareFileType.PPTX;
			case "XLS":
				return ObjectSharingContext.SqmShareFileType.XLS;
			case "DOC":
				return ObjectSharingContext.SqmShareFileType.DOC;
			case "PPT":
				return ObjectSharingContext.SqmShareFileType.PPT;
			case "JPG":
				return ObjectSharingContext.SqmShareFileType.JPG;
			case "PNG":
				return ObjectSharingContext.SqmShareFileType.PNG;
			case "PDF":
				return ObjectSharingContext.SqmShareFileType.PDF;
			case "GIF":
				return ObjectSharingContext.SqmShareFileType.GIF;
			}
			return ObjectSharingContext.SqmShareFileType.Other;
		}

		// Token: 0x060130A4 RID: 77988 RVA: 0x00757EC8 File Offset: 0x007560C8
		private string GetMyPermissionsPageUrl()
		{
			return "MyPermissions.aspx";
		}

		// Token: 0x060130A5 RID: 77989 RVA: 0x00757ED0 File Offset: 0x007560D0
		private ObjectType TranslateUIModeToObjectType()
		{
			ObjectType objectType;
			switch (base.UIMode)
			{
			case AclUIMode.WEB:
				objectType = ObjectType.WEB;
				break;
			case AclUIMode.LIST:
				objectType = ObjectType.LIST;
				break;
			case AclUIMode.GROUP:
				objectType = ObjectType.GROUP;
				break;
			case AclUIMode.DOCLIB:
				objectType = ObjectType.DOCLIB;
				break;
			case AclUIMode.DOCUMENT:
				objectType = ObjectType.DOCUMENT;
				break;
			case AclUIMode.FOLDER:
				objectType = ObjectType.FOLDER;
				break;
			case AclUIMode.LISTITEM:
				objectType = ObjectType.LISTITEM;
				break;
			case AclUIMode.DOCLIBFOLDER:
				objectType = ObjectType.DOCLIBFOLDER;
				break;
			default:
				objectType = ObjectType.GROUP;
				break;
			}
			return objectType;
		}

		// Token: 0x17005BC7 RID: 23495
		// (get) Token: 0x060130A6 RID: 77990 RVA: 0x00757F2F File Offset: 0x0075612F
		internal bool CanGrantPermission
		{
			get
			{
				return this.SPSharingHelper.CanGrantPermission;
			}
		}

		// Token: 0x17005BC8 RID: 23496
		// (get) Token: 0x060130A7 RID: 77991 RVA: 0x00757F3C File Offset: 0x0075613C
		protected internal bool CanSendLink
		{
			get
			{
				bool flag = false;
				try
				{
					flag = this.ShareByLinkUIEnabled && this.ShareByLinkEnabled && this.m_cba.CanManageSharingLink && this.Securable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && !this.m_cba.IrmEnabled;
				}
				catch (ArgumentException)
				{
				}
				return flag;
			}
		}

		// Token: 0x17005BC9 RID: 23497
		// (get) Token: 0x060130A8 RID: 77992 RVA: 0x00757FA4 File Offset: 0x007561A4
		protected internal SharingLinkKind DefaultShareLinkType
		{
			get
			{
				if (this.defaultShareLinkType == null)
				{
					this.defaultShareLinkType = new SharingLinkKind?(SharingLinkKind.Uninitialized);
					this.defaultShareLinkType = new SharingLinkKind?(SPSharingSettingsManager.GetDefaultLinkKind(base.Web, this.Securable));
				}
				return this.defaultShareLinkType.Value;
			}
		}

		// Token: 0x17005BCA RID: 23498
		// (get) Token: 0x060130A9 RID: 77993 RVA: 0x00757FF1 File Offset: 0x007561F1
		protected internal Role DefaultShareLinkPermission
		{
			get
			{
				if (this.defaultShareLinkPermission == null)
				{
					this.defaultShareLinkPermission = new Role?(SPSharingSettingsManager.GetDefaultLinkPermission(base.Web));
				}
				return this.defaultShareLinkPermission.Value;
			}
		}

		// Token: 0x17005BCB RID: 23499
		// (get) Token: 0x060130AA RID: 77994 RVA: 0x00758021 File Offset: 0x00756221
		protected bool UserAllowedByWhoCanShareSetting
		{
			get
			{
				if (this.m_userAllowedByWhoCanShareSetting == null)
				{
					this.m_userAllowedByWhoCanShareSetting = new bool?(SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting());
				}
				return this.m_userAllowedByWhoCanShareSetting.Value;
			}
		}

		// Token: 0x17005BCC RID: 23500
		// (get) Token: 0x060130AB RID: 77995 RVA: 0x0075804B File Offset: 0x0075624B
		protected internal bool CanCreateOrDestroyLink
		{
			get
			{
				return this.ShareByLinkEnabled && (this.Securable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) || this.MembersCanShareMode) && !this.m_cba.IrmEnabled;
			}
		}

		// Token: 0x17005BCD RID: 23501
		// (get) Token: 0x060130AC RID: 77996 RVA: 0x00758080 File Offset: 0x00756280
		protected internal bool CanPickerAcceptAnyEmail
		{
			get
			{
				return (this.Securable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) || this.MembersCanShareMode) && (this.ShareByEmailEnabled || (this.ShareByLinkUIEnabled && this.ShareByLinkEnabled));
			}
		}

		// Token: 0x17005BCE RID: 23502
		// (get) Token: 0x060130AD RID: 77997 RVA: 0x007580BC File Offset: 0x007562BC
		protected bool IsExternalSharingAllowedByDLP
		{
			get
			{
				if (this.m_isExternalSharingAllowedByDLP == null)
				{
					SPListItem splistItem = this.Securable as SPListItem;
					this.m_isExternalSharingAllowedByDLP = new bool?(SPSharingSettingsManager.IsExternalSharingAllowedByDLP(splistItem));
				}
				return this.m_isExternalSharingAllowedByDLP.Value;
			}
		}

		// Token: 0x060130AE RID: 77998 RVA: 0x00758100 File Offset: 0x00756300
		internal bool CusValNoPermissionToInviteGroups_ServerValidate(ArrayList resolvedEntities)
		{
			bool flag = true;
			if (this.AccessRequestMode)
			{
				flag = !this.HasGroupInResolvedEntities(resolvedEntities);
			}
			return flag;
		}

		// Token: 0x060130AF RID: 77999 RVA: 0x00758124 File Offset: 0x00756324
		internal bool CusValGroup_ServerValidate(bool addToGroup, string roleValue)
		{
			this.m_listitemValue = roleValue;
			SPGroup spgroup;
			return !this.TryGetSelectedGroup(addToGroup, out spgroup) || spgroup.CanCurrentUserEditMembership;
		}

		// Token: 0x060130B0 RID: 78000 RVA: 0x0075814C File Offset: 0x0075634C
		private void PrepareStandardRolesStrategyForDocumentSharing(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool sendWelcomeEmail, string emailBody, bool includeAnonymousLink, bool propagateAcl)
		{
			this.PrepareStandardRolesStrategyForDocumentSharing(strategy, userInfoList, null, groupList, resolvedUsers, new ArrayList(), sendWelcomeEmail, emailBody, includeAnonymousLink, propagateAcl);
		}

		// Token: 0x060130B1 RID: 78001 RVA: 0x007588B4 File Offset: 0x00756AB4
		private void PrepareStandardRolesStrategyForDocumentSharing(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUsers, ArrayList resolvedEntities, bool sendWelcomeEmail, string emailBody, bool includeAnonymousLink, bool propagateAcl)
		{
			strategy.PerformSharing = delegate
			{
				bool flag = SPContext.Current.Web != null && SPContext.Current.Web.WebTemplate == "SPSPERS";
				uint num;
				uint num2;
				uint num3;
				string text;
				if (this.MembersCanShareMode)
				{
					if (flag)
					{
						num = TaggingUtilities.ReserveTag(7115215U);
						num2 = TaggingUtilities.ReserveTag(7115216U);
						num3 = TaggingUtilities.ReserveTag(7115217U);
						text = "MySite - MembersCanShare documents and folders";
					}
					else
					{
						num = TaggingUtilities.ReserveTag(7115218U);
						num2 = TaggingUtilities.ReserveTag(7115219U);
						num3 = TaggingUtilities.ReserveTag(7115220U);
						text = "MembersCanShare documents and folders";
					}
				}
				else if (flag)
				{
					num = TaggingUtilities.ReserveTag(7115221U);
					num2 = TaggingUtilities.ReserveTag(7115222U);
					num3 = TaggingUtilities.ReserveTag(7115223U);
					text = "MySite - Full Control Share documents and folders";
				}
				else
				{
					num = TaggingUtilities.ReserveTag(7115224U);
					num2 = TaggingUtilities.ReserveTag(7115225U);
					num3 = TaggingUtilities.ReserveTag(7115226U);
					text = "Full Control Share documents and folders";
				}
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor(text, num, num2, num3, SPLogType.Engagement, null))
				{
					try
					{
						SPListItem splistItem;
						SPList splist;
						SPWeb spweb;
						ObjectSharingContext.SqmShareFileType sqmShareFileType;
						this.FindResourceUrlForItem(out splistItem, out splist, out spweb, out sqmShareFileType);
						Role role = Role.None;
						ObjectSharingContext.SqmSharePermissionLevel sqmSharePermissionLevel = ObjectSharingContext.SqmSharePermissionLevel.Other;
						this.GetSimpleRoleType(out role, out sqmSharePermissionLevel);
						if (includeAnonymousLink)
						{
							SPSecurableObject spsecurableObject = ((splistItem != null) ? splistItem : splist);
							SharingLinkInfo sharingLinkInfo = null;
							Exception ex = null;
							if (role == Role.View)
							{
								SPDocumentSharingManager.EnsureAnonymousLink(spsecurableObject, false, out sharingLinkInfo, out ex);
							}
							else if (role == Role.Edit || role == Role.Owner)
							{
								SPDocumentSharingManager.EnsureAnonymousLink(spsecurableObject, true, out sharingLinkInfo, out ex);
							}
							if (sharingLinkInfo != null)
							{
								ULS.SendTraceTag(20977239U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext-UpdateDocumentSharingInfo: start redeeming the internal users.");
								bool flag2 = !SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(this.Web.CurrentUser);
								this.PreRedeemUsersOnShare(sharingLinkInfo, userList, userInfoList, resolvedUsers, false, flag2);
								List<UserSharingResult> list = new List<UserSharingResult>();
								if (resolvedUsers.Count > 0 && sendWelcomeEmail)
								{
									ULS.SendTraceTag(20977241U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext: start sending email to resolved users.");
									if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail))
									{
										this.SPSharingHelper.SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, new List<int>(), emailBody, sharingLinkInfo);
									}
									else
									{
										this.SPSharingHelper.SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, new List<int>(), emailBody, sharingLinkInfo.Url);
									}
									foreach (object obj in resolvedUsers)
									{
										SPUser spuser = (SPUser)obj;
										list.Add(new UserSharingResult
										{
											User = spuser.ID.ToString(),
											IsUserKnown = true,
											DisplayName = spuser.Name,
											Email = spuser.Email
										});
									}
								}
								strategy.State[SharingStrategy.ShareResultKey] = list;
							}
							else
							{
								ULS.SendTraceTag(20977240U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext-UpdateDocumentSharingInfo: can not redeem internal users since secobject or sharing link is null.");
								if (ex != null)
								{
									throw ex;
								}
								throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ShareByLink_EnsureLinkFailed", new object[0]))
								{
									Data = { 
									{
										ObjectSharingContext.ShareFailureKey,
										ObjectSharingContext.ShareFailure.SharingAnonymousLink
									} }
								};
							}
						}
						else
						{
							List<UserRoleAssignment> list2 = new List<UserRoleAssignment>();
							foreach (SPUserInfo spuserInfo in userInfoList)
							{
								UserRoleAssignment userRoleAssignment = new UserRoleAssignment(spuserInfo.LoginName, role);
								list2.Add(userRoleAssignment);
							}
							if (resolvedUsers != null && resolvedUsers.Count > 0)
							{
								SPUserCollection resolvedUsers2 = resolvedUsers;
								foreach (object obj2 in resolvedUsers2)
								{
									SPUser spuser2 = (SPUser)obj2;
									UserRoleAssignment userRoleAssignment2 = new UserRoleAssignment(spuser2.LoginName, role);
									list2.Add(userRoleAssignment2);
									if (string.IsNullOrEmpty(spuser2.Email) && spuser2.IsShareByEmailGuestUser)
									{
										foreach (object obj3 in resolvedEntities)
										{
											PickerEntity pickerEntity = (PickerEntity)obj3;
											if (pickerEntity.Key.Equals(spuser2.LoginName))
											{
												string text2 = pickerEntity.EntityData[PeopleEditor.PeopleInfo.OtherMails] as string;
												if (!string.IsNullOrEmpty(text2))
												{
													spuser2.Email = text2;
													ULS.SendTraceTag(21362140U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext::PrepareStandardRolesStrategyForDocumentSharing: Updated Email with Other mail address for resolved external user '{0}' and othermail '{1}'.", new object[] { pickerEntity.Key, text2 });
													break;
												}
												ULS.SendTraceTag(21362141U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext::PrepareStandardRolesStrategyForDocumentSharing: Could not update with Other mail address for resolved external user {0}. It is empty.", new object[] { pickerEntity.Key });
												break;
											}
										}
									}
								}
							}
							if (groupList.Count != 0)
							{
								SPGroupCollection collection = this.Web.SiteGroups.GetCollection(groupList.ToArray());
								foreach (object obj4 in collection)
								{
									SPGroup spgroup = (SPGroup)obj4;
									UserRoleAssignment userRoleAssignment3 = new UserRoleAssignment(spgroup.LoginName, role);
									list2.Add(userRoleAssignment3);
								}
							}
							int num4 = resolvedUsers.Count + groupList.Count + userInfoList.Count;
							SQM.AddTo3WideStream(SQMDP.DATAID_MYBRARYFILESHARING, (uint)sqmSharePermissionLevel, (uint)sqmShareFileType, (uint)num4);
							List<UserSharingResult> list3 = this.UpdateDocumentSharingInfo(spweb, splist, splistItem, list2, this.IntendedForSharing, resolvedUsers, sendWelcomeEmail, emailBody, includeAnonymousLink, propagateAcl, false);
							strategy.State[SharingStrategy.ShareResultKey] = list3;
						}
						if (this.MembersCanShareMode)
						{
							this.AuditLogDocumentShareAction(groupList, userInfoList, resolvedUsers, role);
						}
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex2)
					{
						SharingMonitoringHelper.LogMonitoringFailure(spreliabilityMonitor, ex2);
						throw;
					}
				}
			};
			strategy.SendResourceMail = delegate
			{
			};
		}

		// Token: 0x060130B2 RID: 78002 RVA: 0x0075895C File Offset: 0x00756B5C
		private void FindResourceUrlForItem(out SPListItem inItem, out SPList inList, out SPWeb inWeb, out ObjectSharingContext.SqmShareFileType sqmShareFileType)
		{
			sqmShareFileType = ObjectSharingContext.SqmShareFileType.Other;
			switch (base.UIMode)
			{
			case AclUIMode.DOCLIB:
				inItem = null;
				inList = this.m_list;
				inWeb = inList.ParentWeb;
				sqmShareFileType = ObjectSharingContext.SqmShareFileType.Folder;
				return;
			case AclUIMode.DOCUMENT:
			case AclUIMode.FOLDER:
			case AclUIMode.LISTITEM:
			case AclUIMode.DOCLIBFOLDER:
				inItem = this.Securable as SPListItem;
				inList = inItem.ParentList;
				inWeb = inList.ParentWeb;
				if (inItem.Folder != null)
				{
					if (inItem.ProgId.Equals("SharePoint.DocumentSet", StringComparison.Ordinal))
					{
						sqmShareFileType = ObjectSharingContext.SqmShareFileType.Docset;
						return;
					}
					sqmShareFileType = ObjectSharingContext.SqmShareFileType.Folder;
					return;
				}
				else
				{
					if (inItem.File != null)
					{
						sqmShareFileType = this.GetShareFileType(inItem.File.Name);
						return;
					}
					return;
				}
				break;
			}
			throw new InvalidOperationException("PerformDocumentSharing can only be called for items in lists and libraries.");
		}

		// Token: 0x060130B3 RID: 78003 RVA: 0x00758A2C File Offset: 0x00756C2C
		internal static void GetSimpleRoleType(out Role role, out ObjectSharingContext.SqmSharePermissionLevel sqmShareLevel, SPRoleDefinition roleDefinition)
		{
			int roleDefinitionIdFromWeb = SPDocumentSharingManager.GetRoleDefinitionIdFromWeb(roleDefinition.ParentWeb, Role.Edit);
			int roleDefinitionIdFromWeb2 = SPDocumentSharingManager.GetRoleDefinitionIdFromWeb(roleDefinition.ParentWeb, Role.View);
			role = Role.None;
			sqmShareLevel = ObjectSharingContext.SqmSharePermissionLevel.Other;
			if (roleDefinition.Id == roleDefinitionIdFromWeb2)
			{
				role = Role.View;
				sqmShareLevel = ObjectSharingContext.SqmSharePermissionLevel.ViewOnly;
				return;
			}
			if (roleDefinition.Id == roleDefinitionIdFromWeb)
			{
				role = Role.Edit;
				sqmShareLevel = ObjectSharingContext.SqmSharePermissionLevel.ViewAndEdit;
				return;
			}
			if (roleDefinition.Type == SPRoleType.Administrator)
			{
				role = Role.Owner;
				sqmShareLevel = ObjectSharingContext.SqmSharePermissionLevel.FullControl;
				return;
			}
			if (roleDefinition.Type == SPRoleType.Reviewer)
			{
				role = Role.Review;
				sqmShareLevel = ObjectSharingContext.SqmSharePermissionLevel.ViewAndReview;
				return;
			}
			throw new InvalidOperationException("PerformDocumentSharing can only be used with View, Review, Edit or Owner roles.");
		}

		// Token: 0x060130B4 RID: 78004 RVA: 0x00758AA4 File Offset: 0x00756CA4
		private void GetSimpleRoleType(out Role role, out ObjectSharingContext.SqmSharePermissionLevel sqmShareLevel)
		{
			SPRoleDefinitionBindingCollection roleBindingsFromSelection = this.GetRoleBindingsFromSelection();
			SPRoleDefinition sproleDefinition = null;
			if (roleBindingsFromSelection.Count > 0)
			{
				sproleDefinition = roleBindingsFromSelection[0];
			}
			else
			{
				if (ObjectSharingContext.IsValidateRoleValueKSActive())
				{
					throw new InvalidOperationException("PerformDocumentSharing was called with no role definitions.");
				}
				this.ThrowInvalidPermissionLevelException();
			}
			role = Role.None;
			sqmShareLevel = ObjectSharingContext.SqmSharePermissionLevel.Other;
			ObjectSharingContext.GetSimpleRoleType(out role, out sqmShareLevel, sproleDefinition);
		}

		// Token: 0x060130B5 RID: 78005 RVA: 0x00758AF4 File Offset: 0x00756CF4
		private void AuditLogDocumentShareAction(List<string> groupList, List<SPUserInfo> userInfoList, SPUserCollection resolvedUsers, Role role)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPUserInfo spuserInfo in userInfoList)
			{
				stringBuilder.Append(spuserInfo.LoginName + ", ");
			}
			foreach (object obj in resolvedUsers)
			{
				SPUser spuser = (SPUser)obj;
				stringBuilder.Append(spuser.LoginName + ", ");
			}
			foreach (string text in groupList)
			{
				stringBuilder.Append(text + ", ");
			}
			SPAudit.WriteAuditEvent(this.TargetWeb, this.TargetWeb.Url, this.AuditEventType, SPAuditEventType.SecGroupMemberAdd, "SHAREPOINT", "ACLINV.ASPX_MEMBERSCANSHARE", string.Format(CultureInfo.InvariantCulture, "<Sharer>{0}</Sharer><Sharees>{1}</Sharees><Role>{2}</Role>", new object[]
			{
				this.TargetWeb.CurrentUser,
				stringBuilder,
				role
			}));
		}

		// Token: 0x060130B6 RID: 78006 RVA: 0x00758C60 File Offset: 0x00756E60
		private List<UserSharingResult> UpdateDocumentSharingInfo(SPWeb inWeb, SPList inList, SPListItem inItem, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool sendWelcomeEmail, string emailBody, bool includeAnonymousLink, bool propagateAcl, bool recordActivity = true)
		{
			return SPDocumentSharingManager.UpdateDocumentSharingInfo(inWeb, inList, inItem, userRoleAssignments, validateExistingPermissions, resolvedUsers, true, sendWelcomeEmail, emailBody, includeAnonymousLink, propagateAcl, recordActivity);
		}

		// Token: 0x060130B7 RID: 78007 RVA: 0x00758C88 File Offset: 0x00756E88
		private void ComputeNotificationScriptParameters(out string itemName, out string iconLocation)
		{
			itemName = this.m_cba.StrName;
			iconLocation = null;
			if (base.UIMode == AclUIMode.WEB)
			{
				SPWeb spweb = this.Securable as SPWeb;
				if (spweb != null)
				{
					iconLocation = (string.IsNullOrEmpty(spweb.SiteLogoUrl) ? spweb.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(spweb) + "/images/siteicon.png") : spweb.SiteLogoUrl);
					return;
				}
			}
			else if (base.UIMode == AclUIMode.DOCUMENT || base.UIMode == AclUIMode.DOCLIBFOLDER || this.IsSharingListItem)
			{
				SPListItem splistItem = this.Securable as SPListItem;
				if (splistItem != null)
				{
					SPWeb web = splistItem.Web;
					SPFile file = splistItem.File;
					if (file != null)
					{
						iconLocation = web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web) + "/images/" + file.IconUrl);
						return;
					}
					SPFolder folder = splistItem.Folder;
					if (folder != null)
					{
						string progID = folder.ProgID;
						if (!string.IsNullOrWhiteSpace(progID))
						{
							iconLocation = SPUtility.MapToIcon(web, folder.Path, progID);
						}
						if (string.IsNullOrWhiteSpace(iconLocation))
						{
							iconLocation = "folder.gif";
						}
						iconLocation = web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web) + "/images/" + iconLocation);
					}
				}
			}
		}

		// Token: 0x060130B8 RID: 78008 RVA: 0x00758DB4 File Offset: 0x00756FB4
		private SharingResult GetSharingResults(SharingStrategy strategy, bool hasInternalUsersOrGroups, bool hasExternalUsers, bool includeAnonymousLink, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUserCollection)
		{
			SharingResult sharingResult = new SharingResult();
			string text;
			string text2;
			this.ComputeNotificationScriptParameters(out text, out text2);
			sharingResult.IconUrl = text2;
			sharingResult.Name = text;
			sharingResult.Url = this.m_cba.StrUrl;
			if (strategy.State.ContainsKey(SharingStrategy.InvitationResultKey))
			{
				sharingResult.InvitedUsers = strategy.State[SharingStrategy.InvitationResultKey] as List<SPInvitationCreationResult>;
			}
			if (strategy.State.ContainsKey(SharingStrategy.AccessRequestKey))
			{
				sharingResult.UsersWithAccessRequests = new SPSharingUserCollection(strategy.State[SharingStrategy.AccessRequestKey] as IEnumerable<SPUser>);
				sharingResult.StatusCode = SharingOperationStatusCode.AccessRequestsQueued;
			}
			List<UserSharingResult> list = new List<UserSharingResult>();
			if (strategy.State.ContainsKey(SharingStrategy.ShareResultKey))
			{
				list = strategy.State[SharingStrategy.ShareResultKey] as List<UserSharingResult>;
			}
			sharingResult.UniquelyPermissionedUsers = list;
			List<UserSharingResult> list2 = new List<UserSharingResult>();
			if (strategy.State.ContainsKey(SharingStrategy.UsersAddedToGroupKey))
			{
				SPUserCollection spuserCollection = strategy.State[SharingStrategy.UsersAddedToGroupKey] as SPUserCollection;
				if (spuserCollection != null)
				{
					foreach (object obj in spuserCollection)
					{
						SPUser spuser = (SPUser)obj;
						list2.Add(new UserSharingResult
						{
							DisplayName = spuser.Name,
							Status = true,
							IsUserKnown = true,
							Email = spuser.Email,
							User = spuser.LoginName
						});
					}
					if (strategy.State.ContainsKey(SharingStrategy.GroupKey))
					{
						sharingResult.GroupUsersAddedTo = strategy.State[SharingStrategy.GroupKey] as SPGroup;
					}
				}
				if (userInfoList != null)
				{
					foreach (SPUserInfo spuserInfo in userInfoList)
					{
						list2.Add(new UserSharingResult
						{
							DisplayName = spuserInfo.Name,
							Email = spuserInfo.Email,
							Status = true,
							IsUserKnown = true
						});
					}
				}
				sharingResult.UsersAddedToGroup = list2;
			}
			sharingResult.UniquelyPermissionedUsers = list;
			if (groupList.Count != 0)
			{
				SPGroupCollection collection = base.Web.SiteGroups.GetCollection(groupList.ToArray());
				sharingResult.GroupsSharedWith = collection;
			}
			return sharingResult;
		}

		// Token: 0x060130B9 RID: 78009 RVA: 0x00759038 File Offset: 0x00757238
		protected internal void SendResourceIsAvailableNotification(ArrayList pickerEntities, SPUserCollection resolvedUsers, List<int> userIdNotificationExclusionList, string subject, string message, string anonymousLink, bool addToGroup)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				this.SPSharingHelper.SendResourceIsAvailableNotification(pickerEntities, resolvedUsers, userIdNotificationExclusionList, message, anonymousLink);
				return;
			}
			List<string> list = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in pickerEntities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				this.AddToMailToList(list, pickerEntity);
			}
			if (list.Count == 0)
			{
				ULS.SendTraceTag(7115227U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ObjectSharingContext::SendResourceIsAvailableNotification was called with mailToList.Count == 0. This could mean that the users may not have been correctly resolved.Aborting sending email since I cannot find any users.");
				return;
			}
			subject = subject.Trim();
			message = message.Trim();
			SPGroup spgroup;
			if (!this.TryGetSelectedGroup(addToGroup, out spgroup))
			{
				stringBuilder.Append(this.m_cba.StrMailBody);
				stringBuilder.Append("<br />");
				stringBuilder.Append("<br />");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(message));
			}
			else
			{
				string text = string.Concat(new string[]
				{
					this.TargetWeb.Url,
					"/",
					SPUtility.GetLayoutsFolder(base.SharingInputs.Web.Site),
					"/people.aspx?MembershipGroupId=",
					SPHttpUtility.UrlKeyValueEncode(spgroup.ID.ToString(CultureInfo.InvariantCulture))
				});
				string text2 = string.Empty;
				SPListItem itemById = base.Web.SiteUserInfoList.GetItemById(spgroup.ID);
				SPFieldMultiLineText spfieldMultiLineText = (SPFieldMultiLineText)base.Web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
				object obj2 = itemById[spfieldMultiLineText.InternalName];
				string text3 = SPHttpUtility.ConvertSimpleHtmlToText((string)obj2, -1);
				if (text3 == null)
				{
					text3 = string.Empty;
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text2 = "\n" + SPResource.GetString("ACLAddGroupBodyDesc", new object[] { text3 });
				}
				string text4 = string.Empty;
				if (!string.IsNullOrEmpty(spgroup.DistributionGroupEmail))
				{
					text4 = "\n" + SPResource.GetString("ACLAddGroupBodyDLEmail", new object[] { SPHttpUtility.HtmlEncode(spgroup.DistributionGroupEmail) });
				}
				stringBuilder.Append(SPResource.GetString("ACLAddGroupBody", new object[]
				{
					SPHttpUtility.HtmlEncode(spgroup.Name),
					SPHttpUtility.HtmlEncode(base.Web.CurrentUser.Name),
					SPHttpUtility.HtmlEncode(base.Web.CurrentUser.LoginName),
					SPHttpUtility.HtmlEncode(text2),
					SPHttpUtility.HtmlEncode(message),
					string.Concat(new string[]
					{
						"<a href=\"",
						SPHttpUtility.UrlPathEncode(this.TargetWeb.Url, true, false),
						"\">",
						SPHttpUtility.HtmlEncode(this.TargetWeb.Url),
						"</a>"
					}),
					text4,
					string.Concat(new string[]
					{
						"<a href=\"",
						SPHttpUtility.UrlPathEncode(text, true, false),
						"\">",
						SPHttpUtility.HtmlEncode(text),
						"</a>"
					})
				}));
			}
			stringBuilder.Replace("\n", "<br />");
			stringBuilder.Append("<br />");
			stringBuilder.Append("<br />");
			foreach (string text5 in list)
			{
				if (!SPUtility.SendEmail(this.TargetWeb, true, false, text5, subject, stringBuilder.ToString(), true))
				{
					throw new SPException(SPResource.GetString("AclEmailErr", new object[0]));
				}
			}
		}

		// Token: 0x060130BA RID: 78010 RVA: 0x00759420 File Offset: 0x00757620
		private void AddToMailToList(List<string> mailToList, PickerEntity entity)
		{
			if (!PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(entity))
			{
				if (!entity.EntityData.ContainsKey(PeopleEditor.PeopleInfo.SPGroupId))
				{
					SPUser byLoginNoThrow = this.TargetWeb.Users.GetByLoginNoThrow(entity.Key);
					if (byLoginNoThrow != null && !string.IsNullOrEmpty(byLoginNoThrow.Email))
					{
						mailToList.Add(byLoginNoThrow.Email);
						return;
					}
					string text = (string)entity.EntityData[PeopleEditor.PeopleInfo.Email];
					if (!string.IsNullOrEmpty(text))
					{
						mailToList.Add(text);
						return;
					}
					ULS.SendTraceTag(7115230U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ObjectSharingContext::AddToMailToList User entity with id {0} has NO email address associated. Cannot add the user to the resolved users list to send emails to.", new object[] { entity.EntityLookupId });
					return;
				}
				else
				{
					string text2 = entity.EntityData[PeopleEditor.PeopleInfo.SPGroupId] as string;
					if (text2 != null)
					{
						SPGroup byID = this.TargetWeb.SiteGroups.GetByID(int.Parse(text2, CultureInfo.InvariantCulture));
						foreach (object obj in byID.Users)
						{
							SPUser spuser = (SPUser)obj;
							if (!string.IsNullOrEmpty(spuser.Email))
							{
								mailToList.Add(spuser.Email);
							}
							else
							{
								ULS.SendTraceTag(7115231U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ObjectSharingContext::AddToMailToList user entity with id {0} has NO email address associated. Cannot add the user to the resolved users list to send emails to.", new object[] { entity.EntityLookupId });
							}
						}
					}
				}
			}
		}

		// Token: 0x060130BB RID: 78011 RVA: 0x007595A0 File Offset: 0x007577A0
		private void HandleNoAclEmailOnlySharing(List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUsers, ArrayList resolvedEntities, string emailSubject, string emailBody)
		{
			SPBasePermissions spbasePermissions;
			if (base.UIMode == AclUIMode.WEB)
			{
				spbasePermissions = SPBasePermissions.ViewPages;
			}
			else
			{
				if (base.UIMode != AclUIMode.DOCUMENT && base.UIMode != AclUIMode.DOCLIBFOLDER && !this.IsSharingListItem)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "ObjectSharingContext.HandleNoAclEmailOnlySharing() Cannot share when the object being shared is {0}", new object[] { base.UIMode });
					ULS.SendTraceTag(7639586U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
					throw new InvalidOperationException(SPResource.GetString("MembersCanShareStrategyException", new object[0]));
				}
				spbasePermissions = SPBasePermissions.ViewListItems;
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
			{
				foreach (object obj in resolvedUsers)
				{
					SPUser spuser = (SPUser)obj;
					bool flag;
					if (SPKillSwitch.IsActivated(ObjectSharingContext.PermissionsCheckShareNoAclKSId, "03/08/2018", "PermissionsCheckShareNoAcl"))
					{
						flag = (this.Securable.GetUserEffectivePermissionsOptimized(spuser) & spbasePermissions) == spbasePermissions;
					}
					else
					{
						flag = SPSharingPermissionsHelper.DoesUserHavePermissions(spuser, this.Securable, spbasePermissions);
					}
					if (!flag)
					{
						ULS.SendTraceTag(7639587U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ObjectSharingContext.HandleNoAclEmailOnlySharing() Cannot share link to user {0} becuase user does not have {1} permission to view the object.");
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientNotEnoughPermission", new object[] { spuser.LoginName }), -2130575137);
					}
					ULS.SendTraceTag(7639616U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext.HandleNoAclEmailOnlySharing() Can share to User {0} as user has {1} permission to view the object.");
				}
			}
			if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail))
			{
				this.SPSharingHelper.SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, null, emailBody, null);
				return;
			}
			this.SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, null, emailSubject, emailBody, null, false);
		}

		// Token: 0x060130BC RID: 78012 RVA: 0x00759910 File Offset: 0x00757B10
		private ShareMode HandleResolvedUsersOrGroups(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUsers, ArrayList resolvedEntities, bool sendWelcomeEmailChecked, string emailSubject, string emailBody, bool includeAnonymousLink, bool addToGroup, bool propagateAcl)
		{
			ShareMode shareMode = ShareMode.None;
			List<int> userIdNotificationExclusionList = null;
			if (this.MembersCanShareMode)
			{
				shareMode = ShareMode.MembersCanShare;
				this.PrepareStrategyForMembersCanShare(strategy, userInfoList, groupList, resolvedUsers, includeAnonymousLink, sendWelcomeEmailChecked, emailBody, propagateAcl);
				ULS.SendTraceTag(7115232U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Sharing strategy used: PrepareStrategyForMembersCanShare ");
			}
			else if (this.AccessRequestMode)
			{
				shareMode = ShareMode.AccessRequest;
				userIdNotificationExclusionList = new List<int>();
				this.PrepareStrategyForAccessRequests(strategy, resolvedUsers, userInfoList, sendWelcomeEmailChecked, emailSubject, emailBody, userIdNotificationExclusionList);
				ULS.SendTraceTag(7115233U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Sharing strategy used: PrepareStrategyForAccessRequests ");
			}
			else
			{
				SPGroup spgroup = null;
				if (this.TryGetSelectedGroup(addToGroup, out spgroup))
				{
					if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(base.Web.CurrentUser) && !SPPreventExternalUsersFromResharingUtility.CanExternalUserEditGroupMembers(base.Web, base.Web.CurrentUser, spgroup, base.Web.Site.SiteSubscription))
					{
						throw new SPException(SPResource.GetString("AccessDenied", new object[0]), -2130575132);
					}
					shareMode = ShareMode.AddToGroup;
					this.PrepareStrategyForGroupSharing(strategy, spgroup, userInfoList, groupList, resolvedUsers);
					ULS.SendTraceTag(7115234U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Sharing strategy used: PrepareStrategyForGroupSharing ");
				}
				else if (this.CanGrantPermission)
				{
					shareMode = ShareMode.GrantPermissions;
					if (this.UseStandardRoles && ObjectSharingContext.IsStandardRole(this.SelectedItemValue))
					{
						this.PrepareStandardRolesStrategyForDocumentSharing(strategy, userInfoList, userList, groupList, resolvedUsers, resolvedEntities, sendWelcomeEmailChecked, emailBody, includeAnonymousLink, propagateAcl);
						ULS.SendTraceTag(7115235U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Sharing strategy used: PrepareStandardRolesStrategyForDocumentSharing ");
					}
					else
					{
						this.PrepareArbitraryRolesStrategyForDocumentSharing(strategy, userInfoList, userList, groupList, resolvedUsers, includeAnonymousLink, propagateAcl);
						ULS.SendTraceTag(7115264U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Sharing strategy used: PrepareArbitraryRolesStrategyForDocumentSharing ");
					}
				}
				else if (!SPKillSwitch.IsActivated(ObjectSharingContext.ThrowViewerSharesARDisabledKSId, "09/28/2017", "ThrowViewerSharesARDisabledKSId"))
				{
					ULS.SendTraceTag(24962446U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Aclinv::HandleResolvedUsersOrGroups() - Caller doesn't have enough permission to call share object.");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoPermissionMessage", new object[0]), -2130575137);
				}
			}
			if (sendWelcomeEmailChecked && strategy.SendResourceMail == null)
			{
				strategy.SendResourceMail = delegate
				{
					string text = null;
					if (strategy.State.ContainsKey(SharingStrategy.AnonymousLinkKey))
					{
						text = strategy.State[SharingStrategy.AnonymousLinkKey] as string;
					}
					if (text == null && SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail))
					{
						ULS.SendTraceTag(24241181U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ObjectSharingContext::HandleResolvedUsersOrGroups() - Calling SendResourceIsAvailableNotification");
						this.LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(24241182U), ULSTraceLevel.Medium, "ObjectSharingContext::HandleResolvedUsersOrGroups:", " before SendResourceIsAvailableNotification()", null, null, null, null, resolvedUsers);
						this.SPSharingHelper.SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, userIdNotificationExclusionList, emailBody, null);
						this.LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(24241183U), ULSTraceLevel.Medium, "ObjectSharingContext::HandleResolvedUsersOrGroups:", " after SendResourceIsAvailableNotification()", null, null, null, null, resolvedUsers);
						return;
					}
					ULS.SendTraceTag(7115265U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Calling SendResourceIsAvailableNotification");
					this.LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7639617U), ULSTraceLevel.Medium, "ObjectSharingContext::HandleResolvedUsersOrGroups:", " before SendResourceIsAvailableNotification()", null, null, null, null, resolvedUsers);
					this.SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, userIdNotificationExclusionList, emailSubject, emailBody, text, addToGroup);
					this.LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7639618U), ULSTraceLevel.Medium, "ObjectSharingContext::HandleResolvedUsersOrGroups:", " after SendResourceIsAvailableNotification()", null, null, null, null, resolvedUsers);
				};
			}
			strategy.IsDeferred = false;
			strategy.ForInternalUsers = true;
			SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(this.MembersCanShareMode, delegate
			{
				strategy.Share();
			});
			return shareMode;
		}

		// Token: 0x060130BD RID: 78013 RVA: 0x00759BEC File Offset: 0x00757DEC
		private void PrepareStrategyForMembersCanShare(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool includeAnonymousLink, bool sendWelcomeEmailChecked, string emailBody, bool propagateAcl)
		{
			this.SPSharingHelper.PrepareStrategyForMembersCanShare(strategy, new SPSharingHelper.PrepareStandardRolesStrategyForDocumentSharing(this.PrepareStandardRolesStrategyForDocumentSharing), userInfoList, groupList, resolvedUsers, includeAnonymousLink, sendWelcomeEmailChecked, emailBody, propagateAcl);
		}

		// Token: 0x060130BE RID: 78014 RVA: 0x00759C34 File Offset: 0x00757E34
		private void HandleExternalUsers(SharingStrategy strategy, List<string> externalUsersList, ArrayList resolvedEntities, SPUserCollection resolvedUsers, bool includeAnonymousLink, string emailSubject, string emailBody, bool addToGroup, bool sendEmail, bool propagateAcl)
		{
			this.PrepareStrategyForInvitations(strategy, externalUsersList, resolvedEntities, resolvedUsers, includeAnonymousLink, emailSubject, emailBody, addToGroup, sendEmail, propagateAcl);
			strategy.IsDeferred = false;
			strategy.ForInternalUsers = false;
			SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(this.MembersCanShareMode, delegate
			{
				strategy.Share();
			});
		}

		// Token: 0x060130BF RID: 78015 RVA: 0x00759C9C File Offset: 0x00757E9C
		private void LogUserListEmailAddressesTag(uint tagID, ULSTraceLevel logLevel, string prependMsg, string appendMsg, List<string> userList, List<string> groupList, List<string> externalUsersList, List<SPUserInfo> userInfoList, SPUserCollection resolvedUsers)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
			{
				if (userList != null)
				{
					ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_General, logLevel, "{0} Internal user email addresses{1}: {2}", new object[]
					{
						prependMsg,
						appendMsg,
						string.Join(";", userList.ToArray())
					});
				}
				if (groupList != null)
				{
					ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_General, logLevel, "{0} Group email addresses{1}: {2}", new object[]
					{
						prependMsg,
						appendMsg,
						string.Join(";", groupList.ToArray())
					});
				}
				if (externalUsersList != null)
				{
					ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_General, logLevel, "{0} External email addresses{1}: {2}", new object[]
					{
						prependMsg,
						appendMsg,
						string.Join(";", externalUsersList.ToArray())
					});
				}
				StringBuilder stringBuilder = new StringBuilder();
				if (userInfoList != null)
				{
					foreach (SPUserInfo spuserInfo in userInfoList)
					{
						stringBuilder.Append(spuserInfo.Email + ";");
					}
					ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_General, logLevel, "{0} SPUserInfo email addresses{1}: {2}", new object[]
					{
						prependMsg,
						appendMsg,
						stringBuilder.ToString()
					});
				}
				if (resolvedUsers != null)
				{
					foreach (object obj in resolvedUsers)
					{
						SPUser spuser = (SPUser)obj;
						if (SPUnifiedGroup.IsUnifiedGroup(spuser))
						{
							SPReliabilityMonitorBase.WriteUsageTag(7886994U, "Share with UnifiedGroup attempt", null, default(Guid), null, null);
						}
						stringBuilder.Append(spuser.Email + ";");
					}
					ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_General, logLevel, "{0} Resolved users email addresses{1}: {2}", new object[]
					{
						prependMsg,
						appendMsg,
						stringBuilder.ToString()
					});
				}
			}
		}

		// Token: 0x060130C0 RID: 78016 RVA: 0x00759EB8 File Offset: 0x007580B8
		internal SharingResult Share(ArrayList resolvedEntities, bool sendEmail, bool includeAnonymousLink, string emailSubject, string emailBody, string roleValue, bool propagateAcl)
		{
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && !SPPreventExternalUsersFromResharingUtility.CanUserShareSecurable(this.Securable))
			{
				ULS.SendTraceTag(19732057U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ObjectSharingContext::Share(): External Users with no Manage Permissions are not allowed to reshare.");
				throw new SPException(SPResource.GetString("AccessDenied", new object[0]), -2130575132);
			}
			if (this.MembersCanShareMode && ObjectSharingContext.IsRole(roleValue, 1073741829))
			{
				ULS.SendTraceTag(20771414U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext::Share(): Member trying to share with full control. RoleValue = {0}", new object[] { roleValue });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoPermissionMessage", new object[0]), -2130575137);
			}
			SPSharingUtility.ValidatePeoplePickerEntitiesAreResolved(resolvedEntities);
			SPSharingUtility.ValidatePeoplePickerInputEmailAddresses(resolvedEntities, sendEmail);
			this.SelectedItemValue = roleValue;
			ShareMode shareMode = ShareMode.None;
			List<string> list = null;
			List<string> list2 = null;
			List<string> list3 = null;
			List<SPUserInfo> list4 = null;
			SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities(resolvedEntities, out list, out list2, out list3, out list4);
			if (SPSharingUtility.IsExistingGuestSharingValidationFlightEnabled())
			{
				bool flag = SPSharingUtility.HasExistingGuestUsers(list4);
				ULS.SendTraceTag(22358235U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext::Share(): Resolved users have existing guest users?{0}.", new object[] { flag });
				if (flag)
				{
					this.ValidateExternalSharingIsAllowed(true);
				}
			}
			bool flag2 = list3 != null && list3.Count > 0;
			if (flag2)
			{
				SPUserEngagement.WriteLog("ShareExternalEmailCount", new Dictionary<string, object> { { "ExternalEmailCount", list3.Count } });
				if (SPSharingUtility.IsExistingGuestSharingValidationFlightEnabled())
				{
					this.ValidateExternalSharingIsAllowed(false);
				}
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle))
				{
					ULS.SendTraceTag(36487569U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.Share: validating external sharing throttle limit");
					SPSharingUtility.ValidateExternalSharingThrottleSettings(list3.Count, this.SiteSubscriptionSharingSettings);
				}
			}
			this.LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7115266U), ULSTraceLevel.Medium, "ObjectSharingContext::BtnOK_Click:", " after SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities()", list, list2, list3, list4, null);
			bool flag3 = false;
			SPUserCollection spuserCollection = this.InitResolvedUserCollection(list, list4);
			bool flag4 = SPSharingUtility.ShouldAllowEveryoneClaim();
			bool flag5 = SPSharingUtility.ShouldAllowEveryoneExceptExternalUsersClaim();
			bool flag6 = SPSharingUtility.ShouldAllowAllUsersClaim();
			if (!flag4 || !flag5 || !flag6)
			{
				if (spuserCollection != null)
				{
					foreach (object obj in spuserCollection)
					{
						SPUser spuser = (SPUser)obj;
						if (!SPSharingUtility.IsClaimAllowed(spuser.LoginName, flag4, flag5, flag6))
						{
							throw SPSharingUtility.CreateClaimNotAllowedException(spuser.Name);
						}
						if (spuser.IsEmailAuthenticationGuestUser)
						{
							flag3 = true;
						}
					}
				}
				if (list4 != null)
				{
					foreach (SPUserInfo spuserInfo in list4)
					{
						if (!SPSharingUtility.IsClaimAllowed(spuserInfo.LoginName, flag4, flag5, flag6))
						{
							throw SPSharingUtility.CreateClaimNotAllowedException(spuserInfo.Name);
						}
					}
				}
			}
			this.LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7115267U), ULSTraceLevel.Medium, "ObjectSharingContext::BtnOK_Click:", " after InitResolvedUserCollection()", list, null, null, list4, spuserCollection);
			bool flag7 = (list != null && list.Count > 0) || (list2 != null && list2.Count > 0) || (list4 != null && list4.Count > 0);
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CheckInvitationEmailBodyLimit) && emailBody != null && SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(emailBody.Trim(), false).Length > 500)
			{
				throw new SPException(SPResource.GetString("SharingDialogEmailBodyTooLongMessage", new object[] { 500 }), -2130575133);
			}
			SharingStrategy sharingStrategy = SharingStrategy.EstablishStrategy(this.Securable, this.TranslateUIModeToObjectType(), null, null, null, null, null, this.UseStandardRoles);
			if (includeAnonymousLink)
			{
				sharingStrategy.State[SharingStrategy.AnonymousLinkKey] = null;
			}
			if (propagateAcl && base.UIMode == AclUIMode.WEB)
			{
				ULS.SendTraceTag(19944611U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext::Share(): Trying to share Web with propagateAcl = true, setting it to false.");
				SPReliabilityMonitorBase.WriteUsageTag(19944640U, "Share Web with propagateAcl =  true", null, default(Guid), null, null);
				propagateAcl = false;
			}
			if (flag7)
			{
				try
				{
					shareMode = this.HandleResolvedUsersOrGroups(sharingStrategy, list4, list, list2, spuserCollection, resolvedEntities, sendEmail, emailSubject, emailBody, includeAnonymousLink, this.AddToGroup, propagateAcl);
				}
				catch (Exception ex)
				{
					if (ex.HResult == -2147352566)
					{
						string resourceString = base.GetResourceString("aclinv_ErrorMsg_TooManySubscopes", new object[0]);
						ULS.SendTraceTag(7115268U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ObjectSharingContext::Share(): Sharing dialog - {0} - {1}.", new object[] { resourceString, ex.Message });
					}
					throw;
				}
			}
			if (flag2 || (flag3 && SPSharingUtility.IsEmailAuthenticationGuestUsersEnabled()))
			{
				if (!SPSharingUtility.IsExistingGuestSharingValidationFlightEnabled() && !this.ShareByEmailEnabled)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser", new object[0]), -2130575132);
				}
				ULS.SendTraceTag(33645645U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext::Share - NewExternalEmailSendCount:[{0}]", new object[] { list3.Count<string>() });
				this.HandleExternalUsers(sharingStrategy, list3, resolvedEntities, spuserCollection, includeAnonymousLink, emailSubject, emailBody, this.AddToGroup, sendEmail, propagateAcl);
			}
			SharingResult sharingResults = this.GetSharingResults(sharingStrategy, flag7, flag2, includeAnonymousLink, list4, list, list2, spuserCollection);
			sharingResults.NumberOfUsers = ((list != null) ? list.Count : 0);
			sharingResults.NumberOfGroups = ((list2 != null) ? list2.Count : 0);
			sharingResults.NumberOfExternalUsers = (flag2 ? list3.Count : 0);
			sharingResults.ShareMode = shareMode;
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle) && sharingResults.NumberOfExternalUsers > 0)
			{
				int num = 0;
				foreach (SPInvitationCreationResult spinvitationCreationResult in sharingResults.InvitedUsers)
				{
					if (spinvitationCreationResult.Succeeded)
					{
						num++;
					}
				}
				SPAggregateResourceTally.ChargeCurrent(SPResourceKind.ExternalSharingInvitationEmails, num);
				ULS.SendTraceTag(36487570U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.Share: {0} new invited external users counted.", new object[] { num });
			}
			if (this.Securable is SPListItem && sendEmail && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LogShareObjectToActivities))
			{
				ULS.SendTraceTag(24383962U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.Share: Logging SharingResults to Activities Table");
				List<string> list5 = new List<string>();
				if (sharingResults.InvitedUsers != null)
				{
					foreach (SPInvitationCreationResult spinvitationCreationResult2 in sharingResults.InvitedUsers)
					{
						if (spinvitationCreationResult2.Succeeded)
						{
							list5.Add(spinvitationCreationResult2.Email);
						}
					}
				}
				List<SPUser> list6 = new List<SPUser>();
				if (spuserCollection != null)
				{
					foreach (object obj2 in spuserCollection)
					{
						SPUser spuser2 = (SPUser)obj2;
						list6.Add(spuser2);
					}
				}
				SharingActivityType sharingActivityType = ((shareMode == ShareMode.AccessRequest) ? SharingActivityType.AccessRequest : SharingActivityType.ShareObject);
				SPActivityObject spactivityObject = SPActivityObjectFactory.CreateSPSharingActivityObject(this.Securable as SPListItem, list6, list5, sharingActivityType, null);
				SPActivityController.ProcessActivity(spactivityObject);
			}
			return sharingResults;
		}

		// Token: 0x060130C1 RID: 78017 RVA: 0x0075A618 File Offset: 0x00758818
		internal void RemoveAllGuestLinksIfExists()
		{
			SPSharingByLinkHelper.RemoveAllLinksIfExists(this.Securable, false);
		}

		// Token: 0x060130C2 RID: 78018 RVA: 0x0075A628 File Offset: 0x00758828
		internal SharingResult Unshare()
		{
			SharingResult sharingResult = new SharingResult();
			if (!SPObjectSharingInformation.CanUnshareSecurableObject(this.Securable))
			{
				sharingResult.StatusCode = SharingOperationStatusCode.AccessDenied;
				return sharingResult;
			}
			SPListItem splistItem = this.Securable as SPListItem;
			splistItem.BreakRoleInheritance(true);
			SPSharingByLinkHelper.RemoveAllLinksIfExists(this.Securable, true);
			string empty = string.Empty;
			if (this.IsSharingListItem)
			{
				SPUrlUtility.CombineUrl(splistItem.Web.Url, splistItem.Url);
			}
			else
			{
				string fullUrl = splistItem.File.FullUrl;
			}
			List<SPPrincipal> list = new List<SPPrincipal>();
			List<UserRoleAssignment> list2 = new List<UserRoleAssignment>();
			foreach (object obj in splistItem.RoleAssignments)
			{
				SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj;
				if (!this.HasManagePermissions(sproleAssignment))
				{
					SPPrincipal member = sproleAssignment.Member;
					list.Add(member);
					list2.Add(new UserRoleAssignment(member.LoginName, Role.None));
				}
			}
			if (list2.Count > 0)
			{
				SPDocumentSharingManager.UpdateDocumentSharingInfo(splistItem.Web, splistItem.ParentList, splistItem, list2, false, null, false, false, null, false, false, true);
				SPSharedWithHelper.RemovePrincipalsFromSharedWithField(base.Web, this.Securable, list);
			}
			sharingResult.StatusCode = SharingOperationStatusCode.CompletedSuccessfully;
			return sharingResult;
		}

		// Token: 0x060130C3 RID: 78019 RVA: 0x0075A76C File Offset: 0x0075896C
		private bool HasManagePermissions(SPRoleAssignment roleAssignment)
		{
			foreach (object obj in roleAssignment.RoleDefinitionBindings)
			{
				SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
				if ((sproleDefinition.BasePermissions & SPBasePermissions.ManagePermissions) != SPBasePermissions.EmptyMask)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060130C4 RID: 78020 RVA: 0x0075A7D8 File Offset: 0x007589D8
		internal SharingResult ShareNoAcl(ArrayList resolvedEntities, string emailSubject, string emailBody)
		{
			SPSharingUtility.ValidatePeoplePickerEntitiesAreResolved(resolvedEntities);
			SPSharingUtility.ValidatePeoplePickerInputEmailAddresses(resolvedEntities, true);
			List<string> list = null;
			List<string> list2 = null;
			List<string> list3 = null;
			List<SPUserInfo> list4 = null;
			SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities(resolvedEntities, out list, out list2, out list3, out list4);
			this.LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7639619U), ULSTraceLevel.Medium, "ObjectSharingContext::ShareNoAcl:", " after SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities()", list, list2, list3, list4, null);
			SPUserCollection spuserCollection = this.InitResolvedUserCollection(list, list4);
			this.LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7639620U), ULSTraceLevel.Medium, "ObjectSharingContext::ShareNoAcl:", " after InitResolvedUserCollection()", list, null, null, list4, spuserCollection);
			bool flag = (list != null && list.Count > 0) || (list2 != null && list2.Count > 0) || (list4 != null && list4.Count > 0);
			bool flag2 = list3 != null && list3.Count > 0;
			if (flag)
			{
				this.HandleNoAclEmailOnlySharing(list4, list, list2, spuserCollection, resolvedEntities, emailSubject, emailBody);
			}
			if (flag2)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser", new object[0]);
				ULS.SendTraceTag(7639621U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, @string);
				throw new InvalidOperationException(@string);
			}
			SharingResult sharingResult = new SharingResult();
			List<UserSharingResult> list5 = new List<UserSharingResult>();
			foreach (object obj in spuserCollection)
			{
				SPUser spuser = (SPUser)obj;
				list5.Add(new UserSharingResult
				{
					DisplayName = spuser.Name,
					Email = spuser.Email,
					User = spuser.LoginName,
					IsUserKnown = true
				});
			}
			sharingResult.UniquelyPermissionedUsers = list5;
			if (this.Securable is SPListItem && spuserCollection != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LogShareObjectToActivities))
			{
				ULS.SendTraceTag(24383963U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.ShareNoAcl: Logging SharingResults to Activities Table");
				List<SPUser> list6 = new List<SPUser>();
				foreach (object obj2 in spuserCollection)
				{
					SPUser spuser2 = (SPUser)obj2;
					list6.Add(spuser2);
				}
				SPActivityObject spactivityObject = SPActivityObjectFactory.CreateSPSharingActivityObject(this.Securable as SPListItem, list6, null, SharingActivityType.ShareObject, null);
				SPActivityController.ProcessActivity(spactivityObject);
			}
			return sharingResult;
		}

		// Token: 0x060130C5 RID: 78021 RVA: 0x0075AA48 File Offset: 0x00758C48
		[PoundPercentUnsafe(Message = "Use GetDisplayInfo(SPSecurableObject) instead", AlternateNotImplemented = true, ID = "79661465-ea59-4d18-b752-c4e503bc8557")]
		internal static ObjectSharingContext GetDisplayInfo(HttpContext context, string url, int groupId, bool isMobileView)
		{
			ObjectSharingContext objectSharingContext = new ObjectSharingContext(SharingInput.CreateSharingInput(context, url, groupId, false));
			objectSharingContext.ProcessOnLoad();
			objectSharingContext.Initialize();
			return objectSharingContext;
		}

		// Token: 0x060130C6 RID: 78022 RVA: 0x0075AAB0 File Offset: 0x00758CB0
		internal SharingLinkInfo ShareLink(SPShareSettings settings, ArrayList resolvedEntities, bool createLinkIfMissing, bool sendEmail, string message)
		{
			SPListItem splistItem = this.Securable as SPListItem;
			if (splistItem == null)
			{
				ULS.SendTraceTag(21096577U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink was called with a securable object that is not an SPListItem");
				throw new InvalidOperationException
				{
					Data = { 
					{
						"ShareByLinkFailureReason",
						ShareByLinkFailureReason.ListItemNotFound.ToString()
					} }
				};
			}
			ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem);
			if (ispshareableByLinkObject == null)
			{
				ULS.SendTraceTag(21096578U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink was called with an SPListItem that is not an ISPShareableByLinkObject.");
				throw new InvalidOperationException
				{
					Data = { 
					{
						"ShareByLinkFailureReason",
						ShareByLinkFailureReason.ListItemNotShareableByLink.ToString()
					} }
				};
			}
			List<string> userLoginsList = null;
			List<string> list = null;
			List<string> list2 = null;
			List<SPUserInfo> userInfoList = null;
			SPUserCollection resolvedUsers = null;
			bool flag = settings.AllowAnonymousAccess || settings.AllowExternalUserAccess;
			bool flag2 = !SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(base.Web.CurrentUser);
			if (resolvedEntities != null && resolvedEntities.Count > 0)
			{
				SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities(resolvedEntities, out userLoginsList, out list, out list2, out userInfoList);
				bool flag3 = SPSharingUtility.HasExistingGuestUsers(userInfoList);
				bool flag4 = list2 != null && list2.Count > 0;
				if (flag4)
				{
					SPUserEngagement.WriteLog("ShareLinkExternalEmailCount", new Dictionary<string, object> { { "ExternalEmailCount", list2.Count } });
				}
				if ((flag3 || flag4) && !flag)
				{
					ULS.SendTraceTag(23634275U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called method with unvalidated email addresses and link type is set to Organization.");
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser", new object[0]);
					throw new InvalidOperationException(@string)
					{
						Data = { 
						{
							"ShareByLinkFailureReason",
							ShareByLinkFailureReason.ExternalInviteeNotAllowed.ToString()
						} }
					};
				}
				bool flag5 = settings.ShareKind == SharingLinkKind.OrganizationEdit || settings.ShareKind == SharingLinkKind.AnonymousEdit || (settings.ShareKind == SharingLinkKind.Flexible && (settings.RoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems);
				ShareByLinkFailureReason shareByLinkFailureReason;
				if (!SPShareByLinkImplementation.IsShareableByLink(ispshareableByLinkObject, flag5, settings.AllowAnonymousAccess, settings.AllowExternalUserAccess, settings.RestrictShareMembership, out shareByLinkFailureReason))
				{
					ULS.SendTraceTag(24962906U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called method on object that is not shareable by link.");
					throw new InvalidOperationException
					{
						Data = { 
						{
							"ShareByLinkFailureReason",
							shareByLinkFailureReason.ToString()
						} }
					};
				}
				resolvedUsers = this.InitResolvedUserCollection(userLoginsList, userInfoList);
				if (!flag)
				{
					foreach (object obj in resolvedUsers)
					{
						SPUser spuser = (SPUser)obj;
						if (spuser.IsShareByEmailGuestUser)
						{
							ULS.SendTraceTag(23634304U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called method with external users that already exist in the site collection and link type set to Organization.");
							string string2 = SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser", new object[0]);
							throw new InvalidOperationException(string2)
							{
								Data = { 
								{
									"ShareByLinkFailureReason",
									ShareByLinkFailureReason.ExternalInviteeNotAllowed.ToString()
								} }
							};
						}
					}
				}
				if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && !SPPreventExternalUsersFromResharingUtility.CanUserShareSecurable(this.Securable))
				{
					ULS.SendTraceTag(24962907U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext::ShareLink(): External Users with no Manage Permissions are not allowed to reshare.");
					string string3 = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied", new object[0]);
					throw new InvalidOperationException(string3)
					{
						Data = { 
						{
							"ShareByLinkFailureReason",
							ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions.ToString()
						} }
					};
				}
				if (SPSharingUtility.IsExistingGuestSharingValidationFlightEnabled())
				{
					ULS.SendTraceTag(24962908U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext::ShareLink(): Resolved users have existing guest users is {0}.", new object[] { flag3 });
					if (flag3)
					{
						this.ValidateExternalSharingIsAllowed(true);
					}
				}
				if (flag4 && SPSharingUtility.IsExistingGuestSharingValidationFlightEnabled())
				{
					this.ValidateExternalSharingIsAllowed(false);
				}
				SPSharingUtility.ValidatePeoplePickerEntitiesAreResolved(resolvedEntities);
				SPSharingUtility.ValidatePeoplePickerInputEmailAddresses(resolvedEntities, sendEmail);
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle) && (settings.ShareKind == SharingLinkKind.AnonymousView || settings.ShareKind == SharingLinkKind.AnonymousEdit) && sendEmail && list2 != null && list2.Count > 0)
				{
					ULS.SendTraceTag(36487571U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.ShareLink: validating external sharing throttle limit");
					SPSharingUtility.ValidateExternalSharingThrottleSettings(list2.Count, this.SiteSubscriptionSharingSettings);
				}
				if (flag2)
				{
					SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(this.MembersCanShareMode, delegate
					{
						resolvedUsers = this.EnsureNewSiteUsersAndReInitResolvedUserCollection(this.Web, userLoginsList, userInfoList, settings.AllowExternalUserAccess);
					});
				}
				int num = ((settings.CurrentUser != null) ? settings.CurrentUser.ID : 0);
				DateTime utcNow = DateTime.UtcNow;
				settings.Invitees = new List<Invitee>();
				foreach (object obj2 in resolvedUsers)
				{
					SPUser spuser2 = (SPUser)obj2;
					if (spuser2.IsDomainGroup)
					{
						settings.Invitees.Add(new GroupInvitee
						{
							PrincipalId = spuser2.ID,
							InvitedBy = num,
							InvitedOn = new DateTime?(utcNow)
						});
					}
					else
					{
						settings.Invitees.Add(new UserInvitee
						{
							PrincipalId = spuser2.ID,
							IsShareByEmailGuest = spuser2.IsShareByEmailGuestUser,
							InvitedBy = num,
							InvitedOn = new DateTime?(utcNow)
						});
					}
				}
				foreach (string text in list2)
				{
					settings.Invitees.Add(new EmailInvitee
					{
						EmailAddress = text.Trim().ToUpperInvariant(),
						InvitedBy = num,
						InvitedOn = new DateTime?(utcNow)
					});
				}
			}
			if (settings.InviteesToRemove != null && settings.Invitees != null && settings.InviteesToRemove.Count > 0)
			{
				foreach (Invitee invitee in settings.InviteesToRemove)
				{
					if (SPKillSwitch.IsActivated(ObjectSharingContext.PreventInviteesToRemoveFromBeingPreRedeemedKillswitchId, "3/30/2018", "Sharing_PreventInviteesToRemoveFromBeingPreRedeemed"))
					{
						settings.Invitees.Remove(invitee);
					}
					else if (settings.Invitees.Contains(invitee))
					{
						ULS.SendTraceTag(36741213U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext.ShareLink: cannot both add and remove the same invitee in a single ShareLink event");
						throw new InvalidOperationException();
					}
				}
			}
			SharingLinkInfo sharingLinkInfo = null;
			string text2;
			if (SPKillSwitch.IsActivated(SPShareByLinkImplementation.MoveGettingExistingShareIntoImplementationWhenCreatingLinkKillswitchId, "3/21/2018", "Sharing_MoveGettingExistingShareIntoImplementationWhenCreatingLink"))
			{
				if (settings.ShareKind != SharingLinkKind.Flexible || (settings.ShareId != null && settings.ShareId != Guid.Empty))
				{
					sharingLinkInfo = ispshareableByLinkObject.GetSharingLink(settings.ShareKind, settings.ShareId, null);
				}
				text2 = ((sharingLinkInfo != null) ? sharingLinkInfo.Url : string.Empty);
				if (createLinkIfMissing && (string.IsNullOrWhiteSpace(text2) || sharingLinkInfo == null || !sharingLinkInfo.IsActive || sharingLinkInfo.ExpirationDateTime != settings.ExpirationDateTime || settings.UpdatePassword || settings.ShareKind == SharingLinkKind.Flexible))
				{
					if (sharingLinkInfo != null && sharingLinkInfo.ShareId != Guid.Empty)
					{
						settings.ShareId = new Guid?(sharingLinkInfo.ShareId);
					}
					this.EnsureLink(settings, out sharingLinkInfo);
					text2 = ((sharingLinkInfo != null) ? sharingLinkInfo.Url : null);
				}
			}
			else
			{
				if (!createLinkIfMissing)
				{
					sharingLinkInfo = ispshareableByLinkObject.GetSharingLink(settings.ShareKind, settings.ShareId, null);
				}
				else
				{
					this.EnsureLink(settings, out sharingLinkInfo);
				}
				text2 = ((sharingLinkInfo != null) ? sharingLinkInfo.Url : null);
			}
			SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-BeginResolveEntities2");
			if (string.IsNullOrWhiteSpace(text2))
			{
				ULS.SendTraceTag(21096579U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: The specified sharing link kind doesn't exist or couldn't be created. SharingLinkKind = [{0}]. createLinkIfMissing = [{1}].", new object[] { settings.ShareKind, createLinkIfMissing });
				throw new InvalidOperationException();
			}
			if (resolvedEntities != null && resolvedEntities.Count == 1 && (list == null || list.Count == 0) && !string.IsNullOrWhiteSpace(text2) && sharingLinkInfo != null && sharingLinkInfo.LinkKind == SharingLinkKind.Flexible && sharingLinkInfo.RestrictedShareMembership)
			{
				string text3 = string.Empty;
				PickerEntity pickerEntity = (PickerEntity)resolvedEntities[0];
				if (list2 != null && list2.Count == 1)
				{
					text3 = list2[0];
				}
				else if (pickerEntity.EntityData != null && !string.IsNullOrEmpty((string)pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email]) && (SPKillSwitch.IsActivated(ObjectSharingContext.PreventAppendingEmailToPSLForGroupKillSwitchId, "2/16/2018", "Sharing_PreventAppendingEmailToPSLForGroup") || pickerEntity.EntityType != "SecGroup"))
				{
					text3 = (string)pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email];
				}
				if (!string.IsNullOrEmpty(text3))
				{
					Uri uri = new Uri(text2);
					Uri uriWithAppendedEmail = ObjectSharingContext.GetUriWithAppendedEmail(uri, text3);
					text2 = uriWithAppendedEmail.AbsoluteUri;
					sharingLinkInfo.Url = text2;
				}
			}
			SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-AfterResolveEntities2");
			if (resolvedEntities != null && resolvedEntities.Count > 0)
			{
				string text4 = string.Empty;
				if (!SPKillSwitch.IsActivated(ObjectSharingContext.ClickThroughIDShorteningKillSwitchId, "12-8-2017", "ClickThroughID shortening") && sendEmail)
				{
					text4 = SPShareByLinkHelper.GenerateClickThroughId();
				}
				resolvedUsers = this.PreRedeemUsersOnShare(sharingLinkInfo, userLoginsList, userInfoList, resolvedUsers, settings.AllowExternalUserAccess, flag2);
				SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-AfterPreRedeemUsers");
				this.AddUsersToSharedWithData(splistItem, resolvedUsers, settings.AllowExternalUserAccess);
				SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-AfterSWD2");
				if (sendEmail)
				{
					if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail) && sharingLinkInfo != null)
					{
						if (!SPKillSwitch.IsActivated(ObjectSharingContext.ClickThroughIDShorteningKillSwitchId, "12-8-2017", "ClickThroughID shortening"))
						{
							this.SPSharingHelper.SendResourceLink(resolvedEntities, resolvedUsers, list2, message, sharingLinkInfo, text4);
						}
						else
						{
							this.SPSharingHelper.SendResourceLink(resolvedEntities, resolvedUsers, list2, message, sharingLinkInfo, null);
						}
					}
					else
					{
						this.SPSharingHelper.SendResourceLink(resolvedEntities, resolvedUsers, list2, message, text2);
					}
					SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-AfterSendEmail2");
				}
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle) && (settings.ShareKind == SharingLinkKind.AnonymousView || settings.ShareKind == SharingLinkKind.AnonymousEdit) && sendEmail && list2 != null && list2.Count > 0)
				{
					SPAggregateResourceTally.ChargeCurrent(SPResourceKind.ExternalSharingInvitationEmails, list2.Count);
					ULS.SendTraceTag(36487572U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.ShareLink: {0} new external users counted for anonymous link.", new object[] { list2.Count });
				}
			}
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LogShareLinkToActivities))
			{
				List<SPUser> list3 = new List<SPUser>();
				if (resolvedUsers != null)
				{
					foreach (object obj3 in resolvedUsers)
					{
						SPUser spuser3 = (SPUser)obj3;
						list3.Add(spuser3);
					}
				}
				ULS.SendTraceTag(24383964U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.ShareLink: Logging ShareLink to Activities Table. InternalUsersCount: {0}; ExternalUsersCount: {1}", new object[]
				{
					list3.Count,
					(list2 == null) ? 0 : list2.Count
				});
				SPActivityObject spactivityObject = SPActivityObjectFactory.CreateSPSharingActivityObject(splistItem, list3, list2, SharingActivityType.ShareLink, new Guid?(sharingLinkInfo.ShareId));
				SPActivityController.ProcessActivity(spactivityObject);
				SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-AfterRecordSharingActivity2");
			}
			return sharingLinkInfo;
		}

		// Token: 0x060130C7 RID: 78023 RVA: 0x0075B7D0 File Offset: 0x007599D0
		private void ValidateExternalSharingIsAllowed(bool existingGuestUser)
		{
			if (existingGuestUser)
			{
				if (!this.ShareByEmailToExistingGuestEnabled)
				{
					ULS.SendTraceTag(22358236U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ObjectSharingContext.ValidateExternalSharingIsAllowed: ShareByEmailToExistingGuestEnabled is false.");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser", new object[0]), -2130575132);
				}
			}
			else if (!this.ShareByEmailEnabled)
			{
				ULS.SendTraceTag(22358237U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ObjectSharingContext.ValidateExternalSharingIsAllowed: ShareByEmailEnabled is false.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser", new object[0]), -2130575132);
			}
		}

		// Token: 0x060130C8 RID: 78024 RVA: 0x0075B85C File Offset: 0x00759A5C
		private static bool IsStandardRole(string roleValue)
		{
			int num;
			return ObjectSharingContext.TryGetRoleId(roleValue, out num) && (num == 1073741829 || num == 1073741827 || num == 1073741826);
		}

		// Token: 0x060130C9 RID: 78025 RVA: 0x0075B890 File Offset: 0x00759A90
		private static bool TryGetRoleId(string roleValue, out int roleId)
		{
			roleId = 0;
			if (string.IsNullOrWhiteSpace(roleValue) || !roleValue.StartsWith("role:", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			string text = roleValue.Substring("role:".Length);
			return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out roleId);
		}

		// Token: 0x060130CA RID: 78026 RVA: 0x0075B8D8 File Offset: 0x00759AD8
		private static bool IsRole(string roleValue, int roleIdToCompare)
		{
			int num;
			return ObjectSharingContext.TryGetRoleId(roleValue, out num) && num == roleIdToCompare;
		}

		// Token: 0x060130CB RID: 78027 RVA: 0x0075B8F8 File Offset: 0x00759AF8
		private bool IsRoleTypeLookup(string roleValue, out string roleName)
		{
			bool flag = false;
			roleName = null;
			if (!string.IsNullOrWhiteSpace(roleValue) && roleValue.StartsWith("roletype:", StringComparison.OrdinalIgnoreCase))
			{
				roleName = roleValue.Substring("roletype:".Length);
				flag = true;
			}
			return flag;
		}

		// Token: 0x060130CC RID: 78028 RVA: 0x0075B938 File Offset: 0x00759B38
		private SPRoleDefinition GetRoleDefFromType(string roleType)
		{
			SPRoleDefinition sproleDefinition = null;
			if (!string.IsNullOrWhiteSpace(roleType))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
				{
					if (roleType.Equals(SPRoleType.Reviewer.ToString(), StringComparison.InvariantCultureIgnoreCase))
					{
						SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(this.TargetWeb);
						sproleDefinition = standardRoleDefinitions.EnsureReviewer();
					}
				}
			}
			return sproleDefinition;
		}

		// Token: 0x060130CD RID: 78029 RVA: 0x0075B9A4 File Offset: 0x00759BA4
		private void ThrowInvalidPermissionLevelException()
		{
			ULS.SendTraceTag(36508175U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ObjectSharingContext::Share(): Invalid role value. RoleValue = {0}", new object[] { this.SelectedItemValue });
			throw new InvalidOperationException(SPResource.GetString("ShareInvalidPermissionLevel", new object[0]))
			{
				Data = { 
				{
					ObjectSharingContext.ShareFailureKey,
					ObjectSharingContext.ShareFailure.InvalidPermissionLevel
				} }
			};
		}

		// Token: 0x060130CE RID: 78030 RVA: 0x0075BA05 File Offset: 0x00759C05
		private static bool IsValidateRoleValueKSActive()
		{
			return SPKillSwitch.IsActivated(ObjectSharingContext.ValidateRoleValueKSId, "03/12/2018", "ValidateRoleValue");
		}

		// Token: 0x0400C73E RID: 51006
		private const int OwnerRoleId = 1073741829;

		// Token: 0x0400C73F RID: 51007
		private const int ContributorRoleId = 1073741827;

		// Token: 0x0400C740 RID: 51008
		private const int ReaderRoleId = 1073741826;

		// Token: 0x0400C741 RID: 51009
		private const int MAX_EMAIL_SUBJECT_TEXT = 255;

		// Token: 0x0400C742 RID: 51010
		private const int MAX_CUSTOM_EMAIL_TEXT = 512;

		// Token: 0x0400C743 RID: 51011
		private const string INHERITINGSITELINK_FORMAT = "<a href=\"{0}\" target=\"_blank\" title=\"{1}\" id=\"inheritingSiteLink\">{1}</a>";

		// Token: 0x0400C744 RID: 51012
		private const string DDLGROUPGROUPPREFIX = "group:";

		// Token: 0x0400C745 RID: 51013
		private const string DDLGROUPROLEPREFIX = "role:";

		// Token: 0x0400C746 RID: 51014
		private const string DDLGROUPROLETYPEPREFIX = "roletype:";

		// Token: 0x0400C747 RID: 51015
		private const int MAX_SHARED_USER_DISPLAY = 3;

		// Token: 0x0400C748 RID: 51016
		private const int MAX_SHARED_USER_COUNT = 10;

		// Token: 0x0400C749 RID: 51017
		internal static string ShareFailureKey = "ShareFailure";

		// Token: 0x0400C74A RID: 51018
		internal static string ExpectedShareFailureKey = "ExpectedShareFailure";

		// Token: 0x0400C74B RID: 51019
		private static readonly Guid ThrowViewerSharesARDisabledKSId = new Guid("849785F5-1685-462C-91F4-F4D741609A7D");

		// Token: 0x0400C74C RID: 51020
		private static readonly Guid PeopleSharingLinkOwnerNotificationKillswitchId = new Guid("9B5FD28A-088F-407C-9051-B88FA33967A0");

		// Token: 0x0400C74D RID: 51021
		private static readonly Guid ShareObjectOnlyAllowsPSLInvitationsWhenPSLSharingLinksEnabledKillSwitchId = new Guid("46993C9C-6384-4A55-B663-272035FF333B");

		// Token: 0x0400C74E RID: 51022
		private static readonly Guid ShareObjectOnlyUsesFlexibleLinksForPSLKillSwitchId = new Guid("0D97DDC2-5ED5-4517-854F-7FB382D8A17B");

		// Token: 0x0400C74F RID: 51023
		private static readonly Guid ClickThroughIDShorteningKillSwitchId = new Guid("43B73E7A-6Ed4-4BE6-B1CF-010AE4B89742");

		// Token: 0x0400C750 RID: 51024
		private static readonly Guid PreventAppendingEmailToPSLForGroupKillSwitchId = new Guid("06FED82E-6233-4508-B64A-F2FAB94999FF");

		// Token: 0x0400C751 RID: 51025
		private static readonly Guid AdditionalLoggingKillSwitchId = new Guid("8C6F0783-ADC4-4896-BF33-7A6FBB2B446E");

		// Token: 0x0400C752 RID: 51026
		private static readonly Guid GetInvitationInfoReturnSharingLinkInfoKillSwitchId = new Guid("4A648C30-971B-4B43-B159-4CCAE55FD09D");

		// Token: 0x0400C753 RID: 51027
		private static readonly Guid PermissionsCheckShareNoAclKSId = new Guid("A2E8BE8E-4419-4C36-A6C7-5D9AE7172A27");

		// Token: 0x0400C754 RID: 51028
		private static readonly Guid ValidateRoleValueKSId = new Guid("51284E94-65C9-4570-B08D-205BF9119133");

		// Token: 0x0400C755 RID: 51029
		private static readonly Guid PreventInviteesToRemoveFromBeingPreRedeemedKillswitchId = new Guid("0E880E6D-0F58-4086-A788-6079554A1602");

		// Token: 0x0400C756 RID: 51030
		private bool m_useStandardRoles;

		// Token: 0x0400C757 RID: 51031
		private bool m_useStandardRolesSet;

		// Token: 0x0400C758 RID: 51032
		private string m_TargetObjectTitle;

		// Token: 0x0400C759 RID: 51033
		private int m_firstAssociatedGroupId;

		// Token: 0x0400C75A RID: 51034
		private SPGroupCollection m_referencedGroups;

		// Token: 0x0400C75B RID: 51035
		private int m_defaultRoleDefinitionId;

		// Token: 0x0400C75C RID: 51036
		private IEnumerable<SPRoleDefinition> m_referencedRoleDefinitions;

		// Token: 0x0400C75D RID: 51037
		private bool m_shareByLinkEnabled;

		// Token: 0x0400C75E RID: 51038
		private bool m_shareByEmailEnabled;

		// Token: 0x0400C75F RID: 51039
		private bool m_shareByLinkUIEnabled;

		// Token: 0x0400C760 RID: 51040
		private SPSiteSubscriptionSharingSettings m_siteSubscriptionSharingSettings;

		// Token: 0x0400C761 RID: 51041
		private SPSharingHelper m_sharingHelper;

		// Token: 0x0400C762 RID: 51042
		private bool? intendedForSharing;

		// Token: 0x0400C763 RID: 51043
		private bool? m_shareByEmailToExistingGuestEnabled;

		// Token: 0x0400C764 RID: 51044
		private string m_listitemValue;

		// Token: 0x0400C765 RID: 51045
		private SharingLinkKind? defaultShareLinkType;

		// Token: 0x0400C766 RID: 51046
		private Role? defaultShareLinkPermission;

		// Token: 0x0400C767 RID: 51047
		private bool? m_userAllowedByWhoCanShareSetting;

		// Token: 0x0400C768 RID: 51048
		private bool? m_isExternalSharingAllowedByDLP;

		// Token: 0x02001E24 RID: 7716
		private enum TabToShow
		{
			// Token: 0x0400C76F RID: 51055
			SharingDialog,
			// Token: 0x0400C770 RID: 51056
			GetLinks,
			// Token: 0x0400C771 RID: 51057
			SharedWith
		}

		// Token: 0x02001E25 RID: 7717
		private enum SqmShareFileType
		{
			// Token: 0x0400C773 RID: 51059
			XLSX,
			// Token: 0x0400C774 RID: 51060
			DOCX,
			// Token: 0x0400C775 RID: 51061
			PPTX,
			// Token: 0x0400C776 RID: 51062
			XLS,
			// Token: 0x0400C777 RID: 51063
			DOC,
			// Token: 0x0400C778 RID: 51064
			PPT,
			// Token: 0x0400C779 RID: 51065
			JPG,
			// Token: 0x0400C77A RID: 51066
			PNG,
			// Token: 0x0400C77B RID: 51067
			PDF,
			// Token: 0x0400C77C RID: 51068
			GIF,
			// Token: 0x0400C77D RID: 51069
			Folder,
			// Token: 0x0400C77E RID: 51070
			Docset,
			// Token: 0x0400C77F RID: 51071
			Other
		}

		// Token: 0x02001E26 RID: 7718
		internal enum SqmSharePermissionLevel
		{
			// Token: 0x0400C781 RID: 51073
			ViewOnly,
			// Token: 0x0400C782 RID: 51074
			ViewAndEdit,
			// Token: 0x0400C783 RID: 51075
			FullControl,
			// Token: 0x0400C784 RID: 51076
			Other,
			// Token: 0x0400C785 RID: 51077
			ViewAndReview
		}

		// Token: 0x02001E27 RID: 7719
		internal enum ShareFailure
		{
			// Token: 0x0400C787 RID: 51079
			InvitationNotSent,
			// Token: 0x0400C788 RID: 51080
			ClaimNotAllowed,
			// Token: 0x0400C789 RID: 51081
			SharingAnonymousLink,
			// Token: 0x0400C78A RID: 51082
			SharingToBlockedDomain,
			// Token: 0x0400C78B RID: 51083
			SharingToInvalidEmail,
			// Token: 0x0400C78C RID: 51084
			SharingToUnresolvedEntity,
			// Token: 0x0400C78D RID: 51085
			SharingToBlockedUserOnODB,
			// Token: 0x0400C78E RID: 51086
			InvalidPermissionLevel
		}

		// Token: 0x02001E28 RID: 7720
		// (Invoke) Token: 0x060130D7 RID: 78039
		private delegate void AddRequestOrInviteCallback(SPAccessRequestList targetAccessRequestList, SPUser reqBy, SPList list, SPListItem item);
	}
}
