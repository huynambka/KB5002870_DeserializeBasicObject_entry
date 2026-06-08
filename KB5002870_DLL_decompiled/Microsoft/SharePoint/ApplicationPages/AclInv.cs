using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AclInv : CBaseAclPage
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

	private enum SqmSharePermissionLevel
	{
		ViewOnly,
		ViewAndEdit,
		FullControl,
		Other
	}

	private delegate void AddRequestOrInviteCallback(SPAccessRequestList targetAccessRequestList, SPUser reqBy, SPList list, SPListItem item);

	private const string strTabToShow = "tts";

	private const string strCommand = "command";

	private const string strReadWrite = "readwrite";

	private const string strReadWriteTrue = "TRUE";

	private const string strDisableLinkCommand = "DISABLELINK";

	private const string strCreateLinkCommand = "CREATELINK";

	private const string strForSharing = "forSharing";

	private const int MAX_EMAIL_SUBJECT_TEXT = 255;

	private const int MAX_CUSTOM_EMAIL_TEXT = 512;

	private const string INHERITINGSITELINK_FORMAT = "<a href=\"{0}\" target=\"_blank\" title=\"{1}\" id=\"inheritingSiteLink\">{1}</a>";

	private const string DDLGROUPGROUPPREFIX = "group:";

	private const string DDLGROUPROLEPREFIX = "role:";

	private const int MAX_SHARED_USER_DISPLAY = 3;

	private const int MAX_SHARED_USER_COUNT = 10;

	protected Label lblRolesError;

	protected PeopleEditor userPicker;

	protected ClientPeoplePicker peoplePicker;

	protected InputFormTextBox txtEmailBody;

	protected InputFormTextBox txtEmailSubject;

	protected InputFormCheckBox chkSendEmail;

	protected CheckBox chkSendEmailv15;

	protected InputFormSection ifsSendEmail;

	protected PlaceHolder PanelSendEmail;

	protected PlaceHolder PanelEmailBody;

	protected PlaceHolder PanelRequireSignIn;

	protected CheckBox chkRequireSignIn;

	protected DropDownList DdlGroup;

	protected RadioButton RadAddToRole;

	protected RadioButton RadAddToGroup;

	protected HtmlGenericControl SharingDialogCore;

	protected HtmlGenericControl GetLinksDialogCore;

	protected HtmlGenericControl SharedWithDlgCore;

	protected PlaceHolder PanelShowHideMoreOptions;

	protected PlaceHolder PanelViewGroupPerm;

	protected PlaceHolder PanelCannotAddUserToRoleNoPerm;

	protected PlaceHolder PanelCannotAddUserToRoleInheritedPerm;

	protected InputFormSection IfsGivePermissions;

	protected PlaceHolder PanelGivePermissions;

	protected Label Label_Aclinv_PageDesc;

	protected HtmlGenericControl WelcomeAreaFormSection;

	protected HtmlGenericControl divWelcomeMessage;

	protected InputFormCheckBoxListValidator ValCblRoles;

	protected PlaceHolder PanelPictureLibraryNote;

	protected PlaceHolder PanelSimplifiedRoleSelector;

	protected DropDownList DdlSimplifiedRoles;

	protected HtmlTableCell tabsTD;

	protected HtmlTableCell tabCenter;

	protected HtmlGenericControl lnkShrItem;

	protected HtmlGenericControl lnkSharedWithDlgItem;

	protected HtmlGenericControl lnkGetLnkItem;

	protected Panel sharingDialogMainContentRegion;

	protected HtmlGenericControl mainAclinv;

	protected CustomValidator CusValNoPermissionToInviteGroups;

	protected RequiredFieldValidator ReqValJustification;

	protected RequiredFieldValidator ReqValGroup;

	protected CustomValidator CusValGroup;

	protected RequiredFieldValidator ReqValEmailSubject;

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

	private SPSharingHelper m_sharingHelper;

	private bool? intendedForSharing;

	private bool? canShareTargetSecurable;

	private bool? shouldShowLockdownSharingPage;

	internal override SPSecurableObject Securable => base.Securable;

	public override RequestResources RequestResources
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			RequestResources requestResources = ((UnsecuredLayoutsPageBase)this).RequestResources;
			return (RequestResources)(requestResources | 2 | 1);
		}
	}

	protected override SPBasePermissions RightsRequired => LayoutsPageBase.DefaultLayoutsRights;

	protected override bool SupportsReadOnlySite => false;

	public override string PageToRedirectOnCancel
	{
		get
		{
			string text = (AccessRequestMode ? GetMyPermissionsPageUrl() : GetUsersPage("user.aspx"));
			return SPHttpUtility.UrlPathDecode(text, true);
		}
	}

	private SPAuditItemType AuditEventType
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SPSharingHelper.AuditEventType;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			SPSharingHelper.AuditEventType = value;
		}
	}

	private int GroupId => SPSharingHelper.GroupId;

	private bool HasStandardRoles
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Invalid comparison between Unknown and I4
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Invalid comparison between Unknown and I4
			bool result = false;
			if (IntendedForSharing && !AccessRequestMode && ((int)m_auim == 4 || (int)m_auim == 7) && SPUtility.IsCompatibilityLevel15Up)
			{
				result = StandardRoles.HasStandardRoles;
			}
			return result;
		}
	}

	private SPSharingHelper SPSharingHelper
	{
		get
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			if (m_sharingHelper == null)
			{
				m_sharingHelper = new SPSharingHelper(m_auim, Securable, ((Page)(object)this).Request, ((UnsecuredLayoutsPageBase)this).Web, true);
			}
			return m_sharingHelper;
		}
	}

	private bool MembersCanShareMode => SPSharingHelper.MembersCanShareMode;

	private bool AccessRequestMode
	{
		get
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Invalid comparison between Unknown and I4
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Invalid comparison between Unknown and I4
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Invalid comparison between Unknown and I4
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Invalid comparison between Unknown and I4
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Invalid comparison between Unknown and I4
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Invalid comparison between Unknown and I4
			SPSecurableObject securable = Securable;
			SPListItem val = (SPListItem)(object)((securable is SPListItem) ? securable : null);
			SPSecurableObject securable2 = Securable;
			SPList val2 = (SPList)(object)((securable2 is SPList) ? securable2 : null);
			if (SPUtility.IsCompatibilityLevel15Up && !MembersCanShareMode && TargetWeb.Site.WebApplication.RequestAccessEnabled && TargetWeb.RequestAccessEnabled && !AddToGroupMode && !CanGrantPermission)
			{
				if ((int)m_auim != 0 && (((int)m_auim != 6 && (int)m_auim != 4 && (int)m_auim != 5 && (int)m_auim != 7) || val == null || !val.ParentList.RequestAccessEnabled))
				{
					if (((int)m_auim == 1 || (int)m_auim == 3) && val2 != null)
					{
						return val2.RequestAccessEnabled;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	private bool AddToGroupMode => SPSharingHelper.AddToGroupMode;

	private bool ShouldHideGroups
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			if (!MembersCanShareMode && !AccessRequestMode)
			{
				if (CanAssignUniquePermissions)
				{
					return (int)m_auim != 0;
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

	private bool IntendedForSharing
	{
		get
		{
			if (!intendedForSharing.HasValue)
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "forSharing");
				if (!string.IsNullOrWhiteSpace(value) && "1".Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					if (AddToGroupMode)
					{
						ULS.SendTraceTag(5891351u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Should not send GroupId and forSharing in the same request.  ForSharing will be ignored.");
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

	private bool CanShareTargetSecurable
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			if (!canShareTargetSecurable.HasValue)
			{
				canShareTargetSecurable = !SPUtility.IsCompatibilityLevel15Up || ((int)m_auim != 7 && (int)m_auim != 4) || SPObjectSharingInformation.CanShareSecurableObject(TargetSecurable);
			}
			return canShareTargetSecurable.Value;
		}
	}

	private bool ShouldShowLockdownSharingPage
	{
		get
		{
			if (!shouldShowLockdownSharingPage.HasValue)
			{
				int num = SPRequestParameterUtility.TryGetValue<int>(((Page)(object)this).Request, "tts");
				shouldShowLockdownSharingPage = (!SPUtility.IsCompatibilityLevel15Up || num == 0) && IntendedForSharing && !CanShareTargetSecurable;
			}
			return shouldShowLockdownSharingPage.Value;
		}
	}

	private bool ShareByEmailEnabled => m_shareByEmailEnabled;

	private bool ShareByLinkEnabled => m_shareByLinkEnabled;

	protected bool ShareByLinkUIEnabled => m_shareByLinkUIEnabled;

	private SPSecurableObject TargetSecurable => SPSharingHelper.TargetSecurable;

	private string TargetObjectTitle
	{
		get
		{
			if (m_TargetObjectTitle == null)
			{
				if (AddToGroupMode)
				{
					m_TargetObjectTitle = ((UnsecuredLayoutsPageBase)this).Web.Title;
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
						m_referencedGroups = ((SPSecurableObject)TargetWeb).RoleAssignments.Groups;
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

	private ListItem DropdownSelectedItem => HasStandardRoles ? DdlSimplifiedRoles.SelectedItem : DdlGroup.SelectedItem;

	protected bool CanGrantPermission => SPSharingHelper.CanGrantPermission;

	protected bool CanSendLink
	{
		get
		{
			bool result = false;
			try
			{
				result = ShareByLinkUIEnabled && ShareByLinkEnabled && m_cba.CanManageSharingLink && Securable.DoesUserHavePermissions((SPBasePermissions)33554432) && !m_cba.IrmEnabled;
			}
			catch (ArgumentException)
			{
			}
			return result;
		}
	}

	protected bool CanCreateOrDestroyLink
	{
		get
		{
			if (ShareByLinkEnabled && (Securable.DoesUserHavePermissions((SPBasePermissions)33554432) || MembersCanShareMode))
			{
				return !m_cba.IrmEnabled;
			}
			return false;
		}
	}

	protected bool CanPickerAcceptAnyEmail
	{
		get
		{
			if (Securable.DoesUserHavePermissions((SPBasePermissions)33554432) || MembersCanShareMode)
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

	public bool AclPageAccessRequestMode()
	{
		return AccessRequestMode;
	}

	public string AclPageAddToGroupModeName()
	{
		string text = null;
		if (AddToGroupMode)
		{
			text = GetAddToGroupModeName();
		}
		return SPHttpUtility.HtmlEncode(text);
	}

	public string AclPageInheritingWebLink()
	{
		string text = null;
		if (FirstUniqueSecurableIfDistinctFromSecurable != null)
		{
			bool flag = false;
			ComputeUniqueSecurableUrlAndTitle(FirstUniqueSecurableIfDistinctFromSecurable, out var url, out var title);
			text = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\" target=\"_blank\" title=\"{1}\" id=\"inheritingSiteLink\">{1}</a>", new object[2]
			{
				SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(url, flag)),
				SPHttpUtility.HtmlEncode(title)
			});
		}
		return SPHttpUtility.NoEncode(text);
	}

	public bool AclPagePermissionsOnlyMode()
	{
		if (!AddToGroupMode)
		{
			return ShouldHideGroups;
		}
		return true;
	}

	public void AclPageTitle()
	{
		string text;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			if (ShouldShowLockdownSharingPage)
			{
				text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("aclinv_LockdownMode_PageTitle", new object[0]));
			}
			else
			{
				string strName = m_cba.StrName;
				text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("aclinv_PageTitleFormat", new object[1] { strName }));
			}
		}
		else
		{
			text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("aclinv_pagetitle", new object[0]));
		}
		SPHttpUtility.NoEncode((object)text, ((Page)(object)this).Response.Output);
	}

	public string AclPageWebLink()
	{
		return SPHttpUtility.NoEncode(m_cba.StrWebUrl);
	}

	public string AclPageItemName()
	{
		return SPHttpUtility.NoEncode(m_cba.StrName);
	}

	public string AclPageItemID()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if ((int)m_auim == 4 || (int)m_auim == 7 || (int)m_auim == 6 || (int)m_auim == 5)
		{
			return SPHttpUtility.UrlPathEncode(((CAclItem)m_cba).StrItemID, false);
		}
		return string.Empty;
	}

	public string AclPageListID()
	{
		string result = "";
		if (m_list != null)
		{
			if (m_cba is CAclList cAclList)
			{
				result = SPHttpUtility.UrlPathEncode(cAclList.StrListID, false);
			}
			else if (m_cba is CAclItem cAclItem)
			{
				result = SPHttpUtility.UrlPathEncode(cAclItem.StrListID, false);
			}
		}
		return result;
	}

	public bool AclPageCanManageLink()
	{
		return SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<bool>(MembersCanShareMode, (Func<bool>)(() => TargetSecurable.DoesUserHavePermissions((SPBasePermissions)33554432)));
	}

	public string AclPageSharingInformation()
	{
		return SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<string>(MembersCanShareMode, (Func<string>)delegate
		{
			if (IntendedForSharing)
			{
				SPObjectSharingInformation objectSharingInformation = SPObjectSharingInformation.GetObjectSharingInformation(TargetSecurable, true, false, true, true, false, false, false);
				return SerializeSharingInfoToJson(objectSharingInformation);
			}
			return string.Empty;
		});
	}

	public string AclPageUserDisp()
	{
		return ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "/userdisp.aspx");
	}

	public bool AclShowExternalSharingWarning()
	{
		return SPCollaborationTypesHelper.GetShowExternalSharingWarningOnFarm();
	}

	public bool IsMobileView()
	{
		if (!string.IsNullOrWhiteSpace(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "objURL")))
		{
			return true;
		}
		return false;
	}

	protected override void SetupExternalSharingMembers()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if (m_list != null)
		{
			if ((int)m_auim == 4 || (int)m_auim == 7)
			{
				SPSite site = m_list.ParentWeb.Site;
				m_shareByLinkEnabled = (int)m_auim == 4 && site.ShareByLinkEnabled;
				m_shareByLinkUIEnabled = m_shareByLinkEnabled && SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site);
				m_shareByEmailEnabled = site.ShareByEmailEnabled;
			}
		}
		else if ((int)m_auim == 0)
		{
			m_shareByLinkEnabled = false;
			m_shareByEmailEnabled = ((UnsecuredLayoutsPageBase)this).Web.Site.ShareByEmailEnabled;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			if (ShouldShowLockdownSharingPage)
			{
				return;
			}
			SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "GroupRoleDefinitionNamesLines", GetGroupRoleDefinitionNamesLines());
			SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "GroupNameLines", GetGroupNameLines());
			SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "RoleDefinitionNameLines", GetRoleDefinitionNameLines());
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DLPSharingTips))
			{
				ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "sharing.js", false);
			}
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPGroup item in (SPBaseCollection)ReferencedGroups)
			{
				SPGroup val = item;
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ACLAddGroupSubject", new object[2]
				{
					((SPPrincipal)val).Name,
					((UnsecuredLayoutsPageBase)this).Web.Title
				})));
				stringBuilder.Append("\"");
			}
			SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "AddToGroupEmailSubjectLines", stringBuilder.ToString());
			stringBuilder.Clear();
			stringBuilder.AppendFormat("\"{0}\"", SPHttpUtility.EcmaScriptStringLiteralEncode(m_cba.StrMailSubject));
			SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "AddToRoleEmailSubjectLines", stringBuilder.ToString());
		}
		ScriptLink.RegisterOnDemand((Control)(object)this, ((Control)(object)this).Page, "inplview", "inplview.js", false);
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void InitPage()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Invalid comparison between Unknown and I4
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Invalid comparison between Unknown and I4
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Invalid comparison between Unknown and I4
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			userPicker.SelectionSet = (AddToGroupMode ? "User,SecGroup" : "User,SecGroup,SPGroup");
			userPicker.AcceptAnyEmailAddresses = CanPickerAcceptAnyEmail;
		}
		else
		{
			if (MembersCanShareMode)
			{
				ULS.SendTraceTag(5891339u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)200, "Aclinv::InitPage(): Sharing dialog - MembersCanShare mode detected.");
				if ((int)m_auim == 0)
				{
					AuditEventType = (SPAuditItemType)6;
				}
				else
				{
					AuditEventType = (SPAuditItemType)1;
				}
			}
			peoplePicker.PrincipalAccountType = (AddToGroupMode ? "User,SecGroup" : "User,SecGroup,SPGroup");
			peoplePicker.AllowEmailAddresses = CanPickerAcceptAnyEmail;
		}
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		bool isEmailServerSet = SPUtility.IsEmailServerSet(TargetWeb);
		if (SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<bool>(MembersCanShareMode, (Func<bool>)(() => ((int)m_auim == 4 || (int)m_auim == 7) && !CanGrantPermission && (!isEmailServerSet || !AccessRequestMode))))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ACLAccessRequestOff", new object[0]));
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			InitRoleArea();
		}
		bool flag = InitDdlGroup();
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			bool flag2 = flag && (int)m_auim == 0;
			RadAddToGroup.Enabled = flag;
			RadAddToRole.Checked = !flag2 && RadAddToRole.Enabled;
			RadAddToGroup.Checked = !RadAddToRole.Checked;
		}
		if (isEmailServerSet)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				PanelSendEmail.Visible = true;
				PanelEmailBody.Visible = true;
				((TextBox)(object)txtEmailSubject).Text = SPResource.GetString(CultureInfo.CurrentCulture, "ACLInviteDefaultSubject", new object[2]
				{
					((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).Name,
					TargetObjectTitle
				});
				if (SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<bool>(MembersCanShareMode, (Func<bool>)(() => CanSendLink)))
				{
					PanelRequireSignIn.Visible = true;
					InitRequireSignInLabel();
				}
				peoplePicker.VisibleSuggestions = 5;
			}
			else
			{
				((Control)(object)ifsSendEmail).Visible = true;
			}
		}
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "users")))
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				userPicker.CommaSeparatedAccounts = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "users");
			}
			else
			{
				peoplePicker.InitialUserAccounts = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "users");
			}
		}
		if ((int)m_auim == 3 && (int)m_list.BaseTemplate == 109)
		{
			PanelPictureLibraryNote.Visible = true;
		}
		InitGivePermissionsSection(isEmailServerSet);
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			((EntityEditor)userPicker).SetFocus();
		}
		try
		{
			if (SPContext.Current.Web.CurrentUser.IsShareByEmailGuestUser)
			{
				peoplePicker.SetPrincipalSource((SPPrincipalSource)1);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5891340u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, ex.Message);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		if (IsMobileView() && mainAclinv != null)
		{
			mainAclinv.Attributes.Add("class", "ms-aclinv-mobile");
		}
		int num = 0;
		if (SPUtility.IsCompatibilityLevel15Up && !ShouldShowLockdownSharingPage)
		{
			ULS.SendTraceTag(5891341u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv Tabbed Sharing dialog start.");
			bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharedWithSharingDialogTab);
			num = 3;
			StringBuilder stringBuilder = new StringBuilder("Tabs enabled: ");
			if (!flag && lnkSharedWithDlgItem != null)
			{
				lnkSharedWithDlgItem.Visible = false;
				if (SharedWithDlgCore != null)
				{
					SharedWithDlgCore.Visible = false;
				}
				num--;
			}
			else
			{
				stringBuilder.Append("SharedWith ");
			}
			if ((((int)m_auim != 4 && (int)m_auim != 7) || !ShareByLinkUIEnabled) && lnkGetLnkItem != null)
			{
				lnkGetLnkItem.Visible = false;
				if (GetLinksDialogCore != null)
				{
					GetLinksDialogCore.Visible = false;
				}
				num--;
			}
			else
			{
				stringBuilder.Append("GetLinks ");
			}
			if (!CanShareTargetSecurable)
			{
				lnkShrItem.Visible = false;
				num--;
				ULS.SendTraceTag(6160419u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Aclinv Disabled Invite tab - Cannot share folders while limited access lockdown is enabled on this site.");
			}
			else
			{
				stringBuilder.Append("InvitePeople ");
			}
			ULS.SendTraceTag(6160448u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "AclInv Number of tabs enabled: {0}. {1}", new object[2]
			{
				num,
				stringBuilder.ToString()
			});
			if (num >= 2)
			{
				divWelcomeMessage.Visible = false;
				sharingDialogMainContentRegion.Attributes.Add("class", "ms-aclinv-mainPanel-tabbedMode");
			}
			int num2 = SPRequestParameterUtility.TryGetValue<int>(((Page)(object)this).Request, "tts");
			if (num2 != 0)
			{
				if (num2 == 1 && !((Page)(object)this).IsPostBack)
				{
					string text = "setTimeout(ShowGetLinksTab, 0);";
					SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(AclInv), "ShowTab", text);
				}
				else if (flag && num2 == 2 && !((Page)(object)this).IsPostBack)
				{
					ULS.SendTraceTag(5891342u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv Shared With tab start.");
					string text2 = "setTimeout(ShowSharedWithTab, 0);";
					SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(AclInv), "ShowTab", text2);
					ULS.SendTraceTag(5891343u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv Shared With tab success.");
				}
			}
			if (num < 2)
			{
				tabsTD.Visible = false;
				tabCenter.Visible = false;
			}
			ULS.SendTraceTag(5891344u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv Tabbed Sharing dialog success");
		}
		((UnsecuredLayoutsPageBase)this).Render(writer);
	}

	public override void Validate()
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			CusValNoPermissionToInviteGroups.Enabled = AccessRequestMode;
			ReqValGroup.Enabled = true;
			CusValGroup.Enabled = true;
		}
		else
		{
			((WebControl)(object)ValCblRoles).Enabled = RadAddToRole.Checked;
			ReqValEmailSubject.Enabled = ((CheckBox)(object)chkSendEmail).Checked;
			ReqValGroup.Enabled = RadAddToGroup.Checked;
			CusValGroup.Enabled = RadAddToGroup.Checked;
		}
		((Page)(object)this).Validate();
	}

	internal override SPRoleDefinitionBindingCollection GetRoleBindingsFromSelection()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			SPRoleDefinitionBindingCollection val = new SPRoleDefinitionBindingCollection();
			SPRoleDefinition roleDefinitionFromSelection = GetRoleDefinitionFromSelection();
			if (roleDefinitionFromSelection != null)
			{
				val.Add(roleDefinitionFromSelection);
			}
			return val;
		}
		return base.GetRoleBindingsFromSelection();
	}

	protected override void OnLoad(EventArgs e)
	{
		bool flag = SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsShareByLinkGuestUser;
		if (!SPUtilityInternal.IsUserAuthenticated || flag)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		if (string.Equals(((Control)(object)this).Context.Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase) && SPUtility.IsCompatibilityLevel15Up)
		{
			ULS.SendTraceTag(6850002u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Aclinv transferring to Share.aspx");
			SPReliabilityMonitorBase.WriteUsageTag(5902870u, "Aclinv transferring to Share.aspx", (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
			((Page)(object)this).Server.Transfer("share.aspx", preserveForm: true);
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "command");
		if (CUtil.FValidString(value))
		{
			ParseAclObjFromRequest();
			if (value.ToUpperInvariant().Equals("DISABLELINK", StringComparison.OrdinalIgnoreCase))
			{
				bool readWrite = SPRequestParameterUtility.QueryStringEquals(((Page)(object)this).Request, "readwrite", "TRUE", StringComparison.OrdinalIgnoreCase);
				if (!CanCreateOrDestroyLink)
				{
					throw new InvalidOperationException();
				}
				CreateOrDestroyLinkAndEndRequest(bCreate: false, readWrite);
			}
			else
			{
				if (!value.ToUpperInvariant().Equals("CREATELINK", StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException();
				}
				bool readWrite2 = SPRequestParameterUtility.QueryStringEquals(((Page)(object)this).Request, "readwrite", "TRUE", StringComparison.OrdinalIgnoreCase);
				if (!CanCreateOrDestroyLink)
				{
					throw new InvalidOperationException();
				}
				CreateOrDestroyLinkAndEndRequest(bCreate: true, readWrite2);
			}
		}
		else
		{
			base.OnLoad(e);
		}
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)Securable;
		((LayoutsPageBase)this).CheckRights();
		if (ShouldShowLockdownSharingPage)
		{
			SPSharingUtility.RegisterSharingLockdownScript(((Control)(object)this).Page, ((UnsecuredLayoutsPageBase)this).Web, mainAclinv);
		}
	}

	private void CreateOrDestroyLinkAndEndRequest(bool bCreate, bool readWrite)
	{
		try
		{
			SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, (Action)delegate
			{
				if (bCreate)
				{
					ULS.SendTraceTag(5891345u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv Create link start.");
					string s = SPSharingByLinkHelper.EnsureSharingLink(Securable, readWrite);
					ULS.SendTraceTag(5891346u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv Create Link Success.");
					((Page)(object)this).Response.Write(s);
				}
				else
				{
					ULS.SendTraceTag(5891347u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv destroy link start.");
					SPSharingByLinkHelper.DestroySharingLink(Securable, readWrite);
					ULS.SendTraceTag(5891348u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Aclinv destroy link success.");
				}
			});
		}
		catch (Exception ex)
		{
			if (bCreate)
			{
				((Page)(object)this).Response.Headers.Add("SharePoint-CreateSharingLink-Error", ex.Message);
			}
			else
			{
				((Page)(object)this).Response.Headers.Add("SharePoint-DestroySharingLink-Error", ex.Message);
			}
			ULS.SendTraceTag(5891349u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, ex.Message);
			((Page)(object)this).Response.StatusCode = 500;
			throw;
		}
		((Page)(object)this).Response.Flush();
		((Page)(object)this).Response.End();
	}

	private bool InitDdlGroup()
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (HasStandardRoles)
		{
			DdlSimplifiedRoles.Items.Clear();
			if (StandardRoles.Editor != null)
			{
				DdlSimplifiedRoles.Items.Add(CreateDropDownListItem(SPResource.GetString("ACLCanEditSimplifiedRole", new object[0]), StandardRoles.Editor.Id, isGroup: false));
			}
			if (StandardRoles.Reader != null)
			{
				DdlSimplifiedRoles.Items.Add(CreateDropDownListItem(SPResource.GetString("ACLCanViewSimplifiedRole", new object[0]), StandardRoles.Reader.Id, isGroup: false));
			}
		}
		else
		{
			flag = true;
			SPRoleAssignmentCollection val = null;
			if (TargetSecurable.DoesUserHavePermissions((SPBasePermissions)4611686018427387904L))
			{
				val = TargetSecurable.RoleAssignments;
			}
			foreach (SPGroup item in (SPBaseCollection)ReferencedGroups)
			{
				SPGroup val2 = item;
				if (!val2.Hidden)
				{
					string groupNameWithRoleDefinitionNames = AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(val2, val, SPUtility.IsCompatibilityLevel15Up);
					bool isGroup = true;
					ListItem listItem = CreateDropDownListItem(groupNameWithRoleDefinitionNames, ((SPMember)val2).ID, isGroup);
					if (GroupId > 0)
					{
						listItem.Selected = ((SPMember)val2).ID == GroupId;
					}
					else
					{
						listItem.Selected = ((SPMember)val2).ID == m_firstAssociatedGroupId;
					}
					DdlGroup.Items.Add(listItem);
				}
			}
			if (DdlGroup.Items.Count == 0)
			{
				flag = false;
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					PanelViewGroupPerm.Visible = false;
				}
			}
			if (SPUtility.IsCompatibilityLevel15Up && (!flag || (int)m_auim != 0 || !IntendedForSharing))
			{
				AddRolesToDdlGroup(flag);
			}
			if (DdlGroup.Items.Count == 0)
			{
				ListItem listItem2 = new ListItem();
				listItem2.Text = SPResource.GetString("DropDownListNoneValue", new object[0]);
				listItem2.Value = "";
				DdlGroup.Items.Add(listItem2);
			}
		}
		return flag;
	}

	private void AddRolesToDdlGroup(bool groupsAvailable)
	{
		IEnumerable<SPRoleDefinition> referencedRoleDefinitions = ReferencedRoleDefinitions;
		int defaultRoleDefinitionId = DefaultRoleDefinitionId;
		foreach (SPRoleDefinition item in referencedRoleDefinitions)
		{
			string itemText = SPEncode.HtmlEncode(item.Name);
			bool isGroup = false;
			ListItem listItem = CreateDropDownListItem(itemText, item.Id, isGroup);
			listItem.Selected = !groupsAvailable && item.Id == defaultRoleDefinitionId;
			DdlGroup.Items.Add(listItem);
		}
	}

	private ListItem CreateDropDownListItem(string itemText, int itemId, bool isGroup)
	{
		string text = string.Empty;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			text = (isGroup ? "group:" : "role:");
		}
		text += itemId.ToString(CultureInfo.InvariantCulture);
		return new ListItem(itemText, text);
	}

	private void InitGivePermissionsSection(bool isEmailServerSet)
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			if (MembersCanShareMode || AccessRequestMode || (!AccessRequestMode && !CanGrantPermission) || AddToGroupMode || HasStandardRoles)
			{
				PanelGivePermissions.Visible = false;
				if (!isEmailServerSet)
				{
					PanelShowHideMoreOptions.Visible = false;
				}
			}
			if (AddToGroupMode)
			{
				string addToGroupModeName = GetAddToGroupModeName();
				Label_Aclinv_PageDesc.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("people_addusertogroup_pagetitle", new object[1] { addToGroupModeName }));
			}
			if (HasStandardRoles)
			{
				PanelSimplifiedRoleSelector.Visible = true;
			}
		}
		else if (GroupId != 0)
		{
			((Control)(object)IfsGivePermissions).Visible = false;
			SPGroup byID = ReferencedGroups.GetByID(GroupId);
			string text = string.Empty;
			if (byID != null)
			{
				text = ((SPPrincipal)byID).Name;
			}
			Label_Aclinv_PageDesc.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("people_addusertogroup_pagetitle", new object[1] { text }));
			if (((Control)(object)chkSendEmail).Visible && ((CheckBox)(object)chkSendEmail).Checked)
			{
				((TextBox)(object)txtEmailSubject).Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentCulture, "ACLAddGroupSubject", new object[2]
				{
					((SPPrincipal)byID).Name,
					((UnsecuredLayoutsPageBase)this).Web.Title
				}));
			}
		}
	}

	private void InitRequireSignInLabel()
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("aclinv_RequireSignIn_Checkbox", new object[0]);
			string resourceString2 = ((UnsecuredLayoutsPageBase)this).GetResourceString("aclinv_RequireSignIn_TooltipDescription", new object[0]);
			string text = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[2]
			{
				SPHttpUtility.HtmlEncode(resourceString2),
				SPHttpUtility.HtmlEncode(resourceString)
			});
			chkRequireSignIn.Text = text;
		}
	}

	private ArrayList GetPickerResolvedEntities()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ArrayList resolvedEntities;
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			resolvedEntities = ((EntityEditor)userPicker).ResolvedEntities;
		}
		else
		{
			resolvedEntities = peoplePicker.ResolvedEntities;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50))
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (PickerEntity item in resolvedEntities)
				{
					PickerEntity val = item;
					stringBuilder.Append((string)val.EntityData[PeopleInfo.Email] + ";");
				}
				ULS.SendTraceTag(5891350u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "AclInv::GetPickerResolvedEntities: Resolved Entities email addresses: {0}", new object[1] { stringBuilder.ToString() });
			}
		}
		return resolvedEntities;
	}

	private void InitRoleArea()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		if (CanGrantPermission)
		{
			ListItem listItem = null;
			{
				foreach (SPRoleDefinition item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions)
				{
					SPRoleDefinition val = item;
					if ((int)val.Type != 1)
					{
						string text = SPEncode.HtmlEncode(val.Name);
						string text2 = SPUtility.AutoHyperLinking(((UnsecuredLayoutsPageBase)this).Web, val.Description);
						if (!string.IsNullOrEmpty(text2))
						{
							text = text + " - " + text2;
						}
						listItem = new ListItem(text, val.Id.ToString(CultureInfo.InvariantCulture));
						((ListControl)(object)cblRoles).Items.Add(listItem);
					}
				}
				return;
			}
		}
		((Control)(object)cblRoles).Visible = false;
		if (!Securable.HasUniqueRoleAssignments)
		{
			PanelCannotAddUserToRoleInheritedPerm.Visible = true;
		}
		else
		{
			PanelCannotAddUserToRoleNoPerm.Visible = true;
		}
		RadAddToRole.Enabled = false;
		RadAddToRole.Checked = false;
	}

	private string GetGroupNameLines()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPGroup item in (SPBaseCollection)ReferencedGroups)
		{
			SPGroup val = item;
			if (!val.Hidden)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SPEncode.HtmlEncode(((SPPrincipal)val).Name));
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { text });
			}
		}
		return stringBuilder.ToString();
	}

	private string GetGroupRoleDefinitionNamesLines()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		SPRoleAssignmentCollection val = null;
		if (TargetSecurable.DoesUserHavePermissions((SPBasePermissions)4611686018427387904L))
		{
			val = TargetSecurable.RoleAssignments;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPGroup item in (SPBaseCollection)ReferencedGroups)
		{
			SPGroup val2 = item;
			if (!val2.Hidden)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				bool flag = true;
				string text = SPHttpUtility.EcmaScriptStringLiteralEncode(AccessRequestsHelper.GetGroupRoleDefinitionNames(val2, val, SPUtility.IsCompatibilityLevel15Up, flag));
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { text });
			}
		}
		return stringBuilder.ToString();
	}

	private string GetRoleDefinitionNameLines()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPRoleDefinition referencedRoleDefinition in ReferencedRoleDefinitions)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			string text = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[2]
			{
				SPHttpUtility.HtmlEncode(referencedRoleDefinition.Description),
				SPHttpUtility.HtmlEncode(referencedRoleDefinition.Name)
			});
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { text2 });
		}
		return stringBuilder.ToString();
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
			SPObjectSharingInformationUser val = sharedWithUsers[i];
			stringBuilder.Append("{");
			stringBuilder.Append("\"id\":\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(val.ID.ToString(CultureInfo.InvariantCulture)));
			stringBuilder.Append("\",");
			stringBuilder.Append("\"title\":\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(val.Name));
			stringBuilder.Append("\",");
			stringBuilder.Append("\"email\":\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(val.Email));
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
		return SPSharingHelper.TryGetFirstAssociatedGroupId(referencedGroupDict, ref firstAssociatedGroupId);
	}

	private string GetAddToGroupModeName()
	{
		SPGroup byID = ReferencedGroups.GetByID(GroupId);
		string result = string.Empty;
		if (byID != null)
		{
			result = ((SPPrincipal)byID).Name;
		}
		return result;
	}

	private void EnsureReferencedRoleDefinitions()
	{
		if (m_referencedRoleDefinitions == null)
		{
			if (CanGrantPermission)
			{
				m_referencedRoleDefinitions = SPSharingPermissionsHelper.GetAssociatedRoleDefinitions(TargetWeb, UseStandardRoles, ref m_defaultRoleDefinitionId);
			}
			else
			{
				m_referencedRoleDefinitions = new List<SPRoleDefinition>();
			}
		}
	}

	private static void ComputeUniqueSecurableUrlAndTitle(SPSecurableObject securableObject, out string url, out string title)
	{
		url = null;
		title = null;
		SPListItem val = (SPListItem)(object)((securableObject is SPListItem) ? securableObject : null);
		if (val != null)
		{
			url = val.Url;
			title = val.DisplayName;
			return;
		}
		SPList val2 = (SPList)(object)((securableObject is SPList) ? securableObject : null);
		if (val2 != null)
		{
			url = val2.DefaultViewUrl;
			title = val2.Title;
			return;
		}
		SPWeb val3 = (SPWeb)(object)((securableObject is SPWeb) ? securableObject : null);
		if (val3 != null)
		{
			url = val3.Url;
			title = val3.Title;
		}
	}

	private bool IsGroupSelected(ListItem item)
	{
		if (item != null && item.Enabled && item.Value != null)
		{
			return item.Value.StartsWith("group:", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private bool TryGetSelectedGroup(out SPGroup selectedGroup)
	{
		bool result = false;
		selectedGroup = null;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			ListItem dropdownSelectedItem = DropdownSelectedItem;
			if (IsGroupSelected(dropdownSelectedItem))
			{
				result = true;
				string s = dropdownSelectedItem.Value.Substring("group:".Length);
				int num = int.Parse(s, CultureInfo.InvariantCulture);
				selectedGroup = ReferencedGroups.GetByID(num);
			}
		}
		else if (RadAddToGroup.Checked)
		{
			result = true;
			int num2 = int.Parse(DdlGroup.SelectedValue, CultureInfo.InvariantCulture);
			selectedGroup = ReferencedGroups.GetByID(num2);
		}
		return result;
	}

	private SPRoleDefinition GetRoleDefinitionFromSelection()
	{
		SPRoleDefinition result = null;
		SPRoleDefinitionCollection roleDefinitions = TargetWeb.RoleDefinitions;
		ListItem dropdownSelectedItem = DropdownSelectedItem;
		if (dropdownSelectedItem != null && dropdownSelectedItem.Enabled && !IsGroupSelected(dropdownSelectedItem))
		{
			string s = dropdownSelectedItem.Value.Substring("role:".Length);
			result = roleDefinitions.GetById(int.Parse(s, CultureInfo.InvariantCulture));
		}
		return result;
	}

	private bool HasGroupInResolvedEntities()
	{
		return SPSharingPermissionsHelper.ResolvedEntitiesContainGroup(GetPickerResolvedEntities());
	}

	private void InitListAndItemInListOrDocLib(out SPList list, out SPListItem item)
	{
		SPSharingHelper.InitListAndItemInListOrDocLib(ref list, ref item);
	}

	private void InitListAndItem(out SPList list, out SPListItem item)
	{
		SPSecurableObject securable = Securable;
		list = (SPList)(object)((securable is SPList) ? securable : null);
		if (list == null)
		{
			SPSecurableObject securable2 = Securable;
			item = (SPListItem)(object)((securable2 is SPListItem) ? securable2 : null);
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
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		SPUser reqBy = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		SPList list = null;
		SPListItem item = null;
		InitListAndItem(out list, out item);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected O, but got Unknown
			SPSite val = new SPSite(SPFarm.Local, new Uri(TargetWeb.Site.Url), true, SPSecurity.GetDefaultUserToken());
			try
			{
				SPWeb val2 = val.OpenWeb(TargetWeb.ServerRelativeUrl);
				try
				{
					val2.AllowUnsafeUpdates = true;
					SPAccessRequestList targetAccessRequestList = new SPAccessRequestList(val2.FirstUniqueAncestorWeb, true);
					callback(targetAccessRequestList, reqBy, list, item);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	private void PrepareStrategyForAccessRequests(SharingStrategy strategy, SPUserCollection resolvedUsers, List<SPUserInfo> userInfoList, bool sendWelcomeEmail, List<int> accReqUserIds)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		strategy.PerformSharing = (handler)delegate
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected O, but got Unknown
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Expected O, but got Unknown
			EnforceNoAdditionalManagePermissionsInScope();
			Dictionary<int, SPUser> combinedUsers = new Dictionary<int, SPUser>();
			List<string> list = new List<string>();
			if (((SPBaseCollection)resolvedUsers).Count != 0)
			{
				foreach (SPUser item in (SPBaseCollection)resolvedUsers)
				{
					SPUser val = item;
					combinedUsers[((SPMember)val).ID] = val;
				}
			}
			if (userInfoList.Count != 0)
			{
				foreach (SPUserInfo userInfo in userInfoList)
				{
					SPUser byLoginNoThrow = resolvedUsers.GetByLoginNoThrow(userInfo.LoginName);
					if (byLoginNoThrow == null)
					{
						SPPrincipalInfo val2 = SPUtility.ResolvePrincipal(((UnsecuredLayoutsPageBase)this).Web, userInfo.LoginName, (SPPrincipalType)15, (SPPrincipalSource)15, (SPUserCollection)null, false);
						if (val2 != null)
						{
							if (val2.PrincipalId < 0)
							{
								((UnsecuredLayoutsPageBase)this).Web.SiteUsers.Add(val2.LoginName, val2.Email, val2.DisplayName, string.Empty);
							}
							else
							{
								ULS.SendTraceTag(5891352u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "User '" + userInfo.LoginName + "' for web '" + ((UnsecuredLayoutsPageBase)this).Web.Url + "' resolved from the user info list on the second attempt.");
							}
							list.Add(val2.LoginName);
						}
						else
						{
							ULS.SendTraceTag(5891353u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Could not resolve user '" + userInfo.LoginName + "' for web '" + ((UnsecuredLayoutsPageBase)this).Web.Url + "'.");
						}
					}
				}
				if (list.Count > 0)
				{
					SPUserCollection collection = ((UnsecuredLayoutsPageBase)this).Web.SiteUsers.GetCollection(list.ToArray());
					int num = 0;
					if (SPSharingEmailHelper.AccessRequestEmailImprovementsEnabled() && ((SPBaseCollection)collection).Count != list.Count)
					{
						ULS.SendTraceTag(6107924u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "SiteUsers.GetCollection did not return the same number of results ({0}) as requested: {1}", new object[2]
						{
							((SPBaseCollection)collection).Count,
							list.Count
						});
					}
					foreach (SPUser item2 in (SPBaseCollection)collection)
					{
						SPUser val3 = item2;
						combinedUsers[((SPMember)val3).ID] = val3;
						if (num < list.Count && !((SPPrincipal)val3).LoginName.Equals(list[num], StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(6107925u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "newly added user LoginName '{0}' does not match the passed in user.LoginName '{1}'", new object[2]
							{
								list[num],
								((SPPrincipal)val3).LoginName
							});
							num++;
						}
					}
				}
			}
			if (combinedUsers.Count > 0)
			{
				AddRequestOrInvitation(delegate(SPAccessRequestList targetAccessRequestList, SPUser reqBy, SPList val4, SPListItem item)
				{
					AccessInformation.ReobtainSecurableObjectAfterElevation(Securable, (Action<SPSecurableObject>)delegate(SPSecurableObject elevatedSecurable)
					{
						ULS.SendTraceTag(5891354u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "AclInv::PrepareStrategyForAccessRequests - Add Access Request(s) on behalf start.");
						string text = "";
						if (item != null)
						{
							text = item.Name;
						}
						else if (val4 != null)
						{
							text = val4.Title;
						}
						else if (((UnsecuredLayoutsPageBase)this).Web != null)
						{
							text = ((UnsecuredLayoutsPageBase)this).Web.Title;
						}
						string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("aclinv_JustificationText", new object[2] { text, "{0}" });
						if (targetAccessRequestList.AddPendingRequestBulk(elevatedSecurable, ((UnsecuredLayoutsPageBase)this).Web, val4, item, reqBy, (IEnumerable<SPUser>)combinedUsers.Values, resourceString, sendWelcomeEmail, ((TextBox)(object)txtEmailSubject).Text, ((TextBox)(object)txtEmailBody).Text, accReqUserIds))
						{
							ULS.SendTraceTag(5891355u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "AclInv::PrepareStrategyForAccessRequests - Add Access Request(s) on behalf success.");
						}
					});
				});
				SPSharedWithHelper.AddPrincipalsToSharedWithField(((UnsecuredLayoutsPageBase)this).Web, TargetSecurable, (IEnumerable<SPPrincipal>)(object)combinedUsers.Values, false);
			}
		};
	}

	private void GetInvitationInfo(bool includeAnonymousEmail, out SPGroup group, out SPRoleDefinition roleDef, out bool includeAnonymousLink, out string anonymousLink)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I8
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		group = null;
		roleDef = null;
		includeAnonymousLink = false;
		anonymousLink = null;
		bool flag = false;
		bool flag2 = false;
		SPBasePermissions val = (SPBasePermissions)0;
		if (TryGetSelectedGroup(out group) || (MembersCanShareMode && (int)m_auim == 0 && SPMembersCanShareUtility.TryGetDefaultMemberGroup(TargetWeb, ref group)))
		{
			if (includeAnonymousEmail)
			{
				val |= SPSharingPermissionsHelper.GetCombinedPermissionsForPrincipal(Securable, (SPPrincipal)(object)group);
			}
		}
		else
		{
			roleDef = GetRoleDefinitionFromSelection();
			if (includeAnonymousEmail)
			{
				val = roleDef.BasePermissions;
			}
		}
		if (includeAnonymousEmail)
		{
			if (HasStandardRoles)
			{
				flag = true;
				flag2 = StandardRoles.Editor != null && roleDef.Id == StandardRoles.Editor.Id;
			}
			else if ((long)val != 0)
			{
				flag = true;
				flag2 = SPSharingPermissionsHelper.PermissionsAreAtLeastContributorLevel(val);
			}
		}
		if (flag)
		{
			if (CanSendLink)
			{
				anonymousLink = SPSharingByLinkHelper.EnsureSharingLink(Securable, flag2);
			}
			if (!string.IsNullOrEmpty(anonymousLink))
			{
				includeAnonymousLink = true;
			}
		}
	}

	private void PrepareStrategyForInvitations(SharingStrategy strategy, List<string> externalUserList, bool includeAnonymousEmail)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		SPGroup group = null;
		SPRoleDefinition roleDef = null;
		bool includeAnonymousLink = false;
		string anonymousLink = null;
		SPGroup value = default(SPGroup);
		if (SPMembersCanShareUtility.CanMembersShareWebs(TargetWeb) && SPMembersCanShareUtility.TryGetDefaultMemberGroup(TargetWeb, ref value))
		{
			strategy.State[SharingStrategy.GroupKey] = value;
		}
		strategy.PerformSharing = (handler)delegate
		{
			GetInvitationInfo(includeAnonymousEmail, out group, out roleDef, out includeAnonymousLink, out anonymousLink);
			AddRequestOrInvitation(delegate(SPAccessRequestList targetAccessRequestList, SPUser reqBy, SPList list, SPListItem item)
			{
				targetAccessRequestList.AddPendingInvitation(TargetWeb, list, item, reqBy, externalUserList, group, roleDef, includeAnonymousLink, HasStandardRoles, ((TextBox)(object)txtEmailSubject).Text, ((TextBox)(object)txtEmailBody).Text, false, (CachedSenderInformation)null, true);
			});
		};
	}

	private void PrepareStrategyForGroupSharing(SharingStrategy strategy, SPGroup group, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUserCollection)
	{
		SPSharingHelper.PrepareStrategyForGroupSharing(strategy, group, userInfoList, groupList, resolvedUserCollection);
	}

	private void EnforceNoAdditionalManagePermissionsInScope()
	{
		SPSharingHelper.EnforceNoAdditionalManagePermissionsInScope();
	}

	private void AuditLogAddToGroupAction(SPGroup group, List<SPUserInfo> userInfoList, SPUserCollection resolvedUserCollection)
	{
		SPSharingHelper.AuditLogAddToGroupAction(group, userInfoList, resolvedUserCollection);
	}

	private SPUserCollection InitResolvedUserCollection(List<string> userList, List<SPUserInfo> userInfoList)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		SPUserCollection collectionCore = ((UnsecuredLayoutsPageBase)this).Web.SiteUsers.GetCollectionCore(userList.ToArray(), (SPUserCollectionFlags)3);
		if (userInfoList != null)
		{
			foreach (SPUser item in (SPBaseCollection)collectionCore)
			{
				SPUser val = item;
				for (int i = 0; i < userInfoList.Count; i++)
				{
					if (userInfoList[i].LoginName.Equals(((SPPrincipal)val).LoginName, StringComparison.OrdinalIgnoreCase))
					{
						userInfoList.RemoveAt(i);
						break;
					}
				}
			}
		}
		return collectionCore;
	}

	private void PrepareStrategyForCreatingSharingLink(SharingStrategy strategy, SPGroup group, SPRoleDefinition roleDef)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		handler val = null;
		AnonymousLinkType anonymousLinkType = SPSharingByLinkHelper.GetAnonymousLinkTypeFromPermissionsRequested(TargetSecurable, group, roleDef, HasStandardRoles);
		if ((int)anonymousLinkType == 0)
		{
			return;
		}
		SharingStrategy obj = strategy;
		if (val == null)
		{
			val = (handler)delegate
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				bool flag = (int)anonymousLinkType == 2;
				strategy.State[SharingStrategy.AnonymousLinkKey] = SPSharingByLinkHelper.EnsureSharingLink(TargetSecurable, flag);
			};
		}
		obj.EnableAnonymousLink = val;
	}

	private void PrepareArbitraryRolesStrategyForDocumentSharing(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUsers, bool includeAnonymousLink)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		handler val = null;
		EnforceNoAdditionalManagePermissionsInScope();
		SPRoleDefinitionBindingCollection roleBindings = GetRoleBindingsFromSelection();
		bool flag = false;
		if (IntendedForSharing)
		{
			flag = !includeAnonymousLink && !SPSharingPermissionsHelper.NeedsExtraPermissions(Securable, ((UnsecuredLayoutsPageBase)this).Web, userInfoList, userList, groupList, roleBindings);
		}
		strategy.AlreadyHasSufficientPermissions = flag;
		if (flag)
		{
			strategy.PerformSharing = null;
			return;
		}
		if (val == null)
		{
			val = (handler)delegate
			{
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Expected O, but got Unknown
				//IL_0078: Unknown result type (might be due to invalid IL or missing references)
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_009a: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a1: Expected O, but got Unknown
				//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c2: Expected O, but got Unknown
				//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_01cd: Expected O, but got Unknown
				//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d6: Expected O, but got Unknown
				//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f7: Expected O, but got Unknown
				//IL_0131: Unknown result type (might be due to invalid IL or missing references)
				//IL_0138: Expected O, but got Unknown
				//IL_013a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0141: Expected O, but got Unknown
				//IL_0158: Unknown result type (might be due to invalid IL or missing references)
				//IL_0162: Expected O, but got Unknown
				SPReliabilityMonitor val2 = new SPReliabilityMonitor("Grant permissions on any securable object", TaggingUtilities.ReserveTag(5891360u), TaggingUtilities.ReserveTag(5891361u), TaggingUtilities.ReserveTag(5891362u), (SPLogType)0, (Dictionary<string, object>)null);
				try
				{
					if (roleBindings != null && ((SPBaseCollection)roleBindings).Count > 0)
					{
						List<DocumentSharingKnownPrincipal> list = new List<DocumentSharingKnownPrincipal>();
						SPRoleDefinition val3 = roleBindings[0];
						if (userInfoList.Count != 0)
						{
							foreach (SPUserInfo userInfo in userInfoList)
							{
								SPRoleAssignment val4 = new SPRoleAssignment(userInfo.LoginName, userInfo.Email, userInfo.Name, userInfo.Notes);
								list.Add(new DocumentSharingKnownPrincipal(userInfo.LoginName, false, IntendedForSharing, val3, val4));
							}
						}
						if (userList.Count != 0)
						{
							SPUserCollection val5 = ((resolvedUsers == null) ? ((UnsecuredLayoutsPageBase)this).Web.SiteUsers.GetCollection(userList.ToArray()) : resolvedUsers);
							foreach (SPUser item in (SPBaseCollection)val5)
							{
								SPUser val6 = item;
								SPRoleAssignment val7 = new SPRoleAssignment((SPPrincipal)(object)val6);
								list.Add(new DocumentSharingKnownPrincipal(((SPPrincipal)val6).LoginName, false, IntendedForSharing, val3, val7));
							}
						}
						if (groupList.Count != 0)
						{
							SPGroupCollection collection = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups.GetCollection(groupList.ToArray());
							foreach (SPGroup item2 in (SPBaseCollection)collection)
							{
								SPGroup val8 = item2;
								SPRoleAssignment val9 = new SPRoleAssignment((SPPrincipal)(object)val8);
								list.Add(new DocumentSharingKnownPrincipal(((SPPrincipal)val8).LoginName, true, IntendedForSharing, val3, val9));
							}
						}
						SPSharingPermissionsHelper.GrantPermissionsBulk(((UnsecuredLayoutsPageBase)this).Web, TargetSecurable, list, resolvedUsers, true);
					}
					((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
				}
				catch (Exception ex)
				{
					((SPReliabilityMonitorBase)val2).UnexpectedFailure(ex.ToString(), (Dictionary<string, object>)null);
					throw;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			};
		}
		strategy.PerformSharing = val;
		if (includeAnonymousLink && roleBindings != null && ((SPBaseCollection)roleBindings).Count > 0)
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
		return CUtil.StrGetWebRelativePath((Page)(object)this) + "MyPermissions.aspx";
	}

	private ObjectType TranslateUIModeToObjectType()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		AclUIMode auim = m_auim;
		return (ObjectType)((int)auim switch
		{
			0 => 0, 
			1 => 1, 
			2 => 2, 
			3 => 3, 
			4 => 4, 
			5 => 5, 
			6 => 6, 
			7 => 7, 
			_ => 2, 
		});
	}

	protected void CusValNoPermissionToInviteGroups_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		bool isValid = true;
		if (AccessRequestMode)
		{
			isValid = !HasGroupInResolvedEntities();
		}
		args.IsValid = isValid;
	}

	protected void CusValGroup_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		if (TryGetSelectedGroup(out var selectedGroup))
		{
			args.IsValid = selectedGroup.CanCurrentUserEditMembership;
		}
		else
		{
			args.IsValid = true;
		}
	}

	private void PrepareStandardRolesStrategyForDocumentSharing(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool sendWelcomeEmail, string emailBody, bool includeAnonymousLink, bool propagateAcl)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		strategy.PerformSharing = (handler)delegate
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Expected O, but got Unknown
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Expected O, but got Unknown
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Expected O, but got Unknown
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Expected O, but got Unknown
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Expected O, but got Unknown
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Expected O, but got Unknown
			bool flag = SPContext.Current.Web != null && SPContext.Current.Web.WebTemplate == "SPSPERS";
			uint num;
			uint num2;
			uint num3;
			string text;
			if (MembersCanShareMode)
			{
				if (flag)
				{
					num = TaggingUtilities.ReserveTag(5891363u);
					num2 = TaggingUtilities.ReserveTag(5891392u);
					num3 = TaggingUtilities.ReserveTag(5891393u);
					text = "MySite - MembersCanShare documents and folders";
				}
				else
				{
					num = TaggingUtilities.ReserveTag(5891394u);
					num2 = TaggingUtilities.ReserveTag(5891395u);
					num3 = TaggingUtilities.ReserveTag(5891396u);
					text = "MembersCanShare documents and folders";
				}
			}
			else if (flag)
			{
				num = TaggingUtilities.ReserveTag(5891397u);
				num2 = TaggingUtilities.ReserveTag(5891398u);
				num3 = TaggingUtilities.ReserveTag(5891399u);
				text = "MySite - Full Control Share documents and folders";
			}
			else
			{
				num = TaggingUtilities.ReserveTag(5891400u);
				num2 = TaggingUtilities.ReserveTag(5891401u);
				num3 = TaggingUtilities.ReserveTag(5891402u);
				text = "Full Control Share documents and folders";
			}
			SPReliabilityMonitor val = new SPReliabilityMonitor(text, num, num2, num3, (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				FindResourceUrlForItem(out var inItem, out var inList, out var inWeb, out var sqmShareFileType);
				Role role = (Role)0;
				SqmSharePermissionLevel sqmShareLevel = SqmSharePermissionLevel.Other;
				GetSimpleRoleType(out role, out sqmShareLevel);
				List<UserRoleAssignment> list = new List<UserRoleAssignment>();
				foreach (SPUserInfo userInfo in userInfoList)
				{
					UserRoleAssignment item = new UserRoleAssignment(userInfo.LoginName, role);
					list.Add(item);
				}
				if (resolvedUsers != null && ((SPBaseCollection)resolvedUsers).Count > 0)
				{
					SPUserCollection val2 = resolvedUsers;
					foreach (SPUser item4 in (SPBaseCollection)val2)
					{
						SPUser val3 = item4;
						UserRoleAssignment item2 = new UserRoleAssignment(((SPPrincipal)val3).LoginName, role);
						list.Add(item2);
					}
				}
				if (groupList.Count != 0)
				{
					SPGroupCollection collection = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups.GetCollection(groupList.ToArray());
					foreach (SPGroup item5 in (SPBaseCollection)collection)
					{
						SPGroup val4 = item5;
						UserRoleAssignment item3 = new UserRoleAssignment(((SPPrincipal)val4).LoginName, role);
						list.Add(item3);
					}
				}
				int num4 = ((SPBaseCollection)resolvedUsers).Count + groupList.Count + userInfoList.Count;
				SQM.AddTo3WideStream((SQMDP)9737, (uint)sqmShareLevel, (uint)sqmShareFileType, (uint)num4);
				UpdateDocumentSharingInfo(inWeb, inList, inItem, list, IntendedForSharing, resolvedUsers, sendWelcomeEmail, includeAnonymousLink);
				if (MembersCanShareMode)
				{
					AuditLogDocumentShareAction(groupList, userInfoList, resolvedUsers, role);
				}
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			}
			catch (Exception ex)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex.ToString(), (Dictionary<string, object>)null);
				throw;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		};
		strategy.SendResourceMail = (handler)delegate
		{
		};
	}

	private void FindResourceUrlForItem(out SPListItem inItem, out SPList inList, out SPWeb inWeb, out SqmShareFileType sqmShareFileType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		sqmShareFileType = SqmShareFileType.Other;
		AclUIMode auim = m_auim;
		switch ((int)auim)
		{
		case 3:
			inItem = null;
			inList = m_list;
			inWeb = inList.ParentWeb;
			sqmShareFileType = SqmShareFileType.Folder;
			break;
		case 4:
		case 7:
		{
			SPSecurableObject securable = Securable;
			inItem = (SPListItem)(object)((securable is SPListItem) ? securable : null);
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
		}
		default:
			throw new InvalidOperationException("PerformDocumentSharing can only be called for items in libraries.");
		}
	}

	private void GetSimpleRoleType(out Role role, out SqmSharePermissionLevel sqmShareLevel)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		SPRoleDefinitionBindingCollection roleBindingsFromSelection = GetRoleBindingsFromSelection();
		SPRoleDefinition val = null;
		if (((SPBaseCollection)roleBindingsFromSelection).Count > 0)
		{
			val = roleBindingsFromSelection[0];
			int roleDefinitionIdFromWeb = SPDocumentSharingManager.GetRoleDefinitionIdFromWeb(val.ParentWeb, (Role)2);
			int roleDefinitionIdFromWeb2 = SPDocumentSharingManager.GetRoleDefinitionIdFromWeb(val.ParentWeb, (Role)1);
			role = (Role)0;
			sqmShareLevel = SqmSharePermissionLevel.Other;
			if (val.Id == roleDefinitionIdFromWeb2)
			{
				role = (Role)1;
				sqmShareLevel = SqmSharePermissionLevel.ViewOnly;
				return;
			}
			if (val.Id == roleDefinitionIdFromWeb)
			{
				role = (Role)2;
				sqmShareLevel = SqmSharePermissionLevel.ViewAndEdit;
				return;
			}
			if ((int)val.Type == 5)
			{
				role = (Role)3;
				sqmShareLevel = SqmSharePermissionLevel.FullControl;
				return;
			}
			throw new InvalidOperationException("PerformDocumentSharing can only be used with View, Edit or Owner roles.");
		}
		throw new InvalidOperationException("PerformDocumentSharing was called with no role definitions.");
	}

	private void AuditLogDocumentShareAction(List<string> groupList, List<SPUserInfo> userInfoList, SPUserCollection resolvedUsers, Role role)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPUserInfo userInfo in userInfoList)
		{
			stringBuilder.Append(userInfo.LoginName + ", ");
		}
		foreach (SPUser item in (SPBaseCollection)resolvedUsers)
		{
			SPUser val = item;
			stringBuilder.Append(((SPPrincipal)val).LoginName + ", ");
		}
		foreach (string group in groupList)
		{
			stringBuilder.Append(group + ", ");
		}
		SPAudit.WriteAuditEvent(TargetWeb, TargetWeb.Url, AuditEventType, (SPAuditEventType)32, "SHAREPOINT", "ACLINV.ASPX_MEMBERSCANSHARE", string.Format(CultureInfo.InvariantCulture, "<Sharer>{0}</Sharer><Sharees>{1}</Sharees><Role>{2}</Role>", new object[3] { TargetWeb.CurrentUser, stringBuilder, role }));
	}

	private void UpdateDocumentSharingInfo(SPWeb inWeb, SPList inList, SPListItem inItem, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool sendWelcomeEmail, bool includeAnonymousLink)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		List<UserSharingResult> list = SPDocumentSharingManager.UpdateDocumentSharingInfo(inWeb, inList, inItem, userRoleAssignments, validateExistingPermissions, resolvedUsers, true, sendWelcomeEmail, ((TextBox)(object)txtEmailBody).Text, includeAnonymousLink);
		List<string> list2 = new List<string>();
		foreach (UserSharingResult item in list)
		{
			if (!item.Status)
			{
				list2.Add(item.User);
			}
		}
		if (list2.Count > 0)
		{
			string text = SPResource.GetString(SPContext.Current.Web.LanguageCulture, "SharingFailedErrorMessage", new object[1] { string.Join(", ", list2) });
			throw new SPException(text);
		}
	}

	private bool ComputeNotificationScriptParameters(out string itemName, out string iconLocation)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		bool flag = false;
		itemName = m_cba.StrName;
		iconLocation = null;
		if ((int)m_auim == 0)
		{
			SPSecurableObject securable = Securable;
			SPWeb val = (SPWeb)(object)((securable is SPWeb) ? securable : null);
			if (val != null)
			{
				iconLocation = (string.IsNullOrEmpty(val.SiteLogoUrl) ? val.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(val) + "/images/siteicon.png") : val.SiteLogoUrl);
				flag = true;
			}
		}
		else if ((int)m_auim == 4 || (int)m_auim == 7)
		{
			SPSecurableObject securable2 = Securable;
			SPListItem val2 = (SPListItem)(object)((securable2 is SPListItem) ? securable2 : null);
			if (val2 != null)
			{
				SPWeb web = val2.Web;
				SPFile file = val2.File;
				if (file != null)
				{
					iconLocation = web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web) + "/images/" + file.IconUrl);
					flag = true;
				}
				else
				{
					SPFolder folder = val2.Folder;
					if (folder != null)
					{
						string progID = folder.ProgID;
						if (!string.IsNullOrWhiteSpace(progID))
						{
							string text = SPUtility.MapToIcon(web, folder.Url, progID);
							iconLocation = text;
						}
						if (string.IsNullOrWhiteSpace(iconLocation))
						{
							iconLocation = "folder.gif";
						}
						iconLocation = web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web) + "/images/" + iconLocation);
						flag = true;
					}
				}
			}
		}
		if (!flag)
		{
			itemName = null;
			iconLocation = null;
		}
		return flag;
	}

	protected string GetSharingNotificationScript(bool hasInternalUsersOrGroups, bool hasExternalUsers, bool includeAnonymousLink, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUserCollection)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		if (!ComputeNotificationScriptParameters(out var itemName, out var iconLocation))
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (SPUserInfo userInfo in userInfoList)
		{
			list.Add(userInfo.Name);
		}
		if (userList.Count != 0)
		{
			foreach (SPUser item in (SPBaseCollection)resolvedUserCollection)
			{
				SPUser val = item;
				list.Add(((SPPrincipal)val).Name);
			}
		}
		if (groupList.Count != 0)
		{
			SPGroupCollection collection = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups.GetCollection(groupList.ToArray());
			foreach (SPGroup item2 in (SPBaseCollection)collection)
			{
				SPGroup val2 = item2;
				list.Add(((SPPrincipal)val2).Name);
			}
		}
		string text = Serializer.Shared.SerializeToJson((object)list);
		string text2 = "addSharingNotification('" + SPHttpUtility.EcmaScriptStringLiteralEncode(itemName) + "'," + (string.IsNullOrWhiteSpace(iconLocation) ? "null" : ("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(iconLocation) + "'")) + ", " + text + "," + AccessRequestMode.ToString().ToLowerInvariant() + "," + (includeAnonymousLink ? "true" : "false") + "," + ((hasExternalUsers && !hasInternalUsersOrGroups) ? "true" : "false") + "," + (IsMobileView() ? "true" : "false") + ");";
		if (IsMobileView())
		{
			return text2;
		}
		return "if (parent !== null && typeof parent.EnsureScriptFunc === 'function') {\r\n                        parent.EnsureScriptFunc('core.js', 'addSharingNotification', function() {\r\n                            parent." + text2 + "});\r\n                    }";
	}

	protected void SendResourceIsAvailableNotification(ArrayList pickerEntities, SPUserCollection resolvedUsers, List<int> userIdNotificationExclusionList, string subject, string message, string anonymousLink)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			SPSharingHelper.SendResourceIsAvailableNotification(pickerEntities, resolvedUsers, userIdNotificationExclusionList, message, anonymousLink);
			return;
		}
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PickerEntity pickerEntity in pickerEntities)
		{
			PickerEntity entity = pickerEntity;
			AddToMailToList(list, entity);
		}
		if (list.Count == 0)
		{
			ULS.SendTraceTag(5891403u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "AclInv::SendResourceIsAvailableNotification was called with mailToList.Count == 0. This could mean that the users may not have been correctly resolved.Aborting sending email since I cannot find any users.");
			return;
		}
		subject = subject.Trim();
		message = message.Trim();
		if (!TryGetSelectedGroup(out var selectedGroup))
		{
			stringBuilder.Append(m_cba.StrMailBody);
			stringBuilder.Append("<br />");
			stringBuilder.Append("<br />");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(message));
		}
		else
		{
			string text = TargetWeb.Url + "/" + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/people.aspx?MembershipGroupId=" + SPHttpUtility.UrlKeyValueEncode(((SPMember)selectedGroup).ID.ToString(CultureInfo.InvariantCulture));
			string text2 = string.Empty;
			SPListItem itemById = ((UnsecuredLayoutsPageBase)this).Web.SiteUserInfoList.GetItemById(((SPMember)selectedGroup).ID);
			SPFieldMultiLineText val = (SPFieldMultiLineText)((UnsecuredLayoutsPageBase)this).Web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
			object obj = ((SPItem)itemById)[((SPField)val).InternalName];
			string text3 = SPHttpUtility.ConvertSimpleHtmlToText((string)obj, -1);
			if (text3 == null)
			{
				text3 = string.Empty;
			}
			if (!string.IsNullOrEmpty(text3))
			{
				text2 = "\n" + SPResource.GetString("ACLAddGroupBodyDesc", new object[1] { text3 });
			}
			string text4 = string.Empty;
			if (!string.IsNullOrEmpty(selectedGroup.DistributionGroupEmail))
			{
				text4 = "\n" + SPResource.GetString("ACLAddGroupBodyDLEmail", new object[1] { SPHttpUtility.HtmlEncode(selectedGroup.DistributionGroupEmail) });
			}
			stringBuilder.Append(SPResource.GetString("ACLAddGroupBody", new object[8]
			{
				SPHttpUtility.HtmlEncode(((SPPrincipal)selectedGroup).Name),
				SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).Name),
				SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).LoginName),
				SPHttpUtility.HtmlEncode(text2),
				SPHttpUtility.HtmlEncode(message),
				"<a href=\"" + SPHttpUtility.UrlPathEncode(TargetWeb.Url, true, false) + "\">" + SPHttpUtility.HtmlEncode(TargetWeb.Url) + "</a>",
				text4,
				"<a href=\"" + SPHttpUtility.UrlPathEncode(text, true, false) + "\">" + SPHttpUtility.HtmlEncode(text) + "</a>"
			}));
		}
		stringBuilder.Replace("\n", "<br />");
		stringBuilder.Append("<br />");
		stringBuilder.Append("<br />");
		foreach (string item in list)
		{
			if (!SPUtility.SendEmail(TargetWeb, true, false, item, subject, stringBuilder.ToString(), true))
			{
				throw new SPException(SPResource.GetString("AclEmailErr", new object[0]));
			}
		}
	}

	private void AddToMailToList(List<string> mailToList, PickerEntity entity)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		if (PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(entity))
		{
			return;
		}
		if (!entity.EntityData.ContainsKey(PeopleInfo.SPGroupId))
		{
			SPUser byLoginNoThrow = TargetWeb.Users.GetByLoginNoThrow(entity.Key);
			if (byLoginNoThrow != null && !string.IsNullOrEmpty(byLoginNoThrow.Email))
			{
				mailToList.Add(byLoginNoThrow.Email);
				return;
			}
			string text = (string)entity.EntityData[PeopleInfo.Email];
			if (!string.IsNullOrEmpty(text))
			{
				mailToList.Add(text);
				return;
			}
			ULS.SendTraceTag(5891406u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "AclInv::AddToMailToList User entity with id {0} has NO email address associated. Cannot add the user to the resolved users list to send emails to.", new object[1] { entity.EntityLookupId });
		}
		else
		{
			if (!(entity.EntityData[PeopleInfo.SPGroupId] is string s))
			{
				return;
			}
			SPGroup byID = TargetWeb.SiteGroups.GetByID(int.Parse(s, CultureInfo.InvariantCulture));
			foreach (SPUser item in (SPBaseCollection)byID.Users)
			{
				SPUser val = item;
				if (!string.IsNullOrEmpty(val.Email))
				{
					mailToList.Add(val.Email);
					continue;
				}
				ULS.SendTraceTag(5891407u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "AclInv::AddToMailToList user entity with id {0} has NO email address associated. Cannot add the user to the resolved users list to send emails to.", new object[1] { entity.EntityLookupId });
			}
		}
	}

	private void HandleInternalUsersOrGroups(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPUserCollection resolvedUsers, bool sendWelcomeEmailChecked, bool includeAnonymousLink)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected O, but got Unknown
		handler val = null;
		List<int> userIdNotificationExclusionList = null;
		if (MembersCanShareMode)
		{
			PrepareStrategyForMembersCanShare(strategy, userInfoList, groupList, resolvedUsers, includeAnonymousLink, sendWelcomeEmailChecked);
			ULS.SendTraceTag(5891408u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Aclinv::HandleInternalUsersOrGroups() - Sharing strategy used: PrepareStrategyForMembersCanShare ");
		}
		else if (AccessRequestMode)
		{
			userIdNotificationExclusionList = new List<int>();
			PrepareStrategyForAccessRequests(strategy, resolvedUsers, userInfoList, sendWelcomeEmailChecked, userIdNotificationExclusionList);
			ULS.SendTraceTag(5891409u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Aclinv::HandleInternalUsersOrGroups() - Sharing strategy used: PrepareStrategyForAccessRequests ");
		}
		else
		{
			SPGroup selectedGroup = null;
			if (TryGetSelectedGroup(out selectedGroup))
			{
				PrepareStrategyForGroupSharing(strategy, selectedGroup, userInfoList, groupList, resolvedUsers);
				ULS.SendTraceTag(5891410u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Aclinv::HandleInternalUsersOrGroups() - Sharing strategy used: PrepareStrategyForGroupSharing ");
			}
			else if (CanGrantPermission)
			{
				if (UseStandardRoles)
				{
					PrepareStandardRolesStrategyForDocumentSharing(strategy, userInfoList, groupList, resolvedUsers, sendWelcomeEmailChecked, string.Empty, includeAnonymousLink, propagateAcl: false);
					ULS.SendTraceTag(5891411u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Aclinv::HandleInternalUsersOrGroups() - Sharing strategy used: PrepareStandardRolesStrategyForDocumentSharing ");
				}
				else
				{
					PrepareArbitraryRolesStrategyForDocumentSharing(strategy, userInfoList, userList, groupList, resolvedUsers, includeAnonymousLink);
					ULS.SendTraceTag(5891412u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Aclinv::HandleInternalUsersOrGroups() - Sharing strategy used: PrepareArbitraryRolesStrategyForDocumentSharing ");
				}
			}
		}
		if (sendWelcomeEmailChecked && strategy.SendResourceMail == null)
		{
			SharingStrategy obj = strategy;
			if (val == null)
			{
				val = (handler)delegate
				{
					string anonymousLink = null;
					if (strategy.State.ContainsKey(SharingStrategy.AnonymousLinkKey))
					{
						anonymousLink = strategy.State[SharingStrategy.AnonymousLinkKey] as string;
					}
					ULS.SendTraceTag(5891413u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Aclinv::HandleInternalUsersOrGroups() - Calling SendResourceIsAvailableNotification");
					LogUserListEmailAddressesTag(0u, (ULSTraceLevel)50, "AclInv::HandleInternalUsersOrGroups:", " before SendResourceIsAvailableNotification()", null, null, null, null, resolvedUsers);
					SendResourceIsAvailableNotification(GetPickerResolvedEntities(), resolvedUsers, userIdNotificationExclusionList, ((TextBox)(object)txtEmailSubject).Text, ((TextBox)(object)txtEmailBody).Text, anonymousLink);
					LogUserListEmailAddressesTag(0u, (ULSTraceLevel)50, "AclInv::HandleInternalUsersOrGroups:", " after SendResourceIsAvailableNotification()", null, null, null, null, resolvedUsers);
				};
			}
			obj.SendResourceMail = val;
		}
		strategy.IsDeferred = false;
		strategy.ForInternalUsers = true;
		SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, (Action)delegate
		{
			strategy.Share();
		});
	}

	private void PrepareStrategyForMembersCanShare(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool includeAnonymousLink, bool sendWelcomeEmailChecked)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSharingHelper.PrepareStrategyForMembersCanShare(strategy, new PrepareStandardRolesStrategyForDocumentSharing(PrepareStandardRolesStrategyForDocumentSharing), userInfoList, groupList, resolvedUsers, includeAnonymousLink, sendWelcomeEmailChecked, string.Empty);
	}

	private void HandleExternalUsers(SharingStrategy strategy, List<string> externalUsersList, bool includeAnonymousLink)
	{
		PrepareStrategyForInvitations(strategy, externalUsersList, includeAnonymousLink);
		strategy.IsDeferred = false;
		strategy.ForInternalUsers = false;
		SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, (Action)delegate
		{
			strategy.Share();
		});
	}

	private void LogUserListEmailAddressesTag(uint tagID, ULSTraceLevel logLevel, string prependMsg, string appendMsg, List<string> userList, List<string> groupList, List<string> externalUsersList, List<SPUserInfo> userInfoList, SPUserCollection resolvedUsers)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		if (!ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50))
		{
			return;
		}
		if (userList != null)
		{
			ULS.SendTraceTag(tagID, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, logLevel, "{0} Internal user email addresses{1}: {2}", new object[3]
			{
				prependMsg,
				appendMsg,
				string.Join(";", userList.ToArray())
			});
		}
		if (groupList != null)
		{
			ULS.SendTraceTag(tagID, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, logLevel, "{0} Group email addresses{1}: {2}", new object[3]
			{
				prependMsg,
				appendMsg,
				string.Join(";", groupList.ToArray())
			});
		}
		if (externalUsersList != null)
		{
			ULS.SendTraceTag(tagID, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, logLevel, "{0} External email addresses{1}: {2}", new object[3]
			{
				prependMsg,
				appendMsg,
				string.Join(";", externalUsersList.ToArray())
			});
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (userInfoList != null)
		{
			foreach (SPUserInfo userInfo in userInfoList)
			{
				stringBuilder.Append(userInfo.Email + ";");
			}
			ULS.SendTraceTag(tagID, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, logLevel, "{0} SPUserInfo email addresses{1}: {2}", new object[3]
			{
				prependMsg,
				appendMsg,
				stringBuilder.ToString()
			});
		}
		if (resolvedUsers == null)
		{
			return;
		}
		foreach (SPUser item in (SPBaseCollection)resolvedUsers)
		{
			SPUser val = item;
			stringBuilder.Append(val.Email + ";");
		}
		ULS.SendTraceTag(tagID, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, logLevel, "{0} Resolved users email addresses{1}: {2}", new object[3]
		{
			prependMsg,
			appendMsg,
			stringBuilder.ToString()
		});
	}

	public void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (!((Page)(object)this).IsValid)
		{
			if (DdlGroup != null)
			{
				DdlGroup.Items.Clear();
			}
			InitDdlGroup();
			return;
		}
		List<string> list = null;
		List<string> list2 = null;
		List<string> list3 = null;
		List<SPUserInfo> list4 = null;
		SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities(GetPickerResolvedEntities(), ref list, ref list2, ref list3, ref list4);
		LogUserListEmailAddressesTag(0u, (ULSTraceLevel)50, "AclInv::BtnOK_Click:", " after SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities()", list, list2, list3, list4, null);
		SPUserCollection val = InitResolvedUserCollection(list, list4);
		LogUserListEmailAddressesTag(0u, (ULSTraceLevel)50, "AclInv::BtnOK_Click:", " after InitResolvedUserCollection()", list, null, null, list4, val);
		bool flag = (list != null && list.Count > 0) || (list2 != null && list2.Count > 0) || (list4 != null && list4.Count > 0);
		bool flag2 = list3 != null && list3.Count > 0;
		bool flag3 = ((!SPUtility.IsCompatibilityLevel15Up) ? (((Control)(object)chkSendEmail).Visible && ((CheckBox)(object)chkSendEmail).Checked) : (flag2 || (chkSendEmailv15.Visible && chkSendEmailv15.Checked)));
		SharingStrategy val2 = SharingStrategy.EstablishStrategy(Securable, TranslateUIModeToObjectType(), (handler)null, (handler)null, (handler)null, (handler)null, (handler)null, UseStandardRoles);
		bool flag4 = SPUtility.IsCompatibilityLevel15Up && flag3 && chkRequireSignIn.Visible && !chkRequireSignIn.Checked;
		if (flag4)
		{
			val2.State[SharingStrategy.AnonymousLinkKey] = null;
		}
		if (flag)
		{
			HandleInternalUsersOrGroups(val2, list4, list, list2, val, flag3, flag4);
		}
		if (flag2)
		{
			HandleExternalUsers(val2, list3, flag4);
		}
		string text = null;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			text = GetSharingNotificationScript(flag, flag2, flag4, list4, list, list2, val);
		}
		if (!IsMobileView())
		{
			if (AccessRequestMode)
			{
				RedirectToPage(GetMyPermissionsPageUrl(), useSource: false, text);
			}
			else
			{
				RedirectToUsersPage(useSource: false, text);
			}
		}
		else
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "sendSharingSuccess", text);
		}
	}
}
