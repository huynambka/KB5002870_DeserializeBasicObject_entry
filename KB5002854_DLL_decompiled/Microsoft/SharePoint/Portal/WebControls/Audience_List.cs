using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Audience_List : QueryResultBase
{
	public const string RestartNumberingAndSubmit = "RestartNumberingAndSubmit";

	public const string RedirectWithPageInfo = "RedirectWithPageInfo";

	public const string PostWithAudienceName = "PostWithAudienceName";

	private const string m_csPostLinkJSKey = "__PostLinkJS_";

	private const string m_csHiddenParamOneRef = "__ParamOne__";

	private const string m_csToggleboxName = "cbToggleAudiences";

	private const string m_csCheckBox = "__CheckBoxArray__";

	private const string m_csFromDeleteControl = "__FromDelete__";

	private const string ID_FindTextFired = "txtFindFired";

	private const string ID_DdlView = "BtnView";

	private const string ID_BtnNew = "BtnNew";

	private const string m_csNo = "No";

	private const string m_csYes = "Yes";

	private const string m_csRestartPagingEvent = "Go";

	private const string strMenuID = "EditMenu";

	private const string strMenuNoEditID = "NoEditMenu";

	private const string strImageNew = "newitem.gif";

	private const string strImageDelete = "delitem.gif";

	private const string strImageEdit = "edititem.gif";

	private const string strViewDetail = "detail.gif";

	private const string strECBIcon = "editicon.gif";

	private const string strImageCheckAll = "checkall.gif";

	private const string strImageCheckNone = "unchecka.gif";

	private const int DBCOLID_JobStart = 0;

	private const int DBCOLID_OrgleID = 1;

	private const int DBCOLID_Name = 2;

	private const int DBCOLID_Description = 3;

	private const int DBCOLID_GroupType = 4;

	private const int DBCOLID_QueryCount = 5;

	private const int DBCOLID_LastRuleUpdate = 6;

	private const int DBCOLID_LastUpdate = 7;

	private const int DBCOLID_MemberCount = 8;

	private const int DBCOLID_Compiling = 9;

	private const int DBCOLID_Error = 10;

	private const string strViewChooserAll = "2";

	private const string strViewChooserCompiled = "1";

	private const string strViewChooserUncompiled = "0";

	private const int m_ciMaxNameLength = 50;

	private HtmlMenu Menu;

	private HtmlMenu MenuNoEdit;

	private int m_iCount;

	private string m_strErrorText;

	private string m_sGoToECBGuid;

	private string m_csFindText;

	public TextBoxLoc TxtStartsWith;

	internal AudienceSearchScope audienceSearchScope = AudienceSearchScope.ALL;

	public string ErrorText => m_strErrorText;

	public Audience_List()
	{
		((QueryResultBase)this).HasOwnQueryContext = true;
		((DataResultBase)this).SupportActionsMenu = true;
		((DataResultBase)this).SupportGroupBy = false;
		((DataResultBase)this).SupportSortBy = false;
		((DataResultBase)this).SupportItemIcon = true;
		((DataResultBase)this).IconColumnWidth = "26px";
		((DataResultBase)this).SupportPaging = true;
		((DataResultBase)this).AdvancedPagingControlMode = 2;
		((DataResultBase)this).m_bSupportTrimMatchingItemsToStart = true;
		((DataResultBase)this).SupportQueryTime = false;
		((DataResultBase)this).SupportShowHideDetail = false;
		((DataResultBase)this).IncludeManagementControls = true;
		((DataResultBase)this).ColumnNumberForEachItem = 5;
		((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)2841) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)2842) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)2843) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)2844) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)2848);
		((DataResultBase)this).ColumnWidths = "20%;30%;20%;20%;10%";
		((DataResultBase)this).FixLayout = false;
		((DataResultBase)this).SpacingStyleSheetID = 42;
		((DataResultBase)this).ColumnURIs = string.Copy(((DataResultBase)this).ColumnDisplayNames);
		((DataResultBase)this).LocIdForNoResults = (LocStringId)2839;
		m_strErrorText = null;
		m_iCount = 0;
		((DataResultBase)this).IsAdminContextOnly = true;
		((DataResultBase)this).OnlyShowUpUnderPortalSite = true;
		((DataResultBase)this).ImageColumnStyleOverride = "style=\"padding-top:0px;padding-bottom:0px\"";
		((DataResultBase)this).UseAlternatingColors = true;
		((Control)this).Init += HandlePostBacks;
	}

	protected override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		if (startRowIndex < 0 || startRowIndex >= 2147483646)
		{
			throw new ArgumentOutOfRangeException("startRowIndex");
		}
		if (endRowIndex < startRowIndex || endRowIndex >= 2147483646)
		{
			throw new ArgumentOutOfRangeException("endRowIndex");
		}
		string text = string.Empty;
		if (((Control)(object)this).Page.IsPostBack)
		{
			m_csFindText = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "txtFindFired", (SPRequestParameterSource)1);
		}
		else
		{
			m_csFindText = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "FindText");
		}
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "txtFindFired", m_csFindText);
		if (m_csFindText != null && m_csFindText.Trim().Length > 0)
		{
			text = m_csFindText;
		}
		if (text.Length > 50)
		{
			text = text.Substring(0, 50);
		}
		using SqlCommand sqlCommand = new SqlCommand();
		string dbSchema;
		SqlSession profileDatabaseSqlSession = ProfileAdminPage.CurrentApplicationProxy.GetProfileDatabaseSqlSession(ProfileAdminPage.CurrentPartitionId, out dbSchema);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.SetCommandText(dbSchema, "Orgle_SearchOrgle");
		sqlCommand.Parameters.Add("@partitionID", SqlDbType.UniqueIdentifier).Value = ProfileAdminPage.CurrentPartitionId;
		sqlCommand.Parameters.Add("@SearchString", SqlDbType.NVarChar, 250).Value = UserProfileGlobal.SafeSqlLikeClauseLiteral(text, encodeApostrophe: false);
		checked
		{
			sqlCommand.Parameters.Add("@RowCountStart", SqlDbType.Int).Value = startRowIndex + 1;
			sqlCommand.Parameters.Add("@RowCountEnd", SqlDbType.Int).Value = endRowIndex + 1;
		}
		sqlCommand.Parameters.Add("@SearchScope", SqlDbType.Int).Value = (int)audienceSearchScope;
		SiteInfo siteInfo = SiteInfo.GetSiteInfo();
		sqlCommand.Parameters.Add("@Collation", SqlDbType.NVarChar, 60).Value = siteInfo.Collation;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@TotalRowCount", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		DataSet dataSet = new DataSet();
		profileDatabaseSqlSession.Fill(dataSet, sqlCommand);
		if (sqlParameter.Value != null && sqlParameter.Value != DBNull.Value)
		{
			m_iCount = (int)sqlParameter.Value;
		}
		return dataSet;
	}

	protected override int GetTotalMatchingItemNum()
	{
		return m_iCount;
	}

	internal override void RetrieveCurPageInfo(bool bGoClicked)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Page");
		if (!((Control)(object)this).Page.IsPostBack && value != null && value.Trim().Length > 0)
		{
			((DataResultBase)this).SetCurrentPageNumber(SPRequestParameterUtility.GetValue<int?>(((Control)(object)this).Page.Request, "Page", (IFormatProvider)NumberFormatInfo.CurrentInfo, (SPRequestParameterSource)0, 0).Value);
		}
		else
		{
			((QueryResultBase)this).RetrieveCurPageInfo(bGoClicked);
		}
	}

	protected override void GenerateHtmlForRowColumn(DataRow oneDataRow, StringBuilder strColumnHtml, int iColumn)
	{
		switch (iColumn)
		{
		case 0:
			if (Convert.IsDBNull(oneDataRow[2]))
			{
				strColumnHtml.Append(SPHttpUtility.NoEncode(StringResourceManager.GetString((LocStringId)2850)));
			}
			else
			{
				strColumnHtml.Append(SPHttpUtility.NoEncode(oneDataRow[2].ToString()));
			}
			break;
		case 1:
			if (Convert.IsDBNull(oneDataRow[3]))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2850)));
			}
			else
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(oneDataRow[3].ToString()));
			}
			break;
		case 2:
		{
			if (AudienceUIGlobal.IsAllPortalUserAudience((Guid)oneDataRow[1]))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2840)));
				break;
			}
			if (Convert.IsDBNull(oneDataRow[7]))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2879)));
				break;
			}
			if (AudienceUIGlobal.IsAudienceNewOrChanged(oneDataRow[7], oneDataRow[6]))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2879)));
				break;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			DateTime dateTime = (DateTime)oneDataRow[7];
			strColumnHtml.Append(SPHttpUtility.HtmlEncode(SPUtility.FormatDate(contextWeb, dateTime, (SPDateFormat)0)));
			break;
		}
		case 3:
			if (AudienceUIGlobal.IsAllPortalUserAudience((Guid)oneDataRow[1]))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2840)));
			}
			else if ((bool)oneDataRow[9])
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2845)));
			}
			else if (!Convert.IsDBNull(oneDataRow[10]) && (int)oneDataRow[10] != 0)
			{
				strColumnHtml.Append("<a  href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.SiteAdminPageUrl("Audience_View.aspx")) + "?" + SPHttpUtility.UrlKeyValueEncode("AudienceGUID", oneDataRow[1].ToString())) + "\"><span class=\"ms-error\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2846)) + "</span></a>");
			}
			else if (Convert.IsDBNull(oneDataRow[7]))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2879)));
			}
			else
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2847)));
			}
			break;
		case 4:
			if (AudienceUIGlobal.IsAllPortalUserAudience((Guid)oneDataRow[1]))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2840)));
			}
			else if ((bool)oneDataRow[9])
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2878)));
			}
			else if (Convert.IsDBNull(oneDataRow[7]))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2877)));
			}
			break;
		}
	}

	protected override string GenerateHtmlForItemIcon(DataRow oneDataRow, int iIndexOfItemInDataSet, int iIndexOfItemInGroup, string strElemIDPrefix)
	{
		if (AudienceUIGlobal.IsAllPortalUserAudience((Guid)oneDataRow[1]) || (!Convert.IsDBNull(oneDataRow[4]) && (short)oneDataRow[4] == 3) || (int)oneDataRow[5] > 25)
		{
			return "";
		}
		return "<INPUT type=\"checkbox\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)2837) + oneDataRow[2].ToString()) + "\" name=\"" + HttpEncodingUtility.HtmlAttributeEncode("__CheckBoxArray__") + "\" value=\"" + HttpEncodingUtility.HtmlAttributeEncode(oneDataRow[1].ToString()) + "\" id=\"" + SPHttpUtility.NoEncode("__CheckBoxArray__") + "\">";
	}

	internal override string GenerateHtmlResultHeaderForItemIcon()
	{
		if (m_iCount > 1)
		{
			string text = SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "unchecka.gif")));
			return "<a href=\"javascript:Toggle();\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)2838)) + "\"><img alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)2838)) + "\" name=\"" + HttpEncodingUtility.HtmlAttributeEncode("cbToggleAudiences") + "\" border=0 id=\"" + SPHttpUtility.NoEncode("cbToggleAudiences") + "\" src=\"" + text + "\"></a>";
		}
		return string.Empty;
	}

	protected override void CreateActionMenusTemplates()
	{
		if (((DataResultBase)this).SupportActionsMenu)
		{
			Menu = new HtmlMenu();
			((Control)(object)this).Controls.Add(Menu);
			Menu.ID = "EditMenu";
			HtmlMenuItem htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = HttpEncodingUtility.UrlPathEncode(ResourceFilePath.SharedImageUrl("edititem.gif"));
			htmlMenuItem.Parameters = "EditAudURL,AudienceGuid";
			htmlMenuItem.ID = "EditAud" + ((Control)(object)this).UniqueID;
			htmlMenuItem.TargetURL = "#";
			htmlMenuItem.ScriptFunc = "RedirectWithPageInfo";
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)2859);
			Menu.MenuItems.Add(htmlMenuItem);
			htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = HttpEncodingUtility.UrlPathEncode(ResourceFilePath.SharedImageUrl("detail.gif"));
			htmlMenuItem.Parameters = "ViewAudURL,AudienceGuid";
			htmlMenuItem.ID = "ViewAud" + ((Control)(object)this).UniqueID;
			htmlMenuItem.TargetURL = "#";
			htmlMenuItem.ScriptFunc = "RedirectWithPageInfo";
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)2858);
			Menu.MenuItems.Add(htmlMenuItem);
			htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = HttpEncodingUtility.UrlPathEncode(ResourceFilePath.SharedImageUrl("delitem.gif"));
			htmlMenuItem.Parameters = "AudienceGuid";
			htmlMenuItem.ID = "DeleteAud" + ((Control)(object)this).UniqueID;
			htmlMenuItem.TargetURL = "#";
			htmlMenuItem.ScriptFunc = "DeleteAudience";
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)2860);
			Menu.MenuItems.Add(htmlMenuItem);
			htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = HttpEncodingUtility.UrlPathEncode(ResourceFilePath.SharedImageUrl("detail.gif"));
			htmlMenuItem.Parameters = "ViewMemURL,AudienceGuid";
			htmlMenuItem.ID = "ViewMemberAud" + ((Control)(object)this).UniqueID;
			htmlMenuItem.TargetURL = "#";
			htmlMenuItem.ScriptFunc = "RedirectWithPageInfo";
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)2861);
			Menu.MenuItems.Add(htmlMenuItem);
			if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
			{
				htmlMenuItem = new HtmlMenuItem();
				htmlMenuItem.ImageURL = HttpEncodingUtility.UrlPathEncode(ResourceFilePath.SharedImageUrl("detail.gif"));
				htmlMenuItem.Parameters = "AudienceName";
				htmlMenuItem.ID = "CompileAud" + ((Control)(object)this).UniqueID;
				htmlMenuItem.TargetURL = "#";
				htmlMenuItem.ScriptFunc = "PostWithAudienceName";
				htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)2862);
				Menu.MenuItems.Add(htmlMenuItem);
			}
			MenuNoEdit = new HtmlMenu();
			((Control)(object)this).Controls.Add(MenuNoEdit);
			MenuNoEdit.ID = "NoEditMenu";
			htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = HttpEncodingUtility.UrlPathEncode(ResourceFilePath.SharedImageUrl("detail.gif"));
			htmlMenuItem.Parameters = "ViewMemURL,AudienceGuid";
			htmlMenuItem.ID = "ViewMemberAud" + ((Control)(object)this).UniqueID;
			htmlMenuItem.TargetURL = "#";
			htmlMenuItem.ScriptFunc = "RedirectWithPageInfo";
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)2861);
			MenuNoEdit.MenuItems.Add(htmlMenuItem);
			if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
			{
				htmlMenuItem = new HtmlMenuItem();
				htmlMenuItem.ImageURL = HttpEncodingUtility.UrlPathEncode(ResourceFilePath.SharedImageUrl("detail.gif"));
				htmlMenuItem.Parameters = "AudienceName";
				htmlMenuItem.ID = "CompileAud" + ((Control)(object)this).UniqueID;
				htmlMenuItem.TargetURL = "#";
				htmlMenuItem.ScriptFunc = "PostWithAudienceName";
				htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)2862);
				MenuNoEdit.MenuItems.Add(htmlMenuItem);
			}
		}
	}

	protected override string GenerateMenuButtonHtmlForItem(DataRow row, int iRow, string strHtmlInECB)
	{
		if (!((DataResultBase)this).SupportActionsMenu)
		{
			return string.Empty;
		}
		HtmlMenuButton htmlMenuButton = new HtmlMenuButton();
		htmlMenuButton.ID = ((DataResultBase)this).PrefixPartSpecificID(row[1].ToString());
		htmlMenuButton.Text = strHtmlInECB;
		object obj = row[4];
		if ((Convert.IsDBNull(obj) || (short)obj != 3) && (int)row[5] <= 25)
		{
			htmlMenuButton.MenuID = Menu.ClientID;
		}
		else
		{
			htmlMenuButton.MenuID = MenuNoEdit.ClientID;
		}
		htmlMenuButton.Parameters.Add("AudienceGuid", row[1].ToString());
		htmlMenuButton.Parameters.Add("EditAudURL", "Audience_Edit.aspx");
		htmlMenuButton.Parameters.Add("ViewAudURL", "Audience_View.aspx");
		htmlMenuButton.Parameters.Add("ViewMemURL", "Audience_MemberList.aspx");
		htmlMenuButton.Parameters.Add("AudienceName", row[2].ToString());
		if (!AudienceUIGlobal.IsAllPortalUserAudience((Guid)row[1]))
		{
			return htmlMenuButton.RenderAsHtml();
		}
		return strHtmlInECB;
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		m_sGoToECBGuid = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "GoToECBGuid");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__ParamOne__", "");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__FromDelete__", "No");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__RestartNumberingAndSubmit__", strJS_RestartNumberingAndSubmit());
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__AudienceScript__", strJS_ScriptGen());
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__RedirectWithPageInfo__", strJS_RedirectWithPagingInfo());
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__AudienceFocus__", strJS_ScriptSetFocus());
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "FindText");
			if (value != null && value.Trim().Length > 0)
			{
				TxtStartsWith.Text = value;
			}
		}
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__PAGEACTION__", "");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__AudienceName__", "");
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), "__PostLinkJS_"))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__PostLinkJS_", _GeneratePostLinkJS());
		}
		((QueryResultBase)this).OnPreRender(sender, e);
	}

	private string strJS_RestartNumberingAndSubmit()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n                function " + SPHttpUtility.NoEncode("RestartNumberingAndSubmit") + "()\r\n                {\r\n                    document.forms[0]." + SPHttpUtility.NoEncode(((DataResultBase)this).m_strWhoFiredEventHiddenCtrlName) + ".value = '" + SPHttpUtility.EcmaScriptStringLiteralEncode("Go") + "';\r\n                    document.forms[0]." + SPHttpUtility.NoEncode("txtFindFired") + ".value = document.forms[0]." + SPHttpUtility.NoEncode(TxtStartsWith.ClientID) + ".value;\r\n                    document.forms[0].submit();\r\n                }\r\n            ");
		return stringBuilder.ToString();
	}

	private string strJS_ScriptGen()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		string text = SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "checkall.gif")));
		string text2 = SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "unchecka.gif")));
		stringBuilder.Append("\r\n\t\t\t\t\tfunction GetName(Audience) \r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tcbAll = document.forms[0]." + SPHttpUtility.NoEncode("__CheckBoxArray__") + ";\r\n\t\t\t\t\t\tif (cbAll == null) {\r\n\t\t\t\t\t\t\treturn '';\r\n\t\t\t\t\t\t}\r\n\r\n\t\t\t\t\t\tif (!cbAll.length) {\r\n\t\t\t\t\t\t\tname = GetAudienceNameFromTitle(cbAll.title);\r\n\t\t\t\t\t\t\tguid = cbAll.value;\r\n\t\t\t\t\t\t\tif (guid == Audience) {\r\n\t\t\t\t\t\t\t\treturn name;\r\n\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse \r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tfor (var idx = 0; idx < cbAll.length; idx++) {\r\n\t\t\t\t\t\t\t\tchkbox = cbAll[idx];\r\n\t\t\t\t\t\t\t\tif (chkbox != null) {\r\n\t\t\t\t\t\t\t\t\tname = GetAudienceNameFromTitle(chkbox.title);\r\n\t\t\t\t\t\t\t\t\tguid = chkbox.value;\r\n\t\t\t\t\t\t\t\t\tif (guid == Audience) {\r\n\t\t\t\t\t\t\t\t\t\treturn name;\r\n\t\t\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\treturn '';\r\n\t\t\t\t\t}\r\n\t\t\t\t\tfunction DeleteMultiple()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tif (document.forms[0]." + SPHttpUtility.NoEncode("__CheckBoxArray__") + " == null) \r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\treturn;\r\n\t\t\t\t\t\t}\r\n\r\n\t\t\t\t\t\tvar count = 0;\r\n\t\t\t\t\t\tvar max = document.forms[0]." + SPHttpUtility.NoEncode("__CheckBoxArray__") + ".length;\r\n\t\t\t\t\t\tvar audience = '';\r\n\t\t\t\t\t\tvar conformmsg = '';\r\n\r\n\t\t\t\t\t\tif (typeof max == 'undefined') \r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tchkbox = document.forms[0]." + SPHttpUtility.NoEncode("__CheckBoxArray__") + ";\r\n\t\t\t\t\t\t\tif ((chkbox != null) && (chkbox.checked)) \r\n\t\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\t\taudience = GetAudienceNameFromTitle(chkbox.title);\r\n\t\t\t\t\t\t\t\tcount = 1;\r\n\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse \r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tfor (var idx = 0; idx < max; idx++) \r\n\t\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\t\tchkbox = document.forms[0]." + SPHttpUtility.NoEncode("__CheckBoxArray__") + "[idx];\r\n\t\t\t\t\t\t\t\tif ((chkbox != null) && (chkbox.checked)) \r\n\t\t\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\t\t\taudience = GetAudienceNameFromTitle(chkbox.title);\r\n\t\t\t\t\t\t\t\t\tcount++;\r\n\t\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t}\r\n\r\n\t\t\t\t\t\tif (count == 0) \r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\treturn;\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse if (count == 1)\r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tconformmsg = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)2855)) + "' + audience + '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)2856)) + "';\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse \r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tconformmsg = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)2853)) + "' + count + '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)2854)) + "';\r\n\t\t\t\t\t\t}\r\n\r\n\t\t\t\t\t\tif (confirm(conformmsg))\r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__FromDelete__") + ".value = '" + SPHttpUtility.EcmaScriptStringLiteralEncode("Yes") + "';\r\n\t\t\t\t\t\t\tdocument.forms[0].submit();\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\t\r\n\t\t\t\t\tfunction DeleteAudience(ProfileAcctName)\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tAudienceName = GetName(ProfileAcctName);\r\n\t\t\t\t\t\tif (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)2855)) + "' + AudienceName + '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)2856)) + "'))\r\n\t\t\t\t\t\t{\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__ParamOne__") + ".value = ProfileAcctName;\r\n\t\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__FromDelete__") + ".value = '" + SPHttpUtility.EcmaScriptStringLiteralEncode("Yes") + "';\r\n\t\t\t\t\t\t\tdocument.forms[0].submit();\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\t\r\n\r\n\t\t\t\t    function Toggle()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tcbToggle = document.getElementById('" + SPHttpUtility.NoEncode("cbToggleAudiences") + "');\r\n\t\t\t\t\t\tif (cbToggle.src.indexOf('" + SPHttpUtility.EcmaScriptStringLiteralEncode("unchecka.gif") + "') >= 0) {\r\n\t\t\t\t\t\t\tcbToggle.src = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "';\r\n\t\t\t\t\t\t\tSetAll(true);\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse {\r\n\t\t\t\t\t\t\tcbToggle.src = '" + text2 + "';\r\n\t\t\t\t\t\t\tSetAll(false);\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\r\n\r\n\t\t\t\t\tfunction GetAudienceNameFromTitle(Title)\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tMSAAPrefix = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)2837)) + "';\r\n\t\t\t\t\t\tif (Title.indexOf(MSAAPrefix) != 0) return Title; // MSAA PRefix should be at begining\r\n\t\t\t\t\t\treturn Title.substring(MSAAPrefix.length);\r\n\t\t\t\t\t}\r\n\t\t\t\t\t\t\r\n\t\t\t\t\tfunction SetAll(bToggle)\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tcbAll = document.forms[0]." + SPHttpUtility.NoEncode("__CheckBoxArray__") + ";\r\n\t\t\t\t\t\tif (!cbAll)\r\n\t\t\t\t\t\t\treturn;\r\n\r\n\t\t\t\t\t\tif (!cbAll.length) {\r\n\t\t\t\t\t\t\tcbAll.checked = bToggle;\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse {\r\n\t\t\t\t\t\t\tfor (i = 0; i < cbAll.length; i++) {\r\n\t\t\t\t\t\t\t\tcbAll[i].checked = bToggle;\r\n\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\r\n\t\t\t");
		return stringBuilder.ToString();
	}

	private string strJS_RedirectWithPagingInfo()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		string text = "";
		if (!ProfileAdminPage.IsTenantAdmin)
		{
			text = SPHttpUtility.UrlKeyValueEncode("ApplicationID", ProfileAdminPage.CurrentApplicationProxy.AppID.ToString()) + "&";
		}
		stringBuilder.Append("\r\n                function " + SPHttpUtility.NoEncode("RedirectWithPageInfo") + "(PageURL, AudienceGuid)\r\n                {\r\n                    strFindText = document.getElementsByTagName('" + SPHttpUtility.NoEncode("txtFindFired") + "').value;\r\n                        window.location.href = PageURL + '?" + SPHttpUtility.UrlKeyValueEncode("AudienceGUID") + "=' + escape(AudienceGuid) + '&" + SPHttpUtility.UrlKeyValueEncode("Page", ((DataResultBase)this).m_curPageNumber.ToString(NumberFormatInfo.CurrentInfo)) + "&" + text + SPHttpUtility.UrlKeyValueEncode("FindText") + "=' + escape(strFindText);\r\n                }\r\n            ");
		return stringBuilder.ToString();
	}

	private string strJS_ScriptSetFocus()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n\t\t\t\t\tGoToECBGuid = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((m_sGoToECBGuid == null) ? "" : m_sGoToECBGuid) + "';\r\n\t\t\t\t\tif (GoToECBGuid != null)\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tECBmenu = document.all.item('SPSQRB' + GoToECBGuid);\r\n\t\t\t\t\t\tif (null != ECBmenu) ECBmenu.focus();\r\n\t\t\t\t\t}\r\n\t\t\t");
		return stringBuilder.ToString();
	}

	private string _GeneratePostLinkJS()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n                function PostWithAudienceName(audienceName)\r\n                {\t\r\n                    document.forms[0].elements[\"" + SPHttpUtility.EcmaScriptStringLiteralEncode("__PAGEACTION__") + "\"].value = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode("START") + "\"; \t\t\t\t\t\t\r\n                    document.forms[0].elements[\"" + SPHttpUtility.EcmaScriptStringLiteralEncode("__AudienceName__") + "\"].value = audienceName; \r\n                    " + ((Control)(object)this).Page.ClientScript.GetPostBackEventReference(new PostBackOptions((Control)(object)this, string.Empty, ProfileAdminPage.AppendApplicationIdToUri(ResourceFilePath.LayoutsPageUrlWithSubWeb("Audience_Sched.aspx")), autoPostBack: false, requiresJavaScriptProtocol: false, trackFocus: false, clientSubmit: true, performValidation: false, string.Empty)) + ";\r\n                }\r\n            ");
		return stringBuilder.ToString();
	}

	internal override void PreRenderManagementControl()
	{
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
		string text = SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
		ToolBarButton toolBarButton = new ToolBarButton();
		toolBarButton.ID = "BtnNew";
		toolBarButton.Text = StringResourceManager.GetString((LocStringId)2851);
		toolBarButton.ImageUrl = HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "newitem.gif"));
		toolBarButton.NavigateUrl = HttpEncodingUtility.UrlPathEncode("Audience_Edit.aspx") + "?" + SPHttpUtility.UrlKeyValueEncode("FindText", m_csFindText) + "&" + text;
		toolBarButton.AccessKey = StringResourceManager.GetString((LocStringId)2835);
		ToolBarButton toolBarButton2 = new ToolBarButton();
		toolBarButton2.Text = StringResourceManager.GetString((LocStringId)2852);
		toolBarButton2.ImageUrl = HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "delitem.gif"));
		toolBarButton2.AllowScriptInUrl = true;
		toolBarButton2.NavigateUrl = "javascript:DeleteMultiple()";
		toolBarButton2.AccessKey = StringResourceManager.GetString((LocStringId)2836);
		ToolBarDropDownList toolBarDropDownList = new ToolBarDropDownList();
		toolBarDropDownList.ID = "BtnView";
		toolBarDropDownList.Text = StringResourceManager.GetString((LocStringId)7331);
		toolBarDropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)7332), "2"));
		toolBarDropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)7333), "1"));
		toolBarDropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)7334), "0"));
		toolBarDropDownList.ClientOnChangeScript = "javascript:MSOWebPartPage_SetWindowLocation('Audience_List.aspx?" + text + "&ConsoleView=' + this.value);return false;";
		string text2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ConsoleView");
		if (string.IsNullOrEmpty(text2))
		{
			text2 = "2";
		}
		toolBarDropDownList.SelectedValue = text2;
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton);
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(new ToolBarSeparator());
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton2);
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(new ToolBarSeparator());
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarDropDownList);
		ToolBarCenterSpace toolBarCenterSpace = new ToolBarCenterSpace();
		((DataResultBase)this).AddControlToManagementControl((Control)toolBarCenterSpace);
		Control[] array = ((DataResultBase)this).CreateToolBarButtonForPagingControls();
		((DataResultBase)this).AddControlsToManagementControl(array);
	}

	private void HandlePostBacks(object sender, EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "__FromDelete__", (SPRequestParameterSource)1);
		try
		{
			if (!((Control)(object)this).Page.IsPostBack || !(value == "Yes"))
			{
				return;
			}
			Guid? value2 = SPRequestParameterUtility.GetValue<Guid?>(((Control)(object)this).Context.Request, "__ParamOne__", (SPRequestParameterSource)1);
			if (value2.HasValue)
			{
				AudienceManager audienceManager = new AudienceManager();
				AudienceCollection audiences = audienceManager.Audiences;
				audiences.Remove(value2.Value);
				return;
			}
			string value3 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "__CheckBoxArray__", (SPRequestParameterSource)1);
			if (value3 != null)
			{
				string[] array = value3.Split(',');
				AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
				AudienceCollection audiences2 = currentAudienceManager.Audiences;
				string[] array2 = array;
				foreach (string g in array2)
				{
					audiences2.Remove(new Guid(g));
				}
			}
		}
		catch (AudienceNotExistException)
		{
			m_strErrorText = StringResourceManager.GetString((LocStringId)2849);
		}
		catch (AudienceInCompilationException)
		{
			m_strErrorText = StringResourceManager.GetString((LocStringId)2883);
		}
		catch (Exception ex3)
		{
			m_strErrorText = StringResourceManager.GetString((LocStringId)2824);
			ULS.SendTraceTag(929593710u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Audience_List.HandlePostBacks(): {0}.", ex3);
		}
	}
}
