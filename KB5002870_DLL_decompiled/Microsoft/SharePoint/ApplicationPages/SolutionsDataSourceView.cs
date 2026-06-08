using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SolutionsDataSourceView : DataTableDataSourceView
{
	private const string DeployedColumnName = "Deployed";

	private const string SolutionLinkColumnName = "SolutionLink";

	private const string HtmlStatusColumnName = "HtmlStatus";

	private static readonly string[] s_columnNames = new string[5] { "ItemName", "SolutionLink", "Status", "HtmlStatus", "Deployed" };

	protected override string[] ColumnNames => s_columnNames;

	protected override string DefaultSortExpression => "ItemName ASC";

	public SolutionsDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	private string DeploymentLocations(SPSolutionLanguagePack lp)
	{
		string empty = string.Empty;
		if (!lp.Deployed)
		{
			empty = AdminUtil.GetResource("SolutionDeploymentNone");
		}
		else if (lp.IsWebPartPackage || lp.ContainsWebApplicationResource)
		{
			Collection<SPWebApplication> deployedWebApplications = lp.DeployedWebApplications;
			empty = deployedWebApplications[0].GetResponseUri((SPUrlZone)0).ToString();
			if (deployedWebApplications.Count > 1)
			{
				empty += ",...";
			}
		}
		else
		{
			empty = AdminUtil.GetResource("SolutionDeploymentGlobal");
		}
		return empty;
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		SPFarm local = SPFarm.Local;
		foreach (SPSolution item in (SPPersistedObjectCollection<SPSolution>)(object)local.Solutions)
		{
			AddSolutionRows(item, table);
		}
	}

	private void AddSolutionRows(SPSolution solution, DataTable table)
	{
		AddSolutionRow(((SPPersistedObjectCollection<SPSolutionLanguagePack>)(object)solution.LanguagePacks)["0"], table);
		foreach (SPSolutionLanguagePack item in (SPPersistedObjectCollection<SPSolutionLanguagePack>)(object)solution.LanguagePacks)
		{
			if (item.LocaleId != 0)
			{
				AddSolutionRow(item, table);
			}
		}
	}

	private void AddSolutionRow(SPSolutionLanguagePack lp, DataTable table)
	{
		if (!((SPPersistedObject)(object)lp == (SPPersistedObject)null))
		{
			DataRow dataRow = table.NewRow();
			string displayStatus;
			string deploymentStatus = SolutionPageBase.GetDeploymentStatus(lp, SPControl.GetContextWeb(((AdministrationDataSourceView)this).Context), out displayStatus);
			string text = lp.LocaleId.ToString(NumberFormatInfo.InvariantInfo);
			dataRow["ItemName"] = SPHttpUtility.NoEncode(((SPPersistedObject)lp).DisplayName);
			string text2 = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/SolutionStatus.aspx", "ItemName", ((SPPersistedObject)lp).Parent.Name);
			dataRow["SolutionLink"] = SPHttpUtility.NoEncode(SPUtilityInternal.AppendQueryStringParameterToUrl(text2, "Lcid", text));
			dataRow["Status"] = SPHttpUtility.HtmlEncode(deploymentStatus);
			dataRow["HtmlStatus"] = displayStatus;
			dataRow["Deployed"] = SPHttpUtility.NoEncode(DeploymentLocations(lp));
			table.Rows.Add(dataRow);
		}
	}
}
