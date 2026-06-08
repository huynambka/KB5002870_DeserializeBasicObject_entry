using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PeoplePage : PeopleGroupPageBase
{
	public class ArchiveData
	{
		private string m_ListUrl;

		private string m_ListName;

		private string m_NumItems;

		public string ListUrl => m_ListUrl;

		public string ListName => m_ListName;

		public string NumItems => m_NumItems;

		public ArchiveData(string listUrl, string listName, string numItems)
		{
			m_ListUrl = listUrl;
			m_ListName = listName;
			m_NumItems = numItems;
		}
	}

	protected PlaceHolder PanelPeopleInGroup;

	protected PlaceHolder PanelAllPeople;

	protected Literal LiteralAllPeople;

	protected Label LabelGroupName;

	protected Label LabelGroupDescription;

	protected Button BtnRemoveUsersFromSiteCollection;

	protected Button BtnRemoveUsersFromGroup;

	protected Button BtnJoinLeaveGroup;

	protected Button BtnMakeDefaultGroup;

	protected MenuItemTemplate MenuItemAddUserToGroup;

	protected MenuItemTemplate MenuItemRemoveUsersFromGroup;

	protected MenuItemTemplate MenuItemEmail;

	protected MenuItemTemplate MenuItemCall;

	protected MenuItemTemplate MenuItemJoinLeaveGroup;

	protected MenuItemTemplate MenuItemRemoveUsersFromSiteCollection;

	protected MenuItemTemplate MenuItemManageGroup;

	protected MenuItemTemplate MenuItemViewGroupPerm;

	protected MenuItemTemplate MenuItemMakeDefaultGroup;

	protected PlaceHolder PanelGroupEmailSettings;

	protected PlaceHolder PanelGroupEmailAddress;

	protected HyperLink LnkGroupEmailAddress;

	protected PlaceHolder PanelEmailArchiveOnCurrentWeb;

	protected Repeater ArchiveRepeater;

	protected HtmlInputHidden HdnUsersToRemove;

	protected Literal LiteralCurrentViewId;

	protected Label LabelCurrentViewTitle;

	protected MenuTemplate MenuTemplateView;

	protected Menu MenuViewSelector;

	protected PlaceHolder PanelCannotViewMembership;

	private bool m_bGroupIdInited;

	private bool m_bIsGroupMembershipPage;

	private int m_nGroupId = -1;

	private SPGroup m_currentGroup;

	private SPListItem m_currentGroupListItem;

	private Guid m_currentViewId;

	private static readonly Guid UseACPForMakeDefaultGroup = new Guid("177A101E-48AE-4B02-AC20-58C1436640CD");

	private int GroupId
	{
		get
		{
			InitGroupId();
			return m_nGroupId;
		}
	}

	private bool IsGroupMembershipPage
	{
		get
		{
			InitGroupId();
			return m_bIsGroupMembershipPage;
		}
	}

	private SPGroup CurrentGroup
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			if (IsGroupMembershipPage && m_currentGroup == null && !base.ReferencedGroups.TryGetValue(GroupId, out m_currentGroup))
			{
				throw new SPException(SPResource.GetString("CannotFindGroup", new object[0]));
			}
			return m_currentGroup;
		}
	}

	protected Guid CurrentViewId
	{
		get
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			if (m_currentViewId == Guid.Empty)
			{
				Guid guid = SPRequestParameterUtility.GetValue<Guid?>(((Page)(object)this).Request, "View") ?? Guid.Empty;
				SPView val = null;
				foreach (SPView item in (SPBaseCollection)UserListView.List.Views)
				{
					SPView val2 = item;
					if (!val2.Hidden && ((guid == Guid.Empty && val2.DefaultView) || guid == val2.ID))
					{
						val = val2;
					}
				}
				if (val == null && guid == Guid.Empty && ((SPBaseCollection)UserListView.List.Views).Count > 0)
				{
					val = UserListView.List.Views[0];
				}
				if (val == null)
				{
					throw new SPException(SPResource.GetString("ViewGone", new object[0]));
				}
				m_currentViewId = val.ID;
			}
			return m_currentViewId;
		}
	}

	private void InitGroupId()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (m_bGroupIdInited)
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "MembershipGroupId");
		if (!string.IsNullOrEmpty(value) && value != "0")
		{
			int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, "MembershipGroupId");
			if (!num.HasValue || num <= 0)
			{
				throw new SPException(SPResource.GetString("InvalidQueryString", new object[1] { "MembershipGroupId" }));
			}
			m_nGroupId = num.Value;
			m_bIsGroupMembershipPage = true;
		}
		m_bGroupIdInited = true;
	}

	private SPListItem GetCurrentGroupListItem(string field)
	{
		if (IsGroupMembershipPage && m_currentGroupListItem == null)
		{
			m_currentGroupListItem = ((UnsecuredLayoutsPageBase)this).Web.SiteUserInfoList.GetItemByIdSelectedFields(((SPMember)CurrentGroup).ID, new string[1] { field });
		}
		return m_currentGroupListItem;
	}

	protected override SPGroupCollection QueryGroupsByIds(List<int> groupIds)
	{
		if (IsGroupMembershipPage)
		{
			groupIds = new List<int>(groupIds);
			groupIds.Add(GroupId);
		}
		return base.SiteGroups.GetCollection(groupIds.ToArray());
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.RegisterOnDemand((Control)(object)this, ((Control)(object)this).Page, "inplview", "inplview.js", false);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "core.js", SPUtility.ContextCompatibilityLevel < 15, true);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "CUI.js", false, true);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "SP.js", false, true);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "SP.UI.ApplicationPages.js", false, true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RequiresHighReliability = true;
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "MembershipGroupId")))
		{
			string text = ((base.AssociatedGroups.Count <= 0) ? "people.aspx?MembershipGroupId=0&FilterField1=ContentType&FilterValue1=Person" : ("people.aspx?MembershipGroupId=" + ((SPMember)base.AssociatedGroups[0]).ID.ToString(CultureInfo.InvariantCulture)));
			SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
		UserListView.ViewId = CurrentViewId.ToString("B");
		UpdateViewSelector();
		if (!((Page)(object)this).IsPostBack)
		{
			if (!IsGroupMembershipPage)
			{
				((Control)(object)MenuItemManageGroup).Visible = false;
				((Control)(object)MenuItemRemoveUsersFromGroup).Visible = false;
				BtnRemoveUsersFromGroup.Visible = false;
				BtnMakeDefaultGroup.Visible = false;
				((Control)(object)MenuItemMakeDefaultGroup).Visible = false;
				((Control)(object)MenuItemAddUserToGroup).Visible = false;
				((Control)(object)MenuItemRemoveUsersFromSiteCollection).Visible = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).HasUniqueRoleAssignments && ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin;
				BtnRemoveUsersFromSiteCollection.Visible = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).HasUniqueRoleAssignments && ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin;
				((Control)(object)MenuItemEditGroupsQuickLaunch).Visible = false;
				((Control)(object)MenuItemSetupGroups).Visible = false;
				PanelPeopleInGroup.Visible = false;
				PanelAllPeople.Visible = true;
				LiteralAllPeople.Visible = true;
				LabelGroupName.Visible = false;
				((Control)(object)MenuNew).Visible = false;
				((Control)(object)MenuItemCreateNewGroup).Visible = false;
				PeopleGroupPageBase.UpdateUserPageMenuItems(((UnsecuredLayoutsPageBase)this).Web, null, null, null, null, null, MenuItemCustomize);
			}
			else
			{
				PanelPeopleInGroup.Visible = true;
				PanelAllPeople.Visible = false;
				LabelGroupName.Visible = true;
				LabelGroupName.Text = SPHttpUtility.HtmlEncode(((SPPrincipal)CurrentGroup).Name);
				LiteralAllPeople.Visible = false;
				SPFieldMultiLineText val = (SPFieldMultiLineText)((UnsecuredLayoutsPageBase)this).Web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
				object obj = ((SPItem)GetCurrentGroupListItem(((SPField)val).InternalName))[((SPField)val).InternalName];
				LabelGroupDescription.Text = ((SPField)val).GetFieldValueAsHtml(obj);
				((Control)(object)MenuItemManageGroup).Visible = CurrentGroup.CanCurrentUserManageGroup;
				if (((Control)(object)MenuItemManageGroup).Visible)
				{
					PeopleGroupPageBase.SetMenuItemNavigateUrlAppendGoToPage(MenuItemManageGroup, ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl + ((((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl[((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl.Length - 1] == '/') ? "" : "/") + SPUtility.ContextLayoutsFolder + "/editgrp.aspx?" + SPHttpUtility.UrlKeyValueEncode("Group", ((SPPrincipal)CurrentGroup).Name));
				}
				((Control)(object)MenuItemAddUserToGroup).Visible = CurrentGroup.CanCurrentUserEditMembership;
				if (((Control)(object)MenuItemAddUserToGroup).Visible)
				{
					string text2 = SPHttpUtility.UrlPathEncode(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl + ((((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl[((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl.Length - 1] == '/') ? "" : "/") + SPUtility.ContextLayoutsFolder + "/aclinv.aspx?GroupId=" + SPHttpUtility.UrlKeyValueEncode(((SPMember)CurrentGroup).ID.ToString(CultureInfo.InvariantCulture)), false);
					text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(text2);
					MenuItemAddUserToGroup.ClientOnClickScript = "javascript:ShowPopupDialog('" + text2 + "');";
					base.DefaultNewMenuAction = MenuItemAddUserToGroup.ClientOnClickScript;
				}
				UpdateJoinLeaveGroupButton();
				BtnRemoveUsersFromGroup.Visible = CurrentGroup.CanCurrentUserEditMembership;
				((Control)(object)MenuItemRemoveUsersFromGroup).Visible = CurrentGroup.CanCurrentUserEditMembership;
				BtnRemoveUsersFromSiteCollection.Visible = false;
				((Control)(object)MenuItemRemoveUsersFromSiteCollection).Visible = false;
				bool visible = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1124073472);
				BtnMakeDefaultGroup.Visible = visible;
				((Control)(object)MenuItemMakeDefaultGroup).Visible = visible;
				UpdateGroupEmailSettings();
				((Control)(object)UserListView).Visible = CurrentGroup.CanCurrentUserViewMembership;
				PanelCannotViewMembership.Visible = !CurrentGroup.CanCurrentUserViewMembership;
				((Control)(object)MenuItemEmail).Visible = CurrentGroup.CanCurrentUserViewMembership;
				((Control)(object)MenuItemCall).Visible = CurrentGroup.CanCurrentUserViewMembership;
				if (MenuItemViewGroupPerm != null)
				{
					((Control)(object)MenuItemViewGroupPerm).Visible = GroupPermissions.DoesCurrentUserHavePermission(((UnsecuredLayoutsPageBase)this).Web, CurrentGroup);
					if (((Control)(object)MenuItemViewGroupPerm).Visible)
					{
						MenuItemViewGroupPerm.ClientOnClickScript = "GotoGroupSecScopes('" + SPHttpUtility.EcmaScriptStringLiteralEncode(((SPMember)CurrentGroup).ID.ToString(CultureInfo.InvariantCulture)) + "');";
					}
				}
				((Control)(object)MenuItemCreateNewGroup).Visible = false;
				((Control)(object)MenuItemEditGroupsQuickLaunch).Visible = false;
				((Control)(object)MenuItemSetupGroups).Visible = false;
				PeopleGroupPageBase.UpdateUserPageMenuItems(((UnsecuredLayoutsPageBase)this).Web, null, null, null, null, null, MenuItemCustomize);
			}
		}
		UpdateQuickLaunchMenu(GroupId);
		if (((UnsecuredLayoutsPageBase)this).Web.WebTemplateId == 3)
		{
			HideQuickLaunchFooter();
		}
	}

	private void HideQuickLaunchFooter()
	{
		if (((Page)(object)this).Master == null || !(((Page)(object)this).Master.FindControl("PlaceHolderLeftNavBar") is ContentPlaceHolder contentPlaceHolder))
		{
			return;
		}
		if (((UnsecuredLayoutsPageBase)this).Web.UIVersion >= 4)
		{
			Control control = contentPlaceHolder.FindControl("PlaceHolderQuickLaunchBottomV4");
			VersionedPlaceHolder val = (VersionedPlaceHolder)(object)((control is VersionedPlaceHolder) ? control : null);
			if (val != null)
			{
				((Control)(object)val).Visible = false;
			}
		}
		else
		{
			Control control2 = contentPlaceHolder.FindControl("PlaceHolderQuickLaunchBottomV3");
			VersionedPlaceHolder val2 = (VersionedPlaceHolder)(object)((control2 is VersionedPlaceHolder) ? control2 : null);
			if (val2 != null)
			{
				((Control)(object)val2).Visible = false;
			}
		}
	}

	protected void BtnJoinLeaveGroup_Click(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("PeoplePage.BtnJoinLeaveGroup_Click", 3549255u, 3549258u, TaggingUtilities.ReserveTag(6158348u), (SPLogType)0, (Dictionary<string, object>)null);
		string text;
		try
		{
			if (CurrentGroup.AutoAcceptRequestToJoinLeave)
			{
				ULS.SendTraceTag(3549256u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "PeoplePage.BtnJoinLeaveGroup_Click: Auto accept request to join/leave is enabled");
				text = "reqgroupconfirm.aspx?Action=";
				if (CurrentGroup.ExplicitlyContainsCurrentUser)
				{
					CurrentGroup.RemoveUser(((UnsecuredLayoutsPageBase)this).Web.CurrentUser);
					text += "Leave&";
				}
				else
				{
					CurrentGroup.AddUser(((UnsecuredLayoutsPageBase)this).Web.CurrentUser);
					text += "Join&";
				}
				text += SPHttpUtility.UrlKeyValueEncode("Group", ((SPPrincipal)CurrentGroup).Name);
			}
			else
			{
				ULS.SendTraceTag(3549257u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "PeoplePage.BtnJoinLeaveGroup_Click: Auto accept request to join/leave is disabled.");
				text = "reqgroup.aspx?Group=" + SPHttpUtility.UrlKeyValueEncode(((SPPrincipal)CurrentGroup).Name);
			}
			text = text + "&" + SPHttpUtility.UrlKeyValueEncode("Source", SPHttpUtility.UrlPathEncode(((UnsecuredLayoutsPageBase)this).CurrentRequestUrlAndQuery, false));
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			SharingMonitoringHelper.LogMonitoringFailure(val, ex);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void BtnRemoveUsersFromGroup_Click(object sender, EventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		if (!IsGroupMembershipPage)
		{
			return;
		}
		SPReliabilityMonitor val = new SPReliabilityMonitor("Sharing - Remove user from a Group", TaggingUtilities.ReserveTag(5023824u), TaggingUtilities.ReserveTag(5023825u), TaggingUtilities.ReserveTag(5023826u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			string value = HdnUsersToRemove.Value;
			string[] array = value.Split(',');
			List<int> list = new List<int>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text))
				{
					int item = int.Parse(text);
					list.Add(item);
				}
			}
			CurrentGroup.Users.RemoveCollection(list.ToArray());
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			SharingMonitoringHelper.LogMonitoringFailure(val, ex);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void BtnRemoveUsersFromSiteCollection_Click(object sender, EventArgs e)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).HasUniqueRoleAssignments || IsGroupMembershipPage)
		{
			return;
		}
		SPReliabilityMonitor val = new SPReliabilityMonitor("PeoplePage.BtnRemoveUsersFromSiteCollection_Click", TaggingUtilities.ReserveTag(3549261u), TaggingUtilities.ReserveTag(3549262u), TaggingUtilities.ReserveTag(6158349u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			string value = HdnUsersToRemove.Value;
			string[] array = value.Split(',');
			List<int> list = new List<int>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text))
				{
					int item = int.Parse(text);
					list.Add(item);
				}
			}
			((UnsecuredLayoutsPageBase)this).Web.SiteUsers.RemoveCollection(list.ToArray());
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			SharingMonitoringHelper.LogMonitoringFailure(val, ex);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void UpdateViewSelector()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		((Control)(object)MenuTemplateView).Controls.Clear();
		foreach (SPView item in (SPBaseCollection)UserListView.List.Views)
		{
			SPView val = item;
			if (!val.Hidden)
			{
				MenuItemTemplate val2 = new MenuItemTemplate();
				val2.Text = val.Title;
				val2.ClientOnClickScript = "NavigateToView('" + SPHttpUtility.EcmaScriptStringLiteralEncode(val.ID.ToString("B").ToUpperInvariant()) + "')";
				((Control)(object)MenuTemplateView).Controls.Add((Control)(object)val2);
			}
		}
		LiteralCurrentViewId.Text = CurrentViewId.ToString("B").ToUpperInvariant();
		SPView val3 = UserListView.List.Views[CurrentViewId];
		MenuViewSelector.Text = val3.Title;
	}

	private void UpdateGroupEmailSettings()
	{
		if (((Page)(object)this).IsPostBack || !IsGroupMembershipPage)
		{
			return;
		}
		SPIncomingEmailService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPIncomingEmailService>("");
		bool flag = value.UseDirectoryManagementService && value.DistributionGroupsEnabled;
		PanelGroupEmailSettings.Visible = flag;
		if (!flag)
		{
			return;
		}
		PanelGroupEmailAddress.Visible = false;
		if (!string.IsNullOrEmpty(CurrentGroup.DistributionGroupAlias) && !string.IsNullOrEmpty(value.ServerDisplayAddress))
		{
			string text = CurrentGroup.DistributionGroupAlias + "@" + value.ServerDisplayAddress;
			LnkGroupEmailAddress.Text = SPHttpUtility.HtmlEncode(text);
			LnkGroupEmailAddress.NavigateUrl = "mailto:" + SPHttpUtility.UrlPathEncode(text, false);
			PanelGroupEmailAddress.Visible = true;
		}
		PanelEmailArchiveOnCurrentWeb.Visible = false;
		if (string.IsNullOrEmpty(CurrentGroup.DistributionGroupAlias) || string.IsNullOrEmpty(value.ServerDisplayAddress))
		{
			return;
		}
		string text2 = CurrentGroup.DistributionGroupAlias + "@" + value.ServerDisplayAddress;
		LnkGroupEmailAddress.Text = SPHttpUtility.HtmlEncode(text2);
		LnkGroupEmailAddress.NavigateUrl = "mailto:" + SPHttpUtility.UrlPathEncode(text2, false);
		ArrayList arrayList = new ArrayList();
		foreach (SPList distributionGroupArchive in CurrentGroup.GetDistributionGroupArchives((SPWeb)null))
		{
			if (!string.IsNullOrEmpty(distributionGroupArchive.EmailAlias))
			{
				try
				{
					arrayList.Add(new ArchiveData(SPHttpUtility.UrlPathEncode(distributionGroupArchive.DefaultViewUrl, false), SPHttpUtility.HtmlEncode(distributionGroupArchive.Title), string.Format(CultureInfo.InvariantCulture, ((UnsecuredLayoutsPageBase)this).GetResourceString("people_groupemailarchiveitems", new object[0]), new object[1] { distributionGroupArchive.ItemCount.ToString() })));
					PanelEmailArchiveOnCurrentWeb.Visible = true;
				}
				catch (Exception)
				{
				}
			}
		}
		if (PanelEmailArchiveOnCurrentWeb.Visible)
		{
			ArchiveRepeater.DataSource = arrayList;
			ArchiveRepeater.DataBind();
		}
	}

	private void UpdateJoinLeaveGroupButton()
	{
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		BtnJoinLeaveGroup.Visible = false;
		((Control)(object)MenuItemJoinLeaveGroup).Visible = false;
		if (CurrentGroup.AllowRequestToJoinLeave && (CurrentGroup.AutoAcceptRequestToJoinLeave || (SPUtility.IsEmailServerSet(((UnsecuredLayoutsPageBase)this).Web) && !string.IsNullOrEmpty(CurrentGroup.RequestToJoinLeaveEmailSetting))))
		{
			BtnJoinLeaveGroup.Visible = true;
			((Control)(object)MenuItemJoinLeaveGroup).Visible = true;
			string resourceString;
			string resourceString2;
			if (CurrentGroup.ExplicitlyContainsCurrentUser)
			{
				resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("people_leavegroup", new object[0]);
				resourceString2 = ((UnsecuredLayoutsPageBase)this).GetResourceString("people_leaveroupdescription", new object[0]);
			}
			else
			{
				resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("people_joingroup", new object[0]);
				resourceString2 = ((UnsecuredLayoutsPageBase)this).GetResourceString("people_joingroupdescription", new object[0]);
			}
			MenuItemJoinLeaveGroup.Text = resourceString;
			MenuItemJoinLeaveGroup.Description = resourceString2;
		}
	}

	protected void BtnMakeDefaultGroup_Click(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("PeoplePage.BtnMakeDefaultGroup_Click", 3549263u, 3549264u, TaggingUtilities.ReserveTag(6158350u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (CurrentGroup != null)
			{
				if (!SPKillSwitch.IsActivated(UseACPForMakeDefaultGroup, "10/01/2017", "UseACPForMakeDefaultGroup"))
				{
					if (((UnsecuredLayoutsPageBase)this).Web.IsDirty)
					{
						((UnsecuredLayoutsPageBase)this).Web.Update();
					}
					GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
					try
					{
						((UnsecuredLayoutsPageBase)this).Web.AssociatedMemberGroup = CurrentGroup;
						((UnsecuredLayoutsPageBase)this).Web.Update();
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				else
				{
					((UnsecuredLayoutsPageBase)this).Web.AssociatedMemberGroup = CurrentGroup;
					((UnsecuredLayoutsPageBase)this).Web.Update();
				}
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			SharingMonitoringHelper.LogMonitoringFailure(val, ex);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
