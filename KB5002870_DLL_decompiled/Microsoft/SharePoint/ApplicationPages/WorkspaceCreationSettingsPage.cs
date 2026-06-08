using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class WorkspaceCreationSettingsPage : WebAdminPageBase
{
	protected Label LabelWebTitle;

	protected RadioButton RadioPermInherited;

	protected RadioButton RadioPermUnique;

	protected Repeater rptrRoles;

	protected HtmlInputHidden hdnSelRolesList;

	protected HtmlInputHidden hdnRmvRolesList;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4611686018427387904L;

	protected override void OnLoad(EventArgs e)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I8
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		SPUtility.EnsureAuthentication();
		if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).HasUniqueRoleAssignments)
		{
			throw new SPException(SPResource.GetString("InheritedWeb", new object[0]));
		}
		if ((long)(((UnsecuredLayoutsPageBase)this).Web.Site.ApplicationRightsMask & 0x800000) == 0)
		{
			throw new SPException(SPResource.GetString("WorkspaceCreationDisabled", new object[0]));
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			ListRoles();
		}
	}

	private void ListRoles()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Invalid comparison between Unknown and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Invalid comparison between Unknown and I8
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Invalid comparison between Unknown and I8
		SPRoleDefinitionCollection roleDefinitions = ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions;
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("RoleName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("RoleDesc", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Disabled", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Checked", typeof(string)));
		foreach (SPRoleDefinition item in (SPBaseCollection)roleDefinitions)
		{
			SPRoleDefinition val = item;
			if ((int)val.Type != 5 && (int)val.Type != 1 && (long)(val.BasePermissions & 0x4000000) != 0)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["RoleName"] = val.Name;
				dataRow["RoleDesc"] = SPUtility.AutoHyperLinking(((UnsecuredLayoutsPageBase)this).Web, CUtil.GetString(val.Description));
				dataRow["Checked"] = (((long)(val.BasePermissions & 0x800000) == 0) ? "" : "Checked");
				dataTable.Rows.Add(dataRow);
			}
		}
		rptrRoles.DataSource = dataTable;
		rptrRoles.DataBind();
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		_ = ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions;
		string value = hdnSelRolesList.Value;
		string value2 = hdnRmvRolesList.Value;
		string[] array = null;
		string[] array2 = null;
		char[] rgchDelim = new char[1] { ',' };
		array = CUtil.RgStrGetValues(((Page)(object)this).Server.UrlDecode(value), rgchDelim);
		if (array != null)
		{
			SPRoleDefinition val = null;
			for (int i = 0; i < array.Length; i++)
			{
				val = ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions[array[i]];
				SPRoleDefinition obj = val;
				obj.BasePermissions = (SPBasePermissions)(obj.BasePermissions | 0x800000);
				val.Update();
			}
		}
		array2 = CUtil.RgStrGetValues(((Page)(object)this).Server.UrlDecode(value2), rgchDelim);
		if (array2 != null)
		{
			SPRoleDefinition val2 = null;
			for (int j = 0; j < array2.Length; j++)
			{
				val2 = ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions[array2[j]];
				SPRoleDefinition obj2 = val2;
				obj2.BasePermissions = (SPBasePermissions)(obj2.BasePermissions & -8388609);
				val2.Update();
			}
		}
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
