using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ManageDSServer : QueryResultBase
{
	internal const string strFocusOn = "FocusOn";

	internal const string ID_BtnNew = "BtnNew";

	internal const string ID_ActionDomain = "__ActionDomain__";

	internal const string ID_Action = "__Action__";

	internal const string Action_Delete = "Delete";

	internal const string Action_Edit = "Edit";

	internal const string strUseSSLCheckImage = "Check2.gif";

	internal const string strEditImage = "edit.gif";

	internal const string strDeleteImage = "delete.gif";

	internal const string strECBIcon = "editicon.gif";

	internal const string strMenuID = "DSServerEditMenu";

	internal const string strJSFunc_Process = "ProcessDSServer";

	internal const string ID_ConfirmDelete = "txtPropDelMsg";

	internal const int nCol_DNName = 0;

	internal const int nCol_Type = 1;

	internal const int nCol_Server = 2;

	internal const int nCol_Row = 3;

	internal HtmlMenu Menu;

	internal int m_iCount;

	public static string GenerateSvrCtlID(string strDomainName)
	{
		return "SPSQRB_" + strDomainName;
	}

	public ManageDSServer()
	{
		Menu = null;
		((DataResultBase)this).OnlyShowUpUnderPortalSite = true;
		((DataResultBase)this).IsAdminContextOnly = true;
		((QueryResultBase)this).HasOwnQueryContext = true;
		((DataResultBase)this).SupportActionsMenu = true;
		((DataResultBase)this).SupportGroupBy = false;
		((DataResultBase)this).SupportSortBy = false;
		((DataResultBase)this).SupportItemIcon = false;
		((DataResultBase)this).SupportQueryTime = false;
		((DataResultBase)this).IncludeManagementControls = true;
		((DataResultBase)this).ColumnNumberForEachItem = 3;
		((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)3539) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)3545) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)3540) + "; ";
		((DataResultBase)this).ColumnWidths = "25%;25%;50%";
		((DataResultBase)this).FixLayout = false;
		((DataResultBase)this).SpacingStyleSheetID = 42;
		((DataResultBase)this).ColumnURIs = string.Copy(((DataResultBase)this).ColumnDisplayNames);
		m_iCount = 0;
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "_CONFIRMDELETE__", js_ProcessDSServer());
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "txtPropDelMsg", StringResourceManager.GetString((LocStringId)3552));
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__ActionDomain__", "");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__Action__", "");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__AudienceFocus__", js_SetFocus());
		((QueryResultBase)this).OnPreRender(sender, e);
	}

	protected override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		DataSet dataSet = new DataSet();
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(StringResourceManager.GetString((LocStringId)3539));
		dataTable.Columns.Add(StringResourceManager.GetString((LocStringId)3545));
		dataTable.Columns.Add(StringResourceManager.GetString((LocStringId)3540));
		dataTable.Columns.Add("Row Index Column");
		dataSet.Tables.Add(dataTable);
		checked
		{
			try
			{
				UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
				using (DS.getRevertedSecurityContextIfUnderWebContext())
				{
					UserProfileConfigManager userProfileConfigManager = new UserProfileConfigManager(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
					ConnectionManager connectionManager = userProfileConfigManager.ConnectionManager;
					foreach (Connection item in connectionManager)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[0] = item.DisplayName;
						dataRow[1] = AdminUIGlobal.GetLocalizedDSTypeString(item.Type);
						dataRow[3] = m_iCount.ToString(NumberFormatInfo.CurrentInfo);
						switch (item.Type)
						{
						case ConnectionType.ActiveDirectory:
						case ConnectionType.ActiveDirectoryLogon:
						case ConnectionType.ActiveDirectoryResource:
						case ConnectionType.LdapEdirectory:
						case ConnectionType.LdapIBMDirectoryServer:
						case ConnectionType.LdapIPlanet:
							if (item is DirectoryServiceConnection directoryServiceConnection)
							{
								dataRow[2] = directoryServiceConnection.Server;
							}
							break;
						case ConnectionType.BusinessDataCatalog:
							if (item is BusinessDataCatalogConnection businessDataCatalogConnection)
							{
								dataRow[2] = businessDataCatalogConnection.SystemName;
							}
							break;
						case ConnectionType.ActiveDirectoryImport:
							if (item is ActiveDirectoryImportConnection activeDirectoryImportConnection)
							{
								dataRow[2] = activeDirectoryImportConnection.Server;
							}
							break;
						default:
							ULS.SendTraceTag(929640500u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Unhandled DataSourceType {0} is found! Ignored", item.Type.ToString());
							break;
						}
						dataTable.Rows.Add(dataRow);
						m_iCount++;
					}
					return dataSet;
				}
			}
			catch (Exception ex)
			{
				((DataResultBase)this).m_error.AddMessage((ErrorLevel)1, StringResourceManager.GetString((LocStringId)3561));
				ULS.SendTraceTag(929640501u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ManageDSServer.IssueQuery: {0}.", ex);
				throw;
			}
		}
	}

	protected override int GetTotalMatchingItemNum()
	{
		return m_iCount;
	}

	protected override void GenerateHtmlForRowColumn(DataRow oneDataRow, StringBuilder strColumnHtml, int iColumn)
	{
		if (((DataResultBase)this).m_rgColumnURIs != null && iColumn < ((DataResultBase)this).m_rgColumnURIs.Length && ((DataResultBase)this).IsResultTableContainsColumn(((DataResultBase)this).m_rgColumnURIs[iColumn]) && !string.IsNullOrEmpty((string)oneDataRow[((DataResultBase)this).m_rgColumnURIs[iColumn]]))
		{
			switch (iColumn)
			{
			case 0:
			{
				int iRow = Convert.ToInt16(oneDataRow[3], NumberFormatInfo.CurrentInfo);
				SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, GetNameHiddenID(iRow), (string)oneDataRow[iColumn]);
				strColumnHtml.Append(oneDataRow[iColumn].ToString());
				break;
			}
			case 1:
				strColumnHtml.Append(HttpUtility.HtmlEncode(oneDataRow[iColumn].ToString()));
				break;
			case 2:
				strColumnHtml.Append(HttpUtility.HtmlEncode(oneDataRow[iColumn].ToString()));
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
			Menu.ID = "DSServerEditMenu";
			HtmlMenuItem htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = ResourceFilePath.SharedImageUrl("edit.gif");
			htmlMenuItem.Parameters = "NameID,EditAction";
			htmlMenuItem.ID = "EditDC" + ((Control)(object)this).UniqueID;
			htmlMenuItem.TargetURL = "#";
			htmlMenuItem.ScriptFunc = "ProcessDSServer";
			htmlMenuItem.Text = StringResourceManager.GetString((LocStringId)3557);
			Menu.MenuItems.Add(htmlMenuItem);
			htmlMenuItem = new HtmlMenuItem();
			htmlMenuItem.ImageURL = ResourceFilePath.SharedImageUrl("delete.gif");
			htmlMenuItem.Parameters = "NameID,DeleteAction";
			htmlMenuItem.ID = "DeleteDC" + ((Control)(object)this).UniqueID;
			htmlMenuItem.TargetURL = "#";
			htmlMenuItem.ScriptFunc = "ProcessDSServer";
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
		htmlMenuButton.ID = GenerateSvrCtlID((string)row[0]);
		htmlMenuButton.MenuID = Menu.ClientID;
		htmlMenuButton.Text = strHtmlInECB;
		htmlMenuButton.Parameters.Add("NameID", GetNameHiddenID(Convert.ToInt16(row[3], NumberFormatInfo.CurrentInfo)));
		htmlMenuButton.Parameters.Add("EditAction", "Edit");
		htmlMenuButton.Parameters.Add("DeleteAction", "Delete");
		return htmlMenuButton.RenderAsHtml();
	}

	internal override void PreRenderManagementControl()
	{
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
		string text = SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
		ToolBarButton toolBarButton = new ToolBarButton();
		toolBarButton.ID = "BtnNew";
		toolBarButton.Text = StringResourceManager.GetString((LocStringId)3559);
		toolBarButton.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "newitem.gif");
		toolBarButton.NavigateUrl = "EditDSServer.aspx?" + text;
		toolBarButton.AccessKey = StringResourceManager.GetString((LocStringId)3537);
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton);
	}

	private string GetNameHiddenID(int iRow)
	{
		return ((Control)(object)this).UniqueID + "_N_" + iRow;
	}

	private string js_ProcessDSServer()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n                    function ProcessDSServer(NameID, Action)\r\n                    {\r\n                        msgPropDelete = document.getElementById('txtPropDelMsg').value;\r\n                        strDomainName = document.getElementById(NameID).value;\r\n                        Msg = msgPropDelete;\r\n                        Msg = Msg.replace(/-1-/gi, strDomainName); \r\n\r\n                        if (Action != 'Delete' || confirm(Msg))\r\n                        {\r\n                            var theform = document.forms[0];                               \r\n                            document.getElementById('__ActionDomain__').value = strDomainName;\r\n                            document.getElementById('__Action__').value = Action;\r\n\r\n                            theform.method='POST';\r\n                            theform.submit();\r\n                        }\r\n                    }\r\n            ");
		return stringBuilder.ToString();
	}

	private string js_SetFocus()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "FocusOn");
		if (value != null && value.Trim().Length > 0)
		{
			stringBuilder.Append("\r\n                    IDToFocus = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((value == null) ? "" : value) + "';\r\n                    ItemToFocus = document.all.item(IDToFocus);\r\n                    if (null != ItemToFocus) ItemToFocus.focus();\r\n                ");
		}
		return stringBuilder.ToString();
	}
}
