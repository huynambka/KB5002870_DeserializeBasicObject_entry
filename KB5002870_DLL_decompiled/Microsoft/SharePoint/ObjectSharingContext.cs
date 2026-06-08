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
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Sharing.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal class ObjectSharingContext : SharingBase
{
	private enum TabToShow
	{
		SharingDialog,
		GetLinks,
		SharedWith
	}

	private enum SqmShareFileType
	{
		XLSX,
		DOCX,
		PPTX,
		XLS,
		DOC,
		PPT,
		JPG,
		PNG,
		PDF,
		GIF,
		Folder,
		Docset,
		Other
	}

	internal enum SqmSharePermissionLevel
	{
		ViewOnly,
		ViewAndEdit,
		FullControl,
		Other,
		ViewAndReview
	}

	internal enum ShareFailure
	{
		InvitationNotSent,
		ClaimNotAllowed,
		SharingAnonymousLink,
		SharingToBlockedDomain,
		SharingToInvalidEmail,
		SharingToUnresolvedEntity,
		SharingToBlockedUserOnODB,
		InvalidPermissionLevel
	}

	private delegate void AddRequestOrInviteCallback(SPAccessRequestList targetAccessRequestList, SPUser reqBy, SPList list, SPListItem item);

	private const int OwnerRoleId = 1073741829;

	private const int ContributorRoleId = 1073741827;

	private const int ReaderRoleId = 1073741826;

	private const int MAX_EMAIL_SUBJECT_TEXT = 255;

	private const int MAX_CUSTOM_EMAIL_TEXT = 512;

	private const string INHERITINGSITELINK_FORMAT = "<a href=\"{0}\" target=\"_blank\" title=\"{1}\" id=\"inheritingSiteLink\">{1}</a>";

	private const string DDLGROUPGROUPPREFIX = "group:";

	private const string DDLGROUPROLEPREFIX = "role:";

	private const string DDLGROUPROLETYPEPREFIX = "roletype:";

	private const int MAX_SHARED_USER_DISPLAY = 3;

	private const int MAX_SHARED_USER_COUNT = 10;

	internal static string ShareFailureKey = "ShareFailure";

	internal static string ExpectedShareFailureKey = "ExpectedShareFailure";

	private static readonly Guid ThrowViewerSharesARDisabledKSId = new Guid("849785F5-1685-462C-91F4-F4D741609A7D");

	private static readonly Guid PeopleSharingLinkOwnerNotificationKillswitchId = new Guid("9B5FD28A-088F-407C-9051-B88FA33967A0");

	private static readonly Guid ShareObjectOnlyAllowsPSLInvitationsWhenPSLSharingLinksEnabledKillSwitchId = new Guid("46993C9C-6384-4A55-B663-272035FF333B");

	private static readonly Guid ShareObjectOnlyUsesFlexibleLinksForPSLKillSwitchId = new Guid("0D97DDC2-5ED5-4517-854F-7FB382D8A17B");

	private static readonly Guid ClickThroughIDShorteningKillSwitchId = new Guid("43B73E7A-6Ed4-4BE6-B1CF-010AE4B89742");

	private static readonly Guid PreventAppendingEmailToPSLForGroupKillSwitchId = new Guid("06FED82E-6233-4508-B64A-F2FAB94999FF");

	private static readonly Guid AdditionalLoggingKillSwitchId = new Guid("8C6F0783-ADC4-4896-BF33-7A6FBB2B446E");

	private static readonly Guid GetInvitationInfoReturnSharingLinkInfoKillSwitchId = new Guid("4A648C30-971B-4B43-B159-4CCAE55FD09D");

	private static readonly Guid PermissionsCheckShareNoAclKSId = new Guid("A2E8BE8E-4419-4C36-A6C7-5D9AE7172A27");

	private static readonly Guid ValidateRoleValueKSId = new Guid("51284E94-65C9-4570-B08D-205BF9119133");

	private static readonly Guid PreventInviteesToRemoveFromBeingPreRedeemedKillswitchId = new Guid("0E880E6D-0F58-4086-A788-6079554A1602");

	private bool m_useStandardRoles;

	private bool m_useStandardRolesSet;

	private string m_TargetObjectTitle;

	private int m_firstAssociatedGroupId = -1;

	private SPGroupCollection m_referencedGroups;

	private int m_defaultRoleDefinitionId = -1;

	private IEnumerable<SPRoleDefinition> m_referencedRoleDefinitions;

	private bool m_shareByLinkEnabled;

	private bool m_shareByEmailEnabled;

	private bool m_shareByLinkUIEnabled;

	private SPSiteSubscriptionSharingSettings m_siteSubscriptionSharingSettings;

	private SPSharingHelper m_sharingHelper;

	private bool? intendedForSharing;

	private bool? m_shareByEmailToExistingGuestEnabled;

	private string m_listitemValue;

	private SharingLinkKind? defaultShareLinkType;

	private Role? defaultShareLinkPermission;

	private bool? m_userAllowedByWhoCanShareSetting;

	private bool? m_isExternalSharingAllowedByDLP;

	internal SPSiteSubscriptionSharingSettings SiteSubscriptionSharingSettings
	{
		get
		{
			if (m_siteSubscriptionSharingSettings == null && base.Web.Site.SiteSubscription != null)
			{
				m_siteSubscriptionSharingSettings = base.Web.Site.SiteSubscription.SharingSettings;
			}
			return m_siteSubscriptionSharingSettings;
		}
	}

	private bool FullySupportsAclPropagation
	{
		get
		{
			if (base.SupportAclPropagation)
			{
				return !AccessRequestMode;
			}
			return false;
		}
	}

	private bool RetrieveSharingInformation { get; set; }

	internal override SPSecurableObject Securable => base.Securable;

	protected internal override SPBasePermissions RightsRequired => LayoutsPageBase.DefaultLayoutsRights;

	internal ObjectSharingSettings Settings => base.SharingSettings;

	internal bool TabbedDialogEnabled => SPUtility.IsCompatibilityLevel15Up;

	internal bool SharedWithEnabled => Settings.SharePointSettings.SharedWithEnabled;

	internal string PageToRedirectOnCancel
	{
		get
		{
			string urlToDecode = (AccessRequestMode ? GetMyPermissionsPageUrl() : GetUsersPage("user.aspx"));
			return SPHttpUtility.UrlPathDecode(urlToDecode, allowHashParameter: true);
		}
	}

	private SPAuditItemType AuditEventType
	{
		get
		{
			return SPSharingHelper.AuditEventType;
		}
		set
		{
			SPSharingHelper.AuditEventType = value;
		}
	}

	private int GroupId => base.SharingInputs.GroupId;

	internal bool HasStandardRoles
	{
		get
		{
			bool result = false;
			if (IntendedForSharing && !AccessRequestMode && (base.UIMode == AclUIMode.DOCUMENT || base.UIMode == AclUIMode.DOCLIBFOLDER || (base.UIMode == AclUIMode.DOCLIB && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot)) || IsSharingListItem) && SPUtility.IsCompatibilityLevel15Up)
			{
				result = StandardRoles.HasStandardRoles;
			}
			else if (!SPKillSwitch.IsActivated(AdditionalLoggingKillSwitchId, "2/23/2018", "Add additional logging killswitch"))
			{
				ULS.SendTraceTag(36300802u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "HasStandardRoles: IntendedForSharing: {0}, AccessRequestMode: {1}, UIMode: {2}, IsSharingListItem: {3}", IntendedForSharing, AccessRequestMode, base.UIMode, IsSharingListItem);
			}
			return result;
		}
	}

	internal bool IsSimpleSiteSharing
	{
		get
		{
			if (SPUtility.IsSimplifiedSiteSharingEnabled() && IntendedForSharing && base.UIMode == AclUIMode.WEB && TargetSecurable.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions) && ReferencedGroups.Count != 0 && SPUtility.IsCompatibilityLevel15Up)
			{
				return SPSharingHelper.HasDefaultGroups;
			}
			return false;
		}
	}

	internal bool GroupsAvailable { get; set; }

	internal bool AddToGroup
	{
		get
		{
			if (GroupsAvailable)
			{
				return base.UIMode == AclUIMode.WEB;
			}
			return false;
		}
	}

	private SPSharingHelper SPSharingHelper
	{
		get
		{
			if (m_sharingHelper == null)
			{
				m_sharingHelper = new SPSharingHelper(base.UIMode, Securable, base.Web, additivePermission: true, GroupId);
			}
			return m_sharingHelper;
		}
	}

	private bool MembersCanShareMode => SPSharingHelper.MembersCanShareMode;

	internal bool AccessRequestMode
	{
		get
		{
			SPListItem sPListItem = Securable as SPListItem;
			SPList sPList = Securable as SPList;
			if (SPUtility.IsCompatibilityLevel15Up && !MembersCanShareMode && TargetWeb.Site.WebApplication.RequestAccessEnabled && TargetWeb.RequestAccessEnabled && !AddToGroupMode && !CanGrantPermission)
			{
				if (base.UIMode != AclUIMode.WEB && ((base.UIMode != AclUIMode.LISTITEM && base.UIMode != AclUIMode.DOCUMENT && base.UIMode != AclUIMode.FOLDER && base.UIMode != AclUIMode.DOCLIBFOLDER) || sPListItem == null || !sPListItem.ParentList.RequestAccessEnabled))
				{
					if ((base.UIMode == AclUIMode.LIST || base.UIMode == AclUIMode.DOCLIB) && sPList != null)
					{
						return sPList.RequestAccessEnabled;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	private bool AddToGroupMode => base.SharingInputs.AddToGroupMode;

	private bool ShouldHideGroups
	{
		get
		{
			if (!MembersCanShareMode && !AccessRequestMode)
			{
				if (CanAssignUniquePermissions)
				{
					return base.UIMode != AclUIMode.WEB;
				}
				return false;
			}
			return true;
		}
	}

	private bool CanAssignUniquePermissions => SPSharingHelper.CanAssignUniquePermissions;

	private bool UseStandardRoles
	{
		get
		{
			if (!m_useStandardRolesSet)
			{
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					SPList list = null;
					SPListItem item = null;
					InitListAndItemInListOrDocLib(out list, out item);
					m_useStandardRoles = list != null && IntendedForSharing && (HasStandardRoles || (SPDocumentSharingManager.IsDocumentSharingEnabled(list) && StandardRoles.Editor != null && StandardRoles.Reader != null));
				}
				m_useStandardRolesSet = true;
			}
			return m_useStandardRoles;
		}
	}

	internal bool IntendedForSharing
	{
		get
		{
			if (!intendedForSharing.HasValue)
			{
				if (base.SharingInputs.UseSimplifiedRoles)
				{
					if (AddToGroupMode)
					{
						ULS.SendTraceTag(7115201u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Should not send GroupId and forSharing in the same request.  ForSharing will be ignored.");
						intendedForSharing = false;
					}
					else
					{
						intendedForSharing = true;
					}
				}
				else
				{
					intendedForSharing = false;
				}
			}
			return intendedForSharing.Value;
		}
	}

	private SPStandardRoleInformation StandardRoles => SPSharingHelper.StandardRoles;

	private bool ShareByEmailEnabled => m_shareByEmailEnabled;

	private bool ShareByEmailToExistingGuestEnabled
	{
		get
		{
			if (!m_shareByEmailToExistingGuestEnabled.HasValue)
			{
				m_shareByEmailToExistingGuestEnabled = SPSharingSettingsManager.IsShareByEmailToExistingGuestAllowed(Securable);
			}
			return m_shareByEmailToExistingGuestEnabled.Value;
		}
	}

	private bool ShareByLinkEnabled => m_shareByLinkEnabled;

	internal bool ShareByLinkUIEnabled => m_shareByLinkUIEnabled;

	private SPSecurableObject TargetSecurable => SPSharingHelper.TargetSecurable;

	internal string TargetObjectTitle
	{
		get
		{
			if (m_TargetObjectTitle == null)
			{
				if (AddToGroupMode)
				{
					m_TargetObjectTitle = base.Web.Title;
				}
				else
				{
					m_TargetObjectTitle = m_cba.StrName;
				}
			}
			return m_TargetObjectTitle;
		}
	}

	private SPWeb TargetWeb => SPSharingHelper.TargetWeb;

	private SPSecurableObject FirstUniqueSecurableIfDistinctFromSecurable => SPSharingHelper.FirstUniqueSecurableIfDistinctFromSecurable;

	private SPGroupCollection ReferencedGroups
	{
		get
		{
			if (m_referencedGroups == null)
			{
				if (ShouldHideGroups)
				{
					m_referencedGroups = TargetWeb.SiteGroups.GetCollection(new int[0]);
				}
				else
				{
					List<int> associatedGroups = AccessRequestsHelper.GetAssociatedGroups(TargetWeb);
					if (GroupId != 0)
					{
						List<int> list = associatedGroups;
						list.Add(GroupId);
						m_referencedGroups = TargetWeb.SiteGroups.GetCollection(list.ToArray());
					}
					else
					{
						m_referencedGroups = TargetWeb.RoleAssignments.Groups;
					}
					Dictionary<int, bool> referencedGroupsDictionary = SPMembersCanShareUtility.GetReferencedGroupsDictionary(ReferencedGroups);
					bool flag = false;
					if (SPUtility.IsCompatibilityLevel15Up)
					{
						flag = TryGetFirstAssociatedGroupId(referencedGroupsDictionary, out m_firstAssociatedGroupId);
					}
					if (!flag)
					{
						foreach (int item in associatedGroups)
						{
							if (referencedGroupsDictionary.ContainsKey(item))
							{
								m_firstAssociatedGroupId = item;
								break;
							}
						}
					}
				}
			}
			return m_referencedGroups;
		}
	}

	private IEnumerable<SPRoleDefinition> ReferencedRoleDefinitions
	{
		get
		{
			EnsureReferencedRoleDefinitions();
			return m_referencedRoleDefinitions;
		}
	}

	private int DefaultRoleDefinitionId
	{
		get
		{
			EnsureReferencedRoleDefinitions();
			return m_defaultRoleDefinitionId;
		}
	}

	private bool IsSharingListItem => IsSharingListItemHelper(base.UIMode);

	internal bool IsPersonalSiteDocLib
	{
		get
		{
			if (base.UIMode == AclUIMode.DOCLIB && base.Web != null)
			{
				return base.Web.WebTemplateId == 21;
			}
			return false;
		}
	}

	internal bool IsPersonalSiteWeb
	{
		get
		{
			if (base.UIMode == AclUIMode.WEB && base.Web != null)
			{
				return base.Web.WebTemplateId == 21;
			}
			return false;
		}
	}

	private string SelectedItemValue
	{
		get
		{
			return m_listitemValue;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_listitemValue = Settings.SharePointSettings.SelectedGroup;
			}
			else
			{
				m_listitemValue = value;
			}
		}
	}

	internal bool CanGrantPermission => SPSharingHelper.CanGrantPermission;

	protected internal bool CanSendLink
	{
		get
		{
			bool result = false;
			try
			{
				result = ShareByLinkUIEnabled && ShareByLinkEnabled && m_cba.CanManageSharingLink && Securable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && !m_cba.IrmEnabled;
			}
			catch (ArgumentException)
			{
			}
			return result;
		}
	}

	protected internal SharingLinkKind DefaultShareLinkType
	{
		get
		{
			if (!defaultShareLinkType.HasValue)
			{
				defaultShareLinkType = SharingLinkKind.Uninitialized;
				defaultShareLinkType = SPSharingSettingsManager.GetDefaultLinkKind(base.Web, Securable);
			}
			return defaultShareLinkType.Value;
		}
	}

	protected internal Role DefaultShareLinkPermission
	{
		get
		{
			if (!defaultShareLinkPermission.HasValue)
			{
				defaultShareLinkPermission = SPSharingSettingsManager.GetDefaultLinkPermission(base.Web);
			}
			return defaultShareLinkPermission.Value;
		}
	}

	protected bool UserAllowedByWhoCanShareSetting
	{
		get
		{
			if (!m_userAllowedByWhoCanShareSetting.HasValue)
			{
				m_userAllowedByWhoCanShareSetting = SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting();
			}
			return m_userAllowedByWhoCanShareSetting.Value;
		}
	}

	protected internal bool CanCreateOrDestroyLink
	{
		get
		{
			if (ShareByLinkEnabled && (Securable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) || MembersCanShareMode))
			{
				return !m_cba.IrmEnabled;
			}
			return false;
		}
	}

	protected internal bool CanPickerAcceptAnyEmail
	{
		get
		{
			if (Securable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) || MembersCanShareMode)
			{
				if (!ShareByEmailEnabled)
				{
					if (ShareByLinkUIEnabled)
					{
						return ShareByLinkEnabled;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	protected bool IsExternalSharingAllowedByDLP
	{
		get
		{
			if (!m_isExternalSharingAllowedByDLP.HasValue)
			{
				SPListItem listItem = Securable as SPListItem;
				m_isExternalSharingAllowedByDLP = SPSharingSettingsManager.IsExternalSharingAllowedByDLP(listItem);
			}
			return m_isExternalSharingAllowedByDLP.Value;
		}
	}

	internal ObjectSharingContext(SharingInput sharingInput)
		: this(sharingInput, retrieveSharingInformation: true)
	{
	}

	internal ObjectSharingContext(SharingInput sharingInput, bool retrieveSharingInformation)
		: base(sharingInput)
	{
		RetrieveSharingInformation = retrieveSharingInformation;
	}

	internal ObjectSharingContext(SPSecurableObject securableObject, bool retrieveSharingInformation, bool useSimplifiedRoles = true)
		: base(securableObject, useSimplifiedRoles)
	{
		RetrieveSharingInformation = retrieveSharingInformation;
		SetupExternalSharingMembers();
		InitPage();
		Initialize();
	}

	internal bool AclPageAccessRequestMode()
	{
		return Settings.AccessRequestMode;
	}

	internal string AclPageAddToGroupModeName()
	{
		return Settings.SharePointSettings.AddToGroupModeName;
	}

	internal string AclPageInheritingWebLink()
	{
		return Settings.InheritingWebLink;
	}

	internal bool AclPagePermissionsOnlyMode()
	{
		return Settings.PermissionsOnlyMode;
	}

	internal string GetPageTitle()
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			if (Settings.SharePointSettings.ShouldShowLockdownSharingPage)
			{
				return SPHttpUtility.HtmlEncode(GetResourceString("aclinv_LockdownMode_PageTitle"));
			}
			string strName = m_cba.StrName;
			if (FullySupportsAclPropagation)
			{
				return SPHttpUtility.HtmlEncode(GetResourceString("aclinv_PageTitleFormat_withAclPropagation", strName));
			}
			return SPHttpUtility.HtmlEncode(GetResourceString("aclinv_PageTitleFormat", strName));
		}
		return SPHttpUtility.HtmlEncode(GetResourceString("aclinv_pagetitle"));
	}

	internal string AclPageWebLink()
	{
		return SPHttpUtility.NoEncode(m_cba.StrWebUrl);
	}

	internal string AclPageItemName()
	{
		return SPHttpUtility.NoEncode(m_cba.StrName);
	}

	internal string AclPageItemID()
	{
		if (base.UIMode == AclUIMode.DOCUMENT || base.UIMode == AclUIMode.DOCLIBFOLDER || base.UIMode == AclUIMode.LISTITEM || base.UIMode == AclUIMode.FOLDER)
		{
			return SPHttpUtility.UrlPathEncode(((ItemAcl)m_cba).StrItemID, allowHashParameter: false);
		}
		return string.Empty;
	}

	internal string AclPageListID()
	{
		string result = "";
		if (m_list != null)
		{
			if (m_cba is ListAcl listAcl)
			{
				result = SPHttpUtility.UrlPathEncode(listAcl.StrListID, allowHashParameter: false);
			}
			else if (m_cba is ItemAcl itemAcl)
			{
				result = SPHttpUtility.UrlPathEncode(itemAcl.StrListID, allowHashParameter: false);
			}
		}
		return result;
	}

	internal bool AclPageCanManageLink()
	{
		return SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, () => TargetSecurable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions));
	}

	internal string AclPageSharingInformation()
	{
		if (IntendedForSharing)
		{
			return SerializeSharingInfoToJson(GetSharingInformation());
		}
		return string.Empty;
	}

	internal bool IsMobileView()
	{
		if (!string.IsNullOrWhiteSpace(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "objURL")))
		{
			return true;
		}
		return false;
	}

	private SPObjectSharingInformation GetSharingInformation()
	{
		return SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, () => SPObjectSharingInformation.GetObjectSharingInformation(TargetSecurable, excludeCurrentUser: true, excludeSiteAdmin: false, excludeSecurityGroups: true, retrieveAnonymousLinks: true, retrieveUserInfoDetails: true, checkForAccessRequests: true, retrievePermissionLevels: true));
	}

	protected internal override void SetupExternalSharingMembers()
	{
		if (m_list != null)
		{
			if (base.UIMode == AclUIMode.DOCUMENT || (base.UIMode == AclUIMode.DOCLIB && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot)) || base.UIMode == AclUIMode.DOCLIBFOLDER || IsSharingListItem)
			{
				SPSite site = m_list.ParentWeb.Site;
				m_shareByLinkEnabled = base.UIMode == AclUIMode.DOCUMENT || base.UIMode == AclUIMode.DOCLIBFOLDER;
				m_shareByLinkEnabled = m_shareByLinkEnabled && SPSharingSettingsManager.IsShareByLinkAllowed(Securable as SPListItem, isEditLink: false);
				m_shareByLinkUIEnabled = m_shareByLinkEnabled && TabbedDialogEnabled && SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site);
				m_shareByEmailEnabled = SPSharingSettingsManager.IsShareByEmailAllowed(Securable);
			}
		}
		else if (base.UIMode == AclUIMode.WEB)
		{
			m_shareByLinkEnabled = false;
			m_shareByEmailEnabled = SPSharingSettingsManager.IsShareByEmailAllowed(Securable);
		}
	}

	internal void Initialize()
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPGroup referencedGroup in ReferencedGroups)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ACLAddGroupSubject", referencedGroup.Name, base.Web.Title)));
			stringBuilder.Append("\"");
		}
		Settings.SharePointSettings.AddToGroupEmailSubjectLines = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.AppendFormat("\"{0}\"", SPHttpUtility.EcmaScriptStringLiteralEncode(m_cba.StrMailSubject));
		Settings.SharePointSettings.AddToRoleEmailSubjectLines = stringBuilder.ToString();
	}

	protected internal override void InitPage()
	{
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			base.PickerSettings.SelectionSet = (AddToGroupMode ? "User,SecGroup" : "User,SecGroup,SPGroup");
			base.PickerSettings.AcceptAnyEmailAddresses = CanPickerAcceptAnyEmail;
		}
		else
		{
			if (MembersCanShareMode)
			{
				ULS.SendTraceTag(7115166u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Aclinv::InitPage(): Sharing dialog - MembersCanShare mode detected.");
				if (base.UIMode == AclUIMode.WEB)
				{
					AuditEventType = SPAuditItemType.Web;
				}
				else
				{
					AuditEventType = SPAuditItemType.Document;
				}
			}
			base.PickerSettings.PrincipalAccountType = (AddToGroupMode ? "User,SecGroup" : "User,SecGroup,SPGroup");
			base.PickerSettings.AllowEmailAddresses = CanPickerAcceptAnyEmail;
			base.PickerSettings.AllowOnlyEmailAddresses = SPUtility.IsDutyOfCarePeoplePicker();
		}
		bool isEmailServerSet = SPUtility.IsEmailServerSet(TargetWeb);
		Settings.CanSendEmail = isEmailServerSet;
		if (SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, () => (base.UIMode == AclUIMode.DOCUMENT || base.UIMode == AclUIMode.DOCLIBFOLDER || (base.UIMode == AclUIMode.DOCLIB && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot)) || IsSharingListItem) && !CanGrantPermission && !isEmailServerSet))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ACLAccessRequestOff"), -2130575137);
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			InitRoleArea();
		}
		InitDdlGroup();
		if (isEmailServerSet)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				Settings.SharePointSettings.txtEmailSubjectText = SPResource.GetString(CultureInfo.CurrentCulture, "ACLInviteDefaultSubject", base.Web.CurrentUser.Name, TargetObjectTitle);
				if (SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, () => CanSendLink))
				{
					Settings.CanSendLink = CanSendLink;
					InitRequireSignInLabel();
				}
				base.PickerSettings.VisibleSuggestions = 5;
			}
			else
			{
				Settings.SharePointSettings.ifsSendEmailVisible = true;
			}
		}
		if (base.UIMode == AclUIMode.DOCLIB && m_list.BaseTemplate == SPListTemplateType.PictureLibrary)
		{
			Settings.IsPictureLibrary = true;
		}
		InitGivePermissionsSection(isEmailServerSet);
		try
		{
			if (base.Web.CurrentUser.IsShareByEmailGuestUser)
			{
				Settings.IsGuestUser = true;
				base.PickerSettings.PrincipalSource = SPPrincipalSource.UserInfoList;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7115167u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.Message);
		}
		Settings.AccessRequestMode = AccessRequestMode;
		if (!MembersCanShareMode && !CanGrantPermission && !Settings.AccessRequestMode && !AddToGroupMode)
		{
			base.PickerSettings.PrincipalSource = SPPrincipalSource.UserInfoList;
		}
		Settings.WebUrl = AclPageWebLink();
		if (m_list != null)
		{
			Settings.ListId = m_list.ID;
		}
		Settings.ItemId = AclPageItemID();
		Settings.ItemName = TargetObjectTitle;
		ComputeUniqueSecurableUriAndTitle(Securable, out var directUrl, out var _);
		if (directUrl != null)
		{
			Settings.ItemUrl = base.Web.GetServerRelativeUrlFromUrl(SPHttpUtility.UrlPathDecode(directUrl.AbsoluteUri, allowHashParameter: true), includeQueryString: true, canonicalizeUrl: false);
		}
		else
		{
			Settings.ItemUrl = null;
		}
		Settings.SharePointSettings.SharedWithEnabled = TabbedDialogEnabled && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharedWithSharingDialogTab);
		if (HasStandardRoles)
		{
			Settings.HasEditRole = StandardRoles.Editor != null;
			Settings.HasReadRole = StandardRoles.Reader != null;
		}
		Settings.SupportsAclPropagation = FullySupportsAclPropagation;
		Settings.ShowExternalSharingWarning = SPCollaborationTypesHelper.GetShowExternalSharingWarningOnFarm();
		if (base.UIMode == AclUIMode.DOCUMENT || base.UIMode == AclUIMode.DOCLIBFOLDER)
		{
			if (Securable is SPListItem listItem)
			{
				UserSharingCapabilities userSharingCapabilities = ((base.SharingInputs == null || base.SharingInputs.PathInfo == null) ? SPObjectSharingInformation.CanCurrentUserShareDocument(listItem) : SPObjectSharingInformation.CanCurrentUserShareDocument(base.SharingInputs.PathInfo));
				Settings.CanCurrentUserShareInternally = (userSharingCapabilities & UserSharingCapabilities.CanShareInternally) == UserSharingCapabilities.CanShareInternally;
				Settings.CanCurrentUserShareExternally = (userSharingCapabilities & UserSharingCapabilities.CanShareExternally) == UserSharingCapabilities.CanShareExternally;
				Settings.CanCurrentUserRetrieveReadonlyLink = (userSharingCapabilities & UserSharingCapabilities.CanUseReadonlyLink) == UserSharingCapabilities.CanUseReadonlyLink;
				Settings.CanCurrentUserManageReadonlyLink = (userSharingCapabilities & UserSharingCapabilities.CanManageReadonlyLink) == UserSharingCapabilities.CanManageReadonlyLink;
				Settings.CanCurrentUserRetrieveReadWriteLink = (userSharingCapabilities & UserSharingCapabilities.CanUseReadWriteLink) == UserSharingCapabilities.CanUseReadWriteLink;
				Settings.CanCurrentUserManageReadWriteLink = (userSharingCapabilities & UserSharingCapabilities.CanManageReadWriteLink) == UserSharingCapabilities.CanManageReadWriteLink;
				Settings.CanCurrentUserRetrieveOrganizationReadonlyLink = (userSharingCapabilities & UserSharingCapabilities.CanUseOrganizationReadonlyLink) == UserSharingCapabilities.CanUseOrganizationReadonlyLink;
				Settings.CanCurrentUserManageOrganizationReadonlyLink = (userSharingCapabilities & UserSharingCapabilities.CanManageOrganizationReadonlyLink) == UserSharingCapabilities.CanManageOrganizationReadonlyLink;
				Settings.CanCurrentUserRetrieveOrganizationReadWriteLink = (userSharingCapabilities & UserSharingCapabilities.CanUseOrganizationReadWriteLink) == UserSharingCapabilities.CanUseOrganizationReadWriteLink;
				Settings.CanCurrentUserManageOrganizationReadWriteLink = (userSharingCapabilities & UserSharingCapabilities.CanManageOrganizationReadWriteLink) == UserSharingCapabilities.CanManageOrganizationReadWriteLink;
			}
		}
		else if (!AddToGroupMode)
		{
			Settings.CanCurrentUserShareInternally = CanGrantPermission || MembersCanShareMode;
			Settings.CanCurrentUserShareExternally = ShareByEmailEnabled;
		}
		if (RetrieveSharingInformation)
		{
			Settings.ObjectSharingInformation = GetSharingInformation();
			Settings.CanShareFolder = Settings.ObjectSharingInformation.CanBeShared;
		}
		Settings.CanSendLink = CanSendLink;
		Settings.DefaultShareLinkType = DefaultShareLinkType;
		Settings.DefaultShareLinkPermission = DefaultShareLinkPermission;
		Settings.PermissionsOnlyMode = AddToGroup || ShouldHideGroups;
		string valueToEncode = null;
		if (FirstUniqueSecurableIfDistinctFromSecurable != null)
		{
			ComputeUniqueSecurableUriAndTitle(FirstUniqueSecurableIfDistinctFromSecurable, out directUrl, out var title2);
			string urlToEncode = ((directUrl != null) ? SPHttpUtility.UrlPathDecode(directUrl.AbsoluteUri, allowHashParameter: true) : null);
			valueToEncode = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\" target=\"_blank\" title=\"{1}\" id=\"inheritingSiteLink\">{1}</a>", new object[2]
			{
				SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: false)),
				SPHttpUtility.HtmlEncode(title2)
			});
		}
		Settings.InheritingWebLink = SPHttpUtility.NoEncode(valueToEncode);
		Settings.IsUserSiteAdmin = base.Web.CurrentUser.IsSiteAdmin;
		Settings.SharePointSettings.IsMobileView = IsMobileView();
		Settings.SharePointSettings.UserDisplayUrl = base.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Web) + "/userdisp.aspx");
		Settings.SharePointSettings.IntendedForSharing = IntendedForSharing;
		Settings.SharePointSettings.SharingCssLink = SPUtility.MakeBrowserCacheSafeLayoutsUrl("styles/aclinv.css", localizable: true);
		List<string> list = new List<string>();
		list.Add(ScriptLink.GetScriptUrl("SP.js", localizable: false));
		list.Add(ScriptLink.GetScriptUrl("SP.Runtime.js", localizable: false));
		list.Add(ScriptLink.GetScriptUrl("clientforms.js", localizable: false));
		list.Add(ScriptLink.GetScriptUrl("clienttemplates.js", localizable: false));
		list.Add(ScriptLink.GetScriptUrl("clientpeoplepicker.js", localizable: false));
		list.Add(ScriptLink.GetScriptUrl("autofill.js", localizable: false));
		list.Add(ScriptLink.GetScriptUrl("SP.Init.js", localizable: false));
		Settings.SharePointSettings.RequiredScriptFileLinks = list;
		Settings.SharePointSettings.AddToGroupModeName = string.Empty;
		if (AddToGroupMode)
		{
			Settings.SharePointSettings.AddToGroupModeName = SPHttpUtility.HtmlEncode(GetAddToGroupModeName());
		}
		if (m_list != null)
		{
			SPSiteSubscription siteSubscription = m_list.ParentWeb.Site.SiteSubscription;
			Settings.RequiredAnonymousLinkExpirationInDays = ((SiteSubscriptionSharingSettings != null) ? SiteSubscriptionSharingSettings.AnonymousLinkExpirationInDays : SPCollaborationTypesHelper.GetRequireAnonymousLinksExpireInDays(siteSubscription));
		}
		Settings.SharePointSettings.PickerProperties.QuerySettings = new PeoplePickerQuerySettings
		{
			IsSharing = true
		};
		bool stringSubscriptionSettingAsBool = SPCollaborationTypesHelper.GetStringSubscriptionSettingAsBool(SPContext.Current.SiteSubscription, SPCollaborationTypesHelper.PropertyName.EveryoneExceptExternalClaim, defaultValue: true);
		if (!stringSubscriptionSettingAsBool)
		{
			Settings.SharePointSettings.PickerProperties.QuerySettings.ExcludeAllUsersOnTenantClaim = !stringSubscriptionSettingAsBool;
		}
		if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn())
		{
			Settings.BlockPeoplePickerAndSharing = !SPPreventExternalUsersFromResharingUtility.CanUserShareSecurable(Securable);
		}
	}

	internal override SPRoleDefinitionBindingCollection GetRoleBindingsFromSelection()
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			SPRoleDefinitionBindingCollection sPRoleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
			SPRoleDefinition roleDefinitionFromSelection = GetRoleDefinitionFromSelection();
			if (roleDefinitionFromSelection != null)
			{
				sPRoleDefinitionBindingCollection.Add(roleDefinitionFromSelection);
			}
			return sPRoleDefinitionBindingCollection;
		}
		return base.GetRoleBindingsFromSelection();
	}

	internal void ProcessOnLoad()
	{
		LoadAndInit();
		base.PageTarget = Securable;
	}

	internal string CreateOrDestroyLink(bool bCreate, bool readWrite)
	{
		return CreateOrDestroyLink(bCreate, readWrite, SPShareByLinkHelper.SharingType.Default, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, null);
	}

	internal string CreateOrDestroyLink(bool bCreate, bool readWrite, SPShareByLinkHelper.SharingType type)
	{
		return CreateOrDestroyLink(bCreate, readWrite, type, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, null);
	}

	internal string CreateOrDestroyLink(bool bCreate, bool readWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options, DateTime? expiration)
	{
		SharingLinkInfo sharingLinkInfo = null;
		return CreateOrDestroyLink(bCreate, readWrite, type, options, expiration, out sharingLinkInfo);
	}

	internal string CreateOrDestroyLink(bool bCreate, bool readWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options, DateTime? expiration, out SharingLinkInfo sharingLinkInfo)
	{
		string link = null;
		sharingLinkInfo = null;
		SharingLinkInfo localSharingLinkInfo = null;
		try
		{
			SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, delegate
			{
				if (bCreate)
				{
					ULS.SendTraceTag(7115168u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Aclinv Create link start.");
					link = SPSharingByLinkHelper.EnsureSharingLink(Securable, readWrite, type, expiration, out localSharingLinkInfo);
					ULS.SendTraceTag(7115169u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Aclinv Create Link Success.");
				}
				else
				{
					ULS.SendTraceTag(7115170u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Aclinv destroy link start.");
					SPSharingByLinkHelper.DestroySharingLink(Securable, readWrite, type, options);
					ULS.SendTraceTag(7115171u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Aclinv destroy link success.");
				}
			});
			sharingLinkInfo = localSharingLinkInfo;
		}
		catch (Exception ex)
		{
			Guid guid = Guid.Empty;
			if (Securable is SPListItem sPListItem)
			{
				guid = sPListItem.UniqueId;
			}
			if (bCreate)
			{
				ULS.SendTraceTag(8201741u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext::CreateOrDestroyLink - Failed to {0} a sharing link. DocId: {1}, LinkKind: {2}. {3}", "create", guid.ToString(), SPShareByLinkHelper.DetermineLinkKind(type, readWrite).ToString(), ex);
			}
			else
			{
				ULS.SendTraceTag(19772183u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext::CreateOrDestroyLink - Failed to {0} a sharing link. DocId: {1}, LinkKind: {2}. {3}", "destroy", guid.ToString(), SPShareByLinkHelper.DetermineLinkKind(type, readWrite).ToString(), ex);
			}
			if (bCreate)
			{
				base.SharingInputs.Context.Response.Headers.Add("SharePoint-CreateSharingLink-Error", ex.Message);
			}
			else
			{
				base.SharingInputs.Context.Response.Headers.Add("SharePoint-DestroySharingLink-Error", ex.Message);
			}
			ULS.SendTraceTag(7115200u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, ex.Message);
			base.SharingInputs.Context.Response.StatusCode = 500;
			throw;
		}
		return link;
	}

	internal void EnsureLink(SPShareSettings settings, out SharingLinkInfo sharingLinkInfo)
	{
		string link = null;
		sharingLinkInfo = null;
		SharingLinkInfo localSharingLinkInfo = null;
		try
		{
			SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, delegate
			{
				ULS.SendTraceTag(21096540u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Create link start.");
				if (!(Securable is SPListItem sPListItem2))
				{
					throw new InvalidOperationException
					{
						Data = { 
						{
							(object)"ShareByLinkFailureReason",
							(object)ShareByLinkFailureReason.ListItemNotFound.ToString()
						} }
					};
				}
				ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(sPListItem2);
				bool flag = false;
				if (iSPShareableByLinkObject == null)
				{
					throw new InvalidOperationException
					{
						Data = { 
						{
							(object)"ShareByLinkFailureReason",
							(object)ShareByLinkFailureReason.ListItemNotShareableByLink.ToString()
						} }
					};
				}
				SPSite site = sPListItem2.Web.Site;
				if ((settings.ShareKind == SharingLinkKind.Flexible && settings.RestrictShareMembership) || ((settings.ShareKind == SharingLinkKind.OrganizationEdit || settings.ShareKind == SharingLinkKind.OrganizationView || (settings.ShareKind == SharingLinkKind.Flexible && !settings.AllowAnonymousAccess)) && sPListItem2.Web.EnableCompanyWideSharingLinks) || SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site))
				{
					localSharingLinkInfo = iSPShareableByLinkObject.ShareByLink(settings);
					link = ((localSharingLinkInfo != null) ? localSharingLinkInfo.Url : null);
				}
				else
				{
					flag = true;
				}
				if (link == null)
				{
					ULS.SendTraceTag(21096541u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingByLinkHelper.EnsureSharingLink : Share by link failed.");
					if (flag)
					{
						throw new SPException(SPResource.GetString(sPListItem2.Web.LanguageCulture, "ShareByLink_Disabled"), -2130575132);
					}
					throw new SPException(SPResource.GetString(sPListItem2.Web.LanguageCulture, "ShareByLink_EnsureLinkFailed"), -2130575131);
				}
				ULS.SendTraceTag(21096542u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Create Link Success.");
			});
			sharingLinkInfo = localSharingLinkInfo;
		}
		catch (Exception ex)
		{
			Guid guid = Guid.Empty;
			if (Securable is SPListItem sPListItem)
			{
				guid = sPListItem.UniqueId;
			}
			ULS.SendTraceTag(21096543u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext::CreateOrDestroyLink - Failed to create a sharing link. DocId: {0}, LinkKind: {1}. {2}", guid.ToString(), settings.ShareKind.ToString(), ex);
			base.SharingInputs.Context.Response.Headers.Add("SharePoint-CreateSharingLink-Error", ex.Message);
			ULS.SendTraceTag(21096544u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, ex.Message);
			base.SharingInputs.Context.Response.StatusCode = 500;
			throw;
		}
	}

	internal void DestroyLink(SharingLinkKind shareKind, Guid? shareId, SPShareByLinkHelper.ShareByLinkOptions options)
	{
		try
		{
			SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, delegate
			{
				ULS.SendTraceTag(21096545u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Destroy link start.");
				if (!(Securable is SPListItem item))
				{
					throw new InvalidOperationException
					{
						Data = { 
						{
							(object)"ShareByLinkFailureReason",
							(object)ShareByLinkFailureReason.ListItemNotFound.ToString()
						} }
					};
				}
				ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(item);
				if (iSPShareableByLinkObject == null)
				{
					throw new InvalidOperationException
					{
						Data = { 
						{
							(object)"ShareByLinkFailureReason",
							(object)ShareByLinkFailureReason.ListItemNotShareableByLink.ToString()
						} }
					};
				}
				iSPShareableByLinkObject.UnshareLink(shareKind, shareId, options);
				ULS.SendTraceTag(21096546u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Destroy link success.");
			});
		}
		catch (Exception ex)
		{
			Guid guid = Guid.Empty;
			if (Securable is SPListItem sPListItem)
			{
				guid = sPListItem.UniqueId;
			}
			ULS.SendTraceTag(21096547u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext::DestroyLink - Failed to destroy a sharing link. DocId: {0}, LinkKind: {1}. {2}", guid.ToString(), shareKind.ToString(), ex);
			base.SharingInputs.Context.Response.Headers.Add("SharePoint-DestroySharingLink-Error", ex.Message);
			ULS.SendTraceTag(21096576u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, ex.Message);
			base.SharingInputs.Context.Response.StatusCode = 500;
			throw;
		}
	}

	internal void InitDdlGroup()
	{
		bool flag = false;
		if (HasStandardRoles)
		{
			Settings.SimplifiedRoles.Clear();
			if (StandardRoles.Editor != null)
			{
				Settings.SimplifiedRoles.Add(SPResource.GetString("ACLCanEditSimplifiedRole"), GetItemValue(StandardRoles.Editor.Id, isGroup: false));
			}
			if (StandardRoles.Reader != null)
			{
				Settings.SimplifiedRoles.Add(SPResource.GetString("ACLCanViewSimplifiedRole"), GetItemValue(StandardRoles.Reader.Id, isGroup: false));
			}
		}
		else if (IsSimpleSiteSharing)
		{
			Settings.SimplifiedRoles.Clear();
			if (SPSharingHelper.OwnerGroup != null)
			{
				Settings.SimplifiedRoles.Add(SPResource.GetString("ACLCanAdminDefaultOwnerGroup"), GetItemValue(SPSharingHelper.OwnerGroup.ID, isGroup: true));
			}
			if (SPSharingHelper.MemberGroup != null)
			{
				Settings.SimplifiedRoles.Add(SPResource.GetString("ACLCanEditDefaultMemberGroup"), GetItemValue(SPSharingHelper.MemberGroup.ID, isGroup: true));
			}
			if (SPSharingHelper.VisitorGroup != null)
			{
				Settings.SimplifiedRoles.Add(SPResource.GetString("ACLCanViewDefaultVisitorGroup"), GetItemValue(SPSharingHelper.VisitorGroup.ID, isGroup: true));
			}
			AddGroupsToSharingPermissions();
		}
		else
		{
			flag = true;
			AddGroupsToSharingPermissions();
			if (Settings.PermissionInformationCollection.Count == 0)
			{
				flag = false;
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					Settings.SharePointSettings.PanelViewGroupPermVisible = false;
				}
			}
			if (SPUtility.IsCompatibilityLevel15Up && (!flag || base.UIMode != AclUIMode.WEB || !IntendedForSharing))
			{
				AddRolesToDdlGroup(flag);
			}
		}
		GroupsAvailable = flag;
	}

	private void AddRolesToDdlGroup(bool groupsAvailable)
	{
		IEnumerable<SPRoleDefinition> referencedRoleDefinitions = ReferencedRoleDefinitions;
		int defaultRoleDefinitionId = DefaultRoleDefinitionId;
		foreach (SPRoleDefinition item in referencedRoleDefinitions)
		{
			string name = SPEncode.HtmlEncode(item.Name);
			string itemValue = GetItemValue(item.Id, isGroup: false);
			string description = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[2]
			{
				SPHttpUtility.HtmlEncode(item.Description),
				SPHttpUtility.HtmlEncode(item.Name)
			});
			Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Role, name, itemValue, description, item.Type));
			if (!groupsAvailable && item.Id == defaultRoleDefinitionId)
			{
				Settings.SharePointSettings.SelectedGroup = itemValue;
			}
		}
	}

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

	private void InitGivePermissionsSection(bool isEmailServerSet)
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			if (MembersCanShareMode || AccessRequestMode || (!AccessRequestMode && !CanGrantPermission) || AddToGroupMode || HasStandardRoles)
			{
				Settings.SharePointSettings.PanelGivePermissionsVisible = false;
				if (!isEmailServerSet)
				{
					Settings.SharePointSettings.PanelShowHideMoreOptionsVisible = false;
				}
			}
			if (AddToGroupMode)
			{
				string addToGroupModeName = GetAddToGroupModeName();
				Settings.SharePointSettings.Label_Aclinv_PageDescText = SPHttpUtility.HtmlEncode(GetResourceString("people_addusertogroup_pagetitle", addToGroupModeName));
			}
			if (HasStandardRoles || IsSimpleSiteSharing)
			{
				Settings.SharePointSettings.PanelSimplifiedRoleSelectorVisible = true;
				Settings.SharePointSettings.PanelGivePermissionsVisible = false;
			}
		}
		else if (GroupId != 0)
		{
			Settings.SharePointSettings.IfsGivePermissionsVisible = false;
			SPGroup byID = ReferencedGroups.GetByID(GroupId);
			string text = string.Empty;
			if (byID != null)
			{
				text = byID.Name;
			}
			Settings.SharePointSettings.Label_Aclinv_PageDescText = SPHttpUtility.HtmlEncode(GetResourceString("people_addusertogroup_pagetitle", text));
			Settings.SharePointSettings.txtEmailSubjectText = SPHttpUtility.HtmlEncode(GetResourceString("ACLAddGroupSubject", byID.Name, base.Web.Title));
		}
	}

	private void InitRequireSignInLabel()
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			string resourceString = GetResourceString("aclinv_RequireSignIn_Checkbox");
			string resourceString2 = GetResourceString("aclinv_RequireSignIn_TooltipDescription");
			string chkRequireSignInText = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[2]
			{
				SPHttpUtility.HtmlEncode(resourceString2),
				SPHttpUtility.HtmlEncode(resourceString)
			});
			Settings.SharePointSettings.chkRequireSignInText = chkRequireSignInText;
		}
	}

	private void InitRoleArea()
	{
		if (!CanGrantPermission)
		{
			return;
		}
		foreach (SPRoleDefinition roleDefinition in base.Web.RoleDefinitions)
		{
			if (roleDefinition.Type != SPRoleType.Guest)
			{
				string text = SPEncode.HtmlEncode(roleDefinition.Name);
				string text2 = SPUtility.AutoHyperLinking(base.Web, roleDefinition.Description);
				if (!string.IsNullOrEmpty(text2))
				{
					string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SharingPermissionNameFormat"), new object[2] { text, text2 });
				}
				text2 = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[2]
				{
					SPHttpUtility.HtmlEncode(roleDefinition.Description),
					SPHttpUtility.HtmlEncode(roleDefinition.Name)
				});
				Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Role, text, roleDefinition.Id.ToString(CultureInfo.InvariantCulture), text2, roleDefinition.Type));
			}
		}
	}

	private bool IsDefaultGroup(SPGroup group)
	{
		if (group == null)
		{
			ULS.SendTraceTag(7927368u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ObjectSharingContext::InitDdlGroup(): IsDefaultGroup - group is null.");
			return false;
		}
		if ((SPSharingHelper.OwnerGroup == null || group.ID != SPSharingHelper.OwnerGroup.ID) && (SPSharingHelper.MemberGroup == null || group.ID != SPSharingHelper.MemberGroup.ID))
		{
			if (SPSharingHelper.VisitorGroup != null)
			{
				return group.ID == SPSharingHelper.VisitorGroup.ID;
			}
			return false;
		}
		return true;
	}

	private void AddSimplifiedPermissons(SPRoleAssignmentCollection roleAssignments)
	{
		if (ReferencedGroups.Count != 0)
		{
			if (SPSharingHelper.OwnerGroup != null && !SPSharingHelper.OwnerGroup.Hidden && ReferencedGroups.GetByID(SPSharingHelper.OwnerGroup.ID) != null)
			{
				Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Group, SPResource.GetString("ACLCanAdminDefaultOwnerGroup"), GetItemValue(SPSharingHelper.OwnerGroup.ID, isGroup: true), AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(SPSharingHelper.OwnerGroup, roleAssignments, SPUtility.IsCompatibilityLevel15Up), IsDefaultPermission: true));
			}
			if (SPSharingHelper.MemberGroup != null && !SPSharingHelper.MemberGroup.Hidden && ReferencedGroups.GetByID(SPSharingHelper.MemberGroup.ID) != null)
			{
				Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Group, SPResource.GetString("ACLCanEditDefaultMemberGroup"), GetItemValue(SPSharingHelper.MemberGroup.ID, isGroup: true), AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(SPSharingHelper.MemberGroup, roleAssignments, SPUtility.IsCompatibilityLevel15Up), IsDefaultPermission: true));
			}
			if (SPSharingHelper.VisitorGroup != null && !SPSharingHelper.VisitorGroup.Hidden && ReferencedGroups.GetByID(SPSharingHelper.VisitorGroup.ID) != null)
			{
				Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Group, SPResource.GetString("ACLCanViewDefaultVisitorGroup"), GetItemValue(SPSharingHelper.VisitorGroup.ID, isGroup: true), AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(SPSharingHelper.VisitorGroup, roleAssignments, SPUtility.IsCompatibilityLevel15Up), IsDefaultPermission: true));
			}
		}
	}

	private void AddGroupsToSharingPermissions()
	{
		SPRoleAssignmentCollection roleAssignments = null;
		if (TargetSecurable.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
		{
			roleAssignments = TargetSecurable.RoleAssignments;
		}
		if (SPUtility.IsSimplifiedSiteSharingEnabled())
		{
			AddSimplifiedPermissons(roleAssignments);
		}
		foreach (SPGroup referencedGroup in ReferencedGroups)
		{
			if (!referencedGroup.Hidden)
			{
				string itemValue = GetItemValue(referencedGroup.ID, isGroup: true);
				if ((GroupId > 0) ? (referencedGroup.ID == GroupId) : (referencedGroup.ID == m_firstAssociatedGroupId))
				{
					Settings.SharePointSettings.SelectedGroup = itemValue;
				}
				if (!SPUtility.IsSimplifiedSiteSharingEnabled() || !IsDefaultGroup(referencedGroup))
				{
					string groupNameWithRoleDefinitionNames = AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(referencedGroup, roleAssignments, SPUtility.IsCompatibilityLevel15Up);
					string groupRoleDefinitionNames = AccessRequestsHelper.GetGroupRoleDefinitionNames(referencedGroup, roleAssignments, SPUtility.IsCompatibilityLevel15Up, wrapInDescriptionTooltip: true);
					Settings.PermissionInformationCollection.Add(new SharingPermissionInformation(SharingPermissionKind.Group, groupNameWithRoleDefinitionNames, itemValue, groupRoleDefinitionNames));
				}
			}
		}
	}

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
		stringBuilder.Append((StandardRoles.Editor != null) ? "true" : "false");
		stringBuilder.Append(",");
		stringBuilder.Append("\"HasViewRole\":");
		stringBuilder.Append((StandardRoles.Reader != null) ? "true" : "false");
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
			SPObjectSharingInformationUser sPObjectSharingInformationUser = sharedWithUsers[i];
			stringBuilder.Append("{");
			stringBuilder.Append("\"id\":\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(sPObjectSharingInformationUser.ID.ToString(CultureInfo.InvariantCulture)));
			stringBuilder.Append("\",");
			stringBuilder.Append("\"title\":\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(sPObjectSharingInformationUser.Name));
			stringBuilder.Append("\",");
			stringBuilder.Append("\"email\":\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(sPObjectSharingInformationUser.Email));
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

	private bool TryGetFirstAssociatedGroupId(Dictionary<int, bool> referencedGroupDict, out int firstAssociatedGroupId)
	{
		return SPSharingHelper.TryGetFirstAssociatedGroupId(referencedGroupDict, out firstAssociatedGroupId);
	}

	private string GetAddToGroupModeName()
	{
		SPGroup byID = ReferencedGroups.GetByID(GroupId);
		string result = string.Empty;
		if (byID != null)
		{
			result = byID.Name;
		}
		return result;
	}

	private void EnsureReferencedRoleDefinitions()
	{
		if (m_referencedRoleDefinitions == null)
		{
			if (CanGrantPermission)
			{
				m_referencedRoleDefinitions = SPSharingPermissionsHelper.GetAssociatedRoleDefinitions(TargetWeb, UseStandardRoles, out m_defaultRoleDefinitionId);
			}
			else
			{
				m_referencedRoleDefinitions = new List<SPRoleDefinition>();
			}
		}
	}

	private static void ComputeUniqueSecurableUriAndTitle(SPSecurableObject securableObject, out Uri directUrl, out string title)
	{
		directUrl = null;
		title = null;
		if (securableObject is SPListItem sPListItem)
		{
			title = sPListItem.DisplayName;
			if (sPListItem.File != null || (sPListItem.Folder != null && sPListItem.ServerRedirected))
			{
				SPResourcePath serverRelativePathFromPath = sPListItem.Web.GetServerRelativePathFromPath(sPListItem.Path);
				directUrl = SPResourcePath.ToUri(sPListItem.Web.Site.MakeFullUrl(serverRelativePathFromPath));
			}
			else
			{
				directUrl = SPSharingEmailHelper.GetListItemUri(sPListItem.Web, sPListItem);
			}
		}
		else if (securableObject is SPList sPList)
		{
			directUrl = SPResourcePath.ToUri(sPList.ParentWeb.Site.MakeFullUrl(sPList.DefaultViewPath));
			title = sPList.Title;
		}
		else if (securableObject is SPWeb sPWeb)
		{
			directUrl = SPResourcePath.ToUri(sPWeb.Site.MakeFullUrl(sPWeb.ServerRelativePath));
			title = sPWeb.Title;
		}
	}

	internal static bool IsSharingListItemHelper(AclUIMode mode)
	{
		if (mode != AclUIMode.LISTITEM)
		{
			return mode == AclUIMode.FOLDER;
		}
		return true;
	}

	private bool IsGroupSelected(string itemValue)
	{
		if (!string.IsNullOrEmpty(itemValue))
		{
			return itemValue.StartsWith("group:", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private bool TryGetSelectedGroup(bool addToGroup, out SPGroup selectedGroup)
	{
		bool result = false;
		selectedGroup = null;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			string selectedItemValue = SelectedItemValue;
			if (IsGroupSelected(selectedItemValue))
			{
				result = true;
				string s = selectedItemValue.Substring("group:".Length);
				int result2;
				if (IsValidateRoleValueKSActive())
				{
					result2 = int.Parse(s, CultureInfo.InvariantCulture);
				}
				else if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
				{
					ThrowInvalidPermissionLevelException();
				}
				selectedGroup = ReferencedGroups.GetByID(result2);
			}
		}
		else if (addToGroup)
		{
			result = true;
			int result3;
			if (IsValidateRoleValueKSActive())
			{
				result3 = int.Parse(SelectedItemValue, CultureInfo.InvariantCulture);
			}
			else if (!int.TryParse(SelectedItemValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out result3))
			{
				ThrowInvalidPermissionLevelException();
			}
			selectedGroup = ReferencedGroups.GetByID(result3);
		}
		return result;
	}

	private SPRoleDefinition GetRoleDefinitionFromSelection()
	{
		SPRoleDefinition sPRoleDefinition = null;
		SPRoleDefinitionCollection roleDefinitions = TargetWeb.RoleDefinitions;
		string selectedItemValue = SelectedItemValue;
		string roleName = null;
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ReviewPermission) && IsRoleTypeLookup(selectedItemValue, out roleName))
		{
			sPRoleDefinition = GetRoleDefFromType(roleName);
		}
		else if (!IsGroupSelected(selectedItemValue))
		{
			if (IsValidateRoleValueKSActive())
			{
				string s = selectedItemValue.Substring("role:".Length);
				sPRoleDefinition = roleDefinitions.GetById(int.Parse(s, CultureInfo.InvariantCulture));
			}
			else
			{
				if (!TryGetRoleId(selectedItemValue, out var roleId))
				{
					ThrowInvalidPermissionLevelException();
				}
				sPRoleDefinition = roleDefinitions.GetByIdNoThrow(roleId);
				if (sPRoleDefinition == null)
				{
					ULS.SendTraceTag(36508174u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Role was not found. RoleValue = {0}", selectedItemValue);
					ThrowInvalidPermissionLevelException();
				}
			}
		}
		return sPRoleDefinition;
	}

	private bool HasGroupInResolvedEntities(ArrayList resolvedEntities)
	{
		return SPSharingPermissionsHelper.ResolvedEntitiesContainGroup(resolvedEntities);
	}

	private void InitListAndItemInListOrDocLib(out SPList list, out SPListItem item)
	{
		SPSharingHelper.InitListAndItemInListOrDocLib(out list, out item);
	}

	private void InitListAndItem(out SPList list, out SPListItem item)
	{
		list = Securable as SPList;
		if (list == null)
		{
			item = Securable as SPListItem;
			if (item != null)
			{
				list = item.ParentList;
			}
		}
		else
		{
			item = null;
		}
	}

	private void AddRequestOrInvitation(AddRequestOrInviteCallback callback)
	{
		SPUser reqBy = base.Web.CurrentUser;
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(GetResourceString("PageSecurityValidationFailed"));
		}
		SPList list = null;
		SPListItem item = null;
		InitListAndItem(out list, out item);
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(SPFarm.Local, new Uri(TargetWeb.Site.Url), contextSite: true, SPSecurity.GetDefaultUserToken());
			using SPWeb sPWeb = sPSite.OpenWeb(TargetWeb.ServerRelativeUrl);
			sPWeb.AllowUnsafeUpdates = true;
			bool fixAccessRequestListIfNeeded = SPContext.Current != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FixAccessRequestList);
			SPAccessRequestList targetAccessRequestList = new SPAccessRequestList(sPWeb.FirstUniqueAncestorWeb, createIfAbsent: true, fixAccessRequestListIfNeeded);
			callback(targetAccessRequestList, reqBy, list, item);
		});
	}

	private void PrepareStrategyForAccessRequests(SharingStrategy strategy, SPUserCollection resolvedUsers, List<SPUserInfo> userInfoList, bool sendWelcomeEmail, string emailSubject, string emailBody, List<int> accReqUserIds)
	{
		strategy.PerformSharing = delegate
		{
			EnforceNoAdditionalManagePermissionsInScope();
			Dictionary<int, SPUser> combinedUsers = new Dictionary<int, SPUser>();
			List<string> list = new List<string>();
			if (resolvedUsers.Count != 0)
			{
				foreach (SPUser resolvedUser in resolvedUsers)
				{
					combinedUsers[resolvedUser.ID] = resolvedUser;
				}
			}
			if (userInfoList.Count != 0)
			{
				foreach (SPUserInfo userInfo in userInfoList)
				{
					SPUser byLoginNoThrow = resolvedUsers.GetByLoginNoThrow(userInfo.LoginName);
					if (byLoginNoThrow == null)
					{
						SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolvePrincipal(base.Web, userInfo.LoginName, SPPrincipalType.All, SPPrincipalSource.All, null, inputIsEmailOnly: false);
						if (sPPrincipalInfo != null)
						{
							if (sPPrincipalInfo.PrincipalId < 0)
							{
								base.Web.SiteUsers.Add(sPPrincipalInfo.LoginName, sPPrincipalInfo.Email, sPPrincipalInfo.DisplayName, string.Empty, sPPrincipalInfo.OtherMails);
							}
							else
							{
								ULS.SendTraceTag(7115202u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "User '" + userInfo.LoginName + "' for web '" + base.Web.Url + "' resolved from the user info list on the second attempt.");
							}
							list.Add(sPPrincipalInfo.LoginName);
						}
						else
						{
							ULS.SendTraceTag(7115203u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not resolve user '" + userInfo.LoginName + "' for web '" + base.Web.Url + "'.");
						}
					}
				}
				if (list.Count > 0)
				{
					SPUserCollection collection = base.Web.SiteUsers.GetCollection(list.ToArray());
					int num = 0;
					if (SPSharingEmailHelper.AccessRequestEmailImprovementsEnabled() && collection.Count != list.Count)
					{
						ULS.SendTraceTag(7115204u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SiteUsers.GetCollection did not return the same number of results ({0}) as requested: {1}", collection.Count, list.Count);
					}
					foreach (SPUser item in collection)
					{
						combinedUsers[item.ID] = item;
						if (num < list.Count && !item.LoginName.Equals(list[num], StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(7115205u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "newly added user LoginName '{0}' does not match the passed in user.LoginName '{1}'", list[num], item.LoginName);
							num++;
						}
					}
				}
			}
			if (combinedUsers.Count > 0)
			{
				AddRequestOrInvitation(delegate(SPAccessRequestList targetAccessRequestList, SPUser reqBy, SPList sPList, SPListItem item)
				{
					AccessInformation.ReobtainSecurableObjectAfterElevation(Securable, delegate(SPSecurableObject elevatedSecurable)
					{
						ULS.SendTraceTag(7115206u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ObjectSharingContext::PrepareStrategyForAccessRequests - Add Access Request(s) on behalf start.");
						string text = "";
						if (item != null)
						{
							text = item.Name;
						}
						else if (sPList != null)
						{
							text = sPList.Title;
						}
						else if (base.Web != null)
						{
							text = base.Web.Title;
						}
						string resourceString = GetResourceString("aclinv_JustificationText", text, "{0}");
						if (targetAccessRequestList.AddPendingRequestBulk(elevatedSecurable, base.Web, sPList, item, reqBy, combinedUsers.Values, resourceString, sendWelcomeEmail, emailSubject, emailBody, accReqUserIds))
						{
							ULS.SendTraceTag(7115207u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ObjectSharingContext::PrepareStrategyForAccessRequests - Add Access Request(s) on behalf success.");
						}
					});
				});
				strategy.State[SharingStrategy.AccessRequestKey] = combinedUsers.Values;
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PrepareStrategyForAccessRequests", TaggingUtilities.ReserveTag(9303004u), TaggingUtilities.ReserveTag(9303005u), TaggingUtilities.ReserveTag(9303006u));
				SPFieldUserValueCollection sPFieldUserValueCollection = SPSharedWithHelper.AddPrincipalsToSharedWithField(base.Web, TargetSecurable, combinedUsers.Values, additivePermissions: false);
				if (sPFieldUserValueCollection != null)
				{
					sPReliabilityMonitor.Success();
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9303007u), "Did not add users to SharedWithMe column");
				}
			}
		};
	}

	private void GetInvitationInfo(bool includeAnonymousEmail, bool addToGroup, out SPGroup group, out SPRoleDefinition roleDef, out bool includeAnonymousLink, out string anonymousLink, out SharingLinkInfo sharingLinkInfo)
	{
		group = null;
		roleDef = null;
		includeAnonymousLink = false;
		anonymousLink = null;
		sharingLinkInfo = null;
		bool flag = false;
		bool readWrite = false;
		SPBasePermissions sPBasePermissions = SPBasePermissions.EmptyMask;
		if (TryGetSelectedGroup(addToGroup, out group) || (MembersCanShareMode && base.UIMode == AclUIMode.WEB && SPMembersCanShareUtility.TryGetDefaultMemberGroup(TargetWeb, out group)))
		{
			if (includeAnonymousEmail)
			{
				sPBasePermissions |= SPSharingPermissionsHelper.GetCombinedPermissionsForPrincipal(Securable, group);
			}
		}
		else
		{
			roleDef = GetRoleDefinitionFromSelection();
			if (includeAnonymousEmail)
			{
				sPBasePermissions = roleDef.BasePermissions;
			}
		}
		if (includeAnonymousEmail)
		{
			if (HasStandardRoles)
			{
				flag = true;
				readWrite = StandardRoles.Editor != null && roleDef.Id == StandardRoles.Editor.Id;
			}
			else if (sPBasePermissions != SPBasePermissions.EmptyMask)
			{
				flag = true;
				readWrite = SPSharingPermissionsHelper.PermissionsAreAtLeastContributorLevel(sPBasePermissions);
			}
		}
		if (!flag)
		{
			return;
		}
		if (CanSendLink)
		{
			if (!SPKillSwitch.IsActivated(GetInvitationInfoReturnSharingLinkInfoKillSwitchId, "03/21/2018", "Return ShaingLinkInfo"))
			{
				anonymousLink = SPSharingByLinkHelper.EnsureSharingLink(Securable, readWrite, SPShareByLinkHelper.SharingType.Default, null, out sharingLinkInfo);
			}
			else
			{
				anonymousLink = SPSharingByLinkHelper.EnsureSharingLink(Securable, readWrite);
			}
		}
		if (!string.IsNullOrEmpty(anonymousLink))
		{
			includeAnonymousLink = true;
		}
	}

	private void PrepareStrategyForInvitations(SharingStrategy strategy, List<string> externalUserEmailAddressList, ArrayList resolvedEntities, SPUserCollection resolvedUsers, bool includeAnonymousEmail, string emailSubject, string emailBody, bool addToGroup, bool sendEmail, bool propagateAcl)
	{
		SPGroup group = null;
		SPRoleDefinition roleDef = null;
		bool includeAnonymousLink = false;
		string anonymousLink = null;
		if (SPMembersCanShareUtility.CanMembersShareWebs(TargetWeb) && SPMembersCanShareUtility.TryGetDefaultMemberGroup(TargetWeb, out var memberGroup))
		{
			strategy.State[SharingStrategy.GroupKey] = memberGroup;
		}
		SharingLinkInfo sharingLinkInfo = null;
		GetInvitationInfo(includeAnonymousEmail, addToGroup, out group, out roleDef, out includeAnonymousLink, out anonymousLink, out sharingLinkInfo);
		if (!string.IsNullOrEmpty(anonymousLink) && includeAnonymousLink)
		{
			strategy.State[SharingStrategy.AnonymousLinkKey] = anonymousLink;
		}
		strategy.PerformSharing = delegate
		{
			if (strategy is DocumentSharingStrategy && strategy.State.ContainsKey(SharingStrategy.AnonymousLinkKey) && strategy.State[SharingStrategy.AnonymousLinkKey] != null)
			{
				SPListItem actualItem = Securable as SPListItem;
				SPCachedItemEventProperties sPCachedItemEventProperties = new SPCachedItemEventProperties(actualItem)
				{
					List = m_list,
					Web = TargetWeb,
					AnonymousLink = strategy.State[SharingStrategy.AnonymousLinkKey].ToString(),
					RequestedBy = base.Web.CurrentUser,
					SharingLinkInfo = sharingLinkInfo,
					CanSendReminderIfEnabled = (externalUserEmailAddressList.Count == 1)
				};
				List<SPInvitationCreationResult> list = new List<SPInvitationCreationResult>();
				foreach (string externalUserEmailAddress in externalUserEmailAddressList)
				{
					SPInvitationCreationResult sPInvitationCreationResult = new SPInvitationCreationResult(succeeded: true, externalUserEmailAddress);
					sPCachedItemEventProperties.RequestedForEmail = externalUserEmailAddress;
					SPAccessRequestsOperationHandler.HandleInvitationCore(sPCachedItemEventProperties, isMessageUpdate: true);
					sPInvitationCreationResult.Succeeded = true;
					sPInvitationCreationResult.InvitationLink = ((!string.IsNullOrEmpty(sPCachedItemEventProperties.AnonymousLink)) ? new Uri(sPCachedItemEventProperties.AnonymousLink) : new Uri(string.Empty));
					list.Add(sPInvitationCreationResult);
				}
				strategy.State[SharingStrategy.InvitationResultKey] = list;
			}
			else
			{
				GetInvitationInfo(includeAnonymousEmail, addToGroup, out group, out roleDef, out includeAnonymousLink, out anonymousLink, out sharingLinkInfo);
				AddRequestOrInvitation(delegate(SPAccessRequestList targetAccessRequestList, SPUser reqBy, SPList listForInvite, SPListItem item)
				{
					IEnumerable<SPInvitationCreationResult> enumerable = targetAccessRequestList.AddPendingInvitation(TargetWeb, listForInvite, item, reqBy, externalUserEmailAddressList, group, roleDef, includeAnonymousLink, HasStandardRoles, emailSubject, emailBody, propagateAcl, null, sendEmail);
					strategy.State[SharingStrategy.InvitationResultKey] = enumerable;
					if (sendEmail && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PushOwnerNotification) && TargetWeb.WebTemplate == "SPSPERS" && reqBy.LoginName != null && !reqBy.LoginName.Equals(TargetWeb.Site.OwnerLoginName, StringComparison.OrdinalIgnoreCase))
					{
						List<SPInvitationCreationResult> list2 = enumerable.Where((SPInvitationCreationResult c) => c.Succeeded && !string.IsNullOrEmpty(c.Email)).ToList();
						if (list2 != null && list2.Count > 0)
						{
							ULS.SendTraceTag(23618135u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext::PrepareStrategyForInvitation: starting the PushOwnerNotification.");
							SPSharingEmailHelper.ExternalPushEmailNotification(TargetWeb, item, list2.Select((SPInvitationCreationResult c) => c.Email).ToList(), SPSharingEmailHelper.NotificationType.ExternalPush, reqBy);
						}
					}
				});
			}
		};
	}

	private static Uri GetUriWithAppendedEmail(Uri sourceUri, string emailAddress)
	{
		return SPUtility.AddQueryParameter(sourceUri, "email", emailAddress);
	}

	private void PrepareStrategyForGroupSharing(SharingStrategy strategy, SPGroup group, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUserCollection)
	{
		SPSharingHelper.PrepareStrategyForGroupSharing(strategy, group, userInfoList, groupList, resolvedUserCollection);
	}

	private void EnforceNoAdditionalManagePermissionsInScope()
	{
		SPSharingHelper.EnforceNoAdditionalManagePermissionsInScope();
	}

	private SPUserCollection InitResolvedUserCollection(List<string> userLoginsList, List<SPUserInfo> userInfoList)
	{
		ULS.SendTraceTag(24962900u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "InitResolvedUserCollection: Resolving users from site collection");
		SPUserCollection collectionCore = base.Web.SiteUsers.GetCollectionCore(userLoginsList.ToArray(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken);
		if (userInfoList != null)
		{
			foreach (SPUser item in collectionCore)
			{
				for (int i = 0; i < userInfoList.Count; i++)
				{
					if (userInfoList[i].LoginName.Equals(item.LoginName, StringComparison.OrdinalIgnoreCase))
					{
						userInfoList.RemoveAt(i);
						break;
					}
				}
			}
		}
		return collectionCore;
	}

	private SPUserCollection EnsureNewSiteUsersAndReInitResolvedUserCollection(SPWeb sharedObjectWeb, List<string> userLoginsList, List<SPUserInfo> userInfosToAdd, bool allowExternalUsers)
	{
		List<SPUserInfo> list = null;
		if (allowExternalUsers)
		{
			list = userInfosToAdd;
		}
		else
		{
			List<SPUserInfo> list2 = null;
			if (userInfosToAdd != null && userInfosToAdd.Count > 0)
			{
				list2 = userInfosToAdd.Where((SPUserInfo userinfo) => !userinfo.IsExternalUser).ToList();
			}
			list = list2;
		}
		if (list != null && list.Count > 0)
		{
			ULS.SendTraceTag(24962901u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "EnsureNewSiteUsersAndReInitResolvedUserCollection: Adding users to site collection");
			sharedObjectWeb.SiteUsers.AddCollection(list.ToArray());
		}
		ULS.SendTraceTag(24962902u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "EnsureNewSiteUsersAndReInitResolvedUserCollection: Resolving users from site collection");
		SPUserCollection collectionCore = sharedObjectWeb.SiteUsers.GetCollectionCore(userLoginsList.ToArray(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken);
		if (userInfosToAdd != null)
		{
			foreach (SPUser item in collectionCore)
			{
				for (int num = 0; num < userInfosToAdd.Count; num++)
				{
					if (userInfosToAdd[num].LoginName.Equals(item.LoginName, StringComparison.OrdinalIgnoreCase))
					{
						userInfosToAdd.RemoveAt(num);
						break;
					}
				}
			}
		}
		return collectionCore;
	}

	private SPUserCollection PreRedeemUsersOnShare(SharingLinkInfo sharingLinkInfo, List<string> userLoginsList, List<SPUserInfo> userInfoList, SPUserCollection resolvedUsers, bool allowExternalUsers, bool allowSiteUserAdditions)
	{
		bool allowUnsafeUpdates = base.Web.AllowUnsafeUpdates;
		try
		{
			base.Web.AllowUnsafeUpdates = true;
			SPSecurity.RunWithSystemSiteAndWeb(base.Web, delegate(SPSite systemSite, SPWeb systemWeb)
			{
				List<SPUserInfo> list = null;
				if (allowExternalUsers)
				{
					list = userInfoList.ToList();
				}
				else
				{
					List<SPUserInfo> list2 = null;
					if (userInfoList != null && userInfoList.Count > 0)
					{
						list2 = userInfoList.Where((SPUserInfo userinfo) => !userinfo.IsExternalUser).ToList();
					}
					list = list2;
				}
				if (list != null && list.Count > 0 && allowSiteUserAdditions)
				{
					ULS.SendTraceTag(24962903u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "PreRedeemUsersOnShare: Adding new users to site collection");
					resolvedUsers = EnsureNewSiteUsersAndReInitResolvedUserCollection(systemWeb, userLoginsList, list, allowExternalUsers);
				}
				SPUser[] array = null;
				if (resolvedUsers != null && resolvedUsers.Count != 0)
				{
					array = new SPUser[resolvedUsers.Count];
					((ICollection)resolvedUsers).CopyTo((Array)array, 0);
				}
				if (array != null)
				{
					array = ((!allowExternalUsers) ? array.Where((SPUser u) => !u.IsShareByEmailGuestUser && !u.IsShareByLinkGuestUser).ToArray() : array.Where((SPUser u) => !u.IsShareByLinkGuestUser).ToArray());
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
								ULS.SendTraceTag(20754506u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text);
								throw new InvalidOperationException(text);
							}
							ULS.SendTraceTag(24962904u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "PreRedeemUsersOnShare: Adding new users to sharing group");
							SPGroup byID = systemWeb.SiteGroups.GetByID(sharingGroupId);
							SPUserInfo[] addUsersInfo = new SPUserInfo[0];
							byID.Users.AddCollection(addUsersInfo, array);
							ULS.SendTraceTag(24962905u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "PreRedeemUsersOnShare: Adding new users to limited access system group");
							if (Securable is SPListItem item)
							{
								SPUserUtility.AddToLimitedAccessSystemGroup(systemWeb, item, array);
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20754507u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PreRedeemUsersOnShare: Could not add users to sharing group. Exception: {0}", ex);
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
					((ICollection)resolvedUsers).CopyTo((Array)array, 0);
				}
				if (array != null)
				{
					array = array.Where((SPUser u) => !u.IsShareByEmailGuestUser && !u.IsShareByLinkGuestUser).ToArray();
				}
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPSharingAsyncWork))
				{
					SPSharingAsyncWork sPSharingAsyncWork = new SPSharingAsyncWork(item);
					sPSharingAsyncWork.SharedWithTask = new SPSharedWithTask(array);
					sPSharingAsyncWork.QueueBackgroundWork();
				}
				else
				{
					SPPrincipal[] principals = array;
					List<string> newlyAddedLoginNames = null;
					SPFieldUserValueCollection sharedWithUsersFieldValue = SPSharedWithHelper.AddPrincipalsToSharedWithField(base.Web, item, principals, additivePermissions: true, out newlyAddedLoginNames);
					if (newlyAddedLoginNames != null && newlyAddedLoginNames.Count > 0)
					{
						SPSharedWithUserCacheHelper.AddToSharedWithUserCache(base.Web, item, sharedWithUsersFieldValue, newlyAddedLoginNames);
					}
				}
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20754508u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "AddUsersToSharedWithData: Could not add users to shared with data. Exception: {0}", ex);
				return;
			}
		}
		ULS.SendTraceTag(20754509u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "AddUsersToSharedWithData: Could not add users to shared with data due to null list item.");
	}

	private static void SendSharedWithInformation(SPListItem item, SPUserCollection resolvedUsers, bool allowExternalUserAccess)
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceEntryPointsKillSwitch, "1/16/2018", "CILItemReferenceEntryPointsKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_EntryPoints, SPOperationId.ItemReference_EntryPoints_ObjectSharingContext);
			try
			{
				SendSharedWithInformationInternal(item, resolvedUsers, allowExternalUserAccess);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23475934u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", ex);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				return;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SendSharedWithInformation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Sharing\\ObjectSharingContext.cs", 3082);
			}
		}
		try
		{
			SendSharedWithInformationInternal(item, resolvedUsers, allowExternalUserAccess);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(34997379u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", ex2);
		}
	}

	private static void SendSharedWithInformationInternal(SPListItem item, SPUserCollection resolvedUsers, bool allowExternalUserAccess)
	{
	}

	private void PrepareStrategyForCreatingSharingLink(SharingStrategy strategy, SPGroup group, SPRoleDefinition roleDef)
	{
		AnonymousLinkType anonymousLinkType = SPSharingByLinkHelper.GetAnonymousLinkTypeFromPermissionsRequested(TargetSecurable, group, roleDef, HasStandardRoles);
		if (anonymousLinkType != AnonymousLinkType.None)
		{
			strategy.EnableAnonymousLink = delegate
			{
				bool readWrite = anonymousLinkType == AnonymousLinkType.Edit;
				strategy.State[SharingStrategy.AnonymousLinkKey] = SPSharingByLinkHelper.EnsureSharingLink(TargetSecurable, readWrite);
			};
		}
	}

	private void PrepareArbitraryRolesStrategyForDocumentSharing(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUsers, bool includeAnonymousLink, bool propagateAcl)
	{
		EnforceNoAdditionalManagePermissionsInScope();
		SPRoleDefinitionBindingCollection roleBindings = GetRoleBindingsFromSelection();
		bool flag = false;
		if (IntendedForSharing && !includeAnonymousLink)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
			{
				flag = !SPSharingPermissionsHelper.NeedsExtraPermissions(Securable, base.Web, userInfoList, userList, groupList, roleBindings);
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
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Grant permissions on any securable object", TaggingUtilities.ReserveTag(7115212u), TaggingUtilities.ReserveTag(7115213u), TaggingUtilities.ReserveTag(7115214u));
			try
			{
				if (roleBindings != null && roleBindings.Count > 0)
				{
					List<UserSharingResult> list = new List<UserSharingResult>();
					List<DocumentSharingKnownPrincipal> list2 = new List<DocumentSharingKnownPrincipal>();
					SPRoleDefinition principalRoleDefinition = roleBindings[0];
					if (userInfoList.Count != 0)
					{
						foreach (SPUserInfo userInfo in userInfoList)
						{
							UserSharingResult userSharingResult = new UserSharingResult();
							SPRoleAssignment principalRoleAssignment = new SPRoleAssignment(userInfo.LoginName, userInfo.Email, userInfo.Name, userInfo.Notes);
							userSharingResult.DisplayName = userInfo.Name;
							userSharingResult.Email = userInfo.Email;
							userSharingResult.User = userInfo.LoginName;
							userSharingResult.IsUserKnown = true;
							list.Add(userSharingResult);
							list2.Add(new DocumentSharingKnownPrincipal(userInfo.LoginName, principalIsGroup: false, IntendedForSharing, principalRoleDefinition, principalRoleAssignment));
						}
					}
					if (userList.Count != 0)
					{
						SPUserCollection sPUserCollection = ((resolvedUsers == null) ? base.Web.SiteUsers.GetCollection(userList.ToArray()) : resolvedUsers);
						foreach (SPUser item in sPUserCollection)
						{
							SPRoleAssignment principalRoleAssignment2 = new SPRoleAssignment(item);
							UserSharingResult userSharingResult2 = new UserSharingResult();
							list2.Add(new DocumentSharingKnownPrincipal(item.LoginName, principalIsGroup: false, IntendedForSharing, principalRoleDefinition, principalRoleAssignment2));
							userSharingResult2.DisplayName = item.Name;
							userSharingResult2.Email = item.Email;
							userSharingResult2.User = item.LoginName;
							userSharingResult2.IsUserKnown = true;
							list.Add(userSharingResult2);
						}
					}
					if (groupList.Count != 0)
					{
						SPGroupCollection collection = base.Web.SiteGroups.GetCollection(groupList.ToArray());
						foreach (SPGroup item2 in collection)
						{
							SPRoleAssignment principalRoleAssignment3 = new SPRoleAssignment(item2);
							UserSharingResult userSharingResult3 = new UserSharingResult();
							list2.Add(new DocumentSharingKnownPrincipal(item2.LoginName, principalIsGroup: true, IntendedForSharing, principalRoleDefinition, principalRoleAssignment3));
							userSharingResult3.DisplayName = item2.Name;
							userSharingResult3.Email = item2.DistributionGroupEmail;
							userSharingResult3.User = item2.LoginName;
							userSharingResult3.IsUserKnown = true;
							list.Add(userSharingResult3);
						}
					}
					strategy.State[SharingStrategy.ShareResultKey] = list;
					SPSharingPermissionsHelper.GrantPermissionsBulk(base.Web, TargetSecurable, list2, resolvedUsers, additivePermissions: true, propagateAcl);
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				SharingMonitoringHelper.LogMonitoringFailure(sPReliabilityMonitor, ex);
				throw;
			}
		};
		if (includeAnonymousLink && roleBindings != null && roleBindings.Count > 0)
		{
			SPRoleDefinition roleDef = roleBindings[0];
			PrepareStrategyForCreatingSharingLink(strategy, null, roleDef);
		}
	}

	private SqmShareFileType GetShareFileType(string name)
	{
		string extension = Path.GetExtension(name);
		return extension.TrimStart('.').ToUpperInvariant() switch
		{
			"XLSX" => SqmShareFileType.XLSX, 
			"DOCX" => SqmShareFileType.DOCX, 
			"PPTX" => SqmShareFileType.PPTX, 
			"XLS" => SqmShareFileType.XLS, 
			"DOC" => SqmShareFileType.DOC, 
			"PPT" => SqmShareFileType.PPT, 
			"JPG" => SqmShareFileType.JPG, 
			"PNG" => SqmShareFileType.PNG, 
			"PDF" => SqmShareFileType.PDF, 
			"GIF" => SqmShareFileType.GIF, 
			_ => SqmShareFileType.Other, 
		};
	}

	private string GetMyPermissionsPageUrl()
	{
		return "MyPermissions.aspx";
	}

	private ObjectType TranslateUIModeToObjectType()
	{
		return base.UIMode switch
		{
			AclUIMode.WEB => ObjectType.WEB, 
			AclUIMode.LIST => ObjectType.LIST, 
			AclUIMode.GROUP => ObjectType.GROUP, 
			AclUIMode.DOCLIB => ObjectType.DOCLIB, 
			AclUIMode.DOCUMENT => ObjectType.DOCUMENT, 
			AclUIMode.FOLDER => ObjectType.FOLDER, 
			AclUIMode.LISTITEM => ObjectType.LISTITEM, 
			AclUIMode.DOCLIBFOLDER => ObjectType.DOCLIBFOLDER, 
			_ => ObjectType.GROUP, 
		};
	}

	internal bool CusValNoPermissionToInviteGroups_ServerValidate(ArrayList resolvedEntities)
	{
		bool result = true;
		if (AccessRequestMode)
		{
			result = !HasGroupInResolvedEntities(resolvedEntities);
		}
		return result;
	}

	internal bool CusValGroup_ServerValidate(bool addToGroup, string roleValue)
	{
		m_listitemValue = roleValue;
		if (TryGetSelectedGroup(addToGroup, out var selectedGroup))
		{
			return selectedGroup.CanCurrentUserEditMembership;
		}
		return true;
	}

	private void PrepareStandardRolesStrategyForDocumentSharing(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool sendWelcomeEmail, string emailBody, bool includeAnonymousLink, bool propagateAcl)
	{
		PrepareStandardRolesStrategyForDocumentSharing(strategy, userInfoList, null, groupList, resolvedUsers, new ArrayList(), sendWelcomeEmail, emailBody, includeAnonymousLink, propagateAcl);
	}

	private void PrepareStandardRolesStrategyForDocumentSharing(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUsers, ArrayList resolvedEntities, bool sendWelcomeEmail, string emailBody, bool includeAnonymousLink, bool propagateAcl)
	{
		strategy.PerformSharing = delegate
		{
			bool flag = SPContext.Current.Web != null && SPContext.Current.Web.WebTemplate == "SPSPERS";
			uint startTag;
			uint successTag;
			uint unexpectedFailureTag;
			string scenarioName;
			if (MembersCanShareMode)
			{
				if (flag)
				{
					startTag = TaggingUtilities.ReserveTag(7115215u);
					successTag = TaggingUtilities.ReserveTag(7115216u);
					unexpectedFailureTag = TaggingUtilities.ReserveTag(7115217u);
					scenarioName = "MySite - MembersCanShare documents and folders";
				}
				else
				{
					startTag = TaggingUtilities.ReserveTag(7115218u);
					successTag = TaggingUtilities.ReserveTag(7115219u);
					unexpectedFailureTag = TaggingUtilities.ReserveTag(7115220u);
					scenarioName = "MembersCanShare documents and folders";
				}
			}
			else if (flag)
			{
				startTag = TaggingUtilities.ReserveTag(7115221u);
				successTag = TaggingUtilities.ReserveTag(7115222u);
				unexpectedFailureTag = TaggingUtilities.ReserveTag(7115223u);
				scenarioName = "MySite - Full Control Share documents and folders";
			}
			else
			{
				startTag = TaggingUtilities.ReserveTag(7115224u);
				successTag = TaggingUtilities.ReserveTag(7115225u);
				unexpectedFailureTag = TaggingUtilities.ReserveTag(7115226u);
				scenarioName = "Full Control Share documents and folders";
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag);
			try
			{
				FindResourceUrlForItem(out var inItem, out var inList, out var inWeb, out var sqmShareFileType);
				Role role = Role.None;
				SqmSharePermissionLevel sqmShareLevel = SqmSharePermissionLevel.Other;
				GetSimpleRoleType(out role, out sqmShareLevel);
				if (includeAnonymousLink)
				{
					SPSecurableObject secObject = ((inItem != null) ? ((SPSecurableObject)inItem) : ((SPSecurableObject)inList));
					SharingLinkInfo sharingLinkInfo = null;
					Exception nonBlockingException = null;
					switch (role)
					{
					case Role.View:
						SPDocumentSharingManager.EnsureAnonymousLink(secObject, bReadWrite: false, out sharingLinkInfo, out nonBlockingException);
						break;
					case Role.Edit:
					case Role.Owner:
						SPDocumentSharingManager.EnsureAnonymousLink(secObject, bReadWrite: true, out sharingLinkInfo, out nonBlockingException);
						break;
					}
					if (sharingLinkInfo == null)
					{
						ULS.SendTraceTag(20977240u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext-UpdateDocumentSharingInfo: can not redeem internal users since secobject or sharing link is null.");
						if (nonBlockingException != null)
						{
							throw nonBlockingException;
						}
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ShareByLink_EnsureLinkFailed"))
						{
							Data = { 
							{
								(object)ShareFailureKey,
								(object)ShareFailure.SharingAnonymousLink
							} }
						};
					}
					ULS.SendTraceTag(20977239u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext-UpdateDocumentSharingInfo: start redeeming the internal users.");
					bool allowSiteUserAdditions = !SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(base.Web.CurrentUser);
					PreRedeemUsersOnShare(sharingLinkInfo, userList, userInfoList, resolvedUsers, allowExternalUsers: false, allowSiteUserAdditions);
					List<UserSharingResult> list = new List<UserSharingResult>();
					if (resolvedUsers.Count > 0 && sendWelcomeEmail)
					{
						ULS.SendTraceTag(20977241u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext: start sending email to resolved users.");
						if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail))
						{
							SPSharingHelper.SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, new List<int>(), emailBody, sharingLinkInfo);
						}
						else
						{
							SPSharingHelper.SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, new List<int>(), emailBody, sharingLinkInfo.Url);
						}
						foreach (SPUser resolvedUser in resolvedUsers)
						{
							list.Add(new UserSharingResult
							{
								User = resolvedUser.ID.ToString(),
								IsUserKnown = true,
								DisplayName = resolvedUser.Name,
								Email = resolvedUser.Email
							});
						}
					}
					strategy.State[SharingStrategy.ShareResultKey] = list;
				}
				else
				{
					List<UserRoleAssignment> list2 = new List<UserRoleAssignment>();
					foreach (SPUserInfo userInfo in userInfoList)
					{
						UserRoleAssignment item = new UserRoleAssignment(userInfo.LoginName, role);
						list2.Add(item);
					}
					if (resolvedUsers != null && resolvedUsers.Count > 0)
					{
						SPUserCollection sPUserCollection = resolvedUsers;
						foreach (SPUser item4 in sPUserCollection)
						{
							UserRoleAssignment item2 = new UserRoleAssignment(item4.LoginName, role);
							list2.Add(item2);
							if (string.IsNullOrEmpty(item4.Email) && item4.IsShareByEmailGuestUser)
							{
								foreach (PickerEntity resolvedEntity in resolvedEntities)
								{
									if (resolvedEntity.Key.Equals(item4.LoginName))
									{
										string text = resolvedEntity.EntityData[PeopleEditor.PeopleInfo.OtherMails] as string;
										if (!string.IsNullOrEmpty(text))
										{
											item4.Email = text;
											ULS.SendTraceTag(21362140u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext::PrepareStandardRolesStrategyForDocumentSharing: Updated Email with Other mail address for resolved external user '{0}' and othermail '{1}'.", resolvedEntity.Key, text);
										}
										else
										{
											ULS.SendTraceTag(21362141u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext::PrepareStandardRolesStrategyForDocumentSharing: Could not update with Other mail address for resolved external user {0}. It is empty.", resolvedEntity.Key);
										}
										break;
									}
								}
							}
						}
					}
					if (groupList.Count != 0)
					{
						SPGroupCollection collection = base.Web.SiteGroups.GetCollection(groupList.ToArray());
						foreach (SPGroup item5 in collection)
						{
							UserRoleAssignment item3 = new UserRoleAssignment(item5.LoginName, role);
							list2.Add(item3);
						}
					}
					int value = resolvedUsers.Count + groupList.Count + userInfoList.Count;
					SQM.AddTo3WideStream(SQMDP.DATAID_MYBRARYFILESHARING, (uint)sqmShareLevel, (uint)sqmShareFileType, (uint)value);
					List<UserSharingResult> value2 = UpdateDocumentSharingInfo(inWeb, inList, inItem, list2, IntendedForSharing, resolvedUsers, sendWelcomeEmail, emailBody, includeAnonymousLink, propagateAcl, recordActivity: false);
					strategy.State[SharingStrategy.ShareResultKey] = value2;
				}
				if (MembersCanShareMode)
				{
					AuditLogDocumentShareAction(groupList, userInfoList, resolvedUsers, role);
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				SharingMonitoringHelper.LogMonitoringFailure(sPReliabilityMonitor, ex);
				throw;
			}
		};
		strategy.SendResourceMail = delegate
		{
		};
	}

	private void FindResourceUrlForItem(out SPListItem inItem, out SPList inList, out SPWeb inWeb, out SqmShareFileType sqmShareFileType)
	{
		sqmShareFileType = SqmShareFileType.Other;
		switch (base.UIMode)
		{
		case AclUIMode.DOCLIB:
			inItem = null;
			inList = m_list;
			inWeb = inList.ParentWeb;
			sqmShareFileType = SqmShareFileType.Folder;
			break;
		case AclUIMode.DOCUMENT:
		case AclUIMode.FOLDER:
		case AclUIMode.LISTITEM:
		case AclUIMode.DOCLIBFOLDER:
			inItem = Securable as SPListItem;
			inList = inItem.ParentList;
			inWeb = inList.ParentWeb;
			if (inItem.Folder != null)
			{
				if (inItem.ProgId.Equals("SharePoint.DocumentSet", StringComparison.Ordinal))
				{
					sqmShareFileType = SqmShareFileType.Docset;
				}
				else
				{
					sqmShareFileType = SqmShareFileType.Folder;
				}
			}
			else if (inItem.File != null)
			{
				sqmShareFileType = GetShareFileType(inItem.File.Name);
			}
			break;
		default:
			throw new InvalidOperationException("PerformDocumentSharing can only be called for items in lists and libraries.");
		}
	}

	internal static void GetSimpleRoleType(out Role role, out SqmSharePermissionLevel sqmShareLevel, SPRoleDefinition roleDefinition)
	{
		int roleDefinitionIdFromWeb = SPDocumentSharingManager.GetRoleDefinitionIdFromWeb(roleDefinition.ParentWeb, Role.Edit);
		int roleDefinitionIdFromWeb2 = SPDocumentSharingManager.GetRoleDefinitionIdFromWeb(roleDefinition.ParentWeb, Role.View);
		role = Role.None;
		sqmShareLevel = SqmSharePermissionLevel.Other;
		if (roleDefinition.Id == roleDefinitionIdFromWeb2)
		{
			role = Role.View;
			sqmShareLevel = SqmSharePermissionLevel.ViewOnly;
			return;
		}
		if (roleDefinition.Id == roleDefinitionIdFromWeb)
		{
			role = Role.Edit;
			sqmShareLevel = SqmSharePermissionLevel.ViewAndEdit;
			return;
		}
		if (roleDefinition.Type == SPRoleType.Administrator)
		{
			role = Role.Owner;
			sqmShareLevel = SqmSharePermissionLevel.FullControl;
			return;
		}
		if (roleDefinition.Type == SPRoleType.Reviewer)
		{
			role = Role.Review;
			sqmShareLevel = SqmSharePermissionLevel.ViewAndReview;
			return;
		}
		throw new InvalidOperationException("PerformDocumentSharing can only be used with View, Review, Edit or Owner roles.");
	}

	private void GetSimpleRoleType(out Role role, out SqmSharePermissionLevel sqmShareLevel)
	{
		SPRoleDefinitionBindingCollection roleBindingsFromSelection = GetRoleBindingsFromSelection();
		SPRoleDefinition roleDefinition = null;
		if (roleBindingsFromSelection.Count > 0)
		{
			roleDefinition = roleBindingsFromSelection[0];
		}
		else
		{
			if (IsValidateRoleValueKSActive())
			{
				throw new InvalidOperationException("PerformDocumentSharing was called with no role definitions.");
			}
			ThrowInvalidPermissionLevelException();
		}
		role = Role.None;
		sqmShareLevel = SqmSharePermissionLevel.Other;
		GetSimpleRoleType(out role, out sqmShareLevel, roleDefinition);
	}

	private void AuditLogDocumentShareAction(List<string> groupList, List<SPUserInfo> userInfoList, SPUserCollection resolvedUsers, Role role)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPUserInfo userInfo in userInfoList)
		{
			stringBuilder.Append(userInfo.LoginName + ", ");
		}
		foreach (SPUser resolvedUser in resolvedUsers)
		{
			stringBuilder.Append(resolvedUser.LoginName + ", ");
		}
		foreach (string group in groupList)
		{
			stringBuilder.Append(group + ", ");
		}
		SPAudit.WriteAuditEvent(TargetWeb, TargetWeb.Url, AuditEventType, SPAuditEventType.SecGroupMemberAdd, "SHAREPOINT", "ACLINV.ASPX_MEMBERSCANSHARE", string.Format(CultureInfo.InvariantCulture, "<Sharer>{0}</Sharer><Sharees>{1}</Sharees><Role>{2}</Role>", new object[3] { TargetWeb.CurrentUser, stringBuilder, role }));
	}

	private List<UserSharingResult> UpdateDocumentSharingInfo(SPWeb inWeb, SPList inList, SPListItem inItem, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool sendWelcomeEmail, string emailBody, bool includeAnonymousLink, bool propagateAcl, bool recordActivity = true)
	{
		return SPDocumentSharingManager.UpdateDocumentSharingInfo(inWeb, inList, inItem, userRoleAssignments, validateExistingPermissions, resolvedUsers, additiveMode: true, sendWelcomeEmail, emailBody, includeAnonymousLink, propagateAcl, recordActivity);
	}

	private void ComputeNotificationScriptParameters(out string itemName, out string iconLocation)
	{
		itemName = m_cba.StrName;
		iconLocation = null;
		if (base.UIMode == AclUIMode.WEB)
		{
			if (Securable is SPWeb sPWeb)
			{
				iconLocation = (string.IsNullOrEmpty(sPWeb.SiteLogoUrl) ? sPWeb.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(sPWeb) + "/images/siteicon.png") : sPWeb.SiteLogoUrl);
			}
		}
		else
		{
			if ((base.UIMode != AclUIMode.DOCUMENT && base.UIMode != AclUIMode.DOCLIBFOLDER && !IsSharingListItem) || !(Securable is SPListItem { Web: var web, File: var file } sPListItem))
			{
				return;
			}
			if (file != null)
			{
				iconLocation = web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web) + "/images/" + file.IconUrl);
				return;
			}
			SPFolder folder = sPListItem.Folder;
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

	private SharingResult GetSharingResults(SharingStrategy strategy, bool hasInternalUsersOrGroups, bool hasExternalUsers, bool includeAnonymousLink, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUserCollection)
	{
		SharingResult sharingResult = new SharingResult();
		ComputeNotificationScriptParameters(out var itemName, out var iconLocation);
		sharingResult.IconUrl = iconLocation;
		sharingResult.Name = itemName;
		sharingResult.Url = m_cba.StrUrl;
		if (strategy.State.ContainsKey(SharingStrategy.InvitationResultKey))
		{
			sharingResult.InvitedUsers = strategy.State[SharingStrategy.InvitationResultKey] as List<SPInvitationCreationResult>;
		}
		if (strategy.State.ContainsKey(SharingStrategy.AccessRequestKey))
		{
			sharingResult.UsersWithAccessRequests = new SPSharingUserCollection(strategy.State[SharingStrategy.AccessRequestKey] as IEnumerable<SPUser>);
			sharingResult.StatusCode = SharingOperationStatusCode.AccessRequestsQueued;
		}
		List<UserSharingResult> uniquelyPermissionedUsers = new List<UserSharingResult>();
		if (strategy.State.ContainsKey(SharingStrategy.ShareResultKey))
		{
			uniquelyPermissionedUsers = strategy.State[SharingStrategy.ShareResultKey] as List<UserSharingResult>;
		}
		sharingResult.UniquelyPermissionedUsers = uniquelyPermissionedUsers;
		List<UserSharingResult> list = new List<UserSharingResult>();
		if (strategy.State.ContainsKey(SharingStrategy.UsersAddedToGroupKey))
		{
			if (strategy.State[SharingStrategy.UsersAddedToGroupKey] is SPUserCollection sPUserCollection)
			{
				foreach (SPUser item in sPUserCollection)
				{
					UserSharingResult userSharingResult = new UserSharingResult();
					userSharingResult.DisplayName = item.Name;
					userSharingResult.Status = true;
					userSharingResult.IsUserKnown = true;
					userSharingResult.Email = item.Email;
					userSharingResult.User = item.LoginName;
					list.Add(userSharingResult);
				}
				if (strategy.State.ContainsKey(SharingStrategy.GroupKey))
				{
					sharingResult.GroupUsersAddedTo = strategy.State[SharingStrategy.GroupKey] as SPGroup;
				}
			}
			if (userInfoList != null)
			{
				foreach (SPUserInfo userInfo in userInfoList)
				{
					UserSharingResult userSharingResult2 = new UserSharingResult();
					userSharingResult2.DisplayName = userInfo.Name;
					userSharingResult2.Email = userInfo.Email;
					userSharingResult2.Status = true;
					userSharingResult2.IsUserKnown = true;
					list.Add(userSharingResult2);
				}
			}
			sharingResult.UsersAddedToGroup = list;
		}
		sharingResult.UniquelyPermissionedUsers = uniquelyPermissionedUsers;
		if (groupList.Count != 0)
		{
			SPGroupCollection collection = base.Web.SiteGroups.GetCollection(groupList.ToArray());
			sharingResult.GroupsSharedWith = collection;
		}
		return sharingResult;
	}

	protected internal void SendResourceIsAvailableNotification(ArrayList pickerEntities, SPUserCollection resolvedUsers, List<int> userIdNotificationExclusionList, string subject, string message, string anonymousLink, bool addToGroup)
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			SPSharingHelper.SendResourceIsAvailableNotification(pickerEntities, resolvedUsers, userIdNotificationExclusionList, message, anonymousLink);
			return;
		}
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PickerEntity pickerEntity in pickerEntities)
		{
			AddToMailToList(list, pickerEntity);
		}
		if (list.Count == 0)
		{
			ULS.SendTraceTag(7115227u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ObjectSharingContext::SendResourceIsAvailableNotification was called with mailToList.Count == 0. This could mean that the users may not have been correctly resolved.Aborting sending email since I cannot find any users.");
			return;
		}
		subject = subject.Trim();
		message = message.Trim();
		if (!TryGetSelectedGroup(addToGroup, out var selectedGroup))
		{
			stringBuilder.Append(m_cba.StrMailBody);
			stringBuilder.Append("<br />");
			stringBuilder.Append("<br />");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(message));
		}
		else
		{
			string text = TargetWeb.Url + "/" + SPUtility.GetLayoutsFolder(base.SharingInputs.Web.Site) + "/people.aspx?MembershipGroupId=" + SPHttpUtility.UrlKeyValueEncode(selectedGroup.ID.ToString(CultureInfo.InvariantCulture));
			string valueToEncode = string.Empty;
			SPListItem itemById = base.Web.SiteUserInfoList.GetItemById(selectedGroup.ID);
			SPFieldMultiLineText sPFieldMultiLineText = (SPFieldMultiLineText)base.Web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
			object obj = itemById[sPFieldMultiLineText.InternalName];
			string text2 = SPHttpUtility.ConvertSimpleHtmlToText((string)obj, -1);
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				valueToEncode = "\n" + SPResource.GetString("ACLAddGroupBodyDesc", text2);
			}
			string text3 = string.Empty;
			if (!string.IsNullOrEmpty(selectedGroup.DistributionGroupEmail))
			{
				text3 = "\n" + SPResource.GetString("ACLAddGroupBodyDLEmail", SPHttpUtility.HtmlEncode(selectedGroup.DistributionGroupEmail));
			}
			stringBuilder.Append(SPResource.GetString("ACLAddGroupBody", SPHttpUtility.HtmlEncode(selectedGroup.Name), SPHttpUtility.HtmlEncode(base.Web.CurrentUser.Name), SPHttpUtility.HtmlEncode(base.Web.CurrentUser.LoginName), SPHttpUtility.HtmlEncode(valueToEncode), SPHttpUtility.HtmlEncode(message), "<a href=\"" + SPHttpUtility.UrlPathEncode(TargetWeb.Url, allowHashParameter: true, encodeUnicodeCharacters: false) + "\">" + SPHttpUtility.HtmlEncode(TargetWeb.Url) + "</a>", text3, "<a href=\"" + SPHttpUtility.UrlPathEncode(text, allowHashParameter: true, encodeUnicodeCharacters: false) + "\">" + SPHttpUtility.HtmlEncode(text) + "</a>"));
		}
		stringBuilder.Replace("\n", "<br />");
		stringBuilder.Append("<br />");
		stringBuilder.Append("<br />");
		foreach (string item in list)
		{
			if (!SPUtility.SendEmail(TargetWeb, fAppendHtmlTag: true, fHtmlEncode: false, item, subject, stringBuilder.ToString(), appendFooter: true))
			{
				throw new SPException(SPResource.GetString("AclEmailErr"));
			}
		}
	}

	private void AddToMailToList(List<string> mailToList, PickerEntity entity)
	{
		if (PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(entity))
		{
			return;
		}
		if (!entity.EntityData.ContainsKey(PeopleEditor.PeopleInfo.SPGroupId))
		{
			SPUser byLoginNoThrow = TargetWeb.Users.GetByLoginNoThrow(entity.Key);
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
			ULS.SendTraceTag(7115230u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ObjectSharingContext::AddToMailToList User entity with id {0} has NO email address associated. Cannot add the user to the resolved users list to send emails to.", entity.EntityLookupId);
		}
		else
		{
			if (!(entity.EntityData[PeopleEditor.PeopleInfo.SPGroupId] is string s))
			{
				return;
			}
			SPGroup byID = TargetWeb.SiteGroups.GetByID(int.Parse(s, CultureInfo.InvariantCulture));
			foreach (SPUser user in byID.Users)
			{
				if (!string.IsNullOrEmpty(user.Email))
				{
					mailToList.Add(user.Email);
					continue;
				}
				ULS.SendTraceTag(7115231u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ObjectSharingContext::AddToMailToList user entity with id {0} has NO email address associated. Cannot add the user to the resolved users list to send emails to.", entity.EntityLookupId);
			}
		}
	}

	private void HandleNoAclEmailOnlySharing(List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUsers, ArrayList resolvedEntities, string emailSubject, string emailBody)
	{
		SPBasePermissions sPBasePermissions;
		if (base.UIMode == AclUIMode.WEB)
		{
			sPBasePermissions = SPBasePermissions.ViewPages;
		}
		else
		{
			if (base.UIMode != AclUIMode.DOCUMENT && base.UIMode != AclUIMode.DOCLIBFOLDER && !IsSharingListItem)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "ObjectSharingContext.HandleNoAclEmailOnlySharing() Cannot share when the object being shared is {0}", new object[1] { base.UIMode });
				ULS.SendTraceTag(7639586u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
				throw new InvalidOperationException(SPResource.GetString("MembersCanShareStrategyException"));
			}
			sPBasePermissions = SPBasePermissions.ViewListItems;
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
		{
			foreach (SPUser resolvedUser in resolvedUsers)
			{
				bool flag = false;
				if (!((!SPKillSwitch.IsActivated(PermissionsCheckShareNoAclKSId, "03/08/2018", "PermissionsCheckShareNoAcl")) ? SPSharingPermissionsHelper.DoesUserHavePermissions(resolvedUser, Securable, sPBasePermissions) : ((Securable.GetUserEffectivePermissionsOptimized(resolvedUser) & sPBasePermissions) == sPBasePermissions)))
				{
					ULS.SendTraceTag(7639587u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ObjectSharingContext.HandleNoAclEmailOnlySharing() Cannot share link to user {0} becuase user does not have {1} permission to view the object.");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientNotEnoughPermission", resolvedUser.LoginName), -2130575137);
				}
				ULS.SendTraceTag(7639616u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext.HandleNoAclEmailOnlySharing() Can share to User {0} as user has {1} permission to view the object.");
			}
		}
		if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail))
		{
			SPSharingHelper.SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, (List<int>)null, emailBody, (SharingLinkInfo)null);
		}
		else
		{
			SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, null, emailSubject, emailBody, null, addToGroup: false);
		}
	}

	private ShareMode HandleResolvedUsersOrGroups(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUsers, ArrayList resolvedEntities, bool sendWelcomeEmailChecked, string emailSubject, string emailBody, bool includeAnonymousLink, bool addToGroup, bool propagateAcl)
	{
		ShareMode result = ShareMode.None;
		List<int> userIdNotificationExclusionList = null;
		if (MembersCanShareMode)
		{
			result = ShareMode.MembersCanShare;
			PrepareStrategyForMembersCanShare(strategy, userInfoList, groupList, resolvedUsers, includeAnonymousLink, sendWelcomeEmailChecked, emailBody, propagateAcl);
			ULS.SendTraceTag(7115232u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Sharing strategy used: PrepareStrategyForMembersCanShare ");
		}
		else if (AccessRequestMode)
		{
			result = ShareMode.AccessRequest;
			userIdNotificationExclusionList = new List<int>();
			PrepareStrategyForAccessRequests(strategy, resolvedUsers, userInfoList, sendWelcomeEmailChecked, emailSubject, emailBody, userIdNotificationExclusionList);
			ULS.SendTraceTag(7115233u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Sharing strategy used: PrepareStrategyForAccessRequests ");
		}
		else
		{
			SPGroup selectedGroup = null;
			if (TryGetSelectedGroup(addToGroup, out selectedGroup))
			{
				if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(base.Web.CurrentUser) && !SPPreventExternalUsersFromResharingUtility.CanExternalUserEditGroupMembers(base.Web, base.Web.CurrentUser, selectedGroup, base.Web.Site.SiteSubscription))
				{
					throw new SPException(SPResource.GetString("AccessDenied"), -2130575132);
				}
				result = ShareMode.AddToGroup;
				PrepareStrategyForGroupSharing(strategy, selectedGroup, userInfoList, groupList, resolvedUsers);
				ULS.SendTraceTag(7115234u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Sharing strategy used: PrepareStrategyForGroupSharing ");
			}
			else if (CanGrantPermission)
			{
				result = ShareMode.GrantPermissions;
				if (UseStandardRoles && IsStandardRole(SelectedItemValue))
				{
					PrepareStandardRolesStrategyForDocumentSharing(strategy, userInfoList, userList, groupList, resolvedUsers, resolvedEntities, sendWelcomeEmailChecked, emailBody, includeAnonymousLink, propagateAcl);
					ULS.SendTraceTag(7115235u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Sharing strategy used: PrepareStandardRolesStrategyForDocumentSharing ");
				}
				else
				{
					PrepareArbitraryRolesStrategyForDocumentSharing(strategy, userInfoList, userList, groupList, resolvedUsers, includeAnonymousLink, propagateAcl);
					ULS.SendTraceTag(7115264u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Sharing strategy used: PrepareArbitraryRolesStrategyForDocumentSharing ");
				}
			}
			else if (!SPKillSwitch.IsActivated(ThrowViewerSharesARDisabledKSId, "09/28/2017", "ThrowViewerSharesARDisabledKSId"))
			{
				ULS.SendTraceTag(24962446u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Aclinv::HandleResolvedUsersOrGroups() - Caller doesn't have enough permission to call share object.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoPermissionMessage"), -2130575137);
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
					ULS.SendTraceTag(24241181u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ObjectSharingContext::HandleResolvedUsersOrGroups() - Calling SendResourceIsAvailableNotification");
					LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(24241182u), ULSTraceLevel.Medium, "ObjectSharingContext::HandleResolvedUsersOrGroups:", " before SendResourceIsAvailableNotification()", null, null, null, null, resolvedUsers);
					SPSharingHelper.SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, userIdNotificationExclusionList, emailBody, (SharingLinkInfo)null);
					LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(24241183u), ULSTraceLevel.Medium, "ObjectSharingContext::HandleResolvedUsersOrGroups:", " after SendResourceIsAvailableNotification()", null, null, null, null, resolvedUsers);
				}
				else
				{
					ULS.SendTraceTag(7115265u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::HandleResolvedUsersOrGroups() - Calling SendResourceIsAvailableNotification");
					LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7639617u), ULSTraceLevel.Medium, "ObjectSharingContext::HandleResolvedUsersOrGroups:", " before SendResourceIsAvailableNotification()", null, null, null, null, resolvedUsers);
					SendResourceIsAvailableNotification(resolvedEntities, resolvedUsers, userIdNotificationExclusionList, emailSubject, emailBody, text, addToGroup);
					LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7639618u), ULSTraceLevel.Medium, "ObjectSharingContext::HandleResolvedUsersOrGroups:", " after SendResourceIsAvailableNotification()", null, null, null, null, resolvedUsers);
				}
			};
		}
		strategy.IsDeferred = false;
		strategy.ForInternalUsers = true;
		SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, delegate
		{
			strategy.Share();
		});
		return result;
	}

	private void PrepareStrategyForMembersCanShare(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool includeAnonymousLink, bool sendWelcomeEmailChecked, string emailBody, bool propagateAcl)
	{
		SPSharingHelper.PrepareStrategyForMembersCanShare(strategy, PrepareStandardRolesStrategyForDocumentSharing, userInfoList, groupList, resolvedUsers, includeAnonymousLink, sendWelcomeEmailChecked, emailBody, propagateAcl);
	}

	private void HandleExternalUsers(SharingStrategy strategy, List<string> externalUsersList, ArrayList resolvedEntities, SPUserCollection resolvedUsers, bool includeAnonymousLink, string emailSubject, string emailBody, bool addToGroup, bool sendEmail, bool propagateAcl)
	{
		PrepareStrategyForInvitations(strategy, externalUsersList, resolvedEntities, resolvedUsers, includeAnonymousLink, emailSubject, emailBody, addToGroup, sendEmail, propagateAcl);
		strategy.IsDeferred = false;
		strategy.ForInternalUsers = false;
		SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, delegate
		{
			strategy.Share();
		});
	}

	private void LogUserListEmailAddressesTag(uint tagID, ULSTraceLevel logLevel, string prependMsg, string appendMsg, List<string> userList, List<string> groupList, List<string> externalUsersList, List<SPUserInfo> userInfoList, SPUserCollection resolvedUsers)
	{
		if (!ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
		{
			return;
		}
		if (userList != null)
		{
			ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_General, logLevel, "{0} Internal user email addresses{1}: {2}", prependMsg, appendMsg, string.Join(";", userList.ToArray()));
		}
		if (groupList != null)
		{
			ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_General, logLevel, "{0} Group email addresses{1}: {2}", prependMsg, appendMsg, string.Join(";", groupList.ToArray()));
		}
		if (externalUsersList != null)
		{
			ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_General, logLevel, "{0} External email addresses{1}: {2}", prependMsg, appendMsg, string.Join(";", externalUsersList.ToArray()));
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (userInfoList != null)
		{
			foreach (SPUserInfo userInfo in userInfoList)
			{
				stringBuilder.Append(userInfo.Email + ";");
			}
			ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_General, logLevel, "{0} SPUserInfo email addresses{1}: {2}", prependMsg, appendMsg, stringBuilder.ToString());
		}
		if (resolvedUsers == null)
		{
			return;
		}
		foreach (SPUser resolvedUser in resolvedUsers)
		{
			if (SPUnifiedGroup.IsUnifiedGroup(resolvedUser))
			{
				SPReliabilityMonitorBase.WriteUsageTag(7886994u, "Share with UnifiedGroup attempt");
			}
			stringBuilder.Append(resolvedUser.Email + ";");
		}
		ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_General, logLevel, "{0} Resolved users email addresses{1}: {2}", prependMsg, appendMsg, stringBuilder.ToString());
	}

	internal SharingResult Share(ArrayList resolvedEntities, bool sendEmail, bool includeAnonymousLink, string emailSubject, string emailBody, string roleValue, bool propagateAcl)
	{
		if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && !SPPreventExternalUsersFromResharingUtility.CanUserShareSecurable(Securable))
		{
			ULS.SendTraceTag(19732057u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ObjectSharingContext::Share(): External Users with no Manage Permissions are not allowed to reshare.");
			throw new SPException(SPResource.GetString("AccessDenied"), -2130575132);
		}
		if (MembersCanShareMode && IsRole(roleValue, 1073741829))
		{
			ULS.SendTraceTag(20771414u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext::Share(): Member trying to share with full control. RoleValue = {0}", roleValue);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoPermissionMessage"), -2130575137);
		}
		SPSharingUtility.ValidatePeoplePickerEntitiesAreResolved(resolvedEntities);
		SPSharingUtility.ValidatePeoplePickerInputEmailAddresses(resolvedEntities, sendEmail);
		SelectedItemValue = roleValue;
		ShareMode shareMode = ShareMode.None;
		List<string> userLoginsList = null;
		List<string> groupList = null;
		List<string> externalUsersList = null;
		List<SPUserInfo> userInfoList = null;
		SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities(resolvedEntities, out userLoginsList, out groupList, out externalUsersList, out userInfoList);
		bool flag = false;
		if (SPSharingUtility.IsExistingGuestSharingValidationFlightEnabled())
		{
			flag = SPSharingUtility.HasExistingGuestUsers(userInfoList);
			ULS.SendTraceTag(22358235u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext::Share(): Resolved users have existing guest users?{0}.", flag);
			if (flag)
			{
				ValidateExternalSharingIsAllowed(existingGuestUser: true);
			}
		}
		bool flag2 = externalUsersList != null && externalUsersList.Count > 0;
		if (flag2)
		{
			SPUserEngagement.WriteLog("ShareExternalEmailCount", new Dictionary<string, object> { { "ExternalEmailCount", externalUsersList.Count } });
			if (SPSharingUtility.IsExistingGuestSharingValidationFlightEnabled())
			{
				ValidateExternalSharingIsAllowed(existingGuestUser: false);
			}
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle))
			{
				ULS.SendTraceTag(36487569u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.Share: validating external sharing throttle limit");
				SPSharingUtility.ValidateExternalSharingThrottleSettings(externalUsersList.Count, SiteSubscriptionSharingSettings);
			}
		}
		LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7115266u), ULSTraceLevel.Medium, "ObjectSharingContext::BtnOK_Click:", " after SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities()", userLoginsList, groupList, externalUsersList, userInfoList, null);
		bool flag3 = false;
		SPUserCollection sPUserCollection = InitResolvedUserCollection(userLoginsList, userInfoList);
		bool flag4 = SPSharingUtility.ShouldAllowEveryoneClaim();
		bool flag5 = SPSharingUtility.ShouldAllowEveryoneExceptExternalUsersClaim();
		bool flag6 = SPSharingUtility.ShouldAllowAllUsersClaim();
		if (!flag4 || !flag5 || !flag6)
		{
			if (sPUserCollection != null)
			{
				foreach (SPUser item2 in sPUserCollection)
				{
					if (!SPSharingUtility.IsClaimAllowed(item2.LoginName, flag4, flag5, flag6))
					{
						throw SPSharingUtility.CreateClaimNotAllowedException(item2.Name);
					}
					if (item2.IsEmailAuthenticationGuestUser)
					{
						flag3 = true;
					}
				}
			}
			if (userInfoList != null)
			{
				foreach (SPUserInfo item3 in userInfoList)
				{
					if (!SPSharingUtility.IsClaimAllowed(item3.LoginName, flag4, flag5, flag6))
					{
						throw SPSharingUtility.CreateClaimNotAllowedException(item3.Name);
					}
				}
			}
		}
		LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7115267u), ULSTraceLevel.Medium, "ObjectSharingContext::BtnOK_Click:", " after InitResolvedUserCollection()", userLoginsList, null, null, userInfoList, sPUserCollection);
		bool flag7 = (userLoginsList != null && userLoginsList.Count > 0) || (groupList != null && groupList.Count > 0) || (userInfoList != null && userInfoList.Count > 0);
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CheckInvitationEmailBodyLimit) && emailBody != null && SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(emailBody.Trim(), allowHtmlTags: false).Length > 500)
		{
			throw new SPException(SPResource.GetString("SharingDialogEmailBodyTooLongMessage", 500), -2130575133);
		}
		SharingStrategy sharingStrategy = SharingStrategy.EstablishStrategy(Securable, TranslateUIModeToObjectType(), null, null, null, null, null, UseStandardRoles);
		if (includeAnonymousLink)
		{
			sharingStrategy.State[SharingStrategy.AnonymousLinkKey] = null;
		}
		if (propagateAcl && base.UIMode == AclUIMode.WEB)
		{
			ULS.SendTraceTag(19944611u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ObjectSharingContext::Share(): Trying to share Web with propagateAcl = true, setting it to false.");
			SPReliabilityMonitorBase.WriteUsageTag(19944640u, "Share Web with propagateAcl =  true");
			propagateAcl = false;
		}
		if (flag7)
		{
			try
			{
				shareMode = HandleResolvedUsersOrGroups(sharingStrategy, userInfoList, userLoginsList, groupList, sPUserCollection, resolvedEntities, sendEmail, emailSubject, emailBody, includeAnonymousLink, AddToGroup, propagateAcl);
			}
			catch (Exception ex)
			{
				if (ex.HResult == -2147352566)
				{
					string resourceString = GetResourceString("aclinv_ErrorMsg_TooManySubscopes");
					ULS.SendTraceTag(7115268u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ObjectSharingContext::Share(): Sharing dialog - {0} - {1}.", resourceString, ex.Message);
				}
				throw;
			}
		}
		if (flag2 || (flag3 && SPSharingUtility.IsEmailAuthenticationGuestUsersEnabled()))
		{
			if (!SPSharingUtility.IsExistingGuestSharingValidationFlightEnabled() && !ShareByEmailEnabled)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser"), -2130575132);
			}
			ULS.SendTraceTag(33645645u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext::Share - NewExternalEmailSendCount:[{0}]", externalUsersList.Count());
			HandleExternalUsers(sharingStrategy, externalUsersList, resolvedEntities, sPUserCollection, includeAnonymousLink, emailSubject, emailBody, AddToGroup, sendEmail, propagateAcl);
		}
		SharingResult sharingResults = GetSharingResults(sharingStrategy, flag7, flag2, includeAnonymousLink, userInfoList, userLoginsList, groupList, sPUserCollection);
		sharingResults.NumberOfUsers = userLoginsList?.Count ?? 0;
		sharingResults.NumberOfGroups = groupList?.Count ?? 0;
		sharingResults.NumberOfExternalUsers = (flag2 ? externalUsersList.Count : 0);
		sharingResults.ShareMode = shareMode;
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle) && sharingResults.NumberOfExternalUsers > 0)
		{
			int num = 0;
			foreach (SPInvitationCreationResult invitedUser in sharingResults.InvitedUsers)
			{
				if (invitedUser.Succeeded)
				{
					num++;
				}
			}
			SPAggregateResourceTally.ChargeCurrent(SPResourceKind.ExternalSharingInvitationEmails, num);
			ULS.SendTraceTag(36487570u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.Share: {0} new invited external users counted.", num);
		}
		if (Securable is SPListItem && sendEmail && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LogShareObjectToActivities))
		{
			ULS.SendTraceTag(24383962u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.Share: Logging SharingResults to Activities Table");
			List<string> list = new List<string>();
			if (sharingResults.InvitedUsers != null)
			{
				foreach (SPInvitationCreationResult invitedUser2 in sharingResults.InvitedUsers)
				{
					if (invitedUser2.Succeeded)
					{
						list.Add(invitedUser2.Email);
					}
				}
			}
			List<SPUser> list2 = new List<SPUser>();
			if (sPUserCollection != null)
			{
				foreach (SPUser item4 in sPUserCollection)
				{
					list2.Add(item4);
				}
			}
			SharingActivityType sharingType = ((shareMode == ShareMode.AccessRequest) ? SharingActivityType.AccessRequest : SharingActivityType.ShareObject);
			SPActivityObject activityObj = SPActivityObjectFactory.CreateSPSharingActivityObject(Securable as SPListItem, list2, list, sharingType);
			SPActivityController.ProcessActivity(activityObj);
		}
		return sharingResults;
	}

	internal void RemoveAllGuestLinksIfExists()
	{
		SPSharingByLinkHelper.RemoveAllLinksIfExists(Securable, removeCompanyLinks: false);
	}

	internal SharingResult Unshare()
	{
		SharingResult sharingResult = new SharingResult();
		if (!SPObjectSharingInformation.CanUnshareSecurableObject(Securable))
		{
			sharingResult.StatusCode = SharingOperationStatusCode.AccessDenied;
			return sharingResult;
		}
		SPListItem sPListItem = Securable as SPListItem;
		sPListItem.BreakRoleInheritance(copyRoleAssignments: true);
		SPSharingByLinkHelper.RemoveAllLinksIfExists(Securable, removeCompanyLinks: true);
		_ = string.Empty;
		if (IsSharingListItem)
		{
			SPUrlUtility.CombineUrl(sPListItem.Web.Url, sPListItem.Url);
		}
		else
		{
			_ = sPListItem.File.FullUrl;
		}
		List<SPPrincipal> list = new List<SPPrincipal>();
		List<UserRoleAssignment> list2 = new List<UserRoleAssignment>();
		foreach (SPRoleAssignment roleAssignment in sPListItem.RoleAssignments)
		{
			if (!HasManagePermissions(roleAssignment))
			{
				SPPrincipal member = roleAssignment.Member;
				list.Add(member);
				list2.Add(new UserRoleAssignment(member.LoginName, Role.None));
			}
		}
		if (list2.Count > 0)
		{
			SPDocumentSharingManager.UpdateDocumentSharingInfo(sPListItem.Web, sPListItem.ParentList, sPListItem, list2, validateExistingPermissions: false, null, additiveMode: false, sendServerManagedNotification: false, null, includeAnonymousLinksInNotification: false, propagateAcl: false);
			SPSharedWithHelper.RemovePrincipalsFromSharedWithField(base.Web, Securable, list);
		}
		sharingResult.StatusCode = SharingOperationStatusCode.CompletedSuccessfully;
		return sharingResult;
	}

	private bool HasManagePermissions(SPRoleAssignment roleAssignment)
	{
		foreach (SPRoleDefinition roleDefinitionBinding in roleAssignment.RoleDefinitionBindings)
		{
			if ((roleDefinitionBinding.BasePermissions & SPBasePermissions.ManagePermissions) != 0)
			{
				return true;
			}
		}
		return false;
	}

	internal SharingResult ShareNoAcl(ArrayList resolvedEntities, string emailSubject, string emailBody)
	{
		SPSharingUtility.ValidatePeoplePickerEntitiesAreResolved(resolvedEntities);
		SPSharingUtility.ValidatePeoplePickerInputEmailAddresses(resolvedEntities, validateForSendingEmail: true);
		List<string> userLoginsList = null;
		List<string> groupList = null;
		List<string> externalUsersList = null;
		List<SPUserInfo> userInfoList = null;
		SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities(resolvedEntities, out userLoginsList, out groupList, out externalUsersList, out userInfoList);
		LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7639619u), ULSTraceLevel.Medium, "ObjectSharingContext::ShareNoAcl:", " after SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities()", userLoginsList, groupList, externalUsersList, userInfoList, null);
		SPUserCollection sPUserCollection = InitResolvedUserCollection(userLoginsList, userInfoList);
		LogUserListEmailAddressesTag(TaggingUtilities.ReserveTag(7639620u), ULSTraceLevel.Medium, "ObjectSharingContext::ShareNoAcl:", " after InitResolvedUserCollection()", userLoginsList, null, null, userInfoList, sPUserCollection);
		bool flag = (userLoginsList != null && userLoginsList.Count > 0) || (groupList != null && groupList.Count > 0) || (userInfoList != null && userInfoList.Count > 0);
		bool flag2 = externalUsersList != null && externalUsersList.Count > 0;
		if (flag)
		{
			HandleNoAclEmailOnlySharing(userInfoList, userLoginsList, groupList, sPUserCollection, resolvedEntities, emailSubject, emailBody);
		}
		if (flag2)
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser");
			ULS.SendTraceTag(7639621u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
			throw new InvalidOperationException(text);
		}
		SharingResult sharingResult = new SharingResult();
		List<UserSharingResult> list = new List<UserSharingResult>();
		foreach (SPUser item2 in sPUserCollection)
		{
			UserSharingResult userSharingResult = new UserSharingResult();
			userSharingResult.DisplayName = item2.Name;
			userSharingResult.Email = item2.Email;
			userSharingResult.User = item2.LoginName;
			userSharingResult.IsUserKnown = true;
			list.Add(userSharingResult);
		}
		sharingResult.UniquelyPermissionedUsers = list;
		if (Securable is SPListItem && sPUserCollection != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LogShareObjectToActivities))
		{
			ULS.SendTraceTag(24383963u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.ShareNoAcl: Logging SharingResults to Activities Table");
			List<SPUser> list2 = new List<SPUser>();
			foreach (SPUser item3 in sPUserCollection)
			{
				list2.Add(item3);
			}
			SPActivityObject activityObj = SPActivityObjectFactory.CreateSPSharingActivityObject(Securable as SPListItem, list2, null, SharingActivityType.ShareObject);
			SPActivityController.ProcessActivity(activityObj);
		}
		return sharingResult;
	}

	[PoundPercentUnsafe(Message = "Use GetDisplayInfo(SPSecurableObject) instead", AlternateNotImplemented = true, ID = "79661465-ea59-4d18-b752-c4e503bc8557")]
	internal static ObjectSharingContext GetDisplayInfo(HttpContext context, string url, int groupId, bool isMobileView)
	{
		ObjectSharingContext objectSharingContext = new ObjectSharingContext(SharingInput.CreateSharingInput(context, url, groupId, useSimplifiedRoles: false));
		objectSharingContext.ProcessOnLoad();
		objectSharingContext.Initialize();
		return objectSharingContext;
	}

	internal SharingLinkInfo ShareLink(SPShareSettings settings, ArrayList resolvedEntities, bool createLinkIfMissing, bool sendEmail, string message)
	{
		if (!(Securable is SPListItem sPListItem))
		{
			ULS.SendTraceTag(21096577u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink was called with a securable object that is not an SPListItem");
			InvalidOperationException ex = new InvalidOperationException();
			ex.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.ListItemNotFound.ToString());
			throw ex;
		}
		ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(sPListItem);
		if (iSPShareableByLinkObject == null)
		{
			ULS.SendTraceTag(21096578u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink was called with an SPListItem that is not an ISPShareableByLinkObject.");
			InvalidOperationException ex2 = new InvalidOperationException();
			ex2.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.ListItemNotShareableByLink.ToString());
			throw ex2;
		}
		List<string> userLoginsList = null;
		List<string> groupList = null;
		List<string> externalUsersList = null;
		List<SPUserInfo> userInfoList = null;
		SPUserCollection resolvedUsers = null;
		bool flag = settings.AllowAnonymousAccess || settings.AllowExternalUserAccess;
		bool flag2 = !SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(base.Web.CurrentUser);
		if (resolvedEntities != null && resolvedEntities.Count > 0)
		{
			SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities(resolvedEntities, out userLoginsList, out groupList, out externalUsersList, out userInfoList);
			bool flag3 = SPSharingUtility.HasExistingGuestUsers(userInfoList);
			bool flag4 = externalUsersList != null && externalUsersList.Count > 0;
			if (flag4)
			{
				SPUserEngagement.WriteLog("ShareLinkExternalEmailCount", new Dictionary<string, object> { { "ExternalEmailCount", externalUsersList.Count } });
			}
			if ((flag3 || flag4) && !flag)
			{
				ULS.SendTraceTag(23634275u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called method with unvalidated email addresses and link type is set to Organization.");
				string message2 = SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser");
				InvalidOperationException ex3 = new InvalidOperationException(message2);
				ex3.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.ExternalInviteeNotAllowed.ToString());
				throw ex3;
			}
			bool allowEditing = settings.ShareKind == SharingLinkKind.OrganizationEdit || settings.ShareKind == SharingLinkKind.AnonymousEdit || (settings.ShareKind == SharingLinkKind.Flexible && (settings.RoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems);
			if (!SPShareByLinkImplementation.IsShareableByLink(iSPShareableByLinkObject, allowEditing, settings.AllowAnonymousAccess, settings.AllowExternalUserAccess, settings.RestrictShareMembership, out var failureReason))
			{
				ULS.SendTraceTag(24962906u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called method on object that is not shareable by link.");
				InvalidOperationException ex4 = new InvalidOperationException();
				ex4.Data.Add("ShareByLinkFailureReason", failureReason.ToString());
				throw ex4;
			}
			resolvedUsers = InitResolvedUserCollection(userLoginsList, userInfoList);
			if (!flag)
			{
				foreach (SPUser item2 in resolvedUsers)
				{
					if (item2.IsShareByEmailGuestUser)
					{
						ULS.SendTraceTag(23634304u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called method with external users that already exist in the site collection and link type set to Organization.");
						string message3 = SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser");
						InvalidOperationException ex5 = new InvalidOperationException(message3);
						ex5.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.ExternalInviteeNotAllowed.ToString());
						throw ex5;
					}
				}
			}
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && !SPPreventExternalUsersFromResharingUtility.CanUserShareSecurable(Securable))
			{
				ULS.SendTraceTag(24962907u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext::ShareLink(): External Users with no Manage Permissions are not allowed to reshare.");
				string message4 = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied");
				InvalidOperationException ex6 = new InvalidOperationException(message4);
				ex6.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions.ToString());
				throw ex6;
			}
			if (SPSharingUtility.IsExistingGuestSharingValidationFlightEnabled())
			{
				ULS.SendTraceTag(24962908u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext::ShareLink(): Resolved users have existing guest users is {0}.", flag3);
				if (flag3)
				{
					ValidateExternalSharingIsAllowed(existingGuestUser: true);
				}
			}
			if (flag4 && SPSharingUtility.IsExistingGuestSharingValidationFlightEnabled())
			{
				ValidateExternalSharingIsAllowed(existingGuestUser: false);
			}
			SPSharingUtility.ValidatePeoplePickerEntitiesAreResolved(resolvedEntities);
			SPSharingUtility.ValidatePeoplePickerInputEmailAddresses(resolvedEntities, sendEmail);
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle) && (settings.ShareKind == SharingLinkKind.AnonymousView || settings.ShareKind == SharingLinkKind.AnonymousEdit) && sendEmail && externalUsersList != null && externalUsersList.Count > 0)
			{
				ULS.SendTraceTag(36487571u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.ShareLink: validating external sharing throttle limit");
				SPSharingUtility.ValidateExternalSharingThrottleSettings(externalUsersList.Count, SiteSubscriptionSharingSettings);
			}
			if (flag2)
			{
				SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, delegate
				{
					resolvedUsers = EnsureNewSiteUsersAndReInitResolvedUserCollection(base.Web, userLoginsList, userInfoList, settings.AllowExternalUserAccess);
				});
			}
			int invitedBy = ((settings.CurrentUser != null) ? settings.CurrentUser.ID : 0);
			DateTime utcNow = DateTime.UtcNow;
			settings.Invitees = new List<Invitee>();
			foreach (SPUser item3 in resolvedUsers)
			{
				if (item3.IsDomainGroup)
				{
					settings.Invitees.Add(new GroupInvitee
					{
						PrincipalId = item3.ID,
						InvitedBy = invitedBy,
						InvitedOn = utcNow
					});
				}
				else
				{
					settings.Invitees.Add(new UserInvitee
					{
						PrincipalId = item3.ID,
						IsShareByEmailGuest = item3.IsShareByEmailGuestUser,
						InvitedBy = invitedBy,
						InvitedOn = utcNow
					});
				}
			}
			foreach (string item4 in externalUsersList)
			{
				settings.Invitees.Add(new EmailInvitee
				{
					EmailAddress = item4.Trim().ToUpperInvariant(),
					InvitedBy = invitedBy,
					InvitedOn = utcNow
				});
			}
		}
		if (settings.InviteesToRemove != null && settings.Invitees != null && settings.InviteesToRemove.Count > 0)
		{
			foreach (Invitee item5 in settings.InviteesToRemove)
			{
				if (SPKillSwitch.IsActivated(PreventInviteesToRemoveFromBeingPreRedeemedKillswitchId, "3/30/2018", "Sharing_PreventInviteesToRemoveFromBeingPreRedeemed"))
				{
					settings.Invitees.Remove(item5);
				}
				else if (settings.Invitees.Contains(item5))
				{
					ULS.SendTraceTag(36741213u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ObjectSharingContext.ShareLink: cannot both add and remove the same invitee in a single ShareLink event");
					throw new InvalidOperationException();
				}
			}
		}
		SharingLinkInfo sharingLinkInfo = null;
		string text;
		if (SPKillSwitch.IsActivated(SPShareByLinkImplementation.MoveGettingExistingShareIntoImplementationWhenCreatingLinkKillswitchId, "3/21/2018", "Sharing_MoveGettingExistingShareIntoImplementationWhenCreatingLink"))
		{
			if (settings.ShareKind != SharingLinkKind.Flexible || (settings.ShareId.HasValue && settings.ShareId != Guid.Empty))
			{
				sharingLinkInfo = iSPShareableByLinkObject.GetSharingLink(settings.ShareKind, settings.ShareId, null);
			}
			text = ((sharingLinkInfo != null) ? sharingLinkInfo.Url : string.Empty);
			if (createLinkIfMissing)
			{
				if (!string.IsNullOrWhiteSpace(text) && sharingLinkInfo != null && sharingLinkInfo.IsActive)
				{
					DateTime? expirationDateTime = sharingLinkInfo.ExpirationDateTime;
					DateTime? expirationDateTime2 = settings.ExpirationDateTime;
					if (expirationDateTime.HasValue == expirationDateTime2.HasValue && (!expirationDateTime.HasValue || !(expirationDateTime.GetValueOrDefault() != expirationDateTime2.GetValueOrDefault())) && !settings.UpdatePassword && settings.ShareKind != SharingLinkKind.Flexible)
					{
						goto IL_08cc;
					}
				}
				if (sharingLinkInfo != null && sharingLinkInfo.ShareId != Guid.Empty)
				{
					settings.ShareId = sharingLinkInfo.ShareId;
				}
				EnsureLink(settings, out sharingLinkInfo);
				text = sharingLinkInfo?.Url;
			}
		}
		else
		{
			if (!createLinkIfMissing)
			{
				sharingLinkInfo = iSPShareableByLinkObject.GetSharingLink(settings.ShareKind, settings.ShareId, null);
			}
			else
			{
				EnsureLink(settings, out sharingLinkInfo);
			}
			text = sharingLinkInfo?.Url;
		}
		goto IL_08cc;
		IL_08cc:
		SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-BeginResolveEntities2");
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(21096579u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: The specified sharing link kind doesn't exist or couldn't be created. SharingLinkKind = [{0}]. createLinkIfMissing = [{1}].", settings.ShareKind, createLinkIfMissing);
			throw new InvalidOperationException();
		}
		if (resolvedEntities != null && resolvedEntities.Count == 1 && (groupList == null || groupList.Count == 0) && !string.IsNullOrWhiteSpace(text) && sharingLinkInfo != null && sharingLinkInfo.LinkKind == SharingLinkKind.Flexible && sharingLinkInfo.RestrictedShareMembership)
		{
			string text2 = string.Empty;
			PickerEntity pickerEntity = (PickerEntity)resolvedEntities[0];
			if (externalUsersList != null && externalUsersList.Count == 1)
			{
				text2 = externalUsersList[0];
			}
			else if (pickerEntity.EntityData != null && !string.IsNullOrEmpty((string)pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email]) && (SPKillSwitch.IsActivated(PreventAppendingEmailToPSLForGroupKillSwitchId, "2/16/2018", "Sharing_PreventAppendingEmailToPSLForGroup") || pickerEntity.EntityType != "SecGroup"))
			{
				text2 = (string)pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email];
			}
			if (!string.IsNullOrEmpty(text2))
			{
				Uri sourceUri = new Uri(text);
				Uri uriWithAppendedEmail = GetUriWithAppendedEmail(sourceUri, text2);
				text = (sharingLinkInfo.Url = uriWithAppendedEmail.AbsoluteUri);
			}
		}
		SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-AfterResolveEntities2");
		if (resolvedEntities != null && resolvedEntities.Count > 0)
		{
			string clickThroughId = string.Empty;
			if (!SPKillSwitch.IsActivated(ClickThroughIDShorteningKillSwitchId, "12-8-2017", "ClickThroughID shortening") && sendEmail)
			{
				clickThroughId = SPShareByLinkHelper.GenerateClickThroughId();
			}
			resolvedUsers = PreRedeemUsersOnShare(sharingLinkInfo, userLoginsList, userInfoList, resolvedUsers, settings.AllowExternalUserAccess, flag2);
			SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-AfterPreRedeemUsers");
			AddUsersToSharedWithData(sPListItem, resolvedUsers, settings.AllowExternalUserAccess);
			SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-AfterSWD2");
			if (sendEmail)
			{
				if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail) && sharingLinkInfo != null)
				{
					if (!SPKillSwitch.IsActivated(ClickThroughIDShorteningKillSwitchId, "12-8-2017", "ClickThroughID shortening"))
					{
						SPSharingHelper.SendResourceLink(resolvedEntities, resolvedUsers, externalUsersList, message, sharingLinkInfo, clickThroughId);
					}
					else
					{
						SPSharingHelper.SendResourceLink(resolvedEntities, resolvedUsers, externalUsersList, message, sharingLinkInfo);
					}
				}
				else
				{
					SPSharingHelper.SendResourceLink(resolvedEntities, resolvedUsers, externalUsersList, message, text);
				}
				SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-AfterSendEmail2");
			}
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle) && (settings.ShareKind == SharingLinkKind.AnonymousView || settings.ShareKind == SharingLinkKind.AnonymousEdit) && sendEmail && externalUsersList != null && externalUsersList.Count > 0)
			{
				SPAggregateResourceTally.ChargeCurrent(SPResourceKind.ExternalSharingInvitationEmails, externalUsersList.Count);
				ULS.SendTraceTag(36487572u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.ShareLink: {0} new external users counted for anonymous link.", externalUsersList.Count);
			}
		}
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LogShareLinkToActivities))
		{
			List<SPUser> list = new List<SPUser>();
			if (resolvedUsers != null)
			{
				foreach (SPUser item6 in resolvedUsers)
				{
					list.Add(item6);
				}
			}
			ULS.SendTraceTag(24383964u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ObjectSharingContext.ShareLink: Logging ShareLink to Activities Table. InternalUsersCount: {0}; ExternalUsersCount: {1}", list.Count, externalUsersList?.Count ?? 0);
			SPActivityObject activityObj = SPActivityObjectFactory.CreateSPSharingActivityObject(sPListItem, list, externalUsersList, SharingActivityType.ShareLink, sharingLinkInfo.ShareId);
			SPActivityController.ProcessActivity(activityObj);
			SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-OSCShareLink-AfterRecordSharingActivity2");
		}
		return sharingLinkInfo;
	}

	private void ValidateExternalSharingIsAllowed(bool existingGuestUser)
	{
		if (existingGuestUser)
		{
			if (!ShareByEmailToExistingGuestEnabled)
			{
				ULS.SendTraceTag(22358236u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ObjectSharingContext.ValidateExternalSharingIsAllowed: ShareByEmailToExistingGuestEnabled is false.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser"), -2130575132);
			}
		}
		else if (!ShareByEmailEnabled)
		{
			ULS.SendTraceTag(22358237u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ObjectSharingContext.ValidateExternalSharingIsAllowed: ShareByEmailEnabled is false.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser"), -2130575132);
		}
	}

	private static bool IsStandardRole(string roleValue)
	{
		if (TryGetRoleId(roleValue, out var roleId))
		{
			if (roleId != 1073741829 && roleId != 1073741827)
			{
				return roleId == 1073741826;
			}
			return true;
		}
		return false;
	}

	private static bool TryGetRoleId(string roleValue, out int roleId)
	{
		roleId = 0;
		if (string.IsNullOrWhiteSpace(roleValue) || !roleValue.StartsWith("role:", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string s = roleValue.Substring("role:".Length);
		return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out roleId);
	}

	private static bool IsRole(string roleValue, int roleIdToCompare)
	{
		if (TryGetRoleId(roleValue, out var roleId))
		{
			return roleId == roleIdToCompare;
		}
		return false;
	}

	private bool IsRoleTypeLookup(string roleValue, out string roleName)
	{
		bool result = false;
		roleName = null;
		if (!string.IsNullOrWhiteSpace(roleValue) && roleValue.StartsWith("roletype:", StringComparison.OrdinalIgnoreCase))
		{
			roleName = roleValue.Substring("roletype:".Length);
			result = true;
		}
		return result;
	}

	private SPRoleDefinition GetRoleDefFromType(string roleType)
	{
		SPRoleDefinition result = null;
		if (!string.IsNullOrWhiteSpace(roleType))
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
			{
				if (roleType.Equals(SPRoleType.Reviewer.ToString(), StringComparison.InvariantCultureIgnoreCase))
				{
					SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(TargetWeb);
					result = standardRoleDefinitions.EnsureReviewer();
				}
			}
		}
		return result;
	}

	private void ThrowInvalidPermissionLevelException()
	{
		ULS.SendTraceTag(36508175u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ObjectSharingContext::Share(): Invalid role value. RoleValue = {0}", SelectedItemValue);
		InvalidOperationException ex = new InvalidOperationException(SPResource.GetString("ShareInvalidPermissionLevel"));
		ex.Data.Add(ShareFailureKey, ShareFailure.InvalidPermissionLevel);
		throw ex;
	}

	private static bool IsValidateRoleValueKSActive()
	{
		return SPKillSwitch.IsActivated(ValidateRoleValueKSId, "03/12/2018", "ValidateRoleValue");
	}
}
