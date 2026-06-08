using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:quicklinks")]
public class QuickLinksMacroView : PrivacyItemView
{
	private const string strCheckboxName = "qcbCheckedUsers";

	private const string strToggleboxName = "qcbToggleUsers";

	protected int m_sortCol;

	private SortDirection m_sortDirection;

	private string m_strMenuID = "mnuQuickLinks";

	private string m_strDeleteID = "itmDelete";

	private string m_strEditID = "itmEdit";

	private string m_strHiddenActionToPerformName;

	private string m_strHiddenParamOneName;

	private string m_strHiddenActionToPerformRef;

	private string m_strHiddenParamOneRef;

	private string m_strHiddenSortCol = "SortColumn";

	private string m_strHiddenSortDir = "SortDirection";

	private string m_strDeleteOperation = "DeleteQuickLink";

	private string m_strDeleteMultOperation = "DeleteMultQuickLink";

	private string m_strEditMultOperation = "EditMultQuickLink";

	private string m_strCopyToTagMultOperation = "CopyToTagMultQuickLink";

	private HtmlMenu m_MenuQuickLinks;

	private bool m_bShowNewButton = true;

	private bool m_bShowEditButton = true;

	private bool m_bShowSuggestButton;

	private bool m_bShowDeleteButton = true;

	private bool m_bShowCopyToTagButton = true;

	private bool m_bShowItemIcon = true;

	private bool m_bShowItemMenu = true;

	public bool ShowNewButton
	{
		get
		{
			return m_bShowNewButton;
		}
		set
		{
			m_bShowNewButton = value;
		}
	}

	public bool ShowEditButton
	{
		get
		{
			return m_bShowEditButton;
		}
		set
		{
			m_bShowEditButton = value;
		}
	}

	public bool ShowSuggestButton
	{
		get
		{
			return m_bShowSuggestButton;
		}
		set
		{
			m_bShowSuggestButton = value;
		}
	}

	public bool ShowDeleteButton
	{
		get
		{
			return m_bShowDeleteButton;
		}
		set
		{
			m_bShowDeleteButton = value;
		}
	}

	public bool ShowCopyToTagButton
	{
		get
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeprecateTagsAndNotesUI))
			{
				return false;
			}
			return m_bShowCopyToTagButton;
		}
		set
		{
			m_bShowCopyToTagButton = value;
		}
	}

	public bool ShowItemIcon
	{
		get
		{
			return m_bShowItemIcon;
		}
		set
		{
			m_bShowItemIcon = value;
		}
	}

	public bool ShowItemMenu
	{
		get
		{
			return m_bShowItemMenu;
		}
		set
		{
			m_bShowItemMenu = value;
		}
	}

	public QuickLinksMacroView()
		: this(new QuickLinkProvider())
	{
	}

	public QuickLinksMacroView(LinkProvider linkProvider)
		: base(linkProvider)
	{
		((DataResultBase)this).ResultListID = "SPS_QLMAC";
		((DataResultBase)this).ColumnWidths = "50%;";
		((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "30%;";
		((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "20%;";
		((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)4316) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)4333) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)4342) + "; ";
		((DataResultBase)this).ColumnURIs = "Title; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "Group; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "Privacy; ";
		((DataResultBase)this).ColumnNumberForEachItem = 3;
		((DataResultBase)this).GroupByList = StringResourceManager.GetString((LocStringId)4333) + ", ";
		((DataResultBase)this).GroupByList = ((DataResultBase)this).GroupByList + "Group; ";
		((DataResultBase)this).SupportRowSeparator = true;
		((DataResultBase)this).UseAlternatingColors = true;
		((DataResultBase)this).MaxMatchingItemsNumber = -1;
		((DataResultBase)this).FixLayout = false;
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		HandleSorts();
		((DataResultBase)this).IncludeManagementControls = true;
		((DataResultBase)this).SupportActionsMenu = true;
		((DataResultBase)this).SupportPaging = false;
		((DataResultBase)this).SupportGroupBy = true;
		((DataResultBase)this).MaxGroupPreviewNum = -1;
		((DataResultBase)this).MaxMatchingItemsNumber = 0;
		((DataResultBase)this).SpacingStyleSheetID = 42;
		((DataResultBase)this).IconColumnWidth = "47px";
		m_strHiddenActionToPerformName = "operation";
		m_strHiddenParamOneName = "linkID";
		m_strHiddenActionToPerformRef = "document.forms[0].elements['" + m_strHiddenActionToPerformName + "']";
		m_strHiddenParamOneRef = "document.forms[0].elements['" + m_strHiddenParamOneName + "']";
		RegisterScript();
		((DataResultBase)this).TextForNoResults = "  ";
		((QueryResultBase)this).OnInit(sender, e);
	}

	private void HandleSorts()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		HttpRequest request = HttpContext.Current.Request;
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(request, m_strHiddenSortCol, (SPRequestParameterSource)1)))
		{
			m_sortCol = SPRequestParameterUtility.GetValue<int?>(request, m_strHiddenSortCol, (IFormatProvider)NumberFormatInfo.CurrentInfo, (SPRequestParameterSource)1, 0).Value;
		}
		int? value = SPRequestParameterUtility.GetValue<int?>(request, m_strHiddenSortDir, (IFormatProvider)NumberFormatInfo.CurrentInfo, (SPRequestParameterSource)1, 0);
		if (value.HasValue)
		{
			if (value.Value == 0)
			{
				m_sortDirection = (SortDirection)0;
			}
			else
			{
				m_sortDirection = (SortDirection)1;
			}
		}
	}

	protected override DataSet GetDataSet()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		((WebPartLoc)(object)this).StopProcessingRequestIfNotNeeded();
		DataSet dataSet = m_LinkProvider.GetDataSet(((Control)(object)this).Page);
		if (dataSet != null)
		{
			dataSet.Tables[0].Columns["PageURL"].ColumnName = "DAV:href";
			string text = ((DataResultBase)this).m_rgColumnURIs[m_sortCol];
			text = (((int)m_sortDirection != 0) ? (text + " DESC") : (text + " ASC"));
			DataView defaultView = dataSet.Tables[0].DefaultView;
			defaultView.Sort = text;
			dataSet.Tables.Clear();
			dataSet.Tables.Add(defaultView.ToTable());
		}
		return dataSet;
	}

	protected override void OnLoad(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			m_LinkProvider.OnInit(GetUserProfile());
			PerformAction();
		}
		base.OnLoad(sender, e);
	}

	private void DeleteOneLink(string strLinkId)
	{
		try
		{
			m_LinkProvider.Delete(int.Parse(strLinkId, NumberFormatInfo.CurrentInfo));
		}
		catch (PrivacyItemNotFoundException)
		{
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(929593963u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "QuickLinks multiple delete exception: User = {0}, LinkId = {1}, Exception = {2}.", (string)((IPersonalPage)((Control)(object)this).Page).MyProfile["AccountName"].Value, strLinkId, ex2);
		}
	}

	private void CopyOneLinkToTag(string strLinkId)
	{
		try
		{
			if (m_LinkProvider is QuickLinkProvider quickLinkProvider)
			{
				quickLinkProvider.CopyToTag(int.Parse(strLinkId, NumberFormatInfo.CurrentInfo));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1681157745u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "QuickLinks multiple tag creation exception: User = {0}, LinkId = {1}, Exception = {2}.", (string)((IPersonalPage)((Control)(object)this).Page).MyProfile["AccountName"].Value, strLinkId, ex);
		}
	}

	private void PerformAction()
	{
		if (!ShowDeleteButton && !ShowEditButton && !ShowCopyToTagButton)
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, m_strHiddenActionToPerformName, (SPRequestParameterSource)1);
		string value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, m_strHiddenParamOneName, (SPRequestParameterSource)1);
		string value3 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "qcbCheckedUsers", (SPRequestParameterSource)1);
		checked
		{
			if (value == m_strDeleteOperation)
			{
				DeleteOneLink(value2);
				m_LinkProvider.Refresh();
			}
			else if (value == m_strDeleteMultOperation)
			{
				if (value3 == null || value3.Length <= 0)
				{
					return;
				}
				bool flag = true;
				int num = 0;
				while (flag)
				{
					int num2 = value3.IndexOf(",", num);
					if (num2 == -1)
					{
						num2 = value3.Length;
						flag = false;
					}
					string strLinkId = value3.Substring(num, num2 - num);
					num = num2 + 1;
					DeleteOneLink(strLinkId);
				}
				if (num > 0)
				{
					m_LinkProvider.Refresh();
				}
			}
			else if (value == m_strEditMultOperation)
			{
				string mySitePortalLayoutsUrl = UserProfileGlobal.GetMySitePortalLayoutsUrl(GetUserProfile(), "QuickLinks.aspx");
				mySitePortalLayoutsUrl = mySitePortalLayoutsUrl + "?Mode=" + m_LinkProvider.LinkMode;
				mySitePortalLayoutsUrl = mySitePortalLayoutsUrl + "&LinkID=" + value3;
				SPUtility.Redirect(mySitePortalLayoutsUrl, (SPRedirectFlags)64, HttpContext.Current);
			}
			else
			{
				if (!(value == m_strCopyToTagMultOperation))
				{
					return;
				}
				if (value3 != null && value3.Length > 0)
				{
					bool flag2 = true;
					int num3 = 0;
					while (flag2)
					{
						int num4 = value3.IndexOf(",", num3);
						if (num4 == -1)
						{
							num4 = value3.Length;
							flag2 = false;
						}
						string strLinkId2 = value3.Substring(num3, num4 - num3);
						num3 = num4 + 1;
						CopyOneLinkToTag(strLinkId2);
					}
				}
				string text = HttpEncodingUtility.UrlPathEncode(SocialDataGlobal.GetThoughtsUrl(HttpContext.Current).AbsolutePath);
				string text2 = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7669));
				string text3 = string.Format(CultureInfo.InvariantCulture, "<a href='{0}'>{1}</a>", new object[2] { text, text2 });
				string format = SPHttpUtility.HtmlEncode(((DataResultBase)this).GetLocResourceString((LocStringId)4284));
				string text4 = string.Format(CultureInfo.InvariantCulture, "<span>{0}</span>", new object[1] { string.Format(CultureInfo.InvariantCulture, format, new object[1] { text3 }) });
				((Control)(object)this).Controls.Add(new LiteralControl(text4));
			}
		}
	}

	protected override void RenderOneColumnTitle(int iColumn, StringBuilder sbReturn)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Invalid comparison between Unknown and I4
		if (((DataResultBase)this).m_rgColumnDisplayNames == null || iColumn >= ((DataResultBase)this).m_rgColumnDisplayNames.Length)
		{
			return;
		}
		_ = ((DataResultBase)this).m_rgColumnURIs[iColumn];
		sbReturn.Append("<a title=\"");
		sbReturn.Append(HttpEncodingUtility.HtmlAttributeEncode(((DataResultBase)this).GetLocResourceString((LocStringId)76)));
		sbReturn.Append("\" href=\"javascript:SetSortMacroView('");
		sbReturn.Append(Convert.ToString(iColumn, NumberFormatInfo.CurrentInfo));
		if (m_sortCol == iColumn && (int)m_sortDirection == 0)
		{
			sbReturn.Append("','" + 1 + "',null)");
		}
		else
		{
			sbReturn.Append("','" + 0 + "',null)");
		}
		sbReturn.Append("\">");
		if (((DataResultBase)this).m_rgColumnDisplayNames.Length > iColumn)
		{
			sbReturn.Append(SPHttpUtility.HtmlEncode(((DataResultBase)this).m_rgColumnDisplayNames[iColumn]));
		}
		if (iColumn == m_sortCol)
		{
			sbReturn.Append(" <img border=\"0\" ");
			if ((int)m_sortDirection == 1)
			{
				sbReturn.Append(" alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)5870)) + "\" src=\"");
				sbReturn.Append(SearchCommon.EncodeTrustedAttributeValueUrl(((DataResultBase)this).SafeGetResourceFileUrl(ResourceFileContext.SharedImage, "sortdown.gif")));
			}
			else
			{
				sbReturn.Append(" alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)5869)) + "\" src=\"");
				sbReturn.Append(SearchCommon.EncodeTrustedAttributeValueUrl(((DataResultBase)this).SafeGetResourceFileUrl(ResourceFileContext.SharedImage, "sortup.gif")));
			}
			sbReturn.Append("\" />");
		}
		sbReturn.Append("</a>");
	}

	internal override string GenerateHtmlResultHeaderForItemIcon()
	{
		string text = SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "unchecka.gif"));
		if ((m_bShowDeleteButton || m_bShowEditButton) && m_nTotalMatches > 0)
		{
			return "<a href=\"javascript:Toggle();\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1862)) + "\"><img name=\"qcbToggleUsers\" border=0 id=\"qcbToggleUsers\"  alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1862)) + "\"  src=\"" + text + "\"/></a>";
		}
		return string.Empty;
	}

	protected override void GenerateHtmlForRowColumn(DataRow oneDataRow, StringBuilder strbColumnHtml, int iColumn)
	{
		if (iColumn == 0)
		{
			string text = oneDataRow["DAV:href"].ToString();
			strbColumnHtml.Append("<a accesskey=\"" + SearchCommon.GetLocResourceString((LocStringId)195) + "\" id=\"_t\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(text) + "\">");
			strbColumnHtml.Append(SPHttpUtility.HtmlEncode(oneDataRow[((DataResultBase)this).m_rgColumnURIs[iColumn]].ToString()));
			strbColumnHtml.Append("</a>");
		}
		else
		{
			((QueryResultBase)this).GenerateHtmlForRowColumn(oneDataRow, strbColumnHtml, iColumn);
		}
	}

	protected override string GenerateMenuButtonHtmlForItem(DataRow oneDataRow, int iRow, string strHtmlInECB)
	{
		if (!ShowItemMenu)
		{
			return string.Empty;
		}
		HtmlMenuButton htmlMenuButton = new HtmlMenuButton();
		if (m_MenuQuickLinks == null)
		{
			((DataResultBase)this).CreateActionMenusTemplates();
		}
		htmlMenuButton.MenuID = m_MenuQuickLinks.ClientID;
		htmlMenuButton.ID = ((DataResultBase)this).PrefixPartSpecificID(iRow.ToString(NumberFormatInfo.CurrentInfo));
		htmlMenuButton.ItemID = oneDataRow["LinkID"].ToString();
		htmlMenuButton.UseWSSMenu = true;
		htmlMenuButton.DisplayHtml = strHtmlInECB;
		htmlMenuButton.Parameters.Add("LinkID", oneDataRow["LinkID"].ToString());
		htmlMenuButton.Parameters.Add("Mode", m_LinkProvider.LinkMode);
		return htmlMenuButton.RenderAsHtml();
	}

	protected override string GenerateHtmlForItemIcon(DataRow oneDataRow, int iIndexOfItemInDataSet, int iIndexOfItemInGroup, string strElemIDPrefix)
	{
		if (!m_bShowDeleteButton && !m_bShowEditButton)
		{
			if (!ShowItemIcon)
			{
				return string.Empty;
			}
			return ((QueryResultBase)this).GenerateHtmlForItemIcon(oneDataRow, iIndexOfItemInDataSet, iIndexOfItemInGroup, strElemIDPrefix);
		}
		string text = oneDataRow["Title"].ToString();
		if (string.IsNullOrEmpty(text))
		{
			text = StringResourceManager.GetString((LocStringId)7038);
		}
		string text2 = "<td nowrap align='left' style='padding-left:2px;'><input align=middle type=checkbox name=\"qcbCheckedUsers\" value=\"" + HttpEncodingUtility.HtmlAttributeEncode(oneDataRow["LinkID"].ToString()) + "\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(text) + "\" onclick=\"ClearToggle();\" id=\"qcbCheckedUsers\"/></td>";
		string text3 = (m_bShowItemIcon ? ("<td width=\"100%\" align=right valign=middle>" + ((QueryResultBase)this).GenerateHtmlForItemIcon(oneDataRow, iIndexOfItemInDataSet, iIndexOfItemInGroup, strElemIDPrefix) + "</td>") : string.Empty);
		return "<table cellspacing=0 cellpadding=0 width=\"100%\"><tr>" + text2 + text3 + "</tr></table>";
	}

	protected override void CreateActionMenusTemplates()
	{
		if (!(SPServiceContext.Current == (SPServiceContext)null))
		{
			((DataResultBase)this).RowHeight = 29;
			m_MenuQuickLinks = new HtmlMenu();
			((Control)(object)this).Controls.Add(m_MenuQuickLinks);
			m_MenuQuickLinks.ID = m_strMenuID + ((Control)(object)this).UniqueID;
			HtmlMenuItem htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "edititem.gif");
			htmlMenuItem.ID = m_strEditID;
			htmlMenuItem.Parameters = "Mode,LinkID";
			htmlMenuItem.TargetURL = "QuickLinks.aspx";
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)4354);
			m_MenuQuickLinks.MenuItems.Add(htmlMenuItem);
			if (ShowDeleteButton)
			{
				HtmlMenuItem htmlMenuItem2 = new HtmlMenuItem();
				htmlMenuItem2.ID = m_strDeleteID;
				htmlMenuItem2.TargetURL = "#";
				htmlMenuItem2.ImageURL = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "delitem.gif");
				htmlMenuItem2.ScriptFunc = "DeleteQuickLink";
				htmlMenuItem2.Parameters = "LinkID";
				htmlMenuItem2.Text = StringResourceManager.GetString((LocStringId)4355);
				m_MenuQuickLinks.MenuItems.Add(htmlMenuItem2);
			}
		}
	}

	public override void CreateCustomMenu()
	{
		((QueryResultBase)this).CreateCustomMenu();
		string text = "\r\nfunction Custom_AddListMenuItems(menu, ctx)\r\n{\r\n  CAMOpt(menu, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)4354)) + "', 'EditQLItem();', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "edititem.gif")) + "');";
		if (ShowDeleteButton)
		{
			string text2 = text;
			text = text2 + "\r\n  CAMOpt(menu, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)4355)) + "','DeleteQuickLink();', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "delitem.gif")) + "');";
		}
		string text3 = text;
		text = text3 + "\r\n  return true;\r\n}\r\n\r\nfunction EditQLItem()\r\n{\r\n    document.location.href = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "QuickLinks.aspx"))) + "?Mode=" + m_LinkProvider.LinkMode + "&LinkID=\" + currentItemID + \"\";\r\n}\r\n";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__CustomMenu__", text);
	}

	internal override void PreRenderManagementControl()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			return;
		}
		if (((DataResultBase)this).IncludeManagementControls)
		{
			if (ShowNewButton)
			{
				ToolBarButton toolBarButton = new ToolBarButton();
				if (string.IsNullOrEmpty(m_LinkProvider.CreateNewIconFile))
				{
					m_LinkProvider.CreateNewIconFile = "newitem.gif";
				}
				toolBarButton.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, m_LinkProvider.CreateNewIconFile);
				toolBarButton.AllowScriptInUrl = true;
				toolBarButton.NavigateUrl = "javascript:CreateNewQuickLink()";
				toolBarButton.Text = StringResourceManager.GetString(m_LinkProvider.CreateNewLocId);
				if (m_LinkProvider.CreateNewTooltipLocId.HasValue)
				{
					toolBarButton.ToolTip = StringResourceManager.GetString(m_LinkProvider.CreateNewTooltipLocId.Value);
				}
				toolBarButton.AccessKey = StringResourceManager.GetString((LocStringId)4364);
				ToolBarSeparator child = new ToolBarSeparator();
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton);
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(child);
			}
			if (ShowSuggestButton && CanShowColleagueSuggestion())
			{
				ToolBarButton toolBarButton2 = new ToolBarButton();
				toolBarButton2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "suggest_colleagues.png");
				toolBarButton2.AllowScriptInUrl = true;
				toolBarButton2.NavigateUrl = "javascript:ShowColleagueSuggestionPopup(true);";
				toolBarButton2.Text = StringResourceManager.GetString((LocStringId)4363);
				toolBarButton2.AccessKey = StringResourceManager.GetString((LocStringId)4365);
				ToolBarSeparator child2 = new ToolBarSeparator();
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton2);
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(child2);
			}
			if (ShowEditButton)
			{
				ToolBarButton toolBarButton3 = new ToolBarButton();
				if (string.IsNullOrEmpty(m_LinkProvider.EditIconFile))
				{
					m_LinkProvider.EditIconFile = "edititem.gif";
				}
				toolBarButton3.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, m_LinkProvider.EditIconFile);
				toolBarButton3.AllowScriptInUrl = true;
				toolBarButton3.NavigateUrl = "javascript:EditQuickLinksMult();";
				toolBarButton3.Text = StringResourceManager.GetString(m_LinkProvider.EditLocId);
				toolBarButton3.ToolTip = StringResourceManager.GetString(m_LinkProvider.EditTooltipLocId);
				toolBarButton3.ID = "EditMult";
				toolBarButton3.AccessKey = StringResourceManager.GetString((LocStringId)6982);
				ToolBarSeparator child3 = new ToolBarSeparator();
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton3);
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(child3);
			}
			if (ShowDeleteButton)
			{
				ToolBarButton toolBarButton4 = new ToolBarButton();
				if (string.IsNullOrEmpty(m_LinkProvider.RemoveIconFile))
				{
					m_LinkProvider.RemoveIconFile = "delitem.gif";
				}
				toolBarButton4.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, m_LinkProvider.RemoveIconFile);
				toolBarButton4.Text = StringResourceManager.GetString(m_LinkProvider.DeleteLocId);
				toolBarButton4.AccessKey = StringResourceManager.GetString((LocStringId)1860);
				toolBarButton4.AllowScriptInUrl = true;
				toolBarButton4.ID = "DeleteMult";
				toolBarButton4.NavigateUrl = "javascript:DeleteQuickLinksMult();";
				ToolBarSeparator child4 = new ToolBarSeparator();
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton4);
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(child4);
			}
			if (ShowCopyToTagButton)
			{
				ToolBarButton toolBarButton5 = new ToolBarButton();
				toolBarButton5.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "SocialTag.png");
				toolBarButton5.Text = StringResourceManager.GetString((LocStringId)1849);
				toolBarButton5.AccessKey = StringResourceManager.GetString((LocStringId)1850);
				toolBarButton5.AllowScriptInUrl = true;
				toolBarButton5.ID = "CopyToTagMult";
				toolBarButton5.NavigateUrl = "javascript:CopyQuickLinksToTagMult();";
				ToolBarSeparator child5 = new ToolBarSeparator();
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton5);
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(child5);
			}
			Control control = ((DataResultBase)this).CreateToolBarDropDownListForGroupByControl();
			((DataResultBase)this).AddControlToManagementControl(control);
			ToolBarCenterSpace toolBarCenterSpace = new ToolBarCenterSpace();
			((DataResultBase)this).AddControlToManagementControl((Control)toolBarCenterSpace);
			Control[] array = ((DataResultBase)this).CreateToolBarButtonForPagingControls();
			((DataResultBase)this).AddControlsToManagementControl(array);
			if (((DataResultBase)this).m_ctrlManagementToolBar.Controls != null && ((DataResultBase)this).m_ctrlManagementToolBar.Controls.Count <= 1)
			{
				((DataResultBase)this).m_ctrlManagementToolBar.Visible = false;
			}
		}
		else
		{
			((DataResultBase)this).PreRenderManagementControl();
		}
	}

	private static bool CanShowColleagueSuggestion()
	{
		int num = 15;
		UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		UserProfileValueCollection userProfileValueCollection = userProfile["SPS-LastColleagueAdded"];
		DateTime dateTime = ((userProfileValueCollection.Count > 0) ? ((DateTime)userProfileValueCollection[0]) : DateTime.MinValue);
		DateTime dateTime2 = DateTime.UtcNow.AddDays(checked(-num));
		return dateTime <= dateTime2;
	}

	private void RegisterScript()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Expected I4, but got Unknown
		string text = SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "checkall.gif"));
		string text2 = SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "unchecka.gif"));
		string text3 = StringResourceManager.GetString((LocStringId)4360);
		StringBuilder stringBuilder = ((DataResultBase)this).AcquireStringBuilder(1024);
		stringBuilder.Append("\r\n                function DeleteQuickLink() {\r\n                    var rv = confirm(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(m_LinkProvider.DeleteOneLocId)) + "\");                \r\n\r\n                    if (rv) {\r\n                        " + m_strHiddenParamOneRef + ".value = currentItemID;\r\n                        " + m_strHiddenActionToPerformRef + ".value =  \"" + m_strDeleteOperation + "\";\r\n                        document.forms[0].submit();\r\n                    }\r\n                }\r\n                function EditQuickLinksMult() {\r\n                    cbAll = document.forms[0].qcbCheckedUsers;\r\n\r\n                    if (cbAll == null) {\r\n                        return;\r\n                    }\r\n\r\n                    var count = 0;\r\n                    var value = '';\r\n                    if (!cbAll.length) {\r\n                        if (cbAll.checked) {\r\n                            count++;\r\n                            value = cbAll.value;\r\n                        }\r\n                    }\r\n                    else {\r\n                        for (var i = 0; i < cbAll.length; i++) {\r\n                            if ((cbAll[i] != null) && (cbAll[i].checked)) {\r\n                                if (value == '') {\r\n                                    value = cbAll[i].value;\r\n                                }\r\n                                else {\r\n                                    value = value + ',' + cbAll[i].value;\r\n                                }\r\n                                count++;\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    if(count > 0)\r\n                    {\r\n                        var editUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode("QuickLinksDialogForm.aspx?Mode=" + m_LinkProvider.LinkMode + "&LinkID") + "=' + value;\r\n                        ShowNewQuicklinkPopup(editUrl, PageRefreshOnDialogClose);  \r\n                    }\r\n                    else if (count == 0) {\r\n                        alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "');\r\n                    }\r\n                }\r\n                function DeleteQuickLinksMult() {\r\n                    cbAll = document.forms[0].qcbCheckedUsers;\r\n\r\n                    if (cbAll == null) {\r\n                        return;\r\n                    }\r\n\r\n                    var count = 0;\r\n                    var value = '';\r\n                    if (!cbAll.length) {\r\n                        if (cbAll.checked) {\r\n                            count++;\r\n                            value = cbAll.value;\r\n                        }\r\n                    }\r\n                    else {\r\n                        for (var i = 0; i < cbAll.length; i++) {\r\n                            if ((cbAll[i] != null) && (cbAll[i].checked)) {\r\n                                if (value == '') {\r\n                                    value = cbAll.value;\r\n                                }\r\n                                else {\r\n                                    value = value + ',' + cbAll.value;\r\n                                }\r\n                                count++;\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    var rv = false;\r\n                    if (count == 1)\r\n                        rv = confirm(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(m_LinkProvider.DeleteOneLocId)) + "\");                \r\n                    else if (count > 1)\r\n                        rv = confirm(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(m_LinkProvider.DeleteMultipleLocId)) + "\");                \r\n                    else if (count == 0)\r\n                        alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "');\r\n\r\n                    if (rv) {\r\n                        " + m_strHiddenParamOneRef + ".value = value;\r\n                        " + m_strHiddenActionToPerformRef + ".value =  \"" + m_strDeleteMultOperation + "\";\r\n                        document.forms[0].submit();\r\n                    }\r\n                }    \r\n                function CopyQuickLinksToTagMult() {\r\n                    cbAll = document.forms[0].qcbCheckedUsers;\r\n\r\n                    if (!cbAll) {\r\n                        return;\r\n                    }\r\n\r\n                    var count = 0;\r\n                    var value = '';\r\n                    if (!cbAll.length) {\r\n                        if (cbAll.checked) {\r\n                            count++;\r\n                            value = cbAll.value;\r\n                        }\r\n                    }\r\n                    else {\r\n                        for (var i = 0; i < cbAll.length; i++) {\r\n                            if ((cbAll[i] != null) && (cbAll[i].checked)) {\r\n                                if (value == '') {\r\n                                    value = cbAll.value;\r\n                                }\r\n                                else {\r\n                                    value = value + ',' + cbAll.value;\r\n                                }\r\n                                count++;\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    if(count > 0)\r\n                    {\r\n                        " + m_strHiddenParamOneRef + ".value = value;\r\n                        " + m_strHiddenActionToPerformRef + ".value =  \"" + m_strCopyToTagMultOperation + "\";\r\n                        document.forms[0].submit();\r\n                    }\r\n                    else if (count == 0) {\r\n                        alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "');\r\n                    }\r\n                }    \r\n                function ClearToggle()\r\n                {\r\n                    cbToggle = document.getElementById('qcbToggleUsers');\r\n                    cbToggle.src = '" + text2 + "';\r\n                }\r\n                function Toggle()\r\n                {\r\n                    cbToggle = document.getElementById('qcbToggleUsers');\r\n                    if (cbToggle.src.indexOf('unchecka.gif') > 0) {\r\n                        cbToggle.src = '" + text + "';\r\n                        SetAll(true);\r\n                    }\r\n                    else {\r\n                        cbToggle.src = '" + text2 + "';\r\n                        SetAll(false);\r\n                    }\r\n                }                \r\n                function SetAll(bToggle)\r\n                {\r\n                    cbAll = document.forms[0].qcbCheckedUsers;\r\n                    if (!cbAll.length) {\r\n                        cbAll.checked = bToggle;\r\n                    }\r\n                    else {\r\n                        for (i = 0; i < cbAll.length; i++) {\r\n                            cbAll[i].checked = bToggle;\r\n                        }\r\n                    }\r\n                }\r\n");
		stringBuilder.Append("\r\n                        function SetSortMacroView(sortCol, sortDir, startAt)\r\n                        {\r\n                            if (null != sortCol){\r\n                                document.forms[0]." + m_strHiddenSortCol + ".value = sortCol;\r\n                            }\r\n                            if (null != sortDir)\r\n                            {\r\n                                document.forms[0]." + m_strHiddenSortDir + ".value = sortDir;\r\n                            }\r\n                            document.forms[0].submit();\r\n                            \r\n                        }\r\n                ");
		string text4 = "QuickLinksDialogForm.aspx";
		text4 = text4 + "?Mode=" + m_LinkProvider.LinkMode;
		string text5 = ((m_LinkProvider.LinkMode.Equals("Person", StringComparison.OrdinalIgnoreCase) && CanShowColleagueSuggestion()) ? "ShowSuggestionOnDialogClose" : "PageRefreshOnDialogClose");
		stringBuilder.Append("\r\n                    function CreateNewQuickLink()\r\n                    {\r\n                        ShowNewQuicklinkPopup('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "', " + SPHttpUtility.NoEncode(text5) + ");\r\n                    }\r\n            ");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, m_strHiddenActionToPerformName, "");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, m_strHiddenParamOneName, "");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, m_strHiddenSortCol, m_sortCol.ToString(NumberFormatInfo.CurrentInfo));
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, m_strHiddenSortDir, ((int)m_sortDirection).ToString(NumberFormatInfo.CurrentInfo));
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "QuickLinksResult" + ((Control)(object)this).UniqueID, stringBuilder.ToString());
		UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		string scriptForQuicklinkPopup = QuickLinksBasePage.GetScriptForQuicklinkPopup(userProfile);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__QLPopup_" + ((Control)(object)this).ClientID, scriptForQuicklinkPopup);
		((DataResultBase)this).ReleaseStringBuilder(stringBuilder);
	}
}
