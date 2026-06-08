using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class NewGroup : CBaseNewGroup
{
	protected InputFormSection InputFormSectionPermission;

	protected InputFormCheckBoxList CblRoles;

	protected Label LabelWebUrl;

	protected PlaceHolder PanelWarning;

	protected bool CanGrantPermission
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)this).Web.IsRootWeb || ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).HasUniqueRoleAssignments)
			{
				return ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)33554432);
			}
			return false;
		}
	}

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 0x1000000);

	public NewGroup()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Control)(object)InputFormSectionPermission).Visible = CanGrantPermission;
	}

	protected override void InitPage()
	{
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		base.InitPage();
		LabelWebUrl.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).Web.Url);
		SPUser currentUser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			peoplePicker.SetPrincipalAsResolveEntity((SPPrincipal)(object)currentUser);
		}
		else
		{
			userPicker.SetPrincipalAsResolveEntity((SPPrincipal)(object)currentUser);
		}
		TxtRequestEmail.Text = currentUser.Email;
		if (base.DistributionGroupsAvailable)
		{
			CreateDLFalse.Checked = true;
			CreateArchiveCheckBoxes();
			ArchiveListNone.Checked = true;
			LabelArchiveOtherWeb.Visible = false;
		}
		if (CanGrantPermission)
		{
			foreach (SPRoleDefinition item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions)
			{
				SPRoleDefinition val = item;
				if ((int)val.Type != 1 && (int)val.Type != 255)
				{
					ListItem listItem = new ListItem();
					listItem.Text = SPHttpUtility.HtmlEncode(val.Name) + " - " + SPHttpUtility.HtmlEncode(val.Description);
					listItem.Value = val.Id.ToString(CultureInfo.InvariantCulture);
					((ListControl)(object)CblRoles).Items.Add(listItem);
				}
			}
		}
		PanelWarning.Visible = !base.HasUniqueRoleAssignments;
		SPFieldMultiLineText val2 = null;
		try
		{
			SPField val3 = ((UnsecuredLayoutsPageBase)this).Web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
			val2 = (SPFieldMultiLineText)(object)((val3 is SPFieldMultiLineText) ? val3 : null);
		}
		catch (ArgumentException)
		{
		}
		if (val2 != null)
		{
			txtGrpDescription.RichText = val2.RichText;
			if (val2.RichText)
			{
				txtGrpDescription.AllowHyperlink = val2.AllowHyperlink;
				txtGrpDescription.RichTextMode = val2.RichTextMode;
			}
		}
	}

	protected override int DoOperation()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		if (((UnsecuredLayoutsPageBase)this).Site != null)
		{
			ULS.SendTraceTag(3549250u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "NewGroup.DoOperation: start");
			if (RadAllowRequestToJoinLeaveYes.Checked && !RadAutoAcceptRequestYes.Checked && !SPUtility.IsEmailServerSet(((UnsecuredLayoutsPageBase)this).Web))
			{
				throw new SPException(SPResource.GetString("RequestJoinLeaveGroupEmailServerSettingsInvalid", new object[0]));
			}
			SPGroupCollection siteGroups = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups;
			if (siteGroups != null)
			{
				SPUser currentUser = CUtil.GetCurrentUser((Page)(object)this, ((UnsecuredLayoutsPageBase)this).Web);
				SPMember memberFromPeoplePicker = GetMemberFromPeoplePicker();
				siteGroups.Add(m_strGrpName, (SPMember)(object)currentUser, currentUser, "");
				SPGroup val = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups[m_strGrpName];
				if (CanGrantPermission)
				{
					SPRoleDefinitionBindingCollection val2 = new SPRoleDefinitionBindingCollection();
					SPRoleDefinitionCollection roleDefinitions = ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions;
					foreach (ListItem item in ((ListControl)(object)CblRoles).Items)
					{
						if (item.Selected)
						{
							val2.Add(roleDefinitions.GetById(int.Parse(item.Value)));
						}
					}
					if (((SPBaseCollection)val2).Count != 0)
					{
						SPRoleAssignment val3 = new SPRoleAssignment((SPPrincipal)(object)val);
						val3.ImportRoleDefinitionBindings(val2);
						((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).RoleAssignments.Add(val3);
					}
				}
				string text = ((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_associategroups"] as string;
				List<int> list = (string.IsNullOrEmpty(text) ? new List<int>() : PeopleGroupPageBase.ParseAssociateGroupsFromString(text));
				list.Add(((SPMember)val).ID);
				text = PeopleGroupPageBase.ConvertAssociateGroupsToString(list);
				((UnsecuredLayoutsPageBase)this).Web.Request.SetWebAssociatedGroups(((UnsecuredLayoutsPageBase)this).Web.Url, text);
				UpdateAdditionalProperties(((SPMember)val).ID);
				val.AllowRequestToJoinLeave = RadAllowRequestToJoinLeaveYes.Checked;
				val.AutoAcceptRequestToJoinLeave = RadAutoAcceptRequestYes.Checked;
				val.OnlyAllowMembersViewMembership = RadViewMembershipGroupMembers.Checked;
				val.AllowMembersEditMembership = RadEditMembershipGroupMembers.Checked;
				if (RadAllowRequestToJoinLeaveYes.Checked && !RadAutoAcceptRequestYes.Checked)
				{
					val.RequestToJoinLeaveEmailSetting = TxtRequestEmail.Text.Trim();
				}
				val.Owner = memberFromPeoplePicker;
				val.Update();
				if (base.DistributionGroupsAvailable)
				{
					ErrorPage.SetupInfoForMessageContainingLink(((Control)(object)this).Context, "GroupDistributionGroupErrorMessageContainingLink", "GroupSettingsPage", ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "/editgrp.aspx?Group=" + SPHttpUtility.UrlKeyValueEncode(((SPPrincipal)val).Name)));
					if (CreateDLTrue.Checked)
					{
						val.CreateDistributionGroup(DLAlias.Text);
						ULS.SendTraceTag(3549251u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "NewGroup.DoOperation: ArchiveListExisting.Checked = {0}", new object[1] { ArchiveListExisting.Checked });
						if (ArchiveListExisting.Checked)
						{
							List<SPList> list2 = new List<SPList>();
							foreach (ListItem item2 in ArchiveListExistingLists.Items)
							{
								if (item2.Selected)
								{
									list2.Add(((UnsecuredLayoutsPageBase)this).Web.Lists[new Guid(item2.Value)]);
								}
							}
							val.SetDistributionGroupArchives(new ReadOnlyCollection<SPList>(list2), ((UnsecuredLayoutsPageBase)this).Web);
							val.Update();
						}
						else if (ArchiveListNew.Checked)
						{
							CreateNewArchiveList(val, ((UnsecuredLayoutsPageBase)this).Web, ArchiveListNewName.Text);
							val.Update();
						}
					}
					ErrorPage.CleanupInfoForMessageContainingLink(((Control)(object)this).Context);
				}
			}
			ULS.SendTraceTag(3549252u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "NewGroup.DoOperation: success");
		}
		return 0;
	}
}
