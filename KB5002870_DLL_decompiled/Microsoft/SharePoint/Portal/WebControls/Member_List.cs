using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Data;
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
public class Member_List : QueryResultBase
{
	private const string strUseSSLCheckImage = "Check2.gif";

	private const string strViewImage = "detail.gif";

	private const string strEditImage = "edit.gif";

	private const string strDeleteImage = "delete.gif";

	private const string strECBIcon = "editicon.gif";

	private const string strMenuID = "EditMenu";

	public const string RedirectWithPageInfo = "RedirectWithPageInfo";

	public const string RestartNumberingAndSubmit = "RestartNumberingAndSubmit";

	private const string m_csRestartPagingEvent = "Go";

	public TextBoxLoc TxtStartsWith;

	public DropDownListLoc ListSearchBy;

	internal HtmlMenu Menu;

	internal int m_iCount;

	internal string m_sGoToECBGuid;

	public Member_List()
	{
		((DataResultBase)this).OnlyShowUpUnderPortalSite = true;
		((DataResultBase)this).IsAdminContextOnly = true;
		((QueryResultBase)this).HasOwnQueryContext = true;
		((DataResultBase)this).SupportActionsMenu = true;
		((DataResultBase)this).SupportGroupBy = false;
		((DataResultBase)this).SupportSortBy = false;
		((DataResultBase)this).SupportItemIcon = false;
		((DataResultBase)this).SupportPaging = true;
		((DataResultBase)this).AdvancedPagingControlMode = 2;
		((DataResultBase)this).SupportQueryTime = false;
		((DataResultBase)this).IncludeManagementControls = true;
		((DataResultBase)this).SupportShowHideDetail = false;
		((DataResultBase)this).ColumnNumberForEachItem = 3;
		((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)2891) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)2892) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)2893) + "; ";
		((DataResultBase)this).ColumnWidths = "33%;33%;33%";
		((DataResultBase)this).FixLayout = false;
		((DataResultBase)this).SpacingStyleSheetID = 42;
		((DataResultBase)this).ColumnURIs = string.Copy(((DataResultBase)this).ColumnDisplayNames);
		((DataResultBase)this).LocIdForNoResults = (LocStringId)2839;
		((DataResultBase)this).UseAlternatingColors = true;
	}

	protected override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(((Control)(object)this).Page.Request, "AudienceGuid");
		AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
		AudienceCollection audiences = currentAudienceManager.Audiences;
		Microsoft.Office.Server.Audience.Audience audience = audiences[new Guid(valueCheckType)];
		if (audience == null)
		{
			((Control)(object)this).Visible = false;
			throw new Exception(StringResourceManager.GetString((LocStringId)2897));
		}
		using SqlCommand sqlCommand = new SqlCommand();
		string dbSchema;
		SqlSession profileDatabaseSqlSession = ProfileAdminPage.CurrentApplicationProxy.GetProfileDatabaseSqlSession(ProfileAdminPage.CurrentPartitionId, out dbSchema);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.SetCommandText(dbSchema, "Orgle_SearchMember");
		sqlCommand.Parameters.Add("@partitionID", SqlDbType.UniqueIdentifier).Value = ProfileAdminPage.CurrentPartitionId;
		sqlCommand.Parameters.Add("@OrgleId", SqlDbType.UniqueIdentifier).Value = new Guid(valueCheckType);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		switch (ListSearchBy.SelectedValue)
		{
		case "AccountName":
			flag = true;
			break;
		case "PreferredName":
			flag2 = true;
			break;
		case "Email":
			flag3 = true;
			break;
		}
		sqlCommand.Parameters.Add("@bAccountName", SqlDbType.Bit).Value = (flag ? 1 : 0);
		sqlCommand.Parameters.Add("@bPreferredName", SqlDbType.Bit).Value = (flag2 ? 1 : 0);
		sqlCommand.Parameters.Add("@bEmail", SqlDbType.Bit).Value = (flag3 ? 1 : 0);
		sqlCommand.Parameters.Add("@SearchString", SqlDbType.NVarChar, 250).Value = UserProfileGlobal.SafeSqlLikeClauseLiteral(TxtStartsWith.Text, encodeApostrophe: false);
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

	protected override void OnPreRender(object sender, EventArgs e)
	{
		m_sGoToECBGuid = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "?guid=".Substring(1, checked("?guid=".Length - 2)));
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__RedirectWithPageInfo__", strJS_RedirectWithPagingInfo());
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__MemberFocus__", strJS_ScriptSetFocus());
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__RestartNumberingAndSubmit__", strJS_RestartNumberingAndSubmit());
		((QueryResultBase)this).OnPreRender(sender, e);
	}

	protected override void GenerateHtmlForRowColumn(DataRow oneDataRow, StringBuilder strColumnHtml, int iColumn)
	{
		switch (iColumn)
		{
		case 0:
			if (Convert.IsDBNull(oneDataRow[1]))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2850)));
			}
			else
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(oneDataRow[1].ToString()));
			}
			break;
		case 1:
			if (Convert.IsDBNull(oneDataRow[2]))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2850)));
			}
			else
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(oneDataRow[2].ToString()));
			}
			break;
		case 2:
			if (Convert.IsDBNull(oneDataRow[3]))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2850)));
			}
			else
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(oneDataRow[3].ToString()));
			}
			break;
		}
	}

	protected override void CreateActionMenusTemplates()
	{
		if (((DataResultBase)this).SupportActionsMenu)
		{
			Menu = new HtmlMenu();
			((Control)(object)this).Controls.Add(Menu);
			Menu.ID = "EditMenu";
			HtmlMenuItem htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = HttpEncodingUtility.UrlPathEncode(ResourceFilePath.SharedImageUrl("detail.gif"));
			htmlMenuItem.Parameters = "Guid";
			htmlMenuItem.ID = "ViewAud" + ((Control)(object)this).UniqueID;
			htmlMenuItem.TargetURL = UserProfileGlobal.GetUserProfileURL(string.Empty, string.Empty);
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)2895);
			Menu.MenuItems.Add(htmlMenuItem);
			htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = HttpEncodingUtility.UrlPathEncode(ResourceFilePath.SharedImageUrl("edit.gif"));
			htmlMenuItem.Parameters = "Guid";
			htmlMenuItem.ID = "EditAud" + ((Control)(object)this).UniqueID;
			htmlMenuItem.ScriptFunc = "RedirectWithPageInfo";
			htmlMenuItem.TargetURL = "ProfAdminEdit.aspx";
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)2894);
			Menu.MenuItems.Add(htmlMenuItem);
		}
	}

	protected override string GenerateMenuButtonHtmlForItem(DataRow row, int iRow, string strHtmlInECB)
	{
		if (!((DataResultBase)this).SupportActionsMenu)
		{
			return string.Empty;
		}
		HtmlMenuButton htmlMenuButton = new HtmlMenuButton();
		htmlMenuButton.ID = ((DataResultBase)this).PrefixPartSpecificID(row[0].ToString());
		htmlMenuButton.Text = strHtmlInECB;
		htmlMenuButton.MenuID = Menu.ClientID;
		htmlMenuButton.Parameters.Add("Guid", row[0].ToString());
		return htmlMenuButton.RenderAsHtml();
	}

	internal override void RetrieveCurPageInfo(bool bGoClicked)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "MemPage");
		if (!((Control)(object)this).Page.IsPostBack && value != null && value.Trim().Length > 0)
		{
			((DataResultBase)this).SetCurrentPageNumber(SPRequestParameterUtility.GetValue<int?>(((Control)(object)this).Page.Request, "MemPage", (IFormatProvider)NumberFormatInfo.CurrentInfo, (SPRequestParameterSource)0, 0).Value);
		}
		else
		{
			((QueryResultBase)this).RetrieveCurPageInfo(bGoClicked);
		}
	}

	private string strJS_RedirectWithPagingInfo()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n                function " + SPHttpUtility.NoEncode("RedirectWithPageInfo") + "(guid)\r\n                {\r\n                    window.navigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode("ProfAdminEdit.aspx")) + "?guid=' + escape(guid) + '&" + SPHttpUtility.UrlKeyValueEncode("ReturnUrl") + "=" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "Audience_MemberList.aspx")) + "?" + SPHttpUtility.UrlKeyValueEncode("AudienceGUID", SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "AudienceGUID")) + "&" + SPHttpUtility.UrlKeyValueEncode("MemPage", ((DataResultBase)this).m_curPageNumber.ToString(NumberFormatInfo.CurrentInfo))) + "');\r\n                }\r\n            ");
		return stringBuilder.ToString();
	}

	private string strJS_RestartNumberingAndSubmit()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n                function " + SPHttpUtility.NoEncode("RestartNumberingAndSubmit") + "()\r\n                {\r\n                    document.forms[0]." + SPHttpUtility.NoEncode(((DataResultBase)this).m_strWhoFiredEventHiddenCtrlName) + ".value = '" + SPHttpUtility.EcmaScriptStringLiteralEncode("Go") + "';\r\n                    document.forms[0].submit();\r\n                }\r\n            ");
		return stringBuilder.ToString();
	}

	private string strJS_ScriptSetFocus()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n\t\t\t\t\tGoToECBGuid = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((m_sGoToECBGuid == null) ? "" : m_sGoToECBGuid) + "';\r\n\t\t\t\t\tif (GoToECBGuid != null)\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tECBmenu = document.all.item('SPSQRB' + GoToECBGuid);\r\n\t\t\t\t\t\tif (null != ECBmenu) ECBmenu.focus();\r\n\t\t\t\t\t}\r\n\t\t\t");
		return stringBuilder.ToString();
	}

	protected override int GetTotalMatchingItemNum()
	{
		return m_iCount;
	}
}
