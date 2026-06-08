using System;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ManagePrivacyPolicyControl : QueryResultBase
{
	private const string m_cstrIdColumn = "Id";

	private const string m_cstrNameColumn = "DisplayName";

	private const string m_cstrGroupColumn = "GroupName";

	private const string m_cstrPolicyColumn = "PolicyString";

	private const string m_cstrDefaultPrivacyColumn = "DefaultItemSecurityString";

	private const string m_cstrOverridableColumn = "IsItemSecurityOverridableString";

	private HtmlMenu m_MenuNormal;

	private HtmlMenu m_MenuProfile;

	private string m_strApplicationId;

	public ManagePrivacyPolicyControl()
	{
		((Control)this).Init += RegisterFocusScript;
	}

	protected override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		PrivacyPolicyManager instanceForProxy = PrivacyPolicyManager.GetInstanceForProxy(ProfileAdminPage.CurrentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
		return instanceForProxy.GetDataSet();
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		m_strApplicationId = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
		((DataResultBase)this).SpacingStyleSheetID = 42;
		((DataResultBase)this).UseAlternatingColors = true;
		((QueryResultBase)this).HasOwnQueryContext = true;
		((DataResultBase)this).SupportGroupBy = true;
		((DataResultBase)this).TopPadding = 6;
		((DataResultBase)this).SupportSortBy = false;
		((DataResultBase)this).SupportActionsMenu = true;
		((DataResultBase)this).SupportItemIcon = false;
		((DataResultBase)this).IncludeManagementControls = false;
		((DataResultBase)this).OpenNewWindowForMatchingItems = false;
		((Part)(object)this).ChromeType = PartChromeType.None;
		((DataResultBase)this).ResultListID = "SPS_MNGPRIV";
		((DataResultBase)this).LocIdForNoResults = (LocStringId)1856;
		((DataResultBase)this).IsAdminContextOnly = true;
		((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)3883) + "; " + StringResourceManager.GetString((LocStringId)3884) + "; " + StringResourceManager.GetString((LocStringId)3885) + "; " + StringResourceManager.GetString((LocStringId)3886) + "; ";
		((DataResultBase)this).ColumnURIs = "DisplayName,";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "PolicyString,";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "DefaultItemSecurityString,";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "IsItemSecurityOverridableString";
		((DataResultBase)this).ColumnWidths = "40%, 20%, 20%, 20%";
		((DataResultBase)this).RowNumberForEachItem = 1;
		((DataResultBase)this).ColumnNumberForEachItem = 4;
		((DataResultBase)this).EnableGroupTypeInGroupbyTitle = false;
		((DataResultBase)this).GroupByList = StringResourceManager.GetString((LocStringId)4333) + ", ";
		((DataResultBase)this).GroupByList = ((DataResultBase)this).GroupByList + "GroupName; ";
		((DataResultBase)this).MaxGroupPreviewNum = -1;
		((DataResultBase)this).MaxMatchingItemsNumber = -1;
		((DataResultBase)this).FixLayout = false;
		((QueryResultBase)this).OnInit(sender, e);
	}

	public override void CreateCustomMenu()
	{
		((QueryResultBase)this).CreateCustomMenu();
		string text = "\r\nfunction Custom_AddListMenuItems(menu, ctx)\r\n{\r\n  CAMOpt(menu, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)3887)) + "', 'EditPolicyItem();', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "edititem.gif")) + "');\r\n  return true;\r\n}\r\n\r\nfunction EditPolicyItem()\r\n{\r\n    document.location.href = currentItemID; \r\n}\r\n";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__CustomMenu__", text);
	}

	protected override string GenerateMenuButtonHtmlForItem(DataRow oneDataRow, int iRow, string strHtmlInECB)
	{
		HtmlMenuButton htmlMenuButton = new HtmlMenuButton();
		htmlMenuButton.ID = ((DataResultBase)this).PrefixPartSpecificID(oneDataRow["Id"].ToString());
		htmlMenuButton.DisplayHtml = strHtmlInECB;
		htmlMenuButton.UseWSSMenu = true;
		if (oneDataRow["PropertyName"] != DBNull.Value)
		{
			htmlMenuButton.MenuID = m_MenuProfile.ClientID;
			htmlMenuButton.Parameters.Add("Name", UserProfileGlobal.GetSafeString(oneDataRow["PropertyName"].ToString()));
			htmlMenuButton.Parameters.Add("PolicyMode", "true");
			string safeString = UserProfileGlobal.GetSafeString(oneDataRow["PropertyName"].ToString());
			htmlMenuButton.ItemID = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "EditProperty.aspx") + "?PolicyMode=true&Name=" + safeString + "&" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", m_strApplicationId);
		}
		else
		{
			htmlMenuButton.MenuID = m_MenuNormal.ClientID;
			htmlMenuButton.Parameters.Add("Id", UserProfileGlobal.GetSafeString(oneDataRow["Id"].ToString()));
			string safeString2 = UserProfileGlobal.GetSafeString(oneDataRow["Id"].ToString());
			htmlMenuButton.ItemID = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "EditPolicy.aspx") + "?PolicyMode=true&Id=" + safeString2 + "&" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", m_strApplicationId);
		}
		return htmlMenuButton.RenderAsHtml();
	}

	protected override void CreateActionMenusTemplates()
	{
		if (PortalContext.Current != null)
		{
			HtmlMenuItem htmlMenuItem = null;
			m_MenuProfile = new HtmlMenu();
			((Control)(object)this).Controls.Add(m_MenuProfile);
			m_MenuProfile.ID = "PolicyMenuProfile";
			htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "edititem.gif");
			htmlMenuItem.ID = "EditPolicy";
			htmlMenuItem.Parameters = "Name,PolicyMode";
			htmlMenuItem.TargetURL = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "EditProperty.aspx") + "?" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", m_strApplicationId);
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)3887);
			m_MenuProfile.MenuItems.Add(htmlMenuItem);
			m_MenuNormal = new HtmlMenu();
			((Control)(object)this).Controls.Add(m_MenuNormal);
			m_MenuNormal.ID = "PolicyMenuNormal";
			htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "edititem.gif");
			htmlMenuItem.ID = "EditPolicy";
			htmlMenuItem.Parameters = "Id";
			htmlMenuItem.TargetURL = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "EditPolicy.aspx") + "?" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", m_strApplicationId);
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)3887);
			m_MenuNormal.MenuItems.Add(htmlMenuItem);
		}
	}

	private void RegisterFocusScript(object o, EventArgs a)
	{
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "Id");
		if (value != null && value.Length > 0)
		{
			string text = ((DataResultBase)this).PrefixPartSpecificID(value);
			string text2 = "\nobj=document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');\nif (obj!=null) obj.focus();";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__SetFocus__", text2);
		}
	}
}
