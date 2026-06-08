using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class EditGroup : CBaseNewGroup
{
	protected HtmlInputHidden hdnGrpName;

	protected HtmlInputHidden hdnGrpHasRoleAssignment;

	protected override void InitPage()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Expected I4, but got Unknown
		((Page)(object)this).Trace.Write("Initialising EditGroup", "");
		base.InitPage();
		CUtil.GetRequiredQS((Page)(object)this, "Group", out m_strGrpName);
		((Page)(object)this).Trace.Write("Group = ", m_strGrpName);
		SPGroup val = null;
		val = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups[m_strGrpName];
		if (!CUtil.FIsValidPrincipal((SPPrincipal)(object)val))
		{
			throw new SPException(SPResource.GetString("GrpAbsent", new object[1] { m_strGrpName }));
		}
		if (!val.CanCurrentUserManageGroup)
		{
			throw new SPException(SPResource.GetString("NotGrpOwner", new object[1] { m_strGrpName }));
		}
		hdnGrpName.Value = ((SPPrincipal)val).Name;
		txtGrpName.Text = ((SPPrincipal)val).Name;
		SPListItem itemById = ((UnsecuredLayoutsPageBase)this).Web.SiteUserInfoList.GetItemById(((SPMember)val).ID, true);
		string text = (string)((SPItem)itemById)["Notes"];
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
				((TextBox)(object)txtGrpDescription).Text = ((text == null) ? string.Empty : text.Replace("\u00a0", "&#160;"));
				if (!string.IsNullOrEmpty(((TextBox)(object)txtGrpDescription).Text) && ((TextBox)(object)txtGrpDescription).Text.Contains("&#"))
				{
					((TextBox)(object)txtGrpDescription).Text = Regex.Replace(((TextBox)(object)txtGrpDescription).Text, "&#(\\d+);", delegate(Match match)
					{
						if (match.Groups[1].Success && int.TryParse(match.Groups[1].Value, out var result))
						{
							try
							{
								return char.ConvertFromUtf32(result);
							}
							catch (Exception)
							{
								ULS.SendTraceTag(529073058u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Failed to convert the UTF-32 character code to a character.");
							}
						}
						return match.Value;
					});
				}
			}
			else
			{
				((TextBox)(object)txtGrpDescription).Text = text;
			}
		}
		SPMember owner = val.Owner;
		SPPrincipal principalAsResolveEntity = (SPPrincipal)(object)((owner is SPPrincipal) ? owner : null);
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			peoplePicker.SetPrincipalAsResolveEntity(principalAsResolveEntity);
		}
		else
		{
			userPicker.SetPrincipalAsResolveEntity(principalAsResolveEntity);
		}
		RadAllowRequestToJoinLeaveYes.Checked = val.AllowRequestToJoinLeave;
		RadAllowRequestToJoinLeaveNo.Checked = !val.AllowRequestToJoinLeave;
		RadAutoAcceptRequestYes.Checked = val.AutoAcceptRequestToJoinLeave;
		RadAutoAcceptRequestNo.Checked = !val.AutoAcceptRequestToJoinLeave;
		RadViewMembershipGroupMembers.Checked = val.OnlyAllowMembersViewMembership;
		RadViewMembershipEveryone.Checked = !val.OnlyAllowMembersViewMembership;
		RadEditMembershipGroupOwner.Checked = !val.AllowMembersEditMembership;
		RadEditMembershipGroupMembers.Checked = val.AllowMembersEditMembership;
		TxtRequestEmail.Text = val.RequestToJoinLeaveEmailSetting;
		if (!base.DistributionGroupsAvailable)
		{
			return;
		}
		try
		{
			if (string.IsNullOrEmpty(val.DistributionGroupAlias))
			{
				CreateDLFalse.Checked = true;
			}
			else
			{
				CreateDLFalse.Checked = false;
				CreateDLTrue.Checked = true;
				DLAlias.Text = val.DistributionGroupAlias;
			}
			SPDistributionGroupJobData distributionGroupPendingJobData = val.DistributionGroupPendingJobData;
			if (distributionGroupPendingJobData != null)
			{
				SPDistributionGroupJobType jobType = distributionGroupPendingJobData.JobType;
				switch ((int)jobType)
				{
				case 0:
					DLStatus.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", "editgrp_DLStatus_create_pending"));
					break;
				case 1:
					DLStatus.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", "editgrp_DLStatus_rename_pending"));
					break;
				default:
					DLStatus.Text = null;
					break;
				}
			}
			else if (val.DistributionGroupErrorMessage != null)
			{
				DLStatus.Text = SPHttpUtility.HtmlEncode(val.DistributionGroupErrorMessage);
			}
			else
			{
				DLStatus.Text = null;
			}
			CreateArchiveCheckBoxes();
			ReadOnlyCollection<SPList> distributionGroupArchives = val.GetDistributionGroupArchives(((UnsecuredLayoutsPageBase)this).Web);
			bool flag = false;
			foreach (SPList item in distributionGroupArchives)
			{
				try
				{
					if (!string.IsNullOrEmpty(item.EmailAlias))
					{
						ArchiveListExistingLists.Items.FindByValue(item.ID.ToString()).Selected = true;
						flag = true;
					}
				}
				catch (ArgumentOutOfRangeException)
				{
				}
			}
			if (flag)
			{
				ArchiveListExisting.Checked = true;
			}
			else
			{
				ArchiveListNone.Checked = true;
			}
			LabelArchiveOtherWeb.Visible = val.HasArchiveListsOnOtherWebs(((UnsecuredLayoutsPageBase)this).Web);
		}
		catch (Exception)
		{
		}
	}

	protected override int DoOperation()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(3549214u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "EditGroup.DoOperation: start");
		((Page)(object)this).Trace.Write("Editing Group", "");
		if (RadAllowRequestToJoinLeaveYes.Checked && !RadAutoAcceptRequestYes.Checked && !SPUtility.IsEmailServerSet(((UnsecuredLayoutsPageBase)this).Web))
		{
			throw new SPException(SPResource.GetString("RequestJoinLeaveGroupEmailServerSettingsInvalid", new object[0]));
		}
		SPGroup val = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups[hdnGrpName.Value];
		if (val != null)
		{
			if (((SPPrincipal)val).Name != m_strGrpName)
			{
				((SPPrincipal)val).Name = m_strGrpName;
			}
			SPMember val2 = (val.Owner = GetMemberFromPeoplePicker());
			val.AllowRequestToJoinLeave = RadAllowRequestToJoinLeaveYes.Checked;
			val.AutoAcceptRequestToJoinLeave = RadAutoAcceptRequestYes.Checked;
			val.OnlyAllowMembersViewMembership = RadViewMembershipGroupMembers.Checked;
			val.AllowMembersEditMembership = RadEditMembershipGroupMembers.Checked;
			ULS.SendTraceTag(3549215u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "EditGroup.DoOperation: Setting following properties/value pairs '{0}={1}' '{2}={3}' '{4}={5}' '{6}={7}' '{8}={9}'", new object[10] { "AllowRequestToJoinLeave", RadAllowRequestToJoinLeaveYes.Checked, "AutoAcceptRequestToJoinLeave", RadAutoAcceptRequestYes.Checked, "OnlyAllowMembersViewMembership", RadViewMembershipGroupMembers.Checked, "AllowMembersEditMembership", RadEditMembershipGroupMembers.Checked, "Owner", val2 });
			if (RadAllowRequestToJoinLeaveYes.Checked && !RadAutoAcceptRequestYes.Checked)
			{
				val.RequestToJoinLeaveEmailSetting = TxtRequestEmail.Text.Trim();
			}
			val.ClearDistributionGroupErrorMessage();
			if (base.DistributionGroupsAvailable)
			{
				ErrorPage.SetupInfoForMessageContainingLink(((Control)(object)this).Context, "GroupDistributionGroupErrorMessageContainingLink", "GroupSettingsPage", ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/editgrp.aspx?Group=" + SPHttpUtility.UrlKeyValueEncode(((SPPrincipal)val).Name)));
				if (CreateDLTrue.Checked)
				{
					if (string.IsNullOrEmpty(val.DistributionGroupAlias))
					{
						val.CreateDistributionGroup(DLAlias.Text);
					}
					else if (DLAlias.Text != val.DistributionGroupAlias)
					{
						val.RenameDistributionGroup(DLAlias.Text);
					}
					ULS.SendTraceTag(3549216u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "EditGroup.DoOperation: ArchiveListExisting.Checked = {0}", new object[1] { ArchiveListExisting.Checked });
					if (ArchiveListExisting.Checked)
					{
						List<SPList> list = new List<SPList>();
						foreach (ListItem item in ArchiveListExistingLists.Items)
						{
							if (item.Selected)
							{
								list.Add(((UnsecuredLayoutsPageBase)this).Web.Lists[new Guid(item.Value)]);
							}
						}
						val.SetDistributionGroupArchives(new ReadOnlyCollection<SPList>(list), ((UnsecuredLayoutsPageBase)this).Web);
					}
					else if (ArchiveListNew.Checked)
					{
						CreateNewArchiveList(val, ((UnsecuredLayoutsPageBase)this).Web, ArchiveListNewName.Text);
					}
					else
					{
						val.SetDistributionGroupArchives(new ReadOnlyCollection<SPList>(new List<SPList>()), ((UnsecuredLayoutsPageBase)this).Web);
					}
				}
				else if (CreateDLFalse.Checked && !string.IsNullOrEmpty(val.DistributionGroupAlias))
				{
					val.DeleteDistributionGroup();
				}
				ErrorPage.CleanupInfoForMessageContainingLink(((Control)(object)this).Context);
			}
			val.Update();
		}
		UpdateAdditionalProperties(((SPMember)val).ID);
		ULS.SendTraceTag(3549217u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "EditGroup.DoOperation: success");
		return 0;
	}

	protected void BtnDelete_Click(object sender, EventArgs e)
	{
		ULS.SendTraceTag(3549218u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "EditGroup.BtnDelete_Click: start");
		CUtil.GetRequiredQS((Page)(object)this, "Group", out var strValue);
		((UnsecuredLayoutsPageBase)this).Web.SiteGroups.Remove(strValue);
		ULS.SendTraceTag(3549219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "EditGroup.BtnDelete_Click: success");
		SPUtility.Redirect("people.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
