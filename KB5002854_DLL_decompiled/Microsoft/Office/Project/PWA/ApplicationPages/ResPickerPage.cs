using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ResPickerPage : PJWebPage
{
	protected XmlGrid idGrid;

	protected TextBox searchBox;

	protected PWAButton btnSearch;

	protected DataSet dataSet;

	protected int _selectionRequired;

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		_selectionRequired = PJUtility.GetQSNumber(((Control)(object)this).Context.Request, "SelectionRequired", 0);
		GetResPickerDataSet();
		btnSearch.AccessKey = "S";
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrid.GridStructure = GetGridStruct();
		}
		idGrid.AllowSorting = true;
		idGrid.GridLines = GridLines.Horizontal;
		idGrid.PageSize = 20;
		LogUserEngagement("ResPicker");
	}

	protected void btnSearch_ServerClick(object sender, CommandEventArgs e)
	{
		idGrid.CurrentPageIndex = 0;
	}

	private void GetResPickerDataSet()
	{
		if (((Page)(object)this).Request.QueryString["Flavor"] == "1")
		{
			Guid guid = new Guid(((Page)(object)this).Request.QueryString["Query"]);
			dataSet = base.PjContext.PSI.TimeSheetWebService.ReadTimesheetApprovers(guid);
			if (guid == Guid.Empty)
			{
				DataRow dataRow = dataSet.Tables[0].Rows.Find(base.PjContext.UserGuid);
				if (dataRow != null)
				{
					dataSet.Tables[0].Rows.Remove(dataRow);
				}
			}
		}
		else if (((Page)(object)this).Request.QueryString["Flavor"] == "3")
		{
			string query = ((((Page)(object)this).Request.QueryString["Query"] == null) ? "%" : ParseQuery(((Page)(object)this).Request.QueryString["Query"]));
			dataSet = base.PjContext.PSI.PWAWebService.ResourceFindValidDefaultAssignmentOwnerResources(query);
		}
		else if (((Page)(object)this).Request.QueryString["Flavor"] == "4")
		{
			string query2 = ((((Page)(object)this).Request.QueryString["Query"] == null) ? "%" : ParseQuery(((Page)(object)this).Request.QueryString["Query"]));
			Guid timesheetSubject = PJContext.Current.UserGuid;
			try
			{
				if (((Page)(object)this).Request.QueryString["tsSubject"] != null)
				{
					timesheetSubject = new Guid(((Page)(object)this).Request.QueryString["tsSubject"]);
				}
			}
			catch
			{
			}
			dataSet = base.PjContext.PSI.PWAWebService.ResourceFindValidTimesheetManagerResources(query2, timesheetSubject);
		}
		else if (((Page)(object)this).Request.QueryString["Flavor"] == "5")
		{
			dataSet = base.PjContext.PSI.PWAWebService.UserDelegationReadDelegableResources();
		}
		else if (((Page)(object)this).Request.QueryString["Flavor"] == "6")
		{
			dataSet = base.PjContext.PSI.PWAWebService.UserDelegationReadManageableResources();
		}
		else if (((Page)(object)this).Request.QueryString["Flavor"] == "7")
		{
			dataSet = base.PjContext.PSI.ResourceWebService.ReadUserList(ResourceActiveFilter.Active);
		}
		if (string.IsNullOrEmpty(searchBox.Text))
		{
			return;
		}
		string text = searchBox.Text.Trim().ToLower(CultureInfo.InvariantCulture);
		if (text.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
		{
			if (!(dataSet.Tables[0].Rows[i]["RES_NAME"] is string text2) || !text2.ToLower(CultureInfo.InvariantCulture).Contains(text))
			{
				dataSet.Tables[0].Rows.RemoveAt(i);
				i--;
			}
		}
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		idGrid.DataSource = dataSet;
		((Control)(object)this).Page.DataBind();
	}

	private string ParseQuery(string query)
	{
		if (query.Length == 0)
		{
			return "%";
		}
		return PJUtility.FormatString("%{0}%", query);
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.KeyColumn = "RES_UID";
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.ChangelistProps.Add("Name", "RES_NAME");
		xmlGridStructure.EncodeChangelistProps.Add("Name", value: true);
		xmlGridStructure.ChangelistProps.Add("Email", "WRES_EMAIL");
		xmlGridStructure.EncodeChangelistProps.Add("Email", value: true);
		xmlGridStructure.AddSortColumn("RES_NAME", ListSortDirection.Ascending);
		XmlGridTextColumn value = new XmlGridTextColumn("Name", PJUtility.GetLocalizedString("LIBRARY_RESPICKER_RESOURCE_COL_TXT"), "RES_NAME", editable: false, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("Email", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_EMAIL"), "WRES_EMAIL", editable: false, base.PjContext);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		return xmlGridStructure;
	}

	private static void colText_OnBeforeInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		string dataValue = args.DataValue;
		string text = string.Empty;
		if (args.Row["WRES_EMAIL"] != DBNull.Value)
		{
			text = args.Row["WRES_EMAIL"].ToString();
		}
		HtmlAnchor htmlAnchor = new HtmlAnchor();
		htmlAnchor.Style.Add(HtmlTextWriterStyle.Height, "30px");
		htmlAnchor.Style.Add(HtmlTextWriterStyle.Width, "100%");
		htmlAnchor.Title = PJUtility.FormatString(PJUtility.GetLocalizedString("LIBRARY_RESPICKER_ANCHOR_TITLE"), dataValue, text);
		htmlAnchor.InnerHtml = PJUtility.FormatString("<b>{0}</b><br>{1}", HttpUtility.HtmlEncode(dataValue), HttpUtility.HtmlEncode(text));
		htmlAnchor.Attributes.Add("tabindex", "0");
		htmlAnchor.Attributes.Add("role", "button");
		args.Cell.Controls.Add(htmlAnchor);
		args.Cancel = true;
	}
}
