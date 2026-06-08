using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class CheckPerm : CBaseAclPage
{
	protected const string colPermissonsName = "PermName";

	protected const string colGivenType = "GivenVia";

	protected const string colAllowDeny = "AllowDeny";

	protected const string colOperation = "Operation";

	protected const string colOperationDescription = "OperationDescription";

	protected PeopleEditor userPicker;

	protected ClientPeoplePicker peoplePicker;

	protected InputFormSection IfsGivePermissions;

	protected Label lbGivenPermsTitle;

	protected Label lbOtherPermsTitle;

	protected Label lbAnonyPermsTitle;

	protected Label lbAnonyPermsDesc;

	protected Label lbNoGivenPerms;

	protected Label lbErrorMsg;

	protected Label lbAddToLocalWarning;

	protected Button btnCheckPermClose;

	protected HtmlTableRow trGivenPermsTitle;

	protected HtmlTableRow trOtherPermsTitle;

	protected HtmlTableRow trAnonyPermsTitle;

	protected SPGridView rptrGivenPerms;

	protected SPGridView rptrOtherPerms;

	private SPPermissionInfo userPermissionInfo;

	private SPUserInfo userInfo;

	private PickerEntity entity;

	private DataTable dtGivenPermissions;

	private DataTable dtOtherPermissions;

	private bool bIsSPGroup;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4611686018427387904L;

	protected override void InitPage()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (((Page)(object)this).IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		if (Securable == null)
		{
			ULS.SendTraceTag(9183622u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Securable is null.");
		}
		if (!Securable.DoesUserHavePermissions((SPBasePermissions)4611686018427387904L))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		string text = null;
		try
		{
			text = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "users");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9183623u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Unexpected error when attempting to retrieve users from request: {0}", new object[1] { ex });
		}
		if (!string.IsNullOrWhiteSpace(text) && !((Page)(object)this).IsPostBack)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				if (peoplePicker == null)
				{
					ULS.SendTraceTag(9183624u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "peoplePicker is null.");
				}
				peoplePicker.InitialUserAccounts = text;
			}
			else
			{
				if (userPicker == null)
				{
					ULS.SendTraceTag(9183625u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "userPicker is null.");
				}
				userPicker.CommaSeparatedAccounts = text;
			}
			BtnCheckPerm_Click(null, null);
		}
		if (((UnsecuredLayoutsPageBase)this).Web.Site.CompatibilityLevel >= 15)
		{
			if (btnCheckPermClose == null)
			{
				ULS.SendTraceTag(9183626u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "btnCheckPermClose is null.");
			}
			btnCheckPermClose.Attributes.Add("onclick", SPHttpUtility.NoEncode(ButtonHelpers.GetCancelButtonOnClick(((Control)(object)this).Page, ((Control)(object)this).Context)));
			if (peoplePicker == null)
			{
				ULS.SendTraceTag(9183627u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "peoplePicker is null.");
			}
			peoplePicker.SetFocus = true;
		}
		else
		{
			if (userPicker == null)
			{
				ULS.SendTraceTag(9183628u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "userPicker is null.");
			}
			((EntityEditor)userPicker).SetFocus();
		}
	}

	private void InitializeDataTable()
	{
		dtGivenPermissions = new DataTable();
		dtGivenPermissions.Columns.Add(new DataColumn("PermName", typeof(string)));
		dtGivenPermissions.Columns.Add(new DataColumn("GivenVia", typeof(string)));
		if (!bIsSPGroup)
		{
			dtOtherPermissions = new DataTable();
			dtOtherPermissions.Columns.Add(new DataColumn("AllowDeny", typeof(string)));
			dtOtherPermissions.Columns.Add(new DataColumn("Operation", typeof(string)));
			dtOtherPermissions.Columns.Add(new DataColumn("OperationDescription", typeof(string)));
		}
	}

	private void ShowEffectivePermissions()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Invalid comparison between Unknown and I4
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Invalid comparison between Unknown and I8
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Expected I4, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Invalid comparison between Unknown and I8
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Invalid comparison between Unknown and I8
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Invalid comparison between Unknown and I8
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Invalid comparison between Unknown and I8
		InitializeDataTable();
		SPBasePermissions val = (SPBasePermissions)0;
		SPBasePermissions val2 = (SPBasePermissions)0;
		if (!bIsSPGroup)
		{
			userPermissionInfo = Securable.GetUserEffectivePermissionInfo(userInfo.LoginName);
			val2 = userPermissionInfo.Permissions;
			Collection<SPRoleAssignment> roleAssignments = userPermissionInfo.RoleAssignments;
			lbGivenPermsTitle.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("checkperm_givenpermstitle", new object[1] { userInfo.Name }));
			if (userInfo.Name != userInfo.LoginName)
			{
				lbGivenPermsTitle.Text += SPHttpUtility.HtmlEncode(SPResource.GetString("checkperm_givenpermstitlelogin", new object[1] { userInfo.LoginName }));
			}
			lbNoGivenPerms.Text = SPResource.GetString("CheckPermNoRoleAssignment", new object[0]);
			trGivenPermsTitle.Visible = true;
			lbGivenPermsTitle.Visible = true;
			if (roleAssignments.Count > 0)
			{
				foreach (SPRoleAssignment item in roleAssignments)
				{
					DataRow dataRow = dtGivenPermissions.NewRow();
					SPPrincipal member = item.Member;
					foreach (SPRoleDefinition item2 in (SPBaseCollection)item.RoleDefinitionBindings)
					{
						SPRoleDefinition val3 = item2;
						val |= val3.BasePermissions;
					}
					bool limitedAccessDetected = false;
					string text = CBaseAclPage.StrGetRoles(item.RoleDefinitionBindings, includeLimitedAccessUsers: true, out limitedAccessDetected);
					if (string.IsNullOrEmpty(text))
					{
						continue;
					}
					dataRow["PermName"] = SPHttpUtility.HtmlEncode(text);
					SPGroup val4 = (SPGroup)(object)((member is SPGroup) ? member : null);
					if (val4 != null)
					{
						if (!val4.Hidden)
						{
							dataRow["GivenVia"] = SPHttpUtility.HtmlEncode(SPResource.GetString("CheckPermGivenThroughSPGroup", new object[1] { ((SPPrincipal)val4).Name }));
						}
					}
					else
					{
						SPUser val5 = (SPUser)(object)((member is SPUser) ? member : null);
						if (!((SPPrincipal)val5).IsHiddenInUI)
						{
							if (val5.IsDomainGroup && ((SPPrincipal)val5).LoginName != userInfo.LoginName)
							{
								string value = SPHttpUtility.HtmlEncode(((SPPrincipal)val5).Name);
								if (string.IsNullOrEmpty(value))
								{
									value = ((SPPrincipal)val5).LoginName;
								}
								dataRow["GivenVia"] = SPHttpUtility.HtmlEncode(SPResource.GetString("CheckPermGivenThroughDomainGroup", new object[2]
								{
									((SPPrincipal)val5).Name,
									((SPPrincipal)val5).LoginName
								}));
							}
							else
							{
								dataRow["GivenVia"] = SPResource.GetString("CheckPermGivenDirectly", new object[0]);
							}
						}
					}
					dtGivenPermissions.Rows.Add(dataRow);
				}
			}
		}
		else
		{
			SPGroup val6 = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups[userInfo.LoginName];
			SPRoleAssignment val7 = null;
			try
			{
				val7 = Securable.RoleAssignments.GetAssignmentByPrincipal((SPPrincipal)(object)val6);
			}
			catch (ArgumentException)
			{
			}
			trGivenPermsTitle.Visible = true;
			lbGivenPermsTitle.Visible = true;
			lbGivenPermsTitle.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("checkperm_spgroupgivenpermstitle", new object[1] { ((SPPrincipal)val6).Name }));
			if (val7 != null)
			{
				bool limitedAccessDetected2 = false;
				string text2 = CBaseAclPage.StrGetRoles(val7.RoleDefinitionBindings, includeLimitedAccessUsers: true, out limitedAccessDetected2);
				DataRow dataRow2 = dtGivenPermissions.NewRow();
				dataRow2["GivenVia"] = SPResource.GetString("CheckPermGivenDirectly", new object[0]);
				dataRow2["PermName"] = SPHttpUtility.HtmlEncode(text2);
				dtGivenPermissions.Rows.Add(dataRow2);
			}
		}
		if (dtGivenPermissions.Rows.Count == 0)
		{
			((Control)(object)rptrGivenPerms).Visible = false;
			lbNoGivenPerms.Visible = true;
			lbNoGivenPerms.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("checkperm_nogivenpermissionmsg", new object[0]));
		}
		else
		{
			((BaseDataBoundControl)(object)rptrGivenPerms).DataSource = dtGivenPermissions;
			((Control)(object)rptrGivenPerms).DataBind();
			((GridView)(object)rptrGivenPerms).ShowHeader = false;
			((Control)(object)rptrGivenPerms).Visible = true;
			lbNoGivenPerms.Visible = false;
		}
		string text3 = string.Empty;
		SPBasePermissions val8 = (SPBasePermissions)0;
		SPBasePermissions val9 = (SPBasePermissions)0;
		if ((int)m_auim != 2 && !(((UnsecuredLayoutsPageBase)this).Site.WebApplication is SPAdministrationWebApplication) && ((UnsecuredLayoutsPageBase)this).Site.IISAllowsAnonymous && SPSecurity.WebConfigAllowsAnonymous)
		{
			AclUIMode auim = m_auim;
			switch ((int)auim)
			{
			case 1:
			case 3:
				val8 = m_list.AnonymousPermMask64;
				break;
			case 0:
				val8 = ((UnsecuredLayoutsPageBase)this).Web.AnonymousPermMask64;
				break;
			case 4:
			case 5:
			case 6:
			case 7:
			{
				SPSecurableObject securable = Securable;
				SPListItem listItem = (SPListItem)(object)((securable is SPListItem) ? securable : null);
				val8 = GetItemAnonymousPermission(listItem);
				break;
			}
			}
			val9 = (SPBasePermissions)((val8 | (SPBasePermissions)base.ApplicationPolicies[1]) & ~(SPBasePermissions)base.ApplicationPolicies[2] & (SPBasePermissions)base.ApplicationPolicies[0]);
			text3 = GetPermissionString(val9);
		}
		if (string.IsNullOrEmpty(text3))
		{
			trAnonyPermsTitle.Visible = false;
			lbAnonyPermsTitle.Visible = false;
			lbAnonyPermsDesc.Visible = false;
		}
		else
		{
			lbAnonyPermsDesc.Text = text3;
			trAnonyPermsTitle.Visible = true;
			lbAnonyPermsTitle.Visible = true;
			lbAnonyPermsDesc.Visible = true;
		}
		if (bIsSPGroup)
		{
			return;
		}
		SPBasePermissions val10 = (SPBasePermissions)(val2 & val);
		SPBasePermissions val11 = (SPBasePermissions)(val ^ val10);
		SPBasePermissions val12 = (SPBasePermissions)(val2 ^ val10);
		if ((long)val11 != 0 || (long)val12 != 0)
		{
			CPerms.PermNameDescMap[] permNameDesc = CPerms.permNameDesc;
			for (int i = 0; i < permNameDesc.Length; i++)
			{
				CPerms.PermNameDescMap permNameDescItem = permNameDesc[i];
				if ((long)(permNameDescItem.BasePerm & val8) == 0)
				{
					if ((long)(permNameDescItem.BasePerm & val12) != 0)
					{
						AddRowToOtherPermissionsTable(dtOtherPermissions, permNameDescItem, allowPerm: true);
					}
					else if ((long)(permNameDescItem.BasePerm & val11) != 0)
					{
						AddRowToOtherPermissionsTable(dtOtherPermissions, permNameDescItem, allowPerm: false);
					}
				}
			}
		}
		lbOtherPermsTitle.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("checkperm_otherpermstitle", new object[2] { userInfo.Name, userInfo.LoginName }));
		HandleAddToLocalPermissions();
		if (dtOtherPermissions.Rows.Count == 0)
		{
			((Control)(object)rptrOtherPerms).Visible = false;
			trOtherPermsTitle.Visible = false;
			lbOtherPermsTitle.Visible = false;
		}
		else
		{
			dtOtherPermissions.DefaultView.Sort = "AllowDeny ASC";
			((BaseDataBoundControl)(object)rptrOtherPerms).DataSource = dtOtherPermissions;
			((Control)(object)rptrOtherPerms).DataBind();
			((Control)(object)rptrOtherPerms).Visible = true;
			trOtherPermsTitle.Visible = true;
			lbOtherPermsTitle.Visible = true;
		}
		if (dtGivenPermissions.Rows.Count == 0 && dtOtherPermissions.Rows.Count == 0)
		{
			lbNoGivenPerms.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("checkperm_nopermissionmsg", new object[0]));
		}
	}

	private void HandleAddToLocalPermissions()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		bool showWarning = false;
		SPListItem listItem = default(SPListItem);
		ref SPListItem reference = ref listItem;
		SPSecurableObject securable = Securable;
		reference = (SPListItem)(object)((securable is SPListItem) ? securable : null);
		SPSecurableObject securable2 = Securable;
		SPList val = (SPList)(object)((securable2 is SPList) ? securable2 : null);
		if ((listItem == null && val == null) || string.IsNullOrEmpty(userInfo.LoginName))
		{
			return;
		}
		SPBasePermissions parentPermissionsNeeded = (SPBasePermissions)69632;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected O, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Invalid comparison between Unknown and I8
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			string url = ((UnsecuredLayoutsPageBase)this).Web.Site.Url;
			Guid iD = ((UnsecuredLayoutsPageBase)this).Web.ID;
			SPSite val2 = new SPSite(url);
			try
			{
				SPWeb val3 = val2.OpenWeb(iD);
				try
				{
					if (val3 != null)
					{
						SPBasePermissions userEffectivePermissions = ((SPSecurableObject)val3).GetUserEffectivePermissions(userInfo.LoginName);
						if ((long)(userEffectivePermissions & 0x10000) == 0)
						{
							showWarning = true;
						}
					}
					if (listItem != null && !showWarning)
					{
						string serverRelativeUrl = listItem.ParentList.RootFolder.ServerRelativeUrl;
						SPList list = val3.GetList(serverRelativeUrl);
						if (list != null)
						{
							SPBasePermissions userEffectivePermissions2 = ((SPSecurableObject)list).GetUserEffectivePermissions(userInfo.LoginName);
							if ((SPBasePermissions)(userEffectivePermissions2 & parentPermissionsNeeded) != parentPermissionsNeeded)
							{
								showWarning = true;
							}
						}
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		});
		if (showWarning)
		{
			lbAddToLocalWarning.Visible = true;
			if (listItem != null)
			{
				lbAddToLocalWarning.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("checkperm_addtolocal_item_msg", new object[0]));
			}
			else if (val != null)
			{
				lbAddToLocalWarning.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("checkperm_addtolocal_list_msg", new object[0]));
			}
		}
	}

	private void AddRowToOtherPermissionsTable(DataTable dtOtherPermissions, CPerms.PermNameDescMap permNameDescItem, bool allowPerm)
	{
		DataRow dataRow = dtOtherPermissions.NewRow();
		if (allowPerm)
		{
			dataRow["AllowDeny"] = SPResource.GetString("CheckPermAllow", new object[0]);
		}
		else
		{
			dataRow["AllowDeny"] = SPResource.GetString("CheckPermDeny", new object[0]);
		}
		dataRow["Operation"] = ((UnsecuredLayoutsPageBase)this).GetResourceString(permNameDescItem.PermName, new object[0]);
		dataRow["OperationDescription"] = ((UnsecuredLayoutsPageBase)this).GetResourceString(permNameDescItem.PermDesc, new object[0]);
		dtOtherPermissions.Rows.Add(dataRow);
	}

	public void BtnCheckPerm_Click(object sender, EventArgs e)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		if (Securable == null)
		{
			lbErrorMsg.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("checkperm_unknowscope_msg", new object[0]));
			lbErrorMsg.Visible = true;
			HidePermTables();
			return;
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			if (peoplePicker.ResolvedEntities.Count == 1 && peoplePicker.IsValid)
			{
				entity = (PickerEntity)peoplePicker.ResolvedEntities[0];
			}
		}
		else if (((EntityEditor)userPicker).ResolvedEntities.Count == 1 && ((EntityEditor)userPicker).IsValid)
		{
			entity = (PickerEntity)((EntityEditor)userPicker).ResolvedEntities[0];
		}
		if (entity != null)
		{
			userInfo = default(SPUserInfo);
			userInfo.LoginName = entity.Key;
			userInfo.Email = (string)entity.EntityData[PeopleInfo.Email];
			userInfo.Name = entity.DisplayText;
			userInfo.Notes = string.Empty;
			if (entity.EntityData.ContainsKey(PeopleInfo.SPGroupId))
			{
				bIsSPGroup = true;
			}
			else
			{
				bIsSPGroup = false;
			}
			ShowEffectivePermissions();
		}
		else
		{
			HidePermTables();
		}
	}

	private void HidePermTables()
	{
		((Control)(object)rptrGivenPerms).Visible = false;
		((Control)(object)rptrOtherPerms).Visible = false;
		trGivenPermsTitle.Visible = false;
		trOtherPermsTitle.Visible = false;
		lbNoGivenPerms.Visible = false;
		trAnonyPermsTitle.Visible = false;
		lbAnonyPermsDesc.Visible = false;
	}
}
