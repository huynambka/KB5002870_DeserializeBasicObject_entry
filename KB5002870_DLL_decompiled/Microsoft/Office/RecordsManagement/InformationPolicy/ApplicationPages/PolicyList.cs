using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class PolicyList : LayoutsPageBase
{
	protected Repeater rptrPolicies;

	protected override bool RequireSiteAdministrator => true;

	public PolicyList()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Name", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Id", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Description", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ModifiedDate", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ModifiedBy", typeof(string)));
		PolicyCatalog policyCatalog = new PolicyCatalog(contextSite);
		PolicyCollection policyList = policyCatalog.PolicyList;
		for (int num = policyList.Count - 1; num >= 0; num--)
		{
			DataRow dataRow = dataTable.NewRow();
			Policy policy = policyList[num];
			dataRow["Name"] = policy.Name;
			dataRow["Id"] = policy.Id;
			dataRow["Description"] = policy.Description;
			dataRow["ModifiedDate"] = policy.ModifiedDate.ToLocalTime().ToString();
			dataRow["ModifiedBy"] = policy.ModifiedBy;
			dataTable.Rows.Add(dataRow);
		}
		rptrPolicies.DataSource = dataTable;
		rptrPolicies.DataBind();
		_ = ((Page)this).IsPostBack;
	}
}
