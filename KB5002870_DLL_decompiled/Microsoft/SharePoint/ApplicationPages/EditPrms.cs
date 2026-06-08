using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class EditPrms : CBaseAclPage
{
	private int[] m_principalIds;

	protected override void InitPage()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		GetSelectedUsers();
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		GetSelectedRoles();
		IList checkedRoleIds = m_CheckedRoleIds;
		ListItem listItem = null;
		foreach (SPRoleDefinition item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions)
		{
			SPRoleDefinition val = item;
			if (((int)val.Type != 1 && (int)val.Type != 255) || checkedRoleIds.Contains(val.Id))
			{
				string text = SPEncode.HtmlEncode(val.Name);
				string text2 = SPUtility.AutoHyperLinking(((UnsecuredLayoutsPageBase)this).Web, val.Description);
				if (!string.IsNullOrEmpty(text2))
				{
					text = text + " - " + text2;
				}
				listItem = new ListItem(text, val.Id.ToString());
				if (checkedRoleIds != null && checkedRoleIds.Contains(val.Id))
				{
					listItem.Selected = true;
				}
				if ((int)val.Type == 1)
				{
					listItem.Enabled = false;
				}
				((ListControl)(object)cblRoles).Items.Add(listItem);
			}
		}
	}

	private void GetSelectedUsers()
	{
		string strValue = null;
		CUtil.GetRequiredQS((Page)(object)this, "sel", 10000u, out strValue);
		SPRoleAssignmentCollection roleAssignments = Securable.RoleAssignments;
		SPUserCollection users = roleAssignments.Users;
		SPGroupCollection groups = roleAssignments.Groups;
		bool flag = false;
		string[] array = strValue.Split(',');
		int[] array2 = new int[array.Length];
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			flag = false;
			if (i < array.Length - 1)
			{
				if (SPUtility.StsCompareStrings(array[i + 1], "user"))
				{
					flag = true;
					SPUser byLoginNoThrow = users.GetByLoginNoThrow(array[i]);
					i++;
					if (byLoginNoThrow != null)
					{
						array2[num++] = ((SPMember)byLoginNoThrow).ID;
					}
				}
				else if (SPUtility.StsCompareStrings(array[i + 1], "group"))
				{
					flag = true;
					try
					{
						SPGroup val = groups[array[i]];
						array2[num++] = ((SPMember)val).ID;
					}
					catch (SPException)
					{
					}
					i++;
				}
			}
			if (!flag)
			{
				array2[num++] = Convert.ToInt32(array[i]);
			}
		}
		m_principalIds = new int[num];
		for (int j = 0; j < m_principalIds.Length; j++)
		{
			m_principalIds[j] = array2[j];
		}
	}

	private void GetSelectedRoles()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		if ((int)m_auim == 2 || m_principalIds == null || m_principalIds.Length != 1)
		{
			return;
		}
		int num = m_principalIds[0];
		foreach (SPRoleAssignment item in (SPBaseCollection)Securable.RoleAssignments)
		{
			SPRoleAssignment val = item;
			if (((SPMember)val.Member).ID == num)
			{
				SPRoleDefinitionBindingCollection roleDefinitionBindings = val.RoleDefinitionBindings;
				m_CheckedRoleIds = new int[((SPBaseCollection)roleDefinitionBindings).Count];
				for (int i = 0; i < ((SPBaseCollection)roleDefinitionBindings).Count; i++)
				{
					m_CheckedRoleIds[i] = roleDefinitionBindings[i].Id;
				}
				break;
			}
		}
	}

	public void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("EditPrms.BtnOK_Click", 3549248u, 3549249u, TaggingUtilities.ReserveTag(6158347u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (!((Page)(object)this).IsValid)
			{
				return;
			}
			SPRoleDefinitionBindingCollection roleBindingsFromSelection = GetRoleBindingsFromSelection();
			SPRoleAssignmentCollection roleAssignments = Securable.RoleAssignments;
			IList principalIds = m_principalIds;
			foreach (SPRoleAssignment item in (SPBaseCollection)roleAssignments)
			{
				SPRoleAssignment val2 = item;
				if (principalIds.Contains(((SPMember)val2.Member).ID))
				{
					val2.ImportRoleDefinitionBindings(roleBindingsFromSelection);
					val2.Update();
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
		RedirectToUsersPage(null);
	}

	protected void ListUsers()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		IList principalIds = m_principalIds;
		SPRoleAssignmentCollection roleAssignments = Securable.RoleAssignments;
		foreach (SPRoleAssignment item in (SPBaseCollection)roleAssignments)
		{
			SPRoleAssignment val = item;
			SPPrincipal member = val.Member;
			if (principalIds.Contains(((SPMember)member).ID))
			{
				SPHttpUtility.NoEncode((object)(SPHttpUtility.HtmlEncode(member.Name) + "<br />"), ((Page)(object)this).Response.Output);
			}
		}
	}
}
