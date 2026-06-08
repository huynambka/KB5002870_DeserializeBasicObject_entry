using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The ScopesList class is no longer supported and will be removed in a future release.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ScopesList : QueryResultBase
{
	private struct GroupBarInfo
	{
		public ScopeDisplayGroup displayGroup;

		public string groupName;

		public int groupCount;
	}

	private ScopesManager scopesManager;

	private SearchServiceApplication searchApplication;

	private HtmlMenuLoc menu;

	private HtmlMenuLoc menuNoDelete;

	private Dictionary<int, List<GroupBarInfo>> groupBars;

	private int rowsRendered;

	private bool bSiteAdmin;

	internal ScopesList(ScopesManager scopesManager, SearchServiceApplication searchApp)
	{
		searchApplication = searchApp;
		this.scopesManager = scopesManager;
		bSiteAdmin = (SPPersistedObject)null == (SPPersistedObject)(object)searchApp;
		if (!bSiteAdmin)
		{
			base.ColumnURIs = "Title; UpdateStatus; Count";
			base.ColumnDisplayNames = StringResourceManager.GetString(LocStringId.ViewScopes_TitleColumn_Title) + "; " + StringResourceManager.GetString(LocStringId.ViewScopes_UpdateStatusColumn_Title) + "; " + StringResourceManager.GetString(LocStringId.ViewScopes_ItemsColumn_Title);
		}
		else
		{
			base.ColumnURIs = "Title; UpdateStatus; SharedScope; Count";
			base.ColumnDisplayNames = StringResourceManager.GetString(LocStringId.ViewScopes_TitleColumn_Title) + "; " + StringResourceManager.GetString(LocStringId.ViewScopes_UpdateStatusColumn_Title) + "; " + StringResourceManager.GetString(LocStringId.ViewScopes_SharedColumn_Title) + "; " + StringResourceManager.GetString(LocStringId.ViewScopes_ItemsColumn_Title);
		}
		base.DataColumnURISchema = base.ColumnURIs + "; ScopeID; DAV:href";
		base.MaxMatchingItemsNumber = 20;
		base.SupportItemIcon = false;
		base.SupportActionsMenu = true;
		base.SupportPaging = true;
		SupportShowHideDetail = false;
		base.FixLayout = false;
		rowsRendered = 0;
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		base.OnInit(sender, e);
		base.ColumnNumberForEachItem = m_rgColumnURIs.Length;
	}

	internal override void PreRenderManagementControl()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		ToolBarButton val = new ToolBarButton();
		val.ImageUrl = ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, "newitem.gif");
		val.NavigateUrl = (bSiteAdmin ? "scope.aspx" : SearchApplicationAdminPageBase.FormatPageUrl("scope.aspx", (IBackupRestore)(object)searchApplication));
		val.TextLocId = LocStringId.ViewScopes_Toolbar_NewScope_Text;
		val.ToolTipLocId = LocStringId.ViewScopes_Toolbar_NewScope_ToolTip;
		val.AccessKeyLocId = LocStringId.ViewScopes_Toolbar_NewScope_AccessKey;
		((Control)(object)val).ID = "newScopeButton";
		m_ctrlManagementToolBar.Controls.Add((Control)(object)val);
		if (bSiteAdmin)
		{
			m_ctrlManagementToolBar.Controls.Add((Control)new ToolBarSeparator());
			ToolBarButton val2 = new ToolBarButton();
			val2.ImageUrl = ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, "newitem.gif");
			val2.NavigateUrl = "scopedisplaygroup.aspx";
			val2.TextLocId = LocStringId.ViewScopes_Toolbar_NewDisplayGroup_Text;
			((Control)(object)val2).ID = "newDisplayGroupButton";
			m_ctrlManagementToolBar.Controls.Add((Control)(object)val2);
		}
		m_ctrlManagementToolBar.Controls.Add((Control)new ToolBarSeparator());
		ToolBarButton val3 = new ToolBarButton();
		val3.ImageUrl = ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, "refresh.gif");
		val3.NavigateUrl = SPUtility.OriginalServerRelativeRequestUrl;
		LocStringId textLocId = (val3.ToolTipLocId = LocStringId.ViewScopes_Toolbar_Refresh_Text);
		val3.TextLocId = textLocId;
		val3.AccessKeyLocId = LocStringId.ViewScopes_Toolbar_Refresh_AccessKey;
		((Control)(object)val3).ID = "refreshButton";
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
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		ScopeActionHandler scopeActionHandler = new ScopeActionHandler(scopesManager, searchApplication);
		scopeActionHandler.ID = "scopeActionHandler";
		((Control)(object)this).Controls.Add(scopeActionHandler);
		menu = new HtmlMenuLoc();
		((Control)(object)this).Controls.Add((Control)(object)menu);
		((Control)(object)menu).ID = "scopeMenu";
		HtmlMenuItemLoc val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "editMenuItem";
		((HtmlMenuItem)val).ImageURL = ResourceFilePath.SharedImageUrl("edititem.gif");
		((HtmlMenuItem)val).Parameters = "scope";
		val.TextLocId = LocStringId.ViewScopes_TitleECB_Edit_Text;
		scopeActionHandler.HookUpMenuItemToAction((HtmlMenuItem)(object)val, "edit");
		((HtmlMenu)menu).MenuItems.Add((HtmlMenuItem)(object)val);
		val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "makeCopyMenuItem";
		((HtmlMenuItem)val).Parameters = "scope";
		if (!bSiteAdmin)
		{
			val.TextLocId = LocStringId.ViewScopes_TitleECB_MakeCopyAsShared_Text;
		}
		else
		{
			val.TextLocId = LocStringId.ViewScopes_TitleECB_MakeCopy_Text;
		}
		scopeActionHandler.HookUpMenuItemToAction((HtmlMenuItem)(object)val, "makecopy");
		((HtmlMenu)menu).MenuItems.Add((HtmlMenuItem)(object)val);
		val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "deleteMenuItem";
		((HtmlMenuItem)val).ImageURL = ResourceFilePath.SharedImageUrl("delete.gif");
		((HtmlMenuItem)val).Parameters = "scope";
		val.TextLocId = LocStringId.ViewScopes_TitleECB_Delete_Text;
		scopeActionHandler.HookUpMenuItemToAction((HtmlMenuItem)(object)val, "delete");
		((HtmlMenu)menu).MenuItems.Add((HtmlMenuItem)(object)val);
		menuNoDelete = new HtmlMenuLoc();
		((Control)(object)this).Controls.Add((Control)(object)menuNoDelete);
		((Control)(object)menuNoDelete).ID = "scopeMenuNoDelete";
		val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "editMenuItem";
		((HtmlMenuItem)val).ImageURL = ResourceFilePath.SharedImageUrl("edititem.gif");
		((HtmlMenuItem)val).Parameters = "scope";
		val.TextLocId = LocStringId.ViewScopes_TitleECB_Edit_Text;
		scopeActionHandler.HookUpMenuItemToAction((HtmlMenuItem)(object)val, "edit");
		((HtmlMenu)menuNoDelete).MenuItems.Add((HtmlMenuItem)(object)val);
		val = new HtmlMenuItemLoc();
		((Control)(object)val).ID = "makeCopyMenuItem";
		((HtmlMenuItem)val).Parameters = "scope";
		if (!bSiteAdmin)
		{
			val.TextLocId = LocStringId.ViewScopes_TitleECB_MakeCopyAsShared_Text;
		}
		else
		{
			val.TextLocId = LocStringId.ViewScopes_TitleECB_MakeCopy_Text;
		}
		scopeActionHandler.HookUpMenuItemToAction((HtmlMenuItem)(object)val, "makecopy");
		((HtmlMenu)menuNoDelete).MenuItems.Add((HtmlMenuItem)(object)val);
	}

	protected override string GenerateMenuButtonHtmlForItem(DataRow row, int iRow, string strHtmlInECB)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		int num = int.Parse((string)row["ScopeID"], NumberFormatInfo.CurrentInfo);
		Scope scope = scopesManager.AllScopes[num];
		HtmlMenuButtonLoc val = new HtmlMenuButtonLoc();
		((Control)(object)val).ID = "menu" + iRow;
		((HtmlMenuButton)val).MenuID = ((scope.IsShared && bSiteAdmin) ? ((Control)(object)menuNoDelete).ClientID : ((Control)(object)menu).ClientID);
		((HtmlMenuButton)val).DisplayHtml = strHtmlInECB;
		((HtmlMenuButton)val).ClickThruURL = (bSiteAdmin ? ("viewscopesettings.aspx?scope=" + num) : (SearchApplicationAdminPageBase.FormatPageUrl("viewscopesettings.aspx", (IBackupRestore)(object)searchApplication) + "&scope=" + num));
		((HtmlMenuButton)val).Text = scope.Name;
		((HtmlMenuButton)val).Parameters.Add("scope", num.ToString(NumberFormatInfo.CurrentInfo));
		return ((HtmlMenuButton)val).RenderAsHtml();
	}

	protected override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataTable table = new DataTable();
		table.Locale = CultureInfo.InvariantCulture;
		dataSet.Tables.Add(table);
		DataColumn column = new DataColumn("Title");
		table.Columns.Add(column);
		column = new DataColumn("UpdateStatus");
		column.DataType = typeof(Literal);
		table.Columns.Add(column);
		if (bSiteAdmin)
		{
			column = new DataColumn("SharedScope");
			column.DataType = typeof(Literal);
			table.Columns.Add(column);
		}
		column = new DataColumn("Count");
		table.Columns.Add(column);
		column = new DataColumn("ScopeID");
		table.Columns.Add(column);
		column = new DataColumn("DAV:href");
		table.Columns.Add(column);
		groupBars = new Dictionary<int, List<GroupBarInfo>>();
		int num = 0;
		if (!bSiteAdmin)
		{
			GroupBarInfo item = new GroupBarInfo
			{
				groupName = StringResourceManager.GetString(LocStringId.ViewScopes_SharedColumn_Title)
			};
			int num2 = 0;
			foreach (Scope sharedScope in scopesManager.GetSharedScopes())
			{
				if (sharedScope.DisplayInAdminUI)
				{
					AddRow(sharedScope, ref table);
					num2++;
				}
			}
			item.groupCount = num2;
			if (!groupBars.ContainsKey(num))
			{
				groupBars.Add(num, new List<GroupBarInfo>());
			}
			groupBars[num].Add(item);
			num += num2;
			foreach (Consumer consumer in scopesManager.Consumers)
			{
				if ("shared" == consumer.Name)
				{
					continue;
				}
				try
				{
					item = new GroupBarInfo
					{
						groupName = consumer.Url.ToString()
					};
					num2 = 0;
					foreach (Scope item2 in scopesManager.GetScopesForSite(consumer.Url))
					{
						if (item2.DisplayInAdminUI)
						{
							AddRow(item2, ref table);
							num2++;
						}
					}
					item.groupCount = num2;
					if (!groupBars.ContainsKey(num))
					{
						groupBars.Add(num, new List<GroupBarInfo>());
					}
					groupBars[num].Add(item);
					num += num2;
				}
				catch (DeletedConcurrencyException)
				{
				}
			}
		}
		else
		{
			Uri siteUrl = new Uri(SPContext.Current.Site.Url);
			GroupBarInfo item;
			int num2;
			foreach (ScopeDisplayGroup item3 in scopesManager.GetDisplayGroupsForSite(siteUrl))
			{
				if (!item3.DisplayInAdminUI)
				{
					continue;
				}
				item = new GroupBarInfo
				{
					displayGroup = item3,
					groupName = item3.Name
				};
				num2 = 0;
				foreach (Scope item4 in item3)
				{
					if (item4.DisplayInAdminUI)
					{
						AddRow(item4, ref table);
						num2++;
					}
				}
				item.groupCount = num2;
				if (!groupBars.ContainsKey(num))
				{
					groupBars.Add(num, new List<GroupBarInfo>());
				}
				groupBars[num].Add(item);
				num += num2;
			}
			item = new GroupBarInfo
			{
				displayGroup = null,
				groupName = StringResourceManager.GetString(LocStringId.ViewScopes_ScopesByDG_UnusedScopes)
			};
			num2 = 0;
			foreach (Scope item5 in scopesManager.GetUnusedScopesForSite(siteUrl))
			{
				if (item5.DisplayInAdminUI)
				{
					AddRow(item5, ref table);
					num2++;
				}
			}
			item.groupCount = num2;
			if (!groupBars.ContainsKey(num))
			{
				groupBars.Add(num, new List<GroupBarInfo>());
			}
			groupBars[num].Add(item);
		}
		return dataSet;
	}

	private void AddRow(Scope scope, ref DataTable table)
	{
		bool fUpgradedSite = false;
		SPSite owningSite = scope.OwningSite;
		bool flag;
		try
		{
			if (owningSite == null)
			{
				fUpgradedSite = true;
				flag = true;
			}
			else
			{
				SiteSettings siteSettings = new SiteSettings(SPContext.Current.Site);
				if (siteSettings.GetUpgradeStatus() == SiteSettingsUpgradeStatus.UpgradeComplete)
				{
					fUpgradedSite = true;
				}
				flag = false;
			}
		}
		finally
		{
			((IDisposable)owningSite)?.Dispose();
		}
		bool bPlainText = (flag && bSiteAdmin) || (!flag && !bSiteAdmin);
		DataRow dataRow = table.NewRow();
		dataRow["Title"] = scope.Name;
		Literal literal = new Literal();
		literal.Text = ScopesUtilities.FriendlyScopeCompilationState(scope, scopesManager, bPlainText, fUpgradedSite, searchApplication);
		dataRow["UpdateStatus"] = literal;
		if (bSiteAdmin)
		{
			Literal literal2 = new Literal();
			literal2.Text = (flag ? "<img src=\"/_layouts/images/chkmrk.gif\"/>" : string.Empty);
			dataRow["SharedScope"] = literal2;
		}
		ScopeCompilationState compilationState = scope.CompilationState;
		string value;
		if (compilationState == ScopeCompilationState.Empty || ScopeCompilationState.Invalid == compilationState)
		{
			value = StringResourceManager.GetString(LocStringId.ViewScopes_ItemsColumn_Empty_Text);
		}
		else
		{
			try
			{
				value = scope.Count.ToString(NumberFormatInfo.CurrentInfo);
			}
			catch (Exception)
			{
				value = StringResourceManager.GetString(LocStringId.ViewScopes_ItemsColumn_NotAvailable_Text);
			}
		}
		dataRow["Count"] = value;
		dataRow["ScopeID"] = scope.ID.ToString(NumberFormatInfo.CurrentInfo);
		dataRow["DAV:href"] = (bSiteAdmin ? ("viewscopesettings.aspx?scope=" + scope.ID) : (SearchApplicationAdminPageBase.FormatPageUrl("viewscopesettings.aspx", (IBackupRestore)(object)searchApplication) + "&scope=" + scope.ID));
		table.Rows.Add(dataRow);
	}

	protected override void GenerateHtmlOneRowForOneItem(DataRow dataRow, StringBuilder sbRenderRowHtml, int rowID, string strStyleClass, int iIndexOfItemInDataSet, int iIndexOfItemInGroup)
	{
		if (rowID == 0 && rowsRendered == 0)
		{
			if (groupBars.ContainsKey(iIndexOfItemInDataSet))
			{
				foreach (GroupBarInfo item in groupBars[iIndexOfItemInDataSet])
				{
					if (!bSiteAdmin)
					{
						GenerateHtmlForConsumerBar(sbRenderRowHtml, item);
					}
					else
					{
						GenerateHtmlForDisplayGroupBar(sbRenderRowHtml, item);
					}
				}
			}
			else if (iIndexOfItemInGroup == 0)
			{
				int num = 0;
				foreach (int key in groupBars.Keys)
				{
					if (key > num && key < iIndexOfItemInDataSet)
					{
						num = key;
					}
				}
				GroupBarInfo info = groupBars[num][groupBars[num].Count - 1];
				if (!bSiteAdmin)
				{
					GenerateHtmlForConsumerBar(sbRenderRowHtml, info);
				}
				else
				{
					GenerateHtmlForDisplayGroupBar(sbRenderRowHtml, info);
				}
			}
		}
		base.GenerateHtmlOneRowForOneItem(dataRow, sbRenderRowHtml, rowID, strStyleClass, iIndexOfItemInDataSet, iIndexOfItemInGroup);
		if (rowID == 0 && groupBars.ContainsKey(iIndexOfItemInDataSet + 1))
		{
			foreach (GroupBarInfo item2 in groupBars[iIndexOfItemInDataSet + 1])
			{
				if (!bSiteAdmin)
				{
					GenerateHtmlForConsumerBar(sbRenderRowHtml, item2);
				}
				else
				{
					GenerateHtmlForDisplayGroupBar(sbRenderRowHtml, item2);
				}
			}
		}
		rowsRendered++;
	}

	private void GenerateHtmlForConsumerBar(StringBuilder sb, GroupBarInfo info)
	{
		EndRow(sb);
		BeginRow(sb);
		sb.Append("<td class=\"srch-groupbar ms-vb2 ms-srchAlignTop\" colspan=5>");
		sb.Append(SPHttpUtility.HtmlEncode(info.groupName));
		sb.Append("&nbsp;(");
		sb.Append(info.groupCount);
		sb.Append(")</td>");
		EndRow(sb);
		BeginRow(sb);
	}

	private void GenerateHtmlForDisplayGroupBar(StringBuilder sb, GroupBarInfo info)
	{
		EndRow(sb);
		BeginRow(sb);
		sb.Append("<td class=\"srch-groupbar ms-vb2 ms-srchAlignTop\" colspan=5>");
		if (info.displayGroup != null)
		{
			sb.Append(StringResourceManager.GetString(LocStringId.ViewScopes_ScopesByDG_DisplayGroup_Label));
			sb.Append("&nbsp;<a id=\"displayGroupHyperlink");
			sb.Append(ScopesUtilities.GetDisplayGroupHtmlIDSuffix(rowsRendered, info.displayGroup));
			sb.Append("\" href=\"");
			string text = "scopedisplaygroup.aspx?group=" + info.displayGroup.ID;
			if (!bSiteAdmin)
			{
				sb.Append(SearchApplicationAdminPageBase.FormatPageUrl(text, (IBackupRestore)(object)searchApplication));
			}
			else
			{
				sb.Append(text);
			}
			sb.Append("\">");
			sb.Append(SPHttpUtility.HtmlEncode(info.groupName));
			sb.Append("</a>");
		}
		else
		{
			sb.Append(SPHttpUtility.HtmlEncode(info.groupName));
		}
		sb.Append("&nbsp;(");
		sb.Append(info.groupCount);
		sb.Append(")</td>");
		EndRow(sb);
		BeginRow(sb);
	}

	private static void BeginRow(StringBuilder sb)
	{
		sb.Append("<tr valign=bottom>");
	}

	private void EndRow(StringBuilder sb)
	{
		sb.Append("</tr>\n");
		if (!GetSpacing(SpacingStyle.VBelowOneItem).Equals("0px", StringComparison.OrdinalIgnoreCase))
		{
			sb.Append("<tr height=\"");
			sb.Append(GetSpacing(SpacingStyle.VBelowOneItem));
			sb.Append("\"><td></td></tr>");
		}
	}
}
