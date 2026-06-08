using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("CF506BA3-EAE9-40f4-AB30-ECDBE2D4BC12")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:searchadmindashboardwebpart")]
public abstract class SearchAdminDashboardWebPart : WebPart, ICallbackEventHandler
{
	private Panel containerDiv;

	private Table layoutTable;

	private Table contentTable;

	private Table pagingTable;

	private Table refreshTable;

	private HtmlImage nextPageLink;

	private HtmlImage previousPageLink;

	private HtmlImage firstPageLink;

	private HtmlImage lastPageLink;

	private HtmlAnchor nextPageAnchor;

	private HtmlAnchor previousPageAnchor;

	private HtmlAnchor firstPageAnchor;

	private HtmlAnchor lastPageAnchor;

	private LiteralControl statusLabel;

	private HtmlAnchor refreshAnchor;

	private HtmlImage refreshImage;

	private HtmlButton refreshHiddenButton;

	private Table lrTable;

	protected string callBackArg;

	protected abstract bool AllowPaging { get; }

	protected abstract bool HasMorePages { get; }

	protected abstract uint TotalPages { get; }

	protected virtual bool PagingLastPageAvailable => true;

	protected string ContainerDivClientID
	{
		get
		{
			if (containerDiv != null)
			{
				return containerDiv.ClientID;
			}
			return string.Empty;
		}
	}

	protected abstract void BindContentToTable(int pageNumber, Table contentTable);

	protected abstract string[] GetHeaders();

	protected abstract int GetColumnSpan();

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		((Control)this).CreateChildControls();
		containerDiv = new Panel();
		((Control)(object)this).Controls.Add(containerDiv);
		containerDiv.ID = ((Control)(object)this).ID + "_AdminWebPart_ContainerDiv";
		containerDiv.Width = new Unit(100.0, UnitType.Percentage);
		layoutTable = new Table();
		containerDiv.Controls.Add(layoutTable);
		layoutTable.Width = new Unit(100.0, UnitType.Percentage);
		layoutTable.Width = new Unit(100.0, UnitType.Percentage);
		layoutTable.CellPadding = 0;
		layoutTable.CellSpacing = 0;
		TableRow tableRow = new TableRow();
		layoutTable.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = 3;
		tableRow.Cells.Add(tableCell);
		contentTable = new Table();
		contentTable.CellPadding = 0;
		contentTable.CellSpacing = 0;
		contentTable.Width = new Unit(100.0, UnitType.Percentage);
		contentTable.Attributes.Add("class", "ms-listviewtable");
		CreateHeaderRow(GetHeaders());
		tableCell.Controls.Add(contentTable);
		TableRow tableRow2 = new TableRow();
		layoutTable.Rows.Add(tableRow2);
		TableCell tableCell2 = new TableCell();
		tableRow2.Cells.Add(tableCell2);
		tableRow2.Height = new Unit(5.0, UnitType.Pixel);
		tableCell2.ColumnSpan = 3;
		tableCell2.Text = "&nbsp;";
		TableRow tableRow3 = new TableRow();
		layoutTable.Rows.Add(tableRow3);
		TableCell tableCell3 = new TableCell();
		tableCell3.ColumnSpan = 2;
		if (SPContext.Current.Web.Locale.TextInfo.IsRightToLeft)
		{
			tableCell3.HorizontalAlign = HorizontalAlign.Right;
		}
		else
		{
			tableCell3.HorizontalAlign = HorizontalAlign.Left;
		}
		tableCell3.VerticalAlign = VerticalAlign.Middle;
		tableCell3.Width = new Unit(70.0, UnitType.Percentage);
		tableRow3.Cells.Add(tableCell3);
		pagingTable = CreatePagingTable();
		tableCell3.Controls.Add(pagingTable);
		lrTable = CreateLROTable();
		tableCell3.Controls.Add(lrTable);
		TableCell tableCell4 = new TableCell();
		tableCell4.VerticalAlign = VerticalAlign.Top;
		tableCell4.Width = new Unit(30.0, UnitType.Percentage);
		if (SPContext.Current.Web.Locale.TextInfo.IsRightToLeft)
		{
			tableCell4.HorizontalAlign = HorizontalAlign.Left;
		}
		else
		{
			tableCell4.HorizontalAlign = HorizontalAlign.Right;
		}
		tableRow3.Cells.Add(tableCell4);
		tableCell4.Controls.Add(CreateRefreshTable());
		string script = "\r\nfunction " + ((Control)(object)this).ClientID + "_HandleCallBack(markUp,parentId)\r\n{\r\n    var divEl = document.getElementById(parentId);\r\n    if (divEl != null)\r\n    {\r\n        if (divEl != null)\r\n        {\r\n            divEl.innerHTML = markUp;\r\n        }\r\n    }\r\n    var lrImageEl = document.getElementById('" + lrTable.ClientID + "');\r\n    if (lrImageEl != null)\r\n    {\r\n        lrImageEl.style.display='none';\r\n    }\r\n}\r\nfunction " + ((Control)(object)this).ClientID + "_refreshpanel()\r\n{\r\n   var refreshbtn = document.getElementById('" + refreshHiddenButton.ClientID + "');\r\n   refreshbtn.click();\r\n}\r\nfunction " + ((Control)(object)this).ClientID + "_pdialogCallback(dialogResult, returnValue)\r\n{\r\n    " + ((Control)(object)this).ClientID + "_refreshpanel();\r\n}\r\nfunction " + ((Control)(object)this).ClientID + "_pdialog(pagename)\r\n{\r\n    var options = {width:720};\r\n    SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.commonModalDialogOpen(pagename, options, " + ((Control)(object)this).ClientID + "_pdialogCallback, null); });\r\n}\r\n\r\n";
		if (((Part)(object)this).ChromeType != PartChromeType.TitleAndBorder && ((Part)(object)this).ChromeType != PartChromeType.BorderOnly)
		{
			TableRow tableRow4 = new TableRow();
			tableRow4.Attributes.Add("class", "ms-partline");
			layoutTable.Rows.Add(tableRow4);
			TableCell tableCell5 = new TableCell();
			tableRow4.Cells.Add(tableCell5);
			tableCell5.Height = new Unit(1.0, UnitType.Pixel);
			tableCell5.ColumnSpan = 3;
		}
		((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), ((Control)(object)this).ClientID + "_ClientScripts", script, addScriptTags: true);
		((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), ((Control)(object)this).ClientID + "_StartUpScripts", GetCallBackScript("'0'"), addScriptTags: true);
	}

	private Table CreateRefreshTable()
	{
		refreshTable = new Table();
		refreshTable.ID = "refreshTable";
		refreshTable.Visible = false;
		refreshTable.Attributes.Add("border", "0");
		TableRow tableRow = new TableRow();
		refreshTable.Rows.Add(tableRow);
		tableRow.Attributes.Add("border", "0");
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.VerticalAlign = VerticalAlign.Top;
		tableCell.Attributes.Add("border", "0");
		refreshAnchor = new HtmlAnchor();
		refreshAnchor.ID = ((Control)(object)this).ID + "_RefreshAnchor";
		refreshAnchor.Attributes["title"] = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_Refresh);
		refreshAnchor.HRef = "javascript:";
		refreshImage = new HtmlImage();
		refreshImage.Src = SPContext.Current.Web.Url + "/_layouts/images/refresh.gif";
		refreshImage.Alt = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_Refresh);
		refreshImage.Attributes.Add("style", "cursor:hand");
		refreshImage.ID = ((Control)(object)this).ID + "_RefreshIcon";
		refreshAnchor.Controls.Add(refreshImage);
		tableCell.Controls.Add(refreshAnchor);
		refreshAnchor.Attributes.Add("border", "0");
		refreshImage.Attributes.Add("border", "0");
		refreshHiddenButton = new HtmlButton();
		refreshHiddenButton.ID = ((Control)(object)this).ID + "_RefreshHiddenButton";
		tableCell.Controls.Add(refreshHiddenButton);
		return refreshTable;
	}

	private static Table CreateLROTable()
	{
		Table table = new Table();
		table.ID = "lroTable";
		TableRow tableRow = new TableRow();
		table.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableCell.VerticalAlign = VerticalAlign.Top;
		tableRow.Cells.Add(tableCell);
		HtmlImage htmlImage = new HtmlImage();
		htmlImage.Src = SPContext.Current.Web.Url + "/_layouts/images/loading.gif";
		htmlImage.Alt = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_Loading);
		tableCell.Controls.Add(htmlImage);
		TableCell tableCell2 = new TableCell();
		tableRow.Cells.Add(tableCell2);
		tableCell2.Text = htmlImage.Alt;
		tableCell2.VerticalAlign = VerticalAlign.Top;
		return table;
	}

	private Table CreatePagingTable()
	{
		Table table = new Table();
		table.ID = "pagingTable";
		table.Visible = false;
		table.CellPadding = 0;
		table.CellSpacing = 5;
		TableRow tableRow = new TableRow();
		table.Rows.Add(tableRow);
		table.Attributes.Add("border", "0");
		tableRow.Attributes.Add("border", "0");
		TableCell tableCell = new TableCell();
		tableCell.VerticalAlign = VerticalAlign.Middle;
		tableRow.Cells.Add(tableCell);
		tableCell.Attributes.Add("border", "0");
		firstPageAnchor = new HtmlAnchor();
		firstPageAnchor.ID = ((Control)(object)this).ID + "_firstPageAnchor";
		firstPageAnchor.Attributes["title"] = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_FirstPage);
		firstPageAnchor.HRef = "javascript:";
		firstPageLink = new HtmlImage();
		firstPageLink.Src = SPContext.Current.Web.Url + "/_layouts/images/arrowendleft_dark.gif";
		firstPageLink.Alt = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_FirstPage);
		firstPageAnchor.Controls.Add(firstPageLink);
		tableCell.Controls.Add(firstPageAnchor);
		firstPageAnchor.Attributes.Add("border", "0");
		firstPageLink.Attributes.Add("border", "0");
		TableCell tableCell2 = new TableCell();
		tableCell2.VerticalAlign = VerticalAlign.Middle;
		tableRow.Cells.Add(tableCell2);
		tableCell2.Attributes.Add("border", "0");
		previousPageAnchor = new HtmlAnchor();
		previousPageAnchor.ID = ((Control)(object)this).ID + "_previousPageAnchor";
		previousPageAnchor.Attributes["title"] = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_PreviousPage);
		previousPageAnchor.HRef = "javascript:";
		previousPageLink = new HtmlImage();
		previousPageLink.Alt = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_PreviousPage);
		previousPageLink.Src = SPContext.Current.Web.Url + "/_layouts/images/arrowleft_light.gif";
		previousPageAnchor.Controls.Add(previousPageLink);
		tableCell2.Controls.Add(previousPageAnchor);
		previousPageAnchor.Attributes.Add("border", "0");
		previousPageLink.Attributes.Add("border", "0");
		TableCell tableCell3 = new TableCell();
		tableCell3.Attributes.Add("style", "font-family:tahoma;font-size:9pt;forecolor:808080");
		tableCell3.VerticalAlign = VerticalAlign.Middle;
		tableRow.Cells.Add(tableCell3);
		statusLabel = new LiteralControl();
		tableCell3.Controls.Add(statusLabel);
		TableCell tableCell4 = new TableCell();
		tableCell4.VerticalAlign = VerticalAlign.Middle;
		tableRow.Cells.Add(tableCell4);
		tableCell4.Attributes.Add("border", "0");
		nextPageAnchor = new HtmlAnchor();
		nextPageAnchor.ID = ((Control)(object)this).ID + "_nextPageAnchor";
		nextPageAnchor.Attributes["title"] = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_NextPage);
		nextPageAnchor.HRef = "javascript:";
		nextPageLink = new HtmlImage();
		nextPageLink.Src = SPContext.Current.Web.Url + "/_layouts/images/arrowright_light.gif";
		nextPageLink.Alt = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_NextPage);
		nextPageAnchor.Controls.Add(nextPageLink);
		tableCell4.Controls.Add(nextPageAnchor);
		nextPageAnchor.Attributes.Add("border", "0");
		nextPageLink.Attributes.Add("border", "0");
		TableCell tableCell5 = new TableCell();
		tableCell5.VerticalAlign = VerticalAlign.Middle;
		tableRow.Cells.Add(tableCell5);
		tableCell5.Attributes.Add("border", "0");
		lastPageAnchor = new HtmlAnchor();
		lastPageAnchor.ID = ((Control)(object)this).ID + "_lastPageAnchor";
		lastPageAnchor.Attributes["title"] = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_LastPage);
		lastPageAnchor.HRef = "javascript:";
		lastPageLink = new HtmlImage();
		lastPageLink.Src = SPContext.Current.Web.Url + "/_layouts/images/arrowendright_dark.gif";
		lastPageLink.Alt = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_LastPage);
		lastPageAnchor.Controls.Add(lastPageLink);
		tableCell5.Controls.Add(lastPageAnchor);
		lastPageAnchor.Attributes.Add("border", "0");
		lastPageLink.Attributes.Add("border", "0");
		return table;
	}

	private void CreateHeaderRow(params string[] headers)
	{
		if (headers != null && headers.Length > 0)
		{
			TableHeaderRow tableHeaderRow = new TableHeaderRow();
			tableHeaderRow.Attributes.Add("class", "ms-viewheadertr");
			foreach (string text in headers)
			{
				TableHeaderCell cell = CreateHeaderCell(text);
				tableHeaderRow.Cells.Add(cell);
			}
			contentTable.Rows.Add(tableHeaderRow);
		}
	}

	private TableHeaderCell CreateHeaderCell(string text)
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.Attributes.Add("class", "ms-vh2-nofilter ms-vh2-gridview");
		tableHeaderCell.Scope = TableHeaderScope.Column;
		LiteralControl literalControl = new LiteralControl();
		literalControl.Text = text;
		tableHeaderCell.Controls.Add(literalControl);
		return tableHeaderCell;
	}

	protected TableRow CreateTableRow(int rowIndex)
	{
		TableRow tableRow = new TableRow();
		if (rowIndex % 2 != 0)
		{
			tableRow.Attributes.Add("class", "ms-alternating");
		}
		return tableRow;
	}

	protected TableCell CreateTableCell()
	{
		TableCell tableCell = new TableCell();
		tableCell.Attributes.Add("class", "ms-vb2");
		return tableCell;
	}

	protected static string FormatTimeSpan(TimeSpan ts)
	{
		return SearchAdminUtils.FormatTimeSpan(ts);
	}

	protected static string FormatDateTime(DateTime dateTime)
	{
		return dateTime.ToString("g", CultureInfo.CurrentUICulture);
	}

	protected static void LogException(Exception e)
	{
		if (e != null)
		{
			ULS.SendTraceTag(1684943414u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, e.ToString());
		}
	}

	public string GetCallbackResult()
	{
		if (!int.TryParse(callBackArg, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			result = 0;
		}
		((Control)(object)this).CreateChildControls();
		BindContentToTable(++result, contentTable);
		if (AllowPaging && TotalPages > 1)
		{
			pagingTable.Visible = true;
			previousPageLink.Disabled = result <= 1;
			previousPageAnchor.Disabled = previousPageLink.Disabled;
			firstPageLink.Disabled = previousPageLink.Disabled;
			firstPageAnchor.Disabled = previousPageLink.Disabled;
			nextPageLink.Disabled = !HasMorePages;
			nextPageAnchor.Disabled = !HasMorePages;
			lastPageLink.Disabled = nextPageLink.Disabled;
			lastPageAnchor.Disabled = nextPageLink.Disabled;
			lastPageLink.Visible = PagingLastPageAvailable;
			lastPageAnchor.Visible = PagingLastPageAvailable;
			if (PagingLastPageAvailable)
			{
				string locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_PagingStatus);
				statusLabel.Text = string.Format(CultureInfo.CurrentUICulture, locResourceString, new object[2] { result, TotalPages });
			}
			else
			{
				string locResourceString2 = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_PagingStatus_NoLastPage);
				statusLabel.Text = string.Format(CultureInfo.CurrentUICulture, locResourceString2, new object[1] { result });
			}
			if (!nextPageLink.Disabled)
			{
				nextPageLink.Attributes.Add("onclick", GetCallBackScript("'" + result + "'") + ";");
				nextPageLink.Attributes.Add("style", "cursor:hand");
				nextPageAnchor.Attributes.Add("onclick", GetCallBackScript("'" + result + "'") + ";");
			}
			else
			{
				nextPageLink.Src = SPContext.Current.Web.Url + "/_layouts/images/arrowright_dark.gif";
			}
			if (!previousPageLink.Disabled)
			{
				previousPageLink.Attributes.Add("onclick", GetCallBackScript("'" + (result - 2) + "'") + ";");
				previousPageLink.Attributes.Add("style", "cursor:hand");
				previousPageAnchor.Attributes.Add("onclick", GetCallBackScript("'" + (result - 2) + "'") + ";");
			}
			else
			{
				previousPageLink.Src = SPContext.Current.Web.Url + "/_layouts/images/arrowleft_dark.gif";
			}
			if (!firstPageLink.Disabled)
			{
				firstPageLink.Attributes.Add("onclick", GetCallBackScript("'" + 0 + "'") + ";");
				firstPageLink.Attributes.Add("style", "cursor:hand");
				firstPageAnchor.Attributes.Add("onclick", GetCallBackScript("'" + 0 + "'") + ";");
			}
			else
			{
				firstPageLink.Src = SPContext.Current.Web.Url + "/_layouts/images/arrowendleft_light.gif";
			}
			if (!lastPageLink.Disabled)
			{
				lastPageLink.Attributes.Add("onclick", GetCallBackScript("'" + (TotalPages - 1) + "'") + ";");
				lastPageLink.Attributes.Add("style", "cursor:hand");
				lastPageAnchor.Attributes.Add("onclick", GetCallBackScript("'" + (TotalPages - 1) + "'") + ";");
			}
			else
			{
				lastPageLink.Src = SPContext.Current.Web.Url + "/_layouts/images/arrowendright_light.gif";
			}
		}
		else
		{
			pagingTable.Visible = false;
		}
		refreshTable.Visible = true;
		string callBackScript = GetCallBackScript("'" + (result - 1) + "'");
		refreshImage.Attributes.Add("onclick", callBackScript);
		refreshAnchor.Attributes.Add("onclick", callBackScript);
		refreshHiddenButton.Attributes.Add("style", "display:none");
		refreshHiddenButton.Attributes.Add("onclick", callBackScript);
		StringWriter stringWriter = new StringWriter();
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		layoutTable.RenderControl(writer);
		return stringWriter.ToString();
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		callBackArg = eventArgument;
	}

	protected string GetCallBackScript(string argument)
	{
		return " document.getElementById('" + lrTable.ClientID + "').style.display='block';var pagingTable = document.getElementById('" + pagingTable.ClientID + "');if (pagingTable){pagingTable.style.display='none';}" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, argument, ((Control)(object)this).ClientID + "_HandleCallBack", "'" + containerDiv.ClientID + "'", useAsync: true) + ";";
	}
}
