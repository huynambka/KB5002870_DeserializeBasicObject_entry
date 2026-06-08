using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProfileQueryUsers : QueryResultBase
{
	internal const int profileStyleSheetID = 42;

	private const string strNewButton = "btnNew";

	private const string strViewList = "ddlView";

	private const string strDeleteButton = "btnDelete";

	internal const string strCheckboxName = "cbCheckedUsers";

	private const string strToggleboxName = "cbToggleUsers";

	internal const string m_csHiddenDeleteConfirmed = "__ParamDelC__";

	internal const string m_csHiddenDeleteProfileRef = "__ParamDelP__";

	internal const string m_csHiddenManagePersonalSiteRef = "__ParamMngPS__";

	internal const string m_csHiddenAddPersonalSiteOwnersRef = "__ParamAddPSOwners__";

	private const string strSubtypesList = "subtypesList";

	private const string strParameterGuid = "guid";

	private const string strImageCheckAll = "checkall.gif";

	private const string strImageCheckNone = "unchecka.gif";

	private const string strImageNew = "newitem.gif";

	private const string strImageDelete = "delitem.gif";

	private const string strImageEdit = "edititem.gif";

	private const string strImageECB = "editicon.gif";

	internal const string strRestartNumberingAndSubmit = "RestartNumberingAndSubmit";

	private const string m_csRestartPagingEvent = "Go";

	private const string strViewChooserActive = "Active";

	private const string strViewChooserMarkDeleted = "MarkDeleted";

	private ProfileType m_propProfileType;

	private ProfileSubtype m_subtypeSelection;

	private ICollection m_SubtypeCollection;

	private TextBoxLoc txtStartsWith;

	private int m_nTotalMatches;

	internal HtmlMenu mnu;

	internal bool m_bShowActive = true;

	internal static readonly Guid FilterOnlyLocalUsersKillSwitch = new Guid("f928fdec-ce0e-403f-acf7-c54687d7def9");

	public int TotalMatches => m_nTotalMatches;

	internal bool bShowActive
	{
		get
		{
			return m_bShowActive;
		}
		set
		{
			m_bShowActive = value;
		}
	}

	internal TextBoxLoc StartsWith
	{
		get
		{
			if (txtStartsWith == null)
			{
				txtStartsWith = (TextBoxLoc)((Control)(object)this).Page.FindControl("txtSearch");
			}
			return txtStartsWith;
		}
		set
		{
			txtStartsWith = value;
		}
	}

	public ProfileQueryUsers()
	{
		m_propProfileType = ProfileType.User;
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType");
		if (value == "Organization")
		{
			m_propProfileType = ProfileType.Organization;
		}
		_FillSubtypeCollection();
		((QueryResultBase)this).HasOwnQueryContext = true;
		((DataResultBase)this).SupportSortBy = false;
		((DataResultBase)this).SupportActionsMenu = true;
		((DataResultBase)this).SupportItemIcon = false;
		((DataResultBase)this).IncludeManagementControls = true;
		if (m_propProfileType == ProfileType.Organization)
		{
			((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)3539) + "; ";
			((DataResultBase)this).ColumnURIs = "PreferredName";
			((DataResultBase)this).ColumnWidths = "100%";
			((DataResultBase)this).ColumnNumberForEachItem = 1;
		}
		else
		{
			((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)1851) + "; " + StringResourceManager.GetString((LocStringId)1853) + "; " + StringResourceManager.GetString((LocStringId)1852) + "; ";
			((DataResultBase)this).ColumnURIs = "NTName, PreferredName, Email";
			((DataResultBase)this).ColumnWidths = "33%, 33%, 33%";
			((DataResultBase)this).ColumnNumberForEachItem = 3;
		}
		((DataResultBase)this).FixLayout = false;
		((DataResultBase)this).RowNumberForEachItem = 1;
		((DataResultBase)this).OpenNewWindowForMatchingItems = false;
		((DataResultBase)this).AdvancedPagingControlMode = 3;
		((Part)(object)this).ChromeType = PartChromeType.None;
		((DataResultBase)this).ResultListID = "ViewProfiles";
		((DataResultBase)this).IsAdminContextOnly = true;
		((DataResultBase)this).ImageColumnStyleOverride = "style=\"padding-top:0px;padding-bottom:0px\"";
		((DataResultBase)this).m_bSupportTrimMatchingItemsToStart = true;
		((DataResultBase)this).SupportItemIcon = true;
		((DataResultBase)this).IsItemIconClickable = false;
		((DataResultBase)this).IconColumnWidth = "47px";
		((DataResultBase)this).SpacingStyleSheetID = 42;
		((DataResultBase)this).LocIdForNoResults = (LocStringId)1856;
		((DataResultBase)this).UseAlternatingColors = true;
		if (m_SubtypeCollection == null)
		{
			return;
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileSubtypeType");
		foreach (ProfileSubtype item in m_SubtypeCollection)
		{
			if (string.IsNullOrEmpty(value2) || item.Name.Equals(value2))
			{
				m_subtypeSelection = item;
				break;
			}
		}
	}

	internal override void PreRenderManagementControl()
	{
		if (!((SPPersistedObject)(object)ProfileAdminPage.CurrentApplicationProxy == (SPPersistedObject)null))
		{
			string text = "User";
			if (m_propProfileType == ProfileType.Organization)
			{
				text = "Organization";
			}
			string text2 = SPHttpUtility.UrlKeyValueEncode("ProfileType", text);
			if (!ProfileAdminPage.IsTenantAdmin)
			{
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
				text2 = text2 + "&" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
			}
			ToolBarButton toolBarButton = new ToolBarButton();
			ToolBarButton toolBarButton2 = new ToolBarButton();
			toolBarButton.ID = "btnNew";
			toolBarButton.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "newitem.gif");
			toolBarButton.AllowScriptInUrl = true;
			toolBarButton.NavigateUrl = "javascript:NewProfile();";
			if (m_propProfileType == ProfileType.Organization)
			{
				toolBarButton.NavigateUrl = "javascript:NewOrgProfile();";
			}
			toolBarButton.Text = StringResourceManager.GetString((LocStringId)1841);
			toolBarButton.AccessKey = StringResourceManager.GetString((LocStringId)1859);
			toolBarButton2.ID = "btnDelete";
			toolBarButton2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "delitem.gif");
			toolBarButton2.AllowScriptInUrl = true;
			toolBarButton2.NavigateUrl = "javascript:DeleteProfileMultiple()";
			toolBarButton2.Text = StringResourceManager.GetString((LocStringId)1848);
			toolBarButton2.AccessKey = StringResourceManager.GetString((LocStringId)1860);
			string text3 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ConsoleView");
			if (string.IsNullOrEmpty(text3))
			{
				text3 = "Active";
			}
			ToolBarDropDownList toolBarDropDownList = new ToolBarDropDownList();
			toolBarDropDownList.ID = "ddlView";
			toolBarDropDownList.Text = StringResourceManager.GetString((LocStringId)7331);
			toolBarDropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)7335), "Active"));
			toolBarDropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)7337), "MarkDeleted"));
			string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileSubtypeType");
			string text4 = ((value2 != null) ? ("&" + SPHttpUtility.UrlKeyValueEncode("ProfileSubtypeType") + "=" + SPHttpUtility.UrlKeyValueEncode(value2)) : "");
			toolBarDropDownList.ClientOnChangeScript = "javascript:MSOWebPartPage_SetWindowLocation('ProfMngr.aspx?" + text2 + text4 + "&ConsoleView=' + this.value);return false;";
			ToolBarButton toolBarButton3 = new ToolBarButton();
			toolBarButton3.Text = StringResourceManager.GetString((LocStringId)3707);
			toolBarButton3.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "modifyview.gif");
			toolBarButton3.NavigateUrl = "ManageSubtypes.aspx?" + text2;
			toolBarButton3.AccessKey = StringResourceManager.GetString((LocStringId)3536);
			ToolBarDropDownList toolBarDropDownList2 = new ToolBarDropDownList();
			toolBarDropDownList2.ID = "subtypesList";
			toolBarDropDownList2.Text = StringResourceManager.GetString((LocStringId)1842);
			_FillSubtypesDropDownList(toolBarDropDownList2);
			string text5 = ((text3 != null) ? ("&" + SPHttpUtility.UrlKeyValueEncode("ConsoleView") + "=" + SPHttpUtility.UrlKeyValueEncode(text3)) : "");
			toolBarDropDownList2.ClientOnChangeScript = "javascript:window.location.href='ProfMngr.aspx?" + text2 + text5 + "&" + SPHttpUtility.UrlKeyValueEncode("ProfileSubtypeType") + "=' + encodeURIComponent(this.value);return false;";
			toolBarDropDownList.SelectedValue = text3;
			((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton);
			((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(new ToolBarSeparator());
			((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton2);
			((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(new ToolBarSeparator());
			if (m_propProfileType == ProfileType.User)
			{
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarDropDownList);
				((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(new ToolBarSeparator());
			}
			((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton3);
			((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(new ToolBarSeparator());
			((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarDropDownList2);
		}
	}

	protected override void CreateActionMenusTemplates()
	{
		if (((DataResultBase)this).SupportActionsMenu && !((SPPersistedObject)(object)ProfileAdminPage.CurrentApplicationProxy == (SPPersistedObject)null))
		{
			mnu = new HtmlMenu();
			((Control)(object)this).Controls.Add(mnu);
			mnu.ID = "EditECB";
			mnu.AccessKey = StringResourceManager.GetString((LocStringId)1861);
			HtmlMenuItem htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "edititem.gif");
			htmlMenuItem.ID = "Edit";
			if (m_propProfileType == ProfileType.User)
			{
				htmlMenuItem.ScriptFunc = "EditProfile";
				htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)1815);
			}
			else
			{
				htmlMenuItem.ScriptFunc = "EditOrgProfile";
				htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)1816);
			}
			htmlMenuItem.Parameters = "guid";
			HtmlMenuItem htmlMenuItem2 = new HtmlMenuItem();
			htmlMenuItem2.ImageURL = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "delitem.gif");
			htmlMenuItem2.ID = "Delete";
			htmlMenuItem2.ScriptFunc = "DeleteProfile";
			htmlMenuItem2.Parameters = "guid";
			htmlMenuItem2.Text = StringResourceManager.GetString((LocStringId)1817);
			mnu.MenuItems.Add(htmlMenuItem);
			mnu.MenuItems.Add(htmlMenuItem2);
			if (m_propProfileType == ProfileType.User && !PeopleSetup.OnlyBasicFeaturesInstalled())
			{
				HtmlMenuItem htmlMenuItem3 = new HtmlMenuItem();
				htmlMenuItem3.ID = "ManagePersonalSite";
				htmlMenuItem3.ScriptFunc = "ManagePersonalSite";
				htmlMenuItem3.Parameters = "guid";
				htmlMenuItem3.Text = StringResourceManager.GetString((LocStringId)1818);
				mnu.MenuItems.Add(htmlMenuItem3);
				HtmlMenuItem htmlMenuItem4 = new HtmlMenuItem();
				htmlMenuItem4.ID = "AddPersonalSiteOwners";
				htmlMenuItem4.ScriptFunc = "AddPersonalSiteOwners";
				htmlMenuItem4.Parameters = "guid";
				htmlMenuItem4.Text = StringResourceManager.GetString((LocStringId)878);
				mnu.MenuItems.Add(htmlMenuItem4);
			}
		}
	}

	protected override string GenerateMenuButtonHtmlForItem(DataRow oneDataRow, int iRow, string strHtmlInECB)
	{
		string empty = string.Empty;
		empty = ((m_propProfileType != ProfileType.Organization) ? oneDataRow["UserID"].ToString() : oneDataRow["OrgID"].ToString());
		HtmlMenuButton htmlMenuButton = new HtmlMenuButton();
		htmlMenuButton.ID = ((DataResultBase)this).PrefixPartSpecificID(empty);
		htmlMenuButton.ItemID = empty;
		htmlMenuButton.UseWSSMenu = true;
		htmlMenuButton.DisplayHtml = strHtmlInECB;
		htmlMenuButton.MenuID = mnu.ClientID;
		htmlMenuButton.Parameters.Add("guid", empty);
		return htmlMenuButton.RenderAsHtml();
	}

	internal override string GenerateHtmlResultHeaderForItemIcon()
	{
		if (m_nTotalMatches > 0)
		{
			string text = SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "unchecka.gif")));
			return "<a href=\"javascript:Toggle();\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1862)) + "\"><img name=\"" + HttpEncodingUtility.HtmlAttributeEncode("cbToggleUsers") + "\" border=0 id=\"" + HttpEncodingUtility.HtmlAttributeEncode("cbToggleUsers") + "\"  alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1862)) + "\"  src=\"" + text + "\"></a>";
		}
		return string.Empty;
	}

	protected override string GenerateHtmlForItemIcon(DataRow oneDataRow, int iIndexOfItemInDataSet, int iIndexOfItemInGroup, string strElemIDPrefix)
	{
		string empty = string.Empty;
		string attributeToEncode = string.Empty;
		if (m_propProfileType == ProfileType.Organization)
		{
			empty = (string)oneDataRow["PreferredName"];
			if (oneDataRow["OrgID"] != DBNull.Value && oneDataRow["OrgID"] != null)
			{
				attributeToEncode = oneDataRow["OrgID"].ToString();
			}
		}
		else
		{
			empty = ((oneDataRow["PreferredName"] == DBNull.Value || oneDataRow["PreferredName"] == null) ? ((string)oneDataRow["NTName"]) : ((string)oneDataRow["PreferredName"]));
			if (oneDataRow["UserID"] != DBNull.Value && oneDataRow["UserID"] != null)
			{
				attributeToEncode = oneDataRow["UserID"].ToString();
			}
		}
		return "<input type=checkbox name=\"" + HttpEncodingUtility.HtmlAttributeEncode("cbCheckedUsers") + "\" value=\"" + HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode) + "," + HttpEncodingUtility.HtmlAttributeEncode(empty) + "\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1863), new object[1] { empty })) + "\" onclick=\"ClearToggle();\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode("cbCheckedUsers") + "\">";
	}

	protected override int GetTotalMatchingItemNum()
	{
		return m_nTotalMatches;
	}

	protected override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		DataSet dataSet = new DataSet();
		if ((SPPersistedObject)(object)ProfileAdminPage.CurrentApplicationProxy == (SPPersistedObject)null || StartsWith == null)
		{
			return dataSet;
		}
		if (string.IsNullOrEmpty(StartsWith.Text))
		{
			HttpRequest request = HttpContext.Current.Request;
			if (!((Control)(object)this).Page.IsPostBack && SPRequestParameterUtility.GetValue<string>(request, "q") != null)
			{
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__SetAction__", strJS_SetFormAction());
				StartsWith.Text = SPRequestParameterUtility.GetValue<string>(request, "q");
			}
		}
		int nSubtypeId = -1;
		if (m_subtypeSelection != null)
		{
			nSubtypeId = m_subtypeSelection.SubtypeID;
		}
		ProfileSearchFlags sFlags = ((m_propProfileType == ProfileType.User) ? ProfileSearchFlags.User : ProfileSearchFlags.Organization);
		string[] searchPatterns = StartsWith.Text.Split(' ');
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		bool? bDeleted = null;
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ConsoleView");
		if (!string.IsNullOrEmpty(value))
		{
			bDeleted = value.Equals("MarkDeleted");
		}
		ProfileBase[] array = ProfileSearchManager.GetProfileSearchManager(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId).Search(searchPatterns, sFlags, nSubtypeId, bDeleted);
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("NTName", typeof(string));
		dataTable.Columns.Add("PreferredName", typeof(string));
		dataTable.Columns.Add("Email", typeof(string));
		dataTable.Columns.Add("UserID", typeof(Guid));
		dataTable.Columns.Add("OrgID", typeof(Guid));
		checked
		{
			if (array != null)
			{
				int num = 0;
				ProfileBase[] array2 = array;
				foreach (ProfileBase profileBase in array2)
				{
					if (num < startRowIndex || num >= endRowIndex - 1)
					{
						continue;
					}
					if (m_propProfileType == ProfileType.User)
					{
						UserProfile userProfile = profileBase as UserProfile;
						DataRow dataRow = dataTable.NewRow();
						dataRow["UserID"] = userProfile.ID;
						if (userProfile["AccountName"] != null)
						{
							dataRow["NTName"] = userProfile["AccountName"].Value;
						}
						if (userProfile["PreferredName"] != null)
						{
							dataRow["PreferredName"] = userProfile["PreferredName"].Value;
						}
						if (userProfile["WorkEmail"] != null)
						{
							dataRow["Email"] = userProfile["WorkEmail"].Value;
						}
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						DataRow dataRow2 = dataTable.NewRow();
						OrganizationProfile organizationProfile = profileBase as OrganizationProfile;
						dataRow2["OrgID"] = organizationProfile.ID;
						if (organizationProfile["PreferredName"] != null)
						{
							dataRow2["PreferredName"] = organizationProfile["PreferredName"].Value;
						}
						dataTable.Rows.Add(dataRow2);
					}
					num++;
				}
			}
			dataSet.Tables.Add(dataTable);
			m_nTotalMatches = dataTable.Rows.Count;
			return dataSet;
		}
	}

	private string strJS_RestartNumberingAndSubmit()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n\t\t\t\t\tfunction RestartNumberingAndSubmit()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tClearActions();\r\n\t\t\t\t\t\tdocument.forms[0]." + ((DataResultBase)this).m_strWhoFiredEventHiddenCtrlName + ".value = 'Go';\r\n\t\t\t\t\t\tdocument.forms[0].submit();\r\n\t\t\t\t\t}\r\n\t\t\t");
		return stringBuilder.ToString();
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		if (!((SPPersistedObject)(object)ProfileAdminPage.CurrentApplicationProxy == (SPPersistedObject)null) && StartsWith != null)
		{
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__ParamMngPS__", "");
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__ParamDelP__", "");
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__ParamDelC__", "");
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__ParamAddPSOwners__", "");
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__ProfileScript__", strScriptGen());
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__RestartNumberingAndSubmit__", strJS_RestartNumberingAndSubmit());
			((QueryResultBase)this).OnPreRender(sender, e);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__SetProfileFocus__", strJS_SetFocus());
		}
	}

	public override void CreateCustomMenu()
	{
		string text = "EditProfile";
		string text2 = null;
		string text3 = null;
		if (m_propProfileType == ProfileType.Organization)
		{
			text = "EditOrgProfile";
			text2 = StringResourceManager.GetString((LocStringId)1816);
			text3 = string.Empty;
		}
		else
		{
			text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)1815));
			text3 = "\r\n  CAMOpt(menu, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)1818)) + "', 'ManagePersonalSite();');";
			text3 = text3 + " CAMOpt(menu, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)878)) + "', 'AddPersonalSiteOwners();');";
		}
		((QueryResultBase)this).CreateCustomMenu();
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__CustomMenu__", "\r\nfunction Custom_AddListMenuItems(menu, ctx)\r\n{\r\n  CAMOpt(menu, '" + text2 + "', '" + text + "();', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "edititem.gif")) + "');\r\n  CAMOpt(menu, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)1817)) + "', 'DeleteProfile();', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "delitem.gif")) + "');" + text3 + "\r\n\r\n  return true;\r\n}\r\n");
	}

	private void _FillSubtypesDropDownList(ToolBarDropDownList drpSubtypesSelector)
	{
		drpSubtypesSelector.Items.Clear();
		if (m_SubtypeCollection == null)
		{
			_FillSubtypeCollection();
		}
		if (m_SubtypeCollection == null)
		{
			return;
		}
		foreach (ProfileSubtype item in m_SubtypeCollection)
		{
			drpSubtypesSelector.Items.Add(new ListItem(item.DisplayName, item.Name));
			if (m_subtypeSelection == null)
			{
				m_subtypeSelection = item;
			}
		}
		if (m_subtypeSelection != null)
		{
			drpSubtypesSelector.SelectedValue = m_subtypeSelection.Name;
		}
	}

	private void _FillSubtypeCollection()
	{
		if (!((SPPersistedObject)(object)ProfileAdminPage.CurrentApplicationProxy == (SPPersistedObject)null))
		{
			UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
			ProfileSubtypeManager profileSubtypeManager = ProfileSubtypeManager.Get(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
			if (profileSubtypeManager != null)
			{
				m_SubtypeCollection = profileSubtypeManager.GetSubtypesForProfileType(m_propProfileType);
			}
		}
	}

	private string strJS_SetFormAction()
	{
		return "\ndocument.forms[0].action = 'ProfMngr.aspx';\n";
	}

	private string strJS_SetFocus()
	{
		string text = SPRequestParameterUtility.TryGetValueCheckType<Guid>(HttpContext.Current.Request, "guid");
		if (text == null)
		{
			return string.Empty;
		}
		string empty = string.Empty;
		empty = ((!string.IsNullOrEmpty(text)) ? ((DataResultBase)this).PrefixPartSpecificID(text) : (((Control)(object)this).ID + ":btnNew"));
		return "\nobj=document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(empty) + "');\nif (obj!=null) obj.focus();";
	}

	private string strScriptGen()
	{
		string text = SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "checkall.gif")));
		string text2 = SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "unchecka.gif")));
		string text3 = string.Empty;
		if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ConsoleView") != null)
		{
			text3 = "&" + SPHttpUtility.UrlKeyValueEncode("ConsoleView", SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ConsoleView"));
		}
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
		string text4 = "User";
		if (m_propProfileType == ProfileType.Organization)
		{
			text4 = "Organization";
		}
		string text5 = "&" + SPHttpUtility.UrlKeyValueEncode("ProfileType", text4);
		if (!string.IsNullOrEmpty(value))
		{
			text5 = text5 + "&" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileSubtypeType");
		if (!string.IsNullOrEmpty(value2))
		{
			text5 = text5 + "&" + SPHttpUtility.UrlKeyValueEncode("ProfileSubtypeType", value2);
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n\t\t\t\t\tfunction ClearToggle()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tcbToggle = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("cbToggleUsers") + "');\r\n\t\t\t\t\t\tcbToggle.src = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "';\r\n\t\t\t\t\t}\r\n\r\n\t\t\t\t\tfunction Toggle()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tcbToggle = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("cbToggleUsers") + "');\r\n\t\t\t\t\t\tif (cbToggle.src.indexOf('" + SPHttpUtility.EcmaScriptStringLiteralEncode("unchecka.gif") + "') >= 0) {\r\n\t\t\t\t\t\t\tcbToggle.src = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "';\r\n\t\t\t\t\t\t\tSetAll(true);\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse {\r\n\t\t\t\t\t\t\tcbToggle.src = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "';\r\n\t\t\t\t\t\t\tSetAll(false);\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\r\n\t\t\t\t\t\r\n\t\t\t\t\tfunction SetAll(bToggle)\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tcbAll = document.forms[0]." + SPHttpUtility.NoEncode("cbCheckedUsers") + ";\r\n\t\t\t\t\t\tif (!cbAll)\r\n\t\t\t\t\t\t\treturn;\r\n\r\n\t\t\t\t\t\tif (!cbAll.length) {\r\n\t\t\t\t\t\t\tcbAll.checked = bToggle;\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse {\r\n\t\t\t\t\t\t\tfor (i = 0; i < cbAll.length; i++) {\r\n\t\t\t\t\t\t\t\tcbAll[i].checked = bToggle;\r\n\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\r\n\r\n\t\t\t\t\tfunction ClearActions()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__ParamDelC__") + ".value = \"\";\r\n\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__ParamDelP__") + ".value = \"\";\r\n\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__ParamMngPS__") + ".value = \"\";\r\n\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__ParamAddPSOwners__") + ".value = \"\";\r\n\t\t\t\t\t}\r\n\r\n\t\t\t\t\tfunction DeleteProfileMultiple()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tClearActions();\r\n\t\t\t\t\t\tcbAll = document.forms[0]." + SPHttpUtility.NoEncode("cbCheckedUsers") + ";\r\n\t\t\t\t\t\tif (cbAll == null) {\r\n\t\t\t\t\t\t\treturn;\r\n\t\t\t\t\t\t}\r\n\r\n\t\t\t\t\t\tvar count = 0;\r\n\t\t\t\t\t\tvar acct = \"\";\r\n\t\t\t\t\t\tvar guid = \"\";\r\n\t\t\t\t\t\tvar max = 0;\r\n\r\n\t\t\t\t\t\tif (!cbAll.length) {\r\n\t\t\t\t\t\t\tchkbox = cbAll;\r\n\t\t\t\t\t\t\tif ((chkbox != null) && (chkbox.checked)) {\r\n\t\t\t\t\t\t\t\tacct = chkbox.value.substring(chkbox.value.indexOf(\",\") + 1, chkbox.value.length);\r\n\t\t\t\t\t\t\t\tguid = chkbox.value.substring(0, chkbox.value.indexOf(\",\"));\r\n\t\t\t\t\t\t\t\tcount++;\r\n\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse \r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tmax = cbAll.length;\r\n\t\t\t\t\t\t\tfor (var idx = 0; idx < max; idx++) {\r\n\t\t\t\t\t\t\t\tchkbox = cbAll[idx];\r\n\t\t\t\t\t\t\t\tif ((chkbox != null) && (chkbox.checked)) {\r\n\t\t\t\t\t\t\t\t\tacct = chkbox.value.substring(chkbox.value.indexOf(\",\") + 1, chkbox.value.length);\r\n\t\t\t\t\t\t\t\t\tguid = chkbox.value.substring(0, chkbox.value.indexOf(\",\"));\r\n\t\t\t\t\t\t\t\t\tcount++;\r\n\t\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t}\r\n\r\n\t\t\t\t\t\tstrMessageMultiple = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)1847)) + "\";\r\n\t\t\t\t\t\t\r\n\t\t\t\t\t\tif (count == 0) \r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\treturn;\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse if (count == 1)\r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tstrMessage = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)1843)) + "\";\r\n\t\t\t\t\t\t\tif (confirm(strMessage.replace('{0}', acct)))\r\n\t\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__ParamDelP__") + ".value = guid;\r\n\t\t\t\t\t\t\t\tdocument.forms[0].submit();\r\n\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse if (confirm(strMessageMultiple.replace('{0}', count)))\r\n\t\t\t\t\t\t{\t\t\t\t\r\n\t\t\t\t\t\t\tfor (var idx = 0; idx < max; idx++) {\r\n\t\t\t\t\t\t\t\tvar cb = cbAll[idx];\r\n\t\t\t\t\t\t\t\tcb.value = cb.value.substring(0, cb.value.indexOf(\",\"));\r\n\t\t\t\t\t\t\t}\t\t\t\r\n\t\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__ParamDelC__") + ".value = \"1\";\r\n\t\t\t\t\t\t\tdocument.forms[0].submit();\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\t\r\n\t\t\t\t\tfunction NewProfile()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\ttry {\r\n\t\t\t\t\t\t\tdocument.location.href = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "ProfNew.aspx"))) + "?q=\" + encodeURIComponent(document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StartsWith.ClientID) + "').value) + \"" + text5 + "\";\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\tcatch (e) {\r\n\t\t\t\t\t\t\tdocument.location.href = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "ProfNew.aspx"))) + "?q=\" + escape(document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StartsWith.ClientID) + "').value) + \"" + text5 + "\";\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\t\r\n\t\t\t\t\tfunction EditProfile()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\ttry {\r\n\t\t\t\t\t\t\tdocument.location.href = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "ProfAdminEdit.aspx"))) + "?guid=\" + currentItemID + \"&q=\" + encodeURIComponent(document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StartsWith.ClientID) + "').value) + \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + text5 + "\";\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\tcatch (e) {\r\n\t\t\t\t\t\t\tdocument.location.href = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "ProfAdminEdit.aspx"))) + "?guid=\" + currentItemID + \"&q=\" + escape(document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StartsWith.ClientID) + "').value) + \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + text5 + "\";\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\t\r\n\t\t\t\t\tfunction NewOrgProfile()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\ttry {\r\n\t\t\t\t\t\t\tdocument.location.href = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "OrgNew.aspx"))) + "?q=\" + encodeURIComponent(document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StartsWith.ClientID) + "').value) + \"" + text5 + "\";\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\tcatch (e) {\r\n\t\t\t\t\t\t\tdocument.location.href = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "OrgNew.aspx"))) + "?q=\" + escape(document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StartsWith.ClientID) + "').value) + \"" + text5 + "\";\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\t\r\n\t\t\t\t\tfunction EditOrgProfile()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\ttry {\r\n\t\t\t\t\t\t\tdocument.location.href = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "OrgAdminEdit.aspx"))) + "?guid=\" + currentItemID + \"&q=\" + encodeURIComponent(document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StartsWith.ClientID) + "').value) + \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + text5 + "\";\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\tcatch (e) {\r\n\t\t\t\t\t\t\tdocument.location.href = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "OrgAdminEdit.aspx"))) + "?guid=\" + currentItemID + \"&q=\" + escape(document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StartsWith.ClientID) + "').value) + \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + text5 + "\";\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\t\r\n\t\t\t\t\tfunction ManagePersonalSite()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tClearActions();\r\n\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__ParamMngPS__") + ".value = currentItemID;\r\n\t\t\t\t\t\tdocument.forms[0].submit();\r\n\t\t\t\t\t}\r\n\t\t\t\t\tfunction AddPersonalSiteOwners()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tClearActions();\r\n\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__ParamAddPSOwners__") + ".value = currentItemID;\r\n\t\t\t\t\t\tdocument.forms[0].submit();\r\n\t\t\t\t\t}\r\n\t\t\t\t\tfunction DeleteProfile()\r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tClearActions();\r\n\t\t\t\t\t\tvar acct = GetUserName(currentItemID);\r\n\t\t\t\t\t\tstrMessage = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)1843)) + "\";\r\n\t\t\t\t\t\tif (confirm(strMessage.replace('{0}', acct)))\r\n\t\t\t\t\t\t{\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\tdocument.forms[0]." + SPHttpUtility.NoEncode("__ParamDelP__") + ".value = currentItemID;\r\n\t\t\t\t\t\t\tdocument.forms[0].submit();\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\t\t\r\n\t\t\t\t\tfunction GetUserName(Profile) \r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tcbAll = document.forms[0]." + SPHttpUtility.NoEncode("cbCheckedUsers") + ";\r\n\t\t\t\t\t\tif (cbAll == null) {\r\n\t\t\t\t\t\t\treturn '';\r\n\t\t\t\t\t\t}\r\n\r\n\t\t\t\t\t\tif (!cbAll.length) {\r\n\t\t\t\t\t\t\tacct = cbAll.value.substring(cbAll.value.indexOf(\",\") + 1, cbAll.value.length);\r\n\t\t\t\t\t\t\tguid = cbAll.value.substring(0, cbAll.value.indexOf(\",\"));\r\n\t\t\t\t\t\t\tif (guid == Profile) {\r\n\t\t\t\t\t\t\t\treturn acct;\r\n\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\telse \r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tfor (var idx = 0; idx < cbAll.length; idx++) {\r\n\t\t\t\t\t\t\t\tchkbox = cbAll[idx];\r\n\t\t\t\t\t\t\t\tif (chkbox != null) {\r\n\t\t\t\t\t\t\t\t\tacct = chkbox.value.substring(chkbox.value.indexOf(\",\") + 1, chkbox.value.length);\r\n\t\t\t\t\t\t\t\t\tguid = chkbox.value.substring(0, chkbox.value.indexOf(\",\"));\r\n\t\t\t\t\t\t\t\t\tif (guid == Profile) {\r\n\t\t\t\t\t\t\t\t\t\treturn acct;\r\n\t\t\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t\t}\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t\treturn '';\r\n\t\t\t\t\t}\r\n\t\t\t");
		return stringBuilder.ToString();
	}
}
