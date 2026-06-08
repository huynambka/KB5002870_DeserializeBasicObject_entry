using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.Search.Admin.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The CrawledPropertyList class is no longer supported and will be removed in a future release.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CrawledPropertyList : QueryResultBase
{
	private enum Mode
	{
		Category,
		Find,
		FindInCategory
	}

	private Mode mode;

	private Category category;

	private string findText;

	private Schema schemaManager;

	private HtmlMenuLoc menu;

	private int count;

	public CrawledPropertyList(Schema schemaManager, Category category, string findText)
	{
		this.schemaManager = schemaManager;
		this.category = category;
		this.findText = findText;
		if (this.findText == null)
		{
			if (this.category == null)
			{
				throw new ArgumentNullException("category");
			}
			mode = Mode.Category;
		}
		else if (category == null)
		{
			mode = Mode.Find;
		}
		else
		{
			mode = Mode.FindInCategory;
		}
		if (Mode.Find == mode)
		{
			((Part)(object)this).Title = StringResourceManager.GetString(LocStringId.CrawledPropertyList_TitleBase) + SchemaUtilities.FormatString(LocStringId.CrawledPropertyList_NamesLike_FormatText, this.findText);
		}
		else
		{
			((Part)(object)this).Title = StringResourceManager.GetString(LocStringId.CrawledPropertyList_TitleBase) + this.category.Name;
		}
		base.ColumnURIs = "PropertyName; MappedTo; MappedToContent";
		base.ColumnDisplayNames = StringResourceManager.GetString(LocStringId.CrawledPropertyList_PropertyName_Text) + "; " + StringResourceManager.GetString(LocStringId.CrawledPropertyList_MappedTo_Text) + "; " + StringResourceManager.GetString(LocStringId.CrawledPropertyList_MappedToContent_Text);
		base.DataColumnURISchema = base.ColumnURIs + "; PropertyCode; DAV:href";
		base.MaxMatchingItemsNumber = 100;
		base.SupportItemIcon = false;
		base.SupportActionsMenu = true;
		base.SupportPaging = true;
		SupportShowHideDetail = false;
		m_bSupportTrimMatchingItemsToStart = true;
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
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<script language=\"javascript\">\r\n                        function QueryBoxKeyDown(event1)\r\n                        {\r\n                            var kCode = String.fromCharCode(event1.keyCode);\r\n                            if(kCode == \"\\n\" || kCode == \"\\r\")\r\n                            {   \r\n                                SearchForProperties();\r\n                            }\r\n                        }\r\n                        function SearchForProperties()\r\n                        {");
		if (Mode.FindInCategory == mode || mode == Mode.Category)
		{
			string value = SearchApplicationAdminPageBase.FormatPageUrl("listcrawledproperties.aspx?category=" + SPHttpUtility.EcmaScriptStringLiteralEncode(category.Name), (IBackupRestore)schemaManager.SearchApplication);
			stringBuilder.Append("window.location = '");
			stringBuilder.Append(value);
			stringBuilder.Append("&find=' + document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)val).ClientID) + "').value;");
		}
		else
		{
			string value2 = SearchApplicationAdminPageBase.FormatPageUrl("ListCategories.aspx", (IBackupRestore)schemaManager.SearchApplication);
			stringBuilder.Append("window.location = '");
			stringBuilder.Append(value2);
			stringBuilder.Append("&find=' + document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)val).ClientID) + "').value;");
		}
		stringBuilder.Append("}\r\n                        </script>");
		((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), key, stringBuilder.ToString());
		base.CreateChildControls();
	}

	internal override void PreRenderManagementControl()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		ToolBarButton val = new ToolBarButton();
		val.ImageUrl = ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, "upfolder.gif");
		val.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("ListCategories.aspx", (IBackupRestore)schemaManager.SearchApplication);
		val.TextLocId = LocStringId.CrawledPropertyList_AllCategories_Text;
		m_ctrlManagementToolBar.Controls.Add((Control)(object)val);
		m_ctrlManagementToolBar.Controls.Add((Control)new ToolBarSeparator());
		ToolBarButton val2 = new ToolBarButton();
		val2.Text = StringResourceManager.GetString(LocStringId.Schema_ManagedProperties_Label);
		val2.ToolTip = val2.Text;
		val2.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("/_admin/search/listmanagedproperties.aspx", (IBackupRestore)schemaManager.SearchApplication);
		m_ctrlManagementToolBar.Controls.Add((Control)(object)val2);
		m_ctrlManagementToolBar.Controls.Add((Control)new ToolBarSeparator());
		ToolBarButton val3 = new ToolBarButton();
		val3.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("/_admin/search/category.aspx?category=" + category.Name, (IBackupRestore)schemaManager.SearchApplication);
		val3.Text = StringResourceManager.GetString(LocStringId.Schema_EditCategory_Label);
		val3.ToolTip = val3.Text;
		m_ctrlManagementToolBar.Controls.Add((Control)(object)val3);
		m_ctrlManagementToolBar.Controls.Add((Control)new ToolBarCenterSpace());
		ToolBarLabel val4 = new ToolBarLabel();
		val4.Text = SchemaUtilities.FormatString(LocStringId.CrawledPropertyList_Count_FormatText, count);
		m_ctrlManagementToolBar.Controls.Add((Control)(object)val4);
		base.PreRenderManagementControl();
	}

	protected override void CreateActionMenusTemplates()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		CrawledPropertyActionHandler crawledPropertyActionHandler = new CrawledPropertyActionHandler(schemaManager);
		crawledPropertyActionHandler.ID = "actionHandler";
		((Control)(object)this).Controls.Add(crawledPropertyActionHandler);
		menu = new HtmlMenuLoc();
		((Control)(object)this).Controls.Add((Control)(object)menu);
		((Control)(object)menu).ID = "propertyMenu";
		HtmlMenuItemLoc val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "editMapPropertyMenuItem";
		((HtmlMenuItem)val).ImageURL = ResourceFilePath.SharedImageUrl("edititem.gif");
		((HtmlMenuItem)val).Parameters = "property";
		val.TextLocId = LocStringId.CrawledPropertyList_Menu_EditMapProperty_Text;
		crawledPropertyActionHandler.HookUpMenuItemToAction((HtmlMenuItem)(object)val, "editmap");
		((HtmlMenu)menu).MenuItems.Add((HtmlMenuItem)(object)val);
	}

	protected override string GenerateMenuButtonHtmlForItem(DataRow row, int iRow, string strHtmlInECB)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		string value = (string)row["PropertyCode"];
		HtmlMenuButtonLoc val = new HtmlMenuButtonLoc();
		((Control)(object)val).ID = "menu" + iRow.ToString(CultureInfo.InvariantCulture);
		((HtmlMenuButton)val).MenuID = ((Control)(object)menu).ClientID;
		((HtmlMenuButton)val).DisplayHtml = strHtmlInECB;
		((HtmlMenuButton)val).ClickThruURL = (string)row["DAV:href"];
		((HtmlMenuButton)val).Text = (string)row["PropertyName"];
		((HtmlMenuButton)val).Parameters.Add("property", value);
		return ((HtmlMenuButton)val).RenderAsHtml();
	}

	protected override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataTable table = new DataTable();
		table.Locale = CultureInfo.InvariantCulture;
		dataSet.Tables.Add(table);
		DataColumn column = new DataColumn("PropertyName");
		table.Columns.Add(column);
		column = new DataColumn("MappedTo");
		column.DataType = typeof(Literal);
		table.Columns.Add(column);
		column = new DataColumn("MappedToContent");
		table.Columns.Add(column);
		column = new DataColumn("PropertyCode");
		table.Columns.Add(column);
		column = new DataColumn("DAV:href");
		table.Columns.Add(column);
		count = 0;
		foreach (CrawledProperty item in mode switch
		{
			Mode.Category => category.GetAllCrawledProperties(), 
			Mode.Find => schemaManager.QueryCrawledProperties(findText, 0, default(Guid), null, forwardDirection: true), 
			Mode.FindInCategory => category.QueryCrawledProperties(findText, 0, default(Guid), null, forwardDirection: true), 
			_ => new List<CrawledProperty>(), 
		})
		{
			if (count >= startRowIndex && count < endRowIndex)
			{
				AddRow(item, ref table);
			}
			count++;
		}
		return dataSet;
	}

	private void AddRow(CrawledProperty property, ref DataTable table)
	{
		DataRow dataRow = table.NewRow();
		dataRow["PropertyName"] = SchemaUtilities.GetAsFriendlyName(property);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (ManagedProperty mappedManagedProperty in property.GetMappedManagedProperties())
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append("<a href=\"");
			string value = SearchApplicationAdminPageBase.FormatPageUrl("managedproperty.aspx", (IBackupRestore)schemaManager.SearchApplication);
			stringBuilder.Append(value);
			stringBuilder.Append("&property=");
			stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(mappedManagedProperty.Name));
			stringBuilder.Append("\">");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(mappedManagedProperty.Name));
			stringBuilder.Append("</a>");
		}
		Literal literal = new Literal();
		literal.Text = stringBuilder.ToString();
		dataRow["MappedTo"] = literal;
		dataRow["MappedToContent"] = SchemaUtilities.GetAsFriendlyName(property.IsMappedToContents);
		string text = (string)(dataRow["PropertyCode"] = SchemaUtilities.CreateCrawledPropertyParameters(property));
		dataRow["DAV:href"] = SearchApplicationAdminPageBase.FormatPageUrl("crawledproperty.aspx?" + text, (IBackupRestore)schemaManager.SearchApplication);
		table.Rows.Add(dataRow);
	}
}
