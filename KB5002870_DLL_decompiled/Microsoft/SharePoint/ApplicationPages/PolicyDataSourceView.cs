using System;
using System.Collections;
using System.Data;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PolicyDataSourceView : DataTableDataSourceView
{
	protected const string DisplayNameColumnName = "DisplayName";

	protected const string LoginNameColumnName = "UserName";

	protected const string RolesColumnName = "Roles";

	protected const string ZoneColumnName = "Zone";

	protected const string ZoneNameColumnName = "ZoneName";

	private SPWebApplication m_webApp;

	private static readonly string[] s_columnNames = new string[5] { "Zone", "ZoneName", "DisplayName", "UserName", "Roles" };

	protected override string[] ColumnNames => s_columnNames;

	protected override string DefaultSortExpression => "ZoneName ASC";

	public PolicyDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_webApp = AdministrationDataSourceView.GetFarmObject<SPWebApplication>(parameterValues, "WebApplicationId");
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)m_webApp == (SPPersistedObject)null)
		{
			return;
		}
		Enum.GetNames(typeof(SPUrlZone));
		foreach (SPPolicy policy in m_webApp.Policies)
		{
			SPPolicy val = policy;
			DataRow dataRow = table.NewRow();
			dataRow["Zone"] = SPHttpUtility.NoEncode("All");
			dataRow["ZoneName"] = SPHttpUtility.NoEncode(AdminUtil.GetResource("policy_AllZonesTitle"));
			dataRow["DisplayName"] = SPHttpUtility.NoEncode(val.DisplayName);
			dataRow["UserName"] = SPHttpUtility.NoEncode(val.UserName);
			dataRow["Roles"] = SPHttpUtility.NoEncode((object)val.PolicyRoleBindings);
			table.Rows.Add(dataRow);
		}
		foreach (SPUrlZone value in Enum.GetValues(typeof(SPUrlZone)))
		{
			SPPolicyCollection val3 = m_webApp.ZonePolicies(value);
			foreach (SPPolicy item in val3)
			{
				SPPolicy val4 = item;
				DataRow dataRow = table.NewRow();
				dataRow["Zone"] = SPHttpUtility.NoEncode((object)value);
				dataRow["ZoneName"] = SPHttpUtility.NoEncode(SPAlternateUrl.GetZoneName(value));
				dataRow["DisplayName"] = SPHttpUtility.NoEncode(val4.DisplayName);
				dataRow["UserName"] = SPHttpUtility.NoEncode(val4.UserName);
				dataRow["Roles"] = SPHttpUtility.NoEncode((object)val4.PolicyRoleBindings);
				table.Rows.Add(dataRow);
			}
		}
	}
}
