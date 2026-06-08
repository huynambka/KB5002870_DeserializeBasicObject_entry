using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search;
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
[Obsolete("The ManagedPropertyList class is no longer supported and will be removed in a future release.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ManagedPropertyList : QueryResultBase
{
	private Schema schemaManager;

	private HtmlMenuLoc menu;

	private PageLevelError pageLevelError;

	public ManagedPropertyList(Schema schemaManager, PageLevelError pageLevelError)
	{
		this.schemaManager = schemaManager;
		this.pageLevelError = pageLevelError;
		((WebPartLoc)this).TitleLocId = Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_Title;
		base.ColumnURIs = "PropertyName; Type; UserDefined; AllowScoping; Optimized; Mappings";
		base.ColumnDisplayNames = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_PropertyName_Text) + "; " + Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_Type_Text) + "; " + Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_UserDefined_Text) + "; " + Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_AllowScoping_Text) + "; " + Microsoft.Office.Server.Search.StringResourceManager.GetString(Microsoft.Office.Server.Search.LocStringId.ManagedPropertyList_Optimized_Text) + "; " + Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_Mappings_Text);
		base.DataColumnURISchema = base.ColumnURIs + "; DAV:href";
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

	internal override void PreRenderManagementControl()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		ToolBarButton val = new ToolBarButton();
		((Control)(object)val).ID = "newPropertyButton";
		val.ImageUrl = ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, "newitem.gif");
		val.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("managedproperty.aspx", (IBackupRestore)schemaManager.SearchApplication);
		val.TextLocId = Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_NewManagedProperty_Text;
		val.ToolTipLocId = Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_NewManagedProperty_Tip_Text;
		m_ctrlManagementToolBar.Controls.Add((Control)(object)val);
		m_ctrlManagementToolBar.Controls.Add((Control)new ToolBarSeparator());
		ToolBarButton val2 = new ToolBarButton();
		val2.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Schema_CrawledProperties_Label);
		val2.ToolTip = val2.Text;
		val2.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("/_admin/search/listcrawledproperties.aspx", (IBackupRestore)schemaManager.SearchApplication);
		m_ctrlManagementToolBar.Controls.Add((Control)(object)val2);
		m_ctrlManagementToolBar.Controls.Add((Control)new ToolBarCenterSpace());
		ToolBarLabel val3 = new ToolBarLabel();
		val3.Text = SchemaUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_Count_FormatText, schemaManager.AllManagedProperties.Count);
		m_ctrlManagementToolBar.Controls.Add((Control)(object)val3);
		base.PreRenderManagementControl();
	}

	protected override void CreateActionMenusTemplates()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		ManagedPropertyActionHandler managedPropertyActionHandler = new ManagedPropertyActionHandler(pageLevelError, schemaManager);
		managedPropertyActionHandler.ID = "actionHandler";
		((Control)(object)this).Controls.Add(managedPropertyActionHandler);
		menu = new HtmlMenuLoc();
		((Control)(object)this).Controls.Add((Control)(object)menu);
		((Control)(object)menu).ID = "propertyMenu";
		HtmlMenuItemLoc val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "editMapPropertyMenuItem";
		((HtmlMenuItem)val).ImageURL = ResourceFilePath.SharedImageUrl("edititem.gif");
		((HtmlMenuItem)val).Parameters = "property";
		val.TextLocId = Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_Menu_EditMapProperty_Text;
		managedPropertyActionHandler.HookUpMenuItemToAction((HtmlMenuItem)(object)val, "editmap");
		((HtmlMenu)menu).MenuItems.Add((HtmlMenuItem)(object)val);
		val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "deleteMenuItem";
		((HtmlMenuItem)val).ImageURL = ResourceFilePath.SharedImageUrl("delete.gif");
		((HtmlMenuItem)val).Parameters = "property";
		val.TextLocId = Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_Menu_Delete_Text;
		managedPropertyActionHandler.HookUpMenuItemToAction((HtmlMenuItem)(object)val, "delete");
		((HtmlMenu)menu).MenuItems.Add((HtmlMenuItem)(object)val);
	}

	protected override string GenerateMenuButtonHtmlForItem(DataRow row, int iRow, string strHtmlInECB)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		string text = (string)row["PropertyName"];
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
		DataColumn column = new DataColumn("PropertyName");
		table.Columns.Add(column);
		column = new DataColumn("Type");
		table.Columns.Add(column);
		column = new DataColumn("UserDefined");
		table.Columns.Add(column);
		column = new DataColumn("AllowScoping");
		table.Columns.Add(column);
		column = new DataColumn("Optimized");
		table.Columns.Add(column);
		column = new DataColumn("Mappings");
		column.DataType = typeof(Literal);
		table.Columns.Add(column);
		column = new DataColumn("DAV:href");
		table.Columns.Add(column);
		int num = 0;
		foreach (ManagedProperty allManagedProperty in schemaManager.AllManagedProperties)
		{
			if (num < endRowIndex)
			{
				if (num >= startRowIndex)
				{
					AddRow(allManagedProperty, ref table);
				}
				num++;
				continue;
			}
			break;
		}
		return dataSet;
	}

	private void AddRow(ManagedProperty property, ref DataTable table)
	{
		DataRow dataRow = table.NewRow();
		dataRow["PropertyName"] = property.Name;
		dataRow["Type"] = SchemaUtilities.GetAsFriendlyName(property.ManagedType);
		dataRow["UserDefined"] = SchemaUtilities.GetAsFriendlyName(!property.DeleteDisallowed);
		dataRow["AllowScoping"] = SchemaUtilities.GetAsFriendlyName(property.EnabledForScoping);
		bool yesNo = (property.ManagedType == ManagedDataType.Text && !property.RetrievableForResultsOnly && property.MaxCharactersInPropertyStoreIndex > 0) || (!property.IsInFixedColumnOptimizedResults && property.QueryPropertyBlob && property.PutInPropertyBlob);
		dataRow["Optimized"] = SchemaUtilities.GetAsFriendlyName(yesNo);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		int num = 0;
		foreach (CrawledProperty mappedCrawledProperty in property.GetMappedCrawledProperties(4))
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(", ");
			}
			if (num >= 3)
			{
				stringBuilder.Append("...");
				break;
			}
			stringBuilder.Append("<a href=\"");
			string value = SearchApplicationAdminPageBase.FormatPageUrl("crawledproperty.aspx", (IBackupRestore)schemaManager.SearchApplication);
			stringBuilder.Append(value);
			stringBuilder.Append("&" + HttpEncodingUtility.HtmlAttributeEncode(SchemaUtilities.CreateCrawledPropertyParameters(mappedCrawledProperty)));
			stringBuilder.Append("\">");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(SchemaUtilities.GetAsFriendlyName(mappedCrawledProperty)));
			stringBuilder.Append("</a>");
			num++;
		}
		Literal literal = new Literal();
		literal.Text = stringBuilder.ToString();
		dataRow["Mappings"] = literal;
		dataRow["DAV:href"] = SearchApplicationAdminPageBase.FormatPageUrl("managedproperty.aspx?property=" + SPHttpUtility.UrlKeyValueEncode(property.Name), (IBackupRestore)schemaManager.SearchApplication);
		table.Rows.Add(dataRow);
	}
}
