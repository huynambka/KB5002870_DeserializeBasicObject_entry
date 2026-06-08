using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PolicyRolesPage : DialogAdminPageBase
{
	protected const string RoleNameColumnName = "RoleName";

	protected const string RoleDescColumnName = "RoleDesc";

	protected const string RoleIdColumnName = "RoleId";

	private static char[] ITEM_DELIMITER = new char[1] { ',' };

	protected HtmlInputHidden hdnOperation;

	protected HtmlInputHidden hdnPrincipalsToDelete;

	protected HyperLink linkChgAnonAccess;

	protected HyperLink linkMngPermPolicy;

	protected Repeater rptrPolicyRoles;

	protected ToolBarButton idAddMembers;

	protected ToolBarButton idDelMembers;

	protected PlaceHolder NoPolicyRolesPlaceHolder;

	protected PlaceHolder RepeaterPlaceHolder;

	protected WebApplicationSelector Selector;

	protected SPWebApplication m_Application;

	protected string CleanEdit => "policyroleedit.aspx";

	protected new SPWebApplication Application
	{
		get
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_Application)
			{
				m_Application = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
			}
			return m_Application;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)Application)
		{
			NoPolicyRolesPlaceHolder.Visible = false;
			RepeaterPlaceHolder.Visible = false;
			SetControlVisibility(selectionExists: false);
			linkMngPermPolicy.NavigateUrl = "/_admin/policy.aspx";
			linkChgAnonAccess.NavigateUrl = "/_admin/policyanon.aspx";
		}
		if (base.IsPostBack && hdnOperation.Value.Equals("delete") && !string.IsNullOrEmpty(hdnPrincipalsToDelete.Value))
		{
			if (hdnPrincipalsToDelete.Value.Length > 10000)
			{
				throw new SPException(GetResource("policy_TooManySelected"));
			}
			string[] array = hdnPrincipalsToDelete.Value.Split(ITEM_DELIMITER);
			Guid[] array2 = new Guid[array.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				ref Guid reference = ref array2[i];
				reference = new Guid(array[i]);
			}
			for (int j = 0; j < array2.Length; j++)
			{
				Application.PolicyRoles.DeleteById(array2[j]);
			}
			((SPPersistedObject)Application).Update();
			SPUtility.Redirect(Selector.AppendWebApplicationIdToUrl("/_admin/policyroles.aspx"), (SPRedirectFlags)1, Context);
		}
		((Control)(object)Selector).Visible = !base.IsPopUI;
	}

	private void SetControlVisibility(bool selectionExists)
	{
		((Control)(object)idAddMembers).Visible = selectionExists;
		((Control)(object)idDelMembers).Visible = selectionExists;
	}

	protected void BtnDone_Click(object sender, EventArgs e)
	{
		EndOperation(0);
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		if (!((SPPersistedObject)null != (SPPersistedObject)(object)Application))
		{
			return;
		}
		bool flag = false;
		if (Application.PolicyRoles.Count > 0)
		{
			flag = true;
			rptrPolicyRoles.DataSource = null;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add(new DataColumn("RoleName", typeof(string)));
			dataTable.Columns.Add(new DataColumn("RoleDesc", typeof(string)));
			dataTable.Columns.Add(new DataColumn("RoleId", typeof(string)));
			foreach (SPPolicyRole policyRole in Application.PolicyRoles)
			{
				SPPolicyRole val = policyRole;
				DataRow dataRow = dataTable.NewRow();
				dataRow["RoleName"] = SPHttpUtility.NoEncode(val.Name);
				dataRow["RoleDesc"] = SPHttpUtility.NoEncode(val.Description);
				dataRow["RoleId"] = SPHttpUtility.NoEncode((object)val.Id);
				dataTable.Rows.Add(dataRow);
			}
			rptrPolicyRoles.DataSource = dataTable;
			rptrPolicyRoles.DataBind();
		}
		SetControlVisibility(selectionExists: true);
		RepeaterPlaceHolder.Visible = flag;
		NoPolicyRolesPlaceHolder.Visible = !flag;
		linkMngPermPolicy.NavigateUrl = SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl("/_admin/policy.aspx"));
		linkChgAnonAccess.NavigateUrl = SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl("/_admin/policyanon.aspx"));
		((UserControl)(object)idAddMembers).Attributes.Add("rel", "sp_DialogLinkInternal");
		idAddMembers.NavigateUrl = SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl("/_admin/policyrole.aspx"));
	}
}
