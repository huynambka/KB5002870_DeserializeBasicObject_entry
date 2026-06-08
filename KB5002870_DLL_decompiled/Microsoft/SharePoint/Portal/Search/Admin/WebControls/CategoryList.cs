using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.Search.Admin.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The CategoryList class is no longer supported and will be removed in a future release.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CategoryList : QueryResultBase
{
	private Schema schemaManager;

	private HtmlMenuLoc menu;

	public CategoryList(Schema schemaManager)
	{
		this.schemaManager = schemaManager;
		((WebPartLoc)this).TitleLocId = LocStringId.CategoryList_Title;
		base.ColumnURIs = "CategoryName; NumberOfProperties";
		base.ColumnDisplayNames = StringResourceManager.GetString(LocStringId.CategoryList_CategoryName_Text) + "; " + StringResourceManager.GetString(LocStringId.CategoryList_NumberOfProperties_Text);
		base.DataColumnURISchema = base.ColumnURIs + "; DAV:href";
		base.MaxMatchingItemsNumber = 100;
		base.SupportPaging = true;
		SupportShowHideDetail = false;
		base.SupportItemIcon = true;
		base.IsItemIconClickable = true;
		base.SupportActionsMenu = true;
	}

	internal override void PreRenderManagementControl()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		ToolBarButton val = new ToolBarButton();
		val.Text = StringResourceManager.GetString(LocStringId.Schema_ManagedProperties_Label);
		val.ToolTip = val.Text;
		val.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("/_admin/search/listmanagedproperties.aspx", (IBackupRestore)schemaManager.SearchApplication);
		m_ctrlManagementToolBar.Controls.Add((Control)(object)val);
		m_ctrlManagementToolBar.Controls.Add((Control)new ToolBarCenterSpace());
		base.PreRenderManagementControl();
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		base.FixLayout = false;
		base.OnInit(sender, e);
		base.ColumnNumberForEachItem = m_rgColumnURIs.Length;
	}

	protected override void CreateChildControls()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		Table table = new Table();
		((Control)(object)this).Controls.Add(table);
		TableRow tableRow = new TableRow();
		table.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		TextBoxLoc val = new TextBoxLoc();
		((Control)(object)val).ID = "queryBox";
		((WebControl)(object)val).Attributes.Add("onkeypress", "QueryBoxKeyDown(event);");
		tableCell.Controls.Add((Control)(object)val);
		tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		HyperLinkLoc val2 = new HyperLinkLoc();
		val2.AllowScriptInUrl = true;
		((HyperLink)(object)val2).Text = string.Empty;
		((HyperLink)(object)val2).ImageUrl = ResourceFilePath.SharedImageUrl("icongo01.gif");
		val2.NavigateUrl = "javascript:SearchForProperties()";
		tableCell.Controls.Add((Control)(object)val2);
		string key = "__SearchForProperties__";
		if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(key))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script language=\"javascript\">\r\n                            function QueryBoxKeyDown(event1)\r\n                            {\r\n                                var kCode = String.fromCharCode(event1.keyCode);\r\n                                if(kCode == \"\\n\" || kCode == \"\\r\")\r\n                                {   \r\n                                    SearchForProperties();\r\n                                }\r\n                            }\r\n                            function SearchForProperties()\r\n                            {\r\n                                window.location = '");
			stringBuilder.Append(SearchApplicationAdminPageBase.FormatPageUrl("listcrawledproperties.aspx", (IBackupRestore)schemaManager.SearchApplication));
			stringBuilder.Append("&find=' + document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)val).ClientID) + "').value; return false");
			stringBuilder.Append("}\r\n                            </script>");
			((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), key, stringBuilder.ToString());
		}
		base.CreateChildControls();
	}

	internal override string GetItemIconUrl(object oneDataRow, string strContentclass, string strFileName, int iPixelSize, out string strDescription)
	{
		strDescription = StringResourceManager.GetString(LocStringId.CategoryList_ViewPropertiesInThisCategory_Text);
		return ResourceFilePath.SharedImageUrl("folder.gif");
	}

	protected override void CreateActionMenusTemplates()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		CategoryActionHandler categoryActionHandler = new CategoryActionHandler(schemaManager);
		categoryActionHandler.ID = "actionHandler";
		((Control)(object)this).Controls.Add(categoryActionHandler);
		menu = new HtmlMenuLoc();
		((Control)(object)this).Controls.Add((Control)(object)menu);
		((Control)(object)menu).ID = "propertyMenu";
		HtmlMenuItemLoc val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "editCategoryMenuItem";
		((HtmlMenuItem)val).ImageURL = ResourceFilePath.SharedImageUrl("edititem.gif");
		((HtmlMenuItem)val).Parameters = "property";
		val.TextLocId = LocStringId.CategoryList_Menu_EditCategory_Text;
		categoryActionHandler.HookUpMenuItemToAction((HtmlMenuItem)(object)val, "editcategory");
		((HtmlMenu)menu).MenuItems.Add((HtmlMenuItem)(object)val);
		val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "deleteMenuItem";
		((HtmlMenuItem)val).ImageURL = ResourceFilePath.SharedImageUrl("delete.gif");
		((HtmlMenuItem)val).Parameters = "property";
		val.TextLocId = LocStringId.CategoryList_Menu_Delete_Text;
		categoryActionHandler.HookUpMenuItemToAction((HtmlMenuItem)(object)val, "delete");
		((HtmlMenu)menu).MenuItems.Add((HtmlMenuItem)(object)val);
	}

	protected override string GenerateMenuButtonHtmlForItem(DataRow row, int iRow, string strHtmlInECB)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		string text = (string)row["CategoryName"];
		HtmlMenuButtonLoc val = new HtmlMenuButtonLoc();
		((Control)(object)val).ID = "menu" + iRow.ToString(CultureInfo.InvariantCulture);
		((HtmlMenuButton)val).MenuID = ((Control)(object)menu).ClientID;
		((HtmlMenuButton)val).DisplayHtml = strHtmlInECB;
		((HtmlMenuButton)val).ClickThruURL = (string)row["DAV:href"];
		((HtmlMenuButton)val).Text = text;
		((HtmlMenuButton)val).Parameters.Add("property", text);
		return ((HtmlMenuButton)val).RenderAsHtml();
	}

	protected override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataTable table = new DataTable();
		table.Locale = CultureInfo.InvariantCulture;
		dataSet.Tables.Add(table);
		DataColumn column = new DataColumn("CategoryName");
		table.Columns.Add(column);
		column = new DataColumn("NumberOfProperties");
		table.Columns.Add(column);
		column = new DataColumn("DAV:href");
		table.Columns.Add(column);
		foreach (Category allCategory in schemaManager.AllCategories)
		{
			AddRow(allCategory, ref table);
		}
		return dataSet;
	}

	private void AddRow(Category category, ref DataTable table)
	{
		DataRow dataRow = table.NewRow();
		dataRow["CategoryName"] = category.Name;
		dataRow["NumberOfProperties"] = category.CrawledPropertyCount.ToString(CultureInfo.InvariantCulture);
		dataRow["DAV:href"] = SearchApplicationAdminPageBase.FormatPageUrl("listcrawledproperties.aspx?category=" + SPHttpUtility.UrlKeyValueEncode(category.Name), (IBackupRestore)schemaManager.SearchApplication);
		table.Rows.Add(dataRow);
	}
}
