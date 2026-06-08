using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PermissionSetupPage : WebAdminPageBase
{
	private enum GroupType
	{
		Owner,
		Member,
		Visitor
	}

	private class GroupCreateParam
	{
		private RadioButton m_radCreateNew;

		private TextBox m_txtName;

		private string m_strDefaultDescription;

		private string m_strDefaultDescriptionRichText;

		private PeopleEditor m_userPicker;

		private ExpandableDropDownList m_ddlExistingGroup;

		private SPWeb m_web;

		private bool m_bWasCurrentUserAddedToGroup;

		private SPWeb Web => m_web;

		public bool WasCurrentUserAddedToGroup => m_bWasCurrentUserAddedToGroup;

		public GroupCreateParam(SPWeb web, RadioButton radCreateNew, TextBox txtName, string strDefaultDescription, string strDefaultDescriptionRichText, PeopleEditor userPicker, ExpandableDropDownList ddlExistingGroup)
		{
			m_web = web;
			m_radCreateNew = radCreateNew;
			m_txtName = txtName;
			m_strDefaultDescription = strDefaultDescription;
			m_strDefaultDescriptionRichText = strDefaultDescriptionRichText;
			m_userPicker = userPicker;
			m_ddlExistingGroup = ddlExistingGroup;
		}

		public SPGroup Create(SPMember owner, List<int> associateGroups, List<int> createdAssociateGroups, GroupType groupType)
		{
			//IL_047a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0481: Expected O, but got Unknown
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Expected O, but got Unknown
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Expected O, but got Unknown
			SPUser currentUser = Web.CurrentUser;
			SPGroupCollection siteGroups = Web.SiteGroups;
			SPGroup val = null;
			if (m_radCreateNew.Checked)
			{
				string text = m_txtName.Text.Trim();
				if (owner == null)
				{
					owner = (SPMember)(object)currentUser;
				}
				siteGroups.Add(text, owner, (groupType == GroupType.Owner) ? currentUser : null, m_strDefaultDescription);
				val = siteGroups[text];
				switch (groupType)
				{
				case GroupType.Owner:
					if (m_web.Site.CompatibilityLevel >= 15)
					{
						val.OnlyAllowMembersViewMembership = false;
					}
					val.Owner = (SPMember)(object)val;
					val.Update();
					break;
				case GroupType.Member:
					val.OnlyAllowMembersViewMembership = false;
					DetectMembersCanShareSettings(val);
					val.Update();
					break;
				}
				if (groupType == GroupType.Visitor && m_web.Site.CompatibilityLevel >= 15)
				{
					val.OnlyAllowMembersViewMembership = false;
					val.Update();
				}
				int count = ((EntityEditor)m_userPicker).ResolvedEntities.Count;
				if (count != 0)
				{
					if (((SPPersistedObject)m_web.Site.WebApplication).Properties.ContainsKey("ByPassADResolveWhenSearchWithinSiteCollection") && (bool)((SPPersistedObject)m_web.Site.WebApplication).Properties["ByPassADResolveWhenSearchWithinSiteCollection"])
					{
						SPUser[] array = (SPUser[])(object)new SPUser[count];
						count = 0;
						foreach (PickerEntity resolvedEntity in ((EntityEditor)m_userPicker).ResolvedEntities)
						{
							PickerEntity val2 = resolvedEntity;
							array[count] = Web.AllUsers[val2.Key];
							if (SPUtilityInternal.StsCompareStrings(((SPPrincipal)currentUser).LoginName, val2.Key))
							{
								m_bWasCurrentUserAddedToGroup = true;
							}
							count++;
						}
						SPUserInfo[] array2 = (SPUserInfo[])(object)new SPUserInfo[0];
						val.Users.AddCollection(array2, (IEnumerable<SPUser>)array);
					}
					else
					{
						SPUserInfo[] array3 = (SPUserInfo[])(object)new SPUserInfo[count];
						count = 0;
						foreach (PickerEntity resolvedEntity2 in ((EntityEditor)m_userPicker).ResolvedEntities)
						{
							PickerEntity val3 = resolvedEntity2;
							array3[count].LoginName = val3.Key;
							array3[count].Email = (string)val3.EntityData[PeopleInfo.Email];
							array3[count].Name = val3.DisplayText;
							array3[count].Notes = "";
							if (SPUtilityInternal.StsCompareStrings(((SPPrincipal)currentUser).LoginName, val3.Key))
							{
								m_bWasCurrentUserAddedToGroup = true;
							}
							count++;
						}
						val.Users.AddCollection(array3);
					}
				}
				SPFieldMultiLineText val4 = null;
				try
				{
					SPField val5 = Web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
					val4 = (SPFieldMultiLineText)(object)((val5 is SPFieldMultiLineText) ? val5 : null);
				}
				catch (ArgumentException)
				{
				}
				if (val4 != null)
				{
					SPListItem itemById = Web.SiteUserInfoList.GetItemById(((SPMember)val).ID);
					((SPItem)itemById)[((SPField)val4).InternalName] = (val4.RichText ? m_strDefaultDescriptionRichText : m_strDefaultDescription);
					((SPItem)itemById).Update();
				}
				if (!createdAssociateGroups.Contains(((SPMember)val).ID))
				{
					createdAssociateGroups.Add(((SPMember)val).ID);
				}
			}
			else if (m_ddlExistingGroup.SelectedValue != "-1")
			{
				val = siteGroups.GetByID(int.Parse(m_ddlExistingGroup.SelectedValue));
			}
			if (val != null)
			{
				if (groupType == GroupType.Member)
				{
					if (associateGroups.Contains(((SPMember)val).ID))
					{
						associateGroups.Remove(((SPMember)val).ID);
					}
					associateGroups.Insert(0, ((SPMember)val).ID);
				}
				else if (!associateGroups.Contains(((SPMember)val).ID))
				{
					associateGroups.Add(((SPMember)val).ID);
				}
				string value = ((SPMember)val).ID.ToString(CultureInfo.InvariantCulture);
				switch (groupType)
				{
				case GroupType.Owner:
					Web.AllProperties["vti_associateownergroup"] = value;
					break;
				case GroupType.Member:
					Web.AllProperties["vti_associatemembergroup"] = value;
					break;
				default:
					Web.AllProperties["vti_associatevisitorgroup"] = value;
					break;
				}
				Web.AllProperties["vti_createdassociategroups"] = PeopleGroupPageBase.ConvertAssociateGroupsToString(createdAssociateGroups);
				Web.AllProperties["vti_associategroups"] = PeopleGroupPageBase.ConvertAssociateGroupsToString(associateGroups);
				GrantAdditionalPermissionsInScope val6 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
				try
				{
					Web.Update();
				}
				finally
				{
					((IDisposable)val6)?.Dispose();
				}
			}
			return val;
		}

		private void DetectMembersCanShareSettings(SPGroup group)
		{
			group.AllowMembersEditMembership = true;
			ULS.SendTraceTag(3237079u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "GroupCreateParam::Create() Setting AllowMembersEditMembership property for newly created group to TRUE.");
		}
	}

	protected ButtonSection ButtonSection;

	protected PlaceHolder PanelWarning;

	protected PlaceHolder PanelVisitorCreateChoice;

	protected RadioButton RadVisitorGroupCreateNew;

	protected RadioButton RadVisitorGroupUseExisting;

	protected PlaceHolder PanelVisitorUseExisting;

	protected PlaceHolder PanelVisitorCreateNew;

	protected ExpandableDropDownList DdlVisitorGroup;

	protected TextBox TxtVisitorGroupName;

	protected PeopleEditor PickerVisitorGroupMembers;

	protected RequiredFieldValidator ReqValVisitorGroupName;

	protected PlaceHolder PanelMemberCreateChoice;

	protected RadioButton RadMemberGroupCreateNew;

	protected RadioButton RadMemberGroupUseExisting;

	protected PlaceHolder PanelMemberUseExisting;

	protected PlaceHolder PanelMemberCreateNew;

	protected ExpandableDropDownList DdlMemberGroup;

	protected TextBox TxtMemberGroupName;

	protected PeopleEditor PickerMemberGroupMembers;

	protected CheckBox ChkCreateMemberEmail;

	protected TextBox TxtMemberEmail;

	protected Label LabelIncomingEmailAddress;

	protected Literal LiteralEmailDistribution;

	protected RequiredFieldValidator ReqValMemberGroupName;

	protected RequiredFieldValidator ReqValMemberEmail;

	protected PlaceHolder PanelOwnerCreateChoice;

	protected RadioButton RadOwnerGroupCreateNew;

	protected RadioButton RadOwnerGroupUseExisting;

	protected PlaceHolder PanelOwnerUseExisting;

	protected PlaceHolder PanelOwnerCreateNew;

	protected ExpandableDropDownList DdlOwnerGroup;

	protected TextBox TxtOwnerGroupName;

	protected PeopleEditor PickerOwnerGroupMembers;

	protected RequiredFieldValidator ReqValOwnerGroupName;

	private static string KEY_AddedUserToMembersPicker = "AddedUserToMembersPicker";

	private static string KEY_AddedUserToOwnersPicker = "AddedUserToOwnersPicker";

	private bool _bStopInheritClicked;

	private int _groupsCountInheritedFrParent;

	private GroupCreateParam m_ownerParam;

	private GroupCreateParam m_memberParam;

	private GroupCreateParam m_visitorParam;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 0x40000000 | 0x1000000 | 0x2000000);

	private bool CanGrantPermission
	{
		get
		{
			if (!((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
			{
				return ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).HasUniqueRoleAssignments;
			}
			return true;
		}
	}

	private GroupCreateParam OwnerParam
	{
		get
		{
			if (m_ownerParam == null)
			{
				m_ownerParam = new GroupCreateParam(((UnsecuredLayoutsPageBase)this).Web, RadOwnerGroupCreateNew, TxtOwnerGroupName, SPResource.GetString("DefaultOwnerGroupDescription", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Title }), SPResource.GetString("DefaultOwnerGroupDescriptionRichText", new object[2]
				{
					SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).Web.Title),
					SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, false))
				}), PickerOwnerGroupMembers, DdlOwnerGroup);
			}
			return m_ownerParam;
		}
	}

	private GroupCreateParam MemberParam
	{
		get
		{
			if (m_memberParam == null)
			{
				m_memberParam = new GroupCreateParam(((UnsecuredLayoutsPageBase)this).Web, RadMemberGroupCreateNew, TxtMemberGroupName, SPResource.GetString("DefaultMemberGroupDescription", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Title }), SPResource.GetString("DefaultMemberGroupDescriptionRichText", new object[2]
				{
					SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).Web.Title),
					SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, false))
				}), PickerMemberGroupMembers, DdlMemberGroup);
			}
			return m_memberParam;
		}
	}

	private GroupCreateParam VisitorParam
	{
		get
		{
			if (m_visitorParam == null)
			{
				m_visitorParam = new GroupCreateParam(((UnsecuredLayoutsPageBase)this).Web, RadVisitorGroupCreateNew, TxtVisitorGroupName, SPResource.GetString("DefaultVisitorGroupDescription", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Title }), SPResource.GetString("DefaultVisitorGroupDescriptionRichText", new object[2]
				{
					SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).Web.Title),
					SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, false))
				}), PickerVisitorGroupMembers, DdlVisitorGroup);
			}
			return m_visitorParam;
		}
	}

	public override void Validate()
	{
		ReqValMemberEmail.Enabled = RadMemberGroupCreateNew.Checked && ChkCreateMemberEmail.Visible && ChkCreateMemberEmail.Checked;
		((Page)(object)this).Validate();
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Expected O, but got Unknown
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "HideCancel")))
			{
				ButtonSection.ShowStandardCancelButton = false;
			}
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "StopInherit")))
			{
				_bStopInheritClicked = true;
			}
			PanelWarning.Visible = !CanGrantPermission;
			TxtVisitorGroupName.Text = SPUtilityInternal.NormalizeSharePointGroupName(SPResource.GetString("DefaultVisitorGroupName", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Title }), ((UnsecuredLayoutsPageBase)this).Web.Title);
			TxtMemberGroupName.Text = SPUtilityInternal.NormalizeSharePointGroupName(SPResource.GetString("DefaultMemberGroupName", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Title }), ((UnsecuredLayoutsPageBase)this).Web.Title);
			TxtOwnerGroupName.Text = SPUtilityInternal.NormalizeSharePointGroupName(SPResource.GetString("DefaultOwnerGroupName", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Title }), ((UnsecuredLayoutsPageBase)this).Web.Title);
			TextBox[] array = new TextBox[3] { TxtVisitorGroupName, TxtMemberGroupName, TxtOwnerGroupName };
			string[] array2 = new string[3]
			{
				((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_associatevisitorgroup"] as string,
				((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_associatemembergroup"] as string,
				((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_associateownergroup"] as string
			};
			int[] array3 = new int[3] { -1, -1, -1 };
			for (int i = 0; i < array2.Length; i++)
			{
				if (!string.IsNullOrEmpty(array2[i]) && int.TryParse(array2[i], out var result) && result > 0)
				{
					array3[i] = result;
				}
			}
			List<int> list = PeopleGroupPageBase.ParseAssociateGroupsFromString(((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_associategroups"] as string);
			List<int> parentWebAssociatedGroups = GetParentWebAssociatedGroups();
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			_groupsCountInheritedFrParent = 0;
			foreach (int item in list)
			{
				dictionary[item] = true;
				if (parentWebAssociatedGroups.Contains(item))
				{
					_groupsCountInheritedFrParent++;
				}
			}
			foreach (int item2 in parentWebAssociatedGroups)
			{
				dictionary[item2] = true;
			}
			ExpandableDropDownList[] array4 = (ExpandableDropDownList[])(object)new ExpandableDropDownList[3] { DdlVisitorGroup, DdlMemberGroup, DdlOwnerGroup };
			RadioButton[] array5 = new RadioButton[3] { RadVisitorGroupCreateNew, RadMemberGroupCreateNew, RadOwnerGroupCreateNew };
			RadioButton[] array6 = new RadioButton[3] { RadVisitorGroupUseExisting, RadMemberGroupUseExisting, RadOwnerGroupUseExisting };
			_ = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups;
			foreach (SPGroup item3 in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.SiteGroups)
			{
				SPGroup val = item3;
				for (int j = 0; j < array4.Length; j++)
				{
					ListItem listItem = new ListItem();
					listItem.Value = ((SPMember)val).ID.ToString(CultureInfo.InvariantCulture);
					listItem.Text = ((SPPrincipal)val).Name;
					if (((SPMember)val).ID == array3[j])
					{
						bool flag = false;
						if (SPUtility.IsSimplifiedSiteSharingEnabled() && SPUtility.IsCompatibilityLevel15Up && _bStopInheritClicked && _groupsCountInheritedFrParent == list.Count)
						{
							flag = true;
						}
						array5[j].Checked = flag;
						array6[j].Checked = !flag;
						array4[j].SelectedValue = ((SPMember)val).ID.ToString(CultureInfo.InvariantCulture);
					}
					array4[j].Items.Add(listItem);
					if (array3[j] == ((SPMember)val).ID || dictionary.ContainsKey(((SPMember)val).ID))
					{
						listItem = new ListItem();
						listItem.Value = ((SPMember)val).ID.ToString(CultureInfo.InvariantCulture);
						listItem.Text = ((SPPrincipal)val).Name;
						array4[j].SubsetItems.Add(listItem);
					}
				}
				for (int k = 0; k < array.Length; k++)
				{
					if (SPUtility.StsCompareStrings(array[k].Text.Trim(), ((SPPrincipal)val).Name))
					{
						array[k].Text = string.Empty;
					}
				}
			}
		}
		if (((SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.SiteGroups).Count == 0)
		{
			PanelVisitorCreateChoice.Visible = false;
			PanelMemberCreateChoice.Visible = false;
			PanelOwnerCreateChoice.Visible = false;
			RadVisitorGroupCreateNew.Checked = true;
			RadMemberGroupCreateNew.Checked = true;
			RadOwnerGroupCreateNew.Checked = true;
		}
		PanelVisitorCreateNew.Visible = RadVisitorGroupCreateNew.Checked;
		PanelVisitorUseExisting.Visible = !RadVisitorGroupCreateNew.Checked;
		PanelMemberCreateNew.Visible = RadMemberGroupCreateNew.Checked;
		PanelMemberUseExisting.Visible = !RadMemberGroupCreateNew.Checked;
		if (PanelMemberCreateNew.Visible)
		{
			if (((Control)(object)this).ViewState[KEY_AddedUserToMembersPicker] == null)
			{
				PickerMemberGroupMembers.SetPrincipalAsResolveEntity((SPPrincipal)(object)((UnsecuredLayoutsPageBase)this).Web.CurrentUser);
				((Control)(object)this).ViewState[KEY_AddedUserToMembersPicker] = true;
			}
		}
		else
		{
			((Control)(object)this).ViewState[KEY_AddedUserToMembersPicker] = null;
		}
		PanelOwnerCreateNew.Visible = RadOwnerGroupCreateNew.Checked;
		PanelOwnerUseExisting.Visible = !RadOwnerGroupCreateNew.Checked;
		if (PanelOwnerCreateNew.Visible)
		{
			if (((Control)(object)this).ViewState[KEY_AddedUserToOwnersPicker] == null)
			{
				PickerOwnerGroupMembers.SetPrincipalAsResolveEntity((SPPrincipal)(object)((UnsecuredLayoutsPageBase)this).Web.CurrentUser);
				((Control)(object)this).ViewState[KEY_AddedUserToOwnersPicker] = true;
			}
		}
		else
		{
			((Control)(object)this).ViewState[KEY_AddedUserToOwnersPicker] = null;
		}
		SPIncomingEmailService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPIncomingEmailService>("");
		bool flag2 = value.UseDirectoryManagementService && value.DistributionGroupsEnabled;
		ChkCreateMemberEmail.Visible = flag2;
		LiteralEmailDistribution.Visible = flag2;
		if (flag2)
		{
			LabelIncomingEmailAddress.Text = SPHttpUtility.HtmlEncode(value.ServerDisplayAddress);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPGroup item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.SiteGroups)
		{
			SPGroup val = item;
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((SPPrincipal)val).Name.ToLowerInvariant()));
			stringBuilder.Append("\"");
		}
		SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "ExistingGroupNames", stringBuilder.ToString());
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected void GroupAlreadyExistsServerValidate(object source, ServerValidateEventArgs args)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		string text = args.Value.Trim();
		foreach (SPGroup item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.SiteGroups)
		{
			SPGroup val = item;
			if (SPUtility.StsCompareStrings(((SPPrincipal)val).Name, text))
			{
				args.IsValid = false;
				return;
			}
		}
		int num = 0;
		if (RadMemberGroupCreateNew.Checked && SPUtility.StsCompareStrings(TxtMemberGroupName.Text.Trim(), text))
		{
			num++;
		}
		if (RadOwnerGroupCreateNew.Checked && SPUtility.StsCompareStrings(TxtOwnerGroupName.Text.Trim(), text))
		{
			num++;
		}
		if (RadVisitorGroupCreateNew.Checked && SPUtility.StsCompareStrings(TxtVisitorGroupName.Text.Trim(), text))
		{
			num++;
		}
		if (num > 1)
		{
			args.IsValid = false;
		}
		else
		{
			args.IsValid = true;
		}
	}

	private List<int> GetParentWebAssociatedGroups()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		List<int> list = null;
		if (!((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
		{
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				SPWeb parentWeb = ((UnsecuredLayoutsPageBase)this).Web.ParentWeb;
				list = PeopleGroupPageBase.ParseAssociateGroupsFromString(parentWeb.AllProperties["vti_associategroups"] as string);
			}
			catch (UnauthorizedAccessException)
			{
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (list == null)
		{
			list = new List<int>();
		}
		return list;
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected O, but got Unknown
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		ULS.SendTraceTag(3549265u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "PermissionSetupPage.BtnOK_Click: start");
		string layoutsFolder = SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web);
		ErrorPage.SetupInfoForMessageContainingLink(((Control)(object)this).Context, "PermSetupErrorMessageContainingLink", "PeopleAndGroupsPage", ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(layoutsFolder + "/people.aspx"));
		_ = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups;
		SPUser currentUser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
		SPGroup val = null;
		SPGroup val2 = null;
		SPGroup val3 = null;
		string str = ((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_associategroups"] as string;
		List<int> associateGroups = PeopleGroupPageBase.ParseAssociateGroupsFromString(str);
		str = ((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_createdassociategroups"] as string;
		List<int> createdAssociateGroups = PeopleGroupPageBase.ParseAssociateGroupsFromString(str);
		val = OwnerParam.Create((SPMember)(object)currentUser, associateGroups, createdAssociateGroups, GroupType.Owner);
		val2 = MemberParam.Create((SPMember)(object)val, associateGroups, createdAssociateGroups, GroupType.Member);
		val3 = VisitorParam.Create((SPMember)(object)val, associateGroups, createdAssociateGroups, GroupType.Visitor);
		SPRoleType roleType = (SPRoleType)(SPUtilityInternal.ShouldUseEditRole(((UnsecuredLayoutsPageBase)this).Web) ? 6 : 3);
		if (CanGrantPermission)
		{
			GrantPermission(val, (SPRoleType)5);
			GrantPermission(val3, (SPRoleType)2);
			GrantPermission(val2, roleType);
		}
		if (RadMemberGroupCreateNew.Checked && ChkCreateMemberEmail.Checked)
		{
			ErrorPage.SetupInfoForMessageContainingLink(((Control)(object)this).Context, "PermSetupDistributionGroupErrorMessageContainingLink", "PeopleAndGroupsPage", ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(layoutsFolder + "/people.aspx?MembershipGroupId=" + ((SPMember)val2).ID.ToString(CultureInfo.InvariantCulture)));
			SPIncomingEmailService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPIncomingEmailService>("");
			if (value.UseDirectoryManagementService && value.DistributionGroupsEnabled)
			{
				try
				{
					val2.CreateDistributionGroup(TxtMemberEmail.Text);
					List<SPList> list = new List<SPList>();
					List<SPList> list2 = new List<SPList>();
					foreach (SPList item2 in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.Lists)
					{
						SPList item = item2;
						list.Add(item);
					}
					foreach (SPList item3 in list)
					{
						object obj = item3.RootFolder.Properties["vti_DefaultEmailAlias"];
						string text = LocalizeIfPossible(((UnsecuredLayoutsPageBase)this).Web, obj as string);
						if (!string.IsNullOrEmpty(text))
						{
							item3.EmailAlias = string.Format(text, TxtMemberEmail.Text);
							item3.Update();
							list2.Add(item3);
						}
					}
					if (list2.Count > 0)
					{
						val2.SetDistributionGroupArchives(new ReadOnlyCollection<SPList>(list2), (SPWeb)null);
						val2.Update();
					}
				}
				catch (Exception e2)
				{
					CUtil.RedirectToDLQuasiErrorPage(((Page)(object)this).Response, ((UnsecuredLayoutsPageBase)this).Web, ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, e2);
				}
			}
		}
		ErrorPage.SetupInfoForMessageContainingLink(((Control)(object)this).Context, "PermSetupErrorMessageContainingLink", "PeopleAndGroupsPage", ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(layoutsFolder + "/people.aspx"));
		if (RadOwnerGroupCreateNew.Checked)
		{
			if (!OwnerParam.WasCurrentUserAddedToGroup)
			{
				val.RemoveUser(currentUser);
			}
			else if (CanGrantPermission)
			{
				((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).RoleAssignments.RemoveById(((SPMember)currentUser).ID);
			}
		}
		ULS.SendTraceTag(3549266u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "PermissionSetupPage.BtnOK_Click: success");
		SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).Web.Url, (SPRedirectFlags)17, ((Control)(object)this).Context);
	}

	private static string LocalizeIfPossible(SPWeb web, string source)
	{
		if (string.IsNullOrEmpty(source))
		{
			return string.Empty;
		}
		return web.Request.LocalizeText(source, web.Language, (string)null, false);
	}

	private void GrantPermission(SPGroup group, SPRoleType roleType)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (group != null)
		{
			try
			{
				SPUtilityInternal.GrantPermissionToSharePointGroup(((UnsecuredLayoutsPageBase)this).Web, group, roleType);
			}
			catch (ArgumentException)
			{
			}
		}
	}
}
