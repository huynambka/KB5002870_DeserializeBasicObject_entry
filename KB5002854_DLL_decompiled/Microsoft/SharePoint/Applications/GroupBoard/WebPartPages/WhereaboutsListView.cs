using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;

internal class WhereaboutsListView : Control
{
	private SPWeb web;

	private WhereaboutsWebPart parentWebPart;

	public SPWeb Web
	{
		get
		{
			if (web == null)
			{
				web = SPControl.GetContextWeb(Context);
			}
			return web;
		}
	}

	public WhereaboutsWebPart ParentWebPart
	{
		get
		{
			if (parentWebPart == null)
			{
				for (Control parent = Parent; parent != null; parent = parent.Parent)
				{
					parentWebPart = parent as WhereaboutsWebPart;
					if (parentWebPart != null)
					{
						break;
					}
				}
			}
			return parentWebPart;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		List<SPListItem> whereaboutsListItemsFiltered = ParentWebPart.WhereaboutsListItemsFiltered;
		if (whereaboutsListItemsFiltered == null)
		{
			return;
		}
		Table table = new Table();
		TableRow tableRow = new TableRow();
		table.CssClass = "ms-summarystandardbody";
		table.Width = Unit.Percentage(100.0);
		table.CellSpacing = 0;
		table.CellPadding = 1;
		table.Attributes["rules"] = "rows";
		tableRow.CssClass = "ms-viewheadertr";
		tableRow.VerticalAlign = VerticalAlign.Top;
		tableRow.Cells.Add(WAItemHeader(string.Empty));
		tableRow.Cells.Add(WAItemHeader(SPResource.GetString("WebpartWANameColumn"), SPResource.GetString("WebpartWANameColumnWidth")));
		tableRow.Cells.Add(WAItemHeader(SPResource.GetString("WebpartWAWhereaboutsColumn"), SPResource.GetString("WebpartWAWhereaboutsColumnWidth")));
		tableRow.Cells.Add(WAItemHeader(SPResource.GetString("WebpartWAPeriodColumn")));
		tableRow.Cells.Add(WAItemHeader(SPResource.GetString("WebpartWACallColumn")));
		table.Rows.Add(tableRow);
		SPListItem whereaboutsListItemMe = ParentWebPart.WhereaboutsListItemMe;
		if (whereaboutsListItemMe != null)
		{
			string text = whereaboutsListItemMe["Name"].ToString();
			int id = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture);
			SPUser byID = ParentWebPart.SiteUsers.GetByID(id);
			TableRow tableRow2 = new TableRow();
			tableRow2.Cells.Add(WAIMField(byID, whereaboutsListItemMe));
			tableRow2.Cells.Add(WAItemField(byID, whereaboutsListItemMe, "Name"));
			tableRow2.Cells.Add(WAItemField(byID, whereaboutsListItemMe, "Whereabout"));
			tableRow2.Cells.Add(WAItemField(byID, whereaboutsListItemMe, "Period"));
			tableRow2.Cells.Add(WAUnreadCMField(byID));
			table.Rows.Add(tableRow2);
			if (whereaboutsListItemsFiltered.Count > 0)
			{
				TableRow tableRow3 = new TableRow();
				TableCell tableCell = new TableCell();
				tableCell.ColumnSpan = 5;
				tableCell.CssClass = "ms-partline";
				tableRow3.Cells.Add(tableCell);
				table.Rows.Add(tableRow3);
			}
		}
		for (int i = ParentWebPart.MinItemIndex; i < ParentWebPart.MaxItemIndex; i++)
		{
			SPListItem sPListItem = whereaboutsListItemsFiltered[i];
			string text2 = sPListItem["Name"].ToString();
			int id2 = Convert.ToInt32(text2.Substring(0, text2.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture);
			SPUser byID2 = ParentWebPart.SiteUsers.GetByID(id2);
			TableRow tableRow4 = new TableRow();
			tableRow4.Cells.Add(WAIMField(byID2, sPListItem));
			tableRow4.Cells.Add(WAItemField(byID2, sPListItem, "Name"));
			tableRow4.Cells.Add(WAItemField(byID2, sPListItem, "Whereabout"));
			tableRow4.Cells.Add(WAItemField(byID2, sPListItem, "Period"));
			tableRow4.Cells.Add(WAUnreadCMField(byID2));
			table.Rows.Add(tableRow4);
		}
		table.RenderControl(output);
	}

	private static TableCell WAItemHeader(string name)
	{
		return WAItemHeader(name, null);
	}

	private static TableCell WAItemHeader(string name, string width)
	{
		TableCell tableCell = new TableCell();
		HtmlAnchor htmlAnchor = new HtmlAnchor();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		Image image = new Image();
		tableCell.CssClass = "ms-vh2";
		tableCell.Wrap = false;
		htmlAnchor.InnerText = name;
		htmlGenericControl.Controls.Add(htmlAnchor);
		tableCell.Controls.Add(htmlGenericControl);
		if (width != null)
		{
			image.ImageUrl = SPEncode.UrlEncodeAsUrl(SPUtility.ContextImagesRoot + "blank.gif");
			image.Width = new Unit(width, CultureInfo.InvariantCulture);
			image.Height = 1;
			tableCell.Controls.Add(image);
		}
		return tableCell;
	}

	private TableCell WAItemField(SPUser user, SPListItem listItem, string viewField)
	{
		SPList whereaboutsList = ParentWebPart.WhereaboutsList;
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-gb-vb2";
		switch (viewField)
		{
		case "Name":
		{
			if (listItem == null || !GroupBoardUtility.CanEditWAList())
			{
				Label label = new Label();
				label.Text = SPEncode.HtmlEncode(user.Name);
				tableCell.Controls.Add(label);
				break;
			}
			HyperLink hyperLink = new HyperLink();
			hyperLink.Attributes["href"] = SPEncode.UrlEncodeAsUrl(Web.Url + "/" + whereaboutsList.Forms[PAGETYPE.PAGE_EDITFORM].Url + "?ID=" + listItem.ID.ToString(CultureInfo.InvariantCulture));
			hyperLink.Attributes["onclick"] = "GoToLink(this);return false;";
			hyperLink.Target = "_self";
			hyperLink.Text = SPEncode.HtmlEncode(user.Name);
			tableCell.Controls.Add(hyperLink);
			break;
		}
		case "Whereabout":
		{
			Table table = new Table();
			table.Height = Unit.Percentage(100.0);
			table.CellSpacing = 0;
			table.CssClass = "ms-unselectedtitle";
			table.Attributes["CTXName"] = "ctx" + ParentWebPart.Qualifier;
			if (listItem == null)
			{
				table.Attributes["ItemId"] = string.Empty;
			}
			else
			{
				table.Attributes["ItemId"] = SPEncode.HtmlEncode(listItem.ID.ToString(CultureInfo.InvariantCulture));
			}
			TableCell tableCell2 = new TableCell();
			TableCell tableCell3 = new TableCell();
			tableCell2.Width = Unit.Percentage(100.0);
			tableCell2.CssClass = "ms-vb";
			string text = string.Empty;
			if (listItem != null && listItem["Whereabout"] != null)
			{
				text = SPEncode.HtmlEncode(listItem["Whereabout"].ToString());
			}
			if (!GroupBoardUtility.CanEditWAList())
			{
				Label label2 = new Label();
				label2.Text = text;
				tableCell2.Controls.Add(label2);
			}
			else
			{
				table.Attributes["onmouseover"] = "Whereabouts_SetMenuParam('" + ParentWebPart.Qualifier + "','" + SPEncode.ScriptEncode(user.ID.ToString(CultureInfo.InvariantCulture)) + "','" + ((ParentWebPart.CallTrackingList == null) ? string.Empty : SPEncode.ScriptEncode(ParentWebPart.CallTrackingListId.ToString())) + "','" + ((ParentWebPart.EventList == null) ? string.Empty : SPEncode.ScriptEncode(ParentWebPart.EventListId.ToString())) + "'); GroupBoard_OnItem(this);";
				HyperLink hyperLink2 = new HyperLink();
				hyperLink2.Text = text;
				hyperLink2.NavigateUrl = "#";
				hyperLink2.Attributes["onfocus"] = "Whereabouts_SetMenuParam('" + ParentWebPart.Qualifier + "','" + SPEncode.ScriptEncode(user.ID.ToString(CultureInfo.InvariantCulture)) + "','" + ((ParentWebPart.CallTrackingList == null) ? string.Empty : SPEncode.ScriptEncode(ParentWebPart.CallTrackingListId.ToString())) + "','" + ((ParentWebPart.EventList == null) ? string.Empty : SPEncode.ScriptEncode(ParentWebPart.EventListId.ToString())) + "'); GroupBoard_OnLink(this);";
				hyperLink2.Attributes["onclick"] = "return false";
				tableCell2.Controls.Add(hyperLink2);
			}
			Image image = new Image();
			image.ImageUrl = SPEncode.UrlEncodeAsUrl(SPUtility.ContextImagesRoot + "blank.gif");
			image.Width = 13;
			image.Style["visibility"] = "hidden";
			tableCell3.Controls.Add(image);
			TableRow tableRow = new TableRow();
			tableRow.Cells.Add(tableCell2);
			tableRow.Cells.Add(tableCell3);
			table.Rows.Add(tableRow);
			tableCell.CssClass = "ms-gb-vb-title";
			tableCell.Height = Unit.Percentage(100.0);
			tableCell.Controls.Add(table);
			break;
		}
		case "Period":
			if (listItem != null)
			{
				string str = string.Empty;
				if (listItem["From"] != null)
				{
					str = ((DateTime)listItem["From"]).ToString("s", CultureInfo.InvariantCulture) + "Z";
				}
				string str2 = string.Empty;
				if (listItem["Until"] != null)
				{
					str2 = ((DateTime)listItem["Until"]).ToString("s", CultureInfo.InvariantCulture) + "Z";
				}
				string str3 = ((listItem["GoFromHome"] != null && (bool)listItem["GoFromHome"]) ? "1" : "0");
				string str4 = ((listItem["GoingHome"] != null && (bool)listItem["GoingHome"]) ? "1" : "0");
				string format = "pr = new Whereabouts_Period_Renderer({0},\"{1}\",\"{2}\",\"{3}\",\"{4}\");pr.BuildUI(\"{5}\");";
				format = string.Format(CultureInfo.InvariantCulture, format, SPEncode.ScriptEncode(ParentWebPart.Qualifier) + "DateOptions", SPEncode.ScriptEncode(str), SPEncode.ScriptEncode(str2), SPEncode.ScriptEncode(str3), SPEncode.ScriptEncode(str4), "Whereabouts_Period" + listItem.ID);
				string empty = string.Empty;
				empty += "<script>";
				empty = empty + "var renderPeriodValue = function(){" + format + "};";
				empty += "if(window.addEventListener) window.addEventListener(\"load\", renderPeriodValue, false);";
				empty += "else if(window.attachEvent) window.attachEvent(\"load\", renderPeriodValue);";
				empty += "</script>";
				tableCell.Attributes.Add("id", "Whereabouts_Period" + listItem.ID);
				tableCell.Text = empty;
			}
			break;
		}
		return tableCell;
	}

	private TableCell WAIMField(SPUser user, SPListItem listItem)
	{
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-gb-vb2";
		if (listItem != null)
		{
			string sIPAddress = ParentWebPart.PrincipalInfos[user.ID].SIPAddress;
			if (SPUtility.IsCompatibilityLevel15Up && !string.IsNullOrEmpty(sIPAddress))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "<span class='ms-imnSpan'><a href='#' onclick='IMNImageOnClick(event);return false;' class='ms-imnlink'><span class='ms-spimn-presenceWrapper ms-imnImg ms-spimn-imgSize-10x10'><img title='' alt='' name='imnmark' class='ms-spimn-img ms-spimn-presence-disconnected-10x10x32' src='/{0}/images/spimn.png' showofflinepawn='1' sip='{1}' id='imn_{2},type=sip' onload=\"var _This = this; IMNRC('{3}',_This);\" /></span></a></span>", SPUtility.ContextLayoutsFolder, SPHttpUtility.HtmlEncode(sIPAddress), ParentWebPart.Qualifier + listItem.ID.ToString(CultureInfo.InvariantCulture), SPHttpUtility.EcmaScriptStringLiteralEncode(sIPAddress));
				if (Page.AppRelativeVirtualPath == null)
				{
					Page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
				}
				try
				{
					EditingPageParser.VerifyControlOnSafeList(text, null, web, blockServerSideIncludes: true);
				}
				catch (SafeControls.UnsafeControlException ex)
				{
					ULS.SendTraceTag(539068483u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "TableCell catch exception on VerifyControlOnSafeList Exception: {0}", ex);
				}
				Control child;
				using (new AllowUnsafeControlsOverride())
				{
					child = base.TemplateControl.ParseControl(text, ignoreParserFilter: false);
				}
				tableCell.Controls.Add(child);
			}
			else
			{
				Image image = new Image();
				image.BorderWidth = 0;
				image.ImageAlign = ImageAlign.Middle;
				image.Height = 12;
				image.Width = 12;
				image.ImageUrl = SPEncode.UrlEncodeAsUrl(SPUtility.ContextImagesRoot + "blank.gif");
				image.Attributes.Add("alt", string.Empty);
				if (!string.IsNullOrEmpty(sIPAddress))
				{
					image.Attributes["onload"] = "IMNRC('" + SPEncode.ScriptEncode(sIPAddress) + "')";
					image.ID = "imn" + ParentWebPart.Qualifier + listItem.ID.ToString(CultureInfo.InvariantCulture);
				}
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
				htmlGenericControl.Controls.Add(image);
				tableCell.Controls.Add(htmlGenericControl);
			}
		}
		return tableCell;
	}

	private string GenerateCMViewUrlForUser(SPUser user, string baseViewId)
	{
		string text = string.Empty;
		if (Web != null && !string.IsNullOrEmpty(Web.Url))
		{
			string urlToEncode = SPUtility.GetWebLayoutsFolder(Web) + "GroupBoardRedirect.aspx";
			text = SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
			text += "?Template=404";
			text = text + "&View=" + baseViewId;
			text += "&Param=";
			string text2 = "ExpandedCallTo";
			text += SPHttpUtility.UrlKeyValueEncode("FilterField1=" + text2 + "&");
			if (user != null)
			{
				text += SPHttpUtility.UrlKeyValueEncode("FilterValue1=" + user.Name);
			}
		}
		return text;
	}

	private TableCell WAUnreadCMField(SPUser user)
	{
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-gb-vb2";
		SPList callTrackingList = ParentWebPart.CallTrackingList;
		if (callTrackingList == null)
		{
			return tableCell;
		}
		SPListItemCollection usersUnreadMemo = GroupBoardUtility.GetUsersUnreadMemo(user, callTrackingList);
		if (usersUnreadMemo != null && usersUnreadMemo.Count > 0)
		{
			string baseViewId = "4";
			ImageButton imageButton = new ImageButton();
			imageButton.BorderWidth = 0;
			imageButton.ImageAlign = ImageAlign.Middle;
			imageButton.ImageUrl = SPEncode.UrlEncodeAsUrl(SPUtility.ContextImagesRoot + "gbgetpc.gif");
			imageButton.Style["cursor"] = "pointer";
			imageButton.OnClientClick = "javascript:GoToPage('" + GenerateCMViewUrlForUser(user, baseViewId) + "');javascript:return false;";
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (SPListItem item in usersUnreadMemo)
			{
				if (num++ > 0)
				{
					stringBuilder.Append("\n");
				}
				stringBuilder.Append(GroupBoardUtility.GetContentForCallTracking(web, item));
			}
			imageButton.ToolTip = stringBuilder.ToString();
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
			htmlGenericControl.Controls.Add(imageButton);
			tableCell.Controls.Add(htmlGenericControl);
		}
		return tableCell;
	}
}
