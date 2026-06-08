using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Principal;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class CBaseNewGroup : LayoutsPageBase
{
	protected TextBox txtGrpName;

	protected InputFormTextBox txtGrpDescription;

	protected TextBox ArchiveListNewName;

	protected PeopleEditor userPicker;

	protected ClientPeoplePicker peoplePicker;

	protected Label LabelArchiveOtherWeb;

	protected RadioButton CreateDLTrue;

	protected RadioButton CreateDLFalse;

	protected TextBox DLAlias;

	protected Label DLStatus;

	protected RadioButton ArchiveListNone;

	protected RadioButton ArchiveListNew;

	protected RadioButton ArchiveListExisting;

	protected CheckBoxList ArchiveListExistingLists;

	protected RadioButton RadAllowRequestToJoinLeaveYes;

	protected RadioButton RadAllowRequestToJoinLeaveNo;

	protected RadioButton RadAutoAcceptRequestYes;

	protected RadioButton RadAutoAcceptRequestNo;

	protected TextBox TxtRequestEmail;

	protected RadioButton RadViewMembershipGroupMembers;

	protected RadioButton RadViewMembershipEveryone;

	protected RadioButton RadEditMembershipGroupOwner;

	protected RadioButton RadEditMembershipGroupMembers;

	protected RequiredFieldValidator ReqValRequestEmail;

	protected InputFormRegularExpressionValidator RegexValRequestEmail;

	protected RequiredFieldValidator ReqValDLAlias;

	protected RequiredFieldValidator ReqArchiveListNewName;

	protected string m_strGrpName;

	protected string m_strGrpOwner;

	protected SPIncomingEmailService EmailService => ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPIncomingEmailService>(SPConstants.DefaultLocalObjectName);

	protected bool DistributionGroupsAvailable
	{
		get
		{
			if (EmailService.UseDirectoryManagementService)
			{
				return EmailService.DistributionGroupsEnabled;
			}
			return false;
		}
	}

	protected bool HasUniqueRoleAssignments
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

	protected void CreateArchiveCheckBoxes()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		bool enabled = false;
		ArchiveListExistingLists.CssClass = "ms-authoringcontrols";
		foreach (SPList item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.Lists)
		{
			SPList val = item;
			if (val.EmailAlias != null)
			{
				enabled = true;
				ArchiveListExistingLists.Items.Add(new ListItem(SPHttpUtility.HtmlEncode(val.Title), val.ID.ToString()));
			}
		}
		ArchiveListExisting.Enabled = enabled;
	}

	public override void Validate()
	{
		ReqValRequestEmail.Enabled = RadAllowRequestToJoinLeaveYes.Checked && !RadAutoAcceptRequestYes.Checked;
		((WebControl)(object)RegexValRequestEmail).Enabled = RadAllowRequestToJoinLeaveYes.Checked && !RadAutoAcceptRequestYes.Checked;
		ReqValDLAlias.Enabled = DistributionGroupsAvailable && CreateDLTrue.Checked;
		ReqArchiveListNewName.Enabled = DistributionGroupsAvailable && ArchiveListNew.Checked;
		((Page)this).Validate();
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Page)this).IsPostBack)
		{
			InitPage();
		}
	}

	private bool FParseInputs()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		m_strGrpName = txtGrpName.Text.Trim();
		if (!CUtil.FValidString(m_strGrpName))
		{
			throw new SPException(SPResource.GetString("BlankGroupName", new object[0]));
		}
		((Page)this).Trace.Write("Group Name = ", m_strGrpName);
		((Page)this).Trace.Write("Group Owner = ", m_strGrpOwner);
		return true;
	}

	private int Run()
	{
		if (FParseInputs())
		{
			return DoOperation();
		}
		return -1;
	}

	protected virtual void InitPage()
	{
		if (((UnsecuredLayoutsPageBase)this).Web.CurrentUser == null)
		{
			((UnsecuredLayoutsPageBase)this).Web.AllowUnsafeUpdates = true;
			IIdentity currentUserIdentity = SPUtilityInternal.CurrentUserIdentity;
			string text = ((SPSecurity.AuthenticationMode == AuthenticationMode.Windows) ? currentUserIdentity.Name : SPUtility.FormatAccountName(currentUserIdentity.Name));
			((UnsecuredLayoutsPageBase)this).Web.SiteUsers.Add(text, string.Empty, currentUserIdentity.Name, string.Empty);
			((UnsecuredLayoutsPageBase)this).Web.Invalidate();
		}
		if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1099511627776L))
		{
			((WebControl)(object)txtGrpDescription).Enabled = false;
		}
	}

	protected abstract int DoOperation();

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (((Page)this).IsValid)
		{
			((Page)this).Trace.Write("Group Name", txtGrpName.Text);
			if (Run() != 0)
			{
				((Page)this).Trace.Write("Transferring user to Error page", "");
				throw new SPException();
			}
			((Page)this).Trace.Write("Transferring user to Members view of ", m_strGrpName);
			SPGroup member = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups[m_strGrpName];
			SPUtility.Redirect(CUtil.GetLayoutsRelativeGroupMembershipPage((SPMember)(object)member), (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	protected void CreateNewArchiveList(SPGroup group, SPWeb web, string listName)
	{
		Guid guid = web.Lists.Add(listName, SPResource.GetString("ArchiveListDescription", new object[1] { ((SPPrincipal)group).Name }), (SPListTemplateType)108);
		SPList val = web.Lists[guid];
		try
		{
			val.EmailAlias = SPResource.GetString("ArchiveListAlias", new object[1] { group.DistributionGroupAlias });
			val.Update();
		}
		catch (SPException)
		{
			string text = group.DistributionGroupAlias + (new Random().Next(9000) + 1000).ToString(CultureInfo.InvariantCulture);
			val.EmailAlias = SPResource.GetString("ArchiveListAlias", new object[1] { text });
			val.Update();
		}
		List<SPList> list = new List<SPList>();
		list.Add(val);
		group.SetDistributionGroupArchives(new ReadOnlyCollection<SPList>(list), ((UnsecuredLayoutsPageBase)this).Web);
	}

	protected void UpdateAdditionalProperties(int groupId)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		SPList siteUserInfoList = ((UnsecuredLayoutsPageBase)this).Web.SiteUserInfoList;
		SPListItem itemById = siteUserInfoList.GetItemById(groupId);
		string text = ((TextBox)(object)txtGrpDescription).Text;
		((SPItem)itemById)["Notes"] = text;
		int num = 1;
		while (true)
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "FieldName" + num.ToString(CultureInfo.InvariantCulture));
			if (string.IsNullOrEmpty(value))
			{
				break;
			}
			string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "FieldValue" + num.ToString(CultureInfo.InvariantCulture));
			((SPItem)itemById)[value] = value2;
			num++;
		}
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			((SPItem)itemById).Update();
		}
		catch (UnauthorizedAccessException)
		{
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected SPMember GetMemberFromPeoplePicker()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		SPMember val = null;
		PickerEntity val2 = null;
		val2 = ((!SPUtility.IsCompatibilityLevel15Up) ? ((PickerEntity)((EntityEditor)userPicker).ResolvedEntities[0]) : ((PickerEntity)peoplePicker.ResolvedEntities[0]));
		SPUser currentUser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
		if (val2.EntityData.ContainsKey(PeopleInfo.SPGroupId))
		{
			return (SPMember)(object)((UnsecuredLayoutsPageBase)this).Web.SiteGroups[val2.Key];
		}
		if (val2.EntityData.ContainsKey(PeopleInfo.SPUserId))
		{
			int num = int.Parse((string)val2.EntityData[PeopleInfo.SPUserId], CultureInfo.InvariantCulture);
			if (num == ((SPMember)currentUser).ID)
			{
				return (SPMember)(object)currentUser;
			}
			return (SPMember)(object)((UnsecuredLayoutsPageBase)this).Web.SiteUsers[val2.Key];
		}
		((UnsecuredLayoutsPageBase)this).Web.SiteUsers.Add(val2.Key, (string)val2.EntityData[PeopleInfo.Email], val2.DisplayText, "");
		return (SPMember)(object)((UnsecuredLayoutsPageBase)this).Web.SiteUsers[val2.Key];
	}
}
