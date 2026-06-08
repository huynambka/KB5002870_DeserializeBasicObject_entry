using System;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManageCrawlRulesControl : UserControl, IPostBackEventHandler
{
	protected TextBoxLoc testTextBox;

	protected ButtonLoc testButton;

	protected Literal testResponseLabel;

	protected ToolBarButton createToolbarButton;

	protected SPGridView mappingGrid;

	protected MenuItemTemplate editMenuItemTemplate;

	protected MenuItemTemplate deleteMenuItemTemplate;

	private SearchServiceApplication searchApp;

	private SearchUserControlMode userControlMode;

	private SearchConfigWizard searchConfigWizard;

	private Microsoft.Office.Server.Search.Administration.Content content;

	public SearchUserControlMode UserControlMode
	{
		get
		{
			return userControlMode;
		}
		set
		{
			userControlMode = value;
		}
	}

	public SearchServiceApplication SearchApp
	{
		get
		{
			return searchApp;
		}
		set
		{
			searchApp = value;
		}
	}

	internal SearchConfigWizard SearchConfigWizardOM
	{
		get
		{
			if (searchConfigWizard == null)
			{
				searchConfigWizard = new SearchConfigWizard(SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(Page.Request));
			}
			return searchConfigWizard;
		}
	}

	private string CurrentPageUrl => SearchApplicationAdminPageBase.FormatPageUrl("managecrawlrules.aspx", (IBackupRestore)(object)SearchApp);

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		content = new Microsoft.Office.Server.Search.Administration.Content(SearchApp);
		createToolbarButton.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_AddRule_Text);
		createToolbarButton.ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_AddRule_Text);
		createToolbarButton.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("editcrawlrule.aspx", (IBackupRestore)(object)SearchApp);
		editMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_EditMenuItem_Label);
		if (UserControlMode == SearchUserControlMode.InSearchConfigWizard)
		{
			((Control)(object)editMenuItemTemplate).Visible = false;
		}
		deleteMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_DeleteMenuItem_Label);
		RegisterScripts();
		((Control)(object)testTextBox).Focus();
		bool flag = false;
		string text = string.Empty;
		if (Page.Request.QueryString["test"] != null)
		{
			string text2 = Page.Request.QueryString["test"];
			if (!string.IsNullOrEmpty(text2))
			{
				CrawlRule crawlRule = null;
				try
				{
					crawlRule = content.CrawlRules.Test(text2);
				}
				catch (COMException ex)
				{
					int errorCode = ex.ErrorCode;
					if (errorCode == -2147218096)
					{
						ErrorUtility.RedirectToStandardErrorPage(string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.NewSiteHitRule_SiteValidation_Error_Text), new object[1] { string.Empty }));
						return;
					}
					throw ex;
				}
				if (crawlRule != null)
				{
					text = crawlRule.Path;
					flag = true;
					string text3 = ((crawlRule.Type == CrawlRuleType.InclusionRule) ? string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_IncludeMatchedPath_Text), new object[1] { crawlRule.Path }) : string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_ExcludeMatchedPath_Text), new object[1] { crawlRule.Path }));
					testResponseLabel.Text = "<tr><td><span class='ms-descriptiontext' style='color: black;'>" + SPHttpUtility.HtmlEncode(text3) + "</span></td></tr><tr><td>&nbsp;</td></tr>";
				}
				else
				{
					string text4 = SearchApplicationAdminPageBase.FormatPageUrl("editcrawlrule.aspx?addPath=" + SPHttpUtility.UrlKeyValueEncode(text2), (IBackupRestore)(object)SearchApp);
					string text5 = string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_NoMatchedPath_Text), new object[1] { text4 });
					testResponseLabel.Text = "<tr><td><span class='ms-descriptiontext' style='color: black;'>" + text5 + "</span></td></tr><tr><td>&nbsp;</td></tr>";
				}
			}
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("RulePath"));
		dataTable.Columns.Add(new DataColumn("Type"));
		dataTable.Columns.Add(new DataColumn("Authentication"));
		dataTable.Columns.Add(new DataColumn("TestMatch"));
		dataTable.Columns.Add(new DataColumn("ListItem"));
		dataTable.Columns.Add(new DataColumn("EditRule"));
		dataTable.Columns.Add(new DataColumn("DeleteRule"));
		int num = 0;
		foreach (CrawlRule crawlRule2 in content.CrawlRules)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["RulePath"] = crawlRule2.Path;
			dataRow["Type"] = ((crawlRule2.Type == CrawlRuleType.InclusionRule) ? Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_RuleTypeInclude_Text) : Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_RuleTypeExclude_Text));
			if (crawlRule2.AuthenticationType == CrawlRuleAuthenticationType.AnonymousAccess)
			{
				dataRow["Authentication"] = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_Authentication_Anonymous_Text);
			}
			else
			{
				dataRow["Authentication"] = crawlRule2.AccountName;
			}
			dataRow["TestMatch"] = ((flag && crawlRule2.Path == text) ? "*" : string.Empty);
			if (UserControlMode == SearchUserControlMode.Regular)
			{
				dataRow["EditRule"] = SearchApplicationAdminPageBase.FormatPageUrl("editcrawlrule.aspx?path=" + SPHttpUtility.UrlKeyValueEncode(crawlRule2.Path), (IBackupRestore)(object)SearchApp);
			}
			else
			{
				dataRow["EditRule"] = string.Empty;
			}
			dataRow["DeleteRule"] = "ConfirmDelete('deletecrawlrule;" + SPHttpUtility.EcmaScriptStringLiteralEncode(crawlRule2.Path) + "')";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<label for='RuleOrderDropDownId' style='display:none'>");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageCrawlRules_NameOrderDropDown)));
			stringBuilder.Append("</label><select id='RuleOrderDropDownId' onchange='OnChangeDropDown(this, ");
			stringBuilder.Append(num);
			if (UserControlMode == SearchUserControlMode.Regular)
			{
				stringBuilder.Append(")'>");
			}
			else
			{
				stringBuilder.Append(")' disabled='true'>");
			}
			int count = content.CrawlRules.Count;
			for (int i = 0; i < count; i++)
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
			dataRow["ListItem"] = stringBuilder.ToString();
			dataTable.Rows.Add(dataRow);
			num++;
		}
		((BaseDataBoundControl)(object)mappingGrid).DataSource = dataTable;
		((Control)(object)mappingGrid).DataBind();
	}

	private void Page_PreRender(object sender, EventArgs e)
	{
		if (Page.Request.QueryString["test"] != null)
		{
			((TextBox)(object)testTextBox).Text = Page.Request.QueryString["test"];
		}
	}

	protected void OnClickTest(object sender, EventArgs e)
	{
		((TextBox)(object)testTextBox).Text = ((TextBox)(object)testTextBox).Text.Trim();
		if (!string.IsNullOrEmpty(((TextBox)(object)testTextBox).Text))
		{
			SPUtility.Redirect(CurrentPageUrl, (SPRedirectFlags)1, HttpContext.Current, "test=" + SPHttpUtility.UrlKeyValueEncode(((TextBox)(object)testTextBox).Text));
		}
		else
		{
			SPUtility.Redirect(CurrentPageUrl, (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	public void RaisePostBackEvent(string argsString)
	{
		if (!string.IsNullOrEmpty(argsString))
		{
			int num = argsString.IndexOf(';');
			if (num != -1)
			{
				string text = argsString.Substring(0, num);
				string text2 = argsString.Substring(num + 1);
				if (!string.IsNullOrEmpty(text2))
				{
					switch (text)
					{
					case "deletecrawlrule":
					{
						CrawlRule crawlRule = content.CrawlRules[text2];
						crawlRule.Delete();
						break;
					}
					case "listchange":
					{
						string[] array = text2.Split(';');
						if (array.Length == 2)
						{
							int priority = int.Parse(array[0], NumberFormatInfo.CurrentInfo);
							int priority2 = int.Parse(array[1], NumberFormatInfo.CurrentInfo);
							CrawlRule rule = content.CrawlRules[priority];
							content.CrawlRules.SetPriority(rule, priority2);
						}
						break;
					}
					}
				}
			}
		}
		SPUtility.Redirect(CurrentPageUrl, (SPRedirectFlags)1, HttpContext.Current);
	}

	private void RegisterScripts()
	{
		string value = SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_DeleteRulePrompt));
		string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "%1");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script language='javascript'>");
		stringBuilder.Append("\r\n                    function OnKeyDownTestBox()\r\n                    {\r\n                        if(event.keyCode == 13 || event.keyCode == 10) \r\n                        {\r\n                            document.all['");
		stringBuilder.Append(((Control)(object)testButton).ClientID);
		stringBuilder.Append("'].click();\r\n                            return false;\r\n                        }\r\n                        return true;\r\n                    }");
		stringBuilder.Append("\r\n                    function ConfirmDelete(params)\r\n                    {\r\n                        if(confirm('");
		stringBuilder.Append(value);
		stringBuilder.Append("'))\r\n                        {\r\n                            ");
		stringBuilder.Append(postBackEventReference.Replace("'%1'", "params"));
		stringBuilder.Append(";\r\n                        }\r\n                    }");
		stringBuilder.Append("\r\n                    function OnChangeDropDown(list, oldPos)\r\n                    {\r\n                        var params = 'listchange;' + oldPos + ';' + list.options[list.selectedIndex].value;\r\n                        ");
		stringBuilder.Append(postBackEventReference.Replace("'%1'", "params"));
		stringBuilder.Append(";\r\n                    }");
		stringBuilder.Append("\r\n                </script>");
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "__ManageCrawlRuleScripts__", stringBuilder.ToString());
	}
}
