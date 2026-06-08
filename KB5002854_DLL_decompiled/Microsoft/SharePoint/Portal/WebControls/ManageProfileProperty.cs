using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.ADImport;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ManageProfileProperty : QueryResultBase
{
	public const string strFocusOn = "FocusOn";

	public const string strSectionPrefix = "Section_";

	public const string ID_ActionProp = "__ActionProp__";

	public const string ID_ActionIsSection = "__IsSection__";

	public const string ID_Action = "__Action__";

	public const string ID_MoveFocus = "__Move__";

	public const string Action_Delete = "Delete";

	public const string Action_Edit = "Edit";

	public const string Action_MoveUp = "MoveUp";

	public const string Action_MoveDown = "MoveDown";

	internal const string strCheckImage = "Check.gif";

	internal const string strBlankImage = "blank16.gif";

	internal const string strMoveUpImage = "MoveUp.gif";

	internal const string strMoveDownImage = "MoveDown.gif";

	internal const string strEditImage = "edit.gif";

	internal const string strDeleteImage = "delete.gif";

	internal const string strECBIcon = "editicon.gif";

	internal const string strMenuID = "PropEditMenu";

	private const string strSubtypesList = "subtypesList";

	internal const string ID_BtnNew = "BtnNew";

	internal const string strJSFunc_Process = "ProcessProperty";

	internal const string ID_ConfirmPropDelete = "txtPropDelMsg";

	internal const string ID_ConfirmSectionDelete = "txtSecDelMsg";

	internal const int nCol_DisplayName = 0;

	internal const int nCol_Row = 1;

	internal const int nCol_Type = 2;

	internal const int nCol_PropMap = 3;

	internal const int nCol_IsMultivalue = 4;

	internal const int nCol_IsAlias = 5;

	internal const int nCol_IsSection = 6;

	internal const int nCol_IsSystem = 7;

	internal const int nCol_Name = 8;

	internal const int MaxColsRetrieved = 9;

	internal HtmlMenu Menu;

	internal int RowCount;

	private ProfileType m_propProfileType;

	private ProfileSubtype m_subtypeSelection;

	private ICollection m_SubtypeCollection;

	private ArrayList m_PropertyMappings;

	private ArrayList m_ADImportPropertyMappings;

	public static string GeneratePropCtlID(string Name, bool fIsSection)
	{
		return "SPSQRB_" + (fIsSection ? "Section_" : "_") + Name;
	}

	public ManageProfileProperty()
	{
		Menu = null;
		((DataResultBase)this).OnlyShowUpUnderPortalSite = true;
		((DataResultBase)this).IsAdminContextOnly = true;
		RowCount = 0;
		((QueryResultBase)this).HasOwnQueryContext = true;
		((DataResultBase)this).SupportActionsMenu = true;
		((DataResultBase)this).SupportGroupBy = false;
		((DataResultBase)this).SupportSortBy = false;
		((DataResultBase)this).SupportItemIcon = false;
		((DataResultBase)this).SupportQueryTime = false;
		((DataResultBase)this).IncludeManagementControls = true;
		((DataResultBase)this).ColumnNumberForEachItem = 6;
		((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)3709) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)3710) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)3712) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)3714) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)3716) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)3718);
		((DataResultBase)this).ColumnWidths = "25%;13%;17%;25%;10%;10%";
		((DataResultBase)this).FixLayout = false;
		((DataResultBase)this).ColumnURIs = string.Copy(((DataResultBase)this).ColumnDisplayNames);
		((DataResultBase)this).AdvancedPagingControlMode = 2;
		((Part)(object)this).ChromeType = PartChromeType.None;
		((DataResultBase)this).ResultListID = "ViewProperties";
		m_propProfileType = ProfileType.User;
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType");
		if (value == "Organization")
		{
			m_propProfileType = ProfileType.Organization;
		}
		_FillSubtypeCollection();
		string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileSubtypeType");
		if (value2 != null && value2.Length > 0 && m_SubtypeCollection != null)
		{
			foreach (ProfileSubtype item in m_SubtypeCollection)
			{
				if (item.Name.Equals(value2))
				{
					m_subtypeSelection = item;
					break;
				}
			}
		}
		((DataResultBase)this).UseAlternatingColors = true;
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "_CONFIRMDELETE__", js_ProcessProperty());
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "txtPropDelMsg", StringResourceManager.GetString((LocStringId)3553));
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "txtSecDelMsg", StringResourceManager.GetString((LocStringId)3554));
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__ActionProp__", "");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__IsSection__", "");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__Action__", "");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__Move__", "");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__AudienceFocus__", js_SetFocus());
		((QueryResultBase)this).OnPreRender(sender, e);
	}

	private void _FillSubtypeCollection()
	{
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		ProfileSubtypeManager profileSubtypeManager = ProfileSubtypeManager.Get(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
		if (profileSubtypeManager != null)
		{
			m_SubtypeCollection = profileSubtypeManager.GetSubtypesForProfileType(m_propProfileType);
		}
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
		}
		if (m_subtypeSelection != null)
		{
			drpSubtypesSelector.SelectedValue = m_subtypeSelection.Name;
		}
		else
		{
			drpSubtypesSelector.SelectedIndex = 0;
		}
	}

	private void _FillNewDataRow(ref DataRow dr, ProfileSubtypeProperty p, UserProfileConfigManager upcm)
	{
		PropertyDataTypeCollection propertyDataTypes = upcm.GetPropertyDataTypes();
		dr[8] = p.Name;
		dr[1] = RowCount.ToString(NumberFormatInfo.CurrentInfo);
		dr[0] = (string.IsNullOrEmpty(p.DisplayName) ? p.Name : p.DisplayName);
		dr[2] = (p.IsSection ? StringResourceManager.GetString((LocStringId)3708) : PersonalSpaceGlobal.EmbedLTR(propertyDataTypes[p.CoreProperty.Type].DisplayName));
		dr[3] = string.Empty;
		if (!p.IsSection && p.URI.Equals("urn:schemas-microsoft-com:sharepoint:portal:profile:AccountName"))
		{
			dr[3] = StringResourceManager.GetString((LocStringId)3715);
		}
		else
		{
			dr[3] = (p.IsSection ? "" : _GetFirstMappedAttribute(p.Name));
		}
		dr[4] = p.CoreProperty.IsMultivalued;
		dr[5] = p.IsAlias;
		dr[6] = p.IsSection;
		dr[7] = p.TypeProperty.IsSystem;
	}

	private void _BuildPropertyMappingList()
	{
		m_PropertyMappings = new ArrayList();
		m_ADImportPropertyMappings = new ArrayList();
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			UserProfileConfigManager userProfileConfigManager = new UserProfileConfigManager(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
			ConnectionManager connectionManager = userProfileConfigManager.ConnectionManager;
			foreach (Connection item in connectionManager)
			{
				PropertyMapCollection propertyMapping = item.PropertyMapping;
				if (propertyMapping != null)
				{
					m_PropertyMappings.Add(propertyMapping);
				}
				else if (item is ActiveDirectoryImportConnection activeDirectoryImportConnection)
				{
					UserProfileADImportPropertyMappingCollection value = activeDirectoryImportConnection.ADImportPropertyMappings();
					m_ADImportPropertyMappings.Add(value);
				}
			}
		}
	}

	private string _GetFirstMappedAttribute(string name)
	{
		foreach (UserProfileADImportPropertyMappingCollection aDImportPropertyMapping in m_ADImportPropertyMappings)
		{
			UserProfileADImportPropertyMapping userProfileADImportPropertyMapping = aDImportPropertyMapping[name];
			if (userProfileADImportPropertyMapping != null)
			{
				return userProfileADImportPropertyMapping.ADAttribute;
			}
		}
		foreach (PropertyMapCollection propertyMapping in m_PropertyMappings)
		{
			PropertyMap propertyMap = propertyMapping[name];
			if (propertyMap != null)
			{
				return propertyMap.DataSourcePropertyName;
			}
			List<PropertyMap> exportPropertyMaps = propertyMapping.GetExportPropertyMaps(name);
			if (exportPropertyMaps == null)
			{
				continue;
			}
			using List<PropertyMap>.Enumerator enumerator3 = exportPropertyMaps.GetEnumerator();
			if (enumerator3.MoveNext())
			{
				PropertyMap current = enumerator3.Current;
				return current.DataSourcePropertyName;
			}
		}
		return string.Empty;
	}

	protected override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		_BuildPropertyMappingList();
		DataSet dataSet = new DataSet();
		DataTable dataTable = new DataTable();
		for (int i = 0; i < 9; i = checked(i + 1))
		{
			dataTable.Columns.Add();
		}
		dataSet.Tables.Add(dataTable);
		try
		{
			ProfileSubtype profileSubtype = m_subtypeSelection;
			if (profileSubtype == null && m_SubtypeCollection != null)
			{
				IEnumerator enumerator = m_SubtypeCollection.GetEnumerator();
				if (enumerator != null && enumerator.MoveNext())
				{
					profileSubtype = (ProfileSubtype)enumerator.Current;
				}
			}
			if (profileSubtype != null)
			{
				foreach (ProfileSubtypeProperty item in profileSubtype.PropertiesWithSection)
				{
					if (item.TypeProperty.ProfileType == m_propProfileType)
					{
						_AddPropertyToResults(dataTable, item);
					}
				}
			}
		}
		catch (Exception ex)
		{
			((DataResultBase)this).m_error.AddMessage((ErrorLevel)1, StringResourceManager.GetString((LocStringId)3561));
			ULS.SendTraceTag(929640502u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ManageProfileProperty.IssueQuery: {0}.", ex);
			throw;
		}
		return dataSet;
	}

	private void _AddPropertyToResults(DataTable dt, ProfileSubtypeProperty p)
	{
		if (p.Name == "SPS-MasterAccountName" || p.Name == "SPS-ResourceAccountName")
		{
			return;
		}
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		checked
		{
			using (DS.getRevertedSecurityContextIfUnderWebContext())
			{
				UserProfileConfigManager upcm = new UserProfileConfigManager(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
				DataRow dr = dt.NewRow();
				_FillNewDataRow(ref dr, p, upcm);
				dt.Rows.Add(dr);
				RowCount++;
			}
		}
	}

	protected override int GetTotalMatchingItemNum()
	{
		return RowCount;
	}

	protected override void GenerateHtmlForRowColumn(DataRow oneDataRow, StringBuilder strColumnHtml, int iColumn)
	{
		checked
		{
			switch (iColumn)
			{
			case 0:
			{
				int iRow = Convert.ToInt16(oneDataRow[1], NumberFormatInfo.CurrentInfo);
				SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, GetNameHiddenID(iRow), (string)oneDataRow[8]);
				goto case 2;
			}
			case 2:
			case 3:
			{
				string text = HttpUtility.HtmlEncode((string)oneDataRow[iColumn]);
				if (iColumn == 0 && oneDataRow[6].Equals(bool.TrueString))
				{
					text = "<span class='ms-managesection'>&gt;&nbsp;" + text + "</span>";
				}
				strColumnHtml.Append(text);
				break;
			}
			case 1:
			{
				int num = Convert.ToInt16(oneDataRow[iColumn], NumberFormatInfo.CurrentInfo);
				string text2 = ((Control)(object)this).UniqueID + "_U" + num;
				string text3 = ((Control)(object)this).UniqueID + "_D" + num;
				string text4 = ((Control)(object)this).UniqueID + ((num == 1) ? "_D" : "_U") + (num - 1);
				string text5 = ((Control)(object)this).UniqueID + ((num == RowCount - 2) ? "_U" : "_D") + (num + 1);
				strColumnHtml.Append((num == 0) ? ("<img src=\"" + ResourceFilePath.SharedImageUrl("blank16.gif") + "\" border=0 align=middle alt=\"\">") : ("<a href=\"javascript:ProcessProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(GetNameHiddenID(Convert.ToInt16(oneDataRow[1], NumberFormatInfo.CurrentInfo))) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)oneDataRow[6]) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode("MoveUp") + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "')\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)3516)) + "\" id=" + text2 + "><img src=\"" + HttpEncodingUtility.HtmlAttributeEncode(ResourceFilePath.SharedImageUrl("MoveUp.gif")) + "\" border=0 align=middle alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)3516)) + "\" ></a>"));
				strColumnHtml.Append((num == RowCount - 1) ? ("<img src=\"" + ResourceFilePath.SharedImageUrl("blank16.gif") + "\" border=0 align=middle alt=\"\">") : ("<a href=\"javascript:ProcessProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(GetNameHiddenID(Convert.ToInt16(oneDataRow[1], NumberFormatInfo.CurrentInfo))) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)oneDataRow[6]) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode("MoveDown") + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(text5) + "')\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)3517)) + "\" id=" + text3 + "><img src=\"" + HttpEncodingUtility.HtmlAttributeEncode(ResourceFilePath.SharedImageUrl("MoveDown.gif")) + "\" border=0 align=middle alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)3517)) + "\"></a>"));
				break;
			}
			case 4:
			case 5:
				strColumnHtml.Append(oneDataRow[iColumn].Equals(bool.TrueString) ? ("<img src=\"" + ResourceFilePath.SharedImageUrl("Check.gif") + "\" alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)3518)) + "\" border=0>") : "");
				break;
			}
		}
	}

	protected override void CreateActionMenusTemplates()
	{
		if (((DataResultBase)this).SupportActionsMenu)
		{
			Menu = new HtmlMenu();
			((Control)(object)this).Controls.Add(Menu);
			Menu.ID = "PropEditMenu";
			HtmlMenuItem htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = ResourceFilePath.SharedImageUrl("edit.gif");
			htmlMenuItem.Parameters = "NameID,IsSection,EditAction, MoveFocus";
			htmlMenuItem.ID = "Edit" + ((Control)(object)this).UniqueID;
			htmlMenuItem.TargetURL = "#";
			htmlMenuItem.ScriptFunc = "ProcessProperty";
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)3557);
			Menu.MenuItems.Add(htmlMenuItem);
			htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = ResourceFilePath.SharedImageUrl("delete.gif");
			htmlMenuItem.Parameters = "NameID,IsSection,DeleteAction, MoveFocus";
			htmlMenuItem.ID = "Delete" + ((Control)(object)this).UniqueID;
			htmlMenuItem.TargetURL = "#";
			htmlMenuItem.ScriptFunc = "ProcessProperty";
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)3558);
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
		htmlMenuButton.ID = GeneratePropCtlID((string)row[8], row[6].Equals(bool.TrueString));
		htmlMenuButton.DisplayHtml = strHtmlInECB;
		htmlMenuButton.Text = (string)row[0];
		htmlMenuButton.MenuID = Menu.ClientID;
		htmlMenuButton.Parameters.Add("NameID", GetNameHiddenID(Convert.ToInt16(row[1], NumberFormatInfo.CurrentInfo)));
		htmlMenuButton.Parameters.Add("IsSection", (string)row[6]);
		htmlMenuButton.Parameters.Add("EditAction", "Edit");
		htmlMenuButton.Parameters.Add("DeleteAction", "Delete");
		htmlMenuButton.Parameters.Add("MoveFocus", "");
		if (row[7].Equals(bool.TrueString) || ((string)row[8]).StartsWith("SPS-"))
		{
			htmlMenuButton.DisableItems.Add("Delete" + ((Control)(object)this).UniqueID);
		}
		return htmlMenuButton.RenderAsHtml();
	}

	internal override void PreRenderManagementControl()
	{
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
		string text = "User";
		if (m_propProfileType == ProfileType.Organization)
		{
			text = "Organization";
		}
		string text2 = SPHttpUtility.UrlKeyValueEncode("ProfileType", text) + "&" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
		string text3 = text2;
		if (m_subtypeSelection != null)
		{
			text3 = text3 + "&" + SPHttpUtility.UrlKeyValueEncode("ProfileSubtypeType", m_subtypeSelection.Name);
		}
		ToolBarButton toolBarButton = new ToolBarButton();
		toolBarButton.ID = "BtnNew";
		toolBarButton.Text = StringResourceManager.GetString((LocStringId)3705);
		toolBarButton.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "newitem.gif");
		toolBarButton.NavigateUrl = "EditProperty.aspx?" + text3;
		toolBarButton.AccessKey = StringResourceManager.GetString((LocStringId)3534);
		ToolBarButton toolBarButton2 = new ToolBarButton();
		toolBarButton2.Text = StringResourceManager.GetString((LocStringId)3706);
		toolBarButton2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "newitem.gif");
		toolBarButton2.NavigateUrl = "EditSection.aspx?" + text2;
		toolBarButton2.AccessKey = StringResourceManager.GetString((LocStringId)3535);
		ToolBarButton toolBarButton3 = new ToolBarButton();
		toolBarButton3.Text = StringResourceManager.GetString((LocStringId)3707);
		toolBarButton3.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "modifyview.gif");
		toolBarButton3.NavigateUrl = "ManageSubtypes.aspx?" + text2;
		toolBarButton3.AccessKey = StringResourceManager.GetString((LocStringId)3536);
		ToolBarDropDownList toolBarDropDownList = new ToolBarDropDownList();
		toolBarDropDownList.ID = "subtypesList";
		toolBarDropDownList.Text = StringResourceManager.GetString((LocStringId)3704);
		_FillSubtypesDropDownList(toolBarDropDownList);
		toolBarDropDownList.ClientOnChangeScript = "javascript:window.location.href='MgrProperty.aspx?" + text2 + "&" + SPHttpUtility.UrlKeyValueEncode("ProfileSubtypeType") + "=' + encodeURIComponent(this.value);return false;";
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton);
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(new ToolBarSeparator());
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton2);
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(new ToolBarSeparator());
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton3);
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(new ToolBarSeparator());
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarDropDownList);
		ToolBarCenterSpace toolBarCenterSpace = new ToolBarCenterSpace();
		((DataResultBase)this).AddControlToManagementControl((Control)toolBarCenterSpace);
		Control[] array = ((DataResultBase)this).CreateToolBarButtonForPagingControls();
		((DataResultBase)this).AddControlsToManagementControl(array);
	}

	private string GetNameHiddenID(int iRow)
	{
		return ((Control)(object)this).UniqueID + "_N_" + iRow;
	}

	private string js_ProcessProperty()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n                    function ProcessProperty(NameID, IsSection, Action, MoveFocus)\r\n                    {\r\n                        if (Boolean(window.event) &&\r\n                            Boolean(window.event.srcElement) &&\r\n                            Boolean(window.event.srcElement.disabled))\r\n                        {\r\n                            return;\r\n                        }\r\n                        msgPropDelete = document.getElementById('txtPropDelMsg').value;\r\n                        msgSecDelete = document.getElementById('txtSecDelMsg').value;\r\n                        strPropName = document.getElementById(NameID).value;\r\n                        Msg = (('" + bool.TrueString + "' == IsSection)?msgSecDelete:msgPropDelete);\r\n                        Msg = Msg.replace(/-1-/gi, strPropName); \r\n\r\n                        if (Action != 'Delete' || confirm(Msg))\r\n                        {\r\n                            var theform = document.forms[0];                               \r\n                            document.getElementById('__ActionProp__').value = strPropName;\r\n                            document.getElementById('__IsSection__').value = IsSection;\r\n                            document.getElementById('__Action__').value = Action;\r\n                            document.getElementById('__Move__').value = MoveFocus;\r\n\r\n                            theform.method='POST';\r\n                            theform.submit();\r\n                        }\r\n                    }\r\n            ");
		return stringBuilder.ToString();
	}

	private string js_SetFocus()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "FocusOn");
		if (value == null || value.Trim().Length == 0)
		{
			value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "__Move__", (SPRequestParameterSource)1);
		}
		if (value != null && value.Trim().Length > 0)
		{
			stringBuilder.Append("\r\n                    IDToFocus = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((value == null) ? "" : value) + "';\r\n                    ItemToFocus = document.all.item(IDToFocus);\r\n                    if (null != ItemToFocus) ItemToFocus.focus();\r\n            ");
		}
		return stringBuilder.ToString();
	}
}
