using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManageSiteHitRules : SearchCentralAdminPageBase, IPostBackEventHandler
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected SPGridView mappingGrid;

	protected ToolBarButton createToolbarButton;

	protected MenuItemTemplate editMenuItemTemplate;

	protected MenuItemTemplate deleteMenuItemTemplate;

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		pageTitle.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageSiteHitRules_PageTitle_Label);
		pageHeader.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageSiteHitRules_PageTitle_Label);
		createToolbarButton.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageSiteHitRules_AddRuleToolBar_Label);
		createToolbarButton.ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageSiteHitRules_AddRuleToolBar_Label);
		editMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageSiteHitRules_EditMenuItem_Label);
		deleteMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageSiteHitRules_DeleteMenuItem_Label);
		RegisterScripts();
		createToolbarButton.NavigateUrl = "addsitehitrule.aspx";
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("site"));
		dataTable.Columns.Add(new DataColumn("rule"));
		dataTable.Columns.Add(new DataColumn("listItem"));
		dataTable.Columns.Add(new DataColumn("editRule"));
		dataTable.Columns.Add(new DataColumn("deleteRule"));
		int num = 0;
		foreach (SiteHitRule siteHitRule in SearchService.Service.SiteHitRules)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["site"] = siteHitRule.Site;
			if (siteHitRule.Behavior == SiteHitRuleBehavior.SimultaneousRequests)
			{
				dataRow["rule"] = string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageSiteHitRules_LimitRequests_Label), new object[1] { siteHitRule.HitRate });
			}
			else if (siteHitRule.Behavior == SiteHitRuleBehavior.DelayBetweenRequests)
			{
				dataRow["rule"] = string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageSiteHitRules_LimitTime_Label), new object[1] { siteHitRule.HitRate });
			}
			dataRow["editRule"] = "/_admin/search/addsitehitrule.aspx?rule=" + SPHttpUtility.UrlKeyValueEncode(siteHitRule.Site);
			dataRow["deleteRule"] = "ConfirmDelete('delete;" + SPHttpUtility.EcmaScriptStringLiteralEncode(siteHitRule.Site) + "')";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<select onchange='OnChangeDropDown(this, ");
			stringBuilder.Append(num);
			stringBuilder.Append(")'>");
			for (int i = 0; i < SearchService.Service.SiteHitRules.Count; i++)
			{
				stringBuilder.Append("<option value=\"");
				stringBuilder.Append(i);
				stringBuilder.Append("\"");
				if (i == num)
				{
					stringBuilder.Append(" selected");
				}
				stringBuilder.Append(">");
				stringBuilder.Append(i + 1);
				stringBuilder.Append("</option>");
			}
			stringBuilder.Append("</select>");
			dataRow["listItem"] = stringBuilder.ToString();
			dataTable.Rows.Add(dataRow);
			num++;
		}
		((BaseDataBoundControl)(object)mappingGrid).DataSource = dataTable;
		((Control)(object)mappingGrid).DataBind();
	}

	void IPostBackEventHandler.RaisePostBackEvent(string argsString)
	{
		if (string.IsNullOrEmpty(argsString))
		{
			return;
		}
		string[] array = argsString.Split(';');
		if (array.Length == 0)
		{
			return;
		}
		switch (array[0])
		{
		case "delete":
		{
			if (array.Length != 2)
			{
				return;
			}
			SiteHitRule siteHitRule = SearchService.Service.SiteHitRules[array[1]];
			siteHitRule.Delete();
			break;
		}
		case "listchange":
		{
			if (array.Length != 3)
			{
				return;
			}
			int num = int.Parse(array[1], CultureInfo.InvariantCulture);
			int num2 = int.Parse(array[2], CultureInfo.InvariantCulture);
			SiteHitRule rule = SearchService.Service.SiteHitRules[num];
			if (num2 > num)
			{
				for (int i = num; i < num2; i++)
				{
					SearchService.Service.SiteHitRules.LowerPriority(rule);
				}
			}
			else
			{
				for (int j = num2; j < num; j++)
				{
					SearchService.Service.SiteHitRules.RaisePriority(rule);
				}
			}
			break;
		}
		}
		SPUtility.Redirect(((Page)(object)this).Request.UrlReferrer.AbsoluteUri, (SPRedirectFlags)64, HttpContext.Current);
	}

	private void RegisterScripts()
	{
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageSiteHitRules_DeletePrompt_Label));
		string postBackEventReference = ((Page)(object)this).ClientScript.GetPostBackEventReference((Control)(object)this, "%1");
		string script = "\r\n                <script language='javascript'>\r\n                    //\r\n                    // confirms the deletion of a site hit rule.\r\n                    //\r\n                    function ConfirmDelete(params)\r\n                    {\r\n                        if(confirm('" + text + "'))\r\n                        {\r\n                            " + postBackEventReference.Replace("'%1'", "params") + ";\r\n                        }\r\n                    }\r\n\r\n                    //\r\n                    // called when a ordering dropdown has been changed.  \r\n                    // takes a reference to the dropdown and it's current \r\n                    // position in the list.\r\n                    //\r\n                    function OnChangeDropDown(list, oldPos)\r\n                    {\r\n                        var params = 'listchange;' + oldPos + ';' + list.options[list.selectedIndex].value;\r\n                        " + postBackEventReference.Replace("'%1'", "params") + ";\r\n                    }\r\n                </script>\r\n            ";
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__AddSiteRuleScripts__", script);
	}
}
