using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

public class TopologyDataSourceView : DataTableDataSourceView
{
	private const string ProductsColumnName = "Products";

	private const string ServicesRunningColumnName = "ServicesRunning";

	private const string NameEncodedColumnName = "NameEncoded";

	private const string RemoveConfirmationColumnName = "RemoveConfirmation";

	private const string ProductStatusColumnName = "Status";

	private const string ServerRoleColumnName = "ServerRole";

	private const string CompliantColumnName = "Compliant";

	private const string CompliantLabelColumnName = "CompliantLabel";

	private const string FixServerLinkVisibleColumnName = "FixServerLinkVisible";

	private const string FixServerConfirmationColumnName = "FixServerConfirmation";

	private bool isCurrentUserMachineAdmin;

	private static readonly string[] s_columnNames = new string[12]
	{
		"Id", "Name", "NameEncoded", "Products", "ServicesRunning", "RemoveConfirmation", "Status", "ServerRole", "Compliant", "CompliantLabel",
		"FixServerLinkVisible", "FixServerConfirmation"
	};

	private bool m_UpdateAvailableOrRequired;

	internal bool UpdateAvailableOrRequired => m_UpdateAvailableOrRequired;

	protected override string[] ColumnNames => s_columnNames;

	protected override string DefaultSortExpression => "Name ASC";

	public TopologyDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
		isCurrentUserMachineAdmin = SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin();
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected I4, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		AdminUtil.GetResource("FarmServers_RemoveServer");
		m_UpdateAvailableOrRequired = false;
		SPFarm local = SPFarm.Local;
		SPProductVersions productVersions = SPProductVersions.GetProductVersions(local);
		foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)local.Servers)
		{
			DataRow dataRow = table.NewRow();
			table.Rows.Add(dataRow);
			dataRow["Name"] = SPHttpUtility.NoEncode(((SPPersistedObject)item).DisplayName.ToUpperInvariant());
			dataRow["NameEncoded"] = SPHttpUtility.HtmlEncode(((SPPersistedObject)item).DisplayName);
			dataRow["Id"] = SPHttpUtility.NoEncode(((SPPersistedObject)item).Id.ToString());
			dataRow["ServerRole"] = SPHttpUtility.HtmlEncode(SPServerRoleManager.GetServerRoleName(item.Role));
			RenderCompliantColumn(dataRow, item);
			bool flag = false;
			List<string> list = new List<string>();
			foreach (SPServiceInstance item2 in (SPPersistedObjectCollection<SPServiceInstance>)(object)item.ServiceInstances)
			{
				try
				{
					bool flag2 = item2 is SPDatabaseServiceInstance;
					if (item2 is SPWebServiceInstance)
					{
						flag = true;
					}
					if ((int)((SPPersistedObject)item2).Status == 0 && !item2.Hidden && (!item2.SystemService || flag2))
					{
						list.Add(((SPPersistedObject)item2).TypeName);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(842032180u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)15, "An error occurred while retrieving information from the following service instance. Type: {0}, Id: {1}, Exception: {2}", new object[3]
					{
						((object)item2).GetType().ToString(),
						((SPPersistedObject)item2).Id.ToString(),
						ex.Message
					});
				}
			}
			StringBuilder stringBuilder = new StringBuilder("<table cellpadding=\"0\" cellspacing=\"0\">");
			if (list.Count > 0)
			{
				list.Sort();
				foreach (string item3 in list)
				{
					stringBuilder.Append("<tr><td class=\"ms-descriptiontext\">");
					stringBuilder.Append(SPHttpUtility.NoEncode(item3));
					stringBuilder.Append("</td></tr>");
				}
			}
			else
			{
				stringBuilder.Append("<tr><td class=\"ms-descriptiontext\"><font color=\"red\">");
				stringBuilder.Append(SPHttpUtility.NoEncode(AdminUtil.GetResource("FarmServers_NotConfigured")));
				stringBuilder.Append("</font></td></tr>");
			}
			stringBuilder.Append("</table>");
			dataRow["ServicesRunning"] = SPHttpUtility.NoEncode((object)stringBuilder);
			List<string> list2 = new List<string>();
			SPServerProductInfo serverProductInfo = productVersions.GetServerProductInfo(((SPPersistedObject)item).Id);
			StatusType val;
			if (serverProductInfo != null)
			{
				list2 = serverProductInfo.Products;
				val = serverProductInfo.InstallStatus;
				if ((int)val != 0)
				{
					val = serverProductInfo.GetUpgradeStatus(local, item);
				}
			}
			else
			{
				val = (StatusType)(flag ? 6 : 5);
			}
			StatusType val2 = val;
			switch ((int)val2)
			{
			case 0:
				dataRow["Status"] = "<a href=\"/_admin/PatchStatus.aspx?" + SPHttpUtility.UrlKeyValueEncode("View", ((SPPersistedObject)item).DisplayName.ToUpperInvariant()) + "\"><font color=\"red\">" + SPHttpUtility.NoEncode(AdminUtil.GetResource("FarmServers_InstallRequired")) + "</font></a>";
				break;
			case 1:
				dataRow["Status"] = "<a href=\"/_admin/UpgradeStatus.aspx\">" + SPHttpUtility.NoEncode(AdminUtil.GetResource("FarmServers_UpgradeInProgress")) + "</a>";
				break;
			case 2:
				dataRow["Status"] = "<a href=\"/_admin/PatchStatus.aspx\"><font color=\"red\">" + SPHttpUtility.NoEncode(AdminUtil.GetResource("FarmServers_UpgradeBlocked")) + "</font></a>";
				break;
			case 3:
				dataRow["Status"] = "<a href=\"/upgradeandmigration.aspx\"><font color=\"red\">" + SPHttpUtility.NoEncode(AdminUtil.GetResource("FarmServers_UpgradeRequired")) + "</font></a>";
				m_UpdateAvailableOrRequired = true;
				break;
			case 4:
				dataRow["Status"] = "<a href=\"/upgradeandmigration.aspx\">" + SPHttpUtility.NoEncode(AdminUtil.GetResource("FarmServers_UpgradeAvailable")) + "</a>";
				m_UpdateAvailableOrRequired = true;
				break;
			case 5:
				dataRow["Status"] = SPHttpUtility.NoEncode(AdminUtil.GetResource("FarmServers_NoActionRequired"));
				break;
			default:
				dataRow["Status"] = SPHttpUtility.NoEncode(AdminUtil.GetResource("FarmServers_NotConfigured"));
				break;
			}
			stringBuilder = new StringBuilder("<table cellpadding=\"0\" cellspacing=\"0\">");
			if (list2.Count > 0)
			{
				list2.Sort();
				foreach (string item4 in list2)
				{
					stringBuilder.Append("<tr><td class=\"ms-descriptiontext\">");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(item4));
					stringBuilder.Append("</td></tr>");
				}
			}
			else if (flag)
			{
				stringBuilder.Append("<tr><td class=\"ms-descriptiontext\"><font color=\"red\">");
				stringBuilder.Append(SPHttpUtility.NoEncode(AdminUtil.GetResource("FarmServers_NotConfigured")));
				stringBuilder.Append("</font></td></tr>");
			}
			stringBuilder.Append("</table>");
			dataRow["Products"] = SPHttpUtility.NoEncode((object)stringBuilder);
		}
	}

	private void RenderCompliantColumn(DataRow row, SPServer server)
	{
		bool? flag = SPServerRoleManager.IsServerCompliantWithRole(server);
		if (flag.HasValue)
		{
			row["Compliant"] = SPHttpUtility.NoEncode((object)(flag.Value ? 1 : 0));
			row["CompliantLabel"] = SPHttpUtility.HtmlEncode(flag.Value ? AdminUtil.GetResource("ServerRole_CompliantWithAssignedRole") : AdminUtil.GetResource("ServerRole_NotCompliantWithAssignedRole"));
			row["FixServerLinkVisible"] = (isCurrentUserMachineAdmin ? 1 : 0);
		}
	}
}
