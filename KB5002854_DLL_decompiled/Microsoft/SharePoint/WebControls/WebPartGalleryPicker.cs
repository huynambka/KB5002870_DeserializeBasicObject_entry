using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[Obsolete("Functionality has been superceded by the WebPartAdder class.")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class WebPartGalleryPicker : Control
{
	private const string StrPageLibViewFields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"QuickAddGroups\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef><FieldRef Name=\"Group\"></FieldRef>";

	private const string WebPartGroupColumnName = "QuickAddGroups";

	private const string WebPartGroupNameSeperator = ";#";

	private const int MaxNumberOfWebParts = 500;

	private const string SuggestedWebPartsViewStateKey = "SuggestedWebParts";

	private const string ListWebPartsViewStateKey = "ListWebParts";

	private const string AllWebPartsViewStateKey = "AllWebParts";

	private const string SuggestedWebPartsCheckBoxPrefix = "SuggestedWebPartsCheckBox_";

	private const string ListWebPartsCheckBoxPrefix = "ListWebPartsCheckBox_";

	private const string AllWebPartsCheckBoxPrefix = "AllWebPartCheckBox_";

	private const string SuggestedWebPartsTablePrefix = "SuggestedWebPartsTable_";

	private const string ListWebPartsTablePrefix = "ListWebPartsTable_";

	private const string AllWebPartsTablePrefix = "AllWebPartTable_";

	private const string HeaderTableSuffix = "_HeaderTable";

	private const string WebPartTableSuffix = "_WebPartTable";

	private const string ExpandCollapseImageSuffix = "_ExpandCollapseImage";

	private const string ExpandCollapseLinkSuffix = "_ExpandCollapseLink";

	private Table webPartTable;

	private string[] groups;

	private bool showListsAndLibraries;

	private List<CheckBox> suggestedWebPartCheckBoxes = new List<CheckBox>();

	private List<CheckBox> listsCheckBoxes = new List<CheckBox>();

	private List<CheckBox> allWebPartCheckBoxes = new List<CheckBox>();

	private List<WebPartInfo> suggestedWebPartInfos = new List<WebPartInfo>();

	private List<WebPartInfo> listsInfos = new List<WebPartInfo>();

	private List<WebPartInfo> allWebPartInfos = new List<WebPartInfo>();

	private string zoneName;

	private int numberOfWebPartsAdded;

	private string ExpandCollapseScript = "\r\nfunction WebPartGalleryPickerExpandOrCollapse(imageId,tableId)\r\n{\r\n   var table = document.getElementById(tableId);\r\n   var image = document.getElementById(imageId);\r\n   var divId = 'WebpartPickerMainDiv';\r\n   if ((table != null)&&(image != null))\r\n   {        \r\n        if (table.style.display != 'none')\r\n        {\r\n            table.style.display = 'none';\r\n            image.src = '" + SPUtility.ContextImagesRoot + "plus.gif';\r\n        }\r\n        else\r\n        {\r\n            table.style.display = '';\r\n            image.src = '" + SPUtility.ContextImagesRoot + "minus.gif';\r\n            image.scrollIntoView();\r\n        }        \r\n   }\r\n}\r\n\r\nfunction WebPartGalleryPickerAnchorEvent()\r\n{\r\n}\r\n";

	private SPWeb currentWeb;

	public SPWeb ContextWeb => SPControl.GetContextWeb(Context);

	public SPWeb CurrentWeb
	{
		get
		{
			if (currentWeb == null)
			{
				currentWeb = SPContext.Current.Web;
			}
			return currentWeb;
		}
	}

	public WebPartGalleryPicker(string[] groups, bool showListsAndLibraries, string zoneName)
	{
		this.groups = groups;
		this.showListsAndLibraries = showListsAndLibraries;
		this.zoneName = zoneName;
		suggestedWebPartInfos = new List<WebPartInfo>();
		allWebPartInfos = new List<WebPartInfo>();
		listsInfos = new List<WebPartInfo>();
		suggestedWebPartCheckBoxes = new List<CheckBox>();
		allWebPartCheckBoxes = new List<CheckBox>();
		listsCheckBoxes = new List<CheckBox>();
		numberOfWebPartsAdded = 0;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		InitializeWebPartTable();
		if (groups != null && groups.Length > 0)
		{
			FindSTSWebParts(groups);
			AddWebPartsChoices(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SuggestedWebParts"), new object[1] { zoneName }), suggestedWebPartInfos, suggestedWebPartCheckBoxes, "SuggestedWebPartsCheckBox_", "SuggestedWebPartsTable_", string.Format(CultureInfo.InvariantCulture, SPResource.GetString("NoPartsFoundSuggested"), new object[1] { GetGroupNames() }));
		}
		if (showListsAndLibraries)
		{
			FindListWebParts();
			AddWebPartsChoices(SPResource.GetString("ListsAndLibrariesWebParts"), listsInfos, listsCheckBoxes, "ListWebPartsCheckBox_", "ListWebPartsTable_", SPResource.GetString("NoPartsFoundListAndLibraries"));
		}
		FindAllWebParts();
		AddAllWebPartsSection();
		AddWarningTableIfMaxWebPartsAdded();
		base.CreateChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(WebPartGalleryPicker), "WebPartGalleryPickerExpandOrCollapse"))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(WebPartGalleryPicker), "WebPartGalleryPickerExpandOrCollapse", ExpandCollapseScript);
		}
		base.OnLoad(e);
	}

	private SPListItemCollection GetWebPartCatalogItems(string[] filterGroups)
	{
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				SPDocumentLibrary sPDocumentLibrary = null;
				if (CurrentWeb.IsRootWeb)
				{
					foreach (SPList list in CurrentWeb.Lists)
					{
						if (list.BaseTemplate == SPListTemplateType.WebPartCatalog)
						{
							sPDocumentLibrary = (SPDocumentLibrary)list;
							break;
						}
					}
				}
				else
				{
					sPDocumentLibrary = (SPDocumentLibrary)CurrentWeb.Site.GetCatalog(SPListTemplateType.WebPartCatalog);
				}
				if (sPDocumentLibrary != null)
				{
					SPQuery sPQuery = new SPQuery();
					sPQuery.IncludeMandatoryColumns = true;
					sPQuery.ViewFields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"QuickAddGroups\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef><FieldRef Name=\"Group\"></FieldRef>";
					StringBuilder stringBuilder = new StringBuilder("<OrderBy><FieldRef Name=\"Title\"/></OrderBy>");
					if (filterGroups != null && filterGroups.Length != 0)
					{
						stringBuilder.Append("<Where>");
						stringBuilder.Append(GetQuery(filterGroups));
						stringBuilder.Append("</Where>");
					}
					sPQuery.Query = stringBuilder.ToString();
					return sPDocumentLibrary.GetItems(sPQuery);
				}
				return null;
			}
			catch (Exception)
			{
				return null;
			}
		}
	}

	private void FindAllWebParts()
	{
		if (ViewState["AllWebParts"] == null)
		{
			FindSTSWebParts(allWebPartInfos, resort: false, null);
			VirtualServerWebPartDataProvider virtualServerWebPartDataProvider = new VirtualServerWebPartDataProvider(CurrentWeb);
			if (virtualServerWebPartDataProvider.WebpartListForWebCulture != null)
			{
				foreach (WebPartData value in virtualServerWebPartDataProvider.WebpartListForWebCulture.Values)
				{
					WebPartInfo webPartInfo = new WebPartInfo();
					webPartInfo.Description = value.Description;
					webPartInfo.PartLargeImage = value.PartImageLink;
					webPartInfo.Title = (string.IsNullOrEmpty(value.Title) ? value.FileName : value.Title);
					webPartInfo.ToolTip = (string.IsNullOrEmpty(value.Title) ? SPResource.GetString("NoWebPartTitleToolTip") : value.Title);
					webPartInfo.Group = SPResource.GetString("MiscellaneousWebPartGroup");
					webPartInfo.Key = "virtualserverwp:" + value.FilePath.Replace('\\', '/') + ";" + SPHttpUtility.UrlKeyValueEncode(webPartInfo.Title);
					webPartInfo.TypeName = value.TypeName;
					allWebPartInfos.Add(webPartInfo);
				}
			}
			allWebPartInfos.Sort(new AllWebPartInfoSorter());
			ViewState["AllWebParts"] = allWebPartInfos;
		}
		else
		{
			allWebPartInfos = (List<WebPartInfo>)ViewState["AllWebParts"];
		}
	}

	private void FindSTSWebParts(string[] groups)
	{
		if (ViewState["SuggestedWebParts"] == null)
		{
			FindSTSWebParts(suggestedWebPartInfos, resort: true, groups);
			ViewState["SuggestedWebParts"] = suggestedWebPartInfos;
		}
		else
		{
			suggestedWebPartInfos = (List<WebPartInfo>)ViewState["SuggestedWebParts"];
		}
	}

	private void FindSTSWebParts(List<WebPartInfo> list, bool resort, string[] groups)
	{
		if (list == null)
		{
			return;
		}
		SPListItemCollection webPartCatalogItems = GetWebPartCatalogItems(groups);
		try
		{
			if (webPartCatalogItems == null || webPartCatalogItems.Count < 1)
			{
				return;
			}
		}
		catch (SPException)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < webPartCatalogItems.Count; i++)
		{
			string text = SPUtility.GetLocalizedString((string)webPartCatalogItems[i].GetValue("Title"), null, (uint)CultureInfo.CurrentUICulture.LCID);
			string text2 = SPUtility.GetLocalizedString((string)webPartCatalogItems[i].GetValue("WebPartDescription"), null, (uint)CultureInfo.CurrentUICulture.LCID);
			string localizedString = SPUtility.GetLocalizedString((string)webPartCatalogItems[i].GetValue("Group"), null, (uint)CultureInfo.CurrentUICulture.LCID);
			string toolTip = text;
			localizedString = (string.IsNullOrEmpty(localizedString) ? SPResource.GetString("MiscellaneousWebPartGroup") : localizedString);
			if (text == null)
			{
				text = webPartCatalogItems[i].Name;
				flag = true;
				toolTip = SPResource.GetString("NoWebPartTitleToolTip");
			}
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			WebPartInfo webPartInfo = new WebPartInfo();
			webPartInfo.Title = text;
			webPartInfo.ToolTip = toolTip;
			webPartInfo.Description = text2;
			webPartInfo.PartLargeImage = ComputePartLargeImageUrl(webPartCatalogItems[i]);
			string text3 = (string)webPartCatalogItems[i].GetValue("EncodedAbsUrl");
			webPartInfo.Key = SPHttpUtility.UrlKeyValueEncode(text3) + ";" + SPHttpUtility.UrlKeyValueEncode(webPartInfo.Title);
			webPartInfo.Group = localizedString;
			int num = text3.LastIndexOf('/');
			webPartInfo.TypeName = ((num >= 0) ? text3.Substring(num + 1) : string.Empty);
			list.Add(webPartInfo);
		}
		if (resort && flag)
		{
			list.Sort(new WebPartInfoSorter());
		}
	}

	private void FindListWebParts()
	{
		if (ViewState["ListWebParts"] == null)
		{
			SPListCollection lists = CurrentWeb.Lists;
			foreach (SPList item in lists)
			{
				if (ShowList(item))
				{
					WebPartInfo webPartInfo = new WebPartInfo();
					webPartInfo.Title = item.Title;
					webPartInfo.ToolTip = item.Title;
					webPartInfo.Description = item.Description;
					webPartInfo.PartLargeImage = item.ImageUrl;
					webPartInfo.Key = item.ListViewWebPartKey;
					webPartInfo.TypeName = null;
					listsInfos.Add(webPartInfo);
				}
			}
			ViewState["ListWebParts"] = listsInfos;
		}
		else
		{
			listsInfos = (List<WebPartInfo>)ViewState["ListWebParts"];
		}
	}

	private string ComputePartLargeImageUrl(SPListItem item)
	{
		string text = (string)item.GetValue("WebPartPartImageLarge");
		if (text != null && (text.StartsWith("_WPR_") || text.StartsWith("_WPSRR_")))
		{
			string assembly = (string)item.GetValue("WebPartAssembly");
			string typeName = (string)item.GetValue("WebPartTypeName");
			try
			{
				TypeCacheEntry typeCacheEntry = null;
				SPWeb sPWeb = Utility.CurrentWeb();
				if (sPWeb != null)
				{
					typeCacheEntry = sPWeb.TypeCache.GetTypeCacheEntry(sPWeb, assembly, typeName);
				}
				if (typeCacheEntry != null && sPWeb != null)
				{
					if (text.StartsWith("_WPR_"))
					{
						string newValue = sPWeb.Url + "/" + typeCacheEntry.WebRelativeClassResourcePath;
						text = text.Replace("_WPR_", newValue);
					}
					else if (text.StartsWith("_WPSRR_"))
					{
						string serverRelativeUrlFromUrl = sPWeb.GetServerRelativeUrlFromUrl(typeCacheEntry.WebRelativeClassResourcePath);
						text = text.Replace("_WPSRR_", serverRelativeUrlFromUrl);
					}
				}
			}
			catch
			{
			}
		}
		return text;
	}

	private bool ShowList(SPList list)
	{
		if (!list.Hidden)
		{
			if (list is SPDocumentLibrary)
			{
				return !((SPDocumentLibrary)list).IsCatalog;
			}
			return true;
		}
		return false;
	}

	public string[] GetListOfSelectedWebParts()
	{
		ArrayList arrayList = new ArrayList();
		EnsureChildControls();
		if (groups != null && groups.Length > 0)
		{
			GetCheckBoxes(suggestedWebPartCheckBoxes, suggestedWebPartInfos, arrayList);
		}
		if (showListsAndLibraries)
		{
			GetCheckBoxes(listsCheckBoxes, listsInfos, arrayList);
		}
		GetCheckBoxes(allWebPartCheckBoxes, allWebPartInfos, arrayList);
		return (string[])arrayList.ToArray(typeof(string));
	}

	private string GetGroupNames()
	{
		if (groups == null || groups.Length <= 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(groups[0]);
		for (int i = 1; i < groups.Length; i++)
		{
			stringBuilder.Append(" , ");
			stringBuilder.Append(groups[i]);
		}
		return stringBuilder.ToString();
	}

	private void GetCheckBoxes(List<CheckBox> checkBoxes, List<WebPartInfo> infos, ArrayList webParts)
	{
		for (int i = 0; i < checkBoxes.Count && checkBoxes[i] != null; i++)
		{
			if (checkBoxes[i].Checked)
			{
				webParts.Add(infos[i].Key);
			}
		}
	}

	private string GetQuery(string[] filterGroups)
	{
		if (filterGroups == null || filterGroups.Length <= 0)
		{
			return null;
		}
		string text = GetOneGroupItem(filterGroups[0]);
		for (int i = 1; i < filterGroups.Length; i++)
		{
			text = combineItems(text, GetOneGroupItem(filterGroups[i]));
		}
		return text;
	}

	private string GetOneGroupItem(string groupName)
	{
		return "<Contains><FieldRef Name=\"QuickAddGroups\"/><Value Type=\"Text\">;#" + SPHttpUtility.HtmlEncode(groupName) + ";#</Contains></Eq>";
	}

	private string combineItems(string query1, string query2)
	{
		return "<Or>" + query1 + query2 + "</Or>";
	}

	private void AddAllWebPartsSection()
	{
		if (numberOfWebPartsAdded <= 500)
		{
			string headerTitle = SPResource.GetString("AllWebParts");
			if (allWebPartInfos.Count > 0)
			{
				Table table = CreateHeaderTable();
				table.ID = SPHttpUtility.HtmlEncode("AllWebPartTable__HeaderTable");
				TableRow tableRow = new TableRow();
				tableRow.Attributes.Add("height", "1px");
				tableRow.Attributes.Add("bgcolor", "f2f8ff");
				tableRow.Cells.Add(new TableCell());
				table.Rows.Add(tableRow);
				Table table2 = CreateGroupedSectionTable(allWebPartInfos, allWebPartCheckBoxes, "AllWebPartCheckBox_", string.Empty);
				table2.ID = SPHttpUtility.HtmlEncode("AllWebPartTable__WebPartTable");
				AddControlToCell(webPartTable, table);
				AddControlToCell(webPartTable, table2);
				AddExpandCollapseIcon(headerTitle, table, table2, suggestedWebPartInfos.Count > 0);
			}
			else
			{
				AddWebPartsChoices(headerTitle, allWebPartInfos, allWebPartCheckBoxes, "AllWebPartTable_", "AllWebPartCheckBox_", SPResource.GetString("NoPartsFoundAllWebParts"));
			}
		}
	}

	private void InitializeWebPartTable()
	{
		if (webPartTable == null)
		{
			webPartTable = new Table();
			webPartTable.CellPadding = 0;
			webPartTable.CellSpacing = 0;
			webPartTable.ID = "WebPartGalleryPickerMainTable";
			webPartTable.CssClass = "ms-descriptiontext";
			webPartTable.Width = new Unit(100.0, UnitType.Percentage);
			Controls.Add(webPartTable);
		}
	}

	private void AddWebPartsChoices(string headerTitle, List<WebPartInfo> webPartsToShow, List<CheckBox> checkBoxes, string checkBoxPrefix, string tablePrefix, string noWebPartsMessage)
	{
		if (numberOfWebPartsAdded <= 500)
		{
			Table table = CreateHeaderTable();
			table.ID = SPHttpUtility.HtmlEncode(tablePrefix + "_HeaderTable");
			Table table2 = CreateSectionTable(webPartsToShow, checkBoxes, checkBoxPrefix, noWebPartsMessage);
			table2.ID = SPHttpUtility.HtmlEncode(tablePrefix + "_WebPartTable");
			AddControlToCell(webPartTable, table);
			AddControlToCell(webPartTable, table2);
			AddExpandCollapseIcon(headerTitle, table, table2, isCollapsed: false);
		}
	}

	private static void AddExpandCollapseIcon(string headerTitle, Table table, Table tableToCollapse, bool isCollapsed)
	{
		string text = (isCollapsed ? "plus.gif" : "minus.gif");
		string imageUrl = SPUtility.ContextImagesRoot + text;
		string text2 = SPResource.GetString(SPHttpUtility.HtmlEncode("ExpandCollapseAltText"));
		TableCell tableCell = table.Rows[0].Cells[0];
		tableCell.HorizontalAlign = ((!Utility.IsBidiWeb()) ? HorizontalAlign.Left : HorizontalAlign.Right);
		Image image = new Image();
		image.ID = SPHttpUtility.HtmlEncode(table.ID + "_ExpandCollapseImage");
		image.ImageUrl = imageUrl;
		image.ToolTip = text2 + " " + SPHttpUtility.HtmlEncode(headerTitle);
		image.AlternateText = text2;
		tableCell.Controls.Add(image);
		string value = string.Format(CultureInfo.InvariantCulture, "WebPartGalleryPickerExpandOrCollapse('{0}','{1}')", new object[2] { image.ClientID, tableToCollapse.ClientID });
		tableCell.Attributes.Add("onclick", value);
		tableCell.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "&#160;")));
		tableCell.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "&#160;")));
		HtmlAnchor htmlAnchor = new HtmlAnchor();
		htmlAnchor.ID = SPHttpUtility.HtmlEncode(table.ID + "_ExpandCollapseLink");
		htmlAnchor.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(headerTitle)));
		htmlAnchor.Title = image.ToolTip;
		htmlAnchor.Attributes.Add("href", "javascript:WebPartGalleryPickerAnchorEvent()");
		tableCell.Controls.Add(htmlAnchor);
		tableCell.Attributes.Add("onmouseover", "this.style.cursor='hand'");
		tableCell.Attributes.Add("onmouseout", "this.style.cursor='default'");
		if (isCollapsed)
		{
			tableToCollapse.Attributes.Add("style", "display:none");
		}
	}

	private void AddWarningTableIfMaxWebPartsAdded()
	{
		if (numberOfWebPartsAdded > 500)
		{
			Table table = new Table();
			table.CellPadding = 0;
			table.CellSpacing = 0;
			table.CssClass = "ms-descriptiontext";
			table.Width = new Unit(100.0, UnitType.Percentage);
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			Image image = new Image();
			image.Height = new Unit(8.0, UnitType.Pixel);
			image.ImageUrl = SPUtility.GetImageUrlWithRevision(SPUtility.ContextImagesRoot + "blank.gif");
			tableCell.Controls.Add(image);
			tableRow.Cells.Add(tableCell);
			table.Rows.Add(tableRow);
			tableRow = new TableRow();
			tableRow.Width = new Unit(100.0, UnitType.Percentage);
			tableCell = new TableCell();
			tableCell.CssClass = "ms-webpartpickeralign ms-webpartpickerwarning";
			tableCell.Width = new Unit(100.0, UnitType.Percentage);
			LiteralControl child = new LiteralControl(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("MaximumNumberOfWebPartsDisplayed"), new object[1] { 500.ToString(CultureInfo.CurrentUICulture) }));
			tableCell.Controls.Add(child);
			tableRow.Cells.Add(tableCell);
			table.Rows.Add(tableRow);
			Controls.Add(table);
		}
	}

	private static void AddControlToCell(Table table, Control ctrl)
	{
		TableRow tableRow = new TableRow();
		table.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(ctrl);
	}

	private static Table CreateHeaderTable()
	{
		Table table = new Table();
		table.CellPadding = 0;
		table.CellSpacing = 0;
		table.CssClass = "ms-descriptiontext";
		table.Width = new Unit(100.0, UnitType.Percentage);
		TableRow tableRow = new TableRow();
		tableRow.Attributes.Add("valign", "center");
		table.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-WPTitle";
		tableRow.Cells.Add(tableCell);
		table.Attributes.Add("bgcolor", "#c1dafa");
		TableRow tableRow2 = new TableRow();
		tableRow2.Attributes.Add("height", "1px");
		tableRow2.Attributes.Add("bgcolor", "83b0ec");
		tableRow2.Cells.Add(new TableCell());
		table.Rows.Add(tableRow2);
		return table;
	}

	private Table CreateGroupedSectionTable(List<WebPartInfo> webPartsToShow, List<CheckBox> checkBoxes, string checkBoxPrefix, string noWebPartsMessage)
	{
		Table table = CreateWebPartsTable();
		if (webPartsToShow == null || webPartsToShow.Count == 0)
		{
			AddNoWebPartsMessage(table, noWebPartsMessage);
		}
		else
		{
			int num = 0;
			string text = webPartsToShow[0].Group;
			List<WebPartInfo> list = new List<WebPartInfo>();
			while (num < webPartsToShow.Count)
			{
				if (webPartsToShow[num].Group.Equals(text, StringComparison.CurrentCulture))
				{
					list.Add(webPartsToShow[num++]);
					continue;
				}
				if (numberOfWebPartsAdded > 500)
				{
					break;
				}
				AddHeaderRow(table, text);
				AddWebPartsToSectionTable(table, list, checkBoxes, checkBoxPrefix, string.Empty);
				list = new List<WebPartInfo>();
				text = webPartsToShow[num].Group;
			}
			if (list.Count > 0 && numberOfWebPartsAdded <= 500)
			{
				AddHeaderRow(table, text);
				AddWebPartsToSectionTable(table, list, checkBoxes, checkBoxPrefix, string.Empty);
			}
		}
		return table;
	}

	private void AddWebPartsToSectionTable(Table sectionTable, List<WebPartInfo> webPartsToShow, List<CheckBox> checkBoxes, string checkBoxPrefix, string noWebPartsMessage)
	{
		if (webPartsToShow == null || webPartsToShow.Count == 0)
		{
			AddNoWebPartsMessage(sectionTable, noWebPartsMessage);
			return;
		}
		for (int i = 0; i < webPartsToShow.Count; i++)
		{
			numberOfWebPartsAdded++;
			if (numberOfWebPartsAdded > 500)
			{
				break;
			}
			TableRow tableRow = new TableRow();
			if (i == 0)
			{
				tableRow.Attributes.Add("style", "padding-top:8px");
			}
			tableRow.Width = new Unit(100.0, UnitType.Percentage);
			AddBlankCell(tableRow, 10);
			AddBlankCell(tableRow, 10);
			TableCell tableCell = new TableCell();
			tableCell.Width = new Unit(15.0, UnitType.Pixel);
			CheckBox checkBox = new CheckBox();
			string text = (string.IsNullOrEmpty(webPartsToShow[i].TypeName) ? checkBoxes.Count.ToString(CultureInfo.InvariantCulture) : (checkBoxes.Count.ToString(CultureInfo.InvariantCulture) + "_" + webPartsToShow[i].TypeName));
			checkBox.ID = checkBoxPrefix + text;
			checkBox.InputAttributes.Add("title", webPartsToShow[i].Title);
			checkBox.LabelAttributes.Add("title", webPartsToShow[i].Title);
			checkBoxes.Add(checkBox);
			tableCell.Controls.Add(checkBox);
			tableRow.Cells.Add(tableCell);
			tableCell = new TableCell();
			tableCell.Width = new Unit(20.0, UnitType.Pixel);
			Image image = new Image();
			if (string.IsNullOrEmpty(webPartsToShow[i].PartLargeImage))
			{
				image.ImageUrl = Utility.MakeLayoutsRootServerRelative("images/webpart.gif");
			}
			else
			{
				image.ImageUrl = webPartsToShow[i].PartLargeImage;
			}
			image.Width = new Unit(20.0, UnitType.Pixel);
			image.Height = new Unit(20.0, UnitType.Pixel);
			image.ToolTip = webPartsToShow[i].ToolTip;
			image.AlternateText = WebPartPageResource.GetString("WebPartIcon");
			tableCell.Controls.Add(image);
			tableCell.Attributes.Add("style", "padding-left:6px;padding-right:6px");
			tableRow.Cells.Add(tableCell);
			tableCell = new TableCell();
			tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(webPartsToShow[i].Title)));
			tableCell.CssClass = "ms-bold ms-webpartpickerpagetext";
			tableCell.HorizontalAlign = ((!Utility.IsBidiWeb()) ? HorizontalAlign.Left : HorizontalAlign.Right);
			tableCell.Width = new Unit(100.0, UnitType.Percentage);
			tableRow.Cells.Add(tableCell);
			sectionTable.Rows.Add(tableRow);
			tableRow = new TableRow();
			AddBlankCell(tableRow, 10);
			AddBlankCell(tableRow, 10);
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell = new TableCell();
			tableCell.CssClass = "ms-webpartpickerpagetext";
			tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(webPartsToShow[i].Description)));
			tableCell.HorizontalAlign = ((!Utility.IsBidiWeb()) ? HorizontalAlign.Left : HorizontalAlign.Right);
			tableCell.VerticalAlign = VerticalAlign.Top;
			tableCell.Attributes.Add("style", "padding-bottom:12px");
			tableRow.Cells.Add(tableCell);
			sectionTable.Rows.Add(tableRow);
		}
	}

	private static void AddNoWebPartsMessage(Table sectionTable, string message)
	{
		TableRow tableRow = new TableRow();
		tableRow.Attributes.Add("valign", "center");
		AddBlankCell(tableRow, 10);
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-WPTitle";
		tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(message)));
		tableCell.HorizontalAlign = ((!Utility.IsBidiWeb()) ? HorizontalAlign.Left : HorizontalAlign.Right);
		tableCell.ColumnSpan = 4;
		tableCell.Attributes.Add("style", "padding-left:16px");
		tableCell.Attributes.Add("bgcolor", "f2f8ff");
		tableRow.Cells.Add(tableCell);
		sectionTable.Rows.Add(tableRow);
	}

	private static void AddBlankCell(TableRow row, int width)
	{
		TableCell tableCell = new TableCell();
		tableCell.Text = string.Format(CultureInfo.InvariantCulture, "&#160;");
		tableCell.Attributes.Add("style", "padding-right:" + width + "px");
		row.Cells.Add(tableCell);
	}

	private static void AddHeaderRow(Table sectionTable, string message)
	{
		TableRow tableRow = new TableRow();
		tableRow.Attributes.Add("valign", "center");
		AddBlankCell(tableRow, 10);
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-WPTitle";
		tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(message)));
		tableCell.HorizontalAlign = ((!Utility.IsBidiWeb()) ? HorizontalAlign.Left : HorizontalAlign.Right);
		tableCell.ColumnSpan = 4;
		tableCell.Attributes.Add("style", "padding-left:16px");
		tableCell.Attributes.Add("bgcolor", "d6e8ff");
		tableRow.Cells.Add(tableCell);
		sectionTable.Rows.Add(tableRow);
	}

	private Table CreateSectionTable(List<WebPartInfo> webPartsToShow, List<CheckBox> checkBoxes, string checkBoxPrefix, string noWebPartsMessage)
	{
		Table table = CreateWebPartsTable();
		AddWebPartsToSectionTable(table, webPartsToShow, checkBoxes, checkBoxPrefix, noWebPartsMessage);
		return table;
	}

	private Table CreateWebPartsTable()
	{
		Table table = new Table();
		table.CellPadding = 0;
		table.CellSpacing = 0;
		table.Attributes.Add("bgcolor", "f2f8ff");
		table.CssClass = "ms-descriptiontext";
		table.Width = new Unit(100.0, UnitType.Percentage);
		return table;
	}

	public static string RemoveExtension(string filename)
	{
		if (string.IsNullOrEmpty(filename))
		{
			return filename;
		}
		string result = filename;
		int num = filename.LastIndexOf('.');
		if (num != -1)
		{
			result = filename.Substring(0, num);
		}
		return result;
	}
}
