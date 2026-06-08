using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationPages.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class WebRoles : WebAdminPageBase
{
	protected Repeater rptrRoles;

	protected HtmlInputHidden hdnDelRolesList;

	protected HtmlInputHidden hdnOperation;

	protected HyperLink linkManageRolesOnParent;

	protected ActionBar actionBarParent;

	protected ToolBar onetidGrpsTB;

	protected ToolBar onetidGrpsTB2;

	protected Label lbPageDescription;

	protected bool bUserCanManagePermissions;

	protected bool bShowCheckbox;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4611686018427387904L;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (((Page)(object)this).IsPostBack)
		{
			string value = hdnOperation.Value;
			if (CUtil.FValidString(value))
			{
				if (value == "DeleteRoles")
				{
					ULS.SendTraceTag(3549275u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "WebRoles.OnLoad.DeleteRoles: start");
					DeleteRoles();
					ULS.SendTraceTag(3549276u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "WebRoles.OnLoad.DeleteRoles: success");
				}
				else if (value == "InheritRoles")
				{
					ULS.SendTraceTag(3549277u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "WebRoles.OnLoad.InheritRoles: start");
					((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).ResetRoleInheritance();
					ULS.SendTraceTag(3549278u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "WebRoles.OnLoad.InheritRoles: success");
				}
				SPUtility.Redirect("role.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
			}
			return;
		}
		bUserCanManagePermissions = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)33554432);
		if (((UnsecuredLayoutsPageBase)this).Web.HasUniqueRoleDefinitions)
		{
			bShowCheckbox = bUserCanManagePermissions;
			if (((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
			{
				lbPageDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("role_pagedesc_root", new object[0]));
				((Control)(object)onetidGrpsTB).Visible = bUserCanManagePermissions;
			}
			else
			{
				lbPageDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("role_pagedesc_unique", new object[0]));
				((Control)(object)onetidGrpsTB2).Visible = bUserCanManagePermissions;
			}
		}
		else
		{
			lbPageDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("role_pagedesc_inherited", new object[0]));
		}
		ConfigureManageRolesOnParentLink();
		ListRoles();
	}

	private void ConfigureManageRolesOnParentLink()
	{
		if (((UnsecuredLayoutsPageBase)this).Web.HasUniqueRoleDefinitions)
		{
			return;
		}
		SPWeb firstUniqueRoleDefinitionWeb = ((UnsecuredLayoutsPageBase)this).Web.FirstUniqueRoleDefinitionWeb;
		if (((SPSecurableObject)firstUniqueRoleDefinitionWeb).DoesUserHavePermissions((SPBasePermissions)33554432))
		{
			((Control)(object)actionBarParent).Visible = true;
			string text = firstUniqueRoleDefinitionWeb.ServerRelativeUrl;
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			text = text + SPUtility.ContextLayoutsFolder + "/role.aspx";
			linkManageRolesOnParent.NavigateUrl = text;
		}
	}

	private void ListRoles()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		SPRoleDefinitionCollection roleDefinitions = ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions;
		if (hdnDelRolesList != null)
		{
			hdnDelRolesList.Value = "";
		}
		rptrRoles.DataSource = null;
		if (roleDefinitions != null && ((SPBaseCollection)roleDefinitions).Count > 0)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add(new DataColumn("RoleName", typeof(string)));
			dataTable.Columns.Add(new DataColumn("RoleDesc", typeof(string)));
			dataTable.Columns.Add(new DataColumn("Disabled", typeof(string)));
			dataTable.Columns.Add(new DataColumn("ID", typeof(string)));
			foreach (SPRoleDefinition item in (SPBaseCollection)roleDefinitions)
			{
				SPRoleDefinition val = item;
				if (!val.Hidden)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["RoleName"] = val.Name;
					dataRow["RoleDesc"] = SPUtility.AutoHyperLinking(((UnsecuredLayoutsPageBase)this).Web, CUtil.GetString(val.Description));
					dataRow["Disabled"] = (SPUtility.IsNonDeletableRoleDefinition(val) ? "Disabled" : "");
					dataRow["ID"] = val.Id;
					dataTable.Rows.Add(dataRow);
				}
			}
			rptrRoles.DataSource = dataTable;
		}
		rptrRoles.DataBind();
	}

	private void DeleteRoles()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		string[] array = null;
		char[] rgchDelim = new char[1] { ',' };
		if (CUtil.FValidString(hdnDelRolesList.Value))
		{
			array = CUtil.RgStrGetValues(hdnDelRolesList.Value, rgchDelim);
			if (array == null)
			{
				return;
			}
			for (int i = 0; i < array.GetLength(0); i++)
			{
				try
				{
					((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions.DeleteById(int.Parse(array[i]));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3549280u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Exception: " + ex.Message);
				}
			}
			return;
		}
		ULS.SendTraceTag(3549279u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, SPResource.GetString("TooManyRolesToDelete", new object[0]));
		throw new SPException(SPResource.GetString("TooManyRolesToDelete", new object[0]));
	}
}
