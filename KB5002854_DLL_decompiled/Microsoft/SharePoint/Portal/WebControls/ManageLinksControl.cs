using System;
using System.Collections;
using System.Data;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.Audience.AdminUI;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ManageLinksControl : QueryResultBase
{
	internal const string ID_BtnNew = "BtnNew";

	internal const string ID_BtnDel = "BtnDel";

	private const string js_ConfirmDeleteRule = "ConfirmDeleteRule";

	private const string strCheckboxName = "CheckedLinks";

	private const string m_linksToDeleteHiddenField = "linksToDelete";

	private linksType linkType;

	private ProfileLinkList profileLinkList;

	protected override void OnInit(object sender, EventArgs e)
	{
		int num = SPRequestParameterUtility.TryGetValue<int?>(HttpContext.Current.Request, "LinksType") ?? 2;
		linkType = (linksType)num;
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		Guid currentPartitionId = ProfileAdminPage.CurrentPartitionId;
		string text = "";
		switch (linkType)
		{
		case linksType.PersonalSites:
			profileLinkList = new PersonalSitesLinksList(currentApplicationProxy, currentPartitionId);
			((DataResultBase)this).ColumnNumberForEachItem = 3;
			break;
		case linksType.Personalization:
			profileLinkList = new PersonalizationLinksList(currentApplicationProxy, currentPartitionId);
			text = StringResourceManager.GetString((LocStringId)7885);
			((DataResultBase)this).ColumnNumberForEachItem = 4;
			break;
		case linksType.Published:
			profileLinkList = new PublishedLinksList(currentApplicationProxy, currentPartitionId);
			text = StringResourceManager.GetString((LocStringId)7886);
			((DataResultBase)this).ColumnNumberForEachItem = 4;
			break;
		}
		((QueryResultBase)this).HasOwnQueryContext = true;
		((DataResultBase)this).UseAlternatingColors = true;
		((DataResultBase)this).OnlyShowUpUnderPortalSite = true;
		((DataResultBase)this).IsAdminContextOnly = true;
		((DataResultBase)this).FixLayout = false;
		((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)7883) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)7887) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + (string.IsNullOrEmpty(text) ? "" : (text + "; "));
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)7888);
		((DataResultBase)this).ColumnURIs = string.Copy(((DataResultBase)this).ColumnDisplayNames);
		RegisterScript();
		((QueryResultBase)this).OnInit(sender, e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)(object)this).Page.IsPostBack)
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
			}
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "linksToDelete", (SPRequestParameterSource)1);
			if (value.Length > 0)
			{
				string[] source = value.Split(',');
				long[] itemIds = source.Select((string i) => Convert.ToInt64(i)).ToArray();
				profileLinkList.DeleteListData(itemIds);
			}
		}
		((Control)this).OnLoad(e);
	}

	private void RegisterScript()
	{
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "linksToDelete", "");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "ManageLinksScript", DeleteLinksScript());
	}

	protected override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		DataSet dataSet = new DataSet();
		DataTable listData = profileLinkList.GetListData();
		listData.Columns.Add("Type");
		AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
		AudienceCollection audiences = currentAudienceManager.Audiences;
		Hashtable typeChoices = profileLinkList.GetTypeChoices();
		foreach (DataRow row in listData.Rows)
		{
			row["Type"] = typeChoices[row["Int1"]];
			row["TargetTo"] = GetAudienceString(row["TargetTo"].ToString(), audiences);
		}
		listData.Columns["Url"].ColumnName = StringResourceManager.GetString((LocStringId)7883);
		listData.Columns["Title"].ColumnName = StringResourceManager.GetString((LocStringId)7887);
		listData.Columns["Owner"].ColumnName = StringResourceManager.GetString((LocStringId)7885);
		listData.Columns["Type"].ColumnName = StringResourceManager.GetString((LocStringId)7886);
		listData.Columns["TargetTo"].ColumnName = StringResourceManager.GetString((LocStringId)7888);
		listData.Columns["Description"].ColumnName = StringResourceManager.GetString((LocStringId)7884);
		listData.AcceptChanges();
		dataSet.Tables.Add(listData);
		return dataSet;
	}

	private string GetAudienceString(string audienceUnformatted, AudienceCollection audiences)
	{
		string[] array = audienceUnformatted.Split(';', ',');
		string text = "";
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i].Trim();
				if (text2 != "")
				{
					Microsoft.Office.Server.Audience.Audience audienceByGUIDString = Microsoft.SharePoint.Portal.Audience.AdminUI.Utilities.GetAudienceByGUIDString(audiences, text2, throwIfDNE: false);
					if (audienceByGUIDString != null)
					{
						text = text + audienceByGUIDString.AudienceName + ", ";
					}
				}
			}
			if (text.Length > 0)
			{
				text = text.Remove(text.Length - 2);
			}
			return text;
		}
	}

	protected override string GenerateHtmlForItemIcon(DataRow oneDataRow, int iIndexOfItemInDataSet, int iIndexOfItemInGroup, string strElemIDPrefix)
	{
		string columnName = StringResourceManager.GetString((LocStringId)7884);
		string text = "<input align=middle type=checkbox value=\"" + oneDataRow["ItemId"].ToString() + "\" name=\"" + HttpEncodingUtility.HtmlAttributeEncode(oneDataRow[columnName].ToString()) + " onclick=\"\" id=\"CheckedLinks" + HttpEncodingUtility.HtmlAttributeEncode(oneDataRow[columnName].ToString()) + "\">";
		int num = (int)linkType;
		string text2 = "EditLink.aspx?" + SPHttpUtility.UrlKeyValueEncode("LinksType", num.ToString());
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
		text2 = text2 + "&" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
		text2 = text2 + "&" + SPHttpUtility.UrlKeyValueEncode("ID", oneDataRow["ItemId"].ToString());
		string text3 = "<a href=\"" + text2 + "\"><img alt=\"" + StringResourceManager.GetString((LocStringId)7879) + "\" border=0 src=\"" + ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "edit.gif") + "\"></a>";
		return text + text3;
	}

	internal override void PreRenderManagementControl()
	{
		int num = (int)linkType;
		string text = SPHttpUtility.UrlKeyValueEncode("LinksType", num.ToString());
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
		text = text + "&" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
		ToolBarButton toolBarButton = new ToolBarButton();
		toolBarButton.ID = "BtnNew";
		toolBarButton.Text = StringResourceManager.GetString((LocStringId)7878);
		toolBarButton.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "newitem.gif");
		toolBarButton.NavigateUrl = "EditLink.aspx?" + text;
		ToolBarButton toolBarButton2 = new ToolBarButton();
		toolBarButton2.ID = "BtnDel";
		toolBarButton2.Text = StringResourceManager.GetString((LocStringId)7880);
		toolBarButton2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "delitem.gif");
		toolBarButton2.AllowScriptInUrl = true;
		toolBarButton2.NavigateUrl = "javascript:DeleteLinks();";
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton);
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(new ToolBarSeparator());
		((DataResultBase)this).m_ctrlManagementToolBar.Controls.Add(toolBarButton2);
		ToolBarCenterSpace toolBarCenterSpace = new ToolBarCenterSpace();
		((DataResultBase)this).AddControlToManagementControl((Control)toolBarCenterSpace);
		Control[] array = ((DataResultBase)this).CreateToolBarButtonForPagingControls();
		((DataResultBase)this).AddControlsToManagementControl(array);
	}

	private string DeleteLinksScript()
	{
		return "\r\n                function DeleteLinks()\r\n                {\r\n                    cbAll = document.forms[0];\r\n\r\n                    if (cbAll == null) {\r\n                        return;\r\n                    }\r\n\r\n                    var count = 0;\r\n                    var value = '';\r\n                    if (!cbAll.length) {\r\n                        if ((cbAll.type=='checkbox') && (cbAll.checked)) {\r\n                            count++;\r\n                            value = cbAll.value;\r\n                        }\r\n                    }\r\n                    else {\r\n                        for (var i = 0; i < cbAll.length; i++) {\r\n                            if ((cbAll[i].type=='checkbox') && (cbAll[i] != null) && (cbAll[i].checked)) {\r\n                                if (value == '') {\r\n                                    value = cbAll[i].value;\r\n                                }\r\n                                else {\r\n                                    value = value + ',' + cbAll[i].value;\r\n                                }\r\n                                count++;\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    var rv = false;\r\n                    if (count == 1)\r\n                        rv = confirm(\"" + StringResourceManager.GetString((LocStringId)7881) + "\");                \r\n                    else if (count > 1)\r\n                        rv = confirm(\"" + StringResourceManager.GetString((LocStringId)7882) + "\");                \r\n                    else if (count == 0)\r\n                        rv = false;\r\n\r\n                    if (rv) {\r\n                        document.forms[0].elements['linksToDelete'].value = value;\r\n                        document.forms[0].submit();\r\n                    }\r\n                }\r\n                ";
	}
}
