using System;
using System.Data;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ManagedAccountsDataSourceView : DataTableDataSourceView
{
	protected const string UserNameColumnName = "UserName";

	protected const string NextPageColumnName = "NextPage";

	protected const string ScheduleColumnName = "Schedule";

	protected const string NextChangeColumnName = "NextChange";

	protected const string LastChangeColumnName = "LastChange";

	protected const string RemovePageColumnName = "RemovePage";

	private static readonly string[] s_columnNames = new string[6] { "UserName", "NextPage", "Schedule", "NextChange", "LastChange", "RemovePage" };

	protected override string[] ColumnNames => s_columnNames;

	public ManagedAccountsDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPFarmManagedAccountCollection val = new SPFarmManagedAccountCollection(SPFarm.Local);
		foreach (SPManagedAccount item in val)
		{
			string username = item.Username;
			DataRow dataRow = table.NewRow();
			table.Rows.Add(dataRow);
			bool automaticChange = item.AutomaticChange;
			dataRow["UserName"] = username;
			dataRow["NextPage"] = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/EditAccount.aspx", "User", username);
			dataRow["RemovePage"] = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/removeaccount.aspx", "User", username);
			dataRow["Schedule"] = (automaticChange ? ((object)item.ChangeSchedule).ToString() : "");
			try
			{
				dataRow["LastChange"] = item.PasswordLastChanged.ToLocalTime().ToString();
			}
			catch (IdentityNotMappedException)
			{
				dataRow["LastChange"] = "";
			}
			catch (InvalidOperationException)
			{
				dataRow["LastChange"] = "";
			}
			catch
			{
				dataRow["LastChange"] = "";
			}
			if (automaticChange)
			{
				SPSchedule schedule = ((SPJobDefinition)item.PasswordChangeJob).Schedule;
				SPOneTimeSchedule val2 = (SPOneTimeSchedule)(object)((schedule is SPOneTimeSchedule) ? schedule : null);
				dataRow["NextChange"] = val2.Time.ToString();
			}
			else
			{
				dataRow["NextChange"] = "";
			}
		}
	}
}
