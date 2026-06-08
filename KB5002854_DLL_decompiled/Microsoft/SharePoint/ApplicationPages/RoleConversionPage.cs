using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RoleConversionPage : OperationsPage
{
	private class ValidationError : IValidator
	{
		public string ErrorMessage { get; set; }

		public bool IsValid { get; set; }

		public ValidationError(string message)
		{
			ErrorMessage = message;
			IsValid = false;
		}

		public void Validate()
		{
		}
	}

	private class RoleConversionView : DataTableDataSourceView
	{
		private const string CurrentRoleValue = "CurrentRoleValue";

		private const string CurrentRoleColumnName = "CurrentRole";

		private const string NewRoleSelectorId = "NewRoleSelector";

		private const string ServerColumnNameAscending = "Server ASC";

		private static readonly string[] ViewColumnNames = new string[3] { "Server", "CurrentRole", "CurrentRoleValue" };

		protected override string[] ColumnNames => ViewColumnNames;

		protected override string DefaultSortExpression => "Server ASC";

		public RoleConversionView(DataSourceControl owner, string viewName, HttpContext context)
			: base(owner, viewName, context)
		{
		}

		public static SPServer GetServer(SPGridViewRow row)
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			string serverName = ((GridView)(object)row.GridView).DataKeys[((GridViewRow)(object)row).RowIndex].Value.ToString();
			SPServer val = ((IEnumerable<SPServer>)SPFarm.Local.Servers).FirstOrDefault((SPServer s) => ((SPPersistedObject)s).Name == serverName);
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				string text = $"The server with name {serverName} is not found.";
				ULS.SendTraceTag(8447069u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)50, text);
				throw new SPException(text);
			}
			return val;
		}

		public static SPServerRole GetSelectedRole(GridViewRow row)
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			if (!(row.FindControl("NewRoleSelector") is DropDownList { SelectedValue: var selectedValue }))
			{
				ULS.SendTraceTag(8447070u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Expect new role drop down list.");
				throw new SPException("New role drop down list not found.");
			}
			if (!Enum.TryParse<SPServerRole>(selectedValue, ignoreCase: true, out SPServerRole result))
			{
				string text = $"Selected role {selectedValue} is not a valid SPServerRole.";
				ULS.SendTraceTag(8447071u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)50, text);
				throw new SPException(text);
			}
			return result;
		}

		public static void OnRowDataBound(object sender, GridViewRowEventArgs e)
		{
			DropDownList dropDownList = e.Row.FindControl("NewRoleSelector") as DropDownList;
			DataRowView dataRowView = e.Row.DataItem as DataRowView;
			if (e.Row.RowType == DataControlRowType.DataRow && dropDownList != null && dataRowView != null)
			{
				dropDownList.DataSource = GetRoleCandidates();
				dropDownList.DataTextField = "Text";
				dropDownList.DataValueField = "Value";
				dropDownList.DataBind();
				dropDownList.SelectedValue = dataRowView.Row["CurrentRoleValue"] as string;
			}
		}

		private static ListItemCollection GetRoleCandidates()
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			IEnumerable<SPServerRole> roleCandidates = SPServerRoleConversionUtil.GetRoleCandidates();
			ListItemCollection listItemCollection = new ListItemCollection();
			foreach (SPServerRole item in roleCandidates)
			{
				string serverRoleName = SPServerRoleManager.GetServerRoleName(item);
				string value = ((object)item).ToString();
				listItemCollection.Add(new ListItem(serverRoleName, value));
			}
			return listItemCollection;
		}

		protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			SPFarm local = SPFarm.Local;
			IEnumerable<SPServer> enumerable = ((IEnumerable<SPServer>)local.Servers).Where((SPServer s) => (int)s.Role != 0);
			foreach (SPServer item in enumerable)
			{
				DataRow dataRow = table.NewRow();
				table.Rows.Add(dataRow);
				dataRow["Server"] = ((SPPersistedObject)item).Name;
				dataRow["CurrentRole"] = SPServerRoleManager.GetServerRoleName(item.Role);
				dataRow["CurrentRoleValue"] = ((object)item.Role).ToString();
			}
		}
	}

	private const string JobResultId = "jobResultId";

	protected SPGridView GridView;

	private bool RoleChanged;

	protected ValidationSummary ValSummary;

	protected override bool AccessibleBySharePointAdminGroup => false;

	public static DataTableDataSourceView GetDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
	{
		return (DataTableDataSourceView)(object)new RoleConversionView(owner, viewName, context);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Guid value = SPRequestParameterUtility.GetValue<Guid>(base.Request, "jobResultId");
		if (value != Guid.Empty)
		{
			RedirectToConversionResult(value);
		}
		else if (!Page.IsPostBack)
		{
			ValSummary.HeaderText = string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(SPResource.GetString("ServerRoleConversion_ValidationErrorsHeader", new object[0])), new object[2] { "<a href=\"https://go.microsoft.com/fwlink/?LinkId=800020\">", "</a>" });
			ValSummary.CssClass = "validation-summary-errors";
			((GridView)(object)GridView).RowDataBound += RoleConversionView.OnRowDataBound;
		}
		RoleChanged = false;
	}

	public void OnStarIndicatorLoad(object sender, EventArgs args)
	{
		Label label = (Label)sender;
		DropDownList dropDownList = label.Parent.FindControl("NewRoleSelector") as DropDownList;
		Label label2 = label.Parent.FindControl("OriginRole") as Label;
		if (dropDownList != null && label2 != null && !string.IsNullOrEmpty(dropDownList.SelectedValue) && !string.IsNullOrEmpty(label2.Text))
		{
			if (string.Compare(label2.Text, dropDownList.SelectedValue) != 0)
			{
				label.Attributes.CssStyle.Add("display", "inline");
				RoleChanged = true;
			}
			else
			{
				label.Attributes.CssStyle.Add("display", "none");
			}
		}
	}

	public void OnRoleChangeHintLoad(object sender, EventArgs args)
	{
		Panel panel = (Panel)sender;
		if (RoleChanged)
		{
			panel.Attributes.CssStyle.Add("display", "inline");
		}
	}

	public void BtnApply_Click(object sender, EventArgs args)
	{
		if (base.IsValid)
		{
			IDictionary<SPServer, SPServerRole> dictionary = ((GridView)(object)GridView).Rows.Cast<SPGridViewRow>().ToDictionary((Func<SPGridViewRow, SPServer>)RoleConversionView.GetServer, (Func<SPGridViewRow, SPServerRole>)RoleConversionView.GetSelectedRole);
			Guid guid = SPServerRoleConversionUtil.Convert(dictionary);
			string text = ((guid == Guid.Empty) ? "/_admin/RoleConversion.aspx" : string.Format("{0}?{1}={2}", "/_admin/RoleConversion.aspx", "jobResultId", guid));
			SPUtility.Redirect(text, (SPRedirectFlags)0, Context);
		}
	}

	public void BtnCancel_Click(object sender, EventArgs args)
	{
		SPUtility.Redirect("/systemsettings.aspx", (SPRedirectFlags)1, Context);
	}

	protected void RoleConversionPreValidate(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			return;
		}
		IDictionary<SPServer, SPServerRole> dictionary = ((GridView)(object)GridView).Rows.Cast<SPGridViewRow>().ToDictionary((Func<SPGridViewRow, SPServer>)RoleConversionView.GetServer, (Func<SPGridViewRow, SPServerRole>)RoleConversionView.GetSelectedRole);
		List<string> allPreValidationErrors = SPServerRoleConversionUtil.GetAllPreValidationErrors(dictionary, true);
		foreach (string item in allPreValidationErrors)
		{
			base.Validators.Add(new ValidationError(item));
		}
	}

	private void RedirectToConversionResult(Guid jobResultId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPLongOperation val = new SPLongOperation((Page)this);
		try
		{
			val.Begin();
			bool success = SPServerRoleConversionUtil.WaitForConvertResult(jobResultId);
			string text = GenerateResultUrl(success);
			val.End(text);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string GenerateResultUrl(bool success)
	{
		if (success)
		{
			return string.Format("{0}?{1}={2}", AdminPageNames.Success, "NextUrl", "/systemsettings.aspx");
		}
		string text = SPResource.GetString("ServerRoleConversion_GeneralError", new object[2]
		{
			"Merge-SPLogFile",
			TaggingUtilities.GetTagFromiTag(SPServerRoleConversionJobDefinition.ErrorTag)
		});
		return string.Format("{0}?{1}={2}", AdminPageNames.Error, "ErrorText", SPHttpUtility.UrlKeyValueEncode(text));
	}
}
